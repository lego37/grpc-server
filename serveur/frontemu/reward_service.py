# -*- coding: utf-8 -*-
"""RewardService monolithique (LOT-34).

Implemente le contrat documente dans
`Documentation/reseau_et_steam/services/11_reward_service.md` :

    EndOfGameRequest        -> progression + new_rewards + ratings
    ReconcileProgression    -> progression + new_rewards + flags
    ServiceEvent            -> daily quests + progression + echeances

C'est le service qui manquait : FrontEmu renvoyait la progression du login sans
jamais appliquer le resultat de la partie (XP, victoires, quetes, notes).

Sources de verite :
  - quetes reelles : `_quests_real.json` (QuestTable + QuestDefinition) ;
  - planning journalier : `_dailyquests_schedule.json` ;
  - XP : les quetes recompensent la stat 2 (`REWARD_TYPE_STAT`) ; c'est la
    SEULE source d'XP prouvee (aucun asset ne definit d'XP par partie) ;
  - MMR : AUCUNE formule dans le contrat -> Elo reconstruction (documentee).

Etat persistant : `reward_state.json` (par steam_id).
"""
import json
import os
import time

from google.protobuf import descriptor_pool, message_factory

POOL = descriptor_pool.Default()
AREA = os.path.dirname(os.path.abspath(__file__))
STATE_FILE = os.path.join(AREA, "reward_state.json")
QUESTS_FILE = os.path.normpath(os.path.join(
    AREA, "..", "analysis", "_quests_real.json"))
SCHEDULE_FILE = os.path.normpath(os.path.join(
    AREA, "..", "analysis", "_dailyquests_schedule.json"))
WEEKLY_FILE = os.path.normpath(os.path.join(
    AREA, "..", "analysis", "_weeklyquests_schedule.json"))

STAT_RANKED_WON = 0
STAT_RANKED_PLAYED = 1
STAT_XP = 2
QUEST_TYPE_DAILY = 0
QUEST_TYPE_WEEKLY = 1
REWARD_STATE_NONE = 0
REWARD_STATE_GRANTED = 2
ELO_K = 32


def mk(full_name):
    return message_factory.GetMessageClass(
        POOL.FindMessageTypeByName(full_name))()


def deep_fill(msg, depth=2):
    for f in msg.DESCRIPTOR.fields:
        if f.is_repeated or f.message_type is None:
            continue
        sub = getattr(msg, f.name)
        sub.SetInParent()
        if depth > 0:
            deep_fill(sub, depth - 1)
    return msg


def _load(path, key):
    try:
        with open(path, encoding="utf-8") as f:
            return json.load(f).get(key) or {}
    except (OSError, ValueError):
        return {}


QUESTS = _load(QUESTS_FILE, "quests")
SCHEDULE = _load(SCHEDULE_FILE, "schedule") or []
WEEKLY = _load(WEEKLY_FILE, "schedule") or []


