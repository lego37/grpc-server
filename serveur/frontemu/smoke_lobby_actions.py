# -*- coding: utf-8 -*-
"""Test de bout en bout des actions de salon (partie personnalisee).

Couvre les trois actions qui n'etaient pas traitees par FrontEmu :

    update_member  -> change le role / le slot d'un membre
    promote_host   -> transfere l'hotage (host_handle + is_host)
    kick_member    -> l'hote exclut un joueur (LOBBY_CLOSE_TYPE_KICKED)

Usage :
    python smoke_lobby_actions.py              # serveur interne (port 10199)
    python smoke_lobby_actions.py --externe    # serveur deja lance
"""
import argparse
import os
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import front_emu as fe                         # noqa: E402
import front_pb_pb2                            # noqa: E402
from smoke_lan import Client, login, creer_salon, lancer  # noqa: E402

# journal separe : les sessions de test ne doivent pas polluer front_emu.log
fe.LOG_FILE = os.path.join(HERE, "smoke_lobby_actions.log")


def action(c, kind, **champs):
    """envoie un update_lobby_state_request avec une seule action."""
    m = front_pb_pb2.FrontServerConsumer()
    a = m.update_lobby_state_request.update_actions.add()
    getattr(a, kind).SetInParent()
    sub = getattr(a, kind)
    for k, v in champs.items():
        if hasattr(v, "DESCRIPTOR"):
            getattr(sub, k).CopyFrom(v)
        else:
            setattr(sub, k, v)
    c.send(m)
    return c.wait_for(lambda r: r.HasField("update_lobby_state_response"),
                      quoi="update_lobby_state_response")


