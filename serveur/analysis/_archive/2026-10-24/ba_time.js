/*
 * ba_time.js - mesure de l'HORLOGE DE PRESENTATION et de la creation des unites.
 *
 * Suite du constat : en partie live, la 1re partie d'une session laisse les QG
 * en l'air et les unites invisibles (animation de creation figee), alors que la
 * 2e partie et les replays sont normaux. On soupconne l'horloge de presentation
 * (`PresentationTime`) : si son TimeScale reste a 0, `Now` ne bouge plus, donc
 * toutes les animations pilotées par `Now` restent sur leur premiere image
 * (pod en vol, unites a l'echelle 0 = invisibles), alors que le sim continue.
 *
 * Disposition de PresentationTime (deduite de PresentationTime.Update 0x3AEBD00) :
 *   +0x10 TimeScale (float)
 *   +0x14 Now (float)            = temps presente, avance de Delta
 *   +0x18 NowUnmodified (float)  = temps brut, avance de dt
 *   +0x1c Delta (float)          = dt * TimeScale
 *   +0x20 DeltaUnmodified (float)= dt
 *
 * Le hook de Update lit ces champs SANS appeler il2cpp (lecture memoire pure) :
 * c'est le seul moyen sur de connaitre le TimeScale reel a l'execution.
 *
 * Lancement :
 *   node analysis/frida_run.mjs analysis/ba_time.js frontemu/frida_time.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

let nUpdate = 0;
let lastScale = null;
let lastLogMs = 0;
let lastNow = null;

function f(ptr, off) {
  try { return ptr.add(off).readFloat(); } catch (e) { return null; }
}

function hook(rva, label, opts) {
  opts = opts || {};
  let count = 0;
  try {
    Interceptor.attach(BASE.add(rva), {
      onEnter(args) {
        count++;
        if (opts.cap && count > opts.cap) return;
        if (opts.onEnter) { try { opts.onEnter(args, count); } catch (e) { } return; }
        send({ ev: 'T', fn: label, ph: 'E', t: Date.now(),
               tid: Process.getCurrentThreadId(), n: count });
      }
    });
    return true;
  } catch (e) {
    send({ ev: 'INFO', msg: 'hook KO ' + label + ' : ' + e.message });
    return false;
  }
}

/* ---- horloge de presentation ------------------------------------------- */
hook(0x3aebd00, 'PresentationTime.Update', {
  cap: 0,   /* jamais de log par defaut : on journalise nous-memes ci-dessous */
  onEnter(args) {
    nUpdate++;
    const p = args[0];
    const ts = f(p, 0x10);
    const now = f(p, 0x14);
    const nowu = f(p, 0x18);
    const de = f(p, 0x1c);
    const dtu = f(p, 0x20);
    const t = Date.now();
    lastNow = now;
    /* on logue : chaque changement de TimeScale, et un point toutes les 2 s */
    if (ts !== lastScale || t - lastLogMs >= 2000) {
      const change = (ts !== lastScale);
      lastScale = ts;
      lastLogMs = t;
      send({ ev: 'PT', t: t, n: nUpdate, ts: ts, now: now,
             nowu: nowu, de: de, dtu: dtu, change: change });
    }
  }
});

/* ---- qui pilote le time scale ------------------------------------------ */
hook(0x3c514a0, 'TimeSystem.SetTimeScale', { cap: 300 });
hook(0x3c518a0, 'TimeSystem.OnGameSpeedChanged', { cap: 300 });
hook(0x3de3a00, 'RGameInstance.SetTimeScale', { cap: 300 });

/* ---- creation des presentations d'unites ------------------------------- */
hook(0x3c0b6d0, 'UnitPresentationFactory.CreateNewUnit', {
  cap: 4000,
  onEnter(args, n) {
    let type = -1;
    try { type = args[1].toInt32(); } catch (e) { }
    send({ ev: 'UNIT', t: Date.now(), n: n, what: 'CreateNewUnit', type: type });
  }
});

hook(0x3be89a0, 'UnitPool.TakeForSim', {
  cap: 4000,
  onEnter(args, n) {
    let type = -1;
    try { type = args[1].toInt32(); } catch (e) { }
    send({ ev: 'UNIT', t: Date.now(), n: n, what: 'TakeForSim', type: type });
  }
});

hook(0x3bb4a20, 'UnitAnimationComponent.PerformLifetimeInitialization',
     { cap: 4000 });

setInterval(() => { send({ ev: 'BEAT', t: Date.now() }); }, 2000);

send({ ev: 'INFO', msg: 'ba_time pret, GameAssembly ' + BASE });
