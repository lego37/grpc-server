/*
 * ba_timeline.js - combien de timelines le client enregistre-t-il, et a quelle
 * frequence les fait-il avancer ?
 *
 * Piste : le poser du QG et les animations de creation d'unite sont des
 * timelines. `TimelineSystem` les pilote (OnRegisterTimeline -> liste
 * `[this+0x10]`, puis LateUpdate -> TrySyncTimelineSpeedToTimeScale). Si la
 * liste est vide en 1re partie (signal d'enregistrement perdu) et remplie en
 * 2e partie, les timelines restent sur leur image 0 : pod en l'air, unites a
 * l'echelle 0 = invisibles.
 *
 * Offsets verifies dans le desassemblage :
 *   TimelineSystem+0x10 = List<ActiveTimeline> ; +0x18 = Count (int32)
 *
 *   node analysis/frida_run.mjs analysis/ba_timeline.js frontemu/frida_timeline.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let nLate = 0;
let nSetTime = 0;
let nEval = 0;
let lastCount = -1;
let lastLog = 0;

function hook(rva, label, cb) {
  try {
    Interceptor.attach(BASE.add(rva), cb);
    send({ ev: 'INFO', msg: 'hook ' + label + ' ok' });
  } catch (e) {
    send({ ev: 'INFO', msg: 'hook KO ' + label + ' : ' + e.message });
  }
}

/* nombre de timelines enregistrees */
hook(0x3c506f0, 'TimelineSystem.LateUpdate', {
  onEnter(args) {
    nLate++;
    const t = Date.now();
    if (t - lastLog < 500) return;
    lastLog = t;
    let count = -1;
    try {
      const list = args[0].add(0x10).readPointer();
      if (!list.isNull()) count = list.add(0x18).readS32();
    } catch (e) { }
    send({ ev: 'TL', t: t, n: nLate, count: count, setTime: nSetTime,
           eval: nEval });
    lastCount = count;
  }
});

hook(0x3c50860, 'TimelineSystem.OnRegisterTimeline', {
  onEnter(args) {
    send({ ev: 'REG', t: Date.now() });
  }
});

/* la timeline est-elle acceptee pour le pilotage par le temps de presentation ? */
hook(0x3c50d20, 'TimelineSystem.IsValidTimelineForTimeScaling', {
  onLeave(retval) {
    let ok = null;
    try { ok = retval.toInt32() & 0xff; } catch (e) { }
    send({ ev: 'VALID', t: Date.now(), ok: ok });
  }
});

hook(0x50dd870, 'PlayableDirector.Play(asset)', {
  onEnter(args) {
    let asset = '0';
    try { asset = args[1].toString(); } catch (e) { }
    send({ ev: 'PLAY', t: Date.now(), asset: asset });
  }
});

hook(0x50ddf60, 'PlayableDirector.Play()', {
  onEnter() { send({ ev: 'PLAY0', t: Date.now() }); }
});

hook(0x50ddd00, 'PlayableDirector.set_time', {
  onEnter() { nSetTime++; }
});

hook(0x50ddeb0, 'PlayableDirector.Evaluate', {
  onEnter() { nEval++; }
});

hook(0x50ddbe0, 'PlayableDirector.SetGenericBinding', {
  onEnter(args) {
    let b = '0';
    try { b = args[2].toString(); } catch (e) { }
    send({ ev: 'BIND', t: Date.now(), obj: b });
  }
});

send({ ev: 'INFO', msg: 'ba_timeline pret, GameAssembly ' + BASE });
