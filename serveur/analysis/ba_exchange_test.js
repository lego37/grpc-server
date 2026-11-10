/*
 * ba_exchange_test.js - verifie LOT-30 en jeu : achat par `ExchangeItems`.
 *
 * Le 12/13/14/25 de la boutique mock sont servis en `type=Bundle` ; leur
 * contenu est de la monnaie (2 = HC, 3 = SC). L'achat en monnaie du jeu passe
 * par `SteamInventory.CraftItems` -> `CraftItemAsync` -> P/Invoke
 * `ISteamInventory.ExchangeItems` (prouve par desassemblage).
 *
 * Cet agent appelle l'export plat du proxy EXACTEMENT comme le fera le client :
 *   1. GetAllItems -> GetResultItems : releve l'instance de la monnaie (3) et
 *      les cles presentes dans `SteamInventory.InventoryCache` ;
 *   2. ExchangeItems(generate=[25]x1, destroy=[instance 3]x2000) ;
 *   3. attend le refresh 4701+4702, relit `InventoryCache` ;
 *   4. envoie {ev:'EXCH', ok, present25, sc_before, sc_after, updates}.
 *
 * Sortie attendue : ok=true, present25=true.
 */

'use strict';

const ARGS = (typeof BA_ARGS !== 'undefined') ? BA_ARGS : {};
const BUNDLE = Number(ARGS.BA_TARGET || 25);      /* def cible (bundle ou unite) */
const CURRENCY = Number(ARGS.BA_CURRENCY || 3);   /* 2 = HC, 3 = SC */
const DESTROY_QTY = Number(ARGS.BA_DESTROY_QTY || 0); /* 0 = disponible - 1 */

setTimeout(function () {
  let ga, proxy;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { send({ ev: 'ERR', msg: 'GameAssembly absent' }); return; }
  try { proxy = Process.getModuleByName('steam_api64.dll'); }
  catch (e) { send({ ev: 'ERR', msg: 'proxy absent' }); return; }

  const p = 'pointer';
  const u32 = 'uint32';

  /* --- lecture de SteamInventory.InventoryCache (memes offsets que
   *     ba_purchase_test.js) --------------------------------------------- */
  const ex = (n, ret, args) =>
    new NativeFunction(ga.getExportByName(n), ret, args);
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

  function cacheKeys() {
    const off = Number(fieldOffset(fieldFromName(klass,
      Memory.allocUtf8String('InventoryCache'))));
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

  const getAll = new NativeFunction(
    proxy.getExportByName('SteamAPI_ISteamInventory_GetAllItems'),
    'bool', [p, p]);
  const getStatus = new NativeFunction(
    proxy.getExportByName('SteamAPI_ISteamInventory_GetResultStatus'),
    'int', [p, 'int']);
  const getItems = new NativeFunction(
    proxy.getExportByName('SteamAPI_ISteamInventory_GetResultItems'),
    'bool', [p, 'int', p, p]);
  const destroy = new NativeFunction(
    proxy.getExportByName('SteamAPI_ISteamInventory_DestroyResult'),
    'void', [p, 'int']);
  const exchange = new NativeFunction(
    proxy.getExportByName('SteamAPI_ISteamInventory_ExchangeItems'),
    'bool', [p, p, p, p, u32, p, p, u32]);

  function readItems() {
    const handle = Memory.alloc(4);
    const count = Memory.alloc(4);
    if (!getAll(NULL, handle)) return null;
    if (getStatus(NULL, handle.readS32()) !== 1) return null;
    if (!getItems(NULL, handle.readS32(), NULL, count)) return null;
    const total = count.readU32();
    if (total === 0) { destroy(NULL, handle.readS32()); return []; }
    const buf = Memory.alloc(total * 16);
    count.writeU32(total);
    const ok = getItems(NULL, handle.readS32(), buf, count);
    destroy(NULL, handle.readS32());
    if (!ok) return null;
    const out = [];
    for (let i = 0; i < count.readU32(); i++) {
      out.push({
        instance: buf.add(i * 16).readU64(),
        def: buf.add(i * 16 + 8).readS32(),
        qty: buf.add(i * 16 + 12).readU16(),
      });
    }
    return out;
  }

  const before = readItems();
  if (before === null) { send({ ev: 'ERR', msg: 'readItems initial' }); return; }
  const scBefore = before.find(x => x.def === CURRENCY);
  const beforeKeys = cacheKeys();

  const genDefs = Memory.alloc(4);
  const genQty = Memory.alloc(4);
  genDefs.writeS32(BUNDLE);
  genQty.writeU32(1);

  const destroyIds = Memory.alloc(8);
  const destroyQty = Memory.alloc(4);
  destroyIds.writeU64(scBefore ? scBefore.instance : 0);
  destroyQty.writeU32(DESTROY_QTY > 0 ? DESTROY_QTY
    : Math.max(1, (scBefore ? scBefore.qty : 0) - 1));

  const callHandle = Memory.alloc(4);
  const ok = exchange(NULL, callHandle, genDefs, genQty, 1,
    destroyIds, destroyQty, 1);
  send({
    ev: 'CALL', ok: ok, handle: callHandle.readS32(),
    sc_before: scBefore ? scBefore.qty : -1,
    destroy: destroyQty.readU32(),
    cache_had_target: beforeKeys.indexOf(BUNDLE) >= 0,
  });

  setTimeout(function () {
    const after = readItems() || [];
    const scAfter = after.find(x => x.def === CURRENCY);
    const afterKeys = cacheKeys();
    send({
      ev: 'EXCH', ok: ok, target: BUNDLE,
      present: afterKeys.indexOf(BUNDLE) >= 0,
      sc_before: scBefore ? scBefore.qty : -1,
      sc_after: scAfter ? scAfter.qty : -1,
      updates: updates,
      sample: afterKeys.slice(0, 12),
    });
  }, 4000);
}, 20000);
