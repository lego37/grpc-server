# -*- coding: utf-8 -*-
"""LOT-24 - test de conformite des services backend emules.

Demarre `backend_services.start_backend_server(0)` sur un port libre, puis
appelle chaque service en gRPC bidirectionnel et verifie la reponse metier.

Usage :
    cd serveur/frontemu
    python -u smoke_backend_services.py
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "gen"))

import grpc  # noqa: E402

import common_pb_pb2  # noqa: E402
import common_data_pb_pb2  # noqa: E402
import common_reward_pb_pb2  # noqa: E402
import game_messages_pb_pb2  # noqa: E402
import party_server_pb_pb2  # noqa: E402
import account_server_pb_pb2 as account_pb  # noqa: E402
import account_server_pb_pb2_grpc as account_grpc  # noqa: E402
import data_server_pb_pb2 as data_pb  # noqa: E402
import data_server_pb_pb2_grpc as data_grpc  # noqa: E402
import external_server_pb_pb2 as ext_pb  # noqa: E402
import external_server_pb_pb2_grpc as ext_grpc  # noqa: E402
import game_manager_server_pb_pb2 as gm_pb  # noqa: E402
import game_manager_server_pb_pb2_grpc as gm_grpc  # noqa: E402
import matchmaking_server_pb_pb2 as mm_pb  # noqa: E402
import matchmaking_server_pb_pb2_grpc as mm_grpc  # noqa: E402
import party_server_pb_pb2_grpc as party_grpc  # noqa: E402
import reward_server_pb_pb2 as reward_pb  # noqa: E402
import reward_server_pb_pb2_grpc as reward_grpc  # noqa: E402

import backend_services  # noqa: E402


def call(method, requests):
    return list(method(iter(requests), timeout=10))


def ctx():
    c = common_pb_pb2.MessageContext()
    c.id = 1
    return c


def main():
    state = backend_services.BackendState(address="127.0.0.1", port=4242)
    state.profile.name = "BackendTest"
    state.profile.steam_id = 76561198000000001
    state.add_item(12, 3)
    server, port = backend_services.start_backend_server(0, state)
    channel = grpc.insecure_channel("127.0.0.1:%d" % port)
    ok = 0

    try:
        # -- Account ------------------------------------------------------
        acc = account_grpc.AccountServiceStub(channel)
        req = account_pb.AccountServerConsumer()
        req.message_context.CopyFrom(ctx())
        req.start_session_request.SetInParent()
        out = call(acc.AccountConnection, [req])
        assert out and out[0].HasField("start_session_response"), "account start"
        assert out[0].start_session_response.profile_data.name == "BackendTest"
        print("OK Account.StartSession ->", out[0].start_session_response.profile_data.name)
        ok += 1

        req = account_pb.AccountServerConsumer()
        req.save_decks_request.SetInParent()
        out = call(acc.AccountConnection, [req])
        assert out[0].HasField("save_decks_response")
        assert out[0].save_decks_response.save_successful
        print("OK Account.SaveDecks -> save_successful")
        ok += 1

        # -- Data ---------------------------------------------------------
        dat = data_grpc.DataServiceStub(channel)
        req = data_pb.DataServerConsumer()
        req.profile_request.SetInParent()
        out = call(dat.DataConnection, [req])
        assert out[0].HasField("profile_response")
        assert out[0].profile_response.profile_data.steam_id == 76561198000000001
        print("OK Data.Profile -> steam_id", out[0].profile_response.profile_data.steam_id)
        ok += 1

        # -- External -----------------------------------------------------
        ext = ext_grpc.ExternalServiceStub(channel)
        req = ext_pb.ExternalServerConsumer()
        req.steam_get_inventory_request.SetInParent()
        out = call(ext.ExternalConnection, [req])
        assert out[0].HasField("steam_get_inventory_response")
        items = out[0].steam_get_inventory_response.items
        assert len(items) == 1 and items[0].item_def_id == 12 and items[0].quantity == 3
        print("OK External.GetInventory ->", len(items), "item(s)")
        ok += 1

        # -- GameManager --------------------------------------------------
        gm = gm_grpc.GameManagerServiceStub(channel)
        req = gm_pb.GameManagerServerConsumer()
        req.create_game_request.SetInParent()
        out = call(gm.GameManagerConnection, [req])
        assert out[0].HasField("create_game_response")
        cfg = out[0].create_game_response.created_game
        assert cfg.address == "127.0.0.1" and cfg.port == 4242
        print("OK GameManager.CreateGame ->", cfg.address, cfg.port)
        ok += 1

        # -- Matchmaking --------------------------------------------------
        mm = mm_grpc.MatchmakingServiceStub(channel)
        req = mm_pb.MatchmakingServerConsumer()
        req.join_matchmaking_queue.SetInParent()
        out = call(mm.MatchmakingConnection, [req])
        assert out[0].HasField("matchmaking_update")
        assert out[0].matchmaking_update.in_queue
        print("OK Matchmaking.Join -> in_queue", out[0].matchmaking_update.in_queue)
        ok += 1

        # -- Party --------------------------------------------------------
        party = party_grpc.PartyServiceStub(channel)
        req = party_server_pb_pb2.PartyServerConsumer()
        req.create_lobby_request.SetInParent()
        out = list(party.PartyConnection(iter([req]), timeout=10))
        assert out[0].HasField("create_lobby_response")
        print("OK Party.CreateLobby -> create_lobby_response")
        ok += 1

        # -- Reward -------------------------------------------------------
        rew = reward_grpc.RewardServiceStub(channel)
        req = reward_pb.RewardServerConsumer()
        req.end_of_game_request.SetInParent()
        out = call(rew.RewardConnection, [req])
        assert out[0].HasField("end_of_game_response")
        print("OK Reward.EndOfGame -> end_of_game_response")
        ok += 1

        # -- Reward reconcile --------------------------------------------
        req = reward_pb.RewardServerConsumer()
        req.reconcile_progression_request.SetInParent()
        out = call(rew.RewardConnection, [req])
        assert out[0].HasField("reconcile_progression_response")
        print("OK Reward.Reconcile -> reconcile_progression_response")
        ok += 1

    finally:
        channel.close()
        server.stop(0)

    print("RESULTAT : %d/9 services verifies" % ok)
    return 0 if ok == 9 else 1


if __name__ == "__main__":
    sys.exit(main())