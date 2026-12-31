'use strict';
/*
 * frida_footprint_dump.js — dumper les FootprintComponent au runtime
 * ------------------------------------------------------------------
 * Se pose sur l'accesseur Simulation.dll+0x88CB0 (hash de type
 * `0x0BC75F94`), qui renvoie `(index & 0x3FF) * 0x30 + packed_array`,
 * et émet les 0x30 premiers octets (hex) de chaque élément rencontré.
 *
 * Chargement (pilote du dépôt) :
 *   ASM_AGENT=outils\frida_footprint_dump.js
 *   ASM_CONFIG=<un json vide>  ASM_PID=<pid Battle Aces.exe>
 *
 * Événements émis :
 *   FOOTHOOK            hook posé ;
 *   FOOT {ent, ptr, hex} un footprint (0x30 o), dédupliqué par pointeur ;
 *   FOOTSTAT {n, uniq}  compteur périodique.
 *
 * Layout observé (voir 05_collisions.md §4.1) :
 *   +0x00  Fixed Q32.32   rayon (0.80 / 1.30 / 3.25 selon l'unité)
 *   +0x08  8 o opaques    (0, petit entier, ou adresse de tas)
 *   +0x10  4 x int32      rectangle local {x0,y0,x1,y1}
 *   +0x20  int32          échelle (= 4)
 *   +0x24/+0x28/+0x2C     u32 (= 443 / 0x6D4FCAC0 / 443, constants par partie)
 */
var installed = false, n = 0, dumps = 0;
var seen = {};

function mod(nm) { try { var m = Process.findModuleByName(nm); return m ? m.base : null; } catch (e) { return null; } }
function hex(p, len) {
  try { var b = p.readByteArray(len); var u = new Uint8Array(b); var s = ''; for (var i = 0; i < u.length; i++) { s += ('0' + u[i].toString(16)).slice(-2); } return s; }
  catch (e) { return null; }
}

function install() {
  var base = mod('Simulation.dll');
  if (!base) return false;
  try {
    Interceptor.attach(base.add(0x88CB0), {
      onEnter: function (a) { this.ent = a[1].toString(); },
      onLeave: function (ret) {
        n++;
        if (!ret || ret.isNull()) return;
        var key = ret.toString();
        if (seen[key]) return;
        seen[key] = 1;
        if (dumps < 64) { dumps++; send({ ev: 'FOOT', n: n, ent: this.ent, ptr: key, hex: hex(ret, 0x30) }); }
      }
    });
    send({ ev: 'FOOTHOOK', at: 'Simulation.dll+0x88CB0' });
  } catch (e) { send({ ev: 'FOOTERR', msg: String(e) }); }
  installed = true;
  return true;
}

setInterval(function () { if (!installed) install(); }, 300);
setInterval(function () { if (installed) send({ ev: 'FOOTSTAT', n: n, uniq: Object.keys(seen).length, dumps: dumps }); }, 5000);
rpc.exports = { config: function () { return { installed: installed, n: n, uniq: Object.keys(seen).length }; }, stop: function () { } };
