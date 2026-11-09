/*
 * ba_enttable.js - dump de l'EntitlementTable retail via l'API IL2CPP.
 *
 * L'EntitlementTable (asset `InventoryServiceTable`) n'est ni dans l'export
 * AssetRipper ni dans les Addressables : on le lit A L'EXECUTION dans le client.
 * Chaque element porte `_id` (IntKey<Entitlement> == itemdefid Steam) et
 * `_definition` (EntitlementDefinition : `_devName`, `_itemType`,
 * `_bundle`, `_generator`).
 *
 * Sortie : EVT {ev:'ENT', id, devName, itemType, kind, items:[[id,qtyOrWeight]]}
 */

'use strict';

setTimeout(function () {
  let ga;
  try {
    ga = Process.getModuleByName('GameAssembly.dll');
  } catch (e) {
    send({ ev: 'ERR', msg: 'GameAssembly absent: ' + e });
    return;
  }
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
  const classGetName = ex('il2cpp_class_get_name', p, [p]);
  const fieldGetType = ex('il2cpp_field_get_type', p, [p]);
  const classFromType = ex('il2cpp_class_from_il2cpp_type', p, [p]);

  function cstr(ptr) {
    try { return ptr.isNull() ? null : ptr.readUtf8String(); }
    catch (e) { return null; }
  }
  function nameOf(obj) {
    try { return cstr(classGetName(objectGetClass(obj))); }
    catch (e) { return null; }
  }
  function arrLen(a) { return a.add(0x18).readU32(); }
  function arrData(a) { return a.add(0x20); }
  function fieldOff(klass, name) {
    const f = fieldFromName(klass, Memory.allocUtf8String(name));
    return f.isNull() ? -1 : Number(fieldOffset(f));
  }

  // --- image RGame -------------------------------------------------------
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

  const classU = (ns, nm) =>
    classFromName(image, Memory.allocUtf8String(ns), Memory.allocUtf8String(nm));

  const stKlass = classU('Uncapped', 'StaticTables');
  const etKlass = classU('Uncapped', 'EntitlementTable');
  if (stKlass.isNull() || etKlass.isNull()) {
    send({ ev: 'ERR', msg: 'classes introuvables' });
    return;
  }

  const staticData = staticFieldData(stKlass);
  const fTables = fieldOff(stKlass, 'Tables');
  const dict = staticData.add(fTables).readPointer();
  if (dict.isNull()) { send({ ev: 'ERR', msg: 'StaticTables.Tables null' }); return; }

  const dictKlass = objectGetClass(dict);
  const fEntries = fieldOff(dictKlass, '_entries');
  const fCount = fieldOff(dictKlass, '_count');
  const entries = dict.add(fEntries).readPointer();
  const count = dict.add(fCount).readU32();
  const entryLen = arrLen(entries);
  const data = arrData(entries);
  send({ ev: 'INFO', tables: count, entryLen: entryLen });

  // --- localise l'EntitlementTable --------------------------------------
  const etKlassObj = classFromName(image, Memory.allocUtf8String('Uncapped'),
    Memory.allocUtf8String('EntitlementTable'));
  let table = NULL;
  const stride = 0x18;
  for (let i = 0; i < entryLen; i++) {
    const e = data.add(i * stride);
    const hash = e.readS32();
    if (hash < 0) continue;
    const val = e.add(0x10).readPointer();
    if (val.isNull()) continue;
    const vn = nameOf(val);
    if (i < 120) send({ ev: 'TBL', i: i, val: vn });
    if (objectGetClass(val).equals(etKlassObj)) { table = val; break; }
  }
  if (table.isNull()) {
    // fallback : essayer d'autres stereotypes (stride 0x18 suppose vrai)
    send({ ev: 'ERR', msg: 'EntitlementTable non trouve dans Tables' });
    return;
  }

  // --- dump des elements -------------------------------------------------
  const fElements = fieldOff(objectGetClass(table), '_elements');
  const elems = table.add(fElements).readPointer();
  const total = arrLen(elems);
  const edata = arrData(elems);
  send({ ev: 'TABLE', count: total });

  for (let j = 0; j < total; j++) {
    const ent = edata.add(j * Process.pointerSize).readPointer();
    if (ent.isNull()) continue;
    const ek = objectGetClass(ent);
    const id = ent.add(fieldOff(ek, '_id')).readU32();
    const active = ent.add(fieldOff(ek, '_active')).readU8();
    const def = ent.add(fieldOff(ek, '_definition')).readPointer();
    const rec = { ev: 'ENT', id: id, active: active };
    if (!def.isNull()) {
      const dk = objectGetClass(def);
      rec.devName = cstr(def.add(fieldOff(dk, '_devName')).readPointer());
      rec.itemType = def.add(fieldOff(dk, '_itemType')).readS32();
      const bundle = def.add(fieldOff(dk, '_bundle')).readPointer();
      const gen = def.add(fieldOff(dk, '_generator')).readPointer();
      if (!bundle.isNull()) rec.kind = 'bundle';
      if (!gen.isNull()) rec.kind = 'generator';
      const desc = bundle.isNull() ? gen : bundle;
      if (!desc.isNull()) {
        const dck = objectGetClass(desc);
        const items = desc.add(fieldOff(dck, '_items')).readPointer();
        if (!items.isNull()) {
          const ln = arrLen(items);
          const idata = arrData(items);
          const out = [];
          for (let k = 0; k < ln; k++) {
            const d = idata.add(k * Process.pointerSize).readPointer();
            if (d.isNull()) { out.push(null); continue; }
            const dk2 = objectGetClass(d);
            out.push([
              d.add(fieldOff(dk2, '_itemId')).readU32(),
              d.add(fieldOff(dk2, '_quantity')).readU32(),
              d.add(fieldOff(dk2, '_weight')).readU32(),
            ]);
          }
          rec.items = out;
        }
      }
    }
    send(rec);
  }
  send({ ev: 'DONE' });
}, 15000);
