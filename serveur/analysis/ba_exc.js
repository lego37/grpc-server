/*
 * ba_exc.js - traceur d'EXCEPTIONS pour Battle Aces (IL2CPP / Unity 2022.3).
 *
 * But : quand le client se ferme "sechement" (crash natif 0xe06d7363, aucune
 * exception dans Player.log), recuperer l'exception MANAGED qui s'est
 * echappee, avec son type, son message, sa pile managed et la pile native.
 *
 * Hooks :
 *   il2cpp_raise_exception        (export) : tout throw managed (bruyant mais
 *                                   on garde les N premiers, cf. CAP_RAISE)
 *   il2cpp_unhandled_exception    (export) : l'exception qui n'a ete attrapee
 *                                   par personne -> c'est elle qui tue le jeu
 *   RaiseException                (KERNELBASE) : le throw C++ final
 *                                   (code 0xE06D7363) + pile native
 *
 * Disposition memoire de Il2CppException (libil2cpp 2022.3) :
 *   +0x00 klass        +0x08 monitor
 *   +0x10 className (Il2CppString*)   +0x18 message (Il2CppString*)
 *   +0x20 inner_exception              +0x28 trace_ips
 *   +0x30 stack_trace (Il2CppString*)
 * Il2CppString : +0x10 longueur (int32), +0x14 caracteres UTF-16.
 */

'use strict';

const CAP_RAISE = 400;          // au-dela, on ne journalise plus les throws
let nRaise = 0;

function rva(p) {
  try {
    const m = Process.getModuleByName('GameAssembly.dll');
    if (p.compare(m.base) >= 0 && p.compare(m.base.add(m.size)) < 0)
      return 'il2cpp+0x' + p.sub(m.base).toString(16);
  } catch (e) { }
  return p.toString();
}

function csString(p) {
  try {
    if (!p || p.isNull()) return null;
    const len = p.add(0x10).readS32();
    if (len < 0 || len > 4000) return '<len=' + len + '>';
    return p.add(0x14).readUtf16String(len);
  } catch (e) { return '<' + e.message + '>'; }
}

function cString(p) {
  try {
    if (!p || p.isNull()) return null;
    return p.readUtf8String();
  } catch (e) { return '<' + e.message + '>'; }
}

function excInfo(ex) {
  const o = {};
  try {
    const klass = ex.readPointer();
    const nameFn = klass.isNull() ? null : klass.add(0x10).readPointer();
    // il2cpp_class_get_name est exporte : plus sur que de deviner
    o.cls = cString(il2cpp_class_get_name(klass));
    o.ns = cString(il2cpp_class_get_namespace(klass));
  } catch (e) { o.clsErr = e.message; }
  try { o.className = csString(ex.add(0x10).readPointer()); } catch (e) { }
  try { o.message = csString(ex.add(0x18).readPointer()); } catch (e) { }
  try { o.stack = csString(ex.add(0x30).readPointer()); } catch (e) { }
  try {
    const inner = ex.add(0x20).readPointer();
    if (!inner.isNull()) {
      o.inner = { cls: cString(il2cpp_class_get_name(inner.readPointer())),
                  message: csString(inner.add(0x18).readPointer()) };
    }
  } catch (e) { }
  try { o.raw = hexdump(ex, { length: 0x40, ansi: false }); } catch (e) { }
  return o;
}

function bt(ctx) {
  try {
    return Thread.backtrace(ctx, Backtracer.FUZZY)
      .slice(0, 24)
      .map(a => rva(a));
  } catch (e) { return ['<' + e.message + '>']; }
}

const mod = Process.getModuleByName('GameAssembly.dll');
const raiseFn = mod.getExportByName('il2cpp_raise_exception');
const unhandledFn = mod.getExportByName('il2cpp_unhandled_exception');
const il2cpp_class_get_name = mod.getExportByName('il2cpp_class_get_name');
const il2cpp_class_get_namespace = mod.getExportByName('il2cpp_class_get_namespace');

send({ ev: 'INFO', msg: 'module ' + mod.base + ' taille 0x' + mod.size.toString(16),
       raise: rva(raiseFn), unhandled: rva(unhandledFn) });

Interceptor.attach(raiseFn, {
  onEnter(args) {
    this.ex = args[0];
    nRaise++;
    this.keep = nRaise <= CAP_RAISE;
    if (!this.keep) return;
    const info = excInfo(this.ex);
    info.ev = 'RAISE';
    info.n = nRaise;
    info.from = rva(this.returnAddress);
    send(info);
  }
});

Interceptor.attach(unhandledFn, {
  onEnter(args) {
    const info = excInfo(args[0]);
    info.ev = 'UNHANDLED';
    info.bt = bt(this.context);
    send(info);
  }
});

try {
  const raiseException = Module.getGlobalExportByName('RaiseException');
  Interceptor.attach(raiseException, {
    onEnter(args) {
      const code = args[0].toUInt32();
      if (code !== 0xE06D7363) return;
      const o = { ev: 'CPPTHROW', code: '0x' + code.toString(16),
                  nparams: args[2].toUInt32() };
      try {
        const a1 = args[3].readPointer();          // &args[0]
        const objPtr = a1.add(Process.pointerSize).readPointer();  // args[1]
        o.obj = objPtr.toString();
        const ex = objPtr.readPointer();           // Il2CppExceptionWrapper::ex
        o.ex = ex.toString();
        Object.assign(o, excInfo(ex));
      } catch (e) { o.readErr = e.message; }
      o.bt = bt(this.context);
      send(o);
    }
  });
} catch (e) {
  send({ ev: 'INFO', msg: 'RaiseException hook indisponible: ' + e.message });
}

send({ ev: 'INFO', msg: 'hooks installes' });
