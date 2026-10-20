/*
 * Agent Frida - traceur des points de decision de Battle Aces (Beta)
 * ------------------------------------------------------------------
 * Charge dans "Battle Aces.exe" (GameAssembly.dll). Les adresses sont des
 * adresses d'analyse (base 0x180000000) ; on les convertit en RVA + base
 * reelle du module pour rester valable malgre l'ASLR.
 *
 * On NE hooke volontairement pas les MoveNext() de coroutines (appeles a
 * chaque frame) : uniquement les fonctions de decision, rares et bavardes.
 */
'use strict';

(function () {
  function boot() {
    var M = Process.findModuleByName('GameAssembly.dll');
    if (M === null) {
      send({ ev: 'FATAL', msg: 'GameAssembly.dll introuvable' });
      return;
    }
    var BASE = M.base;
    var BASE_STR = BASE.toString();
    var IMG = 0x180000000;

    function A(va) { return BASE.add(va - IMG); }

    function safe(fn, ctx) {
      try { return ctx ? fn.call(ctx) : fn(); } catch (e) { return 'ERR:' + e; }
    }

    /* System.String IL2CPP : [0]=klass [8]=monitor [0x10]=longueur [0x14]=chars */
    function il2str(p) {
      try {
        if (p.isNull()) { return null; }
        var n = p.add(0x10).readS32();
        if (n < 0 || n > 8192) { return '<longueur ' + n + '>'; }
        return p.add(0x14).readUtf16String(n);
      } catch (e) { return '<illisible ' + e + '>'; }
    }

    function btframes(ctx, n) {
      return Thread.backtrace(ctx, Backtracer.ACCURATE).slice(0, n).map(function (a) {
        var m = Process.findModuleByAddress(a);
        return m ? m.name + '+0x' + a.sub(m.base).toString(16) : a.toString();
      });
    }

    /* Certaines adresses de il2cpp.json sont fausses : on refuse de poser un
     * hook si la page n'est pas executable (sinon on ecrit un saut dans .data). */
    function hookSafe(va, label, handlers) {
      try {
        var addr = A(va);
        var r = Process.findRangeByAddress(addr);
        if (r === null || r.protection.indexOf('x') < 0) {
          send({ ev: 'SKIP', what: label, why: 'page non executable',
                 prot: r ? r.protection : 'hors module' });
          return null;
        }
        return Interceptor.attach(addr, handlers);
      } catch (e) {
        send({ ev: 'SKIP', what: label, why: String(e) });
        return null;
      }
    }

    /* Idem mais pour un RVA d'un autre module (simulation.dll, aiprogram.dll). */
    function hookSafeRva(modName, rva, label, handlers) {
      try {
        var m = Process.findModuleByName(modName);
        if (m === null) { send({ ev: 'SKIP', what: label, why: modName + ' absent' }); return null; }
        var addr = m.base.add(rva);
        var r = Process.findRangeByAddress(addr);
        if (r === null || r.protection.indexOf('x') < 0) {
          send({ ev: 'SKIP', what: label, why: 'page non executable', prot: r ? r.protection : '?' });
          return null;
        }
        return Interceptor.attach(addr, handlers);
      } catch (e) {
        send({ ev: 'SKIP', what: label, why: String(e) });
        return null;
      }
    }

    send({ ev: 'init', module: 'GameAssembly.dll', base: BASE_STR, ptrsize: Process.pointerSize });

    /* ---- capture des crashes natifs (simulation.dll, etc.) ----
     * Sans cela, un crash natif ne laisse que "SimStep" et un offset brut.
     * On veut l'instruction fautive, les registres et la pile d'appels avec
     * les offsets de module. On renvoie false : Unity/Bugsnag continuent. */
    try {
      var exc_count = 0;
      Process.setExceptionHandler(function (d) {
        try {
          exc_count++;
          var fatal = (d.type === 'access-violation' ||
                       d.type === 'illegal-instruction' ||
                       d.type === 'stack-overflow');
          // le sim leve des exceptions C++ gerees : on ne veut pas 200 piles
          if (!fatal && exc_count > 40) { return false; }
          var at = d.address;
          var m = Process.findModuleByAddress(at);
          var info = {
            ev: 'CRASH',
            n: exc_count,
            type: d.type,
            instr: m ? m.name + '+0x' + at.sub(m.base).toString(16) : at.toString(),
            mem_op: d.memory ? String(d.memory.operation) : null,
            mem_addr: d.memory ? d.memory.address.toString() : null,
            mem_size: d.memory ? d.memory.size : null
          };
          var c = d.context;
          ['rax', 'rbx', 'rcx', 'rdx', 'rsi', 'rdi', 'rbp', 'rsp',
           'r8', 'r9', 'r10', 'r11', 'r12', 'r13', 'r14', 'r15',
           'rip'].forEach(function (r) {
            try { if (c[r] !== undefined) { info[r] = c[r].toString(); } } catch (e) {}
          });
          send(info);
          if (fatal) {
            var bt = Thread.backtrace(c, Backtracer.ACCURATE).slice(0, 28)
              .map(function (a) {
                var mm = Process.findModuleByAddress(a);
                return mm ? mm.name + '+0x' + a.sub(mm.base).toString(16) : a.toString();
              });
            send({ ev: 'CRASHBT', frames: bt });
          }
        } catch (e) {
          send({ ev: 'CRASHERR', msg: String(e) });
        }
        return false;
      });
    } catch (e) {
      send({ ev: 'FATAL', msg: 'setExceptionHandler: ' + e });
    }

    /* ---- diagnostics du simulateur natif ----
     * Le sim pousse ses messages via Simulation+LogCallBack.Invoke(SimLogType,
     * String) : c'est la source la plus directe pour savoir pourquoi une etape
     * echoue (elle ne finit jamais dans Player.log). */
    hookSafe(0x1806caf90, 'Simulation.LogCallBack.Invoke', {
      onEnter: function (args) {
        try {
          var s = il2str(args[2]);
          if (s !== null && s !== '') {
            send({ ev: 'SIMLOG', level: args[1].toInt32(), msg: s });
          }
        } catch (e) { send({ ev: 'SIMLOGERR', msg: String(e) }); }
      }
    });

    /* ---- SimException : le sim signale un echec par une exception qui porte
     * la pile native symbolisee. On veut la pile MANAGEE au moment de la
     * construction (les adresses GameAssembly se resolvent en noms de methodes). */
    [[0x183E5A2F0, 'SimException(String)'],
     [0x183E5A350, 'SimException(String,Exception)']].forEach(function (h) {
      hookSafe(h[0], h[1], {
        onEnter: function (args) {
          try {
            send({
              ev: 'SIMEXC', ctor: h[1],
              msg: il2str(args[1]),
              bt: btframes(this.context, 18)
            });
          } catch (e) { send({ ev: 'SIMEXCERR', msg: String(e) }); }
        }
      });
    });

    /* ---- la fonction de simulation.dll qui plante ----
     * Player.log : "Unhandled exception ... simulation.dll (+0x9a203) :
     * 0xC0000005 Access violation reading location 0x0" -> l'instruction
     * fautive est dans FUN_180099fc0 (+0x243), une fonction de "grille"
     * (tableau de vecteurs de 24 octets ; la ligne 0 a un pointeur nul).
     * On logge l'entree : les arguments + la pile remontent jusqu'aux methodes
     * gerees de GameAssembly, ce qui nomme le sous-systeme fautif. */
    (function () {
      var n = 0;
      var h = hookSafeRva('simulation.dll', 0x99fc0, 'simulation.dll+0x99fc0', {
        onEnter: function (args) {
          if (n >= 8) { return; }
          n++;
          try {
            var a = [];
            for (var i = 0; i < 6; i++) { a.push(args[i].toString()); }
            send({ ev: 'SIMFN', fn: 'simulation.dll+0x99fc0', call: n, args: a,
                   bt: btframes(this.context, 14) });
          } catch (e) { send({ ev: 'SIMFNERR', msg: String(e) }); }
          if (n === 8 && h !== null) { h.detach(); }
        }
      });
    })();

    /* ---- extraction du GameConfig LOCAL du client (build courant) ----
     * RGameSingleton.GetLocalGameConfig() renvoie le GamePb.GameConfig que le
     * client compare au serveur (lobby_game_data_hash). C'est la seule source
     * de donnees de jeu AU BUILD COURANT (37822) : notre GameData temoin vient
     * d'un replay de build 30807, et le client signale deja "unit type id 28
     * not found - Elements of UnitPlacementRules ... undefined", ce qui colle au
     * plantage du sim au premier pas (ligne de grille nulle).
     * On serialise l'objet en protobuf (Google.Protobuf.MessageExtensions.
     * ToByteArray appele via il2cpp_runtime_invoke) et on ecrit le blob a cote
     * du serveur, qui pourra s'en servir comme GameData. */
    (function () {
      var MAX_DUMP = 12;
      var n_dump = 0;
      var in_dump = false;               // anti-recursion (on appelle ToByteArray)
      var GA = Process.findModuleByName('GameAssembly.dll');
      function exp(n) { return GA.getExportByName(n); }

      var f_ri = exp('il2cpp_runtime_invoke');
      var f_cfn = exp('il2cpp_class_from_name');
      var f_mfn = exp('il2cpp_class_get_method_from_name');
      var f_dg = exp('il2cpp_domain_get');
      var f_ao = exp('il2cpp_domain_assembly_open');
      var f_ai = exp('il2cpp_assembly_get_image');
      var f_cgn = exp('il2cpp_class_get_name');
      if (!f_ri || !f_cfn || !f_mfn || !f_dg || !f_ao || !f_ai) {
        send({ ev: 'CFGDUMPERR', msg: 'exports il2cpp manquants' });
        return;
      }
      var c_ri = new NativeFunction(f_ri, 'pointer', ['pointer', 'pointer', 'pointer', 'pointer']);
      var c_cfn = new NativeFunction(f_cfn, 'pointer', ['pointer', 'pointer', 'pointer']);
      var c_mfn = new NativeFunction(f_mfn, 'pointer', ['pointer', 'pointer', 'int']);
      var c_dg = new NativeFunction(f_dg, 'pointer', []);
      var c_ao = new NativeFunction(f_ao, 'pointer', ['pointer', 'pointer']);
      var c_ai = new NativeFunction(f_ai, 'pointer', ['pointer']);
      var c_cgn = f_cgn ? new NativeFunction(f_cgn, 'pointer', ['pointer']) : null;

      function className(obj) {
        try {
          if (c_cgn === null || obj.isNull()) { return '?'; }
          return c_cgn(obj.readPointer()).readUtf8String();
        } catch (e) { return '?'; }
      }

      /* Le blob part en 2e argument de send() : le pilote node l'ecrit sur
       * disque (l'API File de Frida a echoue avec "system error"). */
      function saveBytes(arr, where) {
        if (arr.isNull()) {
          send({ ev: 'CFGDUMPERR', source: where, step: 'tableau nul' });
          return;
        }
        try {
          var len = arr.add(0x18).readS32();       // byte[] : taille @0x18, data @0x20
          if (len <= 0 || len > 8 * 1024 * 1024) {
            send({ ev: 'CFGDUMPERR', source: where, step: 'taille suspecte', msg: String(len) });
            return;
          }
          var buf = arr.add(0x20).readByteArray(len);
          n_dump++;
          send({ ev: 'CFGDUMP', source: where, octets: len, idx: n_dump }, buf);
        } catch (e) {
          send({ ev: 'CFGDUMPERR', source: where, step: 'lecture tableau', msg: String(e) });
        }
      }

      function dumpConfig(obj, where) {
        if (in_dump || obj.isNull() || n_dump >= MAX_DUMP) { return; }
        in_dump = true;
        var step = 'debut';
        try {
          step = 'domain_get';
          var domain = c_dg();
          step = 'domain_assembly_open';
          var asm = c_ao(domain, Memory.allocUtf8String('Google.Protobuf.dll'));
          if (asm.isNull()) { throw new Error('Google.Protobuf.dll introuvable'); }
          step = 'assembly_get_image';
          var image = c_ai(asm);
          step = 'class_from_name';
          var klass = c_cfn(image, Memory.allocUtf8String('Google.Protobuf'),
                            Memory.allocUtf8String('MessageExtensions'));
          if (klass.isNull()) { throw new Error('MessageExtensions introuvable'); }
          step = 'method_from_name';
          var mi = c_mfn(klass, Memory.allocUtf8String('ToByteArray'), 1);
          if (mi.isNull()) { throw new Error('ToByteArray introuvable'); }
          step = 'alloc_params';
          var params = Memory.alloc(Process.pointerSize);
          params.writePointer(obj);
          var exc = Memory.alloc(Process.pointerSize);
          exc.writePointer(ptr(0));
          step = 'runtime_invoke';
          var arr = c_ri(mi, ptr(0), params, exc);
          if (!exc.readPointer().isNull()) { throw new Error('exception managed dans ToByteArray'); }
          if (arr.isNull()) { throw new Error('ToByteArray -> null'); }
          step = 'lecture_tableau';
          saveBytes(arr, where);
        } catch (e) {
          send({ ev: 'CFGDUMPERR', source: where, step: step, msg: String(e) });
        }
        in_dump = false;
      }

      hookSafe(0x183DE9BD0, 'RGameSingleton.GetLocalGameConfig', {
        onLeave: function (retval) { dumpConfig(retval, 'GetLocalGameConfig'); }
      });
      hookSafe(0x183DC97D0, 'ProtocolUtil.BuildBaseStaticGameConfig', {
        onLeave: function (retval) { dumpConfig(retval, 'BuildBaseStaticGameConfig'); }
      });
      /* Chemin principal : le client serialise lui-meme son GameConfig (pour
       * calculer lobby_game_data_hash). On lit directement le byte[] renvoye —
       * surtout NE PAS le repasser a dumpConfig (ce n'est pas un message). */
      hookSafe(0x18314DC20, 'MessageExtensions.ToByteArray', {
        onEnter: function (args) {
          this.cfg = (!in_dump && className(args[0]) === 'GameConfig');
        },
        onLeave: function (retval) {
          if (this.cfg && n_dump < MAX_DUMP) {
            saveBytes(retval, 'MessageExtensions.ToByteArray');
          }
        }
      });
    })();

    /* ---- hooks "fonctions" : on logge l'entree (et parfois l'etat) ---- */
    var HOOKS = [
      [0x183E3B540, 'FrontServer.GetGameVersions'],
      [0x183E3FF00, 'FrontServer.ProcessGameVersions'],
      [0x183E3B0A0, 'FrontServer.CheckClientVersion'],
      [0x183E3B450, 'FrontServer.GetFilteredEnvironmentList'],
      [0x183E3D970, 'FrontServer.ProcessClientCheckVersion'],
      [0x183E3F030, 'FrontServer.FinalizeLoginResponse'],
      [0x183E3CB40, 'FrontServer.IsVersionAcceptable'],
      [0x183E3CB50, 'FrontServer.DoesVersionMatch'],
      [0x183E39E60, 'FrontServer.ProcessMessage'],
      [0x183E3AE60, 'FrontServer.ProcessDelayedMessage'],
      [0x183E3BF00, 'FrontServer.CreateGame'],
      [0x183E3CEA0, 'FrontServer.Login'],
      [0x183E3CB70, 'FrontServer.SteamLoginAsync'],
      [0x183E2AE60, 'AccountService.OnLoginResponseSuccess'],
      [0x183E36410, 'FrontServerIntegration.UpdateLobbyGameData'],
      [0x183E34550, 'NewGrpcConnection'],
      [0x183E4CDB0, 'GameServerIntegration.Init'],
      [0x183D73570, 'Tutorial.Init(IGameDependenciesProvider,...)'],
      [0x183DEFE50, 'Tutorial01.StartTutorialSequence'],
      [0x183DEFA30, 'StartFTUE'],
      [0x183DF1F90, 'Tutorial02.StartTutorial2Match'],
      [0x183DF3D40, 'LegacyTutorial02.StartBotMatch'],
      [0x183E1B720, 'StartDynamicTutorial'],
      // --- chemin de partie (GameService) ---
      [0x183E4DD00, 'GameServerIntegration.OnConnectionEstablished'],
      [0x183E4F020, 'GameServerIntegration.ProcessMessage(GAME)'],
      [0x183E506B0, 'GameServerIntegration.ProcessJoinedGame'],
      [0x183E51370, 'GameServerIntegration.ProcessGameStarted'],
      [0x183E513A0, 'GameServerIntegration.ProcessGameEnded'],
      [0x183E513C0, 'GameServerIntegration.ProcessLeftGame'],
      [0x183E513D0, 'GameServerIntegration.ProcessConnectResponse'],
      [0x183E51780, 'GameServerIntegration.ProcessAIAssignment'],
      [0x183E53710, 'GameServerIntegration.ConnectAsync'],
      [0x183E53940, 'GameServerIntegration.JoinGame'],
      [0x183E53D70, 'GameServerIntegration.SignalReadyToPlay']
    ];

    // handlers de cas a l'interieur du switch de ProcessMessage
    var CASES = [
      [0x183E39F2A, 'case10 version_response / envs'],
      [0x183E3A0E8, 'case12 login_response'],
      [0x183E3A27E, 'case15 create_game_response'],
      [0x183E3A52C, 'case19 get_game_versions_response'],
      [0x183E3A39C, 'case16 matchmaking_game_found_notification'],
      [0x183E3A4B7, 'case18 save_decks_response']
    ];

    for (var i = 0; i < HOOKS.length; i++) {
      (function (va, name) {
        try {
          Interceptor.attach(A(va), {
            onEnter: function () { send({ ev: 'CALL', fn: name }); }
          });
        } catch (e) { send({ ev: 'ERR', hook: name, msg: String(e) }); }
      })(HOOKS[i][0], HOOKS[i][1]);
    }

    for (var j = 0; j < CASES.length; j++) {
      (function (va, name) {
        try {
          Interceptor.attach(A(va), {
            onEnter: function () { send({ ev: 'CASE', fn: name }); }
          });
        } catch (e) { send({ ev: 'ERR', hook: name, msg: String(e) }); }
      })(CASES[j][0], CASES[j][1]);
    }

    /* ---- ProcessMessage : quel cas (enum) le client recoit-il ? ---- */
    try {
      Interceptor.attach(A(0x183E39E60), {
        onEnter: function (args) {
          var msg = args[1];
          if (msg.isNull()) { send({ ev: 'ProcessMessage', case: 'msg=NULL' }); return; }
          var c = safe(function () { return msg.add(0x30).readS32(); });
          send({ ev: 'ProcessMessage', case: c, this_is_null: args[0].isNull() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'ProcessMessage.case', msg: String(e) }); }

    /* ---- ProcessGameVersions : verdict "version de jeu reconnue ?" ---- */
    try {
      Interceptor.attach(A(0x183E3FF00), {
        onEnter: function (args) {
          this.self = args[0];
          this.resp = args[1];
          var n = 'n/a';
          if (!this.resp.isNull()) {
            n = safe(function () {
              var list = this.resp.add(0x18).readPointer();
              if (list.isNull()) return -1;
              return list.add(0x18).readS32();
            }, this);
          }
          send({ ev: 'ProcessGameVersions.in', game_versions: String(n) });
        },
        onLeave: function () {
          var matched = 'n/a';
          if (!this.self.isNull()) {
            matched = safe(function () { return this.self.add(0xa9).readU8(); }, this);
          }
          send({ ev: 'ProcessGameVersions.out', hasMatchedGameVersion: matched });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'ProcessGameVersions.detail', msg: String(e) }); }

    /* ---- ProcessClientCheckVersion : LE SEUL ecrivain de [this+0x90] ----
     * [this+0x90] = le VersionResponse recu (garde par build_version_ok).
     * IsVersionAcceptable() == ([this+0x90] != 0). Sans ce message, le
     * tutoriel reste bloque sur WaitUntilTrue(IsVersionAcceptable). */
    try {
      Interceptor.attach(A(0x183E3D970), {
        onEnter: function (args) {
          this.thisp = args[0];
          var msg = args[1];
          var fvr = 'null', api = 'n/a', build = 'n/a';
          if (!msg.isNull()) {
            var v = safe(function () { return msg.add(0x18).readPointer(); }, this);
            if (v && v.toString && v.toString() !== 'ERR' && !v.isNull()) {
              fvr = vaOf(v);
              api = safe(function () { return v.add(0x18).readU8(); }, this);
              build = safe(function () { return v.add(0x19).readU8(); }, this);
            } else { fvr = 'null'; }
          }
          var old = safe(function () { return this.thisp.add(0x90).readPointer().toString(); }, this);
          send({ ev: 'CheckVersion.in', front_version_response: fvr, api_version_ok: api,
                 build_version_ok: build, old_0x90: old });
        },
        onLeave: function () {
          var now = safe(function () { return this.thisp.add(0x90).readPointer().toString(); }, this);
          send({ ev: 'CheckVersion.out', new_0x90: now });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'ProcessClientCheckVersion', msg: String(e) }); }

    /* ---- IsVersionAcceptable() : verdict + champ [this+0x90] ---- */
    var lastAccept = null;
    try {
      Interceptor.attach(A(0x183E3CB40), {
        onEnter: function (args) { this.thisp = args[0]; },
        onLeave: function (rv) {
          var b = safe(function () { return rv.toUInt32() & 0xff; }, this);
          if (b !== lastAccept) {
            lastAccept = b;
            var p90 = safe(function () { return this.thisp.add(0x90).readPointer().toString(); }, this);
            send({ ev: 'IsVersionAcceptable', ret: b, field_0x90: p90 });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'IsVersionAcceptable', msg: String(e) }); }

    /* ---- WaitUntilTrue(Func<bool>) : QUEL predicat attend-on ?
     * Le delegate C# contient le pointeur de code de la methode a la cle.
     * On le resout, on le mappe sur une adresse d'analyse, et on s'attache
     * dynamiquement dessus pour logguer sa valeur AU CHANGEMENT.
     * -> si la sequence bloque, on voit precisement le predicat reste a 0. */
    var hookedPreds = {};

    function rdptr(p, off) {
      try { return p.add(off).readPointer(); } catch (e) { return null; }
    }
    function inModule(p) {
      if (p === null || p.isNull()) return false;
      return p.compare(M.base) >= 0 && p.compare(M.base.add(M.size)) < 0;
    }
    function vaOf(p) {
      // RVA + image de base d'analyse (0x180000000) -> adresse lisible dans nos dumps
      return '0x' + p.sub(BASE).add(IMG).toString(16);
    }
    function autoHookPred(target) {
      var key = target.toString();
      if (hookedPreds[key]) return;
      hookedPreds[key] = true;
      var last = null;
      try {
        Interceptor.attach(target, {
          onLeave: function (rv) {
            var b = safe(function () { return rv.toInt32(); });
            if (b !== last) { last = b; send({ ev: 'WAIT_PRED', pred_va: vaOf(target), ret: b }); }
          }
        });
        send({ ev: 'WAIT_PRED.hook', pred_va: vaOf(target) });
      } catch (e) {
        send({ ev: 'ERR', hook: 'wait_pred ' + vaOf(target), msg: String(e) });
      }
    }

    try {
      Interceptor.attach(A(0x183312920), {
        onEnter: function (args) {
          var func = args[0];
          if (func.isNull()) { send({ ev: 'WaitUntilTrue', pred: 'func=NULL' }); return; }
          var slot = 0;
          for (var off = 0x10; off <= 0x28; off += 8) {
            var v = rdptr(func, off);
            if (inModule(v)) { slot = off; autoHookPred(v); }
          }
          send({
            ev: 'WaitUntilTrue',
            code_slot: '0x' + slot.toString(16),
            p10: inModule(rdptr(func, 0x10)) ? vaOf(rdptr(func, 0x10)) : (rdptr(func, 0x10) ? rdptr(func, 0x10).toString() : 'null'),
            p18: inModule(rdptr(func, 0x18)) ? vaOf(rdptr(func, 0x18)) : (rdptr(func, 0x18) ? rdptr(func, 0x18).toString() : 'null'),
            p20: inModule(rdptr(func, 0x20)) ? vaOf(rdptr(func, 0x20)) : (rdptr(func, 0x20) ? rdptr(func, 0x20).toString() : 'null')
          });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'WaitUntilTrue', msg: String(e) }); }

    /* ---- predicats du tutoriel : on logge SEULEMENT au changement ---- */
    function hookBool(va, name) {
      var last = null;
      try {
        Interceptor.attach(A(va), {
          onLeave: function (retval) {
            var v = safe(function () { return retval.toInt32(); });
            if (v !== last) { last = v; send({ ev: 'PRED', fn: name, ret: v }); }
          }
        });
      } catch (e) { send({ ev: 'ERR', hook: name, msg: String(e) }); }
    }
    hookBool(0x183DF0740, 'Tutorial01.wait0');
    hookBool(0x183DF07B0, 'Tutorial01.wait1');
    hookBool(0x183DF29F0, 'Tutorial02.wait0');
    hookBool(0x183DF2A60, 'Tutorial02.wait1');
    hookBool(0x183DF41B0, 'BotMatch.wait0');
    hookBool(0x183DF4220, 'BotMatch.wait1');

    /* ================= COUCHE VISUELLE DES UNITES =================
     * But : comprendre pourquoi les unites existent dans la sim (cercle de
     * selection + barre de vie) mais n'ont PAS de modele 3D.
     * Offsets de champs (Unit) :
     *   0x0A8 CurrentRootMeshModel  (GameObject*)
     *   0x0D8 Events                (UnitStateEvent[])
     *   0x0E0 EventCollections      (IntKey<EventCollection>[])
     *   0x14C EntityId              (uint)
     *   0x090 _initialArmyId        (uint)
     * Un tableau managed : longueur @+0x18, donnees @+0x20.
     */
    var VIS = { created: 0, modelSet: 0, modelNull: 0, submesh: 0, submeshNull: 0,
                transitions: 0, initSim: 0, cosmetic: 0, takeSim: 0,
                viewT: 0, viewF: 0, procSim: 0, loadUnit: 0, finishLoad: 0,
                evtState: 0, unitStateEvt: 0, animState: 0, timeline: 0 };
    var visLogged = {};

    function rdU32(p, off) { try { return p.add(off).readU32(); } catch (e) { return -1; } }
    function rdPtr(p, off) { try { return p.add(off).readPointer(); } catch (e) { return null; } }
    function arrLen(p, off) {
      var a = rdPtr(p, off);
      if (!a || a.isNull()) return -1;
      try { return a.add(0x18).readS32(); } catch (e) { return -1; }
    }
    function unitInfo(u) {
      if (!u || u.isNull()) return null;
      var m = rdPtr(u, 0xA8);
      return {
        eid: rdU32(u, 0x14C),
        army: rdU32(u, 0x90),
        model: (m && !m.isNull()) ? m.toString() : null,
        events: arrLen(u, 0xD8),
        evcols: arrLen(u, 0xE0)
      };
    }
    function visLog(tag, o) {
      if (VIS[tag] === undefined) VIS[tag] = 0;
      VIS[tag]++;
      send({ ev: 'VIS', tag: tag, n: VIS[tag], info: o });
    }

    /* --- 1. creation d'une presentation d'unite (sim -> vue) --- */
    try {
      Interceptor.attach(A(0x183C0B6D0), {          // UnitPresentationFactory.CreateNewUnit(uint, buffers)
        onEnter: function (args) { this.eid = args[1].toInt32(); },
        onLeave: function (rv) {
          var o = unitInfo(rv);
          VIS.created++;
          var keep = VIS.created <= 40 || !o || o.events <= 0 || o.model === null;
          if (keep && !visLogged['c' + this.eid]) {
            visLogged['c' + this.eid] = 1;
            send({ ev: 'VIS.create', n: VIS.created, entity_id: this.eid, info: o });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'CreateNewUnit', msg: String(e) }); }

    /* --- 2. initialisation depuis la sim --- */
    try {
      Interceptor.attach(A(0x183BFB5E0), {          // Unit.InitializeForSim(staticData, uint entityId, buffers)
        onEnter: function (args) {
          VIS.initSim++;
          if (VIS.initSim <= 10) send({ ev: 'VIS.initSim', n: VIS.initSim, entity_id: args[2].toInt32(), unit: args[0].toString() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'InitializeForSim', msg: String(e) }); }

    /* --- 3. affectation du modele racine (LE point cle) --- */
    try {
      Interceptor.attach(A(0x183BFE110), {          // Unit.SetRootModelMesh(GameObject)
        onEnter: function (args) {
          var m = args[1];
          var isNull = m.isNull();
          if (isNull) VIS.modelNull++; else VIS.modelSet++;
          var eid = rdU32(args[0], 0x14C);
          var key = 'm' + eid;
          if (VIS.modelSet + VIS.modelNull <= 60 || !visLogged[key]) {
            visLogged[key] = 1;
            send({ ev: 'VIS.model', n: VIS.modelSet + VIS.modelNull, entity_id: eid,
                   army: rdU32(args[0], 0x90), model: isNull ? null : m.toString(),
                   is_null: isNull, total_set: VIS.modelSet, total_null: VIS.modelNull });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'SetRootModelMesh', msg: String(e) }); }

    /* --- 4. ajout de sous-maillages (parties du modele) --- */
    try {
      Interceptor.attach(A(0x183BFDC90), {          // Unit.AddSubmesh(GameObject)
        onEnter: function (args) {
          VIS.submesh++;
          var g = args[1];
          if (g.isNull()) VIS.submeshNull++;
          if (VIS.submesh <= 30) send({ ev: 'VIS.submesh', n: VIS.submesh, entity_id: rdU32(args[0], 0x14C), go: g.isNull() ? null : g.toString() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'AddSubmesh', msg: String(e) }); }

    /* --- 5. transitions d'etat (ce qui declenche les evenements/modele) --- */
    try {
      Interceptor.attach(A(0x183BFEF50), {          // Unit.HandleStateTransition(EntityState prev, EntityState new)
        onEnter: function (args) {
          VIS.transitions++;
          var prev = args[1].toInt32() & 0xffff, next = args[2].toInt32() & 0xffff;
          if (VIS.transitions <= 60) {
            send({ ev: 'VIS.state', n: VIS.transitions, entity_id: rdU32(args[0], 0x14C),
                   prev: prev, next: next, model: unitInfo(args[0]) ? (unitInfo(args[0]).model || null) : null });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'HandleStateTransition', msg: String(e) }); }

    /* --- 6. couleurs cosmetiques d'armee (resolution des cosmetiques) --- */
    try {
      Interceptor.attach(A(0x183C01700), {          // Unit.SetCosmeticArmyColors(IntKey<CosmeticItem>)
        onEnter: function (args) {
          VIS.cosmetic++;
          if (VIS.cosmetic <= 20) send({ ev: 'VIS.cosmetic', n: VIS.cosmetic, entity_id: rdU32(args[0], 0x14C), key: args[1].toString() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'SetCosmeticArmyColors', msg: String(e) }); }

    /* --- 7. prise dans le pool (avec les buffers sim) --- */
    try {
      Interceptor.attach(A(0x183BE89A0), {          // UnitPool.TakeForSim(uint entityId, buffers)
        onEnter: function (args) { this.eid = args[1].toInt32(); },
        onLeave: function (rv) {
          VIS.takeSim++;
          if (VIS.takeSim <= 20) {
            var o = unitInfo(rv);
            send({ ev: 'VIS.takeForSim', n: VIS.takeSim, entity_id: this.eid, info: o });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'TakeForSim', msg: String(e) }); }

    /* --- 8. boucle de synchro sim -> vue (compteur) --- */
    try {
      Interceptor.attach(A(0x183C08010), {          // UnitManager.ProcessSimulationUpdate(frames)
        onEnter: function (args) {
          VIS.procSim++;
          if (VIS.procSim % 500 === 0) send({ ev: 'VIS.procSim', n: VIS.procSim });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'ProcessSimulationUpdate', msg: String(e) }); }

    /* --- 9. chargement des prefabs d'unite depuis un deck --- */
    try {
      Interceptor.attach(A(0x183C07780), {          // UnitManager.LoadUnit(IntKey<UnitType>, SimDeck, uint armyId)
        onEnter: function (args) {
          VIS.loadUnit++;
          if (VIS.loadUnit <= 40) send({ ev: 'VIS.loadUnit', n: VIS.loadUnit, unit_type: args[1].toInt32(), a2: args[2].toString(), a3: args[3].toString(), a4: args[4].toString() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'LoadUnit', msg: String(e) }); }

    /* --- 10. fin de chargement d'un prefab (le message du log client) --- */
    try {
      Interceptor.attach(A(0x183C06930), {          // UnitManager.OnUnitFinishLoading(IntKey<UnitType>)
        onEnter: function (args) {
          VIS.finishLoad++;
          send({ ev: 'VIS.finishLoad', n: VIS.finishLoad, unit_type: args[1].toInt32() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'OnUnitFinishLoading', msg: String(e) }); }

    /* --- 11. verdict "visible depuis la camera" (culling) --- */
    try {
      Interceptor.attach(A(0x183BFD960), {          // Unit.IsViewableFrom(Camera)
        onEnter: function (args) { this.u = args[0]; },
        onLeave: function (rv) {
          var b = rv.toInt32() & 0xff;
          if (b) VIS.viewT++; else VIS.viewF++;
          var tot = VIS.viewT + VIS.viewF;
          if (tot <= 30 || tot % 1000 === 0) {
            send({ ev: 'VIS.viewable', n: tot, entity_id: rdU32(this.u, 0x14C),
                   ret: b, total_true: VIS.viewT, total_false: VIS.viewF });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'IsViewableFrom', msg: String(e) }); }

    /* --- 12. VRAIE chaine des transitions d'etat (les animations) ---
     * Mesure du 20/10 : Unit.HandleStateTransition (0x183BFEF50) n'est JAMAIS
     * appelee, alors que les modeles existent (VIS.model total_nonNull=41151).
     * Le desassemblage de UnitManager.ProcessSimulationUpdate (0x183C08010)
     * montre que le fan-out passe par
     *     EventRunner.TriggerStateEvents(Nullable<EntityState> from,
     *                                    EntityState to, bool isInitialize)
     * (0x183BD60F0) pour chaque "runner" concerne, puis par les methodes de
     * presentation de l'unite : TriggerStateEvents(EntityState) et
     * TriggerAnimationsForState(EntityState).
     * Si ces trois-la ne sont pas appelees non plus, l'etat de simulation ne
     * change jamais cote vue (et la, ce n'est plus un probleme de prefab).
     */
    try {
      Interceptor.attach(A(0x183BD60F0), {   // EventRunner.TriggerStateEvents
        onEnter: function (args) {
          VIS.evtState++;
          if (VIS.evtState <= 200) {
            send({ ev: 'VIS.evtState', n: VIS.evtState,
                   to: args[2].toInt32() & 0xffff, init: args[3].toInt32() & 0xff,
                   from_raw: args[1].toString() });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'EventRunner.TriggerStateEvents', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183C020C0), {   // Unit.TriggerStateEvents(EntityState)
        onEnter: function (args) {
          VIS.unitStateEvt++;
          if (VIS.unitStateEvt <= 200) {
            send({ ev: 'VIS.unitStateEvt', n: VIS.unitStateEvt,
                   entity_id: rdU32(args[0], 0x14C), state: args[1].toInt32() & 0xffff });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'Unit.TriggerStateEvents', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183C01A00), {   // Unit.TriggerAnimationsForState(EntityState)
        onEnter: function (args) {
          VIS.animState++;
          if (VIS.animState <= 200) {
            send({ ev: 'VIS.animState', n: VIS.animState,
                   entity_id: rdU32(args[0], 0x14C), state: args[1].toInt32() & 0xffff,
                   info: unitInfo(args[0]) });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'TriggerAnimationsForState', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183C02BD0), {   // Unit.TriggerTimelineEvent(IntKey<PresentationLabel>)
        onEnter: function (args) {
          VIS.timeline++;
          if (VIS.timeline <= 120) {
            send({ ev: 'VIS.timeline', n: VIS.timeline,
                   entity_id: rdU32(args[0], 0x14C), label: args[1].toInt32() });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'TriggerTimelineEvent', msg: String(e) }); }

    /* --- resume periodique --- */
    setInterval(function () {
      send({ ev: 'VIS.summary', n: VIS.created, modelSet: VIS.modelSet, modelNull: VIS.modelNull,
             submesh: VIS.submesh, submeshNull: VIS.submeshNull, transitions: VIS.transitions,
             procSim: VIS.procSim, viewT: VIS.viewT, viewF: VIS.viewF,
             evtState: VIS.evtState, unitStateEvt: VIS.unitStateEvt,
             animState: VIS.animState, timeline: VIS.timeline,
             loadUnit: VIS.loadUnit, finishLoad: VIS.finishLoad });
    }, 20000);

    /* ================= CHAINE IA (cause du crash aiprogram.dll) =================
     * Messages client observes :
     *   "AI profile 1 does not have ai tuning assigned"
     *   "AI profile for army 1 does not exist"
     * AIProfile (champs instance) :
     *   0x18 Enable (bool) | 0x1C GameMode (int) | 0x20 Name (string*)
     *   0x28 AIConfigDefinition* | 0x30 AIFuzzyTuning*
     */
    var AI = { activeProfile: 0, ruleData: 0, reqProfile: 0, flatbuf: 0, addAI: 0,
               hostGame: 0, localAI: 0, name: 0, hasDebug: 0, initForGame: 0 };

    function aiProfileInfo(p) {
      if (!p || p.isNull()) return null;
      var nameP = rdPtr(p, 0x20);
      var cfgP = rdPtr(p, 0x28);
      var tunP = rdPtr(p, 0x30);
      return {
        enable: safe(function () { return p.add(0x18).readU8(); }),
        game_mode: rdU32(p, 0x1C),
        name: (nameP && !nameP.isNull()) ? il2str(nameP) : null,
        config_def: (cfgP && !cfgP.isNull()) ? cfgP.toString() : null,
        tuning: (tunP && !tunP.isNull()) ? tunP.toString() : null,
        tuning_is_null: !(tunP && !tunP.isNull())
      };
    }

    try {
      Interceptor.attach(A(0x183B93B80), {         // AIManager.ActiveAIProfile(uint armyId)
        onEnter: function (args) { this.army = args[1].toInt32(); },
        onLeave: function (rv) {
          AI.activeProfile++;
          send({ ev: 'AI.activeProfile', n: AI.activeProfile, army_id: this.army,
                 profile: rv.isNull() ? null : rv.toString(), info: aiProfileInfo(rv) });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'ActiveAIProfile', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B96720), {         // AIManager.UpdateAIRuleData(uint armyId, AIFuzzyTuning)
        onEnter: function (args) {
          AI.ruleData++;
          var t = args[2];
          send({ ev: 'AI.updateRuleData', n: AI.ruleData, army_id: args[1].toInt32(),
                 tuning: t.isNull() ? null : t.toString(), tuning_is_null: t.isNull() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'UpdateAIRuleData', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B98580), {         // AIManager.RequestAIWithProfile(handle, uint armyId, uint seq)
        onEnter: function (args) {
          AI.reqProfile++;
          send({ ev: 'AI.requestWithProfile', n: AI.reqProfile, handle: args[1].toString(),
                 army_id: args[2].toInt32(), seq: args[3].toInt32() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'RequestAIWithProfile', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B94650), {         // AIManager.BuildFlatBuffer(builder, AIFuzzyTuning)
        onEnter: function (args) {
          AI.flatbuf++;
          var t = args[2];
          if (AI.flatbuf <= 30) send({ ev: 'AI.buildFlatBuffer', n: AI.flatbuf, tuning: t.isNull() ? null : t.toString(), tuning_is_null: t.isNull() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'BuildFlatBuffer', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B98730), {         // AIManager.OnAddAI(handle, deck, cosmetics, AIType, uint armyId, uint seq)
        onEnter: function (args) {
          AI.addAI++;
          send({ ev: 'AI.onAddAI', n: AI.addAI, handle: args[1].toString(), deck: args[2].toString(),
                 cosmetics: args[3].toString(), aitype: args[4].toInt32(),
                 army_id: args[5].toInt32(), seq: args[6].toInt32() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'OnAddAI', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B98830), {         // AIManager.AIHostGame(...)
        onEnter: function (args) {
          AI.hostGame++;
          send({ ev: 'AI.hostGame', n: AI.hostGame, p1: args[1].toString(), p2: args[2].toString(),
                 p3: args[3].toString(), p4: args[4].toString(), p5: args[5].toString(), p6: args[6].toString() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'AIHostGame', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B99170), {         // AIManager.AddLocalAI(...)
        onEnter: function (args) {
          AI.localAI++;
          send({ ev: 'AI.addLocalAI', n: AI.localAI, p1: args[1].toString(), p2: args[2].toString(),
                 p3: args[3].toString(), p4: args[4].toString(), p5: args[5].toString() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'AddLocalAI', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183E1C490), {         // AIProfile.GetName() -> string
        onLeave: function (rv) {
          AI.name++;
          if (AI.name <= 40) send({ ev: 'AI.profileName', n: AI.name, profile: this.p ? this.p.toString() : '?',
                                    name: rv.isNull() ? null : il2str(rv) });
        },
        onEnter: function (args) { this.p = args[0]; }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'AIProfile.GetName', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B93D20), {         // AIManager.HasDebugAIProfile(uint armyId)
        onEnter: function (args) { this.army = args[1].toInt32(); },
        onLeave: function (rv) {
          AI.hasDebug++;
          if (AI.hasDebug <= 30) send({ ev: 'AI.hasDebugProfile', n: AI.hasDebug, army_id: this.army, ret: rv.toInt32() & 0xff });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'HasDebugAIProfile', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B97090), {         // AIManager.InitForGame(Simulation, ServiceManager)
        onEnter: function (args) {
          AI.initForGame++;
          send({ ev: 'AI.initForGame', n: AI.initForGame, sim: args[1].toString(), svc: args[2].toString() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'InitForGame', msg: String(e) }); }

    try {
      Interceptor.attach(A(0x183B93E30), {         // AIManager.ActiveAIProfileId(uint armyId) -> IntKey
        onEnter: function (args) {
          send({ ev: 'AI.activeProfileId', army_id: args[1].toInt32() });
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'ActiveAIProfileId', msg: String(e) }); }

    /* --- 12. boite englobante du rendu : la maille existe-t-elle ? ---
     * Bounds (24 octets) est retourne par pointeur cache -> args[1] = tampon.
     * center = 3 floats @+0, size = 3 floats @+12. */
    try {
      Interceptor.attach(A(0x183BFFCF0), {         // Unit.GetCompositeRenderMeshBoundingBox()
        onEnter: function (args) { this.u = args[0]; this.ret = args[1]; },
        onLeave: function () {
          var eid = rdU32(this.u, 0x14C);
          var key = 'bb' + eid;
          var c = null, s = null;
          try {
            c = [this.ret.readFloat(), this.ret.add(4).readFloat(), this.ret.add(8).readFloat()];
            s = [this.ret.add(12).readFloat(), this.ret.add(16).readFloat(), this.ret.add(20).readFloat()];
          } catch (e) { s = null; }
          if (!visLogged[key] || VIS.created <= 10) {
            visLogged[key] = 1;
            send({ ev: 'VIS.bounds', entity_id: eid, size: s, center: c,
                   empty: s ? (s[0] === 0 && s[1] === 0 && s[2] === 0) : null });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'GetCompositeRenderMeshBoundingBox', msg: String(e) }); }

    /* --- 13. lecture du modele courant (combien de fois non nul ?) --- */
    var CG = { n: 0, nonNull: 0, null: 0 };
    try {
      Interceptor.attach(A(0x180846110), {         // Unit.get_CurrentRootMeshModel()
        onLeave: function (rv) {
          CG.n++;
          if (rv.isNull()) CG.null++; else CG.nonNull++;
          if (CG.n <= 20 || CG.n % 200 === 0) {
            send({ ev: 'VIS.getModel', n: CG.n, model: rv.isNull() ? null : rv.toString(),
                   total_nonNull: CG.nonNull, total_null: CG.null });
          }
        }
      });
    } catch (e) { send({ ev: 'ERR', hook: 'get_CurrentRootMeshModel', msg: String(e) }); }

    /* --- 14. deblocage total (optionnel, demande par le pilote) -----------
     * Le client a prevu la variable de debug VariableRegister.UnlockAllUnits
     * (get_UnlockAllUnits 0x180708550, consommee par
     * DebugInventoryServiceUIController.OnUnlockAllUnitsChanged), mais rien
     * dans le protocole serveur ne permet de la basculer. Hors-Steam, deux
     * verrous suffisent a tout bloquer :
     *   - unites   : bit 4 (Owned) de AccountService.GetUnitUnlockedFlags
     *                (0x183E2E320), qui vient de SteamInventory.IsOwned ;
     *   - cosmetiques : SelectCosmeticItemModel.CacheEntitlementData
     *                (0x183B69790) met Owned = SteamInventory.IsOwned(...).
     * On force donc les deux reponses. Le driver l'active avec
     * script.post({type:'unlock'}) (env BA_UNLOCK=1 dans ba_trace.mjs).
     */
    var debloque = false;
    function installerDeblocage() {
      if (debloque) return;
      debloque = true;
      try {
        Interceptor.attach(A(0x183E2E320), {       // GetUnitUnlockedFlags
          onLeave: function (rv) { rv.replace(0xF); }   // Cheat|Free|Owned|InRotation
        });
        send({ ev: 'UNLOCK', hook: 'AccountService.GetUnitUnlockedFlags',
               mode: 'flags=0xF (toutes les unites)' });
      } catch (e) { send({ ev: 'ERR', hook: 'deblocage unites', msg: String(e) }); }
      try {
        Interceptor.attach(A(0x183E86920), {       // SteamInventory.IsOwned
          onLeave: function (rv) { rv.replace(1); }
        });
        send({ ev: 'UNLOCK', hook: 'SteamInventory.IsOwned',
               mode: 'toujours vrai (cosmetiques + entitlements)' });
      } catch (e) { send({ ev: 'ERR', hook: 'deblocage cosmetiques', msg: String(e) }); }
    }
    recv(function (m) {
      if (m && m.type === 'unlock') installerDeblocage();
    });

    send({ ev: 'ready', hooks: HOOKS.length + CASES.length + 2 + 6 + 11 + 11 + 2 });
  }

  try { boot(); } catch (e) { send({ ev: 'FATAL', msg: String(e), stack: e.stack }); }
})();
