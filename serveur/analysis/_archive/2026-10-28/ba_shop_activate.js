/*
 * ba_shop_activate.js - active le bouton SHOP du menu retail a l'execution.
 *
 * Contexte : dans MainMenu.prefab, `ShopButtonContainer` est livre avec
 * `m_IsActive: 0` ; le jeu ne l'affiche pas dans cet etat (pas d'inventaire /
 * de catalogue Steam). Ce n'est PAS un patch de fichier : on demande seulement
 * a Unity d'activer l'objet deja present en memoire, le temps d'observer
 * l'ecran de boutique.
 *
 * Methode (validee) :
 *   - Object.FindObjectsOfType(typeof(GameObject)) : objets ACTIFS ;
 *   - pour chaque racine dont le nom contient "Menu", parcours recursif des
 *     Transform.GetChild (qui voit aussi les enfants inactifs) ;
 *   - SetActive(true) sur "ShopButtonContainer" / "ShopButton" et sur la
 *     chaine de parents.
 *
 * A lancer avec : node analysis/frida_run.mjs analysis/ba_shop_activate.js
 * (BA_RUN_MS=15000 suffit ; l'etat active survit au detachement).
 */
'use strict';

const GA = Process.findModuleByName('GameAssembly.dll');
const BASE = GA.base;

function fn(name, ret, args) {
  const p = GA.getExportByName(name);
  return p ? new NativeFunction(p, ret, args) : null;
}
function ok(p) { return p && !p.isNull() && p.compare(ptr(0x10000)) > 0; }
function log(msg) { send({ ev: 'SHOP', msg: msg }); }

const c_dg = fn('il2cpp_domain_get', 'pointer', []);
const c_ao = fn('il2cpp_domain_assembly_open', 'pointer', ['pointer', 'pointer']);
const c_ai = fn('il2cpp_assembly_get_image', 'pointer', ['pointer']);
const c_cfn = fn('il2cpp_class_from_name', 'pointer',
                 ['pointer', 'pointer', 'pointer']);
const c_mfn = fn('il2cpp_class_get_method_from_name', 'pointer',
                 ['pointer', 'pointer', 'int']);
const c_ri = fn('il2cpp_runtime_invoke', 'pointer',
                ['pointer', 'pointer', 'pointer', 'pointer']);
const c_ctype = fn('il2cpp_class_get_type', 'pointer', ['pointer']);
const c_tgo = fn('il2cpp_type_get_object', 'pointer', ['pointer']);
const c_snew = fn('il2cpp_string_new', 'pointer', ['pointer']);
const c_snew16 = fn('il2cpp_string_new_utf16', 'pointer', ['pointer', 'int']);

function imageOf(domain, asmName) {
  const a = c_ao(domain, Memory.allocUtf8String(asmName));
  return ok(a) ? c_ai(a) : null;
}
function klass(img, ns, name) {
  if (!img) return null;
  const k = c_cfn(img, Memory.allocUtf8String(ns), Memory.allocUtf8String(name));
  return ok(k) ? k : null;
}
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
function arrayOf(arr) {
  try {
    if (!ok(arr)) return [];
    const n = arr.add(0x18).readS32();
    if (n < 0 || n > 200000) return [];
    const out = [];
    for (let i = 0; i < n; i++) {
      out.push(arr.add(0x20 + i * Process.pointerSize).readPointer());
    }
    return out;
  } catch (e) { return []; }
}

