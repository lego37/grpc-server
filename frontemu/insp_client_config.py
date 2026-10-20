"""Inspecte les GamePb.GameConfig recuperes dans le client (client_game_config_*.pb).

Usage :
    python insp_client_config.py            # tous les fichiers trouves
    python insp_client_config.py 3          # seulement l'indice 3

Rappel : le client envoie lobby_game_data_hash = "68133aa6d7856a097b158fb0832f8739".
Si md5(octets) tombe sur cette valeur, le dump est exactement la config du client.
"""
import sys
import os
import glob
import hashlib

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import replay_dec as rd

HASH_CLIENT = "68133aa6d7856a097b158fb0832f8739"
HERE = os.path.dirname(os.path.abspath(__file__))


def probe(path):
    raw = open(path, "rb").read()
    gc = rd.mk("game_pb.GameConfig")
    try:
        gc.ParseFromString(raw)
    except Exception as e:
        print("  !! parse impossible : %s" % e)
        return None

    ents = list(gc.entities)
    abil = list(gc.abilities)
    types = sorted(e.entity_type for e in ents)
    # sous-configs presentes sur les entites (indice de "completude")
    sous = {}
    for e in ents:
        for f in e.DESCRIPTOR.fields:
            if f.type != f.TYPE_MESSAGE or f.is_repeated:
                continue
            try:
                if e.HasField(f.name):
                    sous[f.name] = sous.get(f.name, 0) + 1
            except ValueError:
                pass

    print("  fichier      : %s" % os.path.basename(path))
    print("  octets       : %d" % len(raw))
    print("  md5(octets)  : %s%s" % (
        hashlib.md5(raw).hexdigest(),
        "   <-- == lobby_game_data_hash du client !" if hashlib.md5(raw).hexdigest() == HASH_CLIENT else ""))
    print("  entites      : %d   (types: %s%s)" % (
        len(ents), types[:18], " …" if len(types) > 18 else ""))
    print("  capacites    : %d" % len(abil))
    print("  armees       : %d" % len(gc.armies))
    print("  modifiers    : %d  status_effects: %d  attack_modifiers: %d  label_table: %d" % (
        len(gc.modifiers), len(gc.status_effects), len(gc.attack_modifiers), len(gc.label_table)))
    print("  carte        : %r checksum=%s" % (gc.map.asset_runtime_key, gc.map.check_sum))
    print("  build        : %r  api=%s  mode=%s" % (
        gc.version_build.build, gc.version_config.major, gc.game_mode))
    print("  sous-configs d'entite : %s" % (
        ", ".join("%s x%d" % (k, v) for k, v in sorted(sous.items(), key=lambda kv: -kv[1])[:12]) or "aucune"))
    return gc


def main():
    if len(sys.argv) > 1:
        paths = [os.path.join(HERE, "client_game_config_%s.pb" % sys.argv[1])]
    else:
        paths = sorted(glob.glob(os.path.join(HERE, "client_game_config_*.pb")))
    if not paths:
        print("aucun Client_game_config_*.pb dans %s" % HERE)
        return
    best = None
    best_score = -1
    for p in paths:
        if not os.path.exists(p):
            print("--- %s : absent" % os.path.basename(p))
            continue
        print("---")
        gc = probe(p)
        if gc is not None:
            score = len(gc.entities) + len(gc.abilities)
            if score > best_score:
                best_score, best = score, p
    if best:
        print("")
        print("=== le plus complet : %s (%d entites + capacites) ===" % (os.path.basename(best), best_score))


if __name__ == "__main__":
    main()
