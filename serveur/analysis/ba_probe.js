/*
 * ba_probe.js - sonde ciblee (cosmetiques + debrief).
 *
 *  1. CosmeticsUtils.LoadFromFlatBuffer(IntKey<CosmeticItem>[])
 *     -> liste des cosmetiques "connus" du client (a priori : les possedes).
 *        Si elle est vide hors-Steam, c'est la cause de la liste vide.
 *
 *  2. Cosmetics.EquipCosmeticAsset(slot, item)
 *     -> ce que le client equipe vraiment (au login, au changement de skin).
 *
 *  3. CosmeticsUtils.LoadFromProto(CosmeticLoadout, ...)
 *     -> ce que le serveur a servi dans LoginResponse.cosmetic_loadout.
 *
 *  4. ProvingGroundsMatchResultVM.UpdateDisplay
 *     -> chaine [this+0x118] -> [+0x20] -> [+0x18] (tableau vide du debrief).
 *
 * Journal : frida_probe.log (via ba_probe.mjs).
 */
'use strict';

const GAME = Process.getModuleByName('GameAssembly.dll');
const BASE = GAME.base;

const RVA = {
  EquipCosmeticAsset: 0x3CBFCB0,           // Cosmetics.EquipCosmeticAsset
  LoadFromProto: 0x3CC05B0,                // CosmeticsUtils.LoadFromProto
  LoadFromFlatBuffer: 0x3CC02D0,           // CosmeticsUtils.LoadFromFlatBuffer
  UpdateDisplay: 0x3C72260,                // ProvingGroundsMatchResultVM.UpdateDisplay
  IsOwned: 0x3E86920,                      // SteamInventory.IsOwned
};

function rva(p) { try { return 'il2cpp+0x' + p.sub(BASE).toString(16); } catch (e) { return '?'; } }

function clsName(objPtr) {
  try {
    if (objPtr.isNull()) return null;
    const k = objPtr.readPointer();
    if (k.isNull()) return null;
    return k.add(0x10).readPointer().readUtf8String();
  } catch (e) { return '<' + e.message + '>'; }
}

function arrLen(a) { try { return a.add(0x18).readS32(); } catch (e) { return '?'; } }

function arrInts(a, n) {
  const out = [];
  try {
    const len = Math.min(arrLen(a), n);
    for (let i = 0; i < len; i++) out.push(a.add(0x20 + i * 4).readS32());
  } catch (e) { out.push('<' + e.message + '>'); }
  return out;
}

// ---------------------------------------------------- 1. table des cosmetiques
Interceptor.attach(BASE.add(RVA.LoadFromFlatBuffer), {
  onEnter(args) {
    const a = args[0];
    send({ ev: 'FLATBUF', cls: clsName(a), len: arrLen(a), ids: arrInts(a, 120) });
  }
});

// ------------------------------------------------------- 2. equip cosmetique
Interceptor.attach(BASE.add(RVA.EquipCosmeticAsset), {
  onEnter(args) {
    // EquipCosmeticAsset(IntKey<CosmeticSlot> slot, IntKey<CosmeticItem> item)
    //   rcx=this(Cosmetics) edx=slot r8d=item
    send({ ev: 'EQUIP', slot: args[1].toInt32(), item: args[2].toInt32() });
  }
});

// --------------------------------------------------- 3. loadout du login
Interceptor.attach(BASE.add(RVA.LoadFromProto), {
  onEnter(args) {
    const lo = args[0];
    const o = { ev: 'LOADOUT', self: clsName(lo) };
    try {
      const names = ['fatality', 'army_color', 'hq_skin', 'expansion_skin',
                     'worker_skin', 'portrait', 'banner', 'emote_1',
                     'emote_2', 'emote_3', 'emote_4', 'spray'];
      for (let i = 0; i < names.length; i++) {
        const sub = lo.add(0x18 + i * 8).readPointer();
        if (!sub.isNull()) {
          const id = sub.add(0x18).readS32();
          if (id) o[names[i]] = id;
        }
      }
    } catch (e) { o.err = e.message; }
    send(o);
  }
});

// ------------------------------------------------- 4. SteamInventory.IsOwned
//    (static, IntKey<Entitlement> en ecx) : sert a filtrer la liste d'objets.
let ownedHits = 0;
Interceptor.attach(BASE.add(RVA.IsOwned), {
  onEnter(args) {
    this.key = args[0].toInt32();
    if (ownedHits < 40) send({ ev: 'ISOWNED', key: this.key });
  },
  onLeave(retval) {
    if (ownedHits < 40) {
      send({ ev: 'ISOWNED_RET', key: this.key, ret: retval.toInt32() });
      ownedHits++;
    }
  }
});

// ------------------------------------- 5. ecran de debrief (tableau vide)
Interceptor.attach(BASE.add(RVA.UpdateDisplay), {
  onEnter(args) {
    const self = args[0];
    const o = { ev: 'DEBRIEF', self: clsName(self) };
    try {
      const a = self.add(0x118).readPointer();
      o.a = clsName(a);
      const b = a.add(0x20).readPointer();
      o.b = clsName(b);
      const c = b.add(0x18).readPointer();
      o.c = clsName(c);
      o.cLen = arrLen(c);
      const d = a.add(0x18).readPointer();
      o.d = clsName(d);
      o.dLen = arrLen(d);
    } catch (e) { o.err = e.message; }
    send(o);
  }
});

send({ ev: 'INFO', msg: 'sonde installee', base: BASE.toString() });
