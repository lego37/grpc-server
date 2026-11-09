/*
 * ba_inventory2.js - etend ba_inventory.js aux appels Facepunch
 * (InventoryResult.get_ItemCount / GetItems) pour localiser l'arret.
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
  SteamInventoryUpdatedSignalCtor: 0x3e7e0b0,
  // Facepunch
  ItemCount: 0xa98600,
  GetItems: 0xa98780,
  ISteamGetResultItems: 0xa18f00,
  ISteamGetAllItems: 0xa197a0,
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
  BASE = Process.getModuleByName('GameAssembly.dll').base;
  fns = {
    IsConnected: fn(RVAS.IsConnected, 'uint8', []),
    HasReceivedFirstInventoryUpdate: fn(RVAS.HasReceivedFirstInventoryUpdate, 'uint8', []),
    GetOutStandingRequestInFlight: fn(RVAS.GetOutStandingRequestInFlight, 'uint8', []),
    GetExpectingInventoryUpdate: fn(RVAS.GetExpectingInventoryUpdate, 'uint8', []),
    GetAnyPendingCallsInParallel: fn(RVAS.GetAnyPendingCallsInParallel, 'uint8', []),
  };

  attach(RVAS.OnSteamInventoryUpdated, 'OnSteamInventoryUpdated',
         () => send({ ev: 'INV', what: 'OnSteamInventoryUpdated' }));
  attach(RVAS.PostInventoryTaskAsync, 'PostInventoryTaskAsync',
         () => send({ ev: 'INV', what: 'PostInventoryTaskAsync' }));
  attach(RVAS.UpdateInventoryFromSteamInternal, 'UpdateInventoryFromSteamInternal',
         () => send({ ev: 'INV', what: 'UpdateInventoryFromSteamInternal' }));
  attach(RVAS.UpdateInventoryFromSteam, 'UpdateInventoryFromSteam');
  attach(RVAS.FrontOnSteamInventoryUpdated, 'FrontOnSteamInventoryUpdated',
         () => send({ ev: 'INV', what: 'Front.OnSteamInventoryUpdated' }));
  attach(RVAS.SteamInventoryUpdatedSignalCtor, 'SteamInventoryUpdatedSignalCtor',
         () => send({ ev: 'INV', what: 'SteamInventoryUpdatedSignal..ctor' }));

  // Facepunch : combien d'items le client croit-il avoir ?
  attach(RVAS.ItemCount, 'ItemCount', (r) => {
    if (counters.ItemCount <= 10) {
      send({ ev: 'FP', what: 'ItemCount', value: r.toInt32() });
    }
  });
  attach(RVAS.GetItems, 'GetItems', (r) => {
    if (counters.GetItems <= 10) {
      send({ ev: 'FP', what: 'GetItems', ret: r.toString() });
    }
  });
  attach(RVAS.ISteamGetResultItems, 'ISteamGetResultItems', (r) => {
    if (counters.ISteamGetResultItems <= 10) {
      send({ ev: 'FP', what: 'ISteam.GetResultItems', ret: r.toInt32() });
    }
  });
  attach(RVAS.ISteamGetAllItems, 'ISteamGetAllItems', (r) => {
    if (counters.ISteamGetAllItems <= 10) {
      send({ ev: 'FP', what: 'ISteam.GetAllItems', ret: r.toInt32() });
    }
  });

  attach(RVAS.FinalizeLoginResponse, 'FinalizeLoginResponse', () => {
    const now = Date.now();
    if (now - lastFinalize < 500) return;
    lastFinalize = now;
    send({ ev: 'LOGIN', state: state(), calls: counters.FinalizeLoginResponse });
  });

  send({ ev: 'READY', base: BASE.toString(), state: state() });

  setInterval(() => {
    send({ ev: 'TICK', state: state(), calls: Object.assign({}, counters) });
  }, 5000);
}, 15000);