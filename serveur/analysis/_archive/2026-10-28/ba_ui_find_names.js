/*
 * ba_ui_find_names.js - teste GameObject.Find / FindWithTag sur des noms
 * courants, pour verifier que la creation de chaine IL2CPP fonctionne et
 * decouvrir le nom de la racine UI du menu retail.
 *
 * A lancer avec : node analysis/frida_run.mjs analysis/ba_ui_find_names.js
 */
'use strict';

const GA = Process.findModuleByName('GameAssembly.dll');
function fn(name, ret, args) {
  const p = GA.getExportByName(name);
  return p ? new NativeFunction(p, ret, args) : null;
}
function ok(p) { return p && !p.isNull() && p.compare(ptr(0x10000)) > 0; }
function log(msg) { send({ ev: 'NAMES', msg: msg }); }

const c_dg = fn('il2cpp_domain_get', 'pointer', []);
const c_ao = fn('il2cpp_domain_assembly_open', 'pointer', ['pointer', 'pointer']);
const c_ai = fn('il2cpp_assembly_get_image', 'pointer', ['pointer']);
const c_cfn = fn('il2cpp_class_from_name', 'pointer',
                 ['pointer', 'pointer', 'pointer']);
const c_mfn = fn('il2cpp_class_get_method_from_name', 'pointer',
                 ['pointer', 'pointer', 'int']);
const c_ri = fn('il2cpp_runtime_invoke', 'pointer',
                ['pointer', 'pointer', 'pointer', 'pointer']);
const c_snew = fn('il2cpp_string_new', 'pointer', ['pointer']);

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
  if (ok(exc.readPointer())) {
    log('exception=' + exc.readPointer());
    return null;
  }
  return ok(r) ? r : null;
}
function mstr(s) { return c_snew(Memory.allocUtf8String(s)); }
function call1(mi, s) {
  const sp = mstr(s);
  const box = Memory.alloc(Process.pointerSize);
  box.writePointer(sp);
  const r = invoke(mi, ptr(0), [box]);
  return r;
}
function arrayLen(a) {
  try { return ok(a) ? a.add(0x18).readS32() : -1; } catch (e) { return -2; }
}

function run() {
  try {
    const domain = c_dg();
    const a = c_ao(domain, Memory.allocUtf8String('UnityEngine.CoreModule.dll'));
    const img = ok(a) ? c_ai(a) : null;
    const kGo = ok(img) ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
                                Memory.allocUtf8String('GameObject')) : null;
    log('GameObject class=' + kGo);
    if (!ok(kGo)) return;
    const mFind = c_mfn(kGo, Memory.allocUtf8String('Find'), 1);
    const mTag = c_mfn(kGo, Memory.allocUtf8String('FindWithTag'), 1);
    log('Find=' + mFind + ' FindWithTag=' + mTag);
    const names = ['EventSystem', 'Main Camera', 'MainCamera', 'Canvas',
                   'Canvas (1)', 'ScreenCanvas', 'UI', 'UI Root', 'UIRoot',
                   'MainMenu', 'MainMenu(Clone)', 'MainMenuScreen',
                   'Main Menu', 'MenuRoot', 'RGameUI', 'GameCanvas',
                   'UICamera', 'Camera', 'Battle Aces'];
    for (const n of names) {
      log('Find("' + n + '") = ' + call1(mFind, n));
    }
    const tags = ['MainCamera', 'UICamera', 'Untagged'];
    for (const t of tags) {
      const r = call1(mTag, t);
      log('FindWithTag("' + t + '") = ' + r + ' len=' + arrayLen(r));
    }
  } catch (e) {
    log('ERREUR ' + e + '\n' + (e.stack || ''));
  }
}

setTimeout(run, 1200);
