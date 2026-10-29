/*
 * ba_shop_hook.js - active ShopButtonContainer depuis le thread Unity.
 *
 * Pourquoi : les appels il2cpp_runtime_invoke depuis le thread Frida sont
 * instables sur ce build (violations d'acces des qu'un System.Type est
 * transmis). On se place donc dans un hook de GameObject.SetActive, appele
 * sur le thread principal par l'UI, et on parcourt la hierarchie a partir de
 * l'objet recu. Aucun fichier du jeu n'est modifie.
 *
 * Utilisation :
 *   1. lancer ce script (BA_RUN_MS eleve) ;
 *   2. cliquer un bouton du menu (ex. UNIT DECK puis BACK) pour declencher
 *      des SetActive ;
 *   3. le script trouve ShopButtonContainer, l'active et journalise le chemin.
 *
 * A lancer avec : node analysis/frida_run.mjs analysis/ba_shop_hook.js
 */
'use strict';

const GA = Process.findModuleByName('GameAssembly.dll');
function fn(name, ret, args) {
  const p = GA.findExportByName(name);
  return p ? new NativeFunction(p, ret, args) : null;
}
function ok(p) { return p && !p.isNull() && p.compare(ptr(0x10000)) > 0; }
function log(msg) { send({ ev: 'SHOPHOOK', msg: msg }); }

const c_dg = fn('il2cpp_domain_get', 'pointer', []);
const c_ao = fn('il2cpp_domain_assembly_open', 'pointer', ['pointer', 'pointer']);
const c_ai = fn('il2cpp_assembly_get_image', 'pointer', ['pointer']);
const c_cfn = fn('il2cpp_class_from_name', 'pointer',
                 ['pointer', 'pointer', 'pointer']);
const c_mfn = fn('il2cpp_class_get_method_from_name', 'pointer',
                 ['pointer', 'pointer', 'int']);
const c_ri = fn('il2cpp_runtime_invoke', 'pointer',
                ['pointer', 'pointer', 'pointer', 'pointer']);
const c_mptr = fn('il2cpp_method_get_pointer', 'pointer', ['pointer']);
const c_attach = fn('il2cpp_thread_attach', 'pointer', ['pointer']);

let g = null;
let busy = false;
let attempts = 0;
let done = false;
let lastGo = null;
let scheduled = false;

function invoke(mi, obj, argPtrs) {
  if (!ok(mi)) return null;
  const n = Math.max(1, argPtrs.length);
  const params = Memory.alloc(n * Process.pointerSize);
  for (let i = 0; i < n; i++) {
    params.add(i * Process.pointerSize).writePointer(argPtrs[i] || ptr(0));
  }
  const exc = Memory.alloc(Process.pointerSize);
  exc.writePointer(ptr(0));
  const r = c_ri(mi, ptr(0), params, exc);
  if (ok(exc.readPointer())) return null;
  return ok(r) ? r : null;
}
function strOf(p) {
  try {
    if (!ok(p)) return null;
    const len = p.add(0x10).readS32();
    if (len < 0 || len > 4096) return null;
    return p.add(0x14).readUtf16String(len);
  } catch (e) { return null; }
}

function init() {
  const domain = c_dg();
  if (ok(c_attach)) c_attach(domain);
  const a = c_ao(domain, Memory.allocUtf8String('UnityEngine.CoreModule.dll'));
  const img = ok(a) ? c_ai(a) : null;
  const kGo = ok(img) ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
                              Memory.allocUtf8String('GameObject')) : null;
  const kObj = ok(img) ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
                               Memory.allocUtf8String('Object')) : null;
  const kTr = ok(img) ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
                              Memory.allocUtf8String('Transform')) : null;
  if (!ok(kGo) || !ok(kObj) || !ok(kTr)) {
    log('classes introuvables');
    return null;
  }
  const mSet = c_mfn(kGo, Memory.allocUtf8String('SetActive'), 1);
  if (!ok(mSet)) { log('SetActive introuvable'); return null; }
  let fp = null;
  if (ok(c_mptr)) fp = c_mptr(mSet);
  if (!ok(fp)) fp = mSet.readPointer();
  log('SetActive mi=' + mSet + ' methodPointer=' + fp);

  g = {
    kGo, kObj, kTr,
    mName: c_mfn(kObj, Memory.allocUtf8String('get_name'), 0),
    mSet: mSet,
    mGetTr: c_mfn(kGo, Memory.allocUtf8String('get_transform'), 0),
    mGetGo: c_mfn(kTr, Memory.allocUtf8String('get_gameObject'), 0),
    mParent: c_mfn(kTr, Memory.allocUtf8String('get_parent'), 0),
    mCount: c_mfn(kTr, Memory.allocUtf8String('get_childCount'), 0),
    mChild: c_mfn(kTr, Memory.allocUtf8String('GetChild'), 1),
  };
  if (!ok(g.mName) || !ok(g.mGetTr) || !ok(g.mGetGo) || !ok(g.mParent) ||
      !ok(g.mCount) || !ok(g.mChild)) {
    log('methodes de parcours incompletes');
    return null;
  }
  return fp;
}

