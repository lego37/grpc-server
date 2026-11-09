/*
 * ba_owned.js - verifie SteamInventory.IsOwned a l'execution (LOT-22/steam).
 * Logge (cle, resultat) pour chaque appel.
 */

'use strict';

const RVAS = {
  IsOwned: 0x3e86920,
  GetTotalItemCount: 0x3e869c0,
  HasReceivedFirstInventoryUpdate: 0x3e7e630,
};

let BASE = null;
let n = 0;
let yes = 0;

setTimeout(() => {
  BASE = Process.getModuleByName('GameAssembly.dll').base;
  try {
    Interceptor.attach(BASE.add(RVAS.IsOwned), {
      onEnter(args) {
        this.key = args[0].toInt32();   /* IntKey<Entitlement> passe dans ecx */
      },
      onLeave(ret) {
        const owned = ret.toInt32() & 0xff;
        n++;
        if (owned) yes++;
        if (n <= 200) send({ ev: 'OWNED', key: this.key, owned: owned });
        if (n === 200) send({ ev: 'SUM', calls: n, owned: yes });
      },
    });
    send({ ev: 'READY' });
  } catch (e) {
    send({ ev: 'ERR', msg: String(e) });
  }
  setInterval(() => send({ ev: 'SUM', calls: n, owned: yes }), 5000);
}, 15000);