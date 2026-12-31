/*
 * ba_inventory.js - mesure la mise a jour d'inventaire Steam et le critere de
 * FinalizeLoginResponse.
 *
 * But : quand le proxy sert des items (GetAllItems -> handle OK), le login
 * reste bloque. On lit a l'execution :
 *   - SteamInventory.IsConnected / HasReceivedFirstInventoryUpdate
 *   - GetOutStandingRequestInFlight / GetExpectingInventoryUpdate
 *   - OnSteamInventoryUpdated / PostInventoryTaskAsync / UpdateInventoryFromSteamInternal
 *   - FrontServerIntegration.FinalizeLoginResponse (appels + etat)
 *
 *   node analysis/frida_run.mjs analysis/ba_inventory.js frontemu/frida_inventory.log
 *
 * Variables : BA_INV_UNLOCK=1 force aussi IsOwned -> true (contournement).
 */

'use strict';

const RVAS = {
  FinalizeLoginResponse: 0x3e3f030,
  FrontOnSteamInventoryUpdated: 0x3e40bd0,
  IsConnected: 0x3e7e570,
  HasReceivedFirstInventoryUpdate: 0x3e7e630,
  GetOutStandingRequestInFlight: 0x3e7f870,
  GetExpectingInventoryUpdate: 0x3e7f930,
  GetAnyPendingCallsInParallel: 0x3e7f810,
  OnSteamInventoryUpdated: 0x3e80f10,
  PostInventoryTaskAsync: 0x3e82d80,
  UpdateInventoryFromSteamInternal: 0x3e86190,
  UpdateInventoryFromSteam: 0x3e85c60,
  IsOwned: 0x3e86920,
};

let BASE = null;
let fns = {};
let counters = {};
let lastFinalize = 0;

function bump(name) {
  counters[name] = (counters[name] || 0) + 1;
}

function fn(rva, ret, args) {
  return new NativeFunction(BASE.add(rva), ret, args);
}

function state() {
  const call = (f) => {
    try { return f(); } catch (e) { return -1; }
  };
  return {
    connected: call(fns.IsConnected),
    firstUpdate: call(fns.HasReceivedFirstInventoryUpdate),
    outstanding: call(fns.GetOutStandingRequestInFlight),
    expecting: call(fns.GetExpectingInventoryUpdate),
    pending: call(fns.GetAnyPendingCallsInParallel),
  };
}

function attach(rva, name, onLeave) {
  try {
    Interceptor.attach(BASE.add(rva), {
      onEnter(args) { bump(name); },
      onLeave(retval) { if (onLeave) onLeave(retval); },
    });
    return true;
  } catch (e) {
    send({ ev: 'ERR', name, msg: String(e) });
    return false;
  }
}

setTimeout(() => {
  const mod = Process.getModuleByName('GameAssembly.dll');
  BASE = mod.base;

  fns = {
    IsConnected: fn(RVAS.IsConnected, 'uint8', []),
    HasReceivedFirstInventoryUpdate: fn(RVAS.HasReceivedFirstInventoryUpdate, 'uint8', []),
    GetOutStandingRequestInFlight: fn(RVAS.GetOutStandingRequestInFlight, 'uint8', []),
    GetExpectingInventoryUpdate: fn(RVAS.GetExpectingInventoryUpdate, 'uint8', []),
    GetAnyPendingCallsInParallel: fn(RVAS.GetAnyPendingCallsInParallel, 'uint8', []),
  };

  const ok = [];
  ok.push(attach(RVAS.OnSteamInventoryUpdated, 'OnSteamInventoryUpdated',
                 () => send({ ev: 'INV', what: 'OnSteamInventoryUpdated' })));
  ok.push(attach(RVAS.PostInventoryTaskAsync, 'PostInventoryTaskAsync',
                 () => send({ ev: 'INV', what: 'PostInventoryTaskAsync' })));
  ok.push(attach(RVAS.UpdateInventoryFromSteamInternal, 'UpdateInventoryFromSteamInternal',
                 () => send({ ev: 'INV', what: 'UpdateInventoryFromSteamInternal' })));
  ok.push(attach(RVAS.UpdateInventoryFromSteam, 'UpdateInventoryFromSteam'));
  ok.push(attach(RVAS.FrontOnSteamInventoryUpdated, 'FrontOnSteamInventoryUpdated',
                 () => send({ ev: 'INV', what: 'Front.OnSteamInventoryUpdated' })));

  attach(RVAS.FinalizeLoginResponse, 'FinalizeLoginResponse', () => {
    const now = Date.now();
    if (now - lastFinalize < 500) return;
    lastFinalize = now;
    send({ ev: 'LOGIN', state: state(), calls: counters.FinalizeLoginResponse });
  });

  send({ ev: 'READY', base: BASE.toString(), attached: ok.filter(Boolean).length,
         state: state() });

  setInterval(() => {
    send({ ev: 'TICK', state: state(), calls: Object.assign({}, counters) });
  }, 5000);
}, 15000);