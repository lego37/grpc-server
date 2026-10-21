/*
 * ba_tscall.js - qui (de)pause l'horloge de presentation ?
 *
 * TimeSystem.SetTimeScale (0x3c514a0) recoit le nouveau facteur en xmm1.
 * On logge la valeur ET l'adresse de retour (RVA) pour identifier l'appelant.
 * On echantillonne aussi l'IPresentationTime du TimelineSystem (+0x20) pour
 * voir quand Now repart.
 *
 *   node analysis/frida_run.mjs analysis/ba_tscall.js frontemu/frida_tscall.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let nTS = 0, last = 0;

function f32(buf) { try { return new DataView(buf).getFloat32(0, true); } catch (e) { return null; } }

try {
  Interceptor.attach(BASE.add(0x3c514a0), {
    onEnter() {
      nTS++;
      let ret = null;
      try { ret = this.returnAddress.sub(BASE).toString(16); } catch (e) { }
      send({ ev: 'TS', t: Date.now(), n: nTS, ret: ret, v: f32(this.context.xmm1) });
    }
  });
  send({ ev: 'INFO', msg: 'hook SetTimeScale ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO SetTimeScale ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x3c518a0), {
    onEnter() {
      let ret = null;
      try { ret = this.returnAddress.sub(BASE).toString(16); } catch (e) { }
      send({ ev: 'SPEED', t: Date.now(), ret: ret });
    }
  });
  send({ ev: 'INFO', msg: 'hook OnGameSpeedChanged ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO OnGameSpeedChanged ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x3c506f0), {
    onEnter(args) {
      const t = Date.now();
      if (t - last < 1000) return;
      last = t;
      let ts = null, now = null, nowu = null, de = null;
      try {
        const p = args[0].add(0x20).readPointer();
        if (!p.isNull()) {
          ts = p.add(0x10).readFloat();
          now = p.add(0x14).readFloat();
          nowu = p.add(0x18).readFloat();
          de = p.add(0x1c).readFloat();
        }
      } catch (e) { }
      send({ ev: 'PTS', t: t, ts: ts, now: now, nowu: nowu, de: de });
    }
  });
  send({ ev: 'INFO', msg: 'hook LateUpdate ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO LateUpdate ' + e.message }); }

send({ ev: 'INFO', msg: 'ba_tscall pret ' + BASE });
