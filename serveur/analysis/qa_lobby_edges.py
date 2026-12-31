# -*- coding: utf-8 -*-
"""Sonde QA : que se passe-t-il si un joueur deja dans un salon en cree un
autre sans envoyer leave_lobby ? (cas limite UI / reconnexion)

Usage : python qa_lobby_edges.py
"""
import os
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
FRONT = os.path.join(os.path.dirname(HERE), "frontemu")
sys.path.insert(0, FRONT)

import front_emu as fe                           # noqa: E402
import front_pb_pb2                              # noqa: E402
from smoke_lan import Client, login, creer_salon  # noqa: E402

fe.LOG_FILE = os.path.join(HERE, "qa_lobby_edges.log")
PORT = 10197


def salon(c, mode, steam_id, nom):
    m = front_pb_pb2.FrontServerConsumer()
    m.create_lobby_request.game_mode = mode
    m.create_lobby_request.rating.league = 1
    m.create_lobby_request.host_player.player_handle.steam_id = steam_id
    m.create_lobby_request.host_player.player_name = nom
    c.send(m)


def lancer(c):
    m = front_pb_pb2.FrontServerConsumer()
    m.update_lobby_state_request.update_actions.add() \
        .start_game.deck.units.extend([74, 75])
    c.send(m)


def etat(lb):
    return "mode=%d host=%r peers=%s" % (
        lb.state.game_mode, lb.claims[lb.host].player_name, list(lb.peers))


def main():
    cfg = fe.Cfg()
    cfg.port = PORT
    cfg.game_port = PORT
    fe.CFG = cfg
    fe.GAME = fe.GameRoom(cfg)
    srv, borne = fe.build_server("127.0.0.1", PORT, workers=4)
    assert borne, "port %d occupe" % PORT
    srv.start()
    time.sleep(0.5)

    A = Client(PORT, "A", 2111)
    B = Client(PORT, "B", 2111)
    A.start()
    B.start()
    try:
        login(A, 2111, "A")
        login(B, 2111, "B")
        A.wait_for(lambda r: r.HasField("login_response"))
        B.wait_for(lambda r: r.HasField("login_response"))

        creer_salon(A, 2111, "A")
        A.wait_for(lambda r: r.HasField("create_lobby_response"))
        A.drain()
        creer_salon(B, 2111, "B")
        B.wait_for(lambda r: r.HasField("create_lobby_response"))
        A.drain()
        B.drain()
        print("1. salon 1v1 commun :")
        for lb in set(fe.LOBBIES.values()):
            print("   " + etat(lb))

        # B cree un 2v2 sans quitter le 1v1
        salon(B, 2, 2111, "B")
        rb = B.wait_for(lambda r: r.HasField("create_lobby_response"))
        ls = rb.create_lobby_response.lobby_state.lobby_state
        print("2. B cree un 2v2 : membres=%d mode=%d host=%r"
              % (len(ls.members), ls.game_mode,
                 ls.host_handle.player_name))
        print("   salons cote serveur :")
        for lb in set(fe.LOBBIES.values()):
            print("   " + etat(lb))

        # A lance son 1v1 : B est-il encore embarque ?
        A.drain()
        B.drain()
        lancer(A)
        time.sleep(1.2)
        with A.lock:
            a_types = [[f.name for f, _ in x.ListFields()] for x in A.recues]
        with B.lock:
            b_types = [[f.name for f, _ in x.ListFields()] for x in B.recues]
        print("3. A lance son 1v1 -> messages A : %s" % a_types)
        print("   messages B : %s" % b_types)
        print("   (attendu : B ne recoit rien s'il a quitte le salon)")
    finally:
        A.close()
        B.close()
        srv.stop(0)


if __name__ == "__main__":
    main()
