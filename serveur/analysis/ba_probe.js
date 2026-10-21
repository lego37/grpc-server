/*
 * ba_probe.js - qui appelle Playable.SetTime, et avec quelle valeur ?
 *
 * En 1re partie le pod reste en l'air et les unites invisibles : les timelines
 * sont enregistrees, le facteur vaut 1, PresentationTime.Now avance... mais
 * SetTime recoit 0 (mesure). On logge :
 *   - l'adresse de retour de chaque appel SetTime (0x12200) + la valeur ;
 *   - le facteur stocke (TrySync 0x3c50af0) ;
 *   - get_Now (0x141d0) ;
 *   - TimeSystem.SetTimeScale (0x3c514a0).
 *
 *   node analysis/frida_run.mjs analysis/ba_probe.js frontemu/frida_probe.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let nST = 0, nNow = 0, nTS = 0, lastNow = 0, lastFac = 0;

function f32(buf) { try { return new DataView(buf).getFloat32(0, true); } catch (e) { return null; } }
function f64(buf) { try { return new DataView(buf).getFloat64(0, true); } catch (e) { return null; } }

try {
  Interceptor.attach(BASE.add(0x12200), {
    onEnter() {
      nST++;
      if (nST > 600) return;
      let ret = null;
      try { ret = this.returnAddress.sub(BASE).toString(16); } catch (e) { }
      send({ ev: 'ST', t: Date.now(), n: nST, ret: ret,
             f32: f32(this.context.xmm1), f64: f64(this.context.xmm1) });
    }
  });
  send({ ev: 'INFO', msg: 'hook SetTime ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO SetTime ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x3c50af0), {
    onEnter(args) {
      const t = Date.now();
      if (t - lastFac < 1000) return;
      lastFac = t;
      let f = null;
      try { f = args[1].add(8).readDouble(); } catch (e) { }
      send({ ev: 'FAC', t: t, f: f });
    }
  });
  send({ ev: 'INFO', msg: 'hook TrySync ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO TrySync ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x141d0), {
    onEnter() { nNow++; },
    onLeave() {
      const t = Date.now();
      if (t - lastNow < 1000) return;
      lastNow = t;
      send({ ev: 'NOW', t: t, n: nNow,
             f32: f32(this.context.xmm0), f64: f64(this.context.xmm0) });
    }
  });
  send({ ev: 'INFO', msg: 'hook get_Now ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO get_Now ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x3c514a0), {
    onEnter() {
      nTS++;
      send({ ev: 'TS', t: Date.now(), n: nTS,
             f32: f32(this.context.xmm1), f64: f64(this.context.xmm1) });
    }
  });
  send({ ev: 'INFO', msg: 'hook SetTimeScale ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO SetTimeScale ' + e.message }); }

send({ ev: 'INFO', msg: 'ba_probe pret ' + BASE });
