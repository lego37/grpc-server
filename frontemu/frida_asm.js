/*
 * frida_asm.js - troisieme type de trace : les ACTIONS EN ASSEMBLEUR,
 * horodatees a la milliseconde.
 *
 * Objectif : comparer ce que le jeu est programme pour faire (le desassemblage,
 * qui ne s'execute pas) avec ce qu'il execute reellement quand on lui envoie un
 * protocole donne.
 *
 * ---------------------------------------------------------------------------
 * v2 (20/10) : STALKER N'EST PLUS LE MODE PAR DEFAUT. Il faisait planter le
 * jeu en ~1 seconde (exception "single-step" levee dans un thread Unity bloque
 * sur WaitOnAddress, cf. README_FR.md section "traceur ASM"). Le mode par
 * defaut est maintenant :
 *
 *   MODE HOOKS (sur, par defaut)
 *     Une ligne ASM par appel de fonction surveillee :
 *       ASM { t, tid, dt, fn, caller, a:[args], ret }
 *     -> entree horodatee a la ms, duree, appelant, arguments, valeur de
 *        retour. C'est de l'assembleur "au niveau action" : on voit quelle
 *        fonction du jeu s'execute, depuis ou, avec quoi, et ce qu'elle rend.
 *     -> installable a chaud : les adresses GameAssembly sont resolues en
 *        RVA + base des que le module est charge (il ne l'est pas au
 *        demarrage : c'est ce qui produisait les ASMHOOKERR).
 *     -> option "disasm": n  : emet une fois les n premieres instructions de
 *        la fonction (ASMDIS) : le desassemblage REELLEMENT execute.
 *
 *   MODE SOMMAIRE (Stalker) : desactive par defaut, cf. cfg.stalker.
 *     Toutes les 500 ms, la liste des fonctions appelees pendant la fenetre.
 *     Ligne ASMSUM { t, dt, rows: [[module+0xoff, n], ...] }.
 *     ATTENTION : sur ce jeu, suivre les threads fait planter le processus
 *     (single-step). Ne l'activer qu'en knowledge de cause, jamais sur le
 *     thread principal, et de preference apres le chargement d'une partie.
 *
 * Plus, dans tous les cas :
 *   ASMCRASH { t, type, code, tid, instr, address, bt }  -> exception non
 *      traitee vue par Frida (c'est ce qui manquait pour le crash sauvage du
 *      1v1 : Unity n'ecrit rien dans Player.log).
 *   ASMFOLLOW { t, tid }  -> un thread vient d'etre instrumente (Stalker).
 *
 * Les evenements sont emis par send() et ecrits en JSONL par ba_trace_asm.mjs,
 * qui reecrit t en HH:MM:SS.mmm et remplace les module+0xoff par le nom de la
 * methode (index analysis/names_index.tsv).
 */
'use strict';

const IMG = 0x180000000;            // base d'analyse (il2cpp.json)
const MODULES_INTERESSANTS = ['GameAssembly.dll', 'Simulation.dll',
                              'aiprogram.dll', 'UnityPlayer.dll', 'aipath.dll'];
/* Modules executes sans instrumentation quand le Stalker est actif. */
const MODULES_EXCLUS = [
  'ntdll.dll', 'KERNEL32.DLL', 'KERNELBASE.dll', 'user32.dll', 'gdi32.dll',
  'msvcrt.dll', 'ucrtbase.dll', 'combase.dll', 'ole32.dll', 'rpcrt4.dll',
  'd3d11.dll', 'dxgi.dll', 'nvwgf2umx.dll', 'nvcuda.dll', 'amdxc64.dll',
  'UnityPlayer.dll', 'mono-2.0-bdwgc.dll', 'WinTypes.dll', 'sechost.dll',
  'bcrypt.dll', 'crypt32.dll', 'ws2_32.dll', 'mswsock.dll', 'dnsapi.dll',
  'physx3_x64.dll', 'PhysX3Common_x64.dll', 'PhysX3Cooking_x64.dll',
  'PxFoundation_x64.dll', 'PxPvdSDK_x64.dll', 'AudioPluginMsHRTF.dll',
  'fmod.dll', 'fmodstudio.dll', 'steam_api64.dll', 'GameOverlayRenderer64.dll',
];
const FLUSH_MS = 500;
const MAX_THREADS = 24;
const MAX_LIGNES_DEFAUT = 5000;     // par hook, avant ASMQUIET

