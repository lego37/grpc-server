/*
 * ba_result.js - sonde de l'ecran de resultat.
 *
 * But : comprendre pourquoi l'ecran "RESULTAT DE LA PARTIE" affiche
 * "Aucun(e)" comme vainqueur alors que le client connait le gagnant
 * (il envoie end_of_game_request.winning_alliance_id = 1).
 *
 * Hook : UIPostGameController+MatchResultState.BuildMatchResultModel
 *        (0x183B7A630, static -> renvoie MatchResultModel dans rax).
 *
 * On vide les champs du modele (0x10..0xA0) et on affiche les chaines
 * qu'on y trouve : le nom du vainqueur doit etre l'un d'eux.
 */
'use strict';

const BASE = Process.getModuleByName('GameAssembly.dll').base;
const BUILD = 0x3B7A630;

function clsName(p) {
  try {
    if (p.isNull()) return null;
    const k = p.readPointer();
    if (k.isNull() || k.compare(ptr('0x10000')) < 0) return null;
    const np = k.add(0x10).readPointer();
    if (np.isNull()) return null;
    return np.readUtf8String(80);
  } catch (e) { return null; }
}

function asString(p) {
  // Il2CppString : +0x10 length, +0x14 utf16
  try {
    if (clsName(p) !== 'String') return null;
    const len = p.add(0x10).readS32();
    if (len <= 0 || len > 200) return null;
    return p.add(0x14).readUtf16String(len);
  } catch (e) { return null; }
}

function dumpObj(obj, label, n) {
  const out = { ev: label, cls: clsName(obj), fields: {} };
  if (obj.isNull()) { send(out); return; }
  for (let off = 0x10; off < 0x10 + 8 * n; off += 8) {
    const key = '0x' + off.toString(16);
    let p;
    try { p = obj.add(off).readPointer(); } catch (e) { out.fields[key] = '<' + e.message + '>'; continue; }
    if (p.isNull()) continue;
    const s = asString(p);
    if (s !== null) { out.fields[key] = 'String ' + JSON.stringify(s); continue; }
    const c = clsName(p);
    if (c) {
      out.fields[key] = c;
      if (c === 'SimPlayer' || c === 'MatchResultModel' || c === 'SimPlayer[]') {
        out.fields[key] += ' -> ' + '\u0000';
        // dump imbrique court
        for (let o2 = 0x10; o2 < 0x70; o2 += 8) {
          try {
            const q = p.add(o2).readPointer();
            const s2 = asString(q);
            if (s2 !== null) out.fields[key] += ' [' + ('0x' + o2.toString(16)) + ']=' + JSON.stringify(s2);
          } catch (e) { /* ignore */ }
        }
      }
    } else {
      let v = null;
      try { v = p.toInt32(); } catch (e) { /* ignore */ }
      if (v !== null && v !== 0 && Math.abs(v) < 100000) out.fields[key] = 'int ' + v;
    }
  }
  send(out);
}

Interceptor.attach(BASE.add(BUILD), {
  onLeave(retval) {
    dumpObj(retval, 'MATCHRESULT', 20);
  }
});

send({ ev: 'INFO', msg: 'sonde resultat installee', base: BASE.toString() });