function scan() {
  try {
    const domain = c_dg();
    const img = imageOf(domain, 'UnityEngine.CoreModule.dll');
    log('domain=' + domain + ' core=' + img);
    const kGo = klass(img, 'UnityEngine', 'GameObject');
    const kObj = klass(img, 'UnityEngine', 'Object');
    const kTr = klass(img, 'UnityEngine', 'Transform');
    log('classes go=' + !!kGo + ' obj=' + !!kObj + ' tr=' + !!kTr);
    if (!kGo || !kObj || !kTr) return;

    const mFind = c_mfn(kGo, Memory.allocUtf8String('Find'), 1);
    const mName = c_mfn(kObj, Memory.allocUtf8String('get_name'), 0);
    const mSetActive = c_mfn(kGo, Memory.allocUtf8String('SetActive'), 1);
    const mGetTr = c_mfn(kGo, Memory.allocUtf8String('get_transform'), 0);
    const mGetGo = c_mfn(kTr, Memory.allocUtf8String('get_gameObject'), 0);
    const mParent = c_mfn(kTr, Memory.allocUtf8String('get_parent'), 0);
    const mCount = c_mfn(kTr, Memory.allocUtf8String('get_childCount'), 0);
    const mChild = c_mfn(kTr, Memory.allocUtf8String('GetChild'), 1);
    log('methodes find=' + !!mFind + ' name=' + !!mName +
        ' setActive=' + !!mSetActive + ' tr=' + !!mGetTr +
        ' go=' + !!mGetGo + ' parent=' + !!mParent +
        ' count=' + !!mCount + ' child=' + !!mChild +
        ' string_new=' + !!c_snew + '/' + !!c_snew16);
    if (!mFind || !mName || !mSetActive || !mGetTr || !mCount || !mChild) return;

    function mstr(s) {
      if (ok(c_snew)) return c_snew(Memory.allocUtf8String(s));
      if (ok(c_snew16)) {
        const buf = Memory.alloc((s.length + 1) * 2);
        for (let i = 0; i < s.length; i++) buf.add(i * 2).writeU16(s.charCodeAt(i));
        buf.add(s.length * 2).writeU16(0);
        return c_snew16(buf, s.length);
      }
      return null;
    }
    function findGo(s) {
      const sp = mstr(s);
      if (!ok(sp)) return null;
      const box = Memory.alloc(Process.pointerSize);
      box.writePointer(sp);
      return invoke(mFind, ptr(0), [box]);
    }

    const roots = [];
    const candidates = ['MainMenu', 'MainMenu(Clone)', 'Menu', 'Canvas',
                        'UICanvas', 'UIRoot', 'UIScreenCanvas'];
    for (const c of candidates) {
      const go = findGo(c);
      log('GameObject.Find("' + c + '") -> ' + go);
      if (ok(go)) roots.push(go);
    }
    log('racines trouvees=' + roots.length);

    function nameOf(o) { return strOf(invoke(mName, o, [])); }
    function trOf(go) { return invoke(mGetTr, go, []); }
    function goOf(tr) { return invoke(mGetGo, tr, []); }
    function parentOf(tr) { return invoke(mParent, tr, []); }
    function childCount(tr) {
      const r = invoke(mCount, tr, []);
      return r ? Number(r) : 0;
    }
    function childAt(tr, i) {
      const box = Memory.alloc(8);
      box.writeS32(i);
      return invoke(mChild, tr, [box]);
    }
    function setActive(go, on) {
      const box = Memory.alloc(8);
      box.writeU8(on ? 1 : 0);
      return invoke(mSetActive, go, [box]) !== null;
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

    let found = [];
    let visited = 0;
    function walk(go, path, depth) {
      if (!ok(go) || depth > 18 || visited > 50000) return;
      visited++;
      const nm = nameOf(go) || '';
      const here = path ? path + '/' + nm : nm;
      if (nm === 'ShopButtonContainer' || nm === 'ShopButton') {
        found.push(here);
        log('active: ' + activateChain(go));
      }
      const tr = trOf(go);
      if (!ok(tr)) return;
      const n = childCount(tr);
      for (let i = 0; i < n; i++) {
        const ch = childAt(tr, i);
        const cg = ok(ch) ? goOf(ch) : null;
        if (ok(cg)) walk(cg, here, depth + 1);
      }
    }

    let menuRoots = 0;
    for (const go of roots) {
      if (!ok(go)) continue;
      menuRoots++;
      log('racine parcourue: "' + (nameOf(go) || '?') + '"');
      walk(go, '', 0);
    }
    log('racines parcourues=' + menuRoots + ' objets visites=' + visited +
        ' shop trouves=' + found.length);
  } catch (e) {
    log('ERREUR ' + e + '\n' + (e.stack || ''));
  }
}

setTimeout(scan, 1500);
