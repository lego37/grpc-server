/*
 * ba_tlnow.js - etat de l'IPresentationTime utilise par TimelineSystem.
 *
 * TimelineSystem+0x20 = IPresentationTime ; champs (float) :
 *   +0x10 TimeScale, +0x14 Now, +0x18 NowUnmodified, +0x1c Delta, +0x20 DeltaUnmodified
 *
 * On lit ca dans LateUpdate (0x3c506f0) toutes les 500 ms, pendant la partie
 * gelee, pour comparer avec la valeur envoyee a Playable.SetTime (0).
 *
 *   node analysis/frida_run.mjs analysis/ba_tlnow.js frontemu/frida_tlnow.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let last = 0, n = 0;

try {
  Interceptor.attach(BASE.add(0x3c506f0), {
    onEnter(args) {
      n++;
      const t = Date.now();
      if (t - last < 500) return;
      last = t;
      let ts = null, now = null, nowu = null, de = null, pts = null;
      try {
        const p = args[0].add(0x20).readPointer();
        pts = p.toString();
        if (!p.isNull()) {
          ts = p.add(0x10).readFloat();
          now = p.add(0x14).readFloat();
          nowu = p.add(0x18).readFloat();
          de = p.add(0x1c).readFloat();
        }
      } catch (e) { }
      send({ ev: 'PTS', t: t, n: n, pts: pts, ts: ts, now: now, nowu: nowu, de: de });
    }
  });
  send({ ev: 'INFO', msg: 'hook LateUpdate ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO ' + e.message }); }

send({ ev: 'INFO', msg: 'ba_tlnow pret ' + BASE });
