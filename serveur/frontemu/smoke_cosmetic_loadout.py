# -*- coding: utf-8 -*-
"""LOT-31 - persistance du loadout cosmetique.

Verifie, in-process (pas de serveur lance), que :
  1. `save_cosmetic_loadout_request` est FUSIONNE par slot et ECRIT dans
     `cosmetic_loadout.json` ;
  2. le login suivant RE-SERT ce loadout dans
     `LoginResponse.cosmetic_loadout` ET `ProfileData.cosmetic_loadout` ;
  3. un slot renvoye a 0 (desquipement) est RETIRE du fichier et plus servi.

Usage :
    cd serveur/frontemu
    python -u smoke_cosmetic_loadout.py
"""
import os
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
sys.path.insert(0, os.path.join(HERE, "gen"))

import front_emu  # noqa: E402

STATE = os.path.join(tempfile.gettempdir(), "ba_cos_loadout_smoke.json")


def fresh_cfg():
    cfg = front_emu.Cfg()
    front_emu.CFG = cfg           # les helpers lisent le global CFG
    return cfg


def send(cfg, build):
    m = front_emu.mk("front_pb.FrontServerConsumer")
    m.message_context.id = 1
    build(m)
    return front_emu.process_front(m, cfg, "smoke-peer")


def login(cfg):
    out = send(cfg, lambda m: m.steam_login_request.steam_login_request_data.
               SetInParent())
    for o in out:
        if o.HasField("login_response"):
            return o.login_response
    raise AssertionError("aucun login_response")


def main():
    try:
        os.remove(STATE)
    except OSError:
        pass
    front_emu.COSMETIC_STATE_FILE = STATE
    ok = 0

    # --- 1. deux slots, envoyes separement (comme le client) --------------
    cfg = fresh_cfg()
    send(cfg, lambda m: setattr(
        m.save_cosmetic_loadout_request.cosmetic_loadout.hq_skin, "id", 11))
    send(cfg, lambda m: setattr(
        m.save_cosmetic_loadout_request.cosmetic_loadout.emote_3, "id", 134))
    assert os.path.isfile(STATE), "cosmetic_loadout.json non ecrit"
    text = open(STATE, encoding="utf-8").read()
    assert '"hq_skin": 11' in text, text
    assert '"emote_3": 134' in text, text
    print("OK 1. save fusionne + persiste :", text.replace("\n", " "))
    ok += 1

    # --- 2. le login suivant re-sert le loadout ---------------------------
    cfg = fresh_cfg()            # nouveau "demarrage" (state relu du disque)
    lr = login(cfg)
    c = lr.cosmetic_loadout
    assert c.hq_skin.id == 11, c
    assert c.emote_3.id == 134, c
    assert lr.profile_data.cosmetic_loadout.hq_skin.id == 11
    assert lr.profile_data.cosmetic_loadout.emote_3.id == 134
    # les autres slots restent ABSENTS (id 0 ferait planter CosmeticItemTable)
    assert not c.HasField("spray"), "spray ne doit pas etre present"
    print("OK 2. login re-sert hq_skin=11 emote_3=134 (spray absent)")
    ok += 1

    # --- 3. desquipement (id 0) retire le slot ---------------------------
    cfg = fresh_cfg()
    send(cfg, lambda m: setattr(
        m.save_cosmetic_loadout_request.cosmetic_loadout.hq_skin, "id", 0))
    cfg = fresh_cfg()
    lr = login(cfg)
    assert not lr.cosmetic_loadout.HasField("hq_skin"), \
        "hq_skin desequipe doit disparaitre"
    assert lr.cosmetic_loadout.emote_3.id == 134
    print("OK 3. desquipement retire hq_skin, emote_3 conserve")
    ok += 1

    print("\nCOSMETIC LOADOUT : %d/3 OK" % ok)
    return 0


if __name__ == "__main__":
    sys.exit(main())