# --------------------------------------------------------------------------
# Etat persistant
# --------------------------------------------------------------------------
def _utc_day(now=None):
    return int((now if now is not None else time.time()) // 86400)


def _default_player():
    return {
        "mmr": None,
        "games_played": 0,
        "games_won": 0,
        "streak": 0,
        "season_xp": 0,
        "granted_games": [],
        "daily_quests": {},     # "day" -> {quest_id: bool}
        "weekly_quests": {},    # "week_id" -> {quest_id: bool}
        "login_day": 0,         # jour courant de la piste (0 = rien accorde)
        "login_last_day": -1,   # derniere date UTC ou un jour a ete accorde
        "recent_games": [],     # historique (game_handle, unix_time)
    }


def ensure_state(cfg):
    state = getattr(cfg, "reward_state", None)
    if state is None:
        try:
            with open(STATE_FILE, encoding="utf-8") as f:
                state = json.load(f)
        except (OSError, ValueError):
            state = {}
        if not isinstance(state, dict):
            state = {}
        cfg.reward_state = state
    return state


def state_for(cfg, ident):
    state = ensure_state(cfg)
    key = str(ident[0]) if ident and ident[0] else "default"
    entry = state.get(key)
    if not isinstance(entry, dict):
        entry = _default_player()
        state[key] = entry
    for k, v in _default_player().items():
        entry.setdefault(k, v)
    return entry


def save_state(cfg):
    state = ensure_state(cfg)
    try:
        with open(STATE_FILE, "w", encoding="utf-8", newline="\n") as f:
            json.dump(state, f, indent=1, ensure_ascii=False, sort_keys=True)
            f.write("\n")
    except OSError:
        pass


def season_xp(cfg, ident):
    return int(state_for(cfg, ident).get("season_xp") or 0)


def set_season_xp(cfg, ident, value):
    state_for(cfg, ident)["season_xp"] = int(value)
    save_state(cfg)


# --------------------------------------------------------------------------
# Quetes
# --------------------------------------------------------------------------
def daily_quest_ids(now=None):
    """Ids des quetes du jour (planning reel, rotation par jour UTC)."""
    if not SCHEDULE:
        return []
    first = min(int(e.get("start") or 0) for e in SCHEDULE)
    idx = (_utc_day(now) - (first // 86400)) % len(SCHEDULE)
    entry = SCHEDULE[idx]
    groups = [g for g in (entry.get("groups") or []) if g]
    return list(groups[0]) if groups else []


def weekly_slot(now=None):
    """(weekly_id, [quest ids]) de la semaine courante (rotation /7 jours)."""
    if not WEEKLY:
        return 0, []
    first = min(int(e.get("start") or 0) for e in WEEKLY)
    idx = ((_utc_day(now) - (first // 86400)) // 7) % len(WEEKLY)
    entry = WEEKLY[idx]
    groups = [g for g in (entry.get("groups") or []) if g]
    return int(entry.get("id") or 0), (list(groups[0]) if groups else [])


def _fill_reward(r, spec):
    rt = int(spec.get("reward_type", 0))
    r.reward_type = rt
    if rt == 0:
        r.entitlement.list.add().id = int(spec.get("entitlement") or 0)
    elif rt == 1:
        r.feature_unlock.list.add().feature = int(spec.get("feature") or 0)
    elif rt == 2:
        it = r.stats.list.add()
        it.stat.stat.stat_type = int(spec.get("stat_type") or 0)
        it.stat.value = int(spec.get("value") or 0)
    return r


def quest_runtime(qid, granted, qtype=QUEST_TYPE_DAILY):
    """Construit un `common_pb.QuestRuntimeState` depuis l'asset."""
    q = QUESTS.get(str(qid))
    qrs = mk("common_pb.QuestRuntimeState")
    deep_fill(qrs, 2)
    uid = int(qid) + (100000 if qtype == QUEST_TYPE_WEEKLY else 0)
    if not q:
        qrs.quest_config.id = qid
        qrs.quest_state.key.quest_id = qid
        qrs.quest_state.key.quest_type = qtype
        qrs.quest_state.instance_id = uid
        return qrs
    qc = qrs.quest_config
    qc.id = qid
    first = None
    for spec in q.get("rewards") or []:
        rw = _fill_reward(qc.reward.add(), spec)
        if first is None:
            first = rw
    qc.criteria.operator = 0
    for c in q.get("criteria") or []:
        cr = qc.criteria.criteria.add()
        cr.stat.stat_type = int(c.get("stat_type") or 0)
        cr.operator = int(c.get("operator") or 0)
        cr.value = int(c.get("value") or 0)
    qc.queue_type = int(q.get("queue_type") or 0)
    qs = qrs.quest_state
    qs.instance_id = uid
    qs.key.quest_id = int(qid)
    qs.key.quest_type = qtype
    it = qs.items.add()
    deep_fill(it, 2)
    it.state = REWARD_STATE_GRANTED if granted else REWARD_STATE_NONE
    if first is not None:
        it.granted_reward.CopyFrom(first)
    return qrs


def _quest_xp(qid):
    total = 0
    for spec in (QUESTS.get(str(qid)) or {}).get("rewards") or []:
        if int(spec.get("reward_type", 0)) == 2 and \
                int(spec.get("stat_type") or 0) == STAT_XP:
            total += int(spec.get("value") or 0)
    return total


def _quest_met(qid, statmap):
    q = QUESTS.get(str(qid))
    if not q:
        return False
    crits = q.get("criteria") or []
    if not crits:
        return False
    for c in crits:
        have = int(statmap.get(int(c.get("stat_type") or 0), 0))
        need = int(c.get("value") or 0)
        if int(c.get("operator") or 0) == 0 and have < need:
            return False
    return True


# --------------------------------------------------------------------------
# Application au login
# --------------------------------------------------------------------------
def login_quests(cfg, ident, now=None):
    """(liste QuestRuntimeState, dict quest_id -> accorde) du jour."""
    st = state_for(cfg, ident)
    day = _utc_day(now)
    granted = st["daily_quests"].get(str(day))
    if not isinstance(granted, dict):
        granted = {}
        st["daily_quests"][str(day)] = granted
    out = []
    for qid in daily_quest_ids(now):
        out.append(quest_runtime(qid, bool(granted.get(str(qid)))))
    return out, granted


def login_weekly(cfg, ident, now=None):
    """(WeeklyQuestsRuntimeState, WeeklyQuestsProgression) de la semaine."""
    st = state_for(cfg, ident)
    wid, ids = weekly_slot(now)
    granted = st["weekly_quests"].setdefault(str(wid), {})
    runtime = mk("common_pb.WeeklyQuestsRuntimeState")
    prog = mk("common_pb.WeeklyQuestsProgression")
    prog.weekly_id = wid
    for qid in ids:
        qrs = quest_runtime(qid, bool(granted.get(str(qid))), QUEST_TYPE_WEEKLY)
        runtime.quests.add().CopyFrom(qrs)
        qasp = prog.quests.add()
        deep_fill(qasp, 2)          # state ET stat_source presents (non null)
        qasp.state.CopyFrom(qrs.quest_state)
        qasp.stat_source.source_type = 1
        qasp.stat_source.source_key.season_id = 1
        qasp.stat_source.source_key.progression_id = 1
    return runtime, prog


def login_day(cfg, ident, now=None):
    """Etat de la piste Daily Login : numero de jour accorde (0..7)."""
    st = state_for(cfg, ident)
    day = _utc_day(now)
    if st["login_last_day"] != day:
        st["login_last_day"] = day
        st["login_day"] = (int(st.get("login_day") or 0) % 7) + 1
        save_state(cfg)
    return int(st.get("login_day") or 1)


# --------------------------------------------------------------------------
# Fin de partie
# --------------------------------------------------------------------------
def _local_player(eo, steam_id):
    for p in eo.players:
        ph = p.player_game_handle
        if ph.HasField("player_handle_with_name") and \
                ph.player_handle_with_name.player_handle.steam_id == steam_id:
            return p
    return None


def _local_army(cfg, ident):
    """Index de l'armee du joueur local (GameData servi).

    Le client n'envoie NI `players` NI `winning_alliance_id` : le seul lien
    vers l'identite est le GameData servi (armees[].players[].player_handle).
    """
    steam = ident[0] if ident else 0
    gd = getattr(cfg, "game_data", None)
    if gd is None:
        return 0
    try:
        for idx, a in enumerate(gd.game_config.armies):
            for p in a.players:
                ph = p.player_handle_with_name
                if ph.player_handle.steam_id == steam:
                    return idx
    except (AttributeError, ValueError):
        pass
    return 0


def _winner_from_conceded(eo, army_index):
    """True si l'armee `army_index` a gagne (l'autre a concede).

    Mesure : le client envoie `game_analytics_stats.army_conceded` (ex.
    `[False, True, ...]` = l'armee 1 a concede, l'armee 0 gagne) et
    `game_stats.army_stat_trackers` (une entree par armee reelle).
    """
    conceded = list(eo.game_analytics_stats.army_conceded)
    n = len(eo.game_stats.army_stat_trackers)
    if n == 0:
        n = len(conceded)
    real = conceded[:n]
    if army_index < 0 or army_index >= len(real):
        return False
    if real[army_index]:
        return False
    return any(real)


def _match_statmap(eo, army_index):
    """{stat_type: valeur} de l'armee `army_index` du game_stats."""
    out = {}
    stats = eo.game_stats
    trackers = list(stats.army_stat_trackers)
    if 0 <= army_index < len(trackers):
        for s in trackers[army_index].stats:
            out[int(s.stat.stat_type)] = int(s.value)
    return out


def apply_end_of_game(cfg, eo, ident):
    """Applique le resultat d'une partie ; retourne un dict de deltas.

    Idempotent par (game_handle, joueur) : une reconnexion qui renvoie le meme
    `end_of_game_request` n'accorde pas deux fois l'XP ni les recompenses.
    """
    st = state_for(cfg, ident)
    steam_id = ident[0] if ident else 0
    game_name = eo.game_handle.game_name if eo.HasField("game_handle") else ""
    game_key = game_name or ("ck:%d" % eo.final_checksum) if eo.HasField(
        "final_checksum") else "frame:%d" % eo.frame_game_ended
    if game_key in (st.get("granted_games") or []):
        return {"new_rewards": [], "xp_gained": 0, "won": False,
                "duplicate": True, "game_key": game_key}
    st["granted_games"] = (st.get("granted_games") or [])[-64:] + [game_key]

    me = _local_player(eo, steam_id)
    win_ally = int(eo.winning_alliance_id) if eo.HasField(
        "winning_alliance_id") else 0
    my_ally = int(me.alliance_id) if me is not None and me.HasField(
        "alliance_id") else -1
    army_index = int(me.army_id) if me is not None and me.HasField("army_id") \
        else _local_army(cfg, ident)
    # Le client n'envoie pas `winning_alliance_id` : deduire le gagnant de
    # `game_analytics_stats.army_conceded` (prouve sur le dump de partie).
    if eo.HasField("winning_alliance_id") and my_ally >= 0:
        won = win_ally != 0 and my_ally == win_ally
    else:
        won = _winner_from_conceded(eo, army_index)

    st["games_played"] = int(st.get("games_played") or 0) + 1
    if won:
        st["games_won"] = int(st.get("games_won") or 0) + 1
        st["streak"] = int(st.get("streak") or 0) + 1
    else:
        st["streak"] = 0

    # --- criteres de quetes : stats sim du match + stats compte a jour -----
    statmap = _match_statmap(eo, army_index)
    statmap[STAT_RANKED_PLAYED] = st["games_played"]
    statmap[STAT_RANKED_WON] = st["games_won"]

    day = _utc_day()
    granted = st["daily_quests"].setdefault(str(day), {})
    active = daily_quest_ids()
    new_rewards = []
    xp_gained = 0
    for qid in active:
        if granted.get(str(qid)):
            continue
        if not _quest_met(qid, statmap):
            continue
        granted[str(qid)] = True
        xp = _quest_xp(qid)
        xp_gained += xp
        qr = mk("common_pb.GrantedNewReward")
        qr.quest_reward.key.quest_id = int(qid)
        qr.quest_reward.key.quest_type = QUEST_TYPE_DAILY
        qr.quest_reward.instance_id = int(qid)
        deep_fill(qr.quest_reward.reward_state, 2)
        qr.quest_reward.reward_state.state = REWARD_STATE_GRANTED
        first = None
        for spec in (QUESTS.get(str(qid)) or {}).get("rewards") or []:
            rw = _fill_reward(
                qr.quest_reward.reward_state.granted_reward, spec)
            if first is None:
                first = rw
        new_rewards.append(qr)

    # --- quetes hebdomadaires ---------------------------------------------
    wid, wids = weekly_slot()
    wgranted = st["weekly_quests"].setdefault(str(wid), {})
    for qid in wids:
        if wgranted.get(str(qid)) or not _quest_met(qid, statmap):
            continue
        wgranted[str(qid)] = True
        xp_gained += _quest_xp(qid)
        qr = mk("common_pb.GrantedNewReward")
        qr.quest_reward.key.quest_id = int(qid)
        qr.quest_reward.key.quest_type = QUEST_TYPE_WEEKLY
        qr.quest_reward.instance_id = int(qid) + 100000
        deep_fill(qr.quest_reward.reward_state, 2)
        qr.quest_reward.reward_state.state = REWARD_STATE_GRANTED
        for spec in (QUESTS.get(str(qid)) or {}).get("rewards") or []:
            _fill_reward(qr.quest_reward.reward_state.granted_reward, spec)
        new_rewards.append(qr)

    # --- XP de saison ------------------------------------------------------
    xp_before = int(st.get("season_xp") or 0)
    st["season_xp"] = xp_before + xp_gained
    statmap[STAT_XP] = st["season_xp"]

    # --- paliers de battle pass nouvellement atteints ---------------------
    for tier in _bp_new_tiers(cfg, xp_before, st["season_xp"]):
        nr = mk("common_pb.GrantedNewReward")
        nr.progression_reward.key.progression_id = tier["prog"]
        nr.progression_reward.key.season_id = 1
        deep_fill(nr.progression_reward.reward_state, 2)
        nr.progression_reward.reward_state.id = tier["id"]
        nr.progression_reward.reward_state.state = REWARD_STATE_GRANTED
        _fill_reward(nr.progression_reward.reward_state.granted_reward,
                     tier["reward"])
        new_rewards.append(nr)

    # --- historique de partie (game_played_reward) ------------------------
    gpr = mk("common_pb.GrantedNewReward")
    gp = gpr.game_played_reward.game_played_reward
    gp.unix_time_seconds = int(time.time())
    if eo.HasField("game_handle"):
        gp.game_handle.CopyFrom(eo.game_handle)
    gp.reward_state = REWARD_STATE_GRANTED
    # `HandleNewRewards` -> `DispatchBIClientTelemetryFromReward(record.reward)`
    # dereference `reward` SANS test : un Reward nul = NullReferenceException
    # cote client (mesure : end_of_game 1v1). On met l'XP gagnee.
    _fill_reward(gp.reward, {"reward_type": 2, "stat_type": STAT_XP,
                             "value": xp_gained})
    new_rewards.append(gpr)
    # persistance de l'historique (ecran "parties recentes")
    st["recent_games"] = (st.get("recent_games") or [])[-19:] + [{
        "t": int(time.time()),
        "name": game_name or ("ck:%d" % eo.final_checksum
                              if eo.HasField("final_checksum") else ""),
    }]

    # --- login quotidien ---------------------------------------------------
    login = login_day(cfg, ident)
    dl = mk("common_pb.GrantedNewReward")
    dl.daily_login_reward.key.track_id = 1
    deep_fill(dl.daily_login_reward.reward_state, 2)
    dl.daily_login_reward.reward_state.id = login
    dl.daily_login_reward.reward_state.state = REWARD_STATE_GRANTED
    new_rewards.append(dl)

    # --- notes (Elo, reconstruction) --------------------------------------
    # Le client n'envoie pas `update_rating` : on met a jour les notes si le
    # mode servi est classe (1v1/2v2), comme le ferait le serveur de jeu.
    mmr_before = int(st.get("mmr") or 1500)
    rating = None
    mode = _served_mode(cfg)
    if bool(eo.update_rating) or (not eo.HasField("update_rating")
                                  and mode in (1, 2)):
        rating = _update_rating(st, won, eo)
    mmr_after = int(st.get("mmr") or mmr_before)

    # gagnant (alliance) : le client ne l'envoie pas, on le deduit de
    # `army_conceded` ; sans lui, l'ecran de resultat n'affiche NI victoire NI
    # defaite (juste le trophee).
    conceded = list(eo.game_analytics_stats.army_conceded)
    n_real = len(eo.game_stats.army_stat_trackers) or len(conceded)
    real = conceded[:n_real]
    winner = -1
    if any(real):
        for i, c in enumerate(real):
            if not c:
                winner = i
                break
    elif eo.HasField("winning_alliance_id"):
        winner = win_ally

    save_state(cfg)
    return {"new_rewards": new_rewards, "xp_gained": xp_gained, "won": won,
            "duplicate": False, "game_key": game_key, "rating": rating,
            "mmr_before": mmr_before, "mmr_after": mmr_after,
            "winner_alliance": winner,
            "games_played": st["games_played"], "games_won": st["games_won"],
            "season_xp": st["season_xp"]}


def _bp_new_tiers(cfg, xp_before, xp_after):
    """Paliers de battle pass franchis entre `xp_before` et `xp_after`."""
    out = []
    tracks = getattr(cfg, "bp_config", None)
    if not tracks:
        return out
    for prog, items in tracks:
        for it in items:
            seuil = int(it["required_progress"])
            if xp_before < seuil <= xp_after:
                out.append({"prog": prog, "id": it["id"],
                            "reward": it["reward"]})
    return out


def _served_mode(cfg):
    """Mode de la partie servi par le GameData (0 si inconnu)."""
    gd = getattr(cfg, "game_data", None)
    try:
        return int(gd.game_config.game_mode)
    except (AttributeError, ValueError):
        return 0


def _update_rating(st, won, eo):
    """Elo simple (reconstruction : aucune formule dans le contrat)."""
    cur = int(st.get("mmr") or 1500)
    opponent = cur
    me = None
    for p in eo.players:
        if p.HasField("rating") and float(p.rating.mmr) > 0:
            if me is None:
                me = float(p.rating.mmr)
            else:
                opponent = float(p.rating.mmr)
    score = 1.0 if won else 0.0
    expected = 1.0 / (1.0 + 10.0 ** ((opponent - cur) / 400.0))
    st["mmr"] = int(round(cur + ELO_K * (score - expected)))
    return st["mmr"]


# --------------------------------------------------------------------------
# Evenement de service (quetes + echeances)
# --------------------------------------------------------------------------
def fill_game_history(cfg, ident, pd):
    """Remplit `AccountData.game_history` avec les parties recentes persistees."""
    st = state_for(cfg, ident)
    hist = pd.account_data.game_history
    del hist.recent_games[:]
    for g in (st.get("recent_games") or [])[-20:]:
        r = hist.recent_games.add()
        deep_fill(r, 2)
        r.unix_time_seconds = int(g.get("t") or 0)
        r.game_handle.game_name = g.get("name") or ""
        r.reward_state = REWARD_STATE_GRANTED
    return len(hist.recent_games)


def next_deadlines(now=None):
    now = now if now is not None else time.time()
    day_sec = 86400
    next_day = (int(now) // day_sec + 1) * day_sec
    return {
        "next_daily_login_reward_unix_time_seconds": next_day,
        "next_daily_quests_unix_time_seconds": next_day,
        "next_seasonal_quests_unix_time_seconds": next_day + 6 * day_sec,
    }