const t0 = Date.now();
function now() { return Date.now(); }

/* ---------------------------------------------------------------- adresses */
const cacheRel = new Map();
function rel(p) {
  if (p === null || p === undefined) return null;
  try {
    const s = p.toString();
    const hit = cacheRel.get(s);
    if (hit !== undefined) return hit;
    const m = Process.findModuleByAddress(p);
    const r = m ? (m.name + '+0x' + p.sub(m.base).toString(16))
                : (s.startsWith('0x') ? s : ('0x' + s));
    if (cacheRel.size < 200000) cacheRel.set(s, r);
    return r;
  } catch (e) {
    return String(p);
  }
}

function moduleBase(nom) {
  try {
    const m = Process.findModuleByName(nom);
    return m ? m.base : null;
  } catch (e) { return null; }
}

/* Frida 17 a bouge les API d'exports (Module.getExportByName a disparu de
 * l'objet global au profit de Module.getGlobalExportByName / methodes
 * d'instance). On essaie toutes les formes connues. */
function adresseExport(mod, nom) {
  const essais = [
    function () { return Module.getExportByName(mod, nom); },
    function () { return Module.findExportByName(mod, nom); },
    function () { return Module.getGlobalExportByName(nom); },
    function () { return Process.getModuleByName(mod).getExportByName(nom); },
    function () { return Process.getModuleByName(mod).findExportByName(nom); },
  ];
  let dernier = null;
  for (const f of essais) {
    try {
      const r = f();
      if (r !== null && r !== undefined) return { p: r };
    } catch (e) { dernier = e; }
  }
  return { err: 'export introuvable: ' + nom +
                (dernier ? ' (' + dernier.message + ')' : '') };
}

/* spec = { va: "0x183E2E320" }        (build 37822, base 0x180000000)
 *      | { module: "KERNEL32.DLL", off: "0x1A2B" }
 *      | { module: "USER32.dll", export: "DispatchMessageW" }
 * -> { p: NativePointer } | { attente: true } | { err: "..." } */
function resoudreSpec(spec) {
  if (spec.export) {
    const b = spec.module ? moduleBase(spec.module) : null;
    if (!b) return { attente: true };
    return adresseExport(spec.module, spec.export);
  }
  const nomModule = spec.module || 'GameAssembly.dll';
  const base = moduleBase(nomModule);
  if (!base) return { attente: true };
  if (spec.module) return { p: base.add(Number(spec.off)) };
  const va = Number(spec.va !== undefined ? spec.va : spec.address);
  return { p: base.add(va - IMG) };
}

/* Une adresse est "attaquable" si elle est mappee et executable : evite les
 * "access violation accessing 0x183e2e320" qu'on avait en attachant avant le
 * chargement de GameAssembly.dll. */
function estExecutable(p) {
  try {
    const r = Process.findRangeByAddress(p);
    return !!(r && r.protection && r.protection.indexOf('x') >= 0);
  } catch (e) { return false; }
}

