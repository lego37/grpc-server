# -*- coding: utf-8 -*-
"""LOT-33 - piste Proving Grounds reelle (bug 18446744073709551615/0).

Verifie, in-process, que le login sert la piste REELLE
(`ProvingGroundsDefinition`, 6 paliers, seuils 1..5) :
  1. `LoginResponse.progression_proving_grounds` porte 6 items de config ;
  2. `ProfileData.progression.proving_grounds` porte 6 items d'etat ;
  3. le seuil maximal est 5 (> 0), donc `MaxLevelProgress > 0` et
     `ShowProvingGroundsPostGameUI` (0x183DD5260) est faux apres un 1v1 ;
  4. les types de recompense sont respectes (5 = FEATURE_UNLOCK, autres =
     ENTITLEMENT) ;
  5. `--pg-items 0` reproduit bien l'ancien bug (piste vide) : garde-fou.

Usage :
    cd serveur/frontemu
    python -u smoke_proving_grounds.py
"""
import os
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, "gen"))

import front_emu  # noqa: E402

STATE = os.path.join(tempfile.gettempdir(), "ba_pg_smoke.json")


def login(pg_items=-1):
    cfg = front_emu.Cfg()
    cfg.pg_items = pg_items
    front_emu.CFG = cfg
    m = front_emu.mk("front_pb.FrontServerConsumer")
    m.message_context.id = 1
    m.steam_login_request.steam_login_request_data.SetInParent()
    for o in front_emu.process_front(m, cfg, "pg-smoke"):
        if o.HasField("login_response"):
            return o.login_response, cfg
    raise AssertionError("aucun login_response")


def main():
    front_emu.COSMETIC_STATE_FILE = STATE
    try:
        os.remove(STATE)
    except OSError:
        pass
    ok = 0

    # --- 1-4. piste reelle par defaut ------------------------------------
    lr, cfg = login(-1)
    pg = lr.progression_proving_grounds
    items = list(pg.progression_config.items)
    assert len(items) == 6, "config PG : %d item(s) au lieu de 6" % len(items)
    thresholds = [it.criteria.criteria[0].value for it in items]
    assert max(thresholds) == 5, thresholds
    assert sorted(thresholds) == [1, 2, 3, 4, 5, 5], thresholds
    rewards = [(it.id, it.reward.reward_type) for it in items]
    assert dict(rewards)[5] == 1, "palier 5 doit etre FEATURE_UNLOCK"
    assert dict(rewards)[6] == 0, "palier 6 doit etre ENTITLEMENT"
    state = list(lr.profile_data.progression.proving_grounds.items)
    assert len(state) == 6, "etat PG : %d item(s)" % len(state)
    assert all(s.state == 0 for s in state), "0 victoire -> aucun palier accorde"
    print("OK 1-4. piste reelle : 6 paliers, seuils %s, max=5, "
          "reward_type=%s" % (thresholds, rewards))
    ok += 1

    # --- 5. garde-fou : --pg-items 0 = piste vide (ancien bug) -----------
    lr0, _ = login(0)
    pg0 = lr0.progression_proving_grounds
    assert len(pg0.progression_config.items) == 0, \
        "--pg-items 0 doit laisser la piste VIDE"
    assert len(lr0.profile_data.progression.proving_grounds.items) == 0
    print("OK 5. --pg-items 0 => piste vide (reproduit le bug si utilise)")
    ok += 1

    # --- 6. daily login : cle track_id=1 + 7 jours reels -----------------
    lr1, _ = login(-1)
    dl = lr1.daily_login_rewards_track
    assert dl.daily_login_reward_track_config.id == 1
    assert dl.daily_login_reward_track_state.key.track_id == 1, \
        "daily login : track_id=%d (attendu 1)" % \
        dl.daily_login_reward_track_state.key.track_id
    days = list(dl.daily_login_reward_track_state.items)
    assert len(days) == 7, "daily login : %d jour(s) au lieu de 7" % len(days)
    ents = [d.granted_reward.entitlement.list[0].id for d in days]
    assert ents == [236, 209, 50, 246, 156, 196, 202], ents
    pd_days = list(lr1.profile_data.progression.daily_login_reward_track.items)
    assert len(pd_days) == 7
    assert lr1.profile_data.progression.daily_login_reward_track.key.track_id == 1
    print("OK 6. daily login : track_id=1, 7 jours, entitlements %s" % ents)
    ok += 1

    # --- 7. reponse de fin de partie : progression complete ---------------
    lr3, cfg3 = login(-1)
    eo = front_emu.mk("common_pb.EndOfGameRequest")
    eo.winning_alliance_id = 0
    eo.game_mode = 1
    r = front_emu.build_end_of_game_response(cfg3, eo)
    pg_end = list(r.progression.proving_grounds.items)
    assert len(pg_end) == 6, "end_of_game PG items=%d" % len(pg_end)
    bp = r.progression.current_season.battle_pass
    assert len(bp.battle_pass_free.items) == 9, len(bp.battle_pass_free.items)
    assert len(bp.battle_pass_paid.items) == 11, len(bp.battle_pass_paid.items)
    assert len(r.progression.daily_login_reward_track.items) == 7
    assert r.feature_flags == cfg3.feature_flags
    print("OK 7. end_of_game_response : PG=%d, BP free=%d paid=%d, daily=%d"
          % (len(pg_end), len(bp.battle_pass_free.items),
             len(bp.battle_pass_paid.items),
             len(r.progression.daily_login_reward_track.items)))
    ok += 1

    print("\nPROVING GROUNDS / LOGIN STATE : %d/4 OK" % ok)
    return 0


if __name__ == "__main__":
    sys.exit(main())