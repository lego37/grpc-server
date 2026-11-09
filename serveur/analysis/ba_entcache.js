/*
 * ba_entcache.js - dump de `SteamInventory.EntitlementCache` (statique).
 *
 * `EntitlementCache` = Dictionary<IntKey<Entitlement>, EntitlementConfig>
 * (offset statique 0x40). Il est rempli par `OnSteamDefinitionsUpdated`
 * (0x183E812B0) a partir des itemdefs renvoyes par le proxy. Prouve qu'un
 * itemdef est *resolu* (boutique, collection, craft).
 *
 * Sortie : EVT {ev:'KEY', id} pour chaque cle, puis {ev:'SUM', ids, count}.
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

  function cstr(ptr) {
    try { return ptr.isNull() ? null : ptr.readUtf8String(); }
    catch (e) { return null; }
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
  if (klass.isNull()) { send({ ev: 'ERR', msg: 'SteamInventory introuvable' }); return; }

  const staticData = staticFieldData(klass);
  const fCache = fieldFromName(klass,
    Memory.allocUtf8String('EntitlementCache'));
  if (fCache.isNull()) { send({ ev: 'ERR', msg: 'EntitlementCache introuvable' }); return; }
  const off = Number(fieldOffset(fCache));
  const dict = staticData.add(off).readPointer();
  if (dict.isNull()) { send({ ev: 'ERR', msg: 'EntitlementCache null' }); return; }

  const dk = objectGetClass(dict);
  const fEntries = fieldFromName(dk, Memory.allocUtf8String('_entries'));
  const fCount = fieldFromName(dk, Memory.allocUtf8String('_count'));
  if (fEntries.isNull() || fCount.isNull()) {
    send({ ev: 'ERR', msg: 'champs _entries/_count introuvables' });
    return;
  }
  const eOff = Number(fieldOffset(fEntries));
  const cOff = Number(fieldOffset(fCount));
  const entries = dict.add(eOff).readPointer();
  const count = dict.add(cOff).readU32();
  send({ ev: 'DBG', off: off, eOff: eOff, cOff: cOff, count: count,
         entries: entries.toString() });
  if (entries.isNull()) { send({ ev: 'ERR', msg: '_entries null' }); return; }
  const len = entries.add(0x18).readU32();
  const data = entries.add(0x20);

  const ids = [];
  /* Entry<int,int,IntKey<uint>,ptr> : hashCode 0x0, next 0x4, key 0x8,
     valeur 0x10 ; stride 0x18. */
  for (let i = 0; i < len; i++) {
    const e = data.add(i * 0x18);
    if (e.readS32() < 0) continue;
    const key = e.add(0x8).readU32();
    const val = e.add(0x10).readPointer();
    if (val.isNull()) continue;
    ids.push(key);
    send({ ev: 'KEY', id: key });
  }
  ids.sort(function (a, b) { return a - b; });
  send({ ev: 'SUM', count: count, ids: ids });
}, 15000);