/* --------------------------------------------------------- gestion du crash */
let stalkerActif = false;
try {
  Process.setExceptionHandler(function (details) {
    let bt = [];
    try {
      bt = Thread.backtrace(details.context, Backtracer.ACCURATE)
                 .slice(0, 28).map(rel);
    } catch (e) { bt = ['<backtrace indisponible: ' + e + '>']; }
    let instr = null, tid = null;
    try { instr = rel(details.context.pc); } catch (e) {}
    try { tid = Process.getCurrentThreadId(); } catch (e) {}
    send({
      ev: 'ASMCRASH',
      t: now(),
      type: details.type,
      code: details.code !== undefined ? details.code : null,
      tid: tid,
      instr: instr,
      address: rel(details.address),
      stalker: stalkerActif,
      /* single-step = piège du Stalker qui a fui : c'est LA signature du
       * plantage de la v1. */
      hint: details.type === 'single-step'
        ? (stalkerActif ? 'trap Stalker (desactiver stalker)' : 'trap TF sans Stalker')
        : null,
      memory: details.memory ? { op: details.memory.operation,
                                 addr: rel(details.memory.address) } : null,
      bt: bt,
    });
    return false;                 // on journalise, on ne masque pas le crash
  });
  send({ ev: 'ASMINIT', t: now(), pid: Process.id, arch: Process.arch,
         pointerSize: Process.pointerSize, agent: 2 });
} catch (e) {
  send({ ev: 'ASMERR', t: now(), step: 'setExceptionHandler', msg: String(e) });
}

/* ------------------------------------------------------ mode 2 : hooks cibles */
let nbHooks = 0;
let enAttente = [];                // specs pas encore resolvables
const dejaVus = new Set();         // cle de spec -> installe / en attente signale

function cleDe(spec) {
  if (spec.va !== undefined) return 'va:' + spec.va;
  if (spec.export) return (spec.module || '') + '!' + spec.export;
  return spec.module + ':' + spec.off;
}

function disasm(p, n, nom) {
  const out = [];
  let cur = p;
  for (let i = 0; i < n; i++) {
    try {
      const ins = Instruction.parse(cur);
      out.push(cur.sub(p).toString(16) + ': ' + ins.mnemonic +
               (ins.opStr ? ' ' + ins.opStr : ''));
      cur = ins.next;
    } catch (e) { out.push('<stop: ' + e + '>'); break; }
  }
  send({ ev: 'ASMDIS', t: now(), fn: nom, at: rel(p), code: out });
}

function hook(spec) {
  const nom = spec.name || spec.export || rel(ptr(spec.va || spec.off));
  const r = resoudreSpec(spec);
  if (r.attente) {
    /* module pas encore charge : on reessaiera (cf. timer d'attente). */
    const k = cleDe(spec);
    if (!dejaVus.has(k + '#wait')) {
      dejaVus.add(k + '#wait');
      send({ ev: 'ASMHOOKWAIT', t: now(), fn: nom,
             module: spec.module || 'GameAssembly.dll',
             msg: 'module pas encore charge, mise en attente' });
    }
    return false;
  }
  if (r.err) {
    send({ ev: 'ASMHOOKERR', t: now(), fn: nom, msg: r.err });
    return true;
  }
  const p = r.p;
  if (!estExecutable(p)) {
    send({ ev: 'ASMHOOKERR', t: now(), fn: nom, at: rel(p),
           msg: 'adresse non executable' });
    return true;                   // ne pas reessayer indefiniment
  }
  const maxLignes = spec.max >>> 0 || MAX_LIGNES_DEFAUT;
  const nArgs = spec.args === undefined ? 2 : (spec.args | 0);
  const captureRet = spec.ret !== undefined ? spec.ret : 'int';
  const surEntree = spec.enter === true;
  let lignes = 0;
  try {
    Interceptor.attach(p, {
      onEnter: function (args) {
        this.t = now();
        this.tid = Process.getCurrentThreadId();
        this.appelant = this.returnAddress ? rel(this.returnAddress) : null;
        if (nArgs > 0) {
          this.a = [];
          for (let i = 0; i < nArgs; i++) {
            try { this.a.push(args[i].toString()); } catch (e) { this.a.push(null); }
          }
        }
        /* "enter": true -> on voit les appels qui ne rendent JAMAIS la main
         * (c'est comme ca qu'on a identifie le blocage de simulation). */
        if (surEntree && lignes < maxLignes) {
          const ev = { ev: 'ASMENTER', t: this.t, tid: this.tid, fn: nom,
                       caller: this.appelant };
          if (this.a) ev.a = this.a;
          send(ev);
        }
      },
      onLeave: function (rv) {
        if (lignes >= maxLignes) return;
        lignes++;
        let r = null;
        if (captureRet) {
          try {
            if (captureRet === 'int') r = rv.toInt32();
            else if (captureRet === 'bool') r = rv.toInt32() !== 0;
            else if (captureRet === 'u64') r = rv.toUInt64().toString();
            else r = rv.toString();
          } catch (e) { r = '<err>'; }
        }
        const ev = { ev: 'ASM', t: this.t, tid: this.tid,
                     dt: now() - this.t, fn: nom, caller: this.appelant,
                     ret: r };
        if (this.a) ev.a = this.a;
        send(ev);
        if (lignes === maxLignes) {
          send({ ev: 'ASMQUIET', t: now(), fn: nom, max: maxLignes });
        }
      },
    });
    nbHooks++;
    send({ ev: 'ASMHOOK', t: now(), fn: nom, at: rel(p) });
    if (spec.disasm) disasm(p, spec.disasm | 0, nom);
    return true;
  } catch (e) {
    send({ ev: 'ASMHOOKERR', t: now(), fn: nom, at: rel(p), msg: String(e) });
    return true;
  }
}

