'use strict';
/*
 * frida_collided_dump.js — caractériser CollidedComponent {a,b,c,d}
 * -----------------------------------------------------------------
 * Se pose sur les deux emplace de `SystemCollision::CollidedComponent` :
 *   Simulation.dll+0x16C4F0  (contact : a, b, c, d)
 *   Simulation.dll+0x16C5A0  (défaut sans contact : a, b)
 * et émet les valeurs passées en arguments (a/b/c = u16, d = u64).
 *
 * Chargement :
 *   ASM_AGENT=outils\frida_collided_dump.js
 *   ASM_CONFIG=<json vide>  ASM_PID=<pid Battle Aces.exe>
 *
 * Relevé (voir 05_collisions.md §4.1) : a = 0 (index de tâche), b ∈ {0,1},
 * c = 1, d = valeur partagée par la paire, décroissant ~×0.40 par tick ;
 * défaut : b = 0xFFFF, c = d = 0.
 */
var installed = false, n = 0, dumps = 0;

function mod(nm) { try { var m = Process.findModuleByName(nm); return m ? m.base : null; } catch (e) { return null; } }
function u16(p) { try { return p.readU16(); } catch (e) { return -1; } }
function u64(p) { try { return p.readU64().toString(); } catch (e) { return '?'; } }

function install() {
  var base = mod('Simulation.dll');
  if (!base) return false;
  try {
    Interceptor.attach(base.add(0x16C4F0), {
      onEnter: function (a) {
        n++;
        if (dumps < 32) { dumps++; send({ ev: 'COLL', n: n, ent: a[1].toInt32() >>> 0, a: u16(a[2]), b: u16(a[3]), c: u16(a[4]), d: u64(a[5]) }); }
      }
    });
    send({ ev: 'COLLHOOK', at: 'Simulation.dll+0x16C4F0' });
  } catch (e) { send({ ev: 'COLLERR', fn: 'C4F0', msg: String(e) }); }
  try {
    Interceptor.attach(base.add(0x16C5A0), {
      onEnter: function (a) {
        n++;
        if (dumps < 40) { dumps++; send({ ev: 'COLLDEF', n: n, ent: a[1].toInt32() >>> 0, a: u16(a[2]), b: u16(a[3]) }); }
      }
    });
    send({ ev: 'COLLHOOK2', at: 'Simulation.dll+0x16C5A0' });
  } catch (e) { send({ ev: 'COLLERR', fn: 'C5A0', msg: String(e) }); }
  installed = true;
  return true;
}
setInterval(function () { if (!installed) install(); }, 300);
setInterval(function () { if (installed) send({ ev: 'COLLSTAT', n: n, dumps: dumps }); }, 5000);
rpc.exports = { config: function () { return { installed: installed, n: n }; }, stop: function () { } };
