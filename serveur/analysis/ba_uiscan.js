/*
 * ba_uiscan.js - inventaire des textes TMP de l'ecran de resultat.
 *
 * But : trouver QUI affiche "Aucun(e)" (entete de l'ecran de resultat).
 * Le texte n'est pas dans les chaines IL2CPP : il est produit a l'execution
 * (champ vide -> placeholder de localisation). On enumere donc les objets
 * vivants et on lit leur propriete text.
 *
 * Methode :
 *   - hook UIPostGameController+MatchResultState.Update (RVA 0x3b7a3e0, thread
 *     principal, appele a chaque frame tant que l'ecran de resultat est
 *     affiche) ; repli sur UIPostGameController.ProcessUpdate (0x3b79b50) ;
 *   - au premier appel, on enumere les TMPro.TextMeshProUGUI via
 *     UnityEngine.Object.FindObjectsOfType(typeof(TextMeshProUGUI))
 *     (repli Resources.FindObjectsOfTypeAll) ;
 *   - pour chacun : text (TMP_Text.get_text), nom du GameObject, chemin de
 *     parents (Component.get_gameObject / Transform.get_parent / Object.get_name).
 *
 * Sortie : EVT UITXT { path: "A/B/C", text: "..." }
 *          EVT STEP  { msg: ... }            (diagnostic des lookups)
 *          EVT UISCAN { n, cls, err }
 *
 * A lancer avec : node analysis/frida_run.mjs analysis/ba_uiscan.js
 */
'use strict';

const GA = Process.findModuleByName('GameAssembly.dll');
const BASE = GA.base;

function fn(name, ret, args) {
  const p = GA.getExportByName(name);
  return p ? new NativeFunction(p, ret, args) : null;
}
function step(msg) { send({ ev: 'STEP', msg: msg }); }
function ok(p) { return p && !p.isNull() && p.compare(ptr(0x10000)) > 0; }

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

let domain = null, imgTmp = null, imgCore = null;
let done = false;

function imageOf(asmName) {
  const a = c_ao(domain, Memory.allocUtf8String(asmName));
  return ok(a) ? c_ai(a) : null;
}
function klass(img, ns, name) {
  if (!img) return null;
  const k = c_cfn(img, Memory.allocUtf8String(ns), Memory.allocUtf8String(name));
  return ok(k) ? k : null;
}
function invoke(mi, obj) {
  if (!ok(mi)) return null;
  const params = Memory.alloc(Process.pointerSize);
  params.writePointer(obj || ptr(0));
  const exc = Memory.alloc(Process.pointerSize);
  exc.writePointer(ptr(0));
  const r = c_ri(mi, ptr(0), params, exc);
  if (ok(exc.readPointer())) return null;      // exception managed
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
    if (n < 0 || n > 100000) return [];
    const out = [];
    for (let i = 0; i < n && i < 5000; i++) {
      out.push(arr.add(0x20 + i * Process.pointerSize).readPointer());
    }
    return out;
  } catch (e) { return []; }
}