/* Reessaie les specs en attente tant que leur module n'est pas la.
 * C'est ce qui remplace l'ancien echec immediat au demarrage du jeu. */
function installer(spec) {
  return spec._trigger ? trigger(spec) : hook(spec);
}

let essais = 0;
const timerAttente = setInterval(function () {
  if (!enAttente.length) return;
  essais++;
  const reste = [];
  for (const spec of enAttente) {
    if (!installer(spec)) reste.push(spec);
  }
  enAttente = reste;
  if (enAttente.length && essais % 40 === 0) {      // toutes les 10 s
    send({ ev: 'ASMHOOKWAIT', t: now(), restant: enAttente.length,
           essais: essais });
  }
}, 250);

/* -------------------------------------------------- mode 1 : sommaire Stalker */
let compteur = new Map();
let fenetre = now();
let suivis = new Set();
let exclu = false;
let timerSummary = null;

function exclureBruit() {
  if (exclu) return;
  exclu = true;
  for (const n of MODULES_EXCLUS) {
    try {
      const m = Process.findModuleByName(n);
      if (m) Stalker.exclude(m);
    } catch (e) {}
  }
}

function flushSummary() {
  const t = now();
  if (compteur.size) {
    const rows = [];
    for (const [k, n] of compteur) rows.push([k, n]);
    compteur = new Map();
    send({ ev: 'ASMSUM', t: t, dt: t - fenetre, rows: rows });
  }
  fenetre = t;
}

function suivre(tid) {
  if (suivis.has(tid)) return;
  if (suivis.size >= MAX_THREADS) {
    send({ ev: 'ASMSKIP', t: now(), tid: tid, why: 'MAX_THREADS' });
    return;
  }
  exclureBruit();
  try {
    Stalker.follow(tid, {
      events: { call: true },
      onCallSummary: function (summary) {
        for (const addr in summary) {
          let p;
          try { p = ptr(addr); } catch (e) { continue; }
          const m = Process.findModuleByAddress(p);
          if (!m) continue;
          if (MODULES_INTERESSANTS.indexOf(m.name) < 0 &&
              MODULES_INTERESSANTS.indexOf('*') < 0) continue;
          const k = m.name + '+0x' + p.sub(m.base).toString(16);
          compteur.set(k, (compteur.get(k) || 0) + summary[addr]);
        }
      },
    });
    suivis.add(tid);
    send({ ev: 'ASMFOLLOW', t: now(), tid: tid });
  } catch (e) {
    send({ ev: 'ASMERR', t: now(), step: 'follow ' + tid, msg: String(e) });
  }
}

