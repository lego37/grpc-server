#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Test du groupe (party) et de PartyDisbandedNotification.

Couvre :

    1. invitation A -> B, acceptation, groupe de 2 ;
    2. invitation A -> C, acceptation, groupe de 3 (la reponse de C contient
       bien les 3 membres) ;
    3. disband explicite par le chef : B et C recoivent
       PartyDisbandedNotification (le client vide alors son etat Party) ;
    4. deconnexion du chef : les autres membres sont notifies.

Usage :
    python smoke_party.py              # serveur interne (port 10195)
    python smoke_party.py --externe    # serveur deja lance
"""
import argparse
import os
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import front_emu as fe                         # noqa: E402
import front_pb_pb2                            # noqa: E402
from smoke_lan import Client, login            # noqa: E402

# journal separe : les sessions de test ne doivent pas polluer front_emu.log
fe.LOG_FILE = os.path.join(HERE, "smoke_party.log")

# les login_response pesent ~30 Ko : ne pas les imprimer en entier
fe.desc_cut = lambda m, n=150: m.DESCRIPTOR.name


def inviter(c, cible_steam_id, mode=1):
    m = front_pb_pb2.FrontServerConsumer()
    r = m.invite_player_to_party_request
    r.player_handle.steam_id = cible_steam_id
    r.party_type = 3
    r.game_mode = mode
    c.send(m)


def accepter(c, chef_steam_id, nom, mode=1):
    m = front_pb_pb2.FrontServerConsumer()
    r = m.party_invite_reply_request
    r.party_leader_handle.steam_id = chef_steam_id
    r.accepted = True
    r.party_type = 3
    r.game_mode = mode
    r.front_sender.player_handle.steam_id = c.steam_id
    r.front_sender.player_name = nom
    c.send(m)


def disbandre(c, steam_id, nom):
    m = front_pb_pb2.FrontServerConsumer()
    d = m.disband_party_notification
    d.front_sender.player_handle.steam_id = steam_id
    d.front_sender.player_name = nom
    c.send(m)


def attendre_disband(c, timeout=10):
    n = c.wait_for(lambda r: r.HasField("party_disbanded_notification"),
                   timeout=timeout,
                   quoi="party_disbanded_notification")
    return n.party_disbanded_notification


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--port", type=int, default=10195)
    ap.add_argument("--externe", action="store_true")
    a = ap.parse_args()

    serveur = None
    if not a.externe:
        cfg = fe.Cfg()
        cfg.port = a.port
        cfg.game_port = a.port
        fe.CFG = cfg
        fe.GAME = fe.GameRoom(cfg)
        serveur, borne = fe.build_server("127.0.0.1", a.port, workers=8)
        if not borne:
            print("impossible d'ecouter sur le port %d" % a.port)
            return 1
        serveur.start()
        time.sleep(0.5)

    A = Client(a.port, "A", 1111, timeout=120)
    B = Client(a.port, "B", 2222, timeout=120)
    C = Client(a.port, "C", 3333, timeout=120)
    for c in (A, B, C):
        c.start()

    try:
        print("\n--- 1. login des trois clients")
        for c, sid, nom in ((A, 1111, "A"), (B, 2222, "B"), (C, 3333, "C")):
            login(c, sid, nom)
        ids = {}
        for c, nom in ((A, "A"), (B, "B"), (C, "C")):
            r = c.wait_for(lambda x: x.HasField("login_response"),
                           timeout=60, quoi="login_response")
            ids[nom] = r.login_response.profile_data.steam_id
            print("    %s -> %d" % (nom, ids[nom]))
        assert ids == {"A": 1111, "B": 2222, "C": 3333}, ids
        for c in (A, B, C):
            c.drain()
        print("OK  identites distinctes")

        print("\n--- 2. A invite B, B accepte (groupe de 2)")
        inviter(A, 2222)
        A.wait_for(lambda r: r.HasField("invite_player_to_party_response"),
                   quoi="invite_player_to_party_response (A)")
        B.wait_for(lambda r: r.HasField("party_invite_request_notification"),
                   quoi="party_invite_request_notification (B)")
        accepter(B, ids["A"], "B")
        rb = B.wait_for(lambda r: r.HasField("party_invite_reply_response"),
                        quoi="party_invite_reply_response (B)")
        rep = rb.party_invite_reply_response
        assert rep.inParty
        assert len(rep.members) == 2, len(rep.members)
        A.wait_for(lambda r: r.HasField("party_invite_update_notification"),
                   quoi="party_invite_update_notification (A, B)")
        print("OK  groupe A+B (reponse B : %d membres)" % len(rep.members))

        print("\n--- 3. A invite C, C accepte (groupe de 3)")
        for c in (A, B, C):
            c.drain()
        inviter(A, 3333)
        A.wait_for(lambda r: r.HasField("invite_player_to_party_response"),
                   quoi="invite_player_to_party_response (A, C)")
        C.wait_for(lambda r: r.HasField("party_invite_request_notification"),
                   quoi="party_invite_request_notification (C)")
        accepter(C, ids["A"], "C")
        rc = C.wait_for(lambda r: r.HasField("party_invite_reply_response"),
                        quoi="party_invite_reply_response (C)")
        rep = rc.party_invite_reply_response
        assert rep.inParty
        assert len(rep.members) == 3, len(rep.members)
        noms = sorted(m.player_name for m in rep.members)
        assert noms == ["A", "B", "C"], noms
        A.wait_for(lambda r: r.HasField("party_invite_update_notification"),
                   quoi="party_invite_update_notification (A, C)")
        print("OK  groupe A+B+C (reponse C : %d membres)" % len(rep.members))

        print("\n--- 4. disband explicite par A")
        for c in (A, B, C):
            c.drain()
        disbandre(A, ids["A"], "A")
        nb = attendre_disband(B)
        nc = attendre_disband(C)
        assert nb.front_receiver.steam_id == ids["B"], nb
        assert nc.front_receiver.steam_id == ids["C"], nc
        time.sleep(0.5)
        with A.lock:
            assert not any(x.HasField("party_disbanded_notification")
                           for x in A.recues), \
                "le chef a recu sa propre notification de dissolution"
        print("OK  B et C notifies (front_receiver correct), A non")

        print("\n--- 5. deconnexion du chef A (groupe A+B)")
        for c in (A, B, C):
            c.drain()
        inviter(A, 2222)
        A.wait_for(lambda r: r.HasField("invite_player_to_party_response"),
                   quoi="invite_player_to_party_response (A, 2e)")
        B.wait_for(lambda r: r.HasField("party_invite_request_notification"),
                   quoi="party_invite_request_notification (B, 2e)")
        accepter(B, ids["A"], "B")
        B.wait_for(lambda r: r.HasField("party_invite_reply_response"),
                   quoi="party_invite_reply_response (B, 2e)")
        A.wait_for(lambda r: r.HasField("party_invite_update_notification"),
                   quoi="party_invite_update_notification (A, 2e)")
        B.drain()
        print("    fermeture de la connexion de A...")
        A.close()
        nb = attendre_disband(B, timeout=15)
        assert nb.front_receiver.steam_id == ids["B"], nb
        print("OK  B notifie apres la deconnexion du chef")
    finally:
        for c in (A, B, C):
            c.close()
        time.sleep(0.3)
        if serveur is not None:
            serveur.stop(0)

    print("\nTEST PARTY : OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())
