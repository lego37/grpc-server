/*
 * ba_ui_methods.js - liste les methodes Find* de UnityEngine.Object.
 *
 * Sert a diagnostiquer la bonne surcharge a appeler pour enumerer les objets
 * (FindObjectsOfType / FindObjectsByType) dans le build retail.
 *
 * A lancer avec : node analysis/frida_run.mjs analysis/ba_ui_methods.js
 */
'use strict';

const GA = Process.findModuleByName('GameAssembly.dll');
function fn(name, ret, args) {
  const p = GA.getExportByName(name);
  return p ? new NativeFunction(p, ret, args) : null;
}
function ok(p) { return p && !p.isNull() && p.compare(ptr(0x10000)) > 0; }
function sendLine(msg) { send({ ev: 'UIM', msg: msg }); }

const c_dg = fn('il2cpp_domain_get', 'pointer', []);
const c_ao = fn('il2cpp_domain_assembly_open', 'pointer', ['pointer', 'pointer']);
const c_ai = fn('il2cpp_assembly_get_image', 'pointer', ['pointer']);
const c_cfn = fn('il2cpp_class_from_name', 'pointer',
                 ['pointer', 'pointer', 'pointer']);
const c_methods = fn('il2cpp_class_get_methods', 'pointer',
                     ['pointer', 'pointer']);
const c_mname = fn('il2cpp_method_get_name', 'pointer', ['pointer']);
const c_pcount = fn('il2cpp_method_get_param_count', 'uint32', ['pointer']);
const c_pname = fn('il2cpp_method_get_param_name', 'pointer',
                   ['pointer', 'uint32']);
const c_flags = fn('il2cpp_method_get_flags', 'uint32',
                   ['pointer', 'pointer']);

function scan() {
  try {
    const domain = c_dg();
    const a = c_ao(domain, Memory.allocUtf8String('UnityEngine.CoreModule.dll'));
    const img = ok(a) ? c_ai(a) : null;
    const kObj = ok(img)
      ? c_cfn(img, Memory.allocUtf8String('UnityEngine'),
              Memory.allocUtf8String('Object')) : null;
    sendLine('domain=' + domain + ' image=' + img + ' Object=' + kObj);
    if (!ok(kObj)) return;

    const iter = Memory.alloc(Process.pointerSize);
    iter.writePointer(ptr(0));
    let n = 0, shown = 0;
    while (true) {
      const mi = c_methods(kObj, iter);
      if (!ok(mi)) break;
      n++;
      const namePtr = c_mname(mi);
      const name = namePtr ? namePtr.readUtf8String() : '';
      if (name.indexOf('Find') === 0) {
        const pc = c_pcount(mi);
        const parts = [];
        for (let i = 0; i < pc; i++) {
          const pn = c_pname(mi, i);
          parts.push(pn ? pn.readUtf8String() : '?');
        }
        shown++;
        let flags = 0;
        try {
          const fp = Memory.alloc(4);
          fp.writeU32(0);
          flags = c_flags ? Number(c_flags(mi, fp)) : 0;
        } catch (_) {}
        sendLine(name + '(' + parts.join(',') + ') flags=0x' +
                 flags.toString(16) + ' mi=' + mi);
      }
    }
    sendLine('total methodes=' + n + ' Find*=' + shown);
  } catch (e) {
    sendLine('ERREUR ' + e + '\n' + (e.stack || ''));
  }
}

setTimeout(scan, 1200);
