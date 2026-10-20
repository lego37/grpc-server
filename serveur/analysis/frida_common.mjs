/*
 * frida_common.mjs - chemins partages par les pilotes Frida.
 *
 * Objectif : plus AUCUN chemin absolu vers le depot dans les scripts.
 *   ICI    = ...\work\serveur\analysis        (dossier de ce fichier)
 *   ROOT   = ...\work\serveur                  (racine du depot git)
 *   FRONTEMU = ...\work\serveur\frontemu
 *
 * Seul chemin qui reste absolu : l'installation de frida-node
 * (FRIDA_HOME), parce qu'elle vit hors du depot (node_modules lourd).
 * On peut la deplacer sans rien recompiler :
 *
 *   set BA_FRIDA_HOME=D:\tools\frida-install
 *
 * frida est charge par createRequire(FRIDA_HOME) : les scripts peuvent donc
 * vivre DANS le depot et etre lances depuis n'importe quel dossier.
 */
import { createRequire } from 'node:module';
import { fileURLToPath, pathToFileURL } from 'node:url';
import path from 'node:path';
import fs from 'node:fs';

/* chemin du fichier courant, tolerant aux espaces et aux accents */
export const ICI = path.dirname(fileURLToPath(import.meta.url));
export const ROOT = path.dirname(ICI);
export const FRONTEMU = path.join(ROOT, 'frontemu');
export const ANALYSIS = ICI;

export const FRIDA_HOME = process.env.BA_FRIDA_HOME ||
  'C:\\Users\\lego37\\AppData\\Local\\Temp\\opencode\\frida-install';

/* frida-node 17 (CommonJS) : on le charge depuis FRIDA_HOME */
export function loadFrida() {
  const req = createRequire(path.join(FRIDA_HOME, '__ba__.js'));
  const frida = req('frida');
  /* frida-node moderne expose getLocalDevice en global ; les versions
   * "promesse" le mettent sous .default. On accepte les deux. */
  return frida && frida.getLocalDevice ? frida : (frida.default || frida);
}

/* horodatage a la milliseconde : indispensable pour recoller les logs */
export function horo(ms) {
  const d = new Date(ms === undefined ? Date.now() : ms);
  const p = (n, w) => String(n).padStart(w, '0');
  return `${p(d.getHours(), 2)}:${p(d.getMinutes(), 2)}:${p(d.getSeconds(), 2)}.` +
         `${p(d.getMilliseconds(), 3)}`;
}

/* journal fichier + console, jamais bloquant */
export function makeLog(file) {
  return function log(s) {
    const line = `[${horo()}] ${s}`;
    try { fs.appendFileSync(file, line + '\n'); } catch (_) {}
    process.stdout.write(line + '\n');
  };
}

export const sleep = (ms) => new Promise(r => setTimeout(r, ms));

/* resout un chemin donne en argument : relatif au dossier courant, sinon
 * relatif a la racine du depot (pratique depuis n'importe ou). */
export function resolvePath(p, base) {
  if (!p) return p;
  if (path.isAbsolute(p)) return p;
  const a = path.resolve(process.cwd(), p);
  if (fs.existsSync(a)) return a;
  const b = path.resolve(base || ROOT, p);
  return fs.existsSync(b) ? b : a;
}

export { pathToFileURL };
