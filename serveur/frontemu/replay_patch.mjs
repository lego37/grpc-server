/*
 * replay_patch.mjs - force l'etat "smoke test replay" et la vitesse 1x.
 *
 * Pourquoi ce detour ?
 * --------------------
 * Les variables de ligne de commande (-replayfiles, -replaysmoketest) sont
 * bien PARSEES par RGameConfigCommandLineLoader mais jamais APPLIQUEES
 * (ReadVariables est vide ; seul -frontoverride a un alias code en dur).
 * Verifie en lancant le jeu avec -replayfiles <chemin absolu valide> : aucune
 * ligne "Load replay" dans Player.log.
 *
 * On saute donc directement a la branche qui transitionne vers
 * RGameReplaySmokeTestState (qui scanne
 *   <StreamingAssets>/SmokeTestReplay/*.rep
 * et joue les replays via Replay.LoadFromStream + Play + Seek).
 *
 *   RGameInitialState.Update : 0x183DEC8F6  jne 0x183DECC20  (test du bool)
 *                       ->   0x183DEC8F6  jmp 0x183DECC20 + nop
 *
 * Vitesse de lecture
 * ------------------
 * Le smoke test est concu pour aller vite : dans le MoveNext de
 * RGameSingleton.RunSmokeTestReplayUpdate, la vitesse vaut 1.0f si la
 * variable ProfilingOutput est vraie, sinon 16.0f :
 *
 *   VariableRegister.Instance.ProfilingOutput.Get(false) ? 1.0f : 16.0f
 *   Replay.set_PlaybackSpeed(speed) ; Replay.Play(speed)
 *
 * Constantes verifiees dans GameAssembly.dll (build 37822) :
 *   RVA 0x64E44C8 -> 1.0f   (00 00 80 3F)
 *   RVA 0x64E4A90 -> 16.0f  (00 00 80 41)
 *
 * On neutralise le saut conditionnel qui choisit 16.0f :
 *   0x183DF92A7  74 05   je 0x183DF92AE   ->   90 90   nop nop
 *
 * Le replay demarre donc a 1x, tout en laissant les controles de vitesse
 * de l'interface (UIInGameReplayController) utilisables ensuite.
 *
 * Les octets d'origine sont verifies avant chaque ecriture : si le client
 * change de build, le script signale l'ecart et ne patche pas.
 *
 * Usage : node replay_patch.mjs
 */
import fs from 'fs';
import path from 'path';
import { FRONTEMU, loadFrida, resolvePath } from '../analysis/frida_common.mjs';

const frida = loadFrida();

const LOG = resolvePath(process.env.BA_REPLAY_LOG || path.join(FRONTEMU, 'replay_patch.log'));
const TARGETS = ['Battle Aces.exe', 'Battle Aces'];
const WAIT_MS = 60000;

const GAMEASSEMBLY_PREFERRED_BASE = 0x180000000;
const PATCHES = [
  {
    name: 'entree smoke test replay',
    site: 0x183DEC8F6,
    expect: [0x0F, 0x85, 0x24, 0x03, 0x00, 0x00],   // jne 0x183DECC20
    patch:  [0xE9, 0x25, 0x03, 0x00, 0x00, 0x90],   // jmp + nop
  },
  {
    name: 'vitesse 1x',
    site: 0x183DF92A7,
    expect: [0x74, 0x05],                           // je 0x183DF92AE (constant 16.0f)
    patch:  [0x90, 0x90],                           // nop nop -> chemin 1.0f
  },
];

function log(s) {
  const d = new Date();
  const p = (n, w) => String(n).padStart(w, '0');
  const t = `${p(d.getHours(), 2)}:${p(d.getMinutes(), 2)}:${p(d.getSeconds(), 2)}.` + `${p(d.getMilliseconds(), 3)}`;
  const line = `[${t}] ${s}`;
  try { fs.appendFileSync(LOG, line + '\n'); } catch (_) {}
  process.stdout.write(line + '\n');
}

function sleep(ms) { return new Promise(r => setTimeout(r, ms)); }

const device = await frida.getLocalDevice();
let target = null;
const deadline = Date.now() + WAIT_MS;
while (Date.now() < deadline) {
  try {
    const procs = await device.enumerateProcesses();
    target = procs.find(p => TARGETS.includes(p.name)) || null;
    if (target) break;
  } catch (e) { log('enumeration: ' + e.message); }
  await sleep(500);
}
if (!target) { log('ECHEC: processus non trouve'); process.exit(1); }
log(`attachement a ${target.name} pid=${target.pid}`);

const session = await device.attach(target.pid);
const src = `
  const PATCHES = ${JSON.stringify(PATCHES)};
  const PREFERRED_BASE = ${GAMEASSEMBLY_PREFERRED_BASE};
  const mod = Process.findModuleByName('GameAssembly.dll');
  function hex(a) { return Array.from(a).map(b => b.toString(16).padStart(2, '0')).join(' '); }

  if (!mod) { send({ t: 'err', m: 'GameAssembly.dll absent' }); }
  else {
    const base = mod.base;
    const one = base.add(0x64E44C8).readFloat();
    const sixteen = base.add(0x64E4A90).readFloat();
    send({ t: 'log', m: 'base=' + base + ' ; constantes: 1x=' + one + ' 16x=' + sixteen });

    if (Math.abs(one - 1) > 1e-6 || Math.abs(sixteen - 16) > 1e-6) {
      send({ t: 'err', m: 'constantes de vitesse inattendues (build different ?)' });
    } else {
      let ok = true;
      for (const p of PATCHES) {
        const addr = base.add(p.site - PREFERRED_BASE);
        const before = new Uint8Array(addr.readByteArray(p.expect.length));
        if (hex(before) === hex(p.patch)) {
          send({ t: 'log', m: p.name + ': deja patche (' + hex(before) + ')' });
          continue;
        }
        if (hex(before) !== hex(p.expect)) {
          send({ t: 'err', m: p.name + ': octets inattendus ' + hex(before) + ' (attendu ' + hex(p.expect) + ')' });
          ok = false;
          continue;
        }
        Memory.protect(addr, 0x1000, 'rwx');
        addr.writeByteArray(p.patch);
        Memory.protect(addr, 0x1000, 'r-x');
        const after = new Uint8Array(addr.readByteArray(p.patch.length));
        send({ t: 'log', m: p.name + ': ' + hex(before) + ' -> ' + hex(after) });
        if (hex(after) !== hex(p.patch)) ok = false;
      }
      send({ t: 'done', ok: ok });
    }
  }
`;
let ok = true;
const script = await session.createScript(src, { name: 'replay_patch' });
script.message.connect(msg => {
  const payload = msg.payload || msg;
  if (payload && payload.t === 'err') ok = false;
  if (payload && payload.t === 'done' && payload.ok === false) ok = false;
  log('agent: ' + JSON.stringify(payload));
});
await script.load();
await sleep(1500);
await session.detach();
log(ok ? 'patchs poses, frida detache (les patchs restent en memoire)' : 'ECHEC: un patch n\'a pas ete applique');
process.exit(ok ? 0 : 1);
