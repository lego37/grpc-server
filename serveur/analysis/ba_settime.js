/*
 * ba_settime.js - lit la valeur passee a Playable.SetTime(double).
 *
 * `TimelineSystem.TrySyncTimelineSpeedToTimeScale` ne passe PAS par
 * PlayableDirector.set_time : il appelle le helper
 * PlayableExtensions.SetTime(Playable, double) a 0x180012200, qui recoit la
 * valeur dans xmm1. On tente de lire xmm1 depuis Frida (UInt128).
 *
 * Sert a verifier si, en 1re partie, le temps envoye aux timelines est
 * coherent (0 -> duree) ou casse (0 constant, negatif, enorme...).
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let n = 0;

try {
  Interceptor.attach(BASE.add(0x12200), {
    onEnter(args) {
      n++;
      if (n > 2000) return;
      let s = null, d = null;
      try { s = String(this.context.xmm1); } catch (e) { }
      try { d = this.context.xmm1.toNumber(); } catch (e) { }
      send({ ev: 'ST', t: Date.now(), n: n, s: s, d: d });
    }
  });
  send({ ev: 'INFO', msg: 'hook SetTime ok' });
} catch (e) {
  send({ ev: 'INFO', msg: 'hook SetTime KO : ' + e.message });
}

send({ ev: 'INFO', msg: 'ba_settime pret, GameAssembly ' + BASE });

