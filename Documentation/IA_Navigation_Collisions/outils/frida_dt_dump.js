'use strict';
/*
 * frida_dt_dump.js — lire le pas de temps (dt) de la prédiction de contact
 * ------------------------------------------------------------------------
 * Se pose sur la tâche de contacts d'entités `Simulation.dll+0x16EE20` et
 * lit `*(param_1[3])` (premier qword de la structure pointée par le contexte
 * `+0x18`), qui est le `dt` (Fixed Q32.32) utilisé par la prédiction
 * `pos + vel * dt`.
 *
 * Chargement :
 *   ASM_AGENT=outils\frida_dt_dump.js
 *   ASM_CONFIG=<json vide>  ASM_PID=<pid Battle Aces.exe>
 *
 * Résultat vérifié : `dt = 0.025 s` (Fixed `0x06666666`), constant sur la
 * partie. Voir 05_collisions.md §5.2.
 */
var installed = false, n = 0, dumps = 0;

function mod(nm) { try { var m = Process.findModuleByName(nm); return m ? m.base : null; } catch (e) { return null; } }

function install() {
  var base = mod('Simulation.dll');
  if (!base) return false;
  try {
    Interceptor.attach(base.add(0x16EE20), {
      onEnter: function (a) {
        n++;
        if (dumps < 8) {
          dumps++;
          var ctx = a[0], p = null, raw = null, fixed = null;
          try { p = ctx.add(0x18).readPointer(); } catch (e) { }
          try { raw = p.readU64(); fixed = raw.toNumber() / 4294967296; } catch (e) { }
          send({ ev: 'DT', n: n, ctx: ctx.toString(), p: p ? p.toString() : null, raw: raw ? raw.toString() : null, fixed: fixed });
        }
      }
    });
    send({ ev: 'DTHOOK', at: 'Simulation.dll+0x16EE20' });
  } catch (e) { send({ ev: 'DTERR', msg: String(e) }); }
  installed = true;
  return true;
}
setInterval(function () { if (!installed) install(); }, 300);
setInterval(function () { if (installed) send({ ev: 'DTSTAT', n: n }); }, 5000);
rpc.exports = { config: function () { return { installed: installed, n: n }; }, stop: function () { } };
