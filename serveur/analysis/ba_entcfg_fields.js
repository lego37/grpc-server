/*
 * ba_entcfg_fields.js - dump des champs d'EntitlementConfig resolus.
 *
 * Lit `SteamInventory.EntitlementCache` (statique +0x40) et, pour chaque
 * EntitlementConfig, lit :
 *   +0x10 _inventoryDef (InventoryDef) -> +0x10 Id
 *   +0x1C _entitlementItemType
 *   +0x38 _rarity      (doit venir de `tags`, pas de `rarity`)
 *   +0x3C _entitlementType
 *
 * Sortie : EVT {ev:'CFG', id, itemType, rarity, type} (plafonne).
 */

'use strict';

setTimeout(function () {
  let ga;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { send({ ev: 'ERR', msg: String(e) }); return; }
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
  const staticData = staticFieldData(klass);
  const off = Number(fieldOffset(fieldFromName(klass,
    Memory.allocUtf8String('EntitlementCache'))));
  const dict = staticData.add(off).readPointer();
  if (dict.isNull()) { send({ ev: 'ERR', msg: 'EntitlementCache null' }); return; }

  const dk = objectGetClass(dict);
  const eOff = Number(fieldOffset(fieldFromName(dk, Memory.allocUtf8String('_entries'))));
  const cOff = Number(fieldOffset(fieldFromName(dk, Memory.allocUtf8String('_count'))));
  const entries = dict.add(eOff).readPointer();
  const count = dict.add(cOff).readU32();
  const len = entries.add(0x18).readU32();
  const data = entries.add(0x20);

  const out = [];
  for (let i = 0; i < len && out.length < 200; i++) {
    const e = data.add(i * 0x18);
    if (e.readS32() < 0) continue;
    const key = e.add(0x8).readU32();
    const cfg = e.add(0x10).readPointer();
    if (cfg.isNull()) continue;
    const def = cfg.add(0x10).readPointer();
    const defId = def.isNull() ? -1 : def.add(0x10).readS32();
    out.push({
      ev: 'CFG', key: key, defId: defId,
      itemType: cfg.add(0x1C).readS32(),
      rarity: cfg.add(0x38).readS32(),
      type: cfg.add(0x3C).readS32(),
      sc: cfg.add(0x30).readS32(),
      hc: cfg.add(0x34).readS32(),
    });
  }
  send({ ev: 'SUM', count: count, dumped: out.length });
  for (const r of out) send(r);
}, 15000);
