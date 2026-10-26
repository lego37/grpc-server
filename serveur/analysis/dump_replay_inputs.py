#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Dump lisible des INPUTS d'un replay .rep de Battle Aces.

Contrairement a replay_dump.py (qui ne lit qu'un protobuf brut et ignore ses
arguments), ce script decode le vrai game_pb.Replay et affiche, frame par frame,
les actions des joueurs :

    - join_army            : armee rejointe + deck
    - create_entity        : type, armee, position monde
    - execute_command      : types d'entites, ability_id, cibles entites,
                             position sol monde (TargetGroundCommandData)
    - debug_command        : nom du sous-message
    - ui_command           : nom du sous-message

Usage :
    python dump_replay_inputs.py <fichier.rep> [--all] [--from N] [--to N]
                                 [--json out.json]

Sans --all, seules les frames qui contiennent une commande (execute_command)
ou un create_entity sont affichees. Les positions protobuf sont des entiers
64 bits en virgule fixe : 2^32 = 1 unite monde.
"""
import argparse
import glob
import json
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "frontemu"))
sys.path.insert(0, os.path.join(HERE, "..", "frontemu", "gen"))

import replay_dec as rd  # noqa: E402

FIXED = float(1 << 32)


def world(v):
    """entier fixe 2^32 -> unite monde (None si absent)"""
    if v is None:
        return None
    return round(v / FIXED, 3)


def pos_world(p):
    if p is None:
        return None
    return (world(p.x), world(p.y), world(p.z))


def action_kind(a):
    for fld in ("join_army", "execute_command", "create_entity",
                "debug_command", "ui_command"):
        if a.HasField(fld):
            return fld
    return "?"


def describe_action(a):
    k = action_kind(a)
    if k == "join_army":
        ja = a.join_army
        return {"kind": k,
                "army_id": ja.army_id if ja.HasField("army_id") else None,
                "deck": list(ja.deck.units) if ja.HasField("deck") else []}
    if k == "create_entity":
        ce = a.create_entity
        return {"kind": k,
                "entity_type": ce.entity_type,
                "army_id": ce.army_id if ce.HasField("army_id") else None,
                "pos": pos_world(ce.initial_position
                                 if ce.HasField("initial_position") else None)}
    if k == "execute_command":
        ec = a.execute_command
        out = {"kind": k, "queued": ec.queued,
               "entity_type_data": []}
        for d in ec.entity_type_data:
            out["entity_type_data"].append({
                "entity_type": d.entity_type,
                "ability_id": d.ability_id,
                "entity_ids": list(d.entity_ids),
            })
        if ec.HasField("command_data"):
            cd = ec.command_data
            if cd.HasField("target_ground_command_data"):
                out["target_ground"] = pos_world(
                    cd.target_ground_command_data.position)
            elif cd.HasField("target_unit_command_data"):
                tu = cd.target_unit_command_data
                out["target_unit"] = {
                    "target_entity_id": tu.target_entity_id,
                    "focus_fire": tu.is_focus_fire,
                    "sticky": tu.is_sticky_priority_target,
                }
            elif cd.HasField("instant_command_data"):
                out["instant"] = True
        return out
    if k == "debug_command":
        dc = a.debug_command
        name = "?"
        for f in dc.DESCRIPTOR.fields:
            if dc.HasField(f.name):
                name = f.name
                break
        return {"kind": k, "sub": name}
    if k == "ui_command":
        uc = a.ui_command
        name = "?"
        for f in uc.DESCRIPTOR.fields:
            if uc.HasField(f.name):
                name = f.name
                break
        return {"kind": k, "sub": name}
    return {"kind": k}


def player_name(pia):
    try:
        return pia.player_handle.player_handle_with_name.player_name or "?"
    except Exception:
        return "?"


def dump(rep, only_events=True, frame_from=None, frame_to=None):
    frames = []
    for f in rep.input_actions:
        n = f.game_frame
        if frame_from is not None and n < frame_from:
            continue
        if frame_to is not None and n > frame_to:
            continue
        players = []
        for pia in f.player_input_actions:
            acts = [describe_action(a) for a in pia.actions]
            players.append({"player": player_name(pia), "actions": acts})
        has_event = any(
            a["kind"] in ("execute_command", "create_entity")
            for p in players for a in p["actions"])
        if only_events and not has_event:
            continue
        frames.append({"frame": n, "fps": f.debug_frames_per_second,
                       "dt_ms": f.debug_game_time_step_ms,
                       "players": players})
    return frames


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("fichier", nargs="?", default=None)
    ap.add_argument("--all", action="store_true",
                    help="afficher aussi les frames sans commande")
    ap.add_argument("--from", dest="frame_from", type=int, default=None)
    ap.add_argument("--to", dest="frame_to", type=int, default=None)
    ap.add_argument("--json", default=None, help="ecrit le dump JSON")
    a = ap.parse_args()

    path = a.fichier
    if not path:
        files = glob.glob(os.path.join(
            os.path.expanduser("~"), "AppData", "LocalLow", "Uncapped Games",
            "Battle Aces", "AutoSaveReplays", "*.rep"))
        if not files:
            print("aucun replay")
            return 1
        path = max(files, key=os.path.getmtime)
    rep = rd.load_replay(path)
    print("replay : %s" % os.path.basename(path))
    print(rd.summary(rep))
    frames = dump(rep, only_events=not a.all,
                  frame_from=a.frame_from, frame_to=a.frame_to)
    for fr in frames:
        print("\nframe %-5d fps=%s dt=%sms" % (
            fr["frame"], fr["fps"], fr["dt_ms"]))
        for p in fr["players"]:
            for act in p["actions"]:
                print("  %-10s %s" % (p["player"], json.dumps(
                    act, ensure_ascii=False)))
    print("\n%d frame(s) affichee(s)" % len(frames))
    if a.json:
        open(a.json, "w", encoding="utf-8").write(json.dumps(
            frames, indent=1, ensure_ascii=False))
        print("ecrit : %s" % a.json)
    return 0


if __name__ == "__main__":
    sys.exit(main())
