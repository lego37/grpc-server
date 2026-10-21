#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Invite simule pour tester une PARTIE PERSONNALISEE ouverte dans l'UI.

Le client Unity est l'hote (salon cree par l'ecran PARTIE PERSONNALISEE).
Ce script se connecte au MEME FrontEmu avec le meme steam_id, se fait
decaler par `identity_for`, rejoint le salon de l'hote (create_lobby_request
sur un salon existant) puis se declare pret.

Usage :
    python smoke_custom_guest.py --port 10148 --hold 30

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
from smoke_lan import Client, login, creer_salon, pret   # noqa: E402


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--port", type=int, default=10148)
    ap.add_argument("--steam-id", type=int, default=76561200028960933)
    ap.add_argument("--name", default="Invite")
    ap.add_argument("--hold", type=float, default=30.0,
                    help="duree de maintien de la connexion (s)")
    args = ap.parse_args()

    c = Client(args.port, "invite", args.steam_id)
    c.start()
    login(c, args.steam_id, args.name)
    r = c.wait_for(lambda m: m.HasField("login_response"), timeout=15)
    idb = r.login_response.profile_data.steam_id
    print("INVITE login id=%d" % idb, flush=True)

    # Rejoint le salon 1v1 de l'hote (le serveur choisit le salon libre).
    creer_salon(c, idb, args.name)
    r = c.wait_for(lambda m: m.HasField("create_lobby_response"), timeout=15)
    ls = r.create_lobby_response.lobby_state.lobby_state
    print("INVITE salon : %d membre(s), hote=%r, mode=%s" %
          (len(ls.members), ls.host_handle.player_name, ls.game_mode),
          flush=True)
    if len(ls.members) < 2:
        print("INVITE ERREUR : pas rejoint le salon de l'hote", flush=True)
        c.close()
        return 2

    pret(c, [74, 75, 76, 73, 69, 85, 80, 72])
    print("INVITE pret (deck 8 unites), maintien %.0fs" % args.hold, flush=True)
    time.sleep(max(1.0, args.hold))
    c.close()
    time.sleep(0.5)
    print("INVITE fin", flush=True)
    return 0


if __name__ == "__main__":
    sys.exit(main())