function nameOf(go) { return strOf(invoke(g.mName, go, [])); }
function trOf(go) { return invoke(g.mGetTr, go, []); }
function goOf(tr) { return invoke(g.mGetGo, tr, []); }
function parentOf(tr) { return invoke(g.mParent, tr, []); }
function childCount(tr) {
  const r = invoke(g.mCount, tr, []);
  return r ? Number(r) : 0;
}
function childAt(tr, i) {
  const box = Memory.alloc(8);
  box.writeS32(i);
  return invoke(g.mChild, tr, [box]);
}
function setActive(go, on) {
  const box = Memory.alloc(8);
  box.writeU8(on ? 1 : 0);
  return invoke(g.mSet, go, [box]) !== null;
}
function activateChain(go) {
  let cur = go, depth = 0, names = [];
  while (ok(cur) && depth < 12) {
    names.push(nameOf(cur) || '?');
    setActive(cur, true);
    const tr = trOf(cur);
    const par = ok(tr) ? parentOf(tr) : null;
    cur = ok(par) ? goOf(par) : null;
    depth++;
  }
  return names.reverse().join('/');
}
function walk(go, path, depth, found) {
  if (!ok(go) || depth > 18) return;
  const nm = nameOf(go) || '';
  const here = path ? path + '/' + nm : nm;
  if (nm === 'ShopButtonContainer' || nm === 'ShopButton') {
    found.push(here);
    log('ACTIVE ' + activateChain(go));
  }
  const tr = trOf(go);
  if (!ok(tr)) return;
  const n = childCount(tr);
  for (let i = 0; i < n; i++) {
    const ch = childAt(tr, i);
    const cg = ok(ch) ? goOf(ch) : null;
    if (ok(cg)) walk(cg, here, depth + 1, found);
  }
}

function explore(go) {
  if (done || busy) return;
  busy = true;
  try {
    attempts++;
    let root = go, tr = trOf(go), depth = 0;
    while (ok(tr) && depth < 20) {
      const par = parentOf(tr);
      if (!ok(par)) break;
      const pg = goOf(par);
      if (!ok(pg)) break;
      root = pg;
      tr = parentOf(par);
      depth++;
    }
    const rootName = nameOf(root) || '?';
    if (attempts <= 3) log('SetActive sur "' + (nameOf(go) || '?') +
                           '", racine="' + rootName + '"');
    const found = [];
    walk(root, '', 0, found);
    if (found.length) {
      done = true;
      log('trouve ' + found.length + ' objet(s) Shop sous "' + rootName + '"');
    } else if (attempts <= 3) {
      log('aucun Shop sous "' + rootName + '"');
    }
    if (attempts >= 12 && !done) {
      done = true;
      log('abandon apres 12 tentatives');
    }
  } catch (e) {
    log('ERREUR ' + e);
  } finally {
    busy = false;
  }
}

function processLast() {
  scheduled = false;
  if (done || busy || !ok(lastGo)) return;
  explore(lastGo);
}

const fp = init();
if (ok(fp)) {
  try {
    Interceptor.attach(fp, {
      onEnter(args) {
        const go = args[0];
        if (!ok(go) || done) return;
        // Ne pas appeler IL2CPP ici (thread natif en transition) : on garde
        // seulement le pointeur et on traite depuis le thread JS attache.
        lastGo = go;
        if (!scheduled) {
          scheduled = true;
          setTimeout(processLast, 60);
        }
      },
    });
    log('hook SetActive installe');
  } catch (e) {
    log('echec hook: ' + e);
  }
} else {
  log('pas de methodPointer, hook impossible');
}
