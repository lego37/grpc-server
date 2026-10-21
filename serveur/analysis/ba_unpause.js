/*
 * ba_unpause.js - leve la pause de l'horloge de presentation quand elle reste
 * bloquee a 0 pendant une partie.
 *
 * Constat : sur le 1er match apres lancement (scene froide), TimeSystem recoit
 * GameSpeedChanged(0) apres le chargement et plus jamais (1) -> PresentationTime
 * reste a TimeScale 0, Now/Delta geles, donc aucune animation (pod en l'air,
 * unites invisibles). A la fin du match un (1) arrive et tout s'anime.
 *
 * Ici : on capture l'instance TimeSystem via OnGameSpeedChanged (0x3c518a0),
 * on surveille TimeScale dans TimelineSystem.LateUpdate (0x3c506f0) et, si elle
 * reste a 0 pendant N frames, on rappelle TimeSystem.SetTimeScale(1)
 * (0x3c514a0, float en xmm1).
 *
 *   BA_UNPAUSE_MS=1500 node analysis/frida_run.mjs analysis/ba_unpause.js log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

const WAIT_MS = 2000;

let timeSystem = null;
let frozenFrames = 0;
let unpauses = 0;

const setTimeScale = new NativeFunction(BASE.add(0x3c514a0), 'void', ['pointer', 'float']);

function rva(p) {
  try { return p.sub(BASE).toString(16); } catch (e) { return null; }
}

function stack(ctx) {
  try {
    return Thread.backtrace(ctx, Backtracer.ACCURATE).slice(1, 7).map(rva);
  } catch (e) {
    try { return Thread.backtrace(ctx, Backtracer.FUZZY).slice(1, 7).map(rva); }
    catch (e2) { return ['err:' + e2.message]; }
  }
}

try {
  Interceptor.attach(BASE.add(0x3c518a0), {
    onEnter(args) {
      timeSystem = args[0];
      send({ ev: 'SPEED', t: Date.now(), stack: stack(this.context) });
    }
  });
  send({ ev: 'INFO', msg: 'hook OnGameSpeedChanged ok' });
} catch (e) { send({ ev: 'INFO', msg: 'KO OnGameSpeedChanged ' + e.message }); }

try {
  Interceptor.attach(BASE.add(0x3c506f0), {
    onEnter(args) {
      let ts = null;
      try {
        const p = args[0].add(0x20).readPointer();
        if (!p.isNull()) ts = p.add(0x10).readFloat();
      } catch (e) { }

      if (ts === null) return;
      if (ts === 0) {
        frozenFrames++;
        const need = Math.round(WAIT_MS / 50);
        if (timeSystem && frozenFrames === need) {
          unpauses++;
          setTimeScale(timeSystem, 1.0);
          send({ ev: 'UNPAUSE', t: Date.now(), n: unpauses, frames: frozenFrames });
        }
      } else {
        if (frozenFrames > 0) send({ ev: 'RUN', t: Date.now(), ts: ts, frames: frozenFrames });
        frozenFrames = 0;
      }
    }
  });
  send({ ev: 'INFO', msg: 'hook LateUpdate ok, seuil ' + WAIT_MS + ' ms' });
} catch (e) { send({ ev: 'INFO', msg: 'KO LateUpdate ' + e.message }); }

send({ ev: 'INFO', msg: 'ba_unpause pret ' + BASE });
