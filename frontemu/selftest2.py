#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Dump de messages par nom qualifie via le descriptor pool (toutes sources confondues)."""
import os, sys, glob, importlib
HERE = os.path.dirname(os.path.abspath(__file__))
GEN = os.path.join(HERE, "gen")
sys.path.insert(0, GEN)

# importe tous les modules pb2 pour peupler le pool
for p in sorted(glob.glob(os.path.join(GEN, "*_pb2.py"))):
    mod = os.path.basename(p)[:-3]
    if mod.startswith("_stub"):
        continue
    try:
        importlib.import_module(mod)
    except Exception as e:
        print("import KO:", mod, e)

from google.protobuf import descriptor_pool
pool = descriptor_pool.Default()

WANT = ["common_pb.Deck", "common_pb.ProfileId", "common_pb.ProfileLocks",
        "common_pb.PlayerProgression", "common_pb.ProgressionRuntimeState",
        "common_pb.SeasonRuntimeState", "common_pb.QuestRuntimeState",
        "common_pb.AccountData", "common_pb.StatSourceCollection",
        "common_pb.CosmeticLoadout", "common_pb.DailyLoginRewardTrackRuntimeState",
        "common_pb.JudgeLoginData", "common_pb.SessionTime", "common_pb.MatchmakingPartyMember",
        "common_pb.GameConfigParameters", "common_pb.FreeUnitRotationConfig",
        "front_pb.MatchmakingGameFoundNotification", "front_pb.CreateLobbyRequest",
        "front_pb.CreateLobbyResponse", "front_pb.DebugCommandNotification",
        "front_pb.DebugInfoUpdateNotification", "front_pb.GetDebugGameInstanceListRequest",
        "front_pb.LobbyStateNotification", "front_pb.ProfileRequest",
        "common_pb.ValidateJudgeLoginResponse", "common_pb.ReconcileProgressionResponse",
        "common_pb.SaveCosmeticLoadoutResponse", "front_pb.SaveDecksResponse",
        "game_pb.GameConfig", "game_pb.GameClientConsumer", "game_pb.GameServerConsumer",
        "common_pb.DisconnectNotification", "common_pb.ServiceEventNotification",
        "front_pb.ClientCheckVersionRequest", "front_pb.GetFilteredEnvironmentsRequest",
        "front_pb.SteamLoginRequest", "common_pb.SteamLoginRequestData", "common_pb.DevLoginData"]

missing = []
for name in WANT:
    try:
        d = pool.FindMessageTypeByName(name)
    except KeyError:
        missing.append(name)
        continue
    print("### %s   [file=%s]" % (d.full_name, d.file.name))
    for f in d.fields:
        tn = (f.message_type.full_name if f.message_type
              else (f.enum_type.full_name if f.enum_type else ("enum" if f.type == 14 else str(f.type))))
        rep = "repeated" if f.is_repeated else ""
        print("   %-42s %-3d %-42s %s" % (f.name, f.number, tn, rep))
    print()

print("=== INTROUVABLES (probablement dans common_service_data_pb non recupere) ===")
for m in missing:
    print("   ", m)
