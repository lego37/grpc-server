/*
 * ba_thread.js - prouve le thread des callbacks Steam.
 *
 * Hooke (des que GameAssembly est mappe, sans delai) :
 *   RGameSingleton.Awake             0x3DE5DC0  (thread principal Unity)
 *   RGameSingleton.Init              0x3DE6B00  (thread principal)
 *   RGameInstance.InitSystems        0x3DE1510  (thread principal)
 *   Uncapped.OnSteamInventoryUpdated 0x3E80F10  (callback)
 *   Uncapped.OnSteamDefinitionsUpdated 0x3E812B0 (callback)
 * + l'export du proxy SteamAPI_ManualDispatch_GetNextCallback (pompe).
 */

'use strict';

const T = {
  Awake: 0x3de5dc0,
  Init: 0x3de6b00,
  InitSystems: 0x3de1510,
  OnInv: 0x3e80f10,
  OnDefs: 0x3e812b0,
};

var installed = false;
var n = 0;

function emit(what, tid) {
  if (n++ > 300) return;
  send({ ev: 'TID', what: what, tid: tid });
}

function install() {
  if (installed) return true;
  let ga;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { return false; }
  try {
    for (const k of Object.keys(T)) {
      (function (rva, name) {
        Interceptor.attach(ga.base.add(rva), {
          onEnter() { emit(name, Process.getCurrentThreadId()); },
        });
      })(T[k], k);
    }
    try {
      const proxy = Process.findModuleByName('steam_api64.dll');
      const f = proxy.findExportByName('SteamAPI_ManualDispatch_GetNextCallback');
      if (f) {
        Interceptor.attach(f, {
          onEnter() { emit('Pump', Process.getCurrentThreadId()); },
        });
      }
    } catch (e) {
      send({ ev: 'ERR', what: 'pump', msg: String(e) });
    }
    installed = true;
    send({ ev: 'READY' });
    return true;
  } catch (e) {
    send({ ev: 'ERR', msg: String(e) });
    return false;
  }
}

if (!install()) {
  var t = 0;
  var timer = setInterval(function () {
    if (install() || ++t > 300) clearInterval(timer);
  }, 50);
}