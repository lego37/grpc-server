#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Test des limites de salon (partie personnalisee).

Couvre :

    1. 1v1 : un 3e client ne doit PAS entrer dans le salon de 2 joueurs ;
       il cree son propre salon (1 membre).
    2. depart de l'hote : le joueur restant devient hote (is_host recalcule).
    3. dernier joueur : dissolution + lobby_closed_notification DISBANDED.
    4. 2v2 : 4 joueurs max ; un 5e client cree un salon separe.

Usage :
    python smoke_lobby_capacity.py              # serveur interne (port 10196)
    python smoke_lobby_capacity.py --externe    # serveur deja lance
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
fe.LOG_FILE = os.path.join(HERE, "smoke_lobby_capacity.log")

# les login_response pèsent ~30 Ko : ne pas les imprimer en entier
fe.desc_cut = lambda m, n=150: m.DESCRIPTOR.name


def creer_salon_mode(c, steam_id, nom, mode):
    m = front_pb_pb2.FrontServerConsumer()
    m.create_lobby_request.game_mode = mode
    m.create_lobby_request.rating.league = 1            # IRON
    m.create_lobby_request.host_player.player_handle.steam_id = steam_id
    m.create_lobby_request.host_player.player_name = nom
    c.send(m)


def quitter(c):
    m = front_pb_pb2.FrontServerConsumer()
    m.update_lobby_state_request.update_actions.add().leave_lobby.SetInParent()
    c.send(m)
    return c.wait_for(lambda r: r.HasField("update_lobby_state_response"),
                      quoi="update_lobby_state_response (leave_lobby)")


def changer_mode(c, mode):
    m = front_pb_pb2.FrontServerConsumer()
    m.update_lobby_state_request.update_actions.add().change_mode.new_mode = mode
    c.send(m)
    return c.wait_for(lambda r: r.HasField("update_lobby_state_response"),
                      quoi="update_lobby_state_response (change_mode)")


def echanger_slots(c, sid, nom, autre_sid, autre_nom, slot):
    """update_member { role_slot, swap_with_player }, comme le drag de l'UI."""
    m = front_pb_pb2.FrontServerConsumer()
    a = m.update_lobby_state_request.update_actions.add()
    a.update_member.player_to_change.CopyFrom(fe.ph_with_name(sid, nom))
    a.update_member.role_slot = slot
    a.update_member.swap_with_player.CopyFrom(
        fe.ph_with_name(autre_sid, autre_nom))
    c.send(m)
    r = c.wait_for(lambda x: x.HasField("update_lobby_state_response"),
                   quoi="update_lobby_state_response (update_member)")
    return r.update_lobby_state_response.current_state.lobby_state


