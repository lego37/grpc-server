# -*- coding: utf-8 -*-
"""Reconstitue la chronologie du canal front a partir de front_emu.log.

Le journal melange trois choses :
  [HH:MM:SS] <<< type { ... }              message client -> serveur
  [HH:MM:SS] >>> message_context { } type  message serveur -> client
  [HH:MM:SS] <<<GAME / >>>GAME             canal de partie (ignore ici)

Usage :
    python front_timeline.py                       # resume des sessions
    python front_timeline.py --sessions            # liste detaillee
    python front_timeline.py --session 3           # chronologie de la session 3
    python front_timeline.py --types               # inventaire par type
    python front_timeline.py --types --session 3   # inventaire d'une session
    python front_timeline.py --startup [--session 3]  # sequence de demarrage
    python front_timeline.py --unanswered          # requetes sans reponse (toutes sessions)
    python front_timeline.py --log autre.log ...   # autre fichier

Une "session" = une FrontConnection (ouverture -> fermeture / nouvelle ouverture).
Les heures du journal n'ont pas de date : on ne compare que des ecarts intra-session.
"""
import argparse
import os
import re
import sys
from collections import Counter, OrderedDict

HERE = os.path.dirname(os.path.abspath(__file__))
DEFAULT_LOG = os.path.join(HERE, os.pardir, "frontemu", "front_emu.log")

RE_CLIENT = re.compile(r"^\[(\d\d:\d\d:\d\d)\] <<< ([A-Za-z_][\w]*)")
RE_SERVER = re.compile(r"^\[(\d\d:\d\d:\d\d)\] >>> message_context \{ \} ([A-Za-z_][\w]*)")
RE_OPEN = re.compile(r"^\[(\d\d:\d\d:\d\d)\] === FrontConnection ouverte\s+\(peer=([^)]*)\)")
RE_CLOSE = re.compile(r"^\[(\d\d:\d\d:\d\d)\] === FrontConnection fermee")


def secs(hms):
    h, m, s = hms.split(":")
    return int(h) * 3600 + int(m) * 60 + int(s)


def parse(path):
    """-> liste de sessions : dict(start, peer, events=[(t, dir, type)])"""
    sessions = []
    cur = None
    with open(path, "r", encoding="utf-8", errors="replace") as f:
        for line in f:
            m = RE_OPEN.match(line)
            if m:
                cur = {"start": m.group(1), "t0": secs(m.group(1)),
                       "peer": m.group(2), "events": []}
                sessions.append(cur)
                continue
            if cur is None:
                # lignes avant la premiere connexion (demarrage du serveur)
                continue
            m = RE_CLIENT.match(line)
            if m:
                cur["events"].append((secs(m.group(1)) - cur["t0"], "C", m.group(2)))
                continue
            m = RE_SERVER.match(line)
            if m:
                cur["events"].append((secs(m.group(1)) - cur["t0"], "S", m.group(2)))
                continue
            if RE_CLOSE.match(line):
                cur["closed"] = True
                cur = None
    return sessions


