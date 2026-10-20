#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Decode un fichier .rep de Battle Aces : deflate brut -> protobuf game_pb.Replay."""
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


def inflate(data):
    d = zlib.decompressobj(-15)
    return d.decompress(data) + d.flush()


def main(path):
    raw = open(path, "rb").read()
    print("fichier  : %s (%d octets)" % (os.path.basename(path), len(raw)))
    try:
        body = inflate(raw)
    except zlib.error as e:
        print("!! deflate brut a echoue : %s" % e)
        body = inflate(raw[1:])
    print("deflate  : %d octets" % len(body))

    rep = game_pb_pb2.Replay() if hasattr(game_pb_pb2, "Replay") else None
    if rep is None:
        from google.protobuf import message_factory
        rep = message_factory.GetMessageClass(
            __import__("game_messages_pb_pb2").Replay.DESCRIPTOR)()
    rep.ParseFromString(body)
    print("Replay   : %d octets protobuf" % rep.ByteSize())
    print("  interface a le champ game_data ? %s" % rep.DESCRIPTOR.fields_by_name.keys())

    if rep.HasField("game_data"):
        gd = rep.game_data
        gc = gd.game_config
        print("  game_data.game_config :")
        print("     entities      = %d" % len(gc.entities))
        print("     armies        = %d" % len(gc.armies))
        print("     abilities     = %d" % len(gc.abilities))
        print("     status_effects= %d" % len(gc.status_effects))
        print("     map           = %s" % ("oui" if gc.HasField("map") else "non"))
        print("     global        = %s" % ("oui" if gc.HasField("global") else "non"))
        print("     server_port   = %s" % gc.server_port_number)
        print("     version_config= %s" % (gc.version_config.major if gc.HasField("version_config") else "-"))
        print("     version_build = %s" % (gc.version_build.build if gc.HasField("version_build") else "-"))
        for a in gc.armies:
            print("     army id=%s players=%d" % (a.army_id, len(a.players)))
        print("  game_data.initial_actions = %d" % len(gd.initial_actions))
    print("  input_actions (frames) = %d" % len(rep.input_actions))
    if rep.input_actions:
        f0 = rep.input_actions[0]
        print("     frame0.game_frame=%d fps=%d time_step_ms=%d players=%d"
              % (f0.game_frame, f0.debug_frames_per_second, f0.debug_game_time_step_ms,
                 len(f0.player_input_actions)))
        fl = rep.input_actions[-1]
        print("     dernier frame=%d players=%d" % (fl.game_frame, len(fl.player_input_actions)))
    open(os.path.join(HERE, "replay_gamedata.bin"), "wb").write(
        rep.game_data.SerializeToString())
    print("ecrit    : replay_gamedata.bin (%d octets)" % len(rep.game_data.SerializeToString()))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else
         r"C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces\AutoSaveReplays\ilego37-vs-Smokehole-build-30807_2024.11.15-22.21.59.rep")