def membre(ls, steam_id):
    for m in ls.members:
        if m.player_handle.player_handle.steam_id == steam_id:
            return m
    return None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--port", type=int, default=10199)
    ap.add_argument("--externe", action="store_true")
    a = ap.parse_args()

    serveur = None
    if not a.externe:
        cfg = fe.Cfg()
        cfg.port = a.port
        cfg.game_port = a.port
        fe.CFG = cfg
        fe.GAME = fe.GameRoom(cfg)
        serveur, borne = fe.build_server("127.0.0.1", a.port, workers=4)
        if not borne:
            print("impossible d'ecouter sur le port %d" % a.port)
            return 1
        serveur.start()
        time.sleep(0.5)

    A = Client(a.port, "hote", 1111)
    B = Client(a.port, "invite", 1111)
    A.start()
    B.start()

    try:
        print("\n--- 1. login + salon")
        login(A, 1111, "Hote")
        login(B, 1111, "Invite")
        la = A.wait_for(lambda r: r.HasField("login_response"))
        lb = B.wait_for(lambda r: r.HasField("login_response"))
        ida = la.login_response.profile_data.steam_id
        idb = lb.login_response.profile_data.steam_id
        print("    identites : hote=%d invite=%d" % (ida, idb))
        assert ida != idb

        creer_salon(A, 1111, "Hote")
        ra = A.wait_for(lambda r: r.HasField("create_lobby_response"))
        assert len(ra.create_lobby_response.lobby_state.lobby_state.members) == 1
        A.drain()
        creer_salon(B, 1111, "Invite")
        rb = B.wait_for(lambda r: r.HasField("create_lobby_response"))
        ls = rb.create_lobby_response.lobby_state.lobby_state
        assert len(ls.members) == 2, len(ls.members)
        # les deux handles du salon doivent etre les identites de LOGIN
        # (uniques), meme si les deux clients ont annonce le meme steam_id.
        assert membre(ls, ida) is not None, "hote absent (id login %d)" % ida
        assert membre(ls, idb) is not None, "invite absent (id login %d)" % idb
        A.wait_for(lambda r: r.HasField("lobby_state_notification"))
        A.drain()
        B.drain()
        print("OK  salon a 2 membres")

        A.drain()
        B.drain()
        print("\n--- 2. update_member (slot de l'invite)")
        r = action(A, "update_member", player_to_change=fe.ph_with_name(idb, "Invite"),
                   role_slot=1)
        ls = r.update_lobby_state_response.current_state.lobby_state
        m = membre(ls, idb)
        assert m is not None and m.role_slot == 1, (m.role_slot if m else None)
        print("OK  role_slot=%d pour l'invite" % m.role_slot)

        A.drain()
        B.drain()
        print("\n--- 2b. update_member avec swap_with_player (drag UI)")
        r = action(A, "update_member",
                   player_to_change=fe.ph_with_name(ida, "Hote"),
                   role_slot=1,
                   swap_with_player=fe.ph_with_name(idb, "Invite"))
        ls = r.update_lobby_state_response.current_state.lobby_state
        mh = membre(ls, ida)
        mi = membre(ls, idb)
        assert mh is not None and mi is not None
        assert mh.role_slot == 1, mh.role_slot
        assert mi.role_slot == 0, mi.role_slot
        slots = [m.role_slot for m in ls.members]
        assert len(slots) == len(set(slots)), slots
        print("OK  echange hote<->invite : slots %s" % slots)

        # le GameData doit suivre les slots : armee 0/2 = alliance 0,
        # armee 1/3 = alliance 1. L'ancien code servait l'ordre d'arrivee.
        print("\n--- 2c. GameData servi apres le swap (armees par slot)")
        if a.externe:
            print("    (ignore en --externe : le GameData vit dans le serveur)")
        else:
            lb = next(iter(fe.LOBBIES.values()))
            assert fe.prepare_lobby_game_data(fe.CFG, lb), "GameData non prepare"
            armees = fe.CFG.game_data.game_config.armies[:2]
            ids = [a.players[0].player_handle_with_name.player_handle.steam_id
                   for a in armees]
            noms = [a.players[0].player_handle_with_name.player_name
                    for a in armees]
            assert ids == [idb, ida], (ids,
                                       "attendu [invite(slot 0), hote(slot 1)]")
            print("OK  armees par slot : %s -> %s" % (noms, ids))

        A.drain()
        B.drain()
        print("\n--- 3. un non-hote ne peut pas exclure")
        B.drain()
        action(B, "kick_member", player_handle=fe.ph_with_name(ida, "Hote"))
        time.sleep(0.4)
        with A.lock:
            exclu = [x for x in A.recues
                     if x.HasField("lobby_closed_notification")]
        assert not exclu, "un non-hote a pu exclure l'hote"
        print("OK  exclusion refusee au non-hote")

        A.drain()
        B.drain()
        print("\n--- 4. promote_host (l'invite devient hote)")
        # Remettre l'hote en slot 0 et l'invite en slot 1 : dans l'UI reelle,
        # c'est l'invite (slot 1) qui est promu puis qui reinvite l'ancien
        # hote. Sans ce swap, l'hote restant serait en slot 0 et le bug de
        # slot du a la reinvitation ne serait pas reproduit.
        r = action(A, "update_member",
                   player_to_change=fe.ph_with_name(ida, "Hote"),
                   role_slot=0,
                   swap_with_player=fe.ph_with_name(idb, "Invite"))
        ls = r.update_lobby_state_response.current_state.lobby_state
        assert membre(ls, ida).role_slot == 0
        assert membre(ls, idb).role_slot == 1
        # `action()` renvoie le PREMIER update_lobby_state_response de la file :
        # sans drain, la promotion relirait la reponse du swap (etat perime).
        A.drain()
        B.drain()
        r = action(A, "promote_host", new_host=fe.ph_with_name(idb, "Invite"))
        ls = r.update_lobby_state_response.current_state.lobby_state
        assert ls.host_handle.player_handle.steam_id == idb
        assert membre(ls, idb).is_host
        assert not membre(ls, ida).is_host
        # La reponse revient a A : son front_receiver doit rester SON identite,
        # meme apres le transfert d'hotage (regression : l'alias protobuf
        # entre claims et host_handle reecrivait la claim de l'ancien hote).
        recu = r.update_lobby_state_response.current_state.front_receiver.steam_id
        assert recu == ida, "reponse promote_host envoyee a %d au lieu de %d" % (
            recu, ida)
        # le client B recoit le nouvel etat
        rb = B.wait_for(lambda x: x.HasField("lobby_state_notification"))
        lsb = rb.lobby_state_notification.lobby_state
        assert lsb.host_handle.player_handle.steam_id == idb
        assert rb.lobby_state_notification.front_receiver.steam_id == idb
        print("OK  hote transfere a l'invite (is_host + destinataires coherents)")

        A.drain()
        B.drain()
        print("\n--- 5. kick_member (le nouvel hote exclut l'ancien)")
        A.drain()
        action(B, "kick_member", player_handle=fe.ph_with_name(ida, "Hote"))
        n = A.wait_for(lambda x: x.HasField("lobby_closed_notification"),
                       quoi="lobby_closed_notification")
        print("    notification recue par l'exclu : closure_type=%d" %
              n.lobby_closed_notification.closure_type)
        assert n.lobby_closed_notification.closure_type == 2
        assert n.lobby_closed_notification.front_receiver.steam_id == ida, (
            "KICKED envoye a %d au lieu de %d" %
            (n.lobby_closed_notification.front_receiver.steam_id, ida))
        # le salon de l'hote ne contient plus qu'un membre
        rb = B.wait_for(lambda x: x.HasField("update_lobby_state_response"))
        ls = rb.update_lobby_state_response.current_state.lobby_state
        assert len(ls.members) == 1, len(ls.members)
        print("OK  exclu notifie (KICKED, bon destinataire), salon a 1 membre")

        A.drain()
        B.drain()
        print("\n--- 5b. invitation acceptee apres promotion")
        m = front_pb_pb2.FrontServerConsumer()
        inv = m.invite_player_to_party_request
        inv.player_handle.steam_id = ida
        inv.party_type = 3          # PARTY_TYPE_CUSTOM_LOBBY
        inv.game_mode = 1           # MODE_1V1
        B.send(m)
        n = A.wait_for(lambda x: x.HasField("party_invite_request_notification"),
                       quoi="party_invite_request_notification")
        ni = n.party_invite_request_notification
        assert ni.player_handle.player_handle.steam_id == idb
        assert ni.front_receiver.steam_id == ida, (
            "invitation envoyee a %d au lieu de %d" %
            (ni.front_receiver.steam_id, ida))
        print("OK  invitation recue par l'invite, destinee a son identite")

        m = front_pb_pb2.FrontServerConsumer()
        rep = m.party_invite_reply_request
        rep.party_leader_handle.steam_id = idb
        rep.front_sender.CopyFrom(fe.ph_with_name(ida, "Hote"))
        rep.accepted = True
        rep.deck.units.extend([74, 75])
        rep.party_type = 3
        rep.game_mode = 1
        A.send(m)
        ra = A.wait_for(lambda x: x.HasField("party_invite_reply_response"),
                        quoi="party_invite_reply_response")
        assert ra.party_invite_reply_response.inParty
        ids = [x.player_handle.steam_id
               for x in ra.party_invite_reply_response.members]
        assert sorted(ids) == sorted([ida, idb]), ids
        print("OK  reponse d'invitation : membres %s" % ids)

        na = A.wait_for(lambda x: x.HasField("lobby_state_notification"),
                        quoi="lobby_state_notification (invite)")
        nb = B.wait_for(lambda x: x.HasField("lobby_state_notification"),
                        quoi="lobby_state_notification (hote)")
        for client, notif, propre in ((A, na, ida), (B, nb, idb)):
            ls = notif.lobby_state_notification.lobby_state
            ids = [mm.player_handle.player_handle.steam_id
                   for mm in ls.members]
            assert sorted(ids) == sorted([ida, idb]), (client.name, ids)
            slots = sorted(mm.role_slot for mm in ls.members)
            assert slots == [0, 1], (client.name, slots)
            # regression : is_host ne doit pas suivre le slot 0 ; apres la
            # reinvitation l'hote (B) est en slot 1 et l'invite en slot 0.
            assert membre(ls, ida).role_slot == 0, client.name
            assert membre(ls, idb).role_slot == 1, client.name
            hotes = [mm.player_handle.player_handle.steam_id
                     for mm in ls.members if mm.is_host]
            assert hotes == [idb], (client.name, hotes)
            recu = notif.lobby_state_notification.front_receiver.steam_id
            assert recu == propre, (client.name, recu, propre)
        print("OK  salon a 2 identites distinctes, slots uniques, "
              "destinataires corrects")

        A.drain()
        B.drain()
        print("\n--- 6. l'invite quitte puis revient (create_lobby_request)")
        action(A, "leave_lobby")
        A.drain()
        B.drain()
        B.drain()
        creer_salon(A, 1111, "Hote")
        ra = A.wait_for(lambda x: x.HasField("create_lobby_response"))
        ls = ra.create_lobby_response.lobby_state.lobby_state
        assert len(ls.members) == 2, len(ls.members)
        print("OK  retour dans le salon")
        A.drain()
        B.drain()
        print("\n--- 7. changement de mode direct (sans leave_lobby)")
        m = front_pb_pb2.FrontServerConsumer()
        m.create_lobby_request.game_mode = 2
        m.create_lobby_request.rating.league = 1
        m.create_lobby_request.host_player.player_handle.steam_id = 1111
        m.create_lobby_request.host_player.player_name = "Invite"
        B.send(m)
        rb = B.wait_for(lambda x: x.HasField("create_lobby_response"),
                        quoi="create_lobby_response (2v2)")
        lsb = rb.create_lobby_response.lobby_state.lobby_state
        assert lsb.game_mode == 2, lsb.game_mode
        assert len(lsb.members) == 1, len(lsb.members)
        # l'ancien salon 1v1 ne doit plus contenir l'invite
        na = A.wait_for(lambda x: x.HasField("lobby_state_notification"),
                        quoi="lobby_state_notification (depart de l'invite)")
        lsa = na.lobby_state_notification.lobby_state
        assert len(lsa.members) == 1, len(lsa.members)
        assert not any(
            mm.player_handle.player_handle.steam_id == idb
            for mm in lsa.members), "l'invite est reste dans l'ancien salon"
        print("OK  B dans un 2v2, l'ancien 1v1 ne garde que l'hote")
        # l'hote lance : l'invite ne doit plus etre embarque
        A.drain()
        B.drain()
        lancer(A)
        time.sleep(0.8)
        with B.lock:
            recus = [x for x in B.recues
                     if x.HasField("create_game_response")]
        assert not recus, "l'invite a recu le lancement du salon qu'il a quitte"
        print("OK  le lancement du 1v1 ne touche plus l'invite")
    finally:
        A.close()
        B.close()
        time.sleep(0.3)
        if serveur is not None:
            serveur.stop(0)

    print("\nTEST ACTIONS SALON : OK")
    return 0


if __name__ == "__main__":
    sys.exit(main())


