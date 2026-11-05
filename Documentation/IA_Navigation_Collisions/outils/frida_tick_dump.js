'use strict';
/*
 * frida_tick_dump.js — mesurer la cadence du tick de simulation
 * -------------------------------------------------------------
 * Se pose sur `SystemCollision::Step` (`Simulation.dll+0x175890`) et enregistre
 * l'horodatage de chaque appel, puis émet l'intervalle médian (`TICKSTAT`).
 *
 * Chargement :
 *   ASM_AGENT=outils\frida_tick_dump.js
 *   ASM_CONFIG=<json vide>  ASM_PID=<pid Battle Aces.exe>
 *
 * Résultat vérifié : `SystemCollision::Step` s'exécute par paires espacées de
 * ~50 ms → le tick de simulation est de **50 ms / 20 Hz** (donc `dt = 0.025 s`
 * de la prédiction de contact = un demi-tick). Voir 05_collisions.md §5.2.
 */
var installed = false, n = 0, times = [];

function mod(nm) { try { var m = Process.findModuleByName(nm); return m ? m.base : null; } catch (e) { return null; } }

function install() {
  var base = mod('Simulation.dll');
  if (!base) return false;
  try {
    Interceptor.attach(base.add(0x175890), {
      onEnter: function () {
        n++;
        var t = Date.now();
        times.push(t);
        if (times.length > 60) times.shift();
        if (n <= 40) send({ ev: 'TICK', n: n, t: t });
      }
    });
    send({ ev: 'TICKHOOK', at: 'Simulation.dll+0x175890' });
  } catch (e) { send({ ev: 'TICKERR', msg: String(e) }); }
  installed = true;
  return true;
}
setInterval(function () {
  if (!installed) { install(); return; }
  var d = [];
  for (var i = 1; i < times.length; i++) d.push(times[i] - times[i - 1]);
  d.sort(function (a, b) { return a - b; });
  if (d.length) send({ ev: 'TICKSTAT', n: n, samples: d.length, min: d[0], med: d[Math.floor(d.length / 2)], max: d[d.length - 1] });
}, 5000);
rpc.exports = { config: function () { return { installed: installed, n: n }; }, stop: function () { } };
