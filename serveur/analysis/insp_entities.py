#!/usr/bin/env python3
# -*- coding: utf-8 -*-
import os, sys, zlib
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "..", "frontemu", "gen"))
import common_pb_pb2, common_data_pb_pb2, common_game_pb_pb2, common_matchmaking_pb_pb2  # noqa
import common_errors_pb_pb2, game_messages_pb_pb2, game_pb_pb2, game_config_pb_pb2  # noqa

path = sys.argv[1] if len(sys.argv) > 1 else \
    r"C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays\ilego37-vs-Smokehole-build-30807_2024.11.15-22.21.59.rep"
rep = game_messages_pb_pb2.Replay()
d = zlib.decompressobj(-15)
rep.ParseFromString(d.decompress(open(path, "rb").read()) + d.flush())
gc = rep.game_data.game_config

ef = gc.entities[0].DESCRIPTOR
print("=== EntityConfig champs ===")
print("   " + ", ".join("%d:%s" % (f.number, f.name) for f in ef.fields))
print()
types = []
for e in gc.entities:
    t = e.entity_type if e.HasField("entity_type") else None
    types.append(t)
print("=== %d entites, entity_type ===" % len(types))
print("   " + ", ".join(str(t) for t in types))
print()
for want in (2, 1, 73, 74, 75, 76, 77, 80, 7, 3, 18, 19):
    ok = any(t == want for t in types)
    print("   entity_type %-3s : %s" % (want, "PRESENT" if ok else "**ABSENT**"))