def membres(ls):
    return [(m.player_handle.player_name,
             m.player_handle.player_handle.steam_id,
             m.role_slot, m.is_host) for m in ls.members]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--port", type=int, default=10196)
    ap.add_argument("--externe", action="store_true")
    a = ap.parse_args()

    serveur = None
    if not a.externe:
        cfg = fe.Cfg()
        cfg.port = a.port
        cfg.game_port = a.port
        fe.CFG = cfg
        fe.GAME = fe.GameRoom(cfg)
        # 5 flux FrontConnection ouverts en parallele : chaque flux occupe
        # un worker tant que le client reste connecte.
        serveur, borne = fe.build_server("127.0.0.1", a.port, workers=8)
        if not borne:
            print("impossible d'ecouter sur le port %d" % a.port)
            return 1
        serveur.start()
        time.sleep(0.5)

    noms = ["A", "B", "C", "D", "E"]
    clients = [Client(a.port, n, 1111, timeout=120) for n in noms]
    for c in clients:
        c.start()

    try:
        print("\n--- 1. login des 5 clients")
        for c, n in zip(clients, noms):
            login(c, 1111, n)
        ids = {}
        for c, n in zip(clients, noms):
            r = c.wait_for(lambda x: x.HasField("login_response"),
                           timeout=60, quoi="login_response")
            ids[n] = r.login_response.profile_data.steam_id
            print("    %s -> %d" % (n, ids[n]))
        assert len(set(ids.values())) == len(ids), ids
        print("OK  identites distinctes")

        A, B, C, D, E = clients

        print("\n--- 2. 1v1 : 2 joueurs max")
        creer_salon_mode(A, 1111, "A", 1)
        ra = A.wait_for(lambda r: r.HasField("create_lobby_response"))
        assert len(ra.create_lobby_response.lobby_state.lobby_state.members) == 1
        A.drain()

        creer_salon_mode(B, 1111, "B", 1)
        rb = B.wait_for(lambda r: r.HasField("create_lobby_response"))
        lsb = rb.create_lobby_response.lobby_state.lobby_state
        assert len(lsb.members) == 2, len(lsb.members)
        A.wait_for(lambda r: r.HasField("lobby_state_notification"))
        A.drain()
        B.drain()
        print("    A+B : %d membre(s), statut=%d" %
              (len(lsb.members), lsb.lobby_status))

        creer_salon_mode(C, 1111, "C", 1)
        rc = C.wait_for(lambda r: r.HasField("create_lobby_response"))
        lsc = rc.create_lobby_response.lobby_state.lobby_state
        print("    C : %d membre(s), hote=%r, statut=%d" %
              (len(lsc.members), lsc.host_handle.player_name,
               lsc.lobby_status))
        assert len(lsc.members) == 1, \
            "le 3e joueur est entre dans le salon 1v1 (%d membres)" % len(lsc.members)
        assert lsc.host_handle.player_handle.steam_id == ids["C"]
        # A ne doit pas avoir recu un etat a 3 membres
        with A.lock:
            trois = [x for x in A.recues
                     if x.HasField("lobby_state_notification")
                     and len(x.lobby_state_notification.lobby_state.members) == 3]
        assert not trois, "A a recu un salon 1v1 a 3 membres"
        print("OK  1v1 plafonne a 2 ; C a cree son propre salon")

        print("\n--- 3. depart de l'hote : B devient hote")
        A.drain()
        B.drain()
        quitter(A)
        nb = B.wait_for(lambda r: r.HasField("lobby_state_notification"),
                        quoi="lobby_state_notification (nouvel hote)")
        lsb = nb.lobby_state_notification.lobby_state
        print("    B voit : %s" % (membres(lsb),))
        assert len(lsb.members) == 1, len(lsb.members)
        assert lsb.host_handle.player_handle.steam_id == ids["B"]
        assert lsb.members[0].is_host
        print("OK  B promu hote apres le depart de A")

        print("\n--- 4. dernier joueur : dissolution")
        B.drain()
        quitter(B)
        n = B.wait_for(lambda r: r.HasField("lobby_closed_notification"),
                       quoi="lobby_closed_notification (DISBANDED)")
        print("    B recoit closure_type=%d" %
              n.lobby_closed_notification.closure_type)
        assert n.lobby_closed_notification.closure_type == 1
        print("OK  salon dissous, notification DISBANDED")

        print("\n--- 4b. C quitte son salon 1v1")
        C.drain()
        quitter(C)
        C.wait_for(lambda r: r.HasField("lobby_closed_notification"),
                   quoi="lobby_closed_notification (C)")
        C.drain()

        print("\n--- 5. 2v2 : 4 joueurs max")
        A.drain()
        creer_salon_mode(A, 1111, "A", 2)
        ra = A.wait_for(lambda r: r.HasField("create_lobby_response"))
        lsa = ra.create_lobby_response.lobby_state.lobby_state
        assert len(lsa.members) == 1
        for c, n in ((B, "B"), (C, "C"), (D, "D")):
            c.drain()
            creer_salon_mode(c, 1111, n, 2)
            r = c.wait_for(lambda x: x.HasField("create_lobby_response"))
            ls = r.create_lobby_response.lobby_state.lobby_state
            print("    %s rejoint : %d membre(s), statut=%d" %
                  (n, len(ls.members), ls.lobby_status))
            attendu = {"B": 2, "C": 3, "D": 4}[n]
            assert len(ls.members) == attendu, (n, len(ls.members))
        A.wait_for(lambda r: r.HasField("lobby_state_notification"))
        A.drain()

        E.drain()
        creer_salon_mode(E, 1111, "E", 2)
        re = E.wait_for(lambda r: r.HasField("create_lobby_response"))
        lse = re.create_lobby_response.lobby_state.lobby_state
        print("    E : %d membre(s), hote=%r" %
              (len(lse.members), lse.host_handle.player_name))
        assert len(lse.members) == 1, \
            "le 5e joueur est entre dans le salon 2v2 (%d membres)" % len(lse.members)
        assert lse.host_handle.player_handle.steam_id == ids["E"]
        print("OK  2v2 plafonne a 4 ; E a cree son propre salon")

        print("\n--- 5b. 2v2 : le GameData suit les slots echanges")
        if a.externe:
            print("    (ignore en --externe : le GameData vit dans le serveur)")
        else:
            A.drain()
            ls = echanger_slots(A, ids["A"], "A", ids["B"], "B", 1)
            slots = {n: s for (n, _i, s, _h) in membres(ls)}
            print("    slots apres echange hote<->B : %s" % slots)
            assert slots == {"A": 1, "B": 0, "C": 2, "D": 3}, slots
            lb = next(lb for lb in fe.LOBBIES.values()
                      if lb.state.game_mode == 2 and len(lb.peers) == 4)
            assert fe.prepare_lobby_game_data(fe.CFG, lb), "GameData non prepare"
            armees = fe.CFG.game_data.game_config.armies
            assert len(armees) == 4, len(armees)
            servis = [(x.players[0].player_handle_with_name.player_name,
                       x.players[0].player_handle_with_name.player_handle.steam_id,
                       x.alliance_id) for x in armees]
            print("    armees servies : %s" % servis)
            attendu = [ids["B"], ids["A"], ids["C"], ids["D"]]
            assert [x[1] for x in servis] == attendu, (servis, attendu)
            assert [x[2] for x in servis] == [0, 1, 0, 1], servis
            print("OK  armees 0/2 = alliance 0 (B, C), 1/3 = alliance 1 (A, D)")
            A.drain()
            ls = echanger_slots(A, ids["A"], "A", ids["B"], "B", 0)
            slots = {n: s for (n, _i, s, _h) in membres(ls)}
            assert slots == {"A": 0, "B": 1, "C": 2, "D": 3}, slots
            print("OK  echange inverse : slots restaures %s" % slots)

        print("\n--- 6. change_mode 1v1 avec 3-4 joueurs : refuse")
        A.drain()
        r = changer_mode(A, 1)
        ls = r.update_lobby_state_response.current_state.lobby_state
        print("    4 joueurs -> mode=%d, %d membre(s)" %
              (ls.game_mode, len(ls.members)))
        assert ls.game_mode == 2, "le 2v2 a 4 joueurs est passe en 1v1"
        assert len(ls.members) == 4

        D.drain()
        quitter(D)
        A.wait_for(lambda r: r.HasField("lobby_state_notification"),
                   quoi="lobby_state_notification (D parti)")
        A.drain()
        r = changer_mode(A, 1)
        ls = r.update_lobby_state_response.current_state.lobby_state
        print("    3 joueurs -> mode=%d, %d membre(s)" %
              (ls.game_mode, len(ls.members)))
        assert ls.game_mode == 2, "le 2v2 a 3 joueurs est passe en 1v1"
        assert len(ls.members) == 3

        C.drain()
        quitter(C)
        A.wait_for(lambda r: r.HasField("lobby_state_notification"),
                   quoi="lobby_state_notification (C parti)")
        A.drain()
        r = changer_mode(A, 1)
        ls = r.update_lobby_state_response.current_state.lobby_state
        print("    2 joueurs -> mode=%d, %d membre(s), statut=%d" %
              (ls.game_mode, len(ls.members), ls.lobby_status))
        assert ls.game_mode == 1, "le 2v2 a 2 joueurs n'est pas passe en 1v1"
        assert len(ls.members) == 2
        assert ls.lobby_status == 2          # FULL
        print("OK  passage en 1v1 autorise seulement a 2 joueurs")

        # verifie l'etat final du salon (A+B en 1v1) via le serveur interne
        if not a.externe:
            salons = [lb for lb in fe.LOBBIES.values()
                      if lb.state.game_mode == 1 and len(lb.peers) == 2]
            assert salons, "salon 1v1 a 2 joueurs introuvable"
            print("    salon 1v1 interne : %d membre(s)" % len(salons[0].peers))
    finally:
        for c in clients:
            c.close()
        time.sleep(0.3)
        if serveur is not None:
            serveur.stop(0)

    print("\nTEST CAPACITE SALON : OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())
