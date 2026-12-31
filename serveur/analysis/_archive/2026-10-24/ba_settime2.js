/*
 * ba_settime2.js - lit reellement la valeur (double) passee a
 * PlayableExtensions.SetTime (0x180012200, xmm1).
 *
 * Frida expose xmm1 comme un ArrayBuffer de 16 octets : on decode les 8
 * premiers octets en little-endian.
 *
 *   node analysis/frida_run.mjs analysis/ba_settime2.js frontemu/frida_settime.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let n = 0;
const CAP = 4000;

try {
  Interceptor.attach(BASE.add(0x12200), {
    onEnter(args) {
      n++;
      if (n > CAP) return;
      let d = null;
      try { d = new DataView(this.context.xmm1).getFloat64(0, true); } catch (e) { }
      send({ ev: 'ST', t: Date.now(), n: n, d: d === null ? null : Math.round(d * 10000) / 10000 });
    }
  });
  send({ ev: 'INFO', msg: 'hook SetTime ok' });
} catch (e) {
  send({ ev: 'INFO', msg: 'hook SetTime KO : ' + e.message });
}

send({ ev: 'INFO', msg: 'ba_settime2 pret, GameAssembly ' + BASE });
