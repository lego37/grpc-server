/*
 * ba_trace.mjs - pilote de la trace PROTOCOLE (frida_hooks.js).
 *
 *   node frontemu/ba_trace.mjs
 *
 * Attend l'apparition du processus du jeu puis charge frontemu/frida_hooks.js
 * et journalise tous les evenements dans frontemu/frida_trace.log.
 *
 * Variables :
 *   BA_UNLOCK=1     deblocage total (unites + cosmetiques) - section 14 de
 *                   frida_hooks.js
 *   BA_LOG=...      autre fichier de trace
 *   BA_AGENT=...    autre script de hooks
 *   BA_WAIT_MS      attente max du processus   (defaut 180 min)
 *   BA_RUN_MS       duree d'observation        (defaut  40 min)
 *
 * Chemins relatifs au depot (analysis/frida_common.mjs) : le script peut etre
 * lance depuis n'importe quel dossier et survit a un deplacement du workspace.
 */
import fs from 'node:fs';
import path from 'node:path';
import {
  FRONTEMU, FRIDA_HOME, loadFrida, makeLog, sleep, resolvePath,
} from '../analysis/frida_common.mjs';

const frida = loadFrida();

const LOG = resolvePath(process.env.BA_LOG || path.join(FRONTEMU, 'frida_trace.log'));
const AGENT = resolvePath(process.env.BA_AGENT || path.join(FRONTEMU, 'frida_hooks.js'));
const DUMP_DIR = resolvePath(process.env.BA_DUMP_DIR || FRONTEMU);
const TARGETS = (process.env.BA_TARGETS || 'Battle Aces.exe,Battle Aces')
  .split(',').map(s => s.trim()).filter(Boolean);
const WAIT_MS = Number(process.env.BA_WAIT_MS || 180 * 60 * 1000);
const RUN_MS = Number(process.env.BA_RUN_MS || 40 * 60 * 1000);

const log = makeLog(LOG);

const agentSrc = fs.readFileSync(AGENT, 'utf8');
log(`traceur demarre ; agent ${AGENT} ; frida ${FRIDA_HOME}`);
log(`en attente de ${TARGETS.join(' / ')} (max ${Math.round(WAIT_MS / 1000)}s)`);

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

const script = await session.createScript(agentSrc, { name: 'ba_hooks' });

function onMessage(msg, data) {
  if (msg && msg.type === 'send') {
    const p = msg.payload || {};
    if (p.ev === 'CFGDUMP' && data) {
      try {
        const out = path.join(DUMP_DIR, 'client_game_config_' + (p.idx || 0) + '.pb');
        fs.writeFileSync(out, Buffer.from(data));
        log('CFGDUMP ecrit : ' + out + ' (' + data.byteLength + ' octets, source ' +
            p.source + ', annonce ' + p.octets + ')');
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
  script.message.connect(onMessage);          // API frida-node 17 (GObject)
} else if (typeof script.on === 'function') {
  script.on('message', onMessage);            // API historique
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

/* Deblocage total optionnel (BA_UNLOCK=1) : voir section 14 de frida_hooks.js.
 * Force GetUnitUnlockedFlags (unites) et SteamInventory.IsOwned (cosmetiques). */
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
