/*
 * ba_eog_probe.js - mesure la fin de partie (Proving Grounds + XP joueur).
 *
 * Hooks (build retail 37822) :
 *   ShowProvingGroundsPostGameUI  0x3dd5260 -> (justWon, retour, MaxLevelProgress, stat)
 *   ProvingGroundsRuntime.FromProto   0x3dd5d40
 *   ProvingGroundsRuntime.UpdateState 0x3dd5eb0
 *   QuestProgressVM.RefreshViewModel  0x3d624a0 -> (matchXp, bonus, total, zeroReason)
 *   MatchResultVM.RefreshViewModel    0x3d6b8f0 -> (rating, ratingChange, showing)
 *
 * Sortie : une ligne EVT par fait.
 */

'use strict';

const RVAS = {
  ShowPG: 0x3dd5260,
  PGFromProto: 0x3dd5d40,
  PGUpdateState: 0x3dd5eb0,
  QuestRefresh: 0x3d624a0,
  MatchResultRefresh: 0x3d610b0,
};

setTimeout(function () {
  let ga;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { send({ ev: 'ERR', msg: 'GameAssembly absent' }); return; }
  const B = ga.base;
  const p = 'pointer';

  function attach(rva, name, onLeave) {
    try {
      Interceptor.attach(B.add(rva), {
        onEnter(a) { this.self = a[0]; this.a1 = a[1]; },
        onLeave(r) { onLeave(this, r); },
      });
      send({ ev: 'HOOK', name: name });
    } catch (e) { send({ ev: 'ERR', name: name, msg: String(e) }); }
  }

  function u64(ptr, off) {
    try { return ptr.add(off).readU64().toString(); } catch (e) { return '?'; }
  }
  function u32(ptr, off) {
    try { return ptr.add(off).readS32(); } catch (e) { return '?'; }
  }

  attach(RVAS.ShowPG, 'ShowPG', function (s, r) {
    send({ ev: 'SHOWPG', justWon: s.a1.toInt32(), ret: r.toInt32(),
           maxProgress: u64(s.self, 0x20), currentLevel: u32(s.self, 0x34),
           totalProgress: u64(s.self, 0x38), pgStat: u32(s.self, 0x98) });
  });
  attach(RVAS.PGFromProto, 'PGFromProto', function (s) {
    send({ ev: 'PG_FROMPROTO', maxProgress: u64(s.self, 0x20),
           currentLevel: u32(s.self, 0x34), totalProgress: u64(s.self, 0x38) });
  });
  attach(RVAS.PGUpdateState, 'PGUpdateState', function (s) {
    send({ ev: 'PG_UPDATESTATE', maxProgress: u64(s.self, 0x20),
           currentLevel: u32(s.self, 0x34), totalProgress: u64(s.self, 0x38) });
  });
  attach(RVAS.QuestRefresh, 'QuestVM', function (s) {
    send({ ev: 'QUESTVM', matchXp: u64(s.self, 0x88),
           bonus: u64(s.self, 0x90), total: u64(s.self, 0x98),
           zeroReason: u32(s.self, 0x80) });
  });
  attach(RVAS.MatchResultRefresh, 'MatchResultVM', function (s) {
    send({ ev: 'MATCHRESULT', showRating: u32(s.self, 0x75),
           showChange: u32(s.self, 0x76), league: u32(s.self, 0x78),
           rating: u32(s.self, 0x7c), ratingChange: u32(s.self, 0x80),
           changeType: u32(s.self, 0x84) });
  });

  send({ ev: 'READY', base: B.toString() });
}, 15000);
