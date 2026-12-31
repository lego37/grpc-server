# -*- coding: utf-8 -*-
"""LOT-34 - RewardService : XP de saison, quetes, notes, idempotence.

Verifie in-process :
  1. login : quetes journalieres REELLES servies (planning), login jour 1 ;
  2. fin de partie : les quetes sont completees -> XP de saison > 0, paliers de
     battle pass accordes (`new_rewards` non vide), `games_played` incremente ;
  3. idempotence : rejouer le meme `game_handle` n'ajoute pas d'XP ;
  4. les notes (`player_ratings`) sont presentes avec `player_handle`.

Usage :
    cd serveur/frontemu
    python -u smoke_reward_service.py
"""
import os
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, "gen"))

import front_emu  # noqa: E402
import reward_service  # noqa: E402

STATE = os.path.join(tempfile.gettempdir(), "ba_reward_smoke.json")
SID = 76561198000000042


def login():
    front_emu.CFG = None
    cfg = front_emu.Cfg()
    front_emu.CFG = cfg
    m = front_emu.mk("front_pb.FrontServerConsumer")
    m.message_context.id = 1
    d = m.steam_login_request.steam_login_request_data
    d.player_handle.steam_id = SID
    d.player_name = "RewardSmoke"
    for o in front_emu.process_front(m, cfg, "reward-smoke"):
        if o.HasField("login_response"):
            return cfg, o.login_response
    raise AssertionError("pas de login_response")


def end_of_game(game_name, win=True):
    eo = front_emu.mk("common_pb.EndOfGameRequest")
    eo.game_handle.game_name = game_name
    eo.game_mode = 1                    # MODE_1V1
    eo.update_rating = True
    # gagnant : l'armee 1 concede (comme le dump retail)
    eo.game_analytics_stats.army_conceded.append(False)   # armee 0 (locale)
    eo.game_analytics_stats.army_conceded.append(win)     # armee 1 concede si victoire
    tr = eo.game_stats.army_stat_trackers.add()
    for st in (1, 3, 4, 5, 7, 9, 11, 16, 17):
        s = tr.stats.add()
        s.stat.stat_type = st
        s.value = 1000000               # satisfait tous les criteres de quete
    eo.game_stats.army_stat_trackers.add()   # armee 1 (adverse)
    me = eo.players.add()
    me.alliance_id = 0
    me.army_id = 0
    me.rating.mmr = 1500.0
    me.rating.game_mode = 1
    ph = me.player_game_handle.player_handle_with_name
    ph.player_handle.steam_id = SID
    ph.player_name = "RewardSmoke"
    foe = eo.players.add()
    foe.alliance_id = 1
    foe.army_id = 1
    foe.rating.mmr = 1500.0
    foe.rating.game_mode = 1
    return eo


