/*
 * ba_inventory3.js - trace complete de la chaine async d'inventaire.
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
  PostTaskMoveNext: 0x3e8d450,
  UpdateInventoryFromSteamInternal: 0x3e86190,
  UpdateInventoryFromSteam: 0x3e85c60,
  // Facepunch
  GetAllItemsStatic: 0xa5dfa0,
  GetAllItemsAsync: 0xa5e0a0,
  GetAllItemsAsyncMoveNext: 0xa613b0,
  GetAsync: 0xa98ae0,
  GetAsyncMoveNext: 0xa98df0,
  ItemCount: 0xa98600,
  GetItems: 0xa98780,
  _GetAllItems: 0xa19710,
  _GetResultItems: 0xa18e50,
  _GetResultStatus: 0xa18d30,
  _DestroyResult: 0xa19030,
};

let BASE = null;
let fns = {};
let counters = {};
let lastFinalize = 0;

function bump(n) { counters[n] = (counters[n] || 0) + 1; }
function fn(rva, ret, args) { return new NativeFunction(BASE.add(rva), ret, args); }

function state() {
  const call = (f) => { try { return f(); } catch (e) { return -1; } };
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
      onEnter() { bump(name); },
      onLeave(r) { if (onLeave) onLeave(r); },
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

  const log = (name, extra) => {
    if (counters[name] <= 20) send({ ev: 'CALL', what: name, extra: extra || null });
  };

  attach(RVAS.OnSteamInventoryUpdated, 'OnSteamInventoryUpdated', () => log('OnSteamInventoryUpdated'));
  attach(RVAS.PostInventoryTaskAsync, 'PostInventoryTaskAsync', () => log('PostInventoryTaskAsync'));
  attach(RVAS.PostTaskMoveNext, 'PostTaskMoveNext', () => log('PostTaskMoveNext'));
  attach(RVAS.UpdateInventoryFromSteamInternal, 'UpdateInventoryFromSteamInternal', () => log('UpdateInventoryFromSteamInternal'));
  attach(RVAS.UpdateInventoryFromSteam, 'UpdateInventoryFromSteam');
  attach(RVAS.FrontOnSteamInventoryUpdated, 'FrontOnSteamInventoryUpdated', () => log('FrontOnSteamInventoryUpdated'));

  attach(RVAS.GetAllItemsStatic, 'GetAllItemsStatic', (r) => { if (counters.GetAllItemsStatic <= 10) send({ ev: 'FP', what: 'GetAllItems', ret: r.toInt32() }); });
  attach(RVAS.GetAllItemsAsync, 'GetAllItemsAsync');
  attach(RVAS.GetAllItemsAsyncMoveNext, 'GetAllItemsAsyncMoveNext', () => log('GetAllItemsAsyncMoveNext'));
  attach(RVAS.GetAsync, 'GetAsync');
  attach(RVAS.GetAsyncMoveNext, 'GetAsyncMoveNext', () => log('GetAsyncMoveNext'));
  attach(RVAS.ItemCount, 'ItemCount', (r) => { if (counters.ItemCount <= 10) send({ ev: 'FP', what: 'ItemCount', value: r.toInt32() }); });
  attach(RVAS.GetItems, 'GetItems', () => { if (counters.GetItems <= 10) send({ ev: 'FP', what: 'GetItems' }); });
  attach(RVAS._GetAllItems, '_GetAllItems', (r) => { if (counters._GetAllItems <= 10) send({ ev: 'FP', what: '_GetAllItems', ret: r.toInt32() }); });
  attach(RVAS._GetResultItems, '_GetResultItems', (r) => { if (counters._GetResultItems <= 10) send({ ev: 'FP', what: '_GetResultItems', ret: r.toInt32() }); });
  attach(RVAS._GetResultStatus, '_GetResultStatus', (r) => { if (counters._GetResultStatus <= 10) send({ ev: 'FP', what: '_GetResultStatus', ret: r.toInt32() }); });
  attach(RVAS._DestroyResult, 'DestroyResult', () => { if (counters.DestroyResult <= 10) send({ ev: 'FP', what: 'DestroyResult' }); });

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