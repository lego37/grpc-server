#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import os
import sys
import zlib

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "frontemu", "gen"))
import common_pb_pb2, common_data_pb_pb2, common_game_pb_pb2, common_matchmaking_pb_pb2  # noqa
import common_errors_pb_pb2, game_messages_pb_pb2, game_pb_pb2, game_config_pb_pb2  # noqa
from google.protobuf import text_format

path = sys.argv[1] if len(sys.argv) > 1 else \
    r"C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays\ilego37-vs-Smokehole-build-30807_2024.11.15-22.21.59.rep"
rep = game_messages_pb_pb2.Replay()
d = zlib.decompressobj(-15)
rep.ParseFromString(d.decompress(open(path, "rb").read()) + d.flush())
gc = rep.game_data.game_config

print("=== GameConfig.armies ===")
for a in gc.armies:
    print(text_format.MessageToString(a, as_one_line=True)[:900])
    print()
print("=== MapConfig (brut) ===")
print(text_format.MessageToString(gc.map, as_one_line=True)[:1200])
print()
print("=== GameConfig divers ===")
for f in gc.DESCRIPTOR.fields:
    if f.name in ("entities", "armies", "abilities", "map", "global", "version_config",
                  "version_build", "dll_profile", "development_environment", "game_mode",
                  "is_custom_game", "rng_seed_value", "server_port_number", "label_table",
                  "modifiers", "attack_modifiers", "status_effects", "target_priority_filters"):
        continue
    try:
        print("   %d:%s = %s" % (f.number, f.name, text_format.MessageToString(getattr(gc, f.name), as_one_line=True)[:200]))
    except Exception as e:
        print("   %d:%s  (%s)" % (f.number, f.name, e))
print()
print("=== GlobalConfig champs scalaires ===")
gc_ = gc
g = getattr(gc_, "global")
for f in g.DESCRIPTOR.fields:
    n = f.name
    if f.label == 3:
        continue
    try:
        if g.HasField(n):
            print("   %s = %s" % (n, text_format.MessageToString(getattr(g, n), as_one_line=True)[:160]))
    except Exception:
        pass
