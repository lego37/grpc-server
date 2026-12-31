#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Decodage des replays Battle Aces (.rep) et fabrication du GameData de partie.

Format d'un .rep (etabli depuis Replay.LoadFromStream, VA 0x183DDD390) :

    fichier  ->  DeflateStream (.NET, DEFLATE brut, sans en-tete)
             ->  CodedInputStream
             ->  protobuf  game_pb.Replay { GameData game_data = 1;
                                            repeated InputActions input_actions = 2; }

Le GameData contient lui-meme :
    game_pb.GameConfig game_config   (entites, armees, carte, config globale, ...)
    repeated game_pb.InputAction initial_actions   (mise en place de la carte)

C'est exactement ce que le serveur de partie doit renvoyer au client dans
JoinedGame.game_data_encoded (gzip(protobuf GameData)) : le client n'a PAS la
config de jeu en local, il la recoit du serveur.

Utilisation autonome :
    python replay_dec.py <fichier.rep>            # resume
    python replay_dec.py <fichier.rep> --dump out.json
"""
import argparse
import glob
import gzip
import hashlib
import os
import sys
import zlib

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "gen"))

import common_pb_pb2                # noqa: F401  (enregistre les descripteurs)
import common_data_pb_pb2           # noqa: F401
import common_game_pb_pb2           # noqa: F401
import common_matchmaking_pb_pb2    # noqa: F401
import common_errors_pb_pb2         # noqa: F401
import game_messages_pb_pb2         # noqa: F401
import game_config_pb_pb2           # noqa: F401
import game_pb_pb2                  # noqa: F401

from google.protobuf import descriptor_pool, message_factory

POOL = descriptor_pool.Default()

# guid d'asset (catalogue Addressables) -> nom de scene .unity
MAP_FTUE = ("05e40b667c43a4248a30460acaf4281c", "RGameFTUE.unity")
MAP_TUTORIAL = ("7282303343c474988bcb5e4782ec47fd", "RGameTutorial.unity")

DEFAULT_REPLAY_DIR = os.path.join(
    os.environ.get("USERPROFILE", r"C:\Users\lego37"),
    "AppData", "LocalLow", "Uncapped Games", "Battle Aces", "AutoSaveReplays")

# Repertoires fouilles pour trouver un GameData temoin, dans l'ordre :
#   1. replays/ a cote du serveur : replays COPIES la, pour ne pas dependre d'un
#      disque externe (les replays du build courant 37822 viennent d'une autre
#      installation, sur le disque D:) ;
#   2. les replays enregistres par l'installation locale.
REPLAY_DIRS = [
    os.path.join(HERE, "replays"),
    DEFAULT_REPLAY_DIR,
]


def mk(full_name):
    """cree un message protobuf par son nom qualifie (insensible au module)"""
    return message_factory.GetMessageClass(POOL.FindMessageTypeByName(full_name))()


def inflate_raw(data):
    """DEFLATE brut (.NET DeflateStream) ; gere aussi zlib/gzip par tolerance."""
    if data[:2] == b"\x1f\x8b":
        return gzip.decompress(data)
    if data[:1] == b"\x78":
        return zlib.decompress(data)
    d = zlib.decompressobj(-15)
    return d.decompress(data) + d.flush()


def load_replay(path):
    """lit un .rep et renvoie un game_pb.Replay"""
    body = inflate_raw(open(path, "rb").read())
    rep = mk("game_pb.Replay")
    rep.ParseFromString(body)
    return rep


def newest_replay(directory=None, min_frames=0, build=None, need_cell=False,
                  min_armies=0):
    """Replay le plus recent decrivant le build voulu.

    On parcourt REPLAY_DIRS dans l'ordre et on s'arrete au PREMIER repertoire
    qui contient un replay exploitable : ainsi `replays/` (replays retail copies
    depuis l'autre installation) gagne toujours sur le dossier AutoSaveReplays
    local -- sinon nos propres parties de test, enregistrees par le client,
    finiraient par servir de temoin a elles-memes.

    min_frames : ignore nos parties de test trop courtes ;
    build      : ne garde que les replays dont le GameConfig annonce ce build ;
    min_armies : ne garde que les replays qui decrivent au moins N armees (le
                 GameData servi *est* le GameData du replay : un temoin 1v1 ne
                 contient que 2 armees, donc ni base ni unites pour un 2v2).
    """
    dirs = [directory] if directory else REPLAY_DIRS
    for d in dirs:
        files = glob.glob(os.path.join(d, "*.rep"))
        if not files:
            continue
        keep = []
        for p in files:
            try:
                rep = load_replay(p)
            except Exception:
                continue
            if min_frames and len(rep.input_actions) < min_frames:
                continue
            if build is not None:
                gc = rep.game_data.game_config
                if not gc.HasField("version_build") or gc.version_build.build != build:
                    continue
            if min_armies and len(rep.game_data.game_config.armies) < min_armies:
                continue
            if need_cell:
                # Grille de placement (map.cell_data) : absente des replays des
                # anciens builds (31240 et avant) -> le sim plante au 1er pas.
                if not len(rep.game_data.game_config.map.cell_data):
                    continue
            keep.append(p)
        if keep:
            return max(keep, key=os.path.getmtime)
    return None


def gz(msg):
    """gzip(protobuf) : exactement ce que le client attend dans les champs
    *_encoded (il fait MemoryStream + GZipStream + MergeFrom)."""
    return gzip.compress(msg.SerializeToString())


def build_game_data(template, mode=None, army_overrides=None, is_custom=None,
                    client_build=None, api_major=None, map_key=None,
                    rng_seed=None):
    """Construit le GameData a servir, a partir d'un GameData temoin (replay).

    - template        : game_pb.GameData decode d'un replay
    - army_overrides  : DynamicGameConfig recu du client (CreateGameRequest)
    - mode/is_custom  : a forcer dans la config
    - client_build / api_major : versions a annoncer (le client verifie)
    - map_key         : (guid, display_name) pour forcer une carte
    """
    gd = mk("game_pb.GameData")
    gd.CopyFrom(template)
    gc = gd.game_config

    # les armees (decks, joueurs, alliance) viennent du client : c'est lui qui
    # sait qui joue quoi. Le reste (entites, carte, equilibrage) vient du temoin.
    if army_overrides is not None and len(army_overrides.army_config_overrides):
        del gc.armies[:]
        for dac in army_overrides.army_config_overrides:
            gc.armies.add().CopyFrom(dac.army_config_overrides)

    if mode is not None:
        gc.game_mode = mode
    if is_custom is not None:
        gc.is_custom_game = is_custom
    if client_build:
        gc.version_build.build = str(client_build)
    if api_major:
        gc.version_config.major = api_major
    if map_key is not None:
        gc.map.asset_runtime_key = map_key[0]
        gc.map.display_name = map_key[1]
    if rng_seed:
        gc.rng_seed_value = rng_seed
    return gd


# --------------------------------------------------------------- config client
# Le client serialise DEUX fois sa GameConfig par session (hooked ToByteArray) :
#   1. avant le login  -> la config "lobby" : entites/capacites/modifiers, SANS
#      carte ni armees ; c'est sur ELLE qu'il calcule lobby_game_data_hash ;
#   2. au chargement de la partie -> la config enrichie (carte + armees).
# Ces dumps sont ecrits par le traceur Frida dans frontemu\client_game_config_*.pb.

CLIENT_CFG_GLOB = "client_game_config_*.pb"


def client_config_files(directory=None):
    """Dumps de la config locale du client (produits par frida_hooks.js)."""
    return sorted(glob.glob(os.path.join(directory or HERE, CLIENT_CFG_GLOB)))


def parse_client_config(path):
    raw = open(path, "rb").read()
    gc = mk("game_pb.GameConfig")
    gc.ParseFromString(raw)
    return gc, hashlib.md5(raw).hexdigest()


def pick_client_config(want_hash=None, directory=None):
    """Choisit, parmi les dumps, la config LOCALE du client (build courant).

    Ordre de preference :
      1. md5(octets) == lobby_game_data_hash annonce par le client -> preuve ;
      2. un dump SANS carte (la config lobby, serialisee avant le login) ;
      3. celui qui a le plus d'entites.
    """
    best = None
    for p in client_config_files(directory):
        try:
            gc, h = parse_client_config(p)
        except Exception:
            continue
        if want_hash and h == want_hash:
            return p, gc, h
        key = (0 if not gc.HasField("map") else 1, -len(gc.entities))
        if best is None or key < best[3]:
            best = (p, gc, h, key)
    return best[:3] if best else None


def merge_client_config(template_gd, client_gc):
    """Remet le CONTENU de la GameConfig sur celui du client (build courant).

    Indispensable : le client 37822 ne connait pas toutes les unites des replays
    30807/31240. Consequences observees sans ca :
      - "unit type id 28 not found - perhaps mainline server has a new version?
         Elements of UnitPlacementRules and CreateUnitAbilityVisual are undefined" ;
      - 64/64 entites de la config du client portent
        use_grid_locked_placement_rules, contre 0/61 dans le replay -> la grille
        de placement n'est jamais construite -> ligne nulle lue au premier pas
        (access-violation simulation.dll+0x9a203).

    Du temoin on ne garde que ce que le client ne fournit pas : la carte, le
    profil de DLL, et les armees s'il n'en a pas.
    """
    gd = mk("game_pb.GameData")
    gd.CopyFrom(template_gd)
    gc = gd.game_config

    saved = {}
    for name in ("map", "dll_profile"):
        if gc.HasField(name):
            f = gc.DESCRIPTOR.fields_by_name[name]
            m = message_factory.GetMessageClass(f.message_type)()
            m.CopyFrom(gc.__getattribute__(name))
            saved[name] = m
    saved_armies = list(gc.armies)

    gc.CopyFrom(client_gc)

    for name, m in saved.items():
        if not gc.HasField(name):
            gc.__getattribute__(name).CopyFrom(m)
    if not len(gc.armies) and saved_armies:
        for a in saved_armies:
            gc.armies.add().CopyFrom(a)
    return gd


def summary(rep):
    gd = rep.game_data
    gc = gd.game_config
    return ("GameConfig: %d entites, %d armees, %d capacites, carte=%r, "
            "build=%s api=%s ; initial_actions=%d ; frames=%d"
            % (len(gc.entities), len(gc.armies), len(gc.abilities),
               gc.map.display_name,
               gc.version_build.build if gc.HasField("version_build") else "?",
               gc.version_config.major if gc.HasField("version_config") else "?",
               len(gd.initial_actions), len(rep.input_actions)))


def main():
    ap = argparse.ArgumentParser(description="decodeur de replays Battle Aces")
    ap.add_argument("fichier", nargs="?", default=None)
    ap.add_argument("--dump", default=None, help="ecrit le Replay en JSON texte")
    a = ap.parse_args()

    path = a.fichier or newest_replay()
    if not path or not os.path.exists(path):
        print("aucun replay trouve"); return 1
    rep = load_replay(path)
    print("fichier : %s (%d octets)" % (os.path.basename(path), os.path.getsize(path)))
    print(summary(rep))
    if a.dump:
        from google.protobuf import json_format
        open(a.dump, "w", encoding="utf-8").write(json_format.MessageToJson(rep))
        print("ecrit   : %s" % a.dump)
    return 0


if __name__ == "__main__":
    sys.exit(main())