function scan() {
  if (done) return;
  done = true;
  const info = { ev: 'UISCAN', n: 0, cls: {} };
  try {
    domain = c_dg();
    step('domain ' + domain);
    imgTmp = imageOf('Unity.TextMeshPro.dll');
    imgCore = imageOf('UnityEngine.CoreModule.dll');
    step('images tmp=' + imgTmp + ' core=' + imgCore);

    const kTmpGui = klass(imgTmp, 'TMPro', 'TextMeshProUGUI');
    const kTmpBase = klass(imgTmp, 'TMPro', 'TMP_Text');
    const kObject = klass(imgCore, 'UnityEngine', 'Object');
    const kComponent = klass(imgCore, 'UnityEngine', 'Component');
    const kTransform = klass(imgCore, 'UnityEngine', 'Transform');
    const kResources = klass(imgCore, 'UnityEngine', 'Resources');
    info.cls = { gui: !!kTmpGui, base: !!kTmpBase, object: !!kObject,
                 comp: !!kComponent, tr: !!kTransform, res: !!kResources };
    step('classes ' + JSON.stringify(info.cls));
    if (!kTmpGui || !kTmpBase || !kObject) { send(info); return; }

    const mGetText = c_mfn(kTmpBase, Memory.allocUtf8String('get_text'), 0);
    const mGetGo = c_mfn(kComponent, Memory.allocUtf8String('get_gameObject'), 0);
    const mGetTr = c_mfn(kComponent, Memory.allocUtf8String('get_transform'), 0);
    const mGetName = c_mfn(kObject, Memory.allocUtf8String('get_name'), 0);
    const mGetParent = c_mfn(kTransform, Memory.allocUtf8String('get_parent'), 0);
    step('methodes text=' + !!mGetText + ' go=' + !!mGetGo +
         ' tr=' + !!mGetTr + ' name=' + !!mGetName + ' parent=' + !!mGetParent);
    if (!mGetText || !mGetGo || !mGetName) { send(info); return; }

    const type = c_ctype(kTmpGui);
    step('type ' + type);

    let arr = null;
    let mFind = c_mfn(kObject, Memory.allocUtf8String('FindObjectsOfType'), 1);
    step('FindObjectsOfType ' + mFind);
    if (ok(mFind) && ok(type)) {
      const params = Memory.alloc(Process.pointerSize);
      params.writePointer(type);
      const exc = Memory.alloc(Process.pointerSize);
      exc.writePointer(ptr(0));
      arr = c_ri(mFind, ptr(0), params, exc);
      step('find -> ' + arr + ' exc=' + exc.readPointer());
    }
    if (!ok(arr) && kResources) {
      const mAll = c_mfn(kResources, Memory.allocUtf8String('FindObjectsOfTypeAll'), 1);
      step('FindObjectsOfTypeAll ' + mAll);
      if (ok(mAll) && ok(type)) {
        const params = Memory.alloc(Process.pointerSize);
        params.writePointer(type);
        const exc = Memory.alloc(Process.pointerSize);
        exc.writePointer(ptr(0));
        arr = c_ri(mAll, ptr(0), params, exc);
        step('findAll -> ' + arr + ' exc=' + exc.readPointer());
      }
    }

    const objs = arrayOf(arr);
    info.n = objs.length;
    step('objets ' + objs.length);
    send(info);

    function pathOf(comp) {
      try {
        const parts = [];
        const go = invoke(mGetGo, comp);
        const s0 = go ? strOf(invoke(mGetName, go)) : null;
        if (s0) parts.push(s0);
        let tr = invoke(mGetTr, comp);
        for (let d = 0; ok(tr) && d < 12; d++) {
          tr = invoke(mGetParent, tr);
          if (!ok(tr)) break;
          const s = strOf(invoke(mGetName, tr));
          if (s) parts.unshift(s);
        }
        return parts.join('/');
      } catch (e) { return '?'; }
    }

    let count = 0;
    for (const o of objs) {
      if (!ok(o)) continue;
      const text = strOf(invoke(mGetText, o));
      if (text === null) continue;
      send({ ev: 'UITXT', path: pathOf(o), text: text });
      if (++count >= 800) break;
    }
    step('textes ' + count);
    send({ ev: 'UISCAN_END', n: count });
  } catch (e) {
    info.err = String(e);
    send(info);
  }
}

for (const rva of [0x3b7a3e0, 0x3b79b50]) {
  try {
    Interceptor.attach(BASE.add(rva), { onEnter() { scan(); } });
    send({ ev: 'INFO', msg: 'uiscan arme sur RVA 0x' + rva.toString(16),
           base: BASE.toString() });
    break;
  } catch (e) {
    send({ ev: 'INFO', msg: 'hook 0x' + rva.toString(16) + ' echoue: ' + e.message });
  }
}