def fmt_t(t):
    return "+%3d.%03ds" % (t // 1, (t % 1) * 1000)


def cmd_sessions(sessions):
    print("%-4s %-9s %-6s %-30s %s" % ("#", "debut", "duree", "peer", "messages"))
    for i, s in enumerate(sessions, 1):
        dur = s["events"][-1][0] if s["events"] else 0
        c = sum(1 for e in s["events"] if e[1] == "C")
        sv = sum(1 for e in s["events"] if e[1] == "S")
        print("%-4d %-9s %-6s %-30s %d (client %d / serveur %d)%s"
              % (i, s["start"], "%.0fs" % dur, s["peer"], c + sv, c, sv,
                 "" if s.get("closed") else "  [non fermee]"))


def cmd_types(sessions, idx=None):
    sel = [sessions[idx - 1]] if idx else sessions
    counts = Counter()
    for s in sel:
        for t, d, typ in s["events"]:
            counts[(d, typ)] += 1
    print("%-3s %-10s %-42s %s" % ("dir", "total", "type", "1re apparition"))
    for (d, typ), n in sorted(counts.items(), key=lambda kv: (-kv[1], kv[0][1])):
        first = None
        for s in sel:
            for t, dd, tt in s["events"]:
                if dd == d and tt == typ:
                    first = (s, t)
                    break
            if first:
                break
        print("%-3s %-10d %-42s %s" % (d, n, typ,
                                       "%s %s" % (first[0]["start"], fmt_t(first[1])) if first else ""))


def cmd_session(sessions, idx):
    s = sessions[idx - 1]
    print("== session %d : debut %s, peer=%s" % (idx, s["start"], s["peer"]))
    for t, d, typ in s["events"]:
        print("%s %s %s" % (fmt_t(t), "CLIENT" if d == "C" else "SERVEUR", typ))


# Reponses attendues par type de message client. None = aucun message de
# reponse (notification pure). Un type absent de cette table est signale comme
# "non classe" : c'est un trou de documentation, pas forcement un bug.
REPONSES = {
    "check_client_version": ("version_response",),
    "get_filtered_environments": ("filtered_environments_response",),
    "steam_login_request": ("login_response",),
    "profile_request": ("profile_response",),
    "save_decks_request": ("save_decks_response",),
    "save_deck_request": ("save_deck_response",),
    "save_selected_deck_request": ("save_deck_response",),
    "get_game_versions": ("get_game_versions_response",),
    "create_game_request": ("create_game_response",),
    "join_matchmaking_queue": ("matchmaking_queue_update",
                               "matchmaking_game_found_notification"),
    "join_matchmaking_queue_as_party": ("matchmaking_queue_update",
                                        "matchmaking_game_found_notification"),
    "leave_matchmaking_queue": ("matchmaking_queue_update",),
    "create_lobby_request": ("create_lobby_response",),
    "update_lobby_state_request": ("update_lobby_state_response",),
    "clear_last_game_conn_info_request": ("clear_last_game_conn_info_response",),
    "validate_judge_login_request": ("validate_judge_login_response",),
    "judge_pay_request": ("judge_pay_response",),
    "reconcile_progression_request": ("reconcile_progression_response",),
    "invite_player_to_party_request": ("invite_player_to_party_response",),
    "cancel_invite_to_party_request": ("cancel_invite_to_party_response",),
    "party_invite_reply_request": ("party_invite_reply_response",),
    "update_in_game_status_notification": None,   # reponse seulement si in_game=false
    # notifications / messages sans reponse attendue
    "bi_client_telemetry_notification": None,
    "debug_command_notification": ("profile_response",),
    "disband_party_notification": None,
    "save_cosmetic_loadout_request": None,   # le client ne gere pas la reponse
    "sent_rich_presence_join_request_notification": None,
    "tutorial_part_complete_notification": None,
    "report_pay_notification": None,
    "survey_1_criteria_met_notification": None,
    "update_deck": None,
}


def cmd_unanswered(sessions):
    """Verifie, pour chaque requete client, que la reponse attendue arrive.

    La table REPONSES documente le contrat. Une requete dont la reponse
    attendue n'apparait pas dans les 10 s est signalee. Une notification dont
    REPONSES vaut None est normalement sans reponse.
    """
    counts = Counter()
    missing = Counter()
    for s in sessions:
        ev = s["events"]
        for i, (t, d, typ) in enumerate(ev):
            if d != "C":
                continue
            attendu = REPONSES.get(typ, "?")
            counts[(typ, attendu)] += 1
            if not attendu:
                continue
            vus = set()
            for t2, d2, typ2 in ev[i + 1:i + 400]:
                if d2 == "S" and t2 - t <= 10:
                    vus.add(typ2)
            if attendu != "?" and not (set(attendu) & vus):
                missing[(typ, ", ".join(attendu))] += 1
            if attendu == "?":
                missing[(typ, "(type non classe)")] += 1
    print("%-52s %-46s %-6s %s" %
          ("requete client", "reponse attendue", "total", "manquantes"))
    for (typ, attendu), n in sorted(counts.items(), key=lambda kv: (-kv[1], kv[0][0])):
        if attendu == "?":
            label = "(non classe)"
        elif attendu is None:
            label = "(sans reponse)"
        else:
            label = ", ".join(attendu)
        print("%-52s %-46s %-6d %d" %
              (typ, label, n, missing.get((typ, label), 0) if attendu not in (None, "?") else 0))


def cmd_startup(sessions, idx=None):
    """Chronologie compacte du demarrage : requete -> reponses declenchees.

    Regroupe les messages par seconde et masque le bruit (telemetrie, sauvegardes
    de deck repetees) pour rendre la sequence login -> menu lisible.
    """
    if idx is None:
        # derniere session qui contient un vrai demarrage client (le jeu
        # demande toujours get_game_versions ; les tests gRPC ne le font pas)
        idx = 1
        for i, s in enumerate(sessions, 1):
            if any(typ == "get_game_versions" for _t, d, typ in s["events"] if d == "C"):
                idx = i
    s = sessions[idx - 1]
    print("== demarrage session %d : debut %s, peer=%s ==" % (idx, s["start"], s["peer"]))
    bruit = {"bi_client_telemetry_notification", "save_deck_response",
             "save_selected_deck_request", "save_cosmetic_loadout_request"}
    n_save = 0
    for t, d, typ in s["events"]:
        if typ in bruit:
            if typ in ("save_selected_deck_request", "save_deck_response"):
                n_save += 1
            continue
        print("%s %-7s %s" % (fmt_t(t), "CLIENT" if d == "C" else "SERVEUR", typ))
    if n_save:
        print("        (%d messages de sauvegarde de deck masques)" % n_save)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--log", default=DEFAULT_LOG)
    ap.add_argument("--sessions", action="store_true")
    ap.add_argument("--session", type=int)
    ap.add_argument("--types", action="store_true")
    ap.add_argument("--unanswered", action="store_true")
    ap.add_argument("--startup", action="store_true")
    a = ap.parse_args()
    if not os.path.exists(a.log):
        sys.exit("journal introuvable : %s" % a.log)
    sessions = parse(a.log)
    if a.types:
        cmd_types(sessions, a.session)
    elif a.startup:
        cmd_startup(sessions, a.session)
    elif a.session:
        cmd_session(sessions, a.session)
    elif a.unanswered:
        cmd_unanswered(sessions)
    else:
        cmd_sessions(sessions)


if __name__ == "__main__":
    main()
