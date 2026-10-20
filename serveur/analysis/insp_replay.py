#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Inspecte un replay decode : GlobalConfig, MapConfig, initial_actions, frames."""
import os
import sys
import zlib

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "frontemu", "gen"))

import common_pb_pb2          # noqa: F401
import common_data_pb_pb2     # noqa: F401
import common_game_pb_pb2     # noqa: F401
import common_matchmaking_pb_pb2  # noqa: F401
import common_errors_pb_pb2   # noqa: F401
import game_messages_pb_pb2   # noqa: F401
import game_pb_pb2            # noqa: F401
import game_config_pb_pb2     # noqa: F401

from google.protobuf import text_format


def inflate(data):
    d = zlib.decompressobj(-15)
    return d.decompress(data) + d.flush()


def short(msg, limit=2600):
    t = text_format.MessageToString(msg, as_one_line=True)
    return t if len(t) <= limit else t[:limit] + " ...[%d octets]" % len(t)


def main(path):
    rep = game_messages_pb_pb2.Replay()
    rep.ParseFromString(inflate(open(path, "rb").read()))
    gd = rep.game_data
    gc = gd.game_config

    print("=== champs de GameConfig ===")
    print("   " + ", ".join("%d:%s" % (f.number, f.name) for f in gc.DESCRIPTOR.fields))
    print()
    gname = gc.DESCRIPTOR.fields_by_number[3].name
    mname = gc.DESCRIPTOR.fields_by_number[4].name
    print("=== GlobalConfig (champ %r) ===" % gname)
    print(short(getattr(gc, gname), 1800))
    print()
    print("=== MapConfig (cle) ===")
    mp = getattr(gc, mname)
    for f in mp.DESCRIPTOR.fields:
        name = f.name
        try:
            if f.label == 3:
                v = getattr(mp, name)
                if len(v) == 0:
                    continue
                print("   %s : %d elements ; [0] = %s" % (name, len(v), short(v[0], 300)))
            elif mp.HasField(name):
                print("   %s = %s" % (name, short(getattr(mp, name), 300)))
        except Exception:
            pass
    print()
    print("=== initial_actions (%d) ===" % len(gd.initial_actions))
    for i, a in enumerate(gd.initial_actions):
        print("  [%d] %s" % (i, short(a, 400)))
    print()
    print("=== premiers frames NON VIDES ===")
    n = 0
    for f in rep.input_actions:
        if len(f.player_input_actions) == 0 and f.game_frame > 3:
            continue
        if len(f.player_input_actions) == 0:
            print("  frame %d : (vide) fps=%d ts=%d" % (f.game_frame, f.debug_frames_per_second, f.debug_game_time_step_ms))
            continue
        print("  frame %d : fps=%d ts=%d players=%d" % (f.game_frame, f.debug_frames_per_second,
                                                        f.debug_game_time_step_ms, len(f.player_input_actions)))
        for p in f.player_input_actions:
            print("      player %s : %d actions -> %s" % (short(p.player_handle, 90), len(p.actions),
                                                          short(p.actions[0], 220) if p.actions else "-"))
        n += 1
        if n > 8:
            break


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else
         r"C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays\ilego37-vs-Smokehole-build-30807_2024.11.15-22.21.59.rep")