def main():
    reward_service.STATE_FILE = STATE
    try:
        os.remove(STATE)
    except OSError:
        pass
    ok = 0

    cfg, lr = login()
    nq = len(lr.daily_quests)
    assert nq > 0, "aucune quete journaliere servie"
    assert len(lr.profile_data.progression.daily_quests) == nq
    assert all(q.quest_config.id for q in lr.daily_quests)
    assert all(len(q.quest_config.reward) >= 1 for q in lr.daily_quests)
    idents = [q.quest_config.id for q in lr.daily_quests]
    r1v1 = lr.profile_data.account_data.ratings.rating_1v1
    assert r1v1.games_played == 0 and r1v1.mmr == 1500.0
    print("OK 1. login : %d quete(s) reelle(s) %s, mmr=%d"
          % (nq, idents, int(r1v1.mmr)))
    ok += 1

    ident = (SID, "RewardSmoke")
    xp0 = reward_service.season_xp(cfg, ident)
    r = front_emu.build_end_of_game_response(cfg, end_of_game("smoke-g1"), ident)
    xp1 = reward_service.season_xp(cfg, ident)
    assert xp1 > xp0, "XP de saison inchangee (%d -> %d)" % (xp0, xp1)
    assert len(r.new_rewards) >= 1, "aucune recompense accordee"
    assert r.progression.current_season.stat_source.stats[0].value == xp1
    assert len(r.player_ratings) >= 1
    assert r.player_ratings[0].player_handle.player_handle_with_name. \
        player_handle.steam_id == SID
    assert r.winning_alliance_id == 0, \
        "winning_alliance_id=%d (victoire -> 0)" % r.winning_alliance_id
    pr = r.player_ratings[0]
    assert pr.external_rating_prev != pr.external_rating, \
        "delta de note nul (%d == %d)" % (pr.external_rating_prev,
                                          pr.external_rating)
    gst = {int(s.stat.stat_type): int(s.value)
           for s in r.progression.global_stat_source.stats}
    assert gst.get(0) == 1 and gst.get(1) == 1, \
        "global_stat_source incomplet : %s" % gst
    st = reward_service.state_for(cfg, ident)
    assert st["games_played"] == 1 and st["games_won"] == 1
    kinds = []
    for n in r.new_rewards:
        for f in ("progression_reward", "game_played_reward", "quest_reward",
                  "daily_login_reward", "social_link_reward"):
            if n.HasField(f):
                kinds.append(f)
                break
        # aucun Reward nul : le client dereference sans test
        if n.HasField("game_played_reward"):
            assert n.game_played_reward.game_played_reward.reward.ByteSize() > 0
        if n.HasField("quest_reward"):
            assert n.quest_reward.reward_state.granted_reward.ByteSize() > 0
        if n.HasField("progression_reward"):
            assert n.progression_reward.reward_state.granted_reward.ByteSize() > 0
        if n.HasField("daily_login_reward"):
            assert n.daily_login_reward.reward_state.granted_reward.ByteSize() > 0
    print("OK 2. fin de partie : XP %d -> %d, %d recompense(s) %s, "
          "joue=%d gagne=%d" % (xp0, xp1, len(r.new_rewards), kinds,
                                st["games_played"], st["games_won"]))
    ok += 1

    r2 = front_emu.build_end_of_game_response(cfg, end_of_game("smoke-g1"), ident)
    xp2 = reward_service.season_xp(cfg, ident)
    assert xp2 == xp1, "idempotence cassee (%d -> %d)" % (xp1, xp2)
    assert reward_service.state_for(cfg, ident)["games_played"] == 1
    print("OK 3. idempotence : meme game_handle -> XP reste %d, joue=1" % xp2)
    ok += 1

    cfg3, lr3 = login()
    r3 = lr3.profile_data.account_data.ratings.rating_1v1
    assert r3.games_played == 1 and r3.mmr != 1500.0, \
        "notes non persistees (joue=%d mmr=%d)" % (r3.games_played, int(r3.mmr))
    hist = list(lr3.profile_data.account_data.game_history.recent_games)
    assert len(hist) >= 1, "historique de parties non persiste"
    print("OK 4. notes persistees : joue=%d, mmr=%d (Elo) ; historique=%d"
          % (r3.games_played, int(r3.mmr), len(hist)))
    ok += 1

    # --- 5. chemin reel du handler de partie (process_game) ---------------
    cfg5, _ = login()
    s = front_emu.GameSession("game-smoke")
    cm = front_emu.mk("game_pb.GameServerConsumer")
    cm.message_context.id = 1
    ph = cm.connect_request.player_handle
    ph.player_handle_with_name.player_handle.steam_id = SID
    ph.player_handle_with_name.player_name = "RewardSmoke"
    front_emu.process_game(cm, s)
    em = front_emu.mk("game_pb.GameServerConsumer")
    em.message_context.id = 2
    em.end_of_game_request.CopyFrom(end_of_game("smoke-g3"))
    front_emu.process_game(em, s)
    outs = []
    while not s.out.empty():
        outs.append(s.out.get())
    assert any(o.HasField("end_of_game_response") for o in outs), \
        "end_of_game_response non emise par process_game"
    print("OK 5. process_game : end_of_game_response emise (identite game)")
    ok += 1

    # --- 6. quetes hebdomadaires ------------------------------------------
    cfg6, lr6 = login()
    assert len(lr6.current_season.weekly_quests) >= 1, "pas de semaine"
    wq = list(lr6.current_season.weekly_quests[0].quests)
    assert len(wq) > 0, "aucune quete hebdo"
    assert all(q.quest_state.key.quest_type == 1 for q in wq)
    assert all(len(q.quest_config.reward) >= 1 for q in wq)
    wp = list(lr6.profile_data.progression.current_season.weekly_quests)
    assert len(wp) >= 1 and len(wp[0].quests) == len(wq)
    print("OK 6. hebdo : semaine %d, %d quete(s) %s"
          % (wp[0].weekly_id, len(wq),
             [q.quest_config.id for q in wq]))
    ok += 1

    print("\nREWARD SERVICE : %d/6 OK" % ok)
    return 0


if __name__ == "__main__":
    sys.exit(main())