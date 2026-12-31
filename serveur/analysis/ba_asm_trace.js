/*
 * ba_asm_trace.js - trace ASM (Stalker) d'une fonction et de ses callees.
 *
 * Variables :
 *   BA_ASM_RVA   RVA de la fonction cible en hex (ex. 3e86920 = IsOwned)
 *   BA_ASM_MAX   nombre max d'evenements journalises (defaut 400)
 *   BA_ASM_CALLS 1 = ne garder que les appels (defaut 1)
 *
 *   node analysis/frida_run.mjs analysis/ba_asm_trace.js frontemu/frida_asm_isowned.log
 *
 * Sortie : une ligne par evenement {ev:'ASM', kind, from, to, sym}.
 * Permet de repondre a « que fait cet appel » et « quand est-il fait ».
 */

'use strict';

const CFG = (typeof BA_ARGS !== 'undefined') ? BA_ARGS : {};
const RVA = parseInt(CFG.BA_ASM_RVA || '3e86920', 16);
const MAX = parseInt(CFG.BA_ASM_MAX || '400', 10);
const CALLS_ONLY = (CFG.BA_ASM_CALLS || '1') === '1';

let BASE = null;
let sent = 0;
let total = 0;
let depth = 0;

function sym(addr) {
  try {
    const s = DebugSymbol.fromAddress(addr);
    return s && s.name ? s.name : null;
  } catch (e) {
    return null;
  }
}

setTimeout(() => {
  BASE = Process.getModuleByName('GameAssembly.dll').base;
  const target = BASE.add(RVA);
  send({ ev: 'READY', target: target.toString(), rva: '0x' + RVA.toString(16) });

  Interceptor.attach(target, {
    onEnter() {
      if (depth++ > 0) return;
      this.tid = Process.getCurrentThreadId();
      const tid = this.tid;
      send({ ev: 'ENTER', tid: tid });
      try {
        Stalker.follow(tid, {
          events: { call: true, ret: false, exec: false },
          onReceive(events) {
            const parsed = Stalker.parse(events, { annotate: true, stringify: false });
            for (const e of parsed) {
              total++;
              if (sent >= MAX) continue;
              const kind = e[0];
              if (CALLS_ONLY && kind !== 'call') continue;
              const from = e[1];
              const to = e[2];
              sent++;
              send({
                ev: 'ASM', kind: kind, from: from.toString(),
                to: to ? to.toString() : null,
                sym: to ? sym(to) : null,
                n: total,
              });
            }
          },
        });
      } catch (err) {
        send({ ev: 'ERR', msg: String(err) });
      }
    },
    onLeave() {
      depth = 0;
      try {
        Stalker.unfollow(this.tid);
        Stalker.flush();
      } catch (e) {}
      send({ ev: 'LEAVE', total: total });
    },
  });
}, 15000);