/*
 * replay_patch.mjs - force l'etat "smoke test replay" au demarrage.
 *
 * Pourquoi : les variables de ligne de commande (-replayfiles, -replaysmoketest)
 * sont bien PARSEES par RGameConfigCommandLineLoader mais jamais APPLIQUEES
 * (ReadVariables est vide ; seul -frontoverride a un alias code en dur).
 * Verifie en lancant le jeu avec -replayfiles <chemin absolu valide> : aucune
 * ligne "Load replay" / "Starting replay smoke test" dans Player.log.
 *
 * On saute donc directement a la branche qui transitionne vers
 * RGameReplaySmokeTestState (qui scanne
 *   <StreamingAssets>/SmokeTestReplay/*.rep
 * et joue les replays via Replay.LoadFromStream + Play + Seek).
 *
 *   RGameInitialState.Update : 0x183DEC8F6  jne 0x183DECC20  (test du bool)
 *                       ->   0x183DEC8F6  jmp 0x183DECC20 + nop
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

const SITE = 0x183DEC8F6;   // jne rel32
const DEST = 0x183DECC20;   // branche "ReplaySmokeTest"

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
  const SITE = ${SITE};
  const DEST = ${DEST};
  const mod = Process.findModuleByName('GameAssembly.dll');
  if (!mod) { send({ t: 'err', m: 'GameAssembly.dll absent' }); }
  else {
    const base = mod.base;
    const addr = base.add(SITE - 0x180000000);
    const rel = DEST - (SITE + 5);
    send({ t: 'log', m: 'base=' + base + ' site=' + addr + ' rel=' + rel });
    const b = [0xE9,
               rel & 0xff, (rel >> 8) & 0xff, (rel >> 16) & 0xff, (rel >> 24) & 0xff,
               0x90];
    Memory.protect(addr, 0x1000, 'rwx');
    addr.writeByteArray(b);
    Memory.protect(addr, 0x1000, 'r-x');
    const after = addr.readByteArray(6);
    send({ t: 'log', m: 'patch applique: ' + Array.from(new Uint8Array(after)).map(b => b.toString(16).padStart(2, '0')).join(' ') });
  }
`;
const script = await session.createScript(src, { name: 'replay_patch' });
script.message.connect(msg => log('agent: ' + JSON.stringify(msg.payload || msg)));
await script.load();
await sleep(1500);
await session.detach();
log('patch pose, frida detache (le patch reste en memoire)');
process.exit(0);
