#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Pre-vol du FrontEmu : envoie un message de chaque type et verifie qu'aucune
branche ne leve d'exception et que la reponse est bien construite."""
import os, sys, traceback

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, "gen"))

import front_emu
from google.protobuf import text_format

CASES = [
    ("check_client_version", lambda m: m.check_client_version.SetInParent()),
    ("get_filtered_environments", lambda m: m.get_filtered_environments.SetInParent()),
    ("steam_login_request/steam", lambda m: m.steam_login_request.steam_login_request_data.SetInParent()),
    ("steam_login_request/dev", lambda m: m.steam_login_request.dev_login_data.SetInParent()),
    ("profile_request", lambda m: m.profile_request.SetInParent()),
    ("save_decks_request", lambda m: m.save_decks_request.SetInParent()),
    ("save_deck_request", lambda m: m.save_deck_request.SetInParent()),
    ("save_selected_deck_request", lambda m: m.save_selected_deck_request.SetInParent()),
    ("update_deck", lambda m: m.update_deck.SetInParent()),
    ("get_game_versions", lambda m: m.get_game_versions.SetInParent()),
    ("create_game_request", lambda m: m.create_game_request.SetInParent()),
    ("join_matchmaking_queue", lambda m: m.join_matchmaking_queue.SetInParent()),
    ("join_matchmaking_queue_as_party", lambda m: m.join_matchmaking_queue_as_party.SetInParent()),
    ("leave_matchmaking_queue", lambda m: m.leave_matchmaking_queue.SetInParent()),
    ("create_lobby_request", lambda m: m.create_lobby_request.SetInParent()),
    ("update_lobby_state_request", lambda m: m.update_lobby_state_request.SetInParent()),
    ("clear_last_game_conn_info_request", lambda m: m.clear_last_game_conn_info_request.SetInParent()),
    ("validate_judge_login_request", lambda m: m.validate_judge_login_request.SetInParent()),
    ("judge_pay_request", lambda m: m.judge_pay_request.SetInParent()),
    ("reconcile_progression_request", lambda m: m.reconcile_progression_request.SetInParent()),
    ("save_cosmetic_loadout_request", lambda m: m.save_cosmetic_loadout_request.SetInParent()),
    ("invite_player_to_party_request", lambda m: m.invite_player_to_party_request.SetInParent()),
    ("cancel_invite_to_party_request", lambda m: m.cancel_invite_to_party_request.SetInParent()),
    ("party_invite_reply_request", lambda m: m.party_invite_reply_request.SetInParent()),
    ("disband_party_notification", lambda m: m.disband_party_notification.SetInParent()),
    ("update_in_game_status_notification", lambda m: m.update_in_game_status_notification.SetInParent()),
    ("sent_rich_presence_join_request_notification",
     lambda m: m.sent_rich_presence_join_request_notification.SetInParent()),
    ("tutorial_part_complete_notification", lambda m: m.tutorial_part_complete_notification.SetInParent()),
    ("survey_1_criteria_met_notification", lambda m: m.survey_1_criteria_met_notification.SetInParent()),
    ("report_pay_notification", lambda m: m.report_pay_notification.SetInParent()),
    ("bi_client_telemetry_notification", lambda m: m.bi_client_telemetry_notification.SetInParent()),
]

cfg = front_emu.Cfg()
front_emu.CFG = cfg      # les helpers de front_emu lisent le global CFG
ok, ko = 0, 0
for name, build in CASES:
    m = front_emu.mk("front_pb.FrontServerConsumer")
    m.message_context.id = 7
    build(m)
    try:
        outs = front_emu.process_front(m, cfg, "test")
        ok += 1
        print("[OK ] %-44s -> %d reponses" % (name, len(outs)))
        for o in outs:
            print("       " + text_format.MessageToString(o, as_one_line=True))
    except Exception:
        ko += 1
        print("[KO ] %-44s" % name)
        traceback.print_exc()

# decouverte
d = front_emu.mk("discovery_pb.DiscoveryServerConsumer")
d.get_environments_request.SetInParent()
print("\nDiscovery ->", text_format.MessageToString(
    front_emu.mk("discovery_pb.DiscoveryClientConsumer"), as_one_line=True))

print("\n%d branches OK, %d en erreur" % (ok, ko))
sys.exit(1 if ko else 0)