function demarrerStalker(cfg) {
  if (stalkerActif) return;
  stalkerActif = true;
  send({ ev: 'ASMWARN', t: now(),
         msg: 'Stalker actif : risque de plantage single-step sur ce jeu' });
  timerSummary = setInterval(flushSummary, FLUSH_MS);
  const delai = cfg.stalkerDelayMs === undefined ? 15000 : (cfg.stalkerDelayMs | 0);
  setTimeout(function () {
    if (cfg.followThreads && cfg.followThreads.length) {
      cfg.followThreads.forEach(function (tid) { suivre(tid | 0); });
    } else if (cfg.followAll) {
      Process.enumerateThreads().forEach(function (th) { suivre(th.id); });
    }
    send({ ev: 'ASMREADY', t: now(), hooks: nbHooks, threads: suivis.size,
           stalker: true });
  }, delai);
}

function arreter() {
  for (const tid of suivis) {
    try { Stalker.unfollow(tid); } catch (e) {}
  }
  suivis.clear();
  if (timerSummary) clearInterval(timerSummary);
  flushSummary();
}

/* Un declencheur : on instrumente le thread qui execute cette fonction (le
 * thread de simulation, par exemple), sans avoir a deviner son id. */
function trigger(spec) {
  const nom = spec.name || spec.export || '?';
  const r = resoudreSpec(spec);
  if (r.attente) {
    const k = cleDe(spec);
    if (!dejaVus.has(k + '#wait')) {
      dejaVus.add(k + '#wait');
      send({ ev: 'ASMHOOKWAIT', t: now(), fn: 'trigger:' + nom,
             module: spec.module || 'GameAssembly.dll',
             msg: 'module pas encore charge, mise en attente' });
    }
    return false;
  }
  if (r.err) {
    send({ ev: 'ASMHOOKERR', t: now(), fn: 'trigger:' + nom, msg: r.err });
    return true;
  }
  const p = r.p;
  if (!estExecutable(p)) {
    send({ ev: 'ASMHOOKERR', t: now(), fn: 'trigger:' + nom, at: rel(p),
           msg: 'adresse non executable' });
    return true;
  }
  try {
    Interceptor.attach(p, {
      onEnter: function () {
        const tid = Process.getCurrentThreadId();
        send({ ev: 'ASMTRIGGER', t: now(), fn: nom, tid: tid });
        if (spec.follow !== false) {
          if (!stalkerActif) demarrerStalker({ followAll: false });
          suivre(tid);
        }
      },
    });
    send({ ev: 'ASMHOOK', t: now(), fn: 'trigger:' + nom, at: rel(p) });
  } catch (e) {
    send({ ev: 'ASMHOOKERR', t: now(), fn: 'trigger:' + nom, at: rel(p),
           msg: String(e) });
  }
  return true;
}

rpc.exports = {
  suivre: function (tid) { suivre(tid); },
  suivreTout: function () { demarrerStalker({ followAll: true, stalkerDelayMs: 0 }); },
  stop: function () { arreter(); },
  config: function (c) {
    c = c || {};
    if (c.modules && c.modules.length) {
      MODULES_INTERESSANTS = c.modules;
      send({ ev: 'ASMMODULES', t: now(), modules: MODULES_INTERESSANTS });
    }
    if (c.hooks) {
      c.hooks.forEach(function (h) {
        if (!installer(h)) enAttente.push(h);
      });
    }
    if (c.triggers) {
      c.triggers.forEach(function (t) {
        const spec = Object.assign({}, t, { _trigger: true });
        if (!installer(spec)) enAttente.push(spec);
      });
    }
    /* Stalker : UNIQUEMENT si demande explicitement. */
    if (c.stalker === true) demarrerStalker(c);
    else {
      send({ ev: 'ASMREADY', t: now(), hooks: nbHooks, threads: 0,
             stalker: false, enAttente: enAttente.length });
    }
    return { hooks: nbHooks, enAttente: enAttente.length,
             stalker: stalkerActif };
  },
};
