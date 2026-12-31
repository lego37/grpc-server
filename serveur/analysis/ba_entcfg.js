/*
 * ba_entcfg.js - logge chaque `EntitlementConfig(InventoryDef)` construit.
 *
 * Prouve qu'un itemdef est *resolu* par le client (EntitlementCache) :
 * `EntitlementConfig..ctor` est appele pour chaque `InventoryDef` renvoye par
 * `SteamInventory.GetDefinitions()`.
 *
 * Sortie : EVT {ev:'DEF', id}
 */

'use strict';

const RVA = 0x3e74af0; /* EntitlementConfig(InventoryDef) */

setTimeout(function () {
  let BASE;
  try {
    BASE = Process.getModuleByName('GameAssembly.dll').base;
  } catch (e) {
    send({ ev: 'ERR', msg: String(e) });
    return;
  }
  const seen = {};
  try {
    Interceptor.attach(BASE.add(RVA), {
      onEnter(args) {
        try {
          const def = args[1];
          const id = def.add(0x10).readS32();
          seen[id] = (seen[id] || 0) + 1;
          send({ ev: 'DEF', id: id, n: seen[id] });
        } catch (e) {
          send({ ev: 'ERR2', msg: String(e) });
        }
      },
    });
    send({ ev: 'READY' });
  } catch (e) {
    send({ ev: 'ERR', msg: String(e) });
    return;
  }
  setInterval(function () {
    send({ ev: 'SUM', ids: Object.keys(seen).map(Number)
      .sort(function (a, b) { return a - b; }) });
  }, 5000);
}, 15000);