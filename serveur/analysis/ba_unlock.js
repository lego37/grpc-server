/*
 * ba_unlock.js - mesure le deblocage des unites et des entitlements.
 *
 * Rattache (build retail 37822) :
 *   GetUnitUnlockedFlags   0x3e2e320  -> (unitType, flags)
 *       flag 4  = Owned (SteamInventory.IsOwned)
 *       flag 8  = free rotation (IsUnitInFreeRotation, appartenance a la liste)
 *       flag 16 = flag global d'AccountData ([+0x18] & 0x10)
 *   SteamInventory.IsOwned 0x3e86920  -> (entitlement, owned)
 *   OnSteamInventoryUpdated 0x3e80f10 -> compteur
 *   HasReceivedFirstInventoryUpdate 0x3e7e630 -> etat
 *
 * Sortie : une ligne EVT par fait, puis SUM periodiques.
 */

'use strict';

const RVAS = {
  GetUnitUnlockedFlags: 0x3e2e320,
  IsOwned: 0x3e86920,
  OnSteamInventoryUpdated: 0x3e80f10,
  HasReceivedFirstInventoryUpdate: 0x3e7e630,
};

let BASE = null;
let ownedCalls = 0;
let ownedYes = 0;
let unitCalls = 0;
let unitOwned = 0;      /* bit 4 */
let unitInvalid = 0;    /* bit 2 */
let unitRot = 0;        /* bit 8 */
const unitSeen = {};

function flagsText(f) {
  let s = [];
  if (f & 2) s.push('invalid');
  if (f & 4) s.push('OWNED');
  if (f & 8) s.push('rotation');
  if (f & 0x10) s.push('b10');
  return s.join('|') || '0';
}

setTimeout(() => {
  BASE = Process.getModuleByName('GameAssembly.dll').base;
  try {
    const first = new NativeFunction(
      BASE.add(RVAS.HasReceivedFirstInventoryUpdate), 'uint8', []);
    Interceptor.attach(BASE.add(RVAS.OnSteamInventoryUpdated), {
      onEnter() {
        send({ ev: 'INV_UPDATED', firstUpdate: first() });
      },
    });
    Interceptor.attach(BASE.add(RVAS.IsOwned), {
      onEnter(args) { this.key = args[0].toInt32(); },
      onLeave(ret) {
        const owned = ret.toInt32() & 0xff;
        ownedCalls++;
        if (owned) ownedYes++;
        if (ownedCalls <= 250) {
          send({ ev: 'OWNED', key: this.key, owned: owned });
        }
      },
    });
    Interceptor.attach(BASE.add(RVAS.GetUnitUnlockedFlags), {
      onEnter(args) { this.unit = args[1].toInt32(); },
      onLeave(ret) {
        const f = ret.toInt32();
        unitCalls++;
        if (f & 4) unitOwned++;
        if (f & 2) unitInvalid++;
        if (f & 8) unitRot++;
        unitSeen[this.unit] = f;
        if (unitCalls <= 300) {
          send({ ev: 'UNIT', unit: this.unit, flags: f,
                 txt: flagsText(f) });
        }
      },
    });
    send({ ev: 'READY', base: BASE.toString() });
  } catch (e) {
    send({ ev: 'ERR', msg: String(e) });
  }
  setInterval(() => send({
    ev: 'SUM',
    ownedCalls: ownedCalls, ownedYes: ownedYes,
    unitCalls: unitCalls, unitOwned: unitOwned,
    unitInvalid: unitInvalid, unitRot: unitRot,
    distinctUnits: Object.keys(unitSeen).length,
    firstUpdate: (function () {
      try {
        return new NativeFunction(
          BASE.add(RVAS.HasReceivedFirstInventoryUpdate), 'uint8', [])();
      } catch (e) { return -1; }
    })(),
  }), 5000);
}, 15000);
