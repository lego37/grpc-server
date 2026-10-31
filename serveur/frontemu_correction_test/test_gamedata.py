#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Verifie prepare_game_data() sans lancer le jeu."""
import os
import sys
import gzip

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import front_emu as fe

fe.CFG = fe.Cfg()

req = fe.mk("game_pb.CreateGameRequest")
req.game_mode = 3                     # MODE_FTUE
req.is_custom_game = False
# armees telles que le client les envoie dans dynamic_game_data
a0 = req.dynamic_game_data.army_config_overrides.add()
a0.army_config_overrides.players.add().player_handle_with_name.player_handle.steam_id = 76561198000000000
a0.army_config_overrides.players[0].player_handle_with_name.player_name = "lego37"
a0.army_config_overrides.deck.units.extend([75, 74, 76, 0, 77, 0, 0, 0])
a1 = req.dynamic_game_data.army_config_overrides.add()
a1.army_config_overrides.army_id = 1
a1.army_config_overrides.alliance_id = 1
a1.army_config_overrides.players.add().player_handle_with_name.player_name = "Robot d'entrainement"
a1.army_config_overrides.players[0].ai_profile_id = 1
a1.army_config_overrides.deck.units.extend([2, 1, 76, 73, 0, 0, 0, 0])

print("--- prepare_game_data ---")
fe.prepare_game_data(fe.CFG, req)

gd = fe.CFG.game_data
gz = fe.CFG.game_data_gz
print()
print("GameData brut   : %d octets" % gd.ByteSize())
print("gzip            : %d octets, entete=%s" % (len(gz), gz[:4].hex()))
print("relecture       : ", end="")
back = fe.mk("game_pb.GameData")
back.ParseFromString(gzip.decompress(gz))
print("identique=%s" % (back.SerializeToString() == gd.SerializeToString()))
gc = back.game_config
print("  mode=%d armees=%d entites=%d carte=%r build=%s api=%d" % (
    gc.game_mode, len(gc.armies), len(gc.entities), gc.map.display_name,
    gc.version_build.build, gc.version_config.major))
for a in gc.armies:
    ph = a.players[0].player_handle_with_name
    print("  armee id=%d alliance=%d joueur=%r ai=%d deck=%s" % (
        a.army_id, a.alliance_id, ph.player_name, a.players[0].ai_profile_id,
        list(a.deck.units)))
print("  initial_actions=%d" % len(back.initial_actions))
print("  entite 75 presente : %s" % any(e.entity_type == 75 for e in gc.entities))
print()
print("--- InputActions + encodage (ce que la boucle enverra) ---")
ia = fe.mk("game_pb.InputActions")
ia.game_frame = 12
ia.debug_frames_per_second = 20
ia.debug_game_time_step_ms = 50
byp = ia.player_input_actions.add()
byp.player_handle.player_handle_with_name.player_handle.steam_id = 76561198000000000
act = byp.actions.add()
act.join_army.army_id = 31
act.join_army.deck.units.extend([75, 74, 76, 0, 77, 0, 0, 0])
# NB : dans le flux de frames le client fait InputActions.Parser.ParseFrom(bytes)
# -> protobuf BRUT (surtout PAS gzip). Verifie en direct dans Player.log :
# "Protocol message contained a tag with an invalid wire type" avec du gzip.
blob = ia.SerializeToString()
print("InputActions brut : %d octets, 1er octet=0x%02x" % (len(blob), blob[0]))
back2 = fe.mk("game_pb.InputActions")
back2.ParseFromString(blob)
print("relecture identique=%s  frame=%d  actions=%s" % (
    back2.SerializeToString() == ia.SerializeToString(), back2.game_frame,
    [str(a.join_army.army_id) for p in back2.player_input_actions for a in p.actions]))
