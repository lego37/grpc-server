#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Invites simules pour tester une PARTIE PERSONNALISEE ouverte dans l'UI.

Le client Unity est l'hote (salon cree par l'ecran PARTIE PERSONNALISEE).
Ce script se connecte au MEME FrontEmu avec le meme steam_id, se fait
decaler par `identity_for`, rejoint le salon de l'hote (create_lobby_request
sur un salon existant) puis se declare pret.

Usage :
    python smoke_custom_guest.py --port 10148 --hold 30
    python smoke_custom_guest.py --port 10148 --count 3 --mode 2 --hold 90

`--count 3 --mode 2` sert au test 2v2 : l'hote cree un salon 2v2 dans l'UI,
puis les trois invites rejoignent le meme salon (4 membres) et se declarent
prets. L'hote clique LANCER UNE PARTIE ; les invites n'ont pas de canal
partie, leurs armees restent inactives.

Le script ne lance pas de serveur : il se connecte au FrontEmu deja lance.
"""
import argparse
import os
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)

import front_emu as fe                         # noqa: E402
import front_pb_pb2                            # noqa: E402
from smoke_lan import Client, login, pret      # noqa: E402

# les login_response pesent ~30 Ko : ne pas les imprimer en entier
fe.desc_cut = lambda m, n=150: m.DESCRIPTOR.name


def creer_salon_mode(c, steam_id, nom, mode):
    """create_lobby_request dans un mode donne (1=1v1, 2=2v2)."""
    m = front_pb_pb2.FrontServerConsumer()
    m.create_lobby_request.game_mode = mode
    m.create_lobby_request.rating.league = 1            # IRON
    m.create_lobby_request.host_player.player_handle.steam_id = steam_id
    m.create_lobby_request.host_player.player_name = nom
    c.send(m)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--port", type=int, default=10148)
    ap.add_argument("--steam-id", type=int, default=76561200028960933)
    ap.add_argument("--name", default="Invite")
    ap.add_argument("--count", type=int, default=1,
                    help="nombre d'invites (1 pour le test 1v1, 3 pour le 2v2)")
    ap.add_argument("--mode", type=int, default=1,
                    help="mode du salon de l'hote (1=1v1, 2=2v2)")
    ap.add_argument("--hold", type=float, default=30.0,
                    help="duree de maintien des connexions (s)")
    args = ap.parse_args()

    clients = []
    timeout = max(60.0, args.hold + 60.0)
    try:
        for i in range(args.count):
            nom = "%s%d" % (args.name, i + 1) if args.count > 1 else args.name
            c = Client(args.port, nom, args.steam_id, timeout=timeout)
            c.start()
            clients.append(c)
            login(c, args.steam_id, nom)
            r = c.wait_for(lambda m: m.HasField("login_response"),
                           timeout=60)
            idb = r.login_response.profile_data.steam_id
            print("%s login id=%d" % (nom, idb), flush=True)

            creer_salon_mode(c, idb, nom, args.mode)
            r = c.wait_for(lambda m: m.HasField("create_lobby_response"),
                           timeout=30)
            ls = r.create_lobby_response.lobby_state.lobby_state
            print("%s salon : %d membre(s), hote=%r, mode=%s" %
                  (nom, len(ls.members), ls.host_handle.player_name,
                   ls.game_mode), flush=True)
            if len(ls.members) < 2 + i:
                print("%s ERREUR : pas rejoint le salon de l'hote (%d membres)"
                      % (nom, len(ls.members)), flush=True)
                return 2

            pret(c, [74, 75, 76, 73, 69, 85, 80, 72])
            print("%s pret (deck 8 unites)" % nom, flush=True)
            time.sleep(0.5)

        print("INVITES prets : %d connexion(s), maintien %.0fs" %
              (len(clients), args.hold), flush=True)
        time.sleep(max(1.0, args.hold))
    finally:
        for c in clients:
            c.close()
        time.sleep(0.5)
    print("INVITES fin", flush=True)
    return 0


if __name__ == "__main__":
    sys.exit(main())
