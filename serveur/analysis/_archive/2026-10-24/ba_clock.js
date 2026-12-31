/*
 * ba_clock.js - lecture directe de l'HORLOGE DE PRESENTATION en cours de partie.
 *
 * `PresentationTime.Update` est inlne par IL2CPP (aucun appel observable), mais
 * `TimelineSystem` garde une reference `IPresentationTime` a [this + 0x20]
 * (cf. TimelineSystem.OnRegisterTimeline 0x3C50860 : mov r8, [rsi+0x20]).
 * `TimelineSystem.LateUpdate` (0x3C506F0) tourne a chaque frame : on y recupere
 * le pointeur, puis on echantillonne les champs :
 *
 *   +0x10 TimeScale        +0x14 Now               +0x18 NowUnmodified
 *   +0x1c Delta            +0x20 DeltaUnmodified
 *
 * Aucun appel il2cpp : uniquement des lectures memoire (immunise contre les
 * access violations de il2cpp_runtime_invoke).
 *
 *   node analysis/frida_run.mjs analysis/ba_clock.js frontemu/frida_clock.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let pt = null;
let nLate = 0;

function rf(p, off) {
  try { return p.add(off).readFloat(); } catch (e) { return null; }
}

function hook(rva, label, cb) {
  try {
    Interceptor.attach(BASE.add(rva), cb);
    send({ ev: 'INFO', msg: 'hook ' + label + ' ok' });
    return true;
  } catch (e) {
    send({ ev: 'INFO', msg: 'hook KO ' + label + ' : ' + e.message });
    return false;
  }
}

hook(0x3c506f0, 'TimelineSystem.LateUpdate', {
  onEnter(args) {
    nLate++;
    try {
      const q = args[0].add(0x20).readPointer();
      if (!pt || !q.equals(pt)) {
        pt = q;
        send({ ev: 'PT_PTR', t: Date.now(), p: q.toString(), n: nLate });
      }
    } catch (e) { }
  }
});

hook(0x3c514a0, 'TimeSystem.SetTimeScale', {
  onEnter(args) {
    let x = null;
    try { x = this.context.xmm1.toString(); } catch (e) { }
    send({ ev: 'SETTS', t: Date.now(), xmm1: x });
  }
});

setInterval(() => {
  if (!pt) return;
  send({ ev: 'PT', t: Date.now(), ts: rf(pt, 0x10), now: rf(pt, 0x14),
         nowu: rf(pt, 0x18), de: rf(pt, 0x1c), dtu: rf(pt, 0x20) });
}, 500);

send({ ev: 'INFO', msg: 'ba_clock pret, GameAssembly ' + BASE });
