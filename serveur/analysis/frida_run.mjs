/*
 * frida_run.mjs - pilote Frida generique (attache a un jeu deja lance).
 *
 *   node analysis/frida_run.mjs <agent.js> [journal.log]
 *
 * Exemples :
 *   node analysis/frida_run.mjs analysis/ba_result3.js
 *   node analysis/frida_run.mjs analysis/ba_exc.js frontemu/frida_exc.log
 *   set BA_WAIT_MS=60000 & node analysis/frida_run.mjs analysis/ba_probe.js
 *
 * Le journal par defaut est frontemu/<nom_agent>.log.
 * Les chemins sont relatifs au depot : le script marche apres n'importe quel
 * deplacement du workspace (voir analysis/frida_common.mjs).
 *
 * Variables :
 *   BA_WAIT_MS   attente max du processus (defaut 30 min)
 *   BA_RUN_MS    duree d'observation apres attachement (defaut 30 min)
 *   BA_UNLOCK=1  demande le deblocage total (cf. frida_hooks.js)
 *   BA_DUMP_DIR  dossier des dumps (CFGDUMP...) ; defaut frontemu/
 *
 * Protocole agent : les messages {type:'send', payload:{ev:'CFGDUMP'}} avec
 * un buffer sont ecrits dans BA_DUMP_DIR/client_game_config_<idx>.pb ;
 * tous les autres messages sont journalises tels quels.
 */
import fs from 'node:fs';
import path from 'node:path';
import {
  ROOT, FRONTEMU, FRIDA_HOME, loadFrida, makeLog, sleep, resolvePath,
} from './frida_common.mjs';

const frida = loadFrida();

const AGENT = resolvePath(process.argv[2]);
if (!AGENT || !fs.existsSync(AGENT)) {
  console.error('usage : node analysis/frida_run.mjs <agent.js> [journal.log]');
  console.error('agent introuvable :', process.argv[2]);
  process.exit(64);
}

const LOG = process.argv[3]
  ? resolvePath(process.argv[3])
  : path.join(FRONTEMU, path.basename(AGENT).replace(/\.[^.]+$/, '') + '.log');
const DUMP_DIR = process.env.BA_DUMP_DIR
  ? resolvePath(process.env.BA_DUMP_DIR)
  : FRONTEMU;

const TARGETS = (process.env.BA_TARGETS || 'Battle Aces.exe,Battle Aces')
  .split(',').map(s => s.trim()).filter(Boolean);
const WAIT_MS = Number(process.env.BA_WAIT_MS || 30 * 60 * 1000);
const RUN_MS = Number(process.env.BA_RUN_MS || 30 * 60 * 1000);

const log = makeLog(LOG);

log(`agent    : ${AGENT}`);
log(`journal  : ${LOG}`);
log(`frida    : ${FRIDA_HOME}`);
log(`attente de ${TARGETS.join(' / ')} (max ${Math.round(WAIT_MS / 1000)}s)`);

const device = await frida.getLocalDevice();

let target = null;
const deadline = Date.now() + WAIT_MS;
while (Date.now() < deadline) {
  try {
    const procs = await device.enumerateProcesses();
    target = procs.find(p => TARGETS.includes(p.name)) || null;
    if (target) break;
  } catch (e) {
    log('enumeration: ' + e.message);
  }
  await sleep(700);
}
if (!target) {
  log('ECHEC: processus non trouve dans le delai');
  process.exit(1);
}

log(`processus trouve: ${target.name} pid=${target.pid} ; attachement...`);
let session;
try {
  session = await device.attach(target.pid);
} catch (e) {
  log('ECHEC attachement: ' + e.message);
  process.exit(2);
}

const BA_ARGS = Object.fromEntries(
  Object.entries(process.env).filter(([k]) => k.startsWith('BA_')));
const agentSource = 'var BA_ARGS = ' + JSON.stringify(BA_ARGS) + ';\n' +
  fs.readFileSync(AGENT, 'utf8');
const script = await session.createScript(agentSource,
  { name: path.basename(AGENT) });

function onMessage(msg, data) {
  if (msg && msg.type === 'send') {
    const p = msg.payload || {};
    if (p.ev === 'CFGDUMP' && data) {
      try {
        const out = path.join(DUMP_DIR, 'client_game_config_' + (p.idx || 0) + '.pb');
        fs.writeFileSync(out, Buffer.from(data));
        log(`CFGDUMP ecrit : ${out} (${data.byteLength} octets, source ${p.source})`);
      } catch (e) {
        log('CFGDUMP ECRITURE ECHOUEE: ' + e.message);
      }
    }
    log('EVT ' + JSON.stringify(p));
  } else {
    log('MSG ' + JSON.stringify(msg) + (data ? ' | ' + data : ''));
  }
}
if (script.message && typeof script.message.connect === 'function') {
  script.message.connect(onMessage);
} else if (typeof script.on === 'function') {
  script.on('message', onMessage);
} else {
  log('AVERTISSEMENT: aucun moyen de recevoir les messages du script');
}
try {
  if (script.destroyed && typeof script.destroyed.connect === 'function') {
    script.destroyed.connect(() => log('script detruit'));
  }
} catch (_) {}

try {
  await script.load();
  log('hooks installes.');
} catch (e) {
  log('ECHEC chargement script: ' + e.message);
}

if (process.env.BA_UNLOCK === '1') {
  try {
    script.post({ type: 'unlock' });
    log('deblocage total demande (unites + cosmetiques).');
  } catch (e) {
    log('ECHEC demande de deblocage: ' + e.message);
  }
}

await sleep(RUN_MS);
try { await script.unload(); } catch (_) {}
try { await session.detach(); } catch (_) {}
log('fin de trace');
process.exit(0);
