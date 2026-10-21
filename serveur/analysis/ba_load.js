/*
 * ba_load.js - traceur de CHARGEMENT / COMPTE A REBOURS / INTRO pour Battle Aces.
 *
 * Question posee : que fait le client entre le chargement de la carte et la fin
 * du compte a rebours de 5 s, et qu'est-ce qui differe entre la 1re partie
 * d'une session (QG qui ne se pose pas) et la 2e ?
 *
 * Chaine reconstruite depuis names_index.tsv :
 *   Simulation.CheckForCountdownFinish()          (coroutine, 5 s)
 *     -> CountdownFinishedSignal
 *        -> CameraController.OnCountdownFinished
 *        -> UIIntelligenceBar.OnCountdownFinished
 *        -> UIInGameContent.OnCountdownFinished -> PlayGameIntroUIAnimation
 *                                                  -> GameIntroUIAnimationSequence
 *                                                  -> GameIntroCompleted
 *
 * Les hooks ne font que journaliser (aucun appel il2cpp) : c'est le mode qui a
 * deja survecu a des sessions entieres (cf. ba_exc.js). Chaque evenement porte
 * un horodatage epoch en ms, ce qui permet de recoller avec les captures prises
 * par analysis/autotest.py (meme horloge).
 *
 * Lancement :
 *   node analysis/frida_run.mjs analysis/ba_load.js frontemu/frida_load.log
 */

'use strict';

const GA = Process.getModuleByName('GameAssembly.dll');
const BASE = GA.base;

const CAP_DEFAUT = 4000;
let n = 0;

function hook(rva, label, opts) {
  opts = opts || {};
  const cap = opts.cap || CAP_DEFAUT;
  let count = 0;
  let t0 = 0;
  let change = null;
  try {
    Interceptor.attach(BASE.add(rva), {
      onEnter(args) {
        if (count++ >= cap) return;
        t0 = Date.now();
        this.t0 = t0;
        if (opts.enter === false) return;
        const o = { ev: 'T', fn: label, ph: 'E', t: t0,
                    tid: Process.getCurrentThreadId(), n: count };
        if (opts.args) {
          o.a = [];
          for (const i of opts.args) {
            try { o.a.push(args[i].toString()); } catch (e) { o.a.push('?'); }
          }
        }
        send(o);
      },
      onLeave(retval) {
        if (count > cap) return;
        if (opts.retval) {
          let v = null;
          try { v = retval.toInt32(); } catch (e) { v = null; }
          /* un Boolean managed revient dans al : le reste de rax est du bruit
           * (mesure : -514335743 pour true). On masque avant de comparer. */
          if (opts.mask !== undefined && v !== null) v = (v & opts.mask) >>> 0;
          if (opts.onlyChange) {
            if (change === v) return;
            change = v;
          }
          send({ ev: 'T', fn: label, ph: 'R', t: Date.now(), v: v,
                 dt: Date.now() - this.t0 });
          return;
        }
        if (opts.exit === false) return;
        send({ ev: 'T', fn: label, ph: 'X', t: Date.now(),
               dt: Date.now() - this.t0 });
      }
    });
    return true;
  } catch (e) {
    send({ ev: 'INFO', msg: 'hook KO ' + label + ' : ' + e.message });
    return false;
  }
}

send({ ev: 'INFO', msg: 'GameAssembly ' + BASE + ' taille 0x' + GA.size.toString(16) });

/* --- cycle de vie de la partie ------------------------------------------ */
hook(0x3e63bf0, 'Simulation.Init');
hook(0x3e51370, 'GameServerIntegration.ProcessGameStarted');
hook(0x3b21cb0, 'AssetMemory.LoadSceneAsset', { cap: 60 });

/* --- compte a rebours pre-partie ---------------------------------------- */
hook(0x94b440, 'GlobalConfig.get_PregameCountdownLength', { retval: true });
hook(0x3e67e10, 'Simulation.CheckForCountdownFinish');
hook(0x3e6ae00, 'Simulation.CheckForCountdownFinish.MoveNext', { cap: 900 });
/* tres appele (~40 fois/s par le HUD) : on ne garde que les CHANGEMENTS de
 * valeur, masquee sur 1 octet (cf. mask ci-dessus). */
hook(0x3e65240, 'Simulation.get_IsInPregameCountdown',
     { retval: true, onlyChange: true, mask: 0xff, cap: 200, exit: false });

/* --- signal de fin de compte a rebours + intro -------------------------- */
hook(0x3e9d790, 'CameraController.OnCountdownFinished');
hook(0x3c82880, 'UIIntelligenceBar.OnCountdownFinished');
hook(0x3c8d1d0, 'UIInGameContent.OnCountdownFinished');
hook(0x3c8c760, 'UIInGameContent.PlayGameIntroUIAnimation', { args: [1] });
hook(0x3c8d8b0, 'UIInGameContent.GameIntroUIAnimationSequence.MoveNext',
     { cap: 900 });
hook(0x3c8d3d0, 'UIInGameContent.GameIntroCompleted.MoveNext', { cap: 400 });

/* --- timelines (l'animation d'atterrissage en est une) ------------------- */
hook(0x50ddf60, 'PlayableDirector.Play()', { args: [0], cap: 600 });
hook(0x50dd870, 'PlayableDirector.Play(asset)', { args: [0, 1], cap: 600 });
hook(0x50ddfb0, 'PlayableDirector.Stop', { args: [0], cap: 600 });

/* --- prechauffage des prefabs (piste "1re partie a froid") --------------- */
hook(0x3c06270, 'UnitManager.PrewarmUnitPool');
hook(0x3c0b7b0, 'UnitPresentationFactory.PrewarmUnitPool');
hook(0x3bd9c90, 'EventUtilities.GatherSpawnableChildPrefabs', { cap: 300 });

/* --- evenements d'etat / animations des unites -------------------------- */
hook(0x3bd60f0, 'EventRunner.TriggerStateEvents', { cap: 1200, exit: false });
hook(0x3bd62d0, 'EventRunner.TriggerAnimationsForState', { cap: 1200, exit: false });

/* horloge : permet d'aligner les captures d'ecran (analysis/autotest.py) */
setInterval(() => { send({ ev: 'BEAT', t: Date.now() }); }, 2000);

send({ ev: 'INFO', msg: 'hooks installes' });
