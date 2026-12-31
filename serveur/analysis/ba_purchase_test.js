/*
 * ba_purchase_test.js - verifie LOT-25 en jeu : StartPurchase reel via le
 * proxy, puis lecture de `SteamInventory.InventoryCache` (items possedes).
 *
 * 1. attend 15 s (login + premier inventaire) ;
 * 2. appelle l'export plat `SteamAPI_ISteamInventory_StartPurchase(12, 1)` ;
 * 3. attend 2 s, lit `InventoryCache` (+0x30) et cherche la cle 12 ;
 * 4. envoie {ev:'BUY', handle, present, keys}.
 *
 * Sortie attendue : present:true (le client a reflete l'achat).
 */

'use strict';

const DEF = 12;

setTimeout(function () {
  let ga;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { send({ ev: 'ERR', msg: 'GameAssembly absent' }); return; }
  let proxy = null;
  try { proxy = Process.getModuleByName('steam_api64.dll'); }
  catch (e) { send({ ev: 'ERR', msg: 'proxy absent' }); return; }

  const ex = (n, ret, args) =>
    new NativeFunction(ga.getExportByName(n), ret, args);
  const p = 'pointer';
  const domainGet = ex('il2cpp_domain_get', p, []);
  const getAssemblies = ex('il2cpp_domain_get_assemblies', p, [p, p]);
  const asmGetImage = ex('il2cpp_assembly_get_image', p, [p]);
  const imageGetName = ex('il2cpp_image_get_name', p, [p]);
  const classFromName = ex('il2cpp_class_from_name', p, [p, p, p]);
  const fieldFromName = ex('il2cpp_class_get_field_from_name', p, [p, p]);
  const fieldOffset = ex('il2cpp_field_get_offset', 'size_t', [p]);
  const staticFieldData = ex('il2cpp_class_get_static_field_data', p, [p]);
  const objectGetClass = ex('il2cpp_object_get_class', p, [p]);

  function cstr(q) {
    try { return q.isNull() ? null : q.readUtf8String(); } catch (e) { return null; }
  }

  let image = NULL;
  const nRef = Memory.alloc(Process.pointerSize);
  const asms = getAssemblies(domainGet(), nRef);
  const n = nRef.readUInt();
  for (let i = 0; i < n; i++) {
    const img = asmGetImage(asms.add(i * Process.pointerSize).readPointer());
    const nm = cstr(imageGetName(img));
    if (nm === 'RGame' || nm === 'RGame.dll') { image = img; break; }
  }
  if (image.isNull()) { send({ ev: 'ERR', msg: 'image RGame introuvable' }); return; }
  const klass = classFromName(image, Memory.allocUtf8String('Uncapped'),
    Memory.allocUtf8String('SteamInventory'));

  function keysOf(fieldName) {
    const off = Number(fieldOffset(fieldFromName(klass,
      Memory.allocUtf8String(fieldName))));
    const dict = staticFieldData(klass).add(off).readPointer();
    if (dict.isNull()) return [];
    const dk = objectGetClass(dict);
    const eOff = Number(fieldOffset(fieldFromName(dk,
      Memory.allocUtf8String('_entries'))));
    const entries = dict.add(eOff).readPointer();
    if (entries.isNull()) return [];
    const len = entries.add(0x18).readU32();
    const data = entries.add(0x20);
    const out = [];
    for (let i = 0; i < len; i++) {
      const e = data.add(i * 0x18);
      if (e.readS32() < 0) continue;
      out.push(e.add(0x8).readU32());
    }
    return out;
  }

  let updates = 0;
  try {
    Interceptor.attach(ga.base.add(0x3e80f10), { onEnter() { updates++; } });
  } catch (e) { /* ignore */ }

  const start = new NativeFunction(
    proxy.getExportByName('SteamAPI_ISteamInventory_StartPurchase'),
    'bool', [p, p, p, 'uint32', p]);
  const defs = Memory.alloc(4);
  const qtys = Memory.alloc(4);
  const handle = Memory.alloc(4);
  defs.writeS32(DEF);
  qtys.writeU32(1);
  handle.writeS32(0);

  const before = keysOf('InventoryCache');
  send({ ev: 'BEFORE', has: before.indexOf(DEF) >= 0, keys: before.length });
  const ok = start(NULL, defs, qtys, 1, handle);
  send({ ev: 'CALL', ok: ok, handle: handle.readS32() });

  setTimeout(function () {
    const after = keysOf('InventoryCache');
    const owned = keysOf('InventoryCache').indexOf(DEF);
    send({ ev: 'BUY', def: DEF, present: after.indexOf(DEF) >= 0,
           before: before.length, after: after.length,
           updates: updates, sample: after.slice(0, 20) });
  }, 2500);
}, 15000);