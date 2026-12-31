/*
 * ba_rarity_fix.js - RECONSTRUCTION : rend la rarete visible.
 *
 * Constat mesure : `EntitlementConfig._rarity` (+0x38) reste 0 (None) pour
 * toutes les configs, meme avec `tags=Common` (voir steam_stack/services/11).
 *
 * Ce script ecrit `_rarity` dans `SteamInventory.EntitlementCache` pour les
 * configs ou il vaut 0, d'apres une table par defid (defaut : Common = 1).
 * C'est une reconstruction explicite, pas le retail.
 *
 * Sortie : EVT {ev:'FIX', total, fixed}.
 */

'use strict';

/* defid -> RarityType (None=0, Common=1, Rare=2, Epic=3, Legendary=4).
 * Vide = tout Common. Remplir ici pour distinguer des items. */
const RARITY = {
  // ex. 137: 3, 139: 3, 146: 2,
};
const DEFAULT = 1;

setTimeout(function () {
  let ga;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { send({ ev: 'ERR', msg: 'GameAssembly absent' }); return; }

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
  const off = Number(fieldOffset(fieldFromName(klass,
    Memory.allocUtf8String('EntitlementCache'))));

  function apply() {
    const staticData = staticFieldData(klass);
    const dict = staticData.add(off).readPointer();
    if (dict.isNull()) return null;
    const dk = objectGetClass(dict);
    const eOff = Number(fieldOffset(fieldFromName(dk,
      Memory.allocUtf8String('_entries'))));
    const entries = dict.add(eOff).readPointer();
    if (entries.isNull()) return null;
    const len = entries.add(0x18).readU32();
    const data = entries.add(0x20);
    let total = 0, fixed = 0;
    const sample = [];
    for (let i = 0; i < len; i++) {
      const e = data.add(i * 0x18);
      if (e.readS32() < 0) continue;
      const key = e.add(0x8).readU32();
      const cfg = e.add(0x10).readPointer();
      if (cfg.isNull()) continue;
      total++;
      if (cfg.add(0x38).readS32() === 0) {
        const v = (RARITY[key] !== undefined) ? RARITY[key] : DEFAULT;
        cfg.add(0x38).writeS32(v);
        fixed++;
      }
      if (sample.length < 3) sample.push([key, cfg.add(0x38).readS32()]);
    }
    return { total: total, fixed: fixed, sample: sample };
  }

  let r = apply();
  if (r) send({ ev: 'FIX', total: r.total, fixed: r.fixed, sample: r.sample });

  /* Les definitions sont reconstruites a chaque 4702 (~7.5 s) : on reapplique
   * immediatement apres `OnSteamDefinitionsUpdated` (VA 0x183E812B0). */
  try {
    Interceptor.attach(ga.base.add(0x3e812b0), {
      onLeave: function () {
        const x = apply();
        if (x) send({ ev: 'FIX', total: x.total, fixed: x.fixed, sample: x.sample, hook: 1 });
      },
    });
    send({ ev: 'HOOK', what: 'OnSteamDefinitionsUpdated' });
  } catch (e) {
    send({ ev: 'ERR', msg: 'hook: ' + e });
  }

  setInterval(function () {
    const x = apply();
    if (x && x.fixed) send({ ev: 'FIX', total: x.total, fixed: x.fixed, sample: x.sample });
  }, 3000);
}, 15000);
