/*
 * ba_result2.js - deuxieme sonde de l'ecran de resultat.
 *
 * BuildMatchResultModel (0x183B7A630) renvoie le modele dans rax.
 * On vide brut : 32 qwords a partir de rax, plus pour chaque qword
 * qui ressemble a un pointeur : nom de classe et, si c'est une
 * chaine, son contenu.
 *
 * Objectif : trouver ou est le NOM DU VAINQUEUR (l'ecran affiche
 * "Aucun(e)" alors que le client sait qui a gagne).
 */
'use strict';

const BASE = Process.getModuleByName('GameAssembly.dll').base;
const BUILD = 0x3B7A630;

function rd(p) { try { return p.readPointer(); } catch (e) { return null; } }
function u64(p) { try { return p.readU64().toString(); } catch (e) { return null; } }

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
    const out = { ev: 'MODEL', cls: klassName(retval), ptr: retval.toString(), raw: {}, notes: [] };
    if (!retval.isNull()) {
      for (let i = 0; i < 32; i++) {
        const off = i * 8;
        const p = rd(retval.add(off));
        if (!p) { out.raw['0x' + off.toString(16)] = '<err>'; continue; }
        if (p.isNull()) continue;
        const s = strVal(p);
        if (s !== null) { out.raw['0x' + off.toString(16)] = 'STR ' + JSON.stringify(s); continue; }
        const c = klassName(p);
        if (c) {
          out.raw['0x' + off.toString(16)] = 'OBJ ' + c;
          // si c'est un tableau, premiere entree
          if (c.endsWith('[]')) {
            try {
              const n = p.add(0x18).readS32();
              out.raw['0x' + off.toString(16)] += ' len=' + n;
              const e = rd(p.add(0x20));
              if (e && !e.isNull()) {
                const ec = klassName(e);
                out.raw['0x' + off.toString(16)] += ' [0]=' + (ec || '?');
                if (ec) {
                  const inner = [];
                  for (let j = 0; j < 8; j++) {
                    const q = rd(e.add(0x10 + 8 * j));
                    if (!q || q.isNull()) continue;
                    const qs = strVal(q);
                    if (qs !== null) inner.push('0x' + (0x10 + 8 * j).toString(16) + '=' + JSON.stringify(qs));
                    else { const qc = klassName(q); if (qc) inner.push('0x' + (0x10 + 8 * j).toString(16) + '=' + qc); }
                  }
                  out.raw['0x' + off.toString(16)] += ' {' + inner.join(', ') + '}';
                }
              }
            } catch (e) { /* ignore */ }
          } else {
            // objet simple : cherche des chaines dans ses 12 premiers champs
            const inner = [];
            for (let j = 0; j < 12; j++) {
              const q = rd(p.add(0x10 + 8 * j));
              if (!q || q.isNull()) continue;
              const qs = strVal(q);
              if (qs !== null) inner.push('0x' + (0x10 + 8 * j).toString(16) + '=' + JSON.stringify(qs));
            }
            if (inner.length) out.raw['0x' + off.toString(16)] += ' {' + inner.join(', ') + '}';
          }
          continue;
        }
        const v = p.toInt32();
        if (v !== 0 && Math.abs(v) < 1000000) out.raw['0x' + off.toString(16)] = 'int ' + v;
      }
    }
    send(out);
  }
});

send({ ev: 'INFO', msg: 'sonde resultat v2 installee', base: BASE.toString() });
