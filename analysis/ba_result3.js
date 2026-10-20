/*
 * ba_result3.js - troisieme sonde : EXPERIENCE.
 *
 * BuildMatchResultModel renvoie un pointeur vers un modele dont le
 * champ +0x18 vaut 1 (alliance gagnante = 1, l'IA). On force ce champ
 * a 0 (nous) pour voir si l'entete "Aucun(e)" change : cela dirait
 * que l'entete depend bien de l'alliance gagnante.
 *
 * Le reste du dump est conserve pour comparaison.
 */
'use strict';

const BASE = Process.getModuleByName('GameAssembly.dll').base;
const BUILD = 0x3B7A630;

function rd(p) { try { return p.readPointer(); } catch (e) { return null; } }
function klassName(p) {
  try {
    const k = p.readPointer();
    if (k.isNull() || k.compare(ptr('0x10000')) < 0) return null;
    const np = k.add(0x10).readPointer();
    if (np.isNull()) return null;
    const s = np.readUtf8String(64);
    if (!s || /[^\x20-\x7e]/.test(s)) return null;
    return s;
  } catch (e) { return null; }
}
function strVal(p) {
  try {
    if (klassName(p) !== 'String') return null;
    const len = p.add(0x10).readS32();
    if (len <= 0 || len > 300) return null;
    return p.add(0x14).readUtf16String(len);
  } catch (e) { return null; }
}

Interceptor.attach(BASE.add(BUILD), {
  onLeave(retval) {
    if (retval.isNull()) { send({ ev: 'MODEL', note: 'null' }); return; }
    const before = (() => { try { return retval.add(0x18).readS32(); } catch (e) { return 'err'; } })();
    try { retval.add(0x18).writeS32(0); } catch (e) { send({ ev: 'PATCH_FAIL', msg: e.message }); }
    const after = (() => { try { return retval.add(0x18).readS32(); } catch (e) { return 'err'; } })();
    const dump = {};
    for (let off = 0; off < 0x100; off += 8) {
      const p = rd(retval.add(off));
      if (!p || p.isNull()) continue;
      const s = strVal(p);
      if (s !== null) dump['0x' + off.toString(16)] = 'STR ' + JSON.stringify(s);
      else { const c = klassName(p); if (c) dump['0x' + off.toString(16)] = 'OBJ ' + c; else {
        const v = p.toInt32(); if (v && Math.abs(v) < 1000000) dump['0x' + off.toString(16)] = 'int ' + v; } }
    }
    send({ ev: 'MODEL', before: before, after: after, dump: dump });
  }
});

send({ ev: 'INFO', msg: 'sonde resultat v3 (patch 0x18=0)', base: BASE.toString() });
