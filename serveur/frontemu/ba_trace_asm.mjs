/*
 * ba_trace_asm.mjs - pilote de la trace ASSEMBLEUR (troisieme type de log).
 *
 *   node ba_trace_asm.mjs
 *
 * Produit frontemu/frida_asm.log (chemin relatif au depot)
 * Une ligne par evenement, horodatee a la milliseconde :
 *
 *   [05:41:12.345 +000123ms] ASM {"dt":0,"fn":"Unit.HandleStateTransition","a":["0x2227..","0x2"],"ret":1,"caller":"UnitManager.ProcessSimulationUpdate","tid":123}
 *   [05:41:12.401 +000179ms] ASMDIS {"fn":"UnitManager.ProcessSimulationUpdate","code":["0: sub rsp, 0x28", ...]}
 *   [05:41:19.002 +006780ms] ASMCRASH {"type":"access-violation","address":"GameAssembly.dll+0x...","bt":[...]}
 *
 * Le champ t (ms epoch) est conserve dans le JSON : c'est lui qui permet de
 * recoller cette trace avec front_emu.log / frida_trace.log (eux aussi a la ms).
 *
 * v2 (20/10) :
 *   - PAS de Stalker par defaut (il plantait le jeu : exception single-step).
 *     Mode par defaut = hooks cibles (as_hooks.json), installes des que
 *     GameAssembly.dll est charge (au demarrage il ne l'est pas encore).
 *   - Les "GameAssembly.dll+0x1a2b3c" sont remplaces par le nom de la methode
 *     grace a analysis/names_index.tsv (genere par build_names_index.py).
 *   - ASMSTAT toutes les 60 s : nombre d'appels par fonction (vue large sans
 *     Stalker).
 *
 * Configuration (facultatif) : asm_hooks.json a cote de ce script
 *   {
 *     "hooks":    [ { "va": "0x183D2E490", "name": "ProgressionRewardItemVM.RefreshViewModel",
 *                     "ret": "int", "args": 2, "max": 5000, "disasm": 10 } ],
 *     "triggers": [ { "va": "0x183E668E0", "name": "Simulation.HandleUICommands" } ],
 *     "stalker":  false
 *   }
 *   "va" = adresse d'analyse (build 37822, base 0x180000000).
 *   Pour un autre module : { "module": "KERNEL32.DLL", "off": "0x1a2b" }.
 *   stalker:true n'est a utiliser qu'en connaissance de cause (cf. README).
 */
import fs from 'fs';
import path from 'path';
import {
  FRONTEMU, ROOT, loadFrida, resolvePath, makeLog,
} from '../analysis/frida_common.mjs';

const frida = loadFrida();

/* chemins relatifs au depot : plus rien en dur sur E:\...\work */
const ICI = FRONTEMU;
const LOG = resolvePath(process.env.ASM_LOG || path.join(FRONTEMU, 'frida_asm.log'));
const AGENT = resolvePath(process.env.ASM_AGENT || path.join(ICI, 'frida_asm.js'));
const CONFIG = resolvePath(process.env.ASM_CONFIG || path.join(ICI, 'asm_hooks.json'));
const NAMES = resolvePath(process.env.ASM_NAMES ||
  path.join(ROOT, 'analysis', 'names_index.tsv'));
const TARGETS = (process.env.ASM_TARGETS || 'Battle Aces.exe,Battle Aces')
  .split(',').map(s => s.trim()).filter(Boolean);
const PID = process.env.ASM_PID ? Number(process.env.ASM_PID) : 0;
const WAIT_MS = Number(process.env.ASM_WAIT_MS || 180 * 60 * 1000);
const RUN_MS = Number(process.env.ASM_RUN_MS || 40 * 60 * 1000);
const STAT_MS = Number(process.env.ASM_STAT_MS || 60000);

const debut = Date.now();
function horo(ms) {
  const d = new Date(ms);
  const p = (n, w) => String(n).padStart(w, '0');
  return `${p(d.getHours(), 2)}:${p(d.getMinutes(), 2)}:${p(d.getSeconds(), 2)}.` +
         `${p(d.getMilliseconds(), 3)}`;
}
function log(s) {
  const t = Date.now();
  const line = `[${horo(t)} +${String(t - debut).padStart(6, '0')}ms] ${s}`;
  try { fs.appendFileSync(LOG, line + '\n'); } catch (_) {}
  process.stdout.write(line + '\n');
}

