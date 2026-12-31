/*
 * ba_now.js - que vaut PresentationTime.Now (0x1800141d0) ?
 *
 * TrySync fait :  now = get_Now(IPresentationTime)   [float en xmm0]
 *                 SetTime(playable, now * factor)
 *
 * On logge les deux, plus TimeSystem.SetTimeScale (valeur connue : 0 ou 1)
 * pour valider la lecture des registres xmm par Frida.
 *
 *   node analysis/frida_run.mjs analysis/ba_now.js frontemu/frida_now.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

function f32(buf) { try { return new DataView(buf).getFloat32(0, true); } catch (e) { return null; } }
function f64(buf) { try { return new DataView(buf).getFloat64(0, true); } catch (e) { return null; } }

let nNow = 0, nSetTime = 0, lastLog = 0;

try {
  Interceptor.attach(BASE.add(0x141d0), {
    onEnter() { nNow++; },
    onLeave() {
      const t = Date.now();
      if (t - lastLog < 500) return;
      lastLog = t;
      send({ ev: 'NOW', t: t, n: nNow,
             f32: f32(this.context.xmm0), f64: f64(this.context.xmm0) });
    }
  });
  send({ ev: 'INFO', msg: 'hook get_Now ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO get_Now ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x12200), {
    onEnter() {
      nSetTime++;
      if (nSetTime > 8) return;
      send({ ev: 'ST', t: Date.now(), n: nSetTime,
             f32: f32(this.context.xmm1), f64: f64(this.context.xmm1) });
    }
  });
  send({ ev: 'INFO', msg: 'hook SetTime ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO SetTime ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x3c514a0), {
    onEnter() {
      send({ ev: 'TS', t: Date.now(),
             f32: f32(this.context.xmm1), f64: f64(this.context.xmm1) });
    }
  });
  send({ ev: 'INFO', msg: 'hook SetTimeScale ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO SetTimeScale ' + e.message }); }

send({ ev: 'INFO', msg: 'ba_now pret ' + BASE });
