/*
 * ba_ui_find_test.js - teste les surcharges d'enumeration d'objets Unity.
 *
 * But : trouver une variante stable sur le build retail (certaines surcharges
 * provoquent une violation d'acces quand on les invoque via il2cpp).
 *
 * A lancer avec : node analysis/frida_run.mjs analysis/ba_ui_find_test.js
 */
'use strict';

const GA = Process.findModuleByName('GameAssembly.dll');
function fn(name, ret, args) {
  const p = GA.getExportByName(name);
  return p ? new NativeFunction(p, ret, args) : null;
}
function ok(p) { return p && !p.isNull() && p.compare(ptr(0x10000)) > 0; }
function log(msg) { send({ ev: 'FIND', msg: msg }); }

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
const c_attach = fn('il2cpp_thread_attach', 'pointer', ['pointer']);
const c_mname = fn('il2cpp_method_get_name', 'pointer', ['pointer']);
const c_pcount = fn('il2cpp_method_get_param_count', 'uint32', ['pointer']);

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
    send({ ev: 'FIND', exc: exc.readPointer().toString() });
    return null;
  }
  return ok(r) ? r : null;
}
function arrayInfo(arr) {
  try {
    if (!ok(arr)) return 'null';
    const n = arr.add(0x18).readS32();
    return 'n=' + n;
  } catch (e) { return 'err ' + e; }
}

function test(label, kClass, name, argc, args, withResources) {
  try {
    const mi = c_mfn(kClass, Memory.allocUtf8String(name), argc);
    if (!ok(mi)) { log(label + ': methode absente'); return; }
    const realName = c_mname(mi).readUtf8String();
    const pc = Number(c_pcount(mi));
    log(label + ': mi=' + mi + ' nom=' + realName + ' args=' + pc);
    const r = invoke(mi, ptr(0), args);
    log(label + ': resultat=' + r + ' ' + arrayInfo(r));
    if (ok(r)) {
      // premier element eventuel
      try {
        const n = r.add(0x18).readS32();
        if (n > 0) {
          const first = r.add(0x20).readPointer();
          log(label + ': premier=' + first);
        }
      } catch (e) {}
    }
  } catch (e) {
    log(label + ': ERREUR ' + e);
  }
}

function run() {
  try {
    const domain = c_dg();
    if (ok(c_attach)) log('thread_attach=' + c_attach(domain));
    const a = c_ao(domain, Memory.allocUtf8String('UnityEngine.CoreModule.dll'));
    const img = ok(a) ? c_ai(a) : null;
    const kObj = ok(img) ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
                                 Memory.allocUtf8String('Object')) : null;
    const kRes = ok(img) ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
                                 Memory.allocUtf8String('Resources')) : null;
    const kGo = ok(img) ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
                                Memory.allocUtf8String('GameObject')) : null;
    log('Object=' + kObj + ' Resources=' + kRes + ' GameObject=' + kGo);
    if (!ok(kObj) || !ok(kGo)) return;
    const t = c_tgo(c_ctype(kGo));
    log('System.Type GameObject=' + t);
    const box = Memory.alloc(Process.pointerSize);
    box.writePointer(t);
    const boolBox = Memory.alloc(8);
    boolBox.writeU8(0); // includeInactive=false
    const intBox = Memory.alloc(8);
    intBox.writeS32(0); // FindObjectsSortMode.None
    const box2 = Memory.alloc(Process.pointerSize * 2);
    box2.writePointer(t);
    box2.add(Process.pointerSize).writePointer(boolBox);
    const box3 = Memory.alloc(Process.pointerSize * 2);
    box3.writePointer(t);
    box3.add(Process.pointerSize).writePointer(intBox);

    test('FindObjectOfType(type)', kObj, 'FindObjectOfType', 1, [box]);
    test('FindObjectsOfType(type)', kObj, 'FindObjectsOfType', 1, [box]);
    test('FindObjectsOfType(type,false)', kObj, 'FindObjectsOfType', 2, [box2]);
    test('FindObjectsByType(type,None)', kObj, 'FindObjectsByType', 2, [box3]);
    test('FindObjectsOfTypeAll(type)', kObj, 'FindObjectsOfTypeAll', 1, [box]);
    test('Resources.FindObjectsOfTypeAll(type)', kRes, 'FindObjectsOfTypeAll', 1, [box]);
  } catch (e) {
    log('ERREUR GLOBALE ' + e + '\n' + (e.stack || ''));
  }
}

setTimeout(run, 1200);