/* ------------------------------------------------------------------ noms */
/* rva (hex, minuscule) -> "Type.Methode". 414k entrees, ~50 Mo. */
let NOMS = null;
function chargeNoms() {
  if (process.env.ASM_NO_NAMES === '1') return;
  try {
    if (!fs.existsSync(NAMES)) {
      log(`index de noms absent (${NAMES}) - lancer analysis/build_names_index.py`);
      return;
    }
    const t = Date.now();
    const txt = fs.readFileSync(NAMES, 'utf8');
    const map = new Map();
    for (const l of txt.split('\n')) {
      if (!l) continue;
      const i = l.indexOf('\t');
      if (i < 0) continue;
      const j = l.indexOf('\t', i + 1);
      map.set(l.slice(0, i), j < 0 ? l.slice(i + 1) : l.slice(i + 1, j));
    }
    NOMS = map;
    log(`index de noms: ${map.size} methodes (${Date.now() - t} ms)`);
  } catch (e) {
    log('index de noms illisible: ' + e.message);
  }
}
function nomDe(ref) {
  if (!NOMS || typeof ref !== 'string') return ref;
  const m = /^GameAssembly\.dll\+0x([0-9a-f]+)$/i.exec(ref);
  if (!m) return ref;
  const rva = BigInt('0x' + m[1]).toString(16);
  return NOMS.get(rva) || ref;
}
function decore(p) {
  if (!p || typeof p !== 'object') return p;
  if (p.fn) p.fn = nomDe(p.fn);
  if (p.caller) p.caller = nomDe(p.caller);
  if (p.at) p.at_nom = nomDe(p.at);
  if (Array.isArray(p.rows)) p.rows = p.rows.map(r => [nomDe(r[0]), r[1]]);
  return p;
}

/* ------------------------------------------------------------- statistiques */
const compte = new Map();
function stat() {
  if (!compte.size) return;
  const top = [...compte.entries()].sort((a, b) => b[1] - a[1]).slice(0, 25);
  compte.clear();
  log('ASMSTAT ' + JSON.stringify({
    ev: 'ASMSTAT', t: Date.now(), top: top,
  }));
}

const agentSrc = fs.readFileSync(AGENT, 'utf8').replace(/^\uFEFF/, '');
let cfg = { hooks: [], stalker: false };
try {
  if (fs.existsSync(CONFIG)) {
    cfg = JSON.parse(fs.readFileSync(CONFIG, 'utf8').replace(/^\uFEFF/, ''));
    log('configuration : ' + CONFIG + ' (' +
        ((cfg.hooks || []).length) + ' hooks)');
  } else {
    log('configuration absente (' + CONFIG + ') : aucun hook');
  }
} catch (e) {
  log('configuration illisible (' + CONFIG + ') : ' + e.message);
}
if (process.env.ASM_STALKER === '1') cfg.stalker = true;

log(`traceur ASM demarre ; en attente de ${PID ? 'pid ' + PID : TARGETS.join(' / ')} (max ${WAIT_MS / 1000}s)`);

const device = await frida.getLocalDevice();
let target = null;
const deadline = Date.now() + WAIT_MS;
while (Date.now() < deadline) {
  try {
    if (PID) {
      const procs = await device.enumerateProcesses();
      const p = procs.find(x => x.pid === PID);
      if (p) { target = p; break; }
    } else {
      const procs = await device.enumerateProcesses();
      target = procs.find(p => TARGETS.includes(p.name)) || null;
      if (target) break;
    }
  } catch (e) {
    log('enumeration: ' + e.message);
  }
  await new Promise(r => setTimeout(r, 700));
}
if (!target) {
  log('ECHEC: processus non trouve dans le delai');
  process.exit(1);
}
log(`processus trouve: ${target.name} pid=${target.pid}`);

chargeNoms();

log('attachement...');
let session;
try {
  session = await device.attach(target.pid);
} catch (e) {
  log('ECHEC attachement: ' + e.message);
  process.exit(2);
}

const script = await session.createScript(agentSrc, { name: 'ba_asm' });

function onMessage(msg) {
  if (msg && msg.type === 'send') {
    const p = msg.payload || {};
    const t = p.t || Date.now();
    const ev = String(p.ev || 'EVT');
    if (ev === 'ASM' && p.fn) {
      compte.set(p.fn, (compte.get(p.fn) || 0) + 1);
    }
    decore(p);
    const prefixe = ev === 'ASMWARN' ? '!! ' : '';
    log(`${prefixe}${ev} ${JSON.stringify(p)}`);
  } else {
    log('MSG ' + JSON.stringify(msg));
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
  await script.load();
  log('agent charge.');
} catch (e) {
  log('ECHEC chargement agent: ' + e.message);
  process.exit(3);
}

try {
  if (script.exports && typeof script.exports.config === 'function') {
    const r = await script.exports.config(cfg);
    log('configuration appliquee: ' + JSON.stringify(r));
  }
} catch (e) {
  log('ECHEC configuration: ' + e.message);
}

const timerStat = setInterval(stat, STAT_MS);
log(`observation pendant ${RUN_MS / 1000}s (Ctrl+C pour arreter plus tot)`);
await new Promise(r => setTimeout(r, RUN_MS));

clearInterval(timerStat);
stat();
try { if (script.exports && script.exports.stop) await script.exports.stop(); } catch (_) {}
try { await script.unload(); } catch (_) {}
try { await session.detach(); } catch (_) {}
log('fin de trace ASM');
process.exit(0);
