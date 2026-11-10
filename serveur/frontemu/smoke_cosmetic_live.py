# -*- coding: utf-8 -*-
"""LOT-31 - persistance du loadout cosmetique, test EN DIRECT.

Se connecte au FrontEmu qui tourne (gRPC bidirectionnel `FrontConnection`) :
  1. session A : login + deux `save_cosmetic_loadout_request` (slots separes) ;
  2. session B : login seul -> le loadout doit etre RE-SERVI dans
     `login_response.cosmetic_loadout`.

Le loadout est ecrit dans `serveur/frontemu/cosmetic_loadout.json` (le fameux
etat qui survit au redemarrage) ; le script retire son entree de test a la fin.

Usage :
    cd serveur/frontemu
    python -u smoke_cosmetic_live.py [port]
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "gen"))

import grpc  # noqa: E402

import front_pb_pb2  # noqa: E402
import front_pb_pb2_grpc  # noqa: E402

PORT = int(sys.argv[1]) if len(sys.argv) > 1 else 10148
SID = 76561198000000042          # identite de test (ne touche pas le joueur)
STATE = os.path.join(HERE, "cosmetic_loadout.json")


def login_msg():
    m = front_pb_pb2.FrontServerConsumer()
    m.message_context.id = 1
    d = m.steam_login_request.steam_login_request_data
    d.player_handle.steam_id = SID
    d.player_name = "CosmeticSmoke"
    return m


def save_msg(slot, cid):
    m = front_pb_pb2.FrontServerConsumer()
    m.message_context.id = 2
    getattr(m.save_cosmetic_loadout_request.cosmetic_loadout, slot).id = cid
    return m


def session(requests):
    channel = grpc.insecure_channel("127.0.0.1:%d" % PORT)
    stub = front_pb_pb2_grpc.FrontServiceStub(channel)
    out = []
    try:
        for resp in stub.FrontConnection(iter(requests), timeout=10):
            out.append(resp)
    except grpc.RpcError as exc:
        print("  (stream ferme : %s)" % exc.code())
    finally:
        channel.close()
    return out


def login_loadout(responses):
    for r in responses:
        if r.HasField("login_response"):
            return r.login_response.cosmetic_loadout
    raise AssertionError("aucun login_response")


def main():
    print("cible : 127.0.0.1:%d" % PORT)
    ok = 0

    # --- 1. session A : login puis deux sauvegardes de slot --------------
    resps = session([login_msg(), save_msg("hq_skin", 11),
                     save_msg("emote_3", 134)])
    assert any(r.HasField("login_response") for r in resps), "login A"
    assert os.path.isfile(STATE), "cosmetic_loadout.json non ecrit"
    text = open(STATE, encoding="utf-8").read()
    assert '"hq_skin": 11' in text and '"emote_3": 134' in text, text
    print("OK 1. save en direct persiste (hq_skin=11, emote_3=134)")
    ok += 1

    # --- 2. session B : login seul -> loadout re-servi -------------------
    resps = session([login_msg()])
    loadout = login_loadout(resps)
    assert loadout.hq_skin.id == 11, loadout
    assert loadout.emote_3.id == 134, loadout
    assert not loadout.HasField("spray"), "spray ne doit pas etre servi"
    print("OK 2. login re-sert le loadout persiste")
    ok += 1

    print("\nCOSMETIC LOADOUT LIVE : %d/2 OK" % ok)
    return 0


if __name__ == "__main__":
    code = main()
    # nettoyage : retire l'entree de test du fichier d'etat
    try:
        import json
        state = json.load(open(STATE, encoding="utf-8"))
        state.pop(str(SID), None)
        with open(STATE, "w", encoding="utf-8", newline="\n") as f:
            json.dump(state, f, indent=1, sort_keys=True)
            f.write("\n")
    except (OSError, ValueError):
        pass
    sys.exit(code)
