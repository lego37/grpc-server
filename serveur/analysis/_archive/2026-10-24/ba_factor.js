/*
 * ba_factor.js - d'ou vient le 0 envoye a Playable.SetTime ?
 *
 *  - TimelineSystem.TrySyncTimelineSpeedToTimeScale(ActiveTimeline*) : le
 *    facteur stocke est le double a [args[1] + 8].
 *  - 0x180012570(PlayableHandle*) renvoie (xmm0) le facteur "frais" lu sur la
 *    timeline (PlayableExtensions.GetSpeed).
 *
 *   node analysis/frida_run.mjs analysis/ba_factor.js frontemu/frida_factor.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let nTry = 0, nSpeed = 0, lastLog = 0;

function dbl(buf) {
  try { return new DataView(buf).getFloat64(0, true); } catch (e) { return null; }
}

/* facteur stocke dans ActiveTimeline */
try {
  Interceptor.attach(BASE.add(0x3c50af0), {
    onEnter(args) {
      nTry++;
      const t = Date.now();
      if (t - lastLog < 500) return;
      lastLog = t;
      let f = null;
      try { f = args[1].add(8).readDouble(); } catch (e) { }
      send({ ev: 'FAC', t: t, n: nTry, f: f });
    }
  });
  send({ ev: 'INFO', msg: 'hook TrySync ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO TrySync ' + e.message }); }

/* vitesse lue sur la timeline */
try {
  Interceptor.attach(BASE.add(0x12570), {
    onEnter() { nSpeed++; },
    onLeave(retval) {
      if (nSpeed > 400) return;
      let s = null;
      try { s = new DataView(this.context.xmm0).getFloat64(0, true); } catch (e) { }
      send({ ev: 'SPD', t: Date.now(), n: nSpeed, s: s });
    }
  });
  send({ ev: 'INFO', msg: 'hook GetSpeed ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO GetSpeed ' + e.message }); }

send({ ev: 'INFO', msg: 'ba_factor pret ' + BASE });
