/*
 * ba_vtable.js - prouve la cible des deux appels virtuels de
 * RGameInstance.ProcessUpdate (slot +0x228 sur ServiceManager.GameServer puis
 * ServiceManager.FrontServer).
 *
 * Methode : a l'execution, on resout la classe via l'API IL2CPP exportee par
 * GameAssembly.dll (il2cpp_class_from_name), puis on cherche dans le bloc
 * Il2CppClass l'offset ou se trouve le pointeur de code de
 * ProcessUpdate (base + RVA). Si l'offset vaut 0x228, le call site est prouve.
 *
 *   node analysis/frida_run.mjs analysis/ba_vtable.js frontemu/frida_vtable.log
 *
 * Variables : BA_VTABLE_DELAY_MS (defaut 20000) pour attendre IL2CPP.
 */

'use strict';

const DELAY = 20000;
const RVAS = {
  'FrontServerIntegration': 0x3e38240,
  'GameServerIntegration': 0x3e4e020,
  // candidats concurrents (pour verifier qu'ils ne sont pas au slot)
  'Front.CleanupServiceConnection': 0x3e39960,
  'Front.ProcessRequestStream': 0x3e39d30,
  'Front.HandleApplicationQuit': 0x3e38070,
  'Game.ProcessRequestStream': 0x3e4e5b0,
  'Game.HandleApplicationQuit': 0x3e4dfb0,
};

let GA = null;
let BASE = null;

function resolveExports() {
  const get = (n) => {
    const mod = Process.getModuleByName('GameAssembly.dll');
    if (mod.getExportByName) return mod.getExportByName(n);
    return Module.findExportByName('GameAssembly.dll', n);
  };
  return {
    domGet: new NativeFunction(get('il2cpp_domain_get'), 'pointer', []),
    domAsm: new NativeFunction(get('il2cpp_domain_get_assemblies'), 'pointer',
                               ['pointer', 'pointer']),
    asmImg: new NativeFunction(get('il2cpp_assembly_get_image'), 'pointer', ['pointer']),
    imgName: new NativeFunction(get('il2cpp_image_get_name'), 'pointer', ['pointer']),
    clsFrom: new NativeFunction(get('il2cpp_class_from_name'), 'pointer',
                                ['pointer', 'pointer', 'pointer']),
  };
}

function readSize(buf) {
  try { return buf.readU64().toNumber(); } catch (e) { return buf.readU32(); }
}

function probe(api, image, cls, rva) {
  const ns = Memory.allocUtf8String('Uncapped');
  const nm = Memory.allocUtf8String(cls.split('.').pop());
  const klass = api.clsFrom(image, ns, nm);
  if (klass.isNull()) {
    send({ ev: 'VT', cls, err: 'class not found' });
    return;
  }

  const want = BASE.add(rva);
  const found = [];
  for (let off = 0x80; off < 0x600; off += 8) {
    let v;
    try { v = klass.add(off).readPointer(); } catch (e) { continue; }
    if (v.equals(want)) found.push(off);
  }

  let at228 = null, at230 = null;
  try { at228 = klass.add(0x228).readPointer().sub(BASE).toString(16); } catch (e) {}
  try { at230 = klass.add(0x230).readPointer().toString(); } catch (e) {}

  send({
    ev: 'VT',
    cls,
    rva: rva.toString(16),
    klass: klass.toString(),
    offsets: found.map(x => '0x' + x.toString(16)),
    slot228: at228,
    slot230: at230,
  });
}

function start() {
  const api = resolveExports();
  const image = (() => {
    const size = Memory.alloc(8);
    const arr = api.domAsm(api.domGet(), size);
    const n = readSize(size);
    const names = [];
    for (let i = 0; i < n; i++) {
      let asm, img, nm;
      try {
        asm = arr.add(i * Process.pointerSize).readPointer();
        img = api.asmImg(asm);
        nm = api.imgName(img).readUtf8String();
      } catch (e) { continue; }
      names.push(nm);
      if (nm === 'RGame.dll') return img;
    }
    send({ ev: 'VT', err: 'RGame.dll not found', images: names.slice(0, 40) });
    return null;
  })();

  if (!image) return;

  probe(api, image, 'FrontServerIntegration', RVAS['FrontServerIntegration']);
  probe(api, image, 'GameServerIntegration', RVAS['GameServerIntegration']);

  // candidats concurrents : meme classe, autres methodes
  const front = image;
  probe(api, front, 'FrontServerIntegration', RVAS['Front.CleanupServiceConnection']);
  probe(api, front, 'FrontServerIntegration', RVAS['Front.ProcessRequestStream']);
  probe(api, front, 'FrontServerIntegration', RVAS['Front.HandleApplicationQuit']);
  probe(api, front, 'GameServerIntegration', RVAS['Game.ProcessRequestStream']);
  probe(api, front, 'GameServerIntegration', RVAS['Game.HandleApplicationQuit']);
}

function waitModule() {
  try { GA = Process.getModuleByName('GameAssembly.dll'); } catch (e) { GA = null; }
  if (!GA) { setTimeout(waitModule, 500); return; }
  BASE = GA.base;
  send({ ev: 'VT', msg: 'module ok', base: BASE.toString() });
  setTimeout(start, DELAY);
}

waitModule();