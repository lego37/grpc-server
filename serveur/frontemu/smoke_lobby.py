# -*- coding: utf-8 -*-
"""Test de bout en bout du salon (create_lobby_request) contre le VRAI serveur.

But : reproduire exactement ce que le client a envoye le 19/10
    create_lobby_request { game_mode: MODE_1V1 rating { league: IRON } }
et verifier que la reponse n'est pas vide (une reponse vide => le client leve
NullReferenceException dans ProcessCreateLobbyResponse, quitte le salon et se
reconnecte).

Usage :
    python smoke_lobby.py                 # cree le serveur en interne (port 10199)
    python smoke_lobby.py --externe       # contre un serveur deja lance
"""
import argparse
import os
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import grpc                                    # noqa: E402
import front_emu as fe                         # noqa: E402
import front_pb_pb2                            # noqa: E402
import front_pb_pb2_grpc as front_grpc         # noqa: E402


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--port", type=int, default=10199)
    ap.add_argument("--externe", action="store_true",
                    help="le serveur est deja lance sur --port")
    a = ap.parse_args()

    serveur = None
    if not a.externe:
        cfg = fe.Cfg()
        cfg.port = a.port
        fe.CFG = cfg
        fe.GAME = fe.GameRoom(cfg)
        serveur, borne = fe.build_server("127.0.0.1", a.port, workers=2)
        if not borne:
            print("impossible d'ecouter sur le port %d" % a.port)
            return 1
        serveur.start()
        time.sleep(0.5)

    ch = grpc.insecure_channel("127.0.0.1:%d" % a.port)
    stub = front_grpc.FrontServiceStub(ch)

    def requetes():
        m = front_pb_pb2.FrontServerConsumer()
        m.create_lobby_request.game_mode = 1          # MODE_1V1
        m.create_lobby_request.rating.league = 1      # MATCHMAKING_LEAGUE_IRON
        m.create_lobby_request.host_player.player_handle.steam_id = 4242
        m.create_lobby_request.host_player.player_name = "Hote"
        yield m
        time.sleep(0.3)
        u = front_pb_pb2.FrontServerConsumer()
        u.update_lobby_state_request.update_actions.add().ready_to_start \
            .deck.units.extend([74, 75])
        yield u
        time.sleep(0.3)
        v = front_pb_pb2.FrontServerConsumer()
        v.update_lobby_state_request.update_actions.add().leave_lobby \
            .SetInParent()
        yield v
        time.sleep(0.3)

    recues = []
    try:
        for r in stub.FrontConnection(requetes(), timeout=10):
            recues.append(r)
            print("<<< %s" % fe.desc(r)[:300])
    except grpc.RpcError as e:
        print("(flux termine : %s)" % e)

    ok = False
    for r in recues:
        if r.HasField("create_lobby_response"):
            n = r.create_lobby_response.lobby_state
            assert n.HasField("lobby_state"), "lobby_state absent"
            ls = n.lobby_state
            assert ls.lobby_status in (1, 4), ls.lobby_status
            assert len(ls.members) == 1
            assert ls.members[0].is_host
            assert n.HasField("permissions")
            ok = True
            print("\nOK  CreateLobbyResponse non vide : statut=%d membre=%r "
                  "droits_hote=%s" %
                  (ls.lobby_status, ls.members[0].player_handle.player_name,
                   list(n.permissions.host_permissions.allowed_actions)))
    assert ok, "aucun create_lobby_response recu"
    assert any(r.HasField("update_lobby_state_response") for r in recues), \
        "aucune reponse aux actions de salon"
    print("OK  %d reponse(s) recues, dont update_lobby_state_response" %
          len(recues))

    if serveur is not None:
        serveur.stop(0)
    print("TEST SALON : OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())
