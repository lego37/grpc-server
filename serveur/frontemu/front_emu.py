#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
FrontEmu - serveur front "maison" pour Battle Aces (Beta).

Implemente les services gRPC reels du jeu, dont le schema a ete reconstruit
directement depuis le binaire (descripteurs protobuf embarques) :

    front_pb.FrontService/FrontConnection               (bidi streaming)
    discovery_pb.DiscoveryService/DiscoveryConnection   (bidi streaming)

Tout message recu est logue en texte lisible, toute reponse produite aussi.
Ce n'est donc pas seulement un serveur : c'est un TRACEUR de protocole qui
permet de voir exactement la conversation client <-> front.

Usage :
    python front_emu.py --port 10148
    python front_emu.py --port 10148 --game-address 192.168.1.42 --game-port 10148
"""
import argparse
import gzip
import json
import logging
import math
import os
import queue
import sys
import threading
import time
import traceback

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, "gen"))

import grpc
import tap as tap_mod
from google.protobuf import descriptor_pool, json_format, message_factory, text_format

import common_pb_pb2          # noqa: F401  (enregistre les descripteurs)
import common_data_pb_pb2     # noqa: F401
import common_game_pb_pb2     # noqa: F401
import common_matchmaking_pb_pb2  # noqa: F401
import common_errors_pb_pb2   # noqa: F401
import game_messages_pb_pb2   # noqa: F401
import game_pb_pb2            # noqa: F401
import front_pb_pb2           # noqa: F401
import front_matchmaking_pb_pb2   # noqa: F401
import front_party_pb_pb2     # noqa: F401
import front_debug_pb_pb2     # noqa: F401
import discovery_server_pb_pb2    # noqa: F401
import front_pb_pb2_grpc as front_grpc
import discovery_server_pb_pb2_grpc as disc_grpc
import game_pb_pb2_grpc as game_grpc
import replay_dec
import backend_services
import reward_service

POOL = descriptor_pool.Default()
CFG = None
LOG_FILE = os.path.join(HERE, "front_emu.log")

# Modes "tutoriel" : le sim ne joue son script de didacticiel (descente de la
# base, vagues scriptees, objectifs) que si le GlobalConfig servi dit
# is_ftue_mode / show_dynamic_tutorial (cf. common_pb.GameMode).
FTUE_MODES = (3,      # MODE_FTUE
              100)    # MODE_TEMP_FTUE_TUTORIAL2

# Profil IA par mode et par difficulte. Releve dans l'asset AIProfileTable du
# client (analysis/ai_profiles.json, 63 profils) :
#   1  = "Reserved ID for other native non data driven AI" : AIConfig et
#        AIFuzzyTuning NULS -> le client logue "AI profile 1 does not have ai
#        tuning assigned" + "AI profile for army 1 does not exist" et l'IA
#        reste inerte (c'etait notre valeur par defaut).
#   8  = "Unused Slot (deleted alpha ai)" : idem.
#   3/4/5/9 = bots "Losing" (ils jouent mal expres) et 7/10/11/57/61 = bots du
#        didacticiel : a ne pas utiliser pour une vraie partie.
AI_PROFILS = {
    1: {"easy": 2,  "normal": 6,  "hard": 64},   # 1v1 : Easy/Normal Bot I, Timing Attack
    2: {"easy": 46, "normal": 48, "hard": 50},   # 2v2 : 2v2 Level 1 / 3 / 5
    4: {"easy": 17, "normal": 18, "hard": 19},   # 1vAI (Proving Grounds)
    5: {"easy": 14, "normal": 15, "hard": 16},   # 2vAI (coop)
}
AI_PROFILES_PAR_MODE = {m: d["normal"] for m, d in AI_PROFILS.items()}

# Profils presents dans la table mais SANS AIConfig ni AIFuzzyTuning : l'IA
# n'a alors aucune regle (elle reste immobile). Releves dans ai_profiles.json.
AI_PROFILES_MUETS = (1, 8)

# Profil des didacticiels : l'IA NATIVE (aiprogram.dll, pilotee par le script
# de mission), sans AIConfig. C'est le seul profil qui sait jouer les tutos.
# Le profil 5 declare par FTUEGame_II.asset (tuto 2) est un bot data-driven :
# il dereference une entite morte (SimException 0x3ff8) et cesse ensuite
# d'emettre des inputs. Mesure du 24/10 : tutos 1 et 2 termines en profil 1
# (tutorial_01_complete 18:01:56, tutorial_02_complete 18:11:21).
AI_PROFILE_FTUE = 1

# Didacticiels : les vagues scriptees apparaissent a Team_0_Choke. Ce point est
# a 11.55 unites du centre du cercle jaune des objectifs de choke
# (MyChoke_AttackTarget, rayon 10) : un attack-move au centre s'arrete 1.55
# unite hors du rayon d'aggro (minEntityAgroRange = 10), la vague ne vient
# jamais au contact et l'objectif de kills boucle en DependencyFailed.
# Correctif OPTIONNEL (--ftue-wave-fix) : on replace les create_entity de la
# vague a 5 unites du centre (tuto 1) ou 9.5 (tuto 2, l'armee du joueur occupe
# le centre), en direction du choke : la vague est dans le cercle, l'attaque du
# centre l'engage, et son origine de retour (idleTimeBeforeReturningToOrigin =
# 2 s) reste dans le cercle. Le tuto 1 cree 15 Wasps (type 2) ; le tuto 2 cree
# 5 Crabs (type 75) et 5 Ballistas (type 76). Desactive par defaut : sur un
# client retail correctement scripte, le deplacement n'est pas necessaire.
FIXED_POINT = 1 << 32
FTUE_WAVE_TARGET = (70.10, 44.00)       # centre du cercle (rayon 10)
FTUE_WAVE_SPAWN = (74.55, 54.66)        # Team_0_Choke
FTUE_WAVE_INSIDE = {3: 5.0, 100: 9.5}
FTUE_WAVE_TYPES = {3: (2,), 100: (75, 76)}   # mode -> types de la vague


def ai_profile_for(cfg, mode):
    """Profil IA a servir pour ce mode.

    `--ai-profile N` force une valeur ; sinon on prend la difficulte demandee
    (--ai-difficulty easy|normal|hard, defaut normal : 17/18/19 sont les seuls
    vrais bots 1vAI, 17 = "Easy" etait effectivement tres passif)."""
    if cfg.ai_profile:
        return cfg.ai_profile
    par_diff = AI_PROFILS.get(mode)
    if not par_diff:
        return AI_PROFILS[1]["normal"]
    return par_diff.get(getattr(cfg, "ai_difficulty", None) or "normal",
                        par_diff["normal"])


def mk(full_name):
    """cree une instance de message par son nom qualifie (robuste aux modules)"""
    return message_factory.GetMessageClass(POOL.FindMessageTypeByName(full_name))()


def log(*parts):
    line = " ".join(str(p) for p in parts)
    out = "[%s] %s" % (time.strftime("%H:%M:%S"), line)
    print(out, flush=True)
    try:
        with open(LOG_FILE, "a", encoding="utf-8") as f:
            f.write(out + "\n")
    except OSError:
        pass


def desc(msg):
    return text_format.MessageToString(msg, as_one_line=True)


def desc_cut(msg, n=420):
    """comme desc() mais tronque : les messages de partie peuvent etre enormes
    (connect_request embarque la config client) et le journal devient illisible."""
    t = desc(msg)
    return t if len(t) <= n else t[:n] + " …[%d octets]" % len(t)


def install_error_logging():
    """fait atterrir dans le journal TOUTES les exceptions : non gerees, dans un
    thread, et celles que gRPC imprime directement sur stderr."""
    def hook(exc_type, exc, tb):
        log("!!! EXCEPTION NON GEREE :\n" +
            "".join(traceback.format_exception(exc_type, exc, tb)))
    sys.excepthook = hook
    try:
        def thook(a):
            log("!!! EXCEPTION DANS LE THREAD %s :\n%s" %
                (getattr(a.thread, "name", "?"),
                 "".join(traceback.format_exception(a.exc_type, a.exc_value,
                                                    a.exc_traceback))))
        threading.excepthook = thook
    except AttributeError:
        pass
    logging.basicConfig(level=logging.WARNING,
                        format="[%(asctime)s] %(name)s: %(message)s",
                        datefmt="%H:%M:%S",
                        handlers=[logging.FileHandler(LOG_FILE, encoding="utf-8")])


class Cfg:
    def __init__(self):
        self.port = 10148
        self.env_name = "local-namespace-none"
        self.player_name = "LANPlayer"
        self.game_address = "127.0.0.1"
        self.game_port = 10148
        self.steam_id = 76561197960267366
        # version d'API de jeu annoncee par le client (client_config.game_api_version) ;
        # elle est renvoyee telle quelle dans get_game_versions_response.
        self.game_api_major = 32
        # version (build) du client : recopiee dans le GameConfig pour que le
        # client ne se croie pas en desaccord avec le serveur de partie.
        self.client_build = "37822"
        # --- partie -------------------------------------------------------
        # Le client n'envoie PAS de GameData : c'est le serveur qui fournit
        # toute la configuration de jeu (entites, carte, actions initiales).
        # On la tire d'un replay local, qui EST un GameData complet.
        self.replay_path = None          # None -> le plus recent de AutoSaveReplays
        self.game_data_template = None   # game_pb.GameData temoin
        # Replay effectivement choisi comme temoin (--replay, ou selection
        # automatique par mode : un temoin 1v1 n'a que 2 armees, il n'a donc ni
        # base ni unites pour un 2v2).
        self.template_path = None
        self.template_cache = {}         # nb d'armees requises -> (chemin, GameData)
        self.game_data = None            # game_pb.GameData servi
        self.game_data_gz = None         # gzip(protobuf) pour JoinedGame
        self.fps = 20                    # cadence de simulation (replays : 20 fps)
        # Delai entre le dernier ready_to_play et game_started (ms). Le client
        # precharge ses prefabs d'unites APRES avoir annonce "pret"
        # ("Unit prefab finished loading. prewarming events <unite>" dans
        # Player.log). A froid (1re partie apres le lancement) ce prechargement
        # n'est pas fini quand le sim demarre : animations/atterrissage de base
        # ne se jouent pas. Retarder game_started laisse le temps au prechargement.
        self.start_delay_ms = 0
        # Fenetre de grace accordee a l'hote IA avant la frame 0 (ms). L'hote
        # IA est un participant a part entiere, mais il peut fermer sa
        # connexion pendant que le joueur charge la carte (24/10 : parti a
        # 04:42:09, joueur pret a 04:42:23). Sans cette soupape le serveur
        # attend un participant disparu et le client reste bloque sur l'ecran
        # de chargement. 0 = attendre indefiniment (ancien comportement).
        self.ai_grace_ms = 20000
        # None = automatique : on assigne l'armee IA au client des que le GameData
        # servi contient une armee avec ai_profile_id (cas du tutoriel : "Robot
        # d'entrainement", profil 1). --ai / --no-ai forcent le comportement.
        self.ai_assign = None
        # Valeur forcee par --ai / --no-ai (None = automatique). Elle est
        # reappliquee a CHAQUE partie : ai_assign est un etat par partie, pas un
        # reglage de session. Le cacher laissait False apres un tuto sans armee
        # IA, et les parties suivantes ne recevaient plus
        # ai_assignment_notification -> 20 s de grace pour rien puis demarrage
        # sans hote IA (1v1 du 24/10 06:07 et 06:09).
        self.ai_assign_force = None
        # Profil IA a servir pour les armees IA du GameData. None = celui que le
        # client demande dans create_game_request (tutoriel : 1, TUTO2 : 5).
        # --ai-profile N le remplace (utile si le profil demande n'existe pas
        # dans les tables du client).
        self.ai_profile = None
        # Type de recompense des paliers de progression servis (voir
        # reward_feature) : en hors-Steam, seul FEATURE_UNLOCK s'affiche.
        self.bp_feature = 5              # FEATURE_UNLOCK_BIT_RBP_ACCOUNT
        self.pg_feature = 0              # FEATURE_UNLOCK_BIT_PROVING_GROUNDS_COMPLETE
        # Drapeaux FTUE du GlobalConfig servi. None = automatique : actives
        # pour les modes FTUE_MODES (cf. FTUE_MODES).
        self.ftue_flags = None
        # Correctif optionnel des vagues scriptees des didacticiels : replace
        # les create_entity de la vague a Team_0_Choke dans le cercle de
        # l'objectif (cf. FTUE_WAVE_TARGET). Desactive par defaut ; le jeu
        # retail n'en a pas besoin. --ftue-wave-fix l'active.
        self.ftue_wave_fix = False
        # Source des valeurs de GlobalConfig pour les modes FTUE (3 et 100) :
        #   "playable" = valeurs d'une partie retail jouable (defaut) :
        #                400/400 ressources, 600 s (10:00)
        #   "asset"    = valeurs LITTERALES des assets FTUEGame/FTUEGame_II
        #                (3600 s, didacticiel 1 a 0/0)
        #   "template" = GlobalConfig du replay temoin (ancien comportement)
        self.ftue_data = "playable"
        # common_data_pb.AccountData.feature_flags : bitmask des deblocages du
        # compte (common_pb.FeatureUnlockBit). Le client le lit APRES le login
        # ("[Account] - Checking to see if completed Tutorial: <bool>"). Les
        # tutoriels sont les bits 0..3 (= 15) : les mettre termine le FTUE.
        self.feature_flags = 0
        # Le didacticiel avance AUSSI par statistiques de compte (voir
        # fill_global_stats) : --pg-wins N force les stats "Proving Grounds"
        # (victoires du didacticiel) a N, ce qui le declare termine.
        self.pg_wins = 0
        # Nombre de niveaux "Proving Grounds" servis.
        #   -1 (defaut) = piste REELLE des assets (ProvingGroundsDefinition,
        #                 6 paliers) ; c'est ce qui donne MaxLevelProgress > 0 et
        #                 evite l'ecran PG parasite apres un 1v1.
        #    0          = piste VIDE (opt-in : bug connu 18446744073709551615/0)
        #    N > 0      = piste FABRIQUEE de N niveaux (tests)
        self.pg_items = -1
        # Id d'entitlement mis dans les recompenses Proving Grounds (0 =
        # FEATURE_UNLOCK). Non nul par defaut : c'est ce qui evite le crash du
        # debrief 1v1 (Reward.Items vide, cf. reward_entitlement).
        self.pg_ent_reward = 1
        # Difficulte de l'IA servie : easy|normal|hard -> profil de l'asset
        # AIProfileTable (cf. AI_PROFILS). --ai-profile N reste prioritaire.
        self.ai_difficulty = "normal"
        # Rotation d'unites gratuite (LoginResponse.free_unit_rotation).
        # None = toutes les unites connues (cf. free_unit_list) ; "off" = aucune ;
        # une chaine "1,2,3" = liste explicite.
        self.free_units = None
        # --- contenu de la config de jeu ---------------------------------
        # Le client est en build 37822 ; nos repays temoins peuvent etre d'un
        # autre build et ne pas decrire les memes unites. En mode auto (None) on
        # ne remet le contenu sur la config locale du client que si le replay
        # temoin est d'un build different.
        self.use_client_config = None
        self.lobby_game_data_hash = None  # envoye par le client au login
        self.client_config = None         # game_pb.GameConfig locale du client
        self.client_config_path = None
        # deck du joueur tel qu'il l'annonce au login. Il sert de
        # ProfileData.selected_deck (sinon le client retombe sur le deck minimal)
        # et de deck d'armee en matchmaking (ou il n'annonce aucun deck).
        self.last_deck = None
        # Build du replay temoin et indicateur "temoin d'un autre build"
        # (cf. prepare_game_data / fill_matchmaking_armies).
        self.template_build = ""
        self.template_foreign = False
        # Diagnostic : replay dont on emprunte map.cell_data (grille de placement)
        # quand le temoin vient d'un build qui ne l'embarque pas.
        self.map_cell_from = None
        # --- battle pass / rang (ecran de progression) --------------------
        # Nombre de paliers de la piste servie. 0 = piste vide : le client
        # affiche un niveau mais AUCUN palier.
        self.bp_items = 20
        # Paliers deja franchis (REWARD_STATE_GRANTED). 0 = niveau 1.
        self.bp_level = 0
        # XP par palier : les paliers utilisent la statistique 2
        # (CRITERION_STAT_TOTAL_XP_EARNED).
        self.bp_step = 1000
        # Rang servi (common_pb.MatchmakingRating). Sans lui l'ecran de rang
        # reste vide et le salon se rabat sur un rating nul.
        self.rating = 1500
        # Ligue servie : -1 = deduite de la note (cf. league_for_rating), sinon
        # la valeur forcee par --league. Servir une ligue fixe alors que la note
        # change fait afficher au client un badge qui ne correspond pas au rang
        # (le client prend l'insigne depuis `league`, pas depuis `mmr`).
        self.league = -1
        # Test : ajoute une note a l'IA dans end_of_game_response (cf. entete
        # "Aucun(e)" de l'ecran de resultat).
        self.ai_rating = False
        # mode de la partie de matchmaking en cours (None = aucune) : sert a
        # recomposer les armees si le client renvoie un create_game_request
        # apres la notification de partie trouvee.
        self.match_mode = None
        # XP de saison forcee (None = bp_level * bp_step). Les commandes de
        # debug du client (debug_command_notification) ecrivent ici.
        self.bp_xp = None
        # Cosmetiques equipes, servis dans LoginResponse.cosmetic_loadout :
        # liste de couples (champ de CosmeticLoadout, id CosmeticItemTable),
        # cf. --cosmetic. Vide = loadout par defaut du client.
        self.cosmetics = []
        # Cosmetiques EQUIPES persistes : dict slot -> id par identite Steam,
        # alimente par save_cosmetic_loadout_request et re-servi au login.
        # None = pas encore charge (voir ensure_cosmetic_state).
        self.cosmetic_state = None
        # Cles de cosmetiques injectees dans le deck du joueur local
        # (ArmyConfig.deck.entitlements.cosmetic_asset_keys), cf.
        # --cosmetic-key. C'est la voie qui marche hors-Steam : le sim habille
        # l'armee sans verifier la possession.
        self.cosmetic_keys = []
        # dernier ProfileData complet servi : profile_request le renvoie tel
        # quel. Sans ca le client recharge un profil VIDE (pas de deck, pas de
        # rang, feature_flags=0) et l'UI se remet en etat "compte neuf".
        self.profile = None
        # decks enregistres par le client (save_decks / save_deck / selected)
        self.decks = []


def context_of(msg):
    ctx = mk("common_pb.MessageContext")
    if msg is not None and msg.HasField("message_context"):
        ctx.CopyFrom(msg.message_context)
    return ctx


# --- ligue servie -----------------------------------------------------------
# `common_pb.MatchmakingLeague` : None 0, Iron 1, Bronze 2, Silver 3, Gold 4,
# Platinum 5, Emerald 6, Diamond 7, Legend 8.
#
# Le client dessine l'insigne de rang depuis `MatchmakingRating.league` (pas
# depuis `mmr`) : servir une ligue fixe alors que la note evolue fait afficher
# un badge qui ne correspond pas au rang, et fige ce comportement dans les
# captures de reference. On deduit donc la ligue de la note.
#
# Les bornes retail ne sont pas dans les assets extraits (le ladder est calcule
# cote serveur de jeu) : ce sont des valeurs de reconstruction, a ajuster ici.
# `--league N` force une valeur pour les tests.
LEAGUE_RATING_MIN = (
    (1, 0),      # IRON
    (2, 1500),   # BRONZE
    (3, 1700),   # SILVER
    (4, 1900),   # GOLD
    (5, 2100),   # PLATINUM
    (6, 2300),   # EMERALD
    (7, 2500),   # DIAMOND
    (8, 2700),   # LEGEND
)
LEAGUE_NAMES = ("None", "Iron", "Bronze", "Silver", "Gold", "Platinum",
                "Emerald", "Diamond", "Legend")


def league_for_rating(rating):
    """Ligue correspondant a une note externe (reconstruction, cf. ci-dessus)."""
    league = 1
    for value, minimum in LEAGUE_RATING_MIN:
        if rating >= minimum:
            league = value
    return league


def served_league(cfg):
    """Ligue servie : forcee par --league, sinon deduite de la note."""
    if cfg.league is not None and cfg.league >= 0:
        return cfg.league
    return league_for_rating(cfg.rating)


def league_name(league):
    if 0 <= league < len(LEAGUE_NAMES):
        return LEAGUE_NAMES[league]
    return str(league)


# messages enormes dont on ne veut PAS remplir recursivement les sous-champs
NO_RECURSE = {
    "game_pb.GameConfig",
    "game_pb.DynamicGameConfig",
    "common_pb.ClientConfig",
    "front_pb.DebugCommandNotification",
}


def deep_fill(msg, depth=2):
    """Rend non-null tous les champs 'message' singuliers (le code C# du client
    dereference ces champs et leve NullReferenceException s'ils sont absents).

    Reproduit le comportement d'un serveur reel, qui envoie toujours ces
    sous-messages (au moins vides)."""
    n = 0
    for f in msg.DESCRIPTOR.fields:
        if f.is_repeated or f.message_type is None:
            continue
        sub = getattr(msg, f.name)
        sub.SetInParent()
        n += 1
        if depth > 0 and f.message_type.full_name not in NO_RECURSE:
            n += deep_fill(sub, depth - 1)
    return n


def reward_feature(r, bit):
    """Transforme un common_pb.Reward en DEBLOCAGE DE FONCTIONNALITE.

    Pourquoi (mesure) : quand on ouvre un ecran de progression, le client
    construit le visuel de chaque palier dans
    ProgressionRewardItemVM.RefreshViewModel (0x183D2E490) :

        UIRewardType SingleEntitlement <- EntitlementModel(RewardItemEntitlement[])

    et EntitlementModel..ctor (0x183B6CE60) fait `rewards[0]` SANS tester la
    longueur -> IndexOutOfRangeException si la liste est vide, et
    EntitlementVM.RefreshViewModel (0x183B6DA70) leve une
    NullReferenceException si l'entitlement n'existe pas dans
    SteamInventory.EntitlementCache (table construite depuis les itemdefs
    Steam : vide ici, cf. "Failed to Get Authentication ticket from Steam").

    Conclusion : en hors-Steam, AUCUNE recompense de type ENTITLEMENT(0) ne
    peut s'afficher. Le type FEATURE_UNLOCK(1) construit a la place un
    UIGameFeatureUnlockModel (enum FeatureUnlockBit uniquement, aucune donnee
    Steam) : l'ecran s'ouvre normalement.

    Un palier sans recompense plante aussi (Reward == null ->
    Uncapped.Reward.FromProto dereference sans test), donc il en faut une.
    """
    r.reward_type = 1                       # CommonPb.RewardType.FeatureUnlock
    for other in ("entitlement", "stats"):
        if r.HasField(other):
            r.ClearField(other)             # oneof : un seul reward_item
    r.feature_unlock.list.add().feature = bit
    return r


def reward_entitlement(r, ent_id):
    """Transforme un common_pb.Reward en RECOMPENSE D'ENTITLEMENT.

    Pourquoi (crash du debrief 1v1) : ProvingGroundsMatchResultVM.UpdateDisplay
    lit `Reward.Items[0]` sans tester la longueur :

        0x183C722C2  cmp [Items+0x18], 0
        0x183C722C6  jbe 0x183C72547        -> IndexOutOfRangeException

    `Reward.get_Items` (0x18070F380) renvoie le tableau des
    `RewardItemEntitlement` : il est VIDE pour une recompense FEATURE_UNLOCK,
    d'ou le plantage quand on clique sur "CONTINUER" (le didacticiel Proving
    Grounds sert justement ses recompenses sur cet ecran). Une recompense
    ENTITLEMENT avec UN element evite l'exception. L'id n'a pas besoin d'exister
    cote client : si l'entitlement est introuvable, le code part sur une branche
    de repli (0x183C7237F -> 0x183C724F0) sans planter.
    """
    r.reward_type = 0                       # CommonPb.RewardType.Entitlement
    for other in ("feature_unlock", "stats"):
        if r.HasField(other):
            r.ClearField(other)             # oneof : un seul reward_item
    r.entitlement.list.add().id = ent_id
    return r


# --------------------------------------------------------------------------
# Proving Grounds : piste REELLE des assets (ProvingGroundsDefinition)
# --------------------------------------------------------------------------
_PG_REAL = None


def load_pg_real():
    """Charge `_provinggrounds_real.json` (6 paliers extraits des assets)."""
    global _PG_REAL
    if _PG_REAL is None:
        path = os.path.normpath(os.path.join(
            os.path.dirname(os.path.abspath(__file__)), "..", "analysis",
            "_provinggrounds_real.json"))
        try:
            with open(path, encoding="utf-8") as f:
                _PG_REAL = json.load(f)
        except (OSError, ValueError):
            _PG_REAL = {}
    return _PG_REAL


def _pg_fill_real(pg, cfg):
    """Remplit les paliers REELS (`ProvingGroundsDefinition`) ; retourne le
    nombre ajoute.

    Pourquoi c'est indispensable (mesure) : `ProvingGroundsRuntime.
    ShowProvingGroundsPostGameUI` (0x183DD5260) compare les victoires PG a
    `MaxLevelProgress` (+0x20) :

        si victoires > MaxLevelProgress                  -> true
        si justWonMatch et victoires == MaxLevelProgress -> true

    Avec une piste VIDE, `MaxLevelProgress = 0` : `0 == 0` -> l'ecran
    "Proving Grounds" s'affiche apres N'IMPORTE QUELLE partie, et
    `ProvingGroundsMatchResultVM` calcule `count-1 = -1` ->
    "18446744073709551615/0 victoire(s)". La piste reelle (seuils 1..5,
    max = 5) rend la comparaison fausse tant que le joueur n'a pas 5
    victoires classees.
    """
    real = load_pg_real()
    items = real.get("items") or []
    if not items:
        return 0
    wins = int(getattr(cfg, "pg_wins", 0) or 0)
    for d in items:
        it = pg.progression_config.items.add()
        deep_fill(it, 2)
        it.id = d["id"]
        if int(d.get("reward_type", 0)) == 1:
            reward_feature(it.reward, int(d.get("feature", 0)))
        else:
            reward_entitlement(it.reward, int(d.get("entitlement") or 0))
        it.criteria.operator = 0
        cr = it.criteria.criteria.add()
        cr.stat.stat_type = int(d.get("stat_type", 0))
        cr.operator = 0
        cr.value = int(d["required_progress"])
        st = pg.progression_state.items.add()
        deep_fill(st, 2)
        st.id = d["id"]
        st.granted_reward.CopyFrom(it.reward)
        st.state = 2 if int(d["required_progress"]) <= wins else 0
    return len(items)


# --------------------------------------------------------------------------
# Daily login : piste REELLE des assets (DailyLoginRewardTrackDefinition)
# --------------------------------------------------------------------------
_DL_REAL = None


def load_dailylogin_real():
    """Charge `_dailylogin_real.json` (7 jours extraits des assets)."""
    global _DL_REAL
    if _DL_REAL is None:
        path = os.path.normpath(os.path.join(
            os.path.dirname(os.path.abspath(__file__)), "..", "analysis",
            "_dailylogin_real.json"))
        try:
            with open(path, encoding="utf-8") as f:
                _DL_REAL = json.load(f)
        except (OSError, ValueError):
            _DL_REAL = {}
    return _DL_REAL


def _dailylogin_fill_state(state):
    """Remplit un `common_pb.DailyLoginRewardTrackState` :

        key.track_id = 1                       (table DailyLoginRewardTrackTable)
        items[]      = 7 jours reels, state NONE, granted_reward = entitlement

    Le `track_id` etait laisse a 0 alors que la config servie porte `id = 1` :
    `DailyLoginRewardTrackRuntime.FromProto` (0x183D2C200) associe l'etat a la
    config par cette cle. Les 7 recompenses viennent de l'asset (236, 209, 50,
    246, 156, 196, 202). Le GRANT quotidien reste serveur (aucun message de
    claim cote client) : on sert l'etat NONE, pas de recompense accordee.
    """
    real = load_dailylogin_real()
    track_id = int(real.get("track_id") or 1)
    state.key.track_id = track_id
    items = real.get("items") or []
    for d in items:
        it = state.items.add()
        deep_fill(it, 2)
        it.id = int(d["id"])
        reward_entitlement(it.granted_reward, int(d.get("entitlement") or 0))
        it.state = 0                       # REWARD_STATE_NONE (non accorde)
    return len(items)


# Cles de l'asset UnitTable du client (analysis/UnitTable.asset.raw : 64
# entrees, 1 Gunbot, 2 Wasp, 3 HQ, 4 MissileBot, 5 Worker, 6 Bomber, ...).
UNIT_TABLE_KEYS = list(range(1, 65))
# Champs de common_pb.CosmeticLoadout que --cosmetic accepte.
COSMETIC_SLOTS = ("fatality", "army_color", "hq_skin", "expansion_skin",
                  "worker_skin", "portrait", "banner",
                  "emote_1", "emote_2", "emote_3", "emote_4", "spray")


def load_cosmetic_types():
    """id -> type de cosmetique, lu dans analysis/cosmetic_ids.tsv.

    Types (asset CosmeticItemTable du client) :
        42 = ArmyColor      74 = CoreSkin (skin de QG)   75/76 = announcers
        77 = ProfileBanner  78 = Emote (1..4)            79/80/81 = autres
        82 = MenuAnnouncer  83 = ProfileAvatar
    Deux cosmetiques de meme type ne peuvent pas coexister dans un deck.
    """
    path = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                        "..", "analysis", "cosmetic_ids.tsv")
    out = {}
    try:
        with open(path, "r", encoding="utf-8") as f:
            for line in f:
                cols = line.rstrip("\n").split("\t")
                if len(cols) >= 2 and cols[0].strip().isdigit() \
                        and cols[1].strip().isdigit():
                    out[int(cols[0])] = int(cols[1])
    except OSError:
        pass
    return out


COSMETIC_TYPES = load_cosmetic_types()


def apply_cosmetic_keys(cfg, gc, ident):
    """Injecte des cosmetiques dans le deck de l'armee du joueur local.

    Le sim habille chaque armee a partir de
    `ArmyConfig.deck.entitlements[0].cosmetic_asset_keys` : c'est de la que
    viennent le skin de QG (type 74 : 11 par defaut, 12 = "QG Ultra 78"),
    la couleur d'armee (42), le portrait (83), la banniere (77), les emotes
    (78)... AUCUN test de possession Steam n'est fait a cet endroit : un
    cosmetique du battle pass payant peut donc etre porte sans entitlement.

    A l'inverse, `LoginResponse.cosmetic_loadout` sert l'UI (liste des objets
    equipes) et passe par Cosmetics.EquipCosmeticAsset, qui n'accepte que les
    cosmetiques connus du client -> inutilisable hors-Steam.
    """
    if not cfg.cosmetic_keys:
        return
    sid = ident[0] if ident else None
    for a in gc.armies:
        joueurs = list(a.players)
        humain = any(
            p.player_handle_with_name.player_handle.steam_id
            and (sid is None
                 or p.player_handle_with_name.player_handle.steam_id == sid)
            for p in joueurs)
        if not humain:
            continue
        if not a.deck.entitlements:
            a.deck.entitlements.add()
        ent = a.deck.entitlements[0]
        for key in cfg.cosmetic_keys:
            t = COSMETIC_TYPES.get(key)
            if t is not None:
                garde = [k for k in ent.cosmetic_asset_keys
                         if COSMETIC_TYPES.get(k) != t]
                if len(garde) != len(ent.cosmetic_asset_keys):
                    del ent.cosmetic_asset_keys[:]
                    ent.cosmetic_asset_keys.extend(garde)
            if key not in ent.cosmetic_asset_keys:
                ent.cosmetic_asset_keys.append(key)
        log("    cosmetiques armee %d (%s) : %s"
            % (a.army_id,
               ", ".join(p.player_handle_with_name.player_name
                         for p in joueurs) or "?",
               list(ent.cosmetic_asset_keys)))


def parse_cosmetic_args(items):
    """Traduit ['hq_skin=11', 'army_color=3'] en [('hq_skin', 11), ...]."""
    out = []
    for raw in items or []:
        if "=" not in raw:
            raise SystemExit("--cosmetic : format attendu SLOT=ID (%r)" % raw)
        slot, val = raw.split("=", 1)
        slot = slot.strip().lower()
        if slot not in COSMETIC_SLOTS:
            raise SystemExit("--cosmetic : slot inconnu %r (valeurs : %s)"
                             % (slot, ", ".join(COSMETIC_SLOTS)))
        out.append((slot, int(val, 0)))
    return out


# --------------------------------------------------------------------------
# Persistance du loadout cosmetique (save_cosmetic_loadout_request)
# --------------------------------------------------------------------------
# Le client envoie `save_cosmetic_loadout_request` a CHAQUE changement d'un seul
# slot (mesure : `save_cosmetic_loadout_request { cosmetic_loadout { emote_3 {
# id: 134 } } }`). Le vrai service data/account conserve ce loadout et le renvoie
# au login (`LoginResponse.cosmetic_loadout` / `ProfileData.cosmetic_loadout`).
# Sans ce stockage, la selection se reinitialise a chaque demarrage : c'est
# exactement le defaut de depart.
#
# On persiste cote serveur dans `cosmetic_loadout.json`, par identite Steam :
#     { "76561198090297144": { "hq_skin": 11, "emote_3": 134 } }
COSMETIC_STATE_FILE = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "cosmetic_loadout.json")


def load_cosmetic_state():
    """Lit cosmetic_loadout.json ; dict vide si absent/illisible."""
    try:
        with open(COSMETIC_STATE_FILE, encoding="utf-8") as f:
            data = json.load(f)
        if isinstance(data, dict):
            return data
    except (OSError, ValueError):
        pass
    return {}


def save_cosmetic_state(state):
    """Ecrit cosmetic_loadout.json (UTF-8 sans BOM, fin de ligne LF)."""
    try:
        with open(COSMETIC_STATE_FILE, "w", encoding="utf-8",
                  newline="\n") as f:
            json.dump(state, f, indent=1, ensure_ascii=False, sort_keys=True)
            f.write("\n")
    except OSError as exc:
        log("!! cosmetic_loadout.json non ecrit : %s" % exc)


def ensure_cosmetic_state(cfg):
    """Charge le loadout persiste une seule fois, puis le retourne."""
    state = getattr(cfg, "cosmetic_state", None)
    if state is None:
        state = load_cosmetic_state()
        cfg.cosmetic_state = state
    return state


def cosmetic_state_for(cfg, ident):
    """Dict slot -> id du joueur `ident` (cree si absent)."""
    state = ensure_cosmetic_state(cfg)
    key = str(ident[0]) if ident and ident[0] else "default"
    entry = state.get(key)
    if not isinstance(entry, dict):
        entry = {}
        state[key] = entry
    return entry


def free_unit_ids(cfg):
    """Ids a servir dans LoginResponse.free_unit_rotation.unit_list.

    Pourquoi c'est le seul levier hors-Steam : le deblocage d'une unite passe
    par AccountService.GetUnitUnlockedFlags (0x183E2E320) :

        flag 4  (bit 2) = Owned            <- SteamInventory.IsOwned(UnitDefinition+0x140)
        flag 8  (bit 3) = FreeRotation     <- IsUnitInFreeRotation(unitType)
        flag 16 (bit 4) = deblocage global <- feature_flags & 0x10

    et IsUnitUnlocked (0x183E2E300) = `flags > 0`. Les bits viennent d'etre
    verifies par desassemblage : 0x183E2E4E4 `or esi,4` (IsOwned), 0x183E2E513
    `or esi,8` (IsUnitInFreeRotation), 0x183E2E536 `or eax,0x10` (flag global).

    Deux espaces d'ids coexistent cote client :
      - IntKey<UnitType> = cles de l'asset UnitTable (1..64), teste par
        IsUnitInFreeRotation ;
      - les ids echangees dans les decks du protocole (75, 74, 76, 73 dans le
        deck annonce par le client), qui ne sont PAS ces cles.
    On sert l'union des deux, SAUF les unites vendues (PURCHASABLE_UNIT_TYPES) :
    sinon la rotation les rendrait "unlocked" et le dialogue d'achat
    (PurchaseUnitVM) ne s'ouvrirait jamais.
    """
    if cfg.free_units == "off":
        return []
    if isinstance(cfg.free_units, str) and cfg.free_units not in ("all", ""):
        return [int(x) for x in cfg.free_units.replace(" ", "").split(",") if x]
    ids = list(UNIT_TABLE_KEYS)
    seen = set(ids)
    decks = []
    d = getattr(cfg, "last_deck", None)
    if d is not None:
        decks.append(d)
    decks.extend(getattr(cfg, "decks", None) or [])
    gd = getattr(cfg, "game_data", None)
    if gd is not None:
        try:
            for a in gd.game_config.armies:
                decks.append(a.deck)
        except Exception:
            pass
    for dk in decks:
        for u in dk.units:
            if u not in seen:
                seen.add(u)
                ids.append(u)
    return [u for u in ids if u not in PURCHASABLE_UNIT_TYPES]


# UnitTypes VENDUS dans l'editeur de deck (reconstruction LOT-32) : ils ne sont
# pas dans la rotation gratuite, donc `IsUnitUnlocked` = faux et le clic de slot
# ouvre `PurchaseUnitVM`. Doit rester aligne sur `PURCHASABLE_UNITS` de
# `serveur/analysis/_steam_inventory_gen.py` (entitlement -> UnitType) :
#   78 Gunbot->1, 84 Shocker->41, 87 Artillery->49, 114 MissileBot->6,
#   118 Wasp->2.
PURCHASABLE_UNIT_TYPES = (1, 2, 6, 41, 49)


_BP_REAL = None


def load_bp_real():
    """Charge `_battlepass_real.json` (paliers reels extraits des assets)."""
    global _BP_REAL
    if _BP_REAL is None:
        path = os.path.normpath(os.path.join(
            os.path.dirname(os.path.abspath(__file__)), "..", "analysis",
            "_battlepass_real.json"))
        try:
            with open(path, encoding="utf-8") as f:
                _BP_REAL = json.load(f)
        except (OSError, ValueError):
            _BP_REAL = {}
    return _BP_REAL


def _bp_fill_track(bp, prog_id, season_id, items, xp):
    """Remplit une piste (free/paid) avec des paliers REELS.

    Chaque palier recoit un `ProgressionItemConfig` (reward = entitlement reel,
    criteria = seuil) et un `ProgressionItemState` (state GRANTED si atteint).
    """
    bp.progression_config.id = prog_id
    bp.progression_state.key.season_id = season_id
    bp.progression_state.key.progression_id = prog_id
    src = bp.optional_stat_source
    src.source_type = 1
    src.source_key.season_id = season_id
    src.source_key.progression_id = prog_id
    st = src.stats.add()
    st.stat.stat_type = 2
    st.value = xp
    for d in items:
        it = bp.progression_config.items.add()
        deep_fill(it, 2)
        it.id = d["id"]
        ents = d.get("entitlements") or [0]
        reward_entitlement(it.reward, ents[0])
        it.criteria.operator = 0
        cr = it.criteria.criteria.add()
        cr.stat.stat_type = 2
        cr.operator = 0
        cr.value = d["required_progress"]
        ist = bp.progression_state.items.add()
        deep_fill(ist, 2)
        ist.id = d["id"]
        ist.granted_reward.CopyFrom(it.reward)
        ist.state = 2 if d["required_progress"] <= xp else 0


def fill_battle_pass(cfg, cs, pp):
    """Remplit la piste de battle pass servie au login.

    Si `_battlepass_real.json` est present (extrait de `SeasonOneDefinition` +
    `CBT2{Free,Paid}BattlePassDefinition`), on sert les **paliers reels** :
    reward = entitlement (cosmetique/unit) et seuil d'XP exacts. Les itemdefs
    correspondants sont servis par le proxy, donc `EntitlementCache` les
    connait et l'ecran ne plante pas.

    Sinon (fallback) : paliers fabriques (FeatureUnlock), un tous les
    `--bp-step` XP (ancien comportement).
    """
    real = load_bp_real()
    xp = cfg.bp_xp if getattr(cfg, "bp_xp", None) is not None \
        else cfg.bp_level * cfg.bp_step
    cs.season_id = real.get("season_id", 1)
    # L'asset CBT2 porte `_paidBattlePassEntitlement = 0` (aucun) ; or
    # `BattlePassRuntime.IsSubscribed` = `IsOwned(entitlement)`. En CBT le
    # premium etait gratuit : on pointe un entitlement POSSEDE (3 = War
    # Credits), sinon la piste payante resterait verrouillee.
    ent_id = real.get("paid_entitlement_id") or 3
    cs.battle_pass.battle_pass_entitlement_id = ent_id
    if real.get("free") and real.get("paid"):
        cfg.bp_config = []
        for name, bp, items, prog in (
                ("gratuit", cs.battle_pass.battle_pass_free,
                 real["free"], real.get("free_progression_id", 1)),
                ("payant", cs.battle_pass.battle_pass_paid,
                 real["paid"], real.get("paid_progression_id", 2))):
            _bp_fill_track(bp, prog, cs.season_id, items, xp)
            granted = sum(1 for d in items
                          if d["required_progress"] <= xp)
            log("    battle pass %s (reel, id %d) : %d palier(s), %d accorde(s), "
                "XP %d" % (name, prog, len(items), granted, xp))
            # config pour reward_service (_bp_new_tiers) : seuil + reward
            cfg.bp_config.append((prog, [
                {"id": d["id"], "required_progress": d["required_progress"],
                 "reward": {"reward_type": 0,
                            "entitlement": (d.get("entitlements") or [0])[0]}}
                for d in items]))
    else:
        n, step = cfg.bp_items, cfg.bp_step
        lvl = int(xp // step) if step else 0
        for name, bp in (("gratuit", cs.battle_pass.battle_pass_free),
                         ("payant", cs.battle_pass.battle_pass_paid)):
            paid = name == "payant"
            # La piste payante est decalee d'un demi-palier : le client INTERLEAVE
            # les deux pistes (0x183E25630) puis exige des seuils STRICTEMENT
            # croissants (0x183D317C0).
            offset = step // 2 if paid else 0
            bp.progression_config.id = 1
            bp.progression_state.key.season_id = 1
            bp.progression_state.key.progression_id = 1
            src = bp.optional_stat_source
            src.source_type = 1
            src.source_key.season_id = 1
            src.source_key.progression_id = 1
            st = src.stats.add()
            st.stat.stat_type = 2
            st.value = xp
            for i in range(1, n + 1):
                it = bp.progression_config.items.add()
                deep_fill(it, 2)
                it.id = i
                reward_feature(it.reward, cfg.bp_feature)
                it.criteria.operator = 0
                cr = it.criteria.criteria.add()
                cr.stat.stat_type = 2
                cr.operator = 0
                cr.value = i * step + offset
                ist = bp.progression_state.items.add()
                deep_fill(ist, 2)
                ist.id = i
                ist.granted_reward.CopyFrom(it.reward)
                ist.state = 2 if i <= lvl else 0
            log("    battle pass %s : %d palier(s), niveau %d (%d XP, seuil +%d)"
                % (name, n, lvl, xp, offset))
    # la saison elle-meme porte aussi ses statistiques
    ss = cs.season_stat_source
    ss.source_type = 1
    ss.source_key.season_id = 1
    ss.source_key.progression_id = 1
    st = ss.stats.add()
    st.stat.stat_type = 2
    st.value = xp
    # et PlayerProgression.current_season : c'est ce que le client relit en
    # revenant d'une partie (AccountService.HandleProgressionUpdate).
    pp.current_season.season_id = 1
    for dst, src in ((pp.current_season.battle_pass.battle_pass_free,
                      cs.battle_pass.battle_pass_free),
                     (pp.current_season.battle_pass.battle_pass_paid,
                      cs.battle_pass.battle_pass_paid)):
        dst.key.season_id = 1
        dst.key.progression_id = src.progression_config.id
        dst.source_type = 1
        # idempotent : refresh_profile() repasse par build_login_response, et
        # fill_player_progression() a pu deja copier la piste.
        del dst.items[:]
        for it in src.progression_state.items:
            c = dst.items.add()
            deep_fill(c, 2)                 # granted_reward jamais null
            c.id = it.id
            c.granted_reward.CopyFrom(it.granted_reward)
            c.state = it.state
    return cs


def apply_reward_login(cfg, lr, pd, ident):
    """Applique l'etat `RewardService` (LOT-34) au login : notes persistantes,
    quetes journalieres REELLES (QuestTable), piste de connexion quotidienne."""
    rs = reward_service
    st = rs.state_for(cfg, ident)
    mmr = int(st.get("mmr") or cfg.rating)
    league = league_for_rating(mmr)

    def apply_rating(dst, mode):
        dst.mmr = float(mmr)
        dst.variance = 100.0
        dst.min_mmr = 0.0
        dst.external_rating = mmr
        dst.external_rating_prev = mmr
        dst.updated_external_team_rating = mmr
        dst.game_mode = mode
        dst.league = league
        dst.league_prev = league
        dst.games_played = int(st.get("games_played") or 0)
        dst.games_won = int(st.get("games_won") or 0)
        dst.current_streak = int(st.get("streak") or 0)
        ph = dst.player_handle.player_handle_with_name
        ph.player_handle.steam_id = ident[0] if ident else cfg.steam_id
        ph.player_name = ident[1] if ident else cfg.player_name

    apply_rating(pd.account_data.ratings.rating_1v1, 1)
    apply_rating(pd.account_data.ratings.rating_2v2, 2)
    apply_rating(pd.account_data.ratings.rating_2vAI, 4)

    # XP de saison dans la progression (stat 2 = TOTAL_XP_EARNED) : c'est ce
    # que lit l'ecran de fin / le battle pass.
    xp = int(st.get("season_xp") or 0)
    sc = pd.progression.current_season.stat_source
    sc.source_type = 1                       # PROGRESSION_SOURCE_TYPE_SEASON
    sc.source_key.season_id = 1
    sc.source_key.progression_id = 1
    del sc.stats[:]
    sstat = sc.stats.add()
    sstat.stat.stat_type = 2
    sstat.value = xp

    # Stats de compte (source GLOBALE) : sans elles, `GetStatValue` renvoie 0
    # partout, la piste Proving Grounds (critere stat 0) n'avance pas et
    # `ShowProvingGroundsPostGameUI` peut repondre vrai.
    gsrc = pd.progression.global_stat_source
    gsrc.source_type = 0                     # PROGRESSION_SOURCE_TYPE_GLOBAL
    have = {int(s.stat.stat_type) for s in gsrc.stats}
    for stat_type, value in ((0, int(st.get("games_won") or 0)),
                             (1, int(st.get("games_played") or 0)),
                             (2, xp)):
        if stat_type in have:
            continue
        s = gsrc.stats.add()
        s.stat.stat_type = stat_type
        s.value = value

    quests, _granted = rs.login_quests(cfg, ident)
    del lr.daily_quests[:]
    del pd.progression.daily_quests[:]
    for qrs in quests:
        lr.daily_quests.add().CopyFrom(qrs)
        dq = pd.progression.daily_quests.add()
        deep_fill(dq.quest, 2)          # state ET stat_source presents
        dq.quest.state.CopyFrom(qrs.quest_state)
        if qrs.HasField("optional_stat_source"):
            dq.quest.stat_source.CopyFrom(qrs.optional_stat_source)

    day = rs.login_day(cfg, ident)
    for container in (lr.daily_login_rewards_track
                      .daily_login_reward_track_state,
                      pd.progression.daily_login_reward_track):
        for it in container.items:
            it.state = 2 if int(it.id) <= day else 0

    # quetes hebdomadaires (WeeklyQuestsManagementConfigDefinition)
    wruntime, wprog = rs.login_weekly(cfg, ident)
    del lr.current_season.weekly_quests[:]
    lr.current_season.weekly_quests.add().CopyFrom(wruntime)
    del pd.progression.current_season.weekly_quests[:]
    pd.progression.current_season.weekly_quests.add().CopyFrom(wprog)

    # historique des parties recentes (persiste par le RewardService)
    n_hist = rs.fill_game_history(cfg, ident, pd)
    log("    RewardService : mmr=%d (joue=%d, gagne=%d), XP saison=%d, "
        "%d quete(s) du jour, %d hebdo (semaine %d), login jour %d"
        % (mmr, st.get("games_played", 0), st.get("games_won", 0),
           st.get("season_xp", 0), len(quests), len(wruntime.quests),
           wprog.weekly_id, day))


def build_login_response(cfg, req, ident=None):
    """Construit un LoginResponse complet (aucun champ message laisse a null).

    `ident` = (steam_id, nom) impose par le serveur : c'est ce qui permet de
    donner une identite DISTINCTE aux deux clients d'une partie LAN (voir
    identity_for). Le client reprend ensuite ce handle partout (connect_request,
    create_game_request, armees...)."""
    lr = mk("front_pb.LoginResponse")
    # Le code C# du client dereference SANS test les sous-messages des champs
    # de premier niveau qu'il recoit (seul le champ de premier niveau est teste).
    # Il faut donc que toute la profondeur atteignable soit presente.
    # Mesure : le schema sature a depth 6 (114 champs, ~234 octets) -> aucun risque
    # de gonflement. Les champs `repeated` sont ignores par deep_fill, mais leurs
    # constructeurs C# les allouent d'office (donc jamais null cote client).
    deep_fill(lr, 6)

    # ATTENTION : le client possede sa propre config statique locale
    # (RGameSingleton.GetLocalGameConfig -> ProtocolUtil.BuildStaticGameConfig) et
    # n'envoie au serveur que son hash (SteamLoginRequestData.lobby_game_data_hash).
    # LoginResponse.lobby_game_data (champ 18) est un simple OVERRIDE optionnel :
    #   FinalizeLoginResponse -> si (lobby_game_data != null) OnGameConfigUpdated(...)
    # Or deep_fill() marque ce champ present mais VIDE ; le client deserialise alors
    # un GamePb.GameConfig dont le sous-message `global` est null, ce qui provoque :
    #   NullReferenceException at Uncapped.GlobalConfig.FromProto(GamePb.GlobalConfig)
    # On l'omet donc : le client garde sa config locale et ne plante plus.
    lr.ClearField("lobby_game_data")

    steam_id = cfg.steam_id
    name = cfg.player_name
    if req.HasField("steam_login_request"):
        r = req.steam_login_request
        if r.HasField("steam_login_request_data"):
            d = r.steam_login_request_data
            if d.player_handle.steam_id:
                steam_id = d.player_handle.steam_id
            if d.player_name:
                name = d.player_name
    if ident is not None:
        steam_id, name = ident

    pd = lr.profile_data
    # ATTENTION : WatermarkVM.RefreshViewModel (0x183C7E4B0) fait
    #   ID.Substring(ID.Length - 16, 16)  puis ulong.TryParse
    # sans verifier la longueur (PlayerProfileIdModel.OnProfileDataLoaded
    # copie ProfileData.id.profile_id dans son ID). Une chaine de moins de
    # 16 caracteres -> ArgumentOutOfRangeException dans l'UI de partie
    # ("une erreur est survenue"). On met donc l'ID Steam sur 17 chiffres.
    pd.id.profile_id = str(steam_id)
    pd.name = name
    pd.steam_id = steam_id
    pd.is_developer = True
    pd.migration_version = 1
    pd.profile_locks.login_lock_ms = 0
    pd.profile_locks.progression_lock_ms = 0
    # Cosmetiques equipes (--cosmetic SLOT=ID). Le client les charge via
    # CosmeticsUtils.LoadFromProto(LoginResponse.cosmetic_loadout, ...) puis
    # Cosmetics.EquipCosmeticAsset : AUCUN test de possession Steam n'est fait
    # a ce niveau, d'ou la possibilite de porter un cosmetique non "possede".
    #
    # PIEGE : deep_fill() a rendu PRESENTS tous les sous-messages de
    # cosmetic_loadout (id = 0). Le client les equipe tels quels -> id 0
    # n'existe pas dans l'asset CosmeticItemTable -> crash immediat au
    # chargement du profil ("[Account] Loading ProfileCache with new payload."
    # est la derniere ligne de Player.log). On efface donc tous les slots
    # non demandes.
    for slot in COSMETIC_SLOTS:
        lr.cosmetic_loadout.ClearField(slot)
        pd.cosmetic_loadout.ClearField(slot)
    for slot, cid in cfg.cosmetics:
        getattr(lr.cosmetic_loadout, slot).id = cid
        getattr(pd.cosmetic_loadout, slot).id = cid
    if cfg.cosmetics:
        log("    cosmetiques equipes : %s" % ", ".join(
            "%s=%d" % (s, i) for s, i in cfg.cosmetics))
    # --- loadout PERSISTE ------------------------------------------------
    # Les changements recus par save_cosmetic_loadout_request sont stockes par
    # identite puis RE-SERVIS ici : c'est ce qui fait survivre la selection au
    # redemarrage. Ils priment sur --cosmetic (qui reste un override de debug).
    # Un slot a 0/absent reste efface : deep_fill a rendu PRESENTS tous les
    # sous-messages de cosmetic_loadout (id = 0) et le client equiperait un
    # cosmetique inexistant -> crash de CosmeticItemTable.
    saved = cosmetic_state_for(cfg, (steam_id, name))
    served_saved = []
    for slot, cid in sorted(saved.items()):
        if slot not in COSMETIC_SLOTS:
            continue
        try:
            cid = int(cid)
        except (TypeError, ValueError):
            continue
        if cid <= 0:
            continue
        getattr(lr.cosmetic_loadout, slot).id = cid
        getattr(pd.cosmetic_loadout, slot).id = cid
        served_saved.append("%s=%d" % (slot, cid))
    if served_saved:
        log("    cosmetiques persistes (save_cosmetic_loadout_request) : %s"
            % ", ".join(served_saved))
    # deblocages du compte (AccountData.feature_flags, champ 1) : c'est ce que
    # le client teste pour savoir si le didacticiel est termine.
    #   0 = nouveau compte (FTUE force)   15 = PROVING_GROUNDS|TUTO01|TUTO02|ONBOARDING
    pd.account_data.feature_flags = cfg.feature_flags
    # Le client ne teste PAS le bit 1 (Tutorial01Complete) pour decider s'il
    # doit rejouer le FTUE : dans ce build, IsFeatureUnlocked() est compile en
    # `feature_flags & 1` (bit 0, ProvingGroundsComplete). Afficher les deux
    # evite de croire que 0x2 suffit (le client logue alors "completed
    # Tutorial: False").
    log("    account_data.feature_flags = 0x%x (bit 0 ProvingGroundsComplete : "
        "%s ; didacticiels 1/2 : %s/%s)" %
        (cfg.feature_flags, bool(cfg.feature_flags & 0x01),
         bool(cfg.feature_flags & 0x02), bool(cfg.feature_flags & 0x04)))

    # --- "une partie est en cours" ----------------------------------------
    # ProfileData.last_game_info (champ 17) est la MEMOIRE serveur de la
    # derniere partie : le client la recopie dans
    # FrontServerIntegration.CrossSessionGameConnectionInfo ([this+0x170]) et,
    # au retour au menu, propose de reprendre la partie (puis echoue si le
    # serveur ne la connait plus). deep_fill() la rend PRESENTE mais vide : le
    # client croit donc qu'une partie est encore en cours. On la retire.
    pd.ClearField("last_game_info")
    pd.ClearField("last_session")       # idem : pas de session precedente
    log("    profile_data.last_game_info : omis (sinon le client propose de "
        "reprendre une partie qui n'existe plus)")

    # --- deck du joueur ----------------------------------------------------
    # Le client annonce son deck dans steam_login_request_data.deck. Sans
    # ProfileData.selected_deck / decks, l'editeur de deck repart du deck
    # minimal (peu d'unites) et le matchmaking joue ce deck-la.
    login_deck = None
    if req.HasField("steam_login_request"):
        d0 = req.steam_login_request.steam_login_request_data
        if d0.HasField("deck") and len(d0.deck.units):
            login_deck = d0.deck
    if login_deck is None:
        # relance d'un profil (profile_request, commande de debug) : on garde
        # le dernier deck connu du serveur.
        login_deck = getattr(cfg, "last_deck", None)
    if login_deck is not None and len(login_deck.units):
        pd.selected_deck.CopyFrom(login_deck)
        cfg.last_deck = login_deck
        log("    deck du joueur servi : %s"
            % ", ".join(str(u) for u in login_deck.units))
    else:
        cfg.last_deck = None
        log("    !! aucun deck annonce au login")
    # tous les decks enregistres (save_decks_request / save_deck_request)
    decks = getattr(cfg, "decks", None) or (
        [login_deck] if login_deck is not None else [])
    for dk in decks:
        if len(dk.units):
            pd.decks.add().CopyFrom(dk)

    # --- rang / classement -------------------------------------------------
    # AccountData.ratings (RatingsData : 1v1 / 2v2 / 2vAI). C'est ce que lit
    # AccountService.TryGetMatchmakingRatingForGameMode (0x183E296B0) pour
    # afficher le rang et le passer au salon.
    league = served_league(cfg)
    for dst, mode in ((pd.account_data.ratings.rating_1v1, 1),
                      (pd.account_data.ratings.rating_2v2, 2),
                      (pd.account_data.ratings.rating_2vAI, 4)):
        dst.mmr = float(cfg.rating)
        dst.variance = 100.0
        dst.min_mmr = 0.0
        dst.external_rating = cfg.rating
        dst.external_rating_prev = cfg.rating
        dst.updated_external_team_rating = cfg.rating
        dst.game_mode = mode
        dst.league = league
        dst.league_prev = league
        dst.games_played = cfg.pg_wins or 0
        dst.games_won = cfg.pg_wins or 0
        dst.player_handle.player_handle_with_name.player_handle.steam_id = steam_id
        dst.player_handle.player_handle_with_name.player_name = name
    log("    rang servi : mmr=%d, externe=%d, ligue=%d (%s) (1v1/2v2/2vAI)"
        % (cfg.rating, cfg.rating, league, league_name(league)))

    # --- rotation d'unites gratuite (deblocage du deck) --------------------
    # Voir free_unit_ids : hors-Steam, c'est le SEUL moyen de rendre une unite
    # jouable (bit 8 InRotation de GetUnitUnlockedFlags).
    fids = free_unit_ids(cfg)
    if fids:
        fur = lr.free_unit_rotation
        for u in fids:
            fur.unit_list.append(u)
        fur.unix_time_start_seconds = int(time.time()) - 86400
        log("    rotation gratuite : %d unite(s) servie(s) (ids %s%s)"
            % (len(fids), ", ".join(str(x) for x in fids[:8]),
               ", ..." if len(fids) > 8 else ""))
    else:
        log("    rotation gratuite : aucune (--free-units off)")

    # ===== progression / saison / quetes / recompenses =====
    pg = lr.progression_proving_grounds
    pg.progression_config.id = 1
    pg.progression_state.key.season_id = 1
    pg.progression_state.key.progression_id = 1

    # PIEGE (crash du debrief) : ProvingGroundsMatchResultVM.GetReward appelle
    # ProgressionRewardItemRuntime.GetRewardItemForLevel(niveau atteint) puis
    # UpdateDisplay lit Items[0] SANS tester la longueur :
    #   0x183C722C2  cmp [Items+0x18], 0
    #   0x183C722C6  jbe 0x183C72547   -> IndexOutOfRangeException
    # Si le niveau atteint depasse la piste servie, le runtime renvoye a une
    # liste de recompenses VIDE -> plantage au moment de "CONTINUER".
    # On fabrique donc toujours au moins pg_wins+1 niveaux.
    n_pg = cfg.pg_items
    if n_pg > 0 and cfg.pg_wins >= n_pg:
        n_pg = cfg.pg_wins + 1
        log("    niveaux Proving Grounds etendus a %d (pg_wins=%d : sinon le "
            "debrief plante sur un niveau sans recompense)" % (n_pg, cfg.pg_wins))

    pp = pd.progression
    pp.proving_grounds.key.season_id = 1
    pp.proving_grounds.key.progression_id = 1
    pp.current_season.season_id = 1
    pp.last_played_season.season_id = 1
    # stats de progression (dont les victoires "Proving Grounds" == didacticiel)
    fill_global_stats(pp)
    fill_progression_runtime_stats(pg)
    if cfg.pg_items < 0:
        # Piste REELLE (defaut) : ProvingGroundsDefinition, 6 paliers,
        # seuils 1..5. MaxLevelProgress = 5 -> l'ecran PG ne s'affiche plus
        # apres un 1v1 (voir _pg_fill_real).
        n_real = _pg_fill_real(pg, cfg)
        if n_real:
            log("    niveaux Proving Grounds REELS : %d palier(s) "
                "(ProvingGroundsDefinition, seuils 1..5)" % n_real)
        else:
            log("    !! _provinggrounds_real.json absent : piste PG VIDE "
                "(l'ecran PG parasite peut revenir)")
    elif cfg.pg_items > 0:
        # Structure de niveaux "Proving Grounds" FABRIQUEE.
        # Dans le vrai protocole cette config vient du serveur
        # (ProgressionConfig.items = un niveau par victoire exigee, avec son
        # critere et sa recompense). Sans elle le client voit 0 niveau et ne
        # peut donc jamais considerer le didacticiel comme termine.
        # Ici : N niveaux, critere "victoires PG (stat 18) >= 1..N", tous les
        # etats deja accordes (pas de popup de recompense).
        for lvl in range(1, n_pg + 1):
            it = pg.progression_config.items.add()
            deep_fill(it, 2)
            it.id = lvl
            if cfg.pg_ent_reward:
                # recompense ENTITLEMENT : obligatoire pour que le debrief
                # ProvingGroundsMatchResultVM ne plante pas (voir
                # reward_entitlement)
                reward_entitlement(it.reward, cfg.pg_ent_reward)
            else:
                reward_feature(it.reward, cfg.pg_feature)
            it.criteria.operator = 0            # PROGRESSION_OPERATOR_AND
            cr = it.criteria.criteria.add()
            deep_fill(cr, 2)
            cr.stat.stat_type = 18              # CRITERION_STAT_TOTAL_PG_GAMES_WON_FTUE_ONLY
            cr.operator = 0                     # >= (EQUAL_TO_OR_GREATER_THAN)
            cr.value = lvl
            st = pg.progression_state.items.add()
            deep_fill(st, 2)
            st.id = lvl
            st.granted_reward.CopyFrom(it.reward)
            st.state = 2                        # REWARD_STATE_GRANTED
        log("    niveaux Proving Grounds fabriques : %d (critere : stat 18 >= 1..%d)"
            % (n_pg, n_pg))
    if cfg.pg_wins > 0:
        log("    stats didacticiel forcees : PG victoires/jouees/total = %d "
            "(CriterionStatType 0/18/19/20) -> didacticiel considere termine"
            % cfg.pg_wins)
    # Le PROFIL doit porter le meme etat que la config servie au login : c'est
    # cet etat que relit la mise a jour de progression et que compte l'ecran de
    # fin de partie ("N/M victoire(s)").
    CFG.pg_track = pg
    fill_player_progression(pp)

    cs = lr.current_season
    # XP de saison = etat RewardService (LOT-34) : la progression du battle pass
    # avance avec l'XP gagne en partie (recompenses de quetes, stat 2).
    cfg.bp_xp = reward_service.season_xp(cfg, (steam_id, name))
    fill_battle_pass(cfg, cs, pp)

    dlr = lr.daily_login_rewards_track
    dlr.daily_login_reward_track_config.id = 1
    n_dl = _dailylogin_fill_state(dlr.daily_login_reward_track_state)
    if n_dl:
        log("    daily login : %d jour(s) reels servis (track_id=%d)"
            % (n_dl, dlr.daily_login_reward_track_state.key.track_id))

    jl = lr.judge_login_data
    jl.ais_country = "US"
    jl.is_adult = True

    # ===== entetes =====
    lr.front_handle.handle = "front-1"
    lr.front_session_handle.session_id = "lan-session-1"
    lr.unix_server_time_milliseconds = int(time.time() * 1000)
    lr.environment_name = cfg.env_name
    lr.account_created = False
    lr.matchmaking_region = 1                      # REGION_EU
    lr.player_handle.player_handle.steam_id = steam_id
    lr.player_handle.player_name = name
    lr.server_flags.two_vs_two_enabled = True
    lr.server_flags.custom_games_enabled = True
    lr.server_flags.spectating_enabled = True
    lr.server_flags.eu_region_enabled = True
    # profile_request / debug : on garde ce profil complet pour le renvoyer tel
    # quel plus tard (voir profile_data()).
    apply_reward_login(cfg, lr, pd, (steam_id, name))
    cfg.profile = mk("common_pb.ProfileData")
    cfg.profile.CopyFrom(lr.profile_data)
    # Pistes completes, reutilisees telles quelles dans profile_response et
    # end_of_game_response (cf. fill_player_progression).
    cfg.pg_track = lr.progression_proving_grounds
    cfg.bp_track = lr.current_season.battle_pass
    return lr


def profile_data(cfg):
    # Si le login a deja construit un profil complet, on le renvoie TEL QUEL.
    # profile_request arrive a chaque retour au menu / ouverture de l'editeur de
    # deck : repondre un ProfileData minimal (sans decks, sans rang, sans
    # progression, feature_flags=0) remet le client en etat "compte neuf".
    if getattr(cfg, "profile", None) is not None:
        p = mk("common_pb.ProfileData")
        p.CopyFrom(cfg.profile)
        return p
    p = mk("common_pb.ProfileData")
    # meme contrainte que dans build_login_response : >= 16 caracteres
    # (WatermarkVM fait Substring(longueur - 16, 16)).
    p.id.profile_id = str(cfg.steam_id)
    p.name = cfg.player_name
    p.steam_id = cfg.steam_id
    p.is_developer = True
    p.migration_version = 1
    p.profile_locks.login_lock_ms = 0
    p.profile_locks.progression_lock_ms = 0
    return p


def fill_global_stats(pp):
    """Renseigne les statistiques globales de progression d'un PlayerProgression.

    Le didacticiel de Battle Aces n'est pas un simple drapeau : il avance selon
    des stats de compte (common_pb.CriterionStatType) servies par le serveur :
        0 CRITERION_STAT_TOTAL_RANKED_GAMES_WON            (critere REEL des
                                                            paliers ProvingGrounds)
      18 CRITERION_STAT_TOTAL_PG_GAMES_WON_FTUE_ONLY      (victoires "Proving Grounds")
      19 CRITERION_STAT_TOTAL_PG_GAMES_PLAYED_FTUE_ONLY
      20 CRITERION_STAT_TOTAL_GAMES_PLAYED_FTUE_ONLY
    ProvingGroundsRuntime.IsComplete (d'ou le log client
    "[Account] - Checking to see if completed Tutorial") se calcule a partir de
    ces stats. --pg-wins N les force a N : le didacticiel est alors considere
    termine et le client ouvre le menu principal normal (parties classiques /
    personnalisees) au lieu de lancer TUTO1/TUTO2.
    """
    n = CFG.pg_wins
    if n <= 0:
        return pp
    src = pp.global_stat_source
    src.source_type = 0                       # PROGRESSION_SOURCE_TYPE_GLOBAL
    src.source_key.progression_id = 1
    for t in (0, 18, 19, 20):
        st = src.stats.add()
        st.stat.stat_type = t
        st.value = n
    return pp


def fill_progression_runtime_stats(rts):
    """Meme chose, mais pour un ProgressionRuntimeState (champ 3 =
    optional_stat_source). Le client y lit les stats de la piste concernee."""
    n = CFG.pg_wins
    if n <= 0:
        return rts
    src = rts.optional_stat_source
    src.source_type = 0
    src.source_key.progression_id = 1
    for t in (0, 18, 19, 20):
        st = src.stats.add()
        st.stat.stat_type = t
        st.value = n
    return rts


def fill_player_progression(pp):
    """Renseigne un common_pb.PlayerProgression (memes cles qu'au login).

    Le client dereference current_season / proving_grounds SANS test : une
    progression vide => NullReferenceException dans
    AccountService.HandleProgressionUpdate (erreur en revenant au menu apres
    une partie).

    Les ETATS doivent aussi porter les items : l'ecran de fin de partie affiche
    "N/M victoire(s)" a partir de proving_grounds.items. Avec un etat vide il
    calcule N = count-1 = -1 (affiche 18446744073709551615) et M = 0, d'ou le
    "18446744073709551615/0 victoire(e)" observe apres une victoire.
    """
    pp.proving_grounds.key.season_id = 1
    pp.proving_grounds.key.progression_id = 1
    pp.current_season.season_id = 1
    pp.last_played_season.season_id = 1
    _dailylogin_fill_state(pp.daily_login_reward_track)
    # --- etats Proving Grounds / battle pass, copies du login --------------
    pg = getattr(CFG, "pg_track", None)
    if pg is not None and len(pg.progression_state.items):
        pp.proving_grounds.key.CopyFrom(pg.progression_state.key)
        pp.proving_grounds.source_type = pg.progression_state.source_type
        del pp.proving_grounds.items[:]
        for it in pg.progression_state.items:
            c = pp.proving_grounds.items.add()
            deep_fill(c, 2)                 # granted_reward jamais null
            c.id = it.id
            c.granted_reward.CopyFrom(it.granted_reward)
            c.state = it.state
    bp = getattr(CFG, "bp_track", None)
    if bp is not None:
        for dst, src in ((pp.current_season.battle_pass.battle_pass_free,
                          bp.battle_pass_free),
                         (pp.current_season.battle_pass.battle_pass_paid,
                          bp.battle_pass_paid)):
            if not len(src.progression_state.items):
                continue
            dst.key.CopyFrom(src.progression_state.key)
            dst.source_type = 1             # PROGRESSION_SOURCE_TYPE_SEASON
            del dst.items[:]
            for it in src.progression_state.items:
                c = dst.items.add()
                deep_fill(c, 2)
                c.id = it.id
                c.granted_reward.CopyFrom(it.granted_reward)
                c.state = it.state
    fill_global_stats(pp)
    return pp


def game_connection_info(cfg, name="lan-game-1", steam_id=None):
    """GameConnectionInfo servi au client (create_game_response / joined_game).

    PIEGE (crash 1v1 / 2v2 / 2vAI) : `SteamRichPresence.SetCurrentGame`
    (VA 0x183E8EE40) construit la chaine de rich presence
    "{game_handle.id}:{address}:{port}:{spectate_target_handle.steam_id}:{...}"
    et lit `spectate_target_handle` SANS test (0x183E8F022 -> 0x183E8F1E7,
    `throw null`). Un `GameConnectionInfo` sans ce champ = NullReferenceException
    dans `FrontServerIntegration.JoinedGame` (VA 0x183E3E050, appel a
    SetCurrentGame a +0x11A) -> "ERREUR INATTENDUE" puis fermeture du client.

    Le mode 1vAI (4) etait epargne parce que `JoinedGame` remplace l'info par
    `ProtocolUtil.CreateInvalidGameConnectionInfo()` (complet) pour tous les
    modes sauf 1, 2 et 5. Pour 1 (=1v1), 2 (=2v2) et 5 (=2vAI) c'est donc a
    nous de remplir `spectate_target_handle`.
    """
    ci = mk("common_pb.GameConnectionInfo")
    ci.address = cfg.game_address
    ci.port = cfg.game_port
    ci.game_handle.game_name = name
    ci.game_creation_time_unix_s = int(time.time())
    if steam_id is None:
        steam_id = cfg.steam_id
    ci.spectate_target_handle.steam_id = int(steam_id or 0)
    return ci


# Identite des IA servies en matchmaking. Le client resout un joueur par
# SimPlayerHandle.Equals (steam_id + nom + profil) : si les trois IA d'un 2v2
# partagent le meme handle, une seule armee joue (mesure du 21/10 : armee 1 avec
# 69 unites construites, armees 2 et 3 a 0). On donne donc a chaque IA un
# steam_id distinct, dans la plage "bot" vue dans les replays retail (76561198000000000).
IA_STEAM_BASE = 76561198000000000


def ai_count(mode):
    """Nombre d'IA qui completent une partie de matchmaking.

    MODE_1V1 (1) : 1 IA ; MODE_2V2 (2) : 3 IA (le joueur + 3 bots = 4 armees) ;
    MODE_1VAI (4) : 1 IA ; MODE_2VAI (5) : 2 IA. Ailleurs : aucune.
    """
    return {1: 1, 2: 3, 4: 1, 5: 2}.get(mode, 0)


# Valeurs des didacticiels servies dans le GameData.
#
# Source : les ScriptableObjects du client
#   analysis/ftue_assets/FTUEGame.asset.json      (MODE_FTUE = 3)
#   analysis/ftue_assets/FTUEGame_II.asset.json   (MODE_TEMP_FTUE_TUTORIAL2 = 100)
# Chacun contient un FTUEGlobalConfigToProto qui surcharge le GlobalConfig du
# mode, et un FTUEInitialActionToProto (TotalFundTimeInMin = 60) qui surcharge
# le fund_source de chaque unite initiale.
#
# Le serveur servait jusqu'ici le GlobalConfig du REPLAY TEMOIN (une partie 1v1
# classique) : 540 s de partie, 400/400 ressources, 200 de supply, 60 s de
# construction de worker, 480 s de financement, IA auto-jointe. Les manches du
# didacticiel 1 sont donc injouables (aucune ressource de depart, mais 60 s par
# worker) et le didacticiel 1 comme le 2 s'arretent au bout de 9 minutes.
FTUE_GLOBAL_ASSET = {
    # valeurs LITTERALES des assets (game_length en secondes)
    3: dict(game_length=3600, ai_auto_join=False,
            hq_health_increase_per_supply=0,
            call_for_help_distance=20, max_entity_follow_distance=100,
            starting_amount_primary_resource=0,
            starting_amount_secondary_resource=0,
            supply_capacity=300, worker_build_time=5),
    100: dict(game_length=3600, ai_auto_join=False,
              hq_health_increase_per_supply=0,
              call_for_help_distance=20, max_entity_follow_distance=100,
              starting_amount_primary_resource=400,
              starting_amount_secondary_resource=400,
              supply_capacity=200, worker_build_time=60),
}
# Valeurs par DEFAUT : celles d'une manche retail jouable. Les assets laissent
# le didacticiel 1 a 0/0 en comptant sur le script du client (il envoie
# debug_command add_resources 400/400 vers la frame 43) et sur un chrono de
# 60 min qui ne sert qu'a ne jamais interrompre la lecon. Resultat en jeu : le
# HUD affiche 0/0 pendant ~2 s puis 60:00 au compteur, ce qu'aucune manche de
# Battle Aces ne fait. On sert donc directement 400/400 et 10:00 (600 s), la
# duree annoncee par le joueur et compatible avec la fin du didacticiel
# (objectifs termines en ~3 min 30 dans les replays).
FTUE_GLOBAL_PLAYABLE = {
    3: dict(FTUE_GLOBAL_ASSET[3], game_length=600,
            starting_amount_primary_resource=400,
            starting_amount_secondary_resource=400),
    100: dict(FTUE_GLOBAL_ASSET[100], game_length=600),
}
FTUE_GLOBAL_SOURCES = {"asset": FTUE_GLOBAL_ASSET,
                       "playable": FTUE_GLOBAL_PLAYABLE}
# TotalFundTimeInMin = 60 dans les deux assets -> 3600 s de financement.
FTUE_TOTAL_FUND_TIME_S = 3600


def apply_ftue_gamedata_overrides(gd, mode, source="playable"):
    """Applique au GameData servi les valeurs du didacticiel `mode`.

    `source` :
      "playable" (defaut) -> 400/400 et 600 s (manche retail jouable) ;
      "asset"             -> valeurs litterales des assets (3600 s, 0/0) ;
      "template"/False    -> ne touche a rien (GameData du replay temoin).

    Les champs entiers de GlobalConfig sont en virgule fixe 32 bits
    (secondes << 32) ; fund_source.total_funding_time_per_worker aussi.
    """
    table = FTUE_GLOBAL_SOURCES.get(source)
    if table is None:
        log("    FTUE : GameData du temoin conserve (--ftue-data template)")
        return
    vals = table.get(mode)
    if not vals:
        return
    g = getattr(gd.game_config, "global")
    fixes = sorted(vals.items())
    for k, v in fixes:
        setattr(g, k, int(v) << 32 if isinstance(v, int) else v)
    log("    FTUE : GlobalConfig '%s' du mode %d applique (%s)"
        % (source, mode, ", ".join("%s=%s" % (k, v) for k, v in fixes)))
    # Le financement des ouvriers : le replay temoin a 480 s (QG) / 780 s
    # (extensions), le didacticiel retail 3600 s pour TOUTES les unites
    # initiales (FTUEInitialActionToProto.TotalFundTimeInMin = 60).
    n = 0
    for act in gd.initial_actions:
        if not act.HasField("create_entity"):
            continue
        for usd in act.create_entity.unit_setup_data:
            if usd.HasField("fund_source"):
                usd.fund_source.total_funding_time_per_worker = (
                    FTUE_TOTAL_FUND_TIME_S << 32)
                n += 1
    log("    FTUE : fund_source de %d unite(s) initiale(s) porte a %d s"
        % (n, FTUE_TOTAL_FUND_TIME_S))


def fill_matchmaking_armies(cfg, mode, ident=None):
    """Armees d'une partie de MATCHMAKING (le joueur + N IA selon le mode).

    En matchmaking le client n'envoie AUCUN dynamic_game_data : il ne donne que
    son mode (et son deck dans join_matchmaking_queue.party_members[0].deck).
    C'est donc au serveur de composer les armees. Sans ca, le GameData servi
    garde les deux joueurs du replay temoin : personne ne joue, et aucune armee
    ne porte d'ai_profile_id (donc aucune assignation d'IA).

    MODE_1VAI (4) = 1 joueur + 1 IA ; MODE_2VAI (5) = 1 joueur + 2 IA.
    MODE_1V1 (1) et MODE_2V2 (2) : en matchmaking SOLO il n'y a pas de second
    joueur humain. Sans armee IA le client garde les deux joueurs du replay
    temoin (identites qui ne se connecteront jamais) : le simulateur attend
    leurs inputs, la partie ne demarre pas et le client se ferme brutalement au
    chargement de la carte (aucune exception dans Player.log : crash natif).
    On sert donc des IA a la place (1 en 1v1, 3 en 2v2).
    """
    gc = cfg.game_data.game_config
    n_ai = ai_count(mode)
    if not len(gc.armies):
        log("    !! matchmaking : aucune armee dans le temoin")
        return
    if len(gc.armies) < 1 + n_ai:
        log("    !! matchmaking mode %d : %d armee(s) dans le temoin, %d "
            "necessaire(s) pour 1 joueur + %d IA"
            % (mode, len(gc.armies), 1 + n_ai, n_ai))
        n_ai = max(0, len(gc.armies) - 1)
    sid, name = ident if ident else (cfg.steam_id, cfg.player_name)
    a = gc.armies[0]
    del a.players[:]
    pg = a.players.add()
    pg.player_handle_with_name.player_handle.steam_id = sid
    pg.player_handle_with_name.player_name = name
    d = cfg.last_deck
    if d is not None and len(d.units):
        a.deck.CopyFrom(d)
    log("    armee 0 : joueur %r (%d), deck=%s"
        % (name, sid,
           "%d unites" % len(a.deck.units) if len(a.deck.units)
           else "celui du temoin"))
    # Decks des armees IA. Avec un temoin d'un AUTRE build (replay 2v2 31240 par
    # exemple), les decks du replay citent des ids d'unites que le client ne
    # connait pas : "unit type id 28 not found", grille de placement nulle,
    # puis access-violation simulation.dll+0x9a203 au premier pas. On leur donne
    # donc le deck courant (celui du joueur), qui est forcement valide.
    deck_ia = None
    if getattr(cfg, "template_foreign", False):
        if len(a.deck.units):
            deck_ia = a.deck
        log("    decks IA : remplaces par le deck courant (temoin d'un autre "
            "build)")
    # Profils IA valides, releves dans l'asset AIProfileTable du client
    # (analysis/ai_profiles.json) :
    #   1 = "Reserved ID for other native non data driven AI" -> AIConfig ET
    #       AIFuzzyTuning nuls : le client logue "AI profile 1 does not have ai
    #       tuning assigned" puis "AI profile for army 1 does not exist" et l'IA
    #       reste inerte (c'etait notre profil par defaut).
    #   4 = MODE_1VAI : 17 Easy 1vAI bot | 18 Normal 1vAI bot | 19 Hard
    #   5 = MODE_2VAI : 14 Easy Co-op bot | 15 Medium | 16 Hard
    #   1/2 (1v1, 2v2) : 2 Easy Bot I, 6 Normal Bot I, 7/10/11/57/61 bots PG.
    profil = ai_profile_for(cfg, mode)
    for i in range(1, 1 + n_ai):
        a = gc.armies[i]
        del a.players[:]
        pg = a.players.add()
        # Identite UNIQUE par armee IA (cf. IA_STEAM_BASE). Le client resout un
        # joueur par SimPlayerHandle.Equals (steam_id + nom + profil) : trois IA
        # au meme handle = un seul cerveau, et il pilote toujours la PREMIERE
        # armee qui correspond. Mesure du 21/10 en 2v2 : armee 1 -> 69 unites
        # construites et 64 kills, armees 2 (l'allie !) et 3 -> 0 unite ; le
        # coequipier IA restait donc inactif.
        nom = ("Robot d'entrainement %d" % i if n_ai > 1
               else "Robot d'entrainement")
        pg.player_handle_with_name.player_name = nom
        pg.player_handle_with_name.filtered_name = nom
        pg.player_handle_with_name.player_handle.steam_id = IA_STEAM_BASE + i
        pg.ai_profile_id = profil
        fix_handle(pg)               # sous-messages materialises (cf. fix_handle)
        if deck_ia is not None:
            a.deck.CopyFrom(deck_ia)
        log("    armee %d : IA profil %d, handle %r/%d (hote du client)"
            % (i, profil, nom, IA_STEAM_BASE + i))


def dump_game_data(cfg):
    """Ecrit le GameData servi dans `frontemu/gamedata_dumps/` (JSON + .pb).

    But : tester l'hypothese « quelque chose est initialise trop tard cote
    serveur, et ne prend effet qu'a la partie suivante » (1re partie d'une
    session = QG jamais pose, 2e = pose immediate). Si les deux dumps sont
    identiques, la cause n'est pas dans le GameData ; sinon `analysis/
    diff_gamedata.py` liste les chemins qui changent.

    Dossier ignoré par git (quelques Mo par partie).
    """
    try:
        from google.protobuf.json_format import MessageToDict
        import json
        import os
        d = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                         "gamedata_dumps")
        os.makedirs(d, exist_ok=True)
        cfg.gamedata_seq = getattr(cfg, "gamedata_seq", 0) + 1
        mode = cfg.game_data.game_config.game_mode
        base = "%02d_%s_mode%d" % (cfg.gamedata_seq,
                                   time.strftime("%Y%m%d-%H%M%S"), mode)
        with open(os.path.join(d, base + ".pb"), "wb") as f:
            f.write(cfg.game_data.SerializeToString())
        with open(os.path.join(d, base + ".json"), "w", encoding="utf-8") as f:
            json.dump(MessageToDict(cfg.game_data), f, ensure_ascii=False)
        log("    dump GameData : gamedata_dumps/%s.json" % base)
    except Exception as e:                       # jamais bloquer une partie
        log("    !! dump GameData impossible : %r" % (e,))


def prepare_game_data(cfg, req, ident=None):
    """Prepare le GameData que le serveur de partie servira.

    Le client n'envoie PAS de GameData dans create_game_request (seulement
    game_mode + dynamic_game_data = les armees) : toute la configuration de jeu
    (entites, carte, actions initiales) vient du serveur. On la tire d'un replay
    local, car un .rep *est* un GameData complet.
    """
    # Nombre d'armees que la partie va utiliser (joueur + IA en matchmaking).
    # Le GameData servi EST celui du replay temoin : ses `initial_actions`
    # creent une base et ses extensions PAR ARMEE, et ses armees portent les
    # joueurs. Un temoin 1v1 (2 armees) ne peut donc pas decrire un 2v2
    # (4 armees) : les armees 2/3 n'auraient ni base ni unites (rien a l'ecran,
    # alors que le sim tourne et que les revenus montent).
    besoin = 1 + ai_count(req.game_mode)

    if cfg.template_cache.get(besoin) is None:
        path = cfg.replay_path
        if not path:
            path = replay_dec.newest_replay(min_frames=1000,
                                            build=cfg.client_build,
                                            min_armies=besoin)
        if not path:
            path = replay_dec.newest_replay(min_frames=1000,
                                            min_armies=besoin)
        if not path:
            path = replay_dec.newest_replay(min_frames=1000,
                                            build=cfg.client_build)
        if not path:
            path = replay_dec.newest_replay(min_frames=1000)
        if not path or not os.path.exists(path):
            log("    !! aucun replay source : la partie ne demarrera pas")
            return
        try:
            rep = replay_dec.load_replay(path)
        except Exception:
            log("!!! replay illisible (%s) :\n%s" % (path, traceback.format_exc()))
            return
        got = len(rep.game_data.game_config.armies)
        if cfg.replay_path and got < besoin:
            log("    !! --replay : %d armee(s) seulement, %d necessaires pour "
                "le mode %d (les armees manquantes n'auront ni base ni unites)"
                % (got, besoin, req.game_mode))
        cfg.template_cache[besoin] = (path, rep.game_data)
        log("    GameData temoin (%d armee(s) demandee(s)) : %s"
            % (besoin, os.path.basename(path)))
        log("      %s" % replay_dec.summary(rep))

    cfg.template_path, cfg.game_data_template = cfg.template_cache[besoin]

    ov = req.dynamic_game_data if req.HasField("dynamic_game_data") else None

    # --- contenu de la config : celui du client (build 37822) -------------
    # Le client ne connait que les unites de SON build. Si le replay temoin est
    # d'un autre build, on remet le contenu sur la config locale du client
    # (dump Frida) -- sans ca : "unit type id 28 not found" puis grille de
    # placement nulle et plantage du sim au premier pas. Si le replay est deja
    # au build du client (le cas depuis qu'on a ses replays 37822), on le sert
    # tel quel : c'est exactement le GameData que le vrai serveur lui envoyait.
    tpl_build = ""
    if cfg.game_data_template.game_config.HasField("version_build"):
        tpl_build = cfg.game_data_template.game_config.version_build.build
    merge = cfg.use_client_config
    if merge is None:
        merge = bool(tpl_build) and tpl_build != cfg.client_build
        log("    temoin build=%r / client build=%r -> %s" %
            (tpl_build, cfg.client_build,
             "controle du contenu par la config client" if merge
             else "temoin deja au build du client : servi tel quel"))
    # Retenu pour fill_matchmaking_armies : avec un temoin d'un autre build, les
    # decks du replay ne sont pas exploitables par le client (ids d'unites
    # inconnus) -> on les remplace par le deck courant.
    cfg.template_build = tpl_build
    cfg.template_foreign = bool(merge)
    if merge and cfg.client_config is None:
        picked = replay_dec.pick_client_config(cfg.lobby_game_data_hash)
        if picked is None:
            log("    !! aucune config client (client_game_config_*.pb) : "
                "le temoin est servi tel quel")
        else:
            p, cc, h = picked
            cfg.client_config_path, cfg.client_config = p, cc
            log("    config CLIENT : %s" % os.path.basename(p))
            log("      %d entites, %d capacites, %d attack_modifiers, "
                "%d modifiers, %d status_effects, carte=%s"
                % (len(cc.entities), len(cc.abilities), len(cc.attack_modifiers),
                   len(cc.modifiers), len(cc.status_effects),
                   "oui" if cc.HasField("map") else "non"))
            log("      use_grid_locked_placement_rules : %d/%d entites"
                % (sum(1 for e in cc.entities
                       if getattr(e, "use_grid_locked_placement_rules", False)),
                   len(cc.entities)))
            log("      md5 %s%s" % (h, "  <== == lobby_game_data_hash du client"
                                   if h == (cfg.lobby_game_data_hash or "")
                                   else "  (le client annonce %s)"
                                        % cfg.lobby_game_data_hash))

    template = cfg.game_data_template
    if merge and cfg.client_config is not None:
        template = replay_dec.merge_client_config(template, cfg.client_config)

    cfg.game_data = replay_dec.build_game_data(
        template,
        mode=req.game_mode,
        army_overrides=ov,
        is_custom=req.is_custom_game,
        client_build=cfg.client_build,
        api_major=cfg.game_api_major)
    gc = cfg.game_data.game_config

    # --- valeurs RETAIL des didacticiels ----------------------------------
    # Le Gabarit replay n'est pas une partie de didacticiel : sans surcharge, le
    # mode 3 demarre sans ressource et les deux didacticiels durent 540 s.
    apply_ftue_gamedata_overrides(cfg.game_data, gc.game_mode,
                                  source=cfg.ftue_data)

    # --- carte : grille de placement --------------------------------------
    # map.cell_data = la grille de placement de la carte. Elle est ABSENTE des
    # replays des anciens builds (31240 et avant, donc des replays 2v2) : le sim
    # lit alors une ligne nulle des le premier pas -> access-violation
    # simulation.dll+0x9a203 ("ERREUR INATTENDUE" au chargement). On emprunte
    # donc la grille a un replay du build client (celle de la carte 1v1 : elle
    # suffit a faire tourner le sim, les positions viennent des actions
    # initiales du temoin). --map-cell-from force une autre source.
    src_cell = None
    if not len(gc.map.cell_data):
        src_cell = getattr(cfg, "map_cell_from", None)
        if not src_cell:
            src_cell = replay_dec.newest_replay(build=cfg.client_build,
                                                min_frames=1000, need_cell=True)
            if src_cell:
                log("    !! carte du temoin sans grille de placement (replay "
                    "d'un ancien build)")
                log("       grille empruntee a : %s" % os.path.basename(src_cell))
            else:
                log("    !! aucune grille de placement disponible : le sim "
                    "plantera au premier pas")
    elif getattr(cfg, "map_cell_from", None):
        src_cell = cfg.map_cell_from
        log("    grille de placement : remplacee (--map-cell-from)")
    if src_cell:
        try:
            src = replay_dec.load_replay(src_cell)
            sm = src.game_data.game_config.map
            if sm.cell_data:
                gc.map.cell_data = sm.cell_data
                gc.map.check_sum = sm.check_sum
                log("       %d octets (source : %s)"
                    % (len(sm.cell_data), os.path.basename(src_cell)))
            else:
                log("    !! %s n'a pas de cell_data" % os.path.basename(src_cell))
        except Exception:
            log("!!! grille de placement illisible :\n%s" % traceback.format_exc())

    # --- armees d'une partie MATCHMAKING ----------------------------------
    # (voir fill_matchmaking_armies : le client ne fournit pas d'armees)
    if (req.matchmaking_game
            or (cfg.match_mode and req.game_mode == cfg.match_mode
                and not req.is_custom_game)):
        fill_matchmaking_armies(cfg, req.game_mode, ident)

    # --- profil d'IA servi -------------------------------------------------
    # Le client demande lui-meme un profil (tutoriel : 1, TUTO2 : 5) ; on peut
    # le remplacer pour tester un profil qui existe vraiment dans ses tables.
    # Les ids 1 ("Reserved ID for other native non data driven AI") et 8
    # ("Unused Slot") n'ont NI AIConfig NI AIFuzzyTuning : le client logue
    # "AI profile 1 does not have ai tuning assigned" puis "AI profile for
    # army 1 does not exist" et le programme IA tourne sans etat.
    #
    # En didacticiel, on force le profil NATIF 1 ("Reserved ID for other native
    # non data driven AI") : c'est l'IA pilotee par aiprogram.dll et le script
    # de mission. Le tuto 1 le demande deja ; le tuto 2 declare le profil 5
    # (FTUEGame_II.asset), un bot data-driven qui dereference une entite morte
    # (SimException 0x3ff8) puis n'emet plus d'inputs. Mesure du 24/10 : les
    # deux tutos se terminent en profil 1, alors que le profil 5 bloquait le
    # tuto 2. Le remplacement des autres profils muets reste actif pour les
    # modes hors FTUE (`--ai-profile` reste prioritaire partout).
    #
    # Ne PAS retirer le profil en FTUE : sans ai_profile_id, ai_armies() est
    # vide, aucun ai_assignment_notification n'est envoye, l'armee 1 n'a aucun
    # joueur connecte et le client ne cree/rend pas les unites scriptees par
    # la mission -> cercle jaune vide (tutos 1 et 2, 24/10).
    ftue_mode = gc.game_mode in FTUE_MODES
    prof_defaut = ai_profile_for(cfg, req.game_mode)
    n = n_kept = 0
    for a in gc.armies:
        for p in a.players:
            if not (p.HasField("ai_profile_id") and p.ai_profile_id):
                continue
            n += 1
            if cfg.ai_profile is not None:
                p.ai_profile_id = cfg.ai_profile
            elif ftue_mode and p.ai_profile_id != AI_PROFILE_FTUE:
                log("    IA : mode FTUE -> profil %d remplace par le profil "
                    "natif %d" % (p.ai_profile_id, AI_PROFILE_FTUE))
                p.ai_profile_id = AI_PROFILE_FTUE
            elif p.ai_profile_id in AI_PROFILES_MUETS and not ftue_mode:
                log("    IA : profil %d sans reglage -> remplace par %d"
                    % (p.ai_profile_id, prof_defaut))
                p.ai_profile_id = prof_defaut
            n_kept += 1
    if ftue_mode and n and cfg.ai_profile is None:
        log("    IA : mode FTUE -> profil natif %d" % AI_PROFILE_FTUE)
    if cfg.ai_profile is not None:
        log("    IA : profil force a %d sur %d armee(s)" % (cfg.ai_profile, n))

    # --- drapeaux FTUE -----------------------------------------------------
    # GlobalConfig.is_ftue_mode / show_dynamic_tutorial : le sim ne deroule un
    # script de didacticiel que s'ils sont vrais.
    # ATTENTION (mesure du 19/10) : les activer SANS servir le script de
    # didacticiel rend l'IA adverse passive (plus aucune unite en reserve chez
    # elle, plus aucune extension, base qui n'evolue pas) -> c'est une
    # REGRESSION par rapport au comportement sans ces drapeaux. Ils ne sont donc
    # plus actives automatiquement : il faut --ftue (ou --no-ftue) a la main.
    g = getattr(gc, "global")
    ftue = bool(cfg.ftue_flags)             # None = desactive (defaut)
    if ftue:
        g.is_ftue_mode = True
        g.show_dynamic_tutorial = True
    log("    FTUE : mode=%d is_ftue_mode=%s show_dynamic_tutorial=%s "
        "(--ftue pour les forcer)" %
        (req.game_mode, g.is_ftue_mode, g.show_dynamic_tutorial))

    # --- cosmetiques portes par le joueur local ---------------------------
    # (voir apply_cosmetic_keys : injecte dans ArmyConfig.deck.entitlements,
    #  la seule voie qui n'exige PAS d'entitlement Steam)
    apply_cosmetic_keys(cfg, gc, ident)

    cfg.game_data_gz = replay_dec.gz(cfg.game_data)
    log("    GameData servi : mode=%d armees=%d entites=%d capacites=%d "
        "carte=%r build=%s" %
        (gc.game_mode, len(gc.armies), len(gc.entities), len(gc.abilities),
         gc.map.display_name,
         gc.version_build.build))
    log("    game_data_encoded : %d octets gzip (GameData brut : %d octets)" %
        (len(cfg.game_data_gz), cfg.game_data.ByteSize()))
    dump_game_data(cfg)


# ===========================================================================
#  CONNEXIONS FRONT : une file d'attente par client (indispensable au LAN)
# ===========================================================================
# Le generateur gRPC d'une connexion ne peut PAS etre reveille par un autre
# client : sans file, un client en attente (hote d'un salon, joueur en file
# d'attente) ne peut apprendre qu'un deuxieme joueur est arrive. Chaque
# connexion a donc sa file `out`, alimentee par son propre thread lecteur ET
# par les autres connexions (push_front).
FRONTS = {}                      # cle de connexion -> FrontSession
FRONTS_LOCK = threading.Lock()
CONN_SEQ = [0]                   # compteur de connexions (cles uniques)


def next_conn_key(real_peer):
    """cle UNIQUE d'une connexion.

    On ne peut pas utiliser context.peer() comme cle : deux flux ouverts depuis
    la meme machine ont pu annoncer le MEME peer (observe en test : deux flux
    simultanes avec 'ipv4:127.0.0.1:19381'), ce qui ferait partager la meme
    session aux deux clients (memes identites, meme salon)."""
    with FRONTS_LOCK:
        CONN_SEQ[0] += 1
        return "%s#%d" % (real_peer, CONN_SEQ[0])


class FrontSession:
    """etat cote serveur d'UNE connexion front (= un client)."""

    def __init__(self, peer):
        self.peer = peer
        self.out = queue.Queue()
        self.closed = False
        self.steam_id = None     # identite attribuee par le serveur
        self.name = None
        self.lobby = None        # Lobby en cours (partie personnalisee)
        self.claimed = None      # handle que le client annonce pour lui-meme


def session_of(peer):
    return FRONTS.get(peer)


def push_front(peer, field, sub=None):
    """Pousse un message vers une AUTRE connexion front.

    Renvoie False si la connexion est inconnue ou deja fermee."""
    s = FRONTS.get(peer)
    if s is None or s.closed:
        log("    !! push_front(%s) impossible : connexion %s" %
            (field, "inconnue" if s is None else "fermee"))
        return False
    m = mk("front_pb.FrontClientConsumer")
    if sub is not None:
        getattr(m, field).CopyFrom(sub)
    s.out.put(m)
    log(">>>PUSH[%s] %s" % (peer, desc_cut(m, 300)))
    return True


def peer_identity(cfg, peer):
    """(steam_id, nom) d'une connexion : identite du login si deja attribuee."""
    s = FRONTS.get(peer)
    if s is not None and s.steam_id:
        return s.steam_id, s.name
    return cfg.steam_id, cfg.player_name


def game_identity(cfg, s):
    """(steam_id, nom) d'une connexion GAME (process_game n'a pas `peer`).

    Le client renvoie dans `connect_request.player_handle` le handle attribue au
    login (LoginResponse.player_handle) : c'est la meme identite que cote front.
    """
    try:
        ph = s.player_handle.player_handle_with_name
        sid = ph.player_handle.steam_id
        if sid:
            return sid, (ph.player_name or cfg.player_name)
    except (AttributeError, ValueError):
        pass
    return cfg.steam_id, cfg.player_name


def identity_for(cfg, peer, wanted_id=None, wanted_name=None):
    """Fixe l'identite d'une connexion front, en la rendant UNIQUE.

    En LAN les deux clients (meme installation, meme emulateur Steam) peuvent
    annoncer le MEME steam_id. Or le client s'identifie dans la partie en
    comparant son PlayerHandle (celui du login) aux joueurs des armees du
    GameData : sans identites distinctes, les deux clients se croient joueur 1
    (-> un seul camp joue, l'autre est spectateur de fait).
    On decale donc le 2e client (et les suivants) : id + 1, "nom (2)".
    """
    s = FRONTS.get(peer)
    if s is not None and s.steam_id:
        return s.steam_id, s.name
    with FRONTS_LOCK:
        used = set(o.steam_id for o in FRONTS.values()
                   if o is not s and o.steam_id)
    base_id = wanted_id or cfg.steam_id
    base_name = wanted_name or cfg.player_name
    sid, name, k = base_id, base_name, 0
    while sid in used:
        k += 1
        sid = base_id + k
        name = "%s (%d)" % (base_name, k + 1)
    if s is not None:
        s.steam_id, s.name = sid, name
    log("    identite pour %s : %r (%d)%s" %
        (peer, name, sid,
         "" if not k else "   [MEME steam_id que %d autre(s) client(s) : "
                          "identite decalee, sinon les deux clients se "
                          "croiraient joueur 1]" % k))
    return sid, name


# ===========================================================================
#  SALONS (partie personnalisee) : le chemin LAN
# ===========================================================================
# Flux client observe le 19/10 :
#   create_lobby_request { game_mode: MODE_1V1 rating { league: IRON } }
# -> le client appelle ProcessCreateLobbyResponse (0x183E51xxx) qui dereference
#    SANS test le sous-message lobby_state. Une reponse vide levait
#    NullReferenceException, le client quittait le salon puis se reconnectait
#    ("erreur inattendue" + perte de connexion vue par l'utilisateur).
# On sert donc un LobbyState complet + les droits, et on memorise l'etat par
# connexion pour pouvoir repondre aux actions (changer de mode, quitter,
# se declarer pret, lancer la partie...).
#
# APPARIEMENT LAN (sans Steam, sans invitation) : le 2e client qui demande un
# salon au meme mode REJOINT le salon deja ouvert du 1er au lieu d'en creer un
# autre. L'hote recoit l'arrivee par lobby_state_notification (message pousse
# par push_front). L'hote lance : les DEUX clients recoivent un
# create_game_response identique et se retrouvent dans la meme partie.
LOBBIES = {}                     # peer -> Lobby (tous les membres partagent l'objet)

# LobbyStatus
LOBBY_OPEN, LOBBY_FULL, LOBBY_CLOSED = 1, 2, 3
LOBBY_READY_TO_START, LOBBY_GAME_STARTING = 4, 5

# nombre de joueurs humains par mode (pour savoir quand un salon est complet)
LOBBY_SIZE = {1: 2,      # MODE_1V1
              2: 4,      # MODE_2V2
              4: 2,      # MODE_1VAI
              5: 4}      # MODE_2VAI

# PermissionType : CHANGE_MODE=0 UPDATE_MEMBER=1 PROMOTE_HOST=2 KICK_MEMBER=3
#                  LEAVE=4 START_GAME=5 INVITE_PLAYER=6
LOBBY_ALL_PERMISSIONS = (0, 1, 2, 3, 4, 5, 6)
LOBBY_ACTIONS = ("change_mode", "update_member", "promote_host", "kick_member",
                 "leave_lobby", "start_game", "ready_to_start",
                 "update_cosmetics")


def ph_with_name(steam_id, name):
    """common_pb.PlayerHandleWithName"""
    h = mk("common_pb.PlayerHandleWithName")
    h.player_handle.steam_id = steam_id
    h.player_name = name
    return h


def copy_handle(handle):
    """Copie INDEPENDANTE d'un PlayerHandleWithName (ou None).

    Un handle est stocke a plusieurs endroits : `Lobby.claims`, `s.claimed`
    et `LobbyState.host_handle`. Sans copie, ces trois emplacements partagent
    le MEME objet protobuf : le `CopyFrom` de promote_host (qui transfere
    `host_handle` au nouveau chef) reecrivait aussi la claim de l'ancien hote.
    Les notifications suivantes partaient alors vers le mauvais client et
    l'acceptation d'une invitation ajoutait le nouvel arrivant avec
    l'identite du chef (deux fois le meme joueur dans le salon).
    """
    if handle is None:
        return None
    out = mk(handle.DESCRIPTOR.full_name)
    out.CopyFrom(handle)
    return out


def fix_handle(h):
    """Complete un common_pb.PlayerGameHandle pour qu'il soit COMPARABLE.

    Le client compare les handles avec SimPlayerHandle.Equals(PlayerGameHandle)
    (0x183E5BED0) qui dereference SANS test :
        other.player_handle_with_name        (+0x18)
        other.player_handle_with_name.player_handle  (+0x18/+0x18)
    Un sous-message absent = NullReferenceException dans
    SimPlayersBuffer.GetSimPlayerByPlayerHandle (0x183E5F010), appele par
    Simulation.HandleUICommands : le client se ferme en pleine partie des la
    premiere action d'un joueur dont le handle est incomplet (c'est arrive avec
    l'IA, dont le handle n'a pas de steam_id).

    On materialise donc les deux sous-messages (vides si besoin) : un
    steam_id 0 present vaut mieux qu'un pointeur nul.
    """
    if not h.HasField("player_handle_with_name"):
        h.player_handle_with_name.SetInParent()
    if not h.player_handle_with_name.HasField("player_handle"):
        h.player_handle_with_name.player_handle.SetInParent()
    return h


def lobby_permissions():
    """common_pb.LobbyPermissions : l'hote peut tout, un joueur peut quitter."""
    p = mk("common_pb.LobbyPermissions")
    p.host_permissions.role = 1                        # LOBBY_ROLE_PLAYER
    p.host_permissions.allowed_actions.extend(LOBBY_ALL_PERMISSIONS)
    rp = p.permissions.add()
    rp.role = 1                                        # LOBBY_ROLE_PLAYER
    rp.allowed_actions.extend([4])                     # PERMISSION_TYPE_LEAVE
    return p


def lobby_member(handle, role_slot, req=None):
    """common_pb.LobbyMember."""
    m = mk("common_pb.LobbyMember")
    m.player_handle.CopyFrom(handle)
    m.player_front_handle.handle = "front-1"
    # is_host N'EST PAS une propriete du slot : apres une reinvitation, le
    # premier slot libre peut etre 0 alors que l'hote occupe le slot 1.
    # L'appelant renseigne le drapeau (new_lobby_state) ou refresh_host_flags.
    m.is_host = False
    m.lobby_role = 1                                   # LOBBY_ROLE_PLAYER
    m.role_slot = role_slot
    if req is not None:
        m.banner_id = req.banner_id
        m.portrait_id = req.portrait_id
        if req.HasField("rating"):
            m.league = req.rating.league
            m.external_rating = req.rating.external_rating
    return m


def member_index_by_steam_id(lb, steam_id):
    """index du membre dont le handle porte ce steam_id (-1 sinon)."""
    for i, m in enumerate(lb.state.members):
        if m.player_handle.player_handle.steam_id == steam_id:
            return i
    return -1


def peer_of_member(lb, steam_id):
    """connexion front correspondant a un membre du salon."""
    for p in lb.peers:
        h = lb.claims.get(p)
        if h is not None and h.player_handle.steam_id == steam_id:
            return p
    for p in lb.peers:
        s = FRONTS.get(p)
        if s is not None:
            if s.steam_id == steam_id:
                return p
            if (s.claimed is not None
                    and s.claimed.player_handle.steam_id == steam_id):
                return p
    return None


def refresh_host_flags(lb):
    """is_host depends on host_handle, not on the slot number."""
    host = lb.state.host_handle.player_handle.steam_id
    for m in lb.state.members:
        m.is_host = (m.player_handle.player_handle.steam_id == host)


def new_lobby_state(cfg, req, peer=None):
    """common_pb.LobbyState d'un salon personnalise qui vient d'etre cree."""
    if peer is not None:
        ph = landing_claim(cfg, peer, req)
    elif req.HasField("host_player"):
        ph = req.host_player
    else:
        ph = ph_with_name(*peer_identity(cfg, peer))
    ls = mk("common_pb.LobbyState")
    ls.lobby_status = LOBBY_OPEN
    ls.host_handle.CopyFrom(ph)
    ls.game_mode = req.game_mode or 1                  # MODE_1V1
    ls.region = req.region or 1                        # REGION_*
    ls.members.add().CopyFrom(lobby_member(ph, 0, req))
    ls.members[0].is_host = True              # le createur est l'hote initial
    return ls


def lobby_notification(ls, receiver_steam_id):
    """front_pb.LobbyStateNotification (etat + droits pour un destinataire)."""
    n = mk("front_pb.LobbyStateNotification")
    n.lobby_state.CopyFrom(ls)
    n.permissions.CopyFrom(lobby_permissions())
    n.front_receiver.steam_id = receiver_steam_id
    return n


def lobby_action_kind(a):
    """Nom de l'action d'un LobbyStateUpdateAction.

    Le .proto recupere note '// oneof update_actions' mais declara les champs en
    optionnel : WhichOneof() peut donc lever ValueError selon le runtime, d'ou
    le repli sur HasField()."""
    try:
        k = a.WhichOneof("update_actions")
    except ValueError:
        k = None
    if k:
        return k
    for f in LOBBY_ACTIONS:
        if a.HasField(f):
            return f
    return "?"


class Lobby:
    """un salon de partie personnalisee (partage par tous ses membres).

    Tous les membres partagent le MEME common_pb.LobbyState : chacun voit la
    meme liste de joueurs ; seuls les droits et le front_receiver changent d'un
    destinataire a l'autre."""

    def __init__(self, peer, state):
        self.host = peer
        self.peers = [peer]          # ordre = ordre des armees servies
        self.state = state
        self.claims = {}             # peer -> handle annonce par le client
        self.decks = {}              # peer -> common_pb.Deck (ready_to_start)
        self.started = False

    def index_of(self, peer):
        return self.peers.index(peer) if peer in self.peers else -1

    def size(self):
        return LOBBY_SIZE.get(self.state.game_mode, 2)

    def free_slots(self):
        return max(0, self.size() - len(self.peers))

    def add(self, peer, handle, req=None):
        """ajoute un joueur (2e client LAN) sur le premier slot libre."""
        if peer in self.peers:
            return
        # Ne pas utiliser len(self.peers) : apres une expulsion/reinvitation,
        # l'hote restant peut occuper le slot 1 (l'UI echange les slots avant
        # de promouvoir). Le nouveau venu prenait alors lui aussi le slot 1 :
        # deux membres sur le meme slot, et le GameData ne savait plus a qui
        # attribuer l'armee 0 ("sans slot valide -> armee 0 par defaut").
        used = set(m.role_slot for m in self.state.members)
        slot = 0
        while slot in used:
            slot += 1
        self.claims[peer] = copy_handle(handle)
        self.state.members.add().CopyFrom(lobby_member(handle, slot, req))
        self.peers.append(peer)
        # le nouveau venu n'est pas forcement l'hote (rein-vitation) : aligner
        # is_host sur host_handle plutot que sur le slot occupe.
        refresh_host_flags(self)
        if self.free_slots() == 0 and self.state.lobby_status < LOBBY_READY_TO_START:
            self.state.lobby_status = LOBBY_FULL

    def drop(self, peer):
        """retire un joueur ; s'il etait l'hote, le suivant prend la main."""
        i = self.index_of(peer)
        if i < 0:
            return
        self.peers.pop(i)
        self.claims.pop(peer, None)
        self.decks.pop(peer, None)
        if i < len(self.state.members):
            del self.state.members[i]
        if peer == self.host and self.peers:
            self.host = self.peers[0]
            h = self.claims.get(self.host)
            if h is not None:
                self.state.host_handle.CopyFrom(h)
            for n, m in enumerate(self.state.members):
                m.is_host = (n == 0)
                m.role_slot = n
        if self.state.lobby_status < LOBBY_READY_TO_START and self.free_slots():
            self.state.lobby_status = LOBBY_OPEN


def joinable_lobby(peer, game_mode):
    """salon OUVERT d'un AUTRE client, au meme mode, avec une place libre."""
    for p, lb in list(LOBBIES.items()):
        if p == peer or lb.started or lb.free_slots() <= 0:
            continue
        if lb.state.game_mode != (game_mode or 1):
            continue
        if peer in lb.peers:
            continue
        s = FRONTS.get(p)
        if s is not None and s.closed:
            continue
        return lb
    return None


def landing_claim(cfg, peer, req):
    """Handle du client dans le salon, aligne sur son identite de LOGIN.

    Le client annonce son handle Steam (`host_player`). En LAN, deux clients
    peuvent partager le meme steam_id : `identity_for` decale alors l'un des
    deux au login. Le handle utilise dans la PARTIE est celui du login (le
    client le renvoie dans `connect_request`) ; on prefere donc l'identite de
    login quand elle differe de l'annonce. Sinon, l'hote et l'invite peuvent
    se retrouver avec le meme steam_id dans le salon et les actions
    (update_member / promote_host / kick_member) ciblent le mauvais membre.
    """
    sid, name = peer_identity(cfg, peer)
    if not req.HasField("host_player"):
        return ph_with_name(sid, name)
    ph = req.host_player
    if not ph.player_handle.steam_id:
        return ph_with_name(sid, name)
    if ph.player_handle.steam_id != sid:
        return ph_with_name(sid, ph.player_name or name)
    return ph


def claim_or_identity(cfg, peer):
    """handle d'un client : celui qu'il a annonce, sinon celui du login."""
    s = FRONTS.get(peer)
    if s is not None and s.claimed is not None:
        return s.claimed
    return ph_with_name(*peer_identity(cfg, peer))


def receiver_id(cfg, peer):
    """steam_id a mettre dans un ...Notification.front_receiver.

    On utilise le handle que le client a annonce pour lui-meme (c'est celui
    avec lequel il s'identifie dans les interfaces), a defaut celui du login."""
    return claim_or_identity(cfg, peer).player_handle.steam_id


def lobby_receiver(cfg, lb, peer):
    """steam_id a mettre dans LobbyStateNotification.front_receiver."""
    h = lb.claims.get(peer)
    if h is not None and h.player_handle.steam_id:
        return h.player_handle.steam_id
    return receiver_id(cfg, peer)


def bind_lobby(peer, lb, claim=None):
    """rattache une connexion a son salon (+ memorise le handle annonce)."""
    LOBBIES[peer] = lb
    s = FRONTS.get(peer)
    if s is not None:
        s.lobby = lb
        if claim is not None:
            s.claimed = copy_handle(claim)


# ===========================================================================
#  INVITATIONS (chemin "liste d'amis" du client)
# ===========================================================================
# Le client peut inviter un ami de sa liste (liste fournie par l'emulateur
# Steam : ce sont de FAUX amis, personne n'arrive). L'invitation est en
# revanche un excellent declencheur : si un AUTRE client est connecte a
# FrontEmu, on la lui transmet ; s'il accepte, il entre dans le salon de
# l'hote et la partie se lance pour les deux.
INVITES = {}                       # peer invite -> (peer hote, request)

# Groupe (party) forme par les invitations acceptees. Le client a besoin de
# PartyDisbandedNotification pour vider son etat Party (+0x178) et remettre le
# statut de matchmaking a zero (voir ProcessMessage, cas 26 : 0x183E3A7B9).
# Sans ce message, les autres membres gardent un groupe fantome quand le chef
# le dissout ou se deconnecte.
PARTIES = {}                       # peer chef -> set(peers), chef inclus
PARTY_OF = {}                      # peer -> peer chef
PARTIES_LOCK = threading.Lock()


def party_join(host, guest):
    """ajoute `guest` au groupe de `host` (cree le groupe au besoin).

    Retourne (chef, membres ordonnes, chef en tete)."""
    with PARTIES_LOCK:
        leader = PARTY_OF.get(host, host)
        members = PARTIES.setdefault(leader, {leader})
        members.add(host)
        old = PARTY_OF.get(guest)
        if old is not None and old != leader:
            old_members = PARTIES.get(old)
            if old_members is not None:
                old_members.discard(guest)
                if len(old_members) <= 1:
                    PARTIES.pop(old, None)
                    for p in list(old_members):
                        PARTY_OF.pop(p, None)
        members.add(guest)
        for p in members:
            PARTY_OF[p] = leader
        ordered = [leader] + sorted(p for p in members if p != leader)
    return leader, ordered


def party_disband(peer):
    """dissout le groupe de `peer` et retourne tous ses membres."""
    with PARTIES_LOCK:
        leader = PARTY_OF.get(peer)
        if leader is None:
            return []
        members = list(PARTIES.pop(leader, set()))
        for p in members:
            PARTY_OF.pop(p, None)
    return members


def party_remove(peer):
    """retire un membre sans dissoudre le groupe (deconnexion simple)."""
    with PARTIES_LOCK:
        leader = PARTY_OF.pop(peer, None)
        if leader is None:
            return
        members = PARTIES.get(leader)
        if members is None:
            return
        members.discard(peer)
        if len(members) <= 1:
            PARTIES.pop(leader, None)
            for p in list(members):
                PARTY_OF.pop(p, None)


def notify_party_disbanded_one(cfg, peer):
    """envoie PartyDisbandedNotification a une seule connexion."""
    ntf = mk("front_pb.PartyDisbandedNotification")
    ntf.front_receiver.steam_id = receiver_id(cfg, peer)
    return push_front(peer, "party_disbanded_notification", ntf)


def notify_party_disbanded(cfg, members, except_peer=None):
    """envoie PartyDisbandedNotification aux membres (sauf `except_peer`)."""
    n = 0
    for p in members:
        if p == except_peer:
            continue
        if notify_party_disbanded_one(cfg, p):
            n += 1
    return n


def other_front(peer):
    """l'autre client connecte (LAN) : le premier qui n'est pas `peer`."""
    for p, s in list(FRONTS.items()):
        if p != peer and not s.closed:
            return p
    return None


def target_of_invite(cfg, peer, wanted_steam_id):
    """a quel AUTRE client transmettre l'invitation qui vient de partir."""
    for p, s in list(FRONTS.items()):
        if p == peer or s.closed:
            continue
        if s.steam_id and s.steam_id == wanted_steam_id:
            return p
        if (s.claimed is not None
                and s.claimed.player_handle.steam_id == wanted_steam_id):
            return p
    return other_front(peer)


def add_other_client_to_lobby(cfg, peer, why):
    """fait entrer l'AUTRE client connecte dans le salon de `peer`.

    Sert quand l'hote invite un ami de sa liste (ou accepte sa demande de
    rejoindre) : l'ami est un faux ami de l'emulateur Steam, donc c'est le
    deuxieme vrai client que l'on fait entrer a sa place."""
    lb = LOBBIES.get(peer)
    if lb is None or lb.started:
        if lb is not None:
            log("    %s : partie deja lancee" % why)
        return False
    other = other_front(peer)
    if other is None:
        log("    %s : aucun AUTRE client connecte (lancez le 2e client)" % why)
        return False
    if other in lb.peers:
        return True
    if lb.free_slots() <= 0:
        log("    %s : salon deja complet (%d joueur(s))" % (why, len(lb.peers)))
        return False
    lb.add(other, claim_or_identity(cfg, other))
    bind_lobby(other, lb, claim_or_identity(cfg, other))
    lobby_broadcast(cfg, lb)
    log("    %s : le 2e client entre dans le salon (%d/%d joueurs)" %
        (why, len(lb.peers), lb.size()))
    return True


def lobby_broadcast(cfg, lb, exclude=None):
    """pousse l'etat du salon a tous ses membres (sauf `exclude`)."""
    for p in list(lb.peers):
        if p == exclude:
            continue
        push_front(p, "lobby_state_notification",
                   lobby_notification(lb.state, lobby_receiver(cfg, lb, p)))


def detach_from_previous_lobby(cfg, peer, keep=None, raison="nouveau salon"):
    """Retire un joueur de son salon precedent avant d'en creer/rejoindre un.

    Le client envoie normalement leave_lobby avant de changer de mode, mais
    une UI qui enchaine deux create_lobby_request (ou une reconnexion) peut
    l'oublier. Sans ce nettoyage, l'ancien salon garde le joueur dans
    `peers`/`members` : son hote peut lancer une partie et le serveur envoie
    create_game_response a un joueur qui est deja dans un autre salon.
    """
    old = LOBBIES.get(peer)
    if old is None or old is keep:
        return
    old.drop(peer)
    LOBBIES.pop(peer, None)
    s = FRONTS.get(peer)
    if s is not None:
        s.lobby = None
    if not old.peers:
        LOBBIES.pop(old.host, None)
        log("    salon precedent dissous (%s)" % raison)
    else:
        lobby_broadcast(cfg, old)
        log("    joueur retire du salon precedent (%s) -> %d joueur(s) "
            "restant(s), hote=%r"
            % (raison, len(old.peers),
               old.claims[old.host].player_name))


def prepare_lobby_game_data(cfg, lb):
    """GameData servi a TOUS les membres : le temoin, une armee par joueur.

    Le client reconnait son armee au PlayerHandle de son login (celui qu'il
    renvoie dans connect_request) : chaque joueur joue donc bien son camp.
    Le deck de chaque joueur vient de son action ready_to_start/start_game ;
    a defaut on garde celui du temoin (un deck valide de ce build).

    Le joueur va sur l'armee de son `role_slot`, pas sur celle de son ordre
    d'arrivee : les armees du temoin alternent les camps (0/2 = alliance 0,
    1/3 = alliance 1) et portent les points de depart de la carte. Sans ce
    mapping, un echange de slots dans le salon (glisser-deposer) reste
    visible dans l'UI mais la partie demarre avec les equipes de l'ordre
    d'arrivee.
    """
    req = mk("game_pb.CreateGameRequest")
    req.game_mode = lb.state.game_mode
    req.is_custom_game = True
    cfg.match_mode = None                    # un salon n'est pas du matchmaking
    prepare_game_data(cfg, req)              # armees du temoin = gabarit
    if getattr(cfg, "game_data", None) is None:
        return False
    gc = cfg.game_data.game_config
    n = len(lb.peers)
    if n > len(gc.armies):
        log("    !! salon : %d joueur(s) mais seulement %d armee(s) dans le "
            "temoin" % (n, len(gc.armies)))
    # role_slot -> (connexion, steam_id, nom). Les slots sont uniques
    # (update_member echange les occupants) ; un slot absent ou invalide est
    # place sur le premier slot libre pour ne jamais perdre un joueur.
    membres = {m.player_handle.player_handle.steam_id: m
               for m in lb.state.members}
    par_slot = {}
    sans_slot = []
    for p in lb.peers:
        sid, name = peer_identity(cfg, p)
        m = membres.get(sid)
        slot = m.role_slot if m is not None else -1
        if 0 <= slot < len(gc.armies) and slot not in par_slot:
            par_slot[slot] = (p, sid, name)
        else:
            sans_slot.append((p, sid, name))
    for slot in range(len(gc.armies)):
        if slot not in par_slot and sans_slot:
            p, sid, name = sans_slot.pop(0)
            par_slot[slot] = (p, sid, name)
            log("    (salon : %r sans slot valide -> armee %d par defaut)"
                % (name, slot))
    if sans_slot:
        log("    !! salon : %d joueur(s) sans armee disponible (%s)" %
            (len(sans_slot), ", ".join(x[2] for x in sans_slot)))
    # armees dans l'ordre du temoin (donc de la carte), joueurs dans l'ordre
    # de leur slot
    for i in sorted(par_slot):
        p, sid, name = par_slot[i]
        a = gc.armies[i]
        m = membres.get(sid)
        del a.players[:]                     # ni joueur du temoin ni IA
        pg = a.players.add()
        pg.player_handle_with_name.player_handle.steam_id = sid
        pg.player_handle_with_name.player_name = name
        d = lb.decks.get(p)
        if d is not None and len(d.units):
            a.deck.CopyFrom(d)
        log("    armee %d (slot %s) : army_id=%d alliance_id=%d -> %r (%d), "
            "deck=%s" %
            (i, m.role_slot if m is not None else "?",
             a.army_id, a.alliance_id, name, sid,
             "%d unites" % len(a.deck.units) if len(a.deck.units)
             else "celui du temoin"))
    if n < len(gc.armies):
        log("    (attention : %d armee(s) du temoin sans joueur -> la partie "
            "attendra des joueurs en plus)" % (len(gc.armies) - n))
    cfg.game_data_gz = replay_dec.gz(cfg.game_data)
    log("    GameData LAN : %d joueur(s), %d octets gzip" %
        (n, len(cfg.game_data_gz)))
    dump_game_data(cfg)
    return True


def start_lobby_game(cfg, lb):
    """cree la partie pour TOUS les membres du salon et la leur annonce."""
    if lb.started or not lb.peers:
        return
    lb.started = True
    lb.state.lobby_status = LOBBY_GAME_STARTING
    prepare_lobby_game_data(cfg, lb)
    room = globals().get("GAME")
    if room is not None:
        # le service de partie ne doit pas demarrer tant que les DEUX joueurs
        # ne sont pas arrives : sinon le 1er client lance la simulation seul.
        room.expected_humans = len(lb.peers)
        log("    (le service de partie attendra %d joueur(s) humain(s))"
            % room.expected_humans)
    ci = game_connection_info(cfg)
    cr = mk("game_pb.CreateGameResponse")
    cr.created_game.CopyFrom(ci)
    cr.game_mode = lb.state.game_mode
    for p in list(lb.peers):
        push_front(p, "create_game_response", cr)
        # meme raison que pour leave_lobby : le vrai backend ferme le salon en
        # mode GAME_START, ce qui efface Party/CustomGameLobby cote client. Sans
        # ce message, le joueur qui revient au menu apres la partie reste dans
        # l'etat "salon" (recherche bloquee).
        n = mk("front_pb.LobbyClosedNotification")
        n.front_receiver.steam_id = peer_identity(cfg, p)[0]
        n.closure_type = 3                     # LOBBY_CLOSE_TYPE_GAME_START
        push_front(p, "lobby_closed_notification", n)
    log("    === PARTIE LAN : %r annoncee a %d client(s) : %s" %
        (ci.game_handle.game_name, len(lb.peers),
         ", ".join(peer_identity(cfg, p)[1] for p in lb.peers)))


def refresh_profile(cfg, ident=None):
    """Reconstruit le profil complet (cfg.profile) et renvoie un ProfileResponse.

    Le client demande son profil a chaque retour au menu et ouverture de
    l'editeur de deck (profile_request), et le serveur doit aussi le repousser
    apres une commande de debug. On reconstruit donc tout depuis CFG (deck
    enregistre, rang, progression, paliers de battle pass).
    """
    req = mk("front_pb.FrontServerConsumer")
    d = req.steam_login_request.steam_login_request_data
    d.player_handle.steam_id = ident[0] if ident else cfg.steam_id
    d.player_name = ident[1] if ident else cfg.player_name
    if getattr(cfg, "last_deck", None) is not None and len(cfg.last_deck.units):
        d.deck.CopyFrom(cfg.last_deck)
    build_login_response(cfg, req, ident)        # met cfg.profile a jour
    pr = mk("front_pb.ProfileResponse")
    pr.profile_data.CopyFrom(cfg.profile)
    return pr


def set_feature_flags(cfg, flags):
    """Met a jour le bitmask de deblocage du compte ET le profil en cache.

    `cfg.profile` est renvoye tel quel par profile_data() : si on ne met a jour
    que cfg.feature_flags, un profile_request ulterieur re-servirait l'ancien
    masque. Les deux copies doivent donc avancer ensemble.
    """
    old = cfg.feature_flags
    cfg.feature_flags = int(flags)
    prof = getattr(cfg, "profile", None)
    if prof is not None:
        prof.account_data.feature_flags = cfg.feature_flags
    return old


def apply_debug_command(cfg, dc):
    """Applique une commande de debug envoyee par le client.

    Le client expose une console (FrontServerIntegration.CommandDebug*) et
    ENVOIE ces commandes au serveur (front_pb.DebugCommandNotification) : c'est
    le serveur qui doit modifier l'etat du compte puis le renvoyer. On modifie
    donc CFG, l'appelant repousse un profil complet.

    Retourne une description courte de l'effet, ou None si non geree.
    """
    if dc.HasField("modify_stat_source"):
        c = dc.modify_stat_source
        t, v = c.stat.stat_type, c.value
        add = (c.action == 1)               # DEBUG_MODIFY_STAT_TYPE_ADD
        if t in (18, 19, 20):               # stats du didacticiel
            cfg.pg_wins = (cfg.pg_wins + v) if add else v
            return "stat %d -> pg_wins=%d" % (t, cfg.pg_wins)
        if t == 2:                          # XP totale (battle pass)
            ident = (cfg.steam_id, cfg.player_name)
            cur = reward_service.season_xp(cfg, ident)
            new = (cur + v) if add else v
            reward_service.set_season_xp(cfg, ident, new)
            cfg.bp_xp = new
            return "XP -> %d (etat RewardService)" % new
        if t in (0, 1):                     # parties classees
            ident = (cfg.steam_id, cfg.player_name)
            st = reward_service.state_for(cfg, ident)
            key = "games_won" if t == 0 else "games_played"
            st[key] = (int(st.get(key) or 0) + v) if add else v
            reward_service.save_state(cfg)
            return "stat %d -> %s=%d" % (t, key, st[key])
        return "stat %d non geree (valeur %d)" % (t, v)
    if dc.HasField("clear_progression"):
        cfg.pg_wins = 0
        cfg.bp_xp = 0
        ident = (cfg.steam_id, cfg.player_name)
        st = reward_service.state_for(cfg, ident)
        st.update({"season_xp": 0, "games_played": 0, "games_won": 0,
                   "mmr": None, "streak": 0, "granted_games": [],
                   "daily_quests": {}})
        reward_service.save_state(cfg)
        return "progression remise a zero (etat RewardService inclus)"
    if dc.HasField("set_feature_flag"):
        b = 1 << int(dc.set_feature_flag.feature_flag)
        set_feature_flags(cfg, cfg.feature_flags | b)
        return "feature_flags = 0x%x" % cfg.feature_flags
    if dc.HasField("clear_feature_flags"):
        set_feature_flags(cfg, 0)
        return "feature_flags = 0"
    if dc.HasField("set_external_rating"):
        cfg.rating = int(dc.set_external_rating.external_rating)
        return "note externe = %d (ligue %d %s)" % (
            cfg.rating, served_league(cfg), league_name(served_league(cfg)))
    if dc.HasField("set_matchmaking_rating"):
        cfg.rating = int(dc.set_matchmaking_rating.mmr)
        reward_service.state_for(
            cfg, (cfg.steam_id, cfg.player_name))["mmr"] = cfg.rating
        reward_service.save_state(cfg)
        return "mmr = %d (ligue %d %s)" % (
            cfg.rating, served_league(cfg), league_name(served_league(cfg)))
    if dc.HasField("clear_matchmaking_rating"):
        cfg.rating = 1500
        return "mmr = 1500 (ligue %d %s)" % (
            served_league(cfg), league_name(served_league(cfg)))
    return None


def process_front(msg, cfg, peer):
    out = []
    ctx = context_of(msg)

    def emit(field, sub=None):
        m = mk("front_pb.FrontClientConsumer")
        m.message_context.CopyFrom(ctx)
        if sub is not None:
            getattr(m, field).CopyFrom(sub)
        out.append(m)
        return m

    # ------------------------------------------------------------ 1. version
    if msg.HasField("check_client_version"):
        cc = msg.check_client_version.client_config
        log("    client_config : build=%s locale=%r dll_profile=%r" %
            (cc.client_build.build, cc.locale, cc.dll_profile.client_dll_profile))
        if cc.HasField("game_api_version"):
            cfg.game_api_major = cc.game_api_version.major
        v = mk("common_pb.VersionResponse")
        v.api_version_ok = True
        v.build_version_ok = True
        v.server_api_version.major = 1
        sub = mk("front_pb.ClientCheckVersionResponse")
        sub.front_version_response.CopyFrom(v)
        emit("version_response", sub)

    # ------------------------------------------------------------ 2. environnements
    elif msg.HasField("get_filtered_environments"):
        e = mk("common_pb.EnvironmentConfig")
        e.name = cfg.env_name
        e.front_config.name = "local-front"
        e.front_config.address = cfg.game_address
        e.front_config.port = cfg.port
        e.front_config.service_handle.handle = "front-1"
        e.front_config.min_build_version.build = "10400"
        p = e.parties.add()
        p.name = "localhost"
        p.address = cfg.game_address
        p.port = cfg.game_port
        r = mk("front_pb.GetFilteredEnvironmentsResponse")
        r.accessible_environments.append(e)
        emit("filtered_environments_response", r)

    # ------------------------------------------------------------ 3. login
    elif msg.HasField("steam_login_request"):
        req = msg.steam_login_request
        wanted_id = wanted_name = None
        if req.HasField("steam_login_request_data"):
            d = req.steam_login_request_data
            log("    login STEAM : name=%r steam_id=%d ticket=%d octets" %
                (d.player_name, d.player_handle.steam_id, len(d.steam_auth_ticket)))
            wanted_id = d.player_handle.steam_id or None
            wanted_name = d.player_name or None
            if d.player_name:
                cfg.player_name = d.player_name
            dcc = d.client_config
            if dcc.HasField("game_api_version"):
                cfg.game_api_major = dcc.game_api_version.major
                log("    game_api_version annoncee par le client : major=%d" %
                    cfg.game_api_major)
            if dcc.HasField("client_build") and dcc.client_build.build:
                cfg.client_build = dcc.client_build.build
                log("    build du client : %s" % cfg.client_build)
            if d.lobby_game_data_hash:
                cfg.lobby_game_data_hash = d.lobby_game_data_hash
                log("    lobby_game_data_hash du client : %s" %
                    cfg.lobby_game_data_hash)
        if req.HasField("dev_login_data"):
            log("    login DEV : delete_account_before_login=%s" %
                req.dev_login_data.delete_account_before_login)

        # Identite UNIQUE de ce client : indispensable des qu'il y a deux
        # clients (LAN). Le client reprend ce handle dans connect_request et
        # dans les armees, ce qui lui permet de reconnaitre son camp.
        ident = identity_for(cfg, peer, wanted_id, wanted_name)
        lr = build_login_response(cfg, msg, ident=ident)
        emit("login_response", lr)

        # ---------------------------------------------------------- version
        # Dans ce build, CheckClientVersion() (0x183E3B0A0) est du CODE MORT :
        # aucun appel direct, et aucun MethodInfo n'est cree pour lui -> le
        # client n'envoie JAMAIS check_client_version par lui-meme.
        # Or la sequence tutoriel fait WaitUntilTrue(IsVersionAcceptable)
        # (RGameTutorial01State <StartTutorialSequence>d__18, etat 4) et
        # FrontServerIntegration.IsVersionAcceptable() vaut litteralement
        #     return [this+0x90] != 0
        # Le seul ecrivain de ce champ est ProcessClientCheckVersion(), qui
        # l'alimente avec le VersionResponse recu (garde par build_version_ok).
        # Le front pousse donc ce message de sa propre initiative, au moment
        # ou le vrai serveur l'aurait fourni.
        v = mk("common_pb.VersionResponse")
        v.api_version_ok = True
        v.build_version_ok = True
        v.server_api_version.major = 1
        sub = mk("front_pb.ClientCheckVersionResponse")
        sub.front_version_response.CopyFrom(v)
        log("    version_response pousse (api_ok/build_ok) -> IsVersionAcceptable")
        emit("version_response", sub)

        # le front pousse aussi l'etat des instances de debug (visible en dev).
        # Le compte doit refleter les connexions REELLES (LAN/2v2) : annoncer 1
        # en dur faisait croire a une seule instance meme avec quatre clients.
        with FRONTS_LOCK:
            n_clients = len(FRONTS)
        di = mk("front_pb.DebugInfoUpdateNotification")
        di.connected_client_count = n_clients
        log("    debug_info_update : %d client(s) connecte(s)" % n_clients)
        emit("debug_info_update", di)

        # evenement de service : quetes du jour + progression + echeances
        # (RewardService, cf. reseau_et_steam/services/11 §7).
        se = mk("front_pb.ServiceEventNotification")
        deep_fill(se, 2)
        for q in lr.daily_quests:
            se.daily_quests.add().CopyFrom(q)
        ident_se = (lr.player_handle.player_handle.steam_id,
                    lr.player_handle.player_name)
        wruntime, _wprog = reward_service.login_weekly(CFG, ident_se)
        se.weekly_quests.add().CopyFrom(wruntime)
        if getattr(CFG, "profile", None) is not None:
            se.player_progression.CopyFrom(CFG.profile.progression)
        se.feature_flags = CFG.feature_flags
        dl = reward_service.next_deadlines()
        sei = se.service_event_information
        for key in dl:
            setattr(sei, key, dl[key])
        log("    service_event_notification : %d quete(s) du jour, %d hebdo"
            % (len(se.daily_quests), len(wruntime.quests)))
        emit("service_event_notification", se)

    # ------------------------------------------------------------ profil / decks
    elif msg.HasField("profile_request"):
        pr = refresh_profile(cfg, peer_identity(cfg, peer))
        emit("profile_response", pr)
        log("    profile_response : profil complet renvoye (deck, rang, "
            "progression, battle pass)")

    elif msg.HasField("debug_command_notification"):
        what = apply_debug_command(cfg, msg.debug_command_notification)
        log("    debug_command_notification : %s" % (what or "non geree"))
        if what:
            pr = refresh_profile(cfg, peer_identity(cfg, peer))
            emit("profile_response", pr)
            log("    -> profil complet renvoye (le client recharge son compte)")

    elif msg.HasField("save_decks_request"):
        r = msg.save_decks_request
        cfg.decks = [mk("common_pb.Deck") for _ in r.decks]
        for dst, src in zip(cfg.decks, r.decks):
            dst.CopyFrom(src)
        if r.HasField("selected_deck") and len(r.selected_deck.units):
            cfg.last_deck = mk("common_pb.Deck")
            cfg.last_deck.CopyFrom(r.selected_deck)
            log("    save_decks : %d deck(s), selection = %s"
                % (len(cfg.decks),
                   ", ".join(str(u) for u in cfg.last_deck.units)))
        resp = mk("front_pb.SaveDecksResponse")
        resp.save_ok = True
        emit("save_decks_response", resp)

    elif msg.HasField("save_deck_request"):
        r = msg.save_deck_request
        if r.HasField("deck") and len(r.deck.units):
            dk = mk("common_pb.Deck")
            dk.CopyFrom(r.deck)
            idx = r.deck_index
            while len(cfg.decks) <= idx:
                cfg.decks.append(mk("common_pb.Deck"))
            cfg.decks[idx].CopyFrom(dk)
            log("    save_deck[%d] : %s" % (idx, ", ".join(str(u) for u in dk.units)))
        resp = mk("front_pb.SaveDeckResponse")
        resp.save_ok = True
        emit("save_deck_response", resp)

    elif msg.HasField("save_selected_deck_request"):
        r = msg.save_selected_deck_request
        if r.HasField("deck") and len(r.deck.units):
            cfg.last_deck = mk("common_pb.Deck")
            cfg.last_deck.CopyFrom(r.deck)
            log("    save_selected_deck : %s"
                % ", ".join(str(u) for u in cfg.last_deck.units))
        resp = mk("front_pb.SaveDeckResponse")
        resp.save_ok = True
        emit("save_deck_response", resp)

    elif msg.HasField("update_deck"):
        log("    update_deck recu (ignore)")

    elif msg.HasField("get_game_versions"):
        # FrontServerIntegration.ProcessGameVersions (0x183E3FF00) parcourt
        # game_versions et compare game_versions[i].major a
        # client_config.game_api_version.major (32 pour ce build).
        # Si la liste est vide -> "[Front] No game API version match ... out of 0
        # applicable game server types. Cannot start games on this environment!"
        # et AUCUNE partie ne peut demarrer (tutoriel inclus).
        r = mk("front_pb.GetGameVersionsResponse")
        vc = r.game_versions.add()
        vc.major = cfg.game_api_major
        log("    get_game_versions -> jeu majeur %d annonce" % vc.major)
        emit("get_game_versions_response", r)

    # ------------------------------------------------------------ creation de partie
    elif msg.HasField("create_game_request"):
        r = msg.create_game_request
        log("    create_game_request : mode=%d matchmaking=%s custom=%s" %
            (r.game_mode, r.matchmaking_game, r.is_custom_game))
        prepare_game_data(cfg, r, peer_identity(cfg, peer))
        ci = game_connection_info(cfg)
        cr = mk("game_pb.CreateGameResponse")
        cr.created_game.CopyFrom(ci)
        cr.game_mode = r.game_mode
        emit("create_game_response", cr)

    elif msg.HasField("join_matchmaking_queue") or msg.HasField("join_matchmaking_queue_as_party"):
        as_party = msg.HasField("join_matchmaking_queue_as_party")
        req = (msg.join_matchmaking_queue_as_party if as_party
               else msg.join_matchmaking_queue)
        mode = req.game_mode or 1
        deck = None
        if not as_party and len(req.party_members):
            m0 = req.party_members[0]
            if m0.HasField("deck") and len(m0.deck.units):
                deck = m0.deck
        log("    join_matchmaking_queue : mode=%d%s%s"
            % (mode, " (escouade)" if as_party else "",
               ", deck de %d unites" % len(deck.units) if deck else ""))
        # 1) etat de file -- il DOIT porter game_mode :
        #    ProcessMatchmakingGameFound (0x183E38F70) commence par lire
        #    CurrentMatchmakingGameMode ([this+0x148], sinon [this+0x150]) et
        #    SORT SANS RIEN FAIRE si c'est 0 -- donc jamais de JoinGame.
        #    Ces deux champs ne sont ecrits que par ProcessMatchmakingQueueUpdate
        #    (0x183E38A50 : [this+0x150] <- game_mode, et [this+0x148] si
        #    [this+0x140] == 0) a partir de MatchmakingQueueUpdate.game_mode.
        q = mk("common_pb.MatchmakingQueueUpdate")
        q.in_queue = True
        q.game_found = True
        q.game_mode = mode
        q.region = 1                            # REGION_EU
        q.required_version = "0"
        q.time_entered_queue_unix_milliseconds = int(time.time() * 1000)
        emit("matchmaking_queue_update", q)
        # 2) GameData de la partie : en matchmaking le client n'envoie aucun
        #    create_game_request, c'est le serveur qui fournit tout (dont les
        #    armees : le joueur + l'IA du mode).
        cr = mk("game_pb.CreateGameRequest")
        cr.game_mode = mode
        cr.matchmaking_game = True
        if deck is not None:
            cfg.last_deck = deck
        cfg.match_mode = mode
        prepare_game_data(cfg, cr, peer_identity(cfg, peer))
        # 3) la partie est "trouvee" : le client va s'y connecter
        found = mk("front_pb.MatchmakingGameFoundNotification")
        found.created_game.CopyFrom(game_connection_info(cfg, "lan-match"))
        emit("matchmaking_game_found_notification", found)
        log("    partie de matchmaking annoncee : mode=%d -> %r"
            % (mode, game_connection_info(cfg, "lan-match").game_handle.game_name))

    elif msg.HasField("leave_matchmaking_queue"):
        q = mk("common_pb.MatchmakingQueueUpdate")
        q.in_queue = False
        emit("matchmaking_queue_update", q)

    # ------------------------------------------------------------ salons
    elif msg.HasField("create_lobby_request"):
        req = msg.create_lobby_request
        lb = joinable_lobby(peer, req.game_mode)
        # Le client peut demander un autre salon sans avoir envoye
        # leave_lobby (changement de mode direct, reconnexion) : le detacher
        # de l'ancien AVANT de le compter dans le nouveau.
        detach_from_previous_lobby(cfg, peer, keep=lb)
        if lb is not None:
            # ---------------------------------------------- 2e client LAN
            # Aucune invitation n'est necessaire (Steam n'est pas implique) :
            # le deuxieme client qui demande un salon au meme mode rejoint
            # celui deja ouvert. L'hote l'apprend par lobby_state_notification.
            handle = landing_claim(cfg, peer, req)
            used = set(m.player_handle.player_handle.steam_id
                       for m in lb.state.members)
            if handle.player_handle.steam_id in used:
                # meme identite Steam que l'hote (2 instances, meme emulateur) :
                # on prend l'identite distincte attribuee au login
                handle = ph_with_name(*peer_identity(cfg, peer))
                log("    (steam_id identique a l'hote : identite de login "
                    "%r (%d) utilisee)" %
                    (handle.player_name, handle.player_handle.steam_id))
            lb.add(peer, handle, req)
            LOBBIES[peer] = lb
            bind_lobby(peer, lb, handle)
            log("    create_lobby_request : mode=%d -> REJOINT le salon de %r "
                "(%d/%d joueurs, statut=%d)" %
                (lb.state.game_mode, lb.claims[lb.host].player_name,
                 len(lb.peers), lb.size(), lb.state.lobby_status))
            lobby_broadcast(cfg, lb, exclude=peer)     # l'hote voit arriver
            r = mk("front_pb.CreateLobbyResponse")
            r.lobby_state.CopyFrom(lobby_notification(
                lb.state, lobby_receiver(cfg, lb, peer)))
            emit("create_lobby_response", r)
        else:
            ls = new_lobby_state(cfg, req, peer)
            lb = Lobby(peer, ls)
            lb.claims[peer] = copy_handle(ls.host_handle)
            LOBBIES[peer] = lb
            bind_lobby(peer, lb, ls.host_handle)
            log("    create_lobby_request : mode=%d host=%r -> salon cree "
                "(%d joueur(s) max, statut OPEN, droits renseignes)" %
                (ls.game_mode, ls.host_handle.player_name, lb.size()))
            r = mk("front_pb.CreateLobbyResponse")
            r.lobby_state.CopyFrom(lobby_notification(
                ls, lobby_receiver(cfg, lb, peer)))
            emit("create_lobby_response", r)

    elif msg.HasField("update_lobby_state_request"):
        req = msg.update_lobby_state_request
        lb = LOBBIES.get(peer)
        kinds = []
        start_now = False
        for a in req.update_actions:
            k = lobby_action_kind(a)
            kinds.append(k)
            if lb is None:
                continue
            if k == "leave_lobby":
                lb.drop(peer)
                LOBBIES.pop(peer, None)
                if FRONTS.get(peer) is not None:
                    FRONTS[peer].lobby = None
                if not lb.peers:
                    LOBBIES.pop(lb.host, None)
                    log("    salon dissous (plus aucun joueur)")
                else:
                    lobby_broadcast(cfg, lb)
                    log("    joueur parti -> %d joueur(s) restant(s), hote=%r"
                        % (len(lb.peers), lb.claims[lb.host].player_name))
                lb = None      # la reponse au partant reste vide (comme avant)
            elif k == "change_mode":
                new_mode = a.change_mode.new_mode
                new_size = LOBBY_SIZE.get(new_mode, 2)
                if len(lb.peers) > new_size:
                    # Un salon 2v2 a 3-4 joueurs ne peut pas passer en 1v1 :
                    # sinon on se retrouve avec un "1v1" a 3 joueurs et un
                    # GameData incoherent. On garde le mode courant ; la
                    # reponse renvoie l'etat inchange au client.
                    log("    change_mode refuse : %d joueur(s) pour un mode "
                        "a %d place(s)" % (len(lb.peers), new_size))
                else:
                    lb.state.game_mode = new_mode
                    lb.state.lobby_status = (LOBBY_OPEN if lb.free_slots()
                                             else LOBBY_FULL)
            elif k == "update_member":
                # Changement de role / de slot (equipe en 2v2) ou echange de
                # deux joueurs. Le client envoie cette action depuis l'ecran du
                # salon ; sans traitement, l'UI change mais l'etat serveur
                # reste sur l'ancienne disposition (et le GameData part avec
                # les mauvais camps). `role_slot` est le slot CIBLE et
                # `swap_with_player` l'occupant a echanger : ne pas affecter
                # role_slot avant l'echange, sinon les deux membres se
                # retrouvent sur le meme slot.
                d = a.update_member
                sid = d.player_to_change.player_handle.steam_id
                i = member_index_by_steam_id(lb, sid)
                if i >= 0:
                    m = lb.state.members[i]
                    if d.HasField("role"):
                        m.lobby_role = d.role
                    swapped = False
                    if d.HasField("swap_with_player"):
                        j = member_index_by_steam_id(
                            lb, d.swap_with_player.player_handle.steam_id)
                        if j >= 0 and j != i:
                            other = lb.state.members[j]
                            m.role_slot, other.role_slot = (other.role_slot,
                                                            m.role_slot)
                            m.lobby_role, other.lobby_role = (other.lobby_role,
                                                              m.lobby_role)
                            swapped = True
                    if d.HasField("role_slot") and not swapped:
                        # Le client envoie le slot cible ; si un autre membre
                        # l'occupe deja, on l'echange pour ne jamais avoir
                        # deux membres sur le meme slot (l'UI 2v2 perdait
                        # l'hote quand le drag-and-drop envoyait role_slot=1
                        # ET swap_with_player=Invite1 deja en slot 1).
                        for k, other in enumerate(lb.state.members):
                            if k != i and other.role_slot == d.role_slot:
                                other.role_slot = m.role_slot
                                break
                        m.role_slot = d.role_slot
                    refresh_host_flags(lb)
                    log("    update_member : %r role=%s slot=%d%s" %
                        (m.player_handle.player_name, m.lobby_role,
                         m.role_slot,
                         " (echange avec %r)" %
                         d.swap_with_player.player_name
                         if d.HasField("swap_with_player") else ""))
            elif k == "promote_host":
                # Transfert d'hote : le nouveau host doit etre un membre du
                # salon ; on met a jour host_handle ET les drapeaux is_host,
                # sinon le client affiche deux hotes (ou aucun).
                h = a.promote_host.new_host
                target = peer_of_member(lb, h.player_handle.steam_id)
                if target is not None and target != lb.host:
                    lb.host = target
                    claim = lb.claims.get(target)
                    lb.state.host_handle.CopyFrom(claim if claim is not None
                                                  else h)
                    refresh_host_flags(lb)
                    log("    promote_host : %r devient hote" %
                        lb.state.host_handle.player_name)
                else:
                    log("    promote_host : cible inconnue (steam_id=%d)" %
                        h.player_handle.steam_id)
            elif k == "kick_member":
                # Expulsion : seul l'hote peut exclure. Le client exclu doit
                # recevoir LOBBY_CLOSE_TYPE_KICKED pour sortir de l'ecran du
                # salon ; les autres recoivent le nouvel etat.
                h = a.kick_member.player_handle
                target = peer_of_member(lb, h.player_handle.steam_id)
                if peer != lb.host:
                    log("    kick_member refuse : %r n'est pas l'hote" % peer)
                elif target is None or target == peer:
                    log("    kick_member : cible inconnue (steam_id=%d)" %
                        h.player_handle.steam_id)
                else:
                    name = lb.claims.get(target)
                    lb.drop(target)
                    LOBBIES.pop(target, None)
                    ts = FRONTS.get(target)
                    if ts is not None:
                        ts.lobby = None
                    # Le membre exclu ne doit pas rester dans le groupe.
                    with PARTIES_LOCK:
                        in_party = target in PARTY_OF
                        is_party_leader = PARTY_OF.get(target) == target
                    if in_party:
                        if is_party_leader:
                            pm = party_disband(target)
                            notify_party_disbanded(cfg, pm)
                        else:
                            party_remove(target)
                            notify_party_disbanded_one(cfg, target)
                    n = mk("front_pb.LobbyClosedNotification")
                    n.front_receiver.steam_id = receiver_id(cfg, target)
                    n.closure_type = 2             # LOBBY_CLOSE_TYPE_KICKED
                    push_front(target, "lobby_closed_notification", n)
                    log("    kick_member : %r exclu du salon (KICKED)" %
                        (name.player_name if name is not None else target))
            elif k == "ready_to_start":
                d = a.ready_to_start.deck
                if len(d.units):
                    lb.decks[peer] = d
                if lb.state.lobby_status < LOBBY_READY_TO_START:
                    lb.state.lobby_status = LOBBY_READY_TO_START
            elif k == "start_game":
                d = a.start_game.deck
                if len(d.units):
                    lb.decks[peer] = d
                lb.state.lobby_status = LOBBY_GAME_STARTING
                start_now = True
            elif k == "update_cosmetics":
                i = lb.index_of(peer)
                if 0 <= i < len(lb.state.members):
                    c = a.update_cosmetics
                    lb.state.members[i].banner_id = c.banner_id
                    lb.state.members[i].portrait_id = c.portrait_id
        log("    update_lobby_state_request : actions=%s -> %s" %
            (kinds or ["aucune"],
             ("salon statut=%d, %d membre(s), %d deck(s)"
              % (lb.state.lobby_status, len(lb.state.members), len(lb.decks)))
             if lb is not None else "aucun salon"))
        r = mk("front_pb.UpdateLobbyStateResponse")
        if lb is not None:
            r.current_state.CopyFrom(lobby_notification(
                lb.state, lobby_receiver(cfg, lb, peer)))
        else:
            deep_fill(r, 6)
        emit("update_lobby_state_response", r)
        if lb is None and "leave_lobby" in kinds:
            # ------------------------------------------- sortie du salon
            # ProcessUpdateLobbyStateResponse (0x183E485F0) ne fait QUE
            # remplacer le lobby_state : il n'efface ni Party (+0x178) ni
            # CustomGameLobby (+0x190). C'est ProcessLobbyClosedNotification
            # (0x183E48AD0) qui les remet a zero ET qui rappelle
            # UpdateMatchmakingStatus(NULL) : sans lui le client reste bloque
            # "en recherche" apres avoir annule un salon personnalise.
            n = mk("front_pb.LobbyClosedNotification")
            pid, _ = peer_identity(cfg, peer)
            n.front_receiver.steam_id = pid
            n.closure_type = 1                 # LOBBY_CLOSE_TYPE_DISBANDED
            emit("lobby_closed_notification", n)
            log("    lobby_closed_notification (DISBANDED) -> le client sort "
                "vraiment du salon et remet le statut de recherche a zero")
        if lb is not None:
            lobby_broadcast(cfg, lb, exclude=peer)
            if start_now:
                start_lobby_game(cfg, lb)

    # ------------------------------------------------------------ divers : acquittements
    elif msg.HasField("clear_last_game_conn_info_request"):
        emit("clear_last_game_conn_info_response", mk("front_pb.ClearLastGameConnectionInfoResponse"))
    elif msg.HasField("validate_judge_login_request"):
        emit("validate_judge_login_response", mk("common_pb.ValidateJudgeLoginResponse"))
    elif msg.HasField("judge_pay_request"):
        emit("judge_pay_response", mk("common_pb.JudgePayResponse"))
    elif msg.HasField("reconcile_progression_request"):
        # Reconciliation (RewardService, contrat §6) : rafraichit les evenements
        # temporels (quisotines journalieres, login quotidien) puis renvoie la
        # progression COMPLETE. On reconstruit donc le profil depuis CFG.
        ident = peer_identity(cfg, peer)
        pr = refresh_profile(cfg, ident)
        r = mk("common_pb.ReconcileProgressionResponse")
        deep_fill(r, 6)
        r.player_progression.CopyFrom(pr.profile_data.progression)
        r.feature_flags = cfg.feature_flags
        log("    reconcile_progression -> player_progression complete "
            "(quetes %d, feature_flags=0x%x)"
            % (len(r.player_progression.daily_quests), cfg.feature_flags))
        emit("reconcile_progression_response", r)
    elif msg.HasField("save_cosmetic_loadout_request"):
        # Le client envoie UN slot a la fois (mesure :
        # `save_cosmetic_loadout_request { cosmetic_loadout { emote_3 { id: 134 }
        # } }`) ; il n'attend AUCUNE reponse (le cas 36 de ProcessMessage tombe
        # sur le handler par defaut). On FUSIONNE donc dans le loadout persiste,
        # puis on l'ecrit sur disque : c'est ce qui permet de re-servir la
        # selection au prochain login (voir build_login_response).
        req = msg.save_cosmetic_loadout_request
        saved = cosmetic_state_for(cfg, peer_identity(cfg, peer))
        updated = []
        for slot in COSMETIC_SLOTS:
            if not req.cosmetic_loadout.HasField(slot):
                continue
            cid = int(getattr(req.cosmetic_loadout, slot).id)
            if cid > 0:
                saved[slot] = cid
            else:
                saved.pop(slot, None)
            updated.append("%s=%d" % (slot, cid))
        if updated:
            save_cosmetic_state(ensure_cosmetic_state(cfg))
            log("    save_cosmetic_loadout_request : %s (persiste)"
                % ", ".join(updated))
        else:
            log("    save_cosmetic_loadout_request : aucun slot modifie")
    elif msg.HasField("invite_player_to_party_request"):
        req = msg.invite_player_to_party_request
        me = ph_with_name(*peer_identity(cfg, peer))
        party_type = req.party_type if req.HasField("party_type") else 3
        r = mk("front_pb.InvitePlayerToPartyResponse")
        r.player_handle.CopyFrom(me)
        r.expiry_time_unix_milliseconds = int((time.time() + 60) * 1000)
        r.automated_acceptance = True
        r.party_type = party_type
        emit("invite_player_to_party_response", r)
        target = target_of_invite(cfg, peer, req.player_handle.steam_id)
        if target is None:
            log("    invitation vers %d : aucun AUTRE client connecte -> "
                "rien a transmettre (lancez le 2e client)" %
                req.player_handle.steam_id)
        else:
            INVITES[target] = (peer, req)
            n = mk("front_pb.PartyInviteRequestNotification")
            n.player_handle.CopyFrom(me)
            n.expiry_time_unix_milliseconds = r.expiry_time_unix_milliseconds
            n.front_receiver.steam_id = receiver_id(cfg, target)
            n.party_type = party_type
            if req.HasField("game_mode"):
                n.game_mode = req.game_mode
            push_front(target, "party_invite_request_notification", n)
            log("    invitation transmise au 2e client (%s : %r)" %
                (target, peer_identity(cfg, target)[1]))
    elif msg.HasField("cancel_invite_to_party_request"):
        req = msg.cancel_invite_to_party_request
        emit("cancel_invite_to_party_response", mk("front_pb.CancelInviteToPartyResponse"))
        for p, (h, _r) in list(INVITES.items()):
            if h == peer:
                INVITES.pop(p, None)
                u = mk("front_pb.PartyInviteUpdateNotification")
                u.player_handle.CopyFrom(ph_with_name(*peer_identity(cfg, peer)))
                u.invite_state = 2                 # PARTY_INVITE_STATE_CANCELED
                u.front_receiver.steam_id = receiver_id(cfg, p)
                push_front(p, "party_invite_update_notification", u)
                log("    invitation annulee (transmise au 2e client)")
    elif msg.HasField("party_invite_reply_request"):
        req = msg.party_invite_reply_request
        leader_id = req.party_leader_handle.steam_id
        inv = INVITES.pop(peer, None)
        host = inv[0] if inv is not None else None
        if host is None:
            for h, s in list(FRONTS.items()):
                if s.steam_id == leader_id or (
                        s.claimed is not None
                        and s.claimed.player_handle.steam_id == leader_id):
                    host = h
                    break
        if host is None and leader_id == 0:
            host = other_front(peer)
        party_type = req.party_type if req.HasField("party_type") else 3
        r = mk("front_pb.PartyInviteReplyResponse")
        ok = bool(req.accepted) and host is not None and host in FRONTS
        r.inParty = ok
        r.party_type = party_type
        if ok:
            leader, ordered = party_join(host, peer)
            r.inviter.CopyFrom(ph_with_name(*peer_identity(cfg, host)))
            for p in ordered:
                if p in FRONTS:
                    r.members.add().CopyFrom(ph_with_name(*peer_identity(cfg, p)))
            log("    groupe : %d membre(s), chef=%r" %
                (len(ordered), peer_identity(cfg, leader)[1]))
        emit("party_invite_reply_response", r)
        if not ok:
            log("    invitation %s%s" %
                ("acceptee mais l'hote n'est plus connecte"
                 if req.accepted else "refusee", ""))
            return out
        log("    invitation acceptee : %r entre dans le groupe de %r" %
            (peer_identity(cfg, peer)[1], peer_identity(cfg, host)[1]))
        u = mk("front_pb.PartyInviteUpdateNotification")
        u.player_handle.CopyFrom(ph_with_name(*peer_identity(cfg, peer)))
        u.invite_state = 0                         # PARTY_INVITE_STATE_ACCEPTED
        u.front_receiver.steam_id = receiver_id(cfg, host)
        u.party_leader.CopyFrom(ph_with_name(*peer_identity(cfg, host)))
        u.party_type = party_type
        push_front(host, "party_invite_update_notification", u)
        lb = LOBBIES.get(host)
        if lb is not None and not lb.started and peer not in lb.peers:
            lb.add(peer, claim_or_identity(cfg, peer))
            bind_lobby(peer, lb, claim_or_identity(cfg, peer))
            lobby_broadcast(cfg, lb)
            log("    salon de l'hote : %d/%d joueur(s), statut=%d" %
                (len(lb.peers), lb.size(), lb.state.lobby_status))
        elif lb is None:
            log("    (l'hote n'a pas de salon ouvert : le groupe est cree, "
                "il peut ouvrir une 'Partie personnalisee')")
    elif msg.HasField("disband_party_notification"):
        members = party_disband(peer)
        if not members:
            log("    disband_party_notification (aucun groupe suivi)")
        else:
            n = notify_party_disbanded(cfg, members, except_peer=peer)
            log("    disband_party_notification : groupe de %d membre(s), "
                "%d notifie(s)" % (len(members), n))
    elif msg.HasField("update_in_game_status_notification"):
        in_game = msg.update_in_game_status_notification.in_game
        log("    in_game=%s" % in_game)
        if not in_game:
            # ------------------------------------------------ fin de la recherche
            # Le client ne quitte JAMAIS la file de matchmaking de lui-meme :
            # aucun leave_matchmaking_queue n'apparait dans nos journaux, meme
            # apres une partie. Resultat observe : de retour au menu, le
            # panneau "recherche de partie" est toujours la, chrono compris, et
            # le jeu refuse de relancer une autre partie.
            #
            # Ce notification (in_game=False) est le signal "je suis revenu au
            # menu" : on en profite pour vider la file. Cote client,
            # FrontServerIntegration.ProcessMatchmakingQueueUpdate
            # (0x183E38A50) prend la branche in_queue=0 / game_found=0 ->
            # UpdateMatchmakingStatus(NULL) (0x183E35CD0) => statut 0 (idle) et,
            # si la connexion de partie est terminee, EnterMainMenu().
            q = mk("common_pb.MatchmakingQueueUpdate")
            q.in_queue = False
            q.game_found = False
            emit("matchmaking_queue_update", q)
            log("    file de matchmaking videe (in_queue=false) pour le retour "
                "au menu")
    elif msg.HasField("sent_rich_presence_join_request_notification"):
        n = msg.sent_rich_presence_join_request_notification
        log("    rich presence join request (ami %d) : quelqu'un veut "
            "rejoindre" % n.player_handle.steam_id)
        add_other_client_to_lobby(cfg, peer, "demande de rejoindre")
    elif msg.HasField("tutorial_part_complete_notification"):
        n = msg.tutorial_part_complete_notification
        # Le message original utilise `oneof tutorial_part` (champs 10 et 11),
        # mais le .proto extrait les declare en `optional` : WhichOneof leve
        # ValueError et seul HasField est fiable. C'est ce qui faisait loguer
        # "part=(?)" et laissait feature_flags bloque a sa valeur de lancement.
        try:
            part = n.WhichOneof("tutorial_part")
        except ValueError:
            part = None
        if part is None:
            if n.HasField("tutorial_01_complete"):
                part = "tutorial_01_complete"
            elif n.HasField("tutorial_02_complete"):
                part = "tutorial_02_complete"
        bits = {"tutorial_01_complete": 0x2,   # Tutorial01Complete
                "tutorial_02_complete": 0x4}   # Tutorial02Complete
        if part not in bits:
            log("    tutorial part complete : partie inconnue (%s)" % desc(n))
        else:
            # Fin du didacticiel 2 = fin du FTUE. On ajoute 0x1
            # (ProvingGroundsComplete) et 0x8 (OnboardingExperienceComplete) :
            # dans ce build AccountService.IsFeatureUnlocked(...) est compile
            # en `flags & 1` (cf. README, section feature flags) et ne teste
            # QUE le bit 0, quel que soit le GameFeatureFlags demande. Sans
            # lui, le menu conserve les tuiles 2v2 / parties personnalisees
            # verrouillees meme apres les deux didacticiels.
            new = cfg.feature_flags | bits[part]
            if part == "tutorial_02_complete":
                new |= 0x1 | 0x8
            old = set_feature_flags(cfg, new)
            log("    tutorial part complete : %s -> feature_flags 0x%x -> 0x%x"
                % (part, old, cfg.feature_flags))
    elif msg.HasField("survey_1_criteria_met_notification"):
        log("    survey 1 criteria met")
    elif msg.HasField("report_pay_notification"):
        log("    report_pay_notification")
    elif msg.HasField("bi_client_telemetry_notification"):
        pass                                    # telemetrie : ignoree
    else:
        log("    !! message non gere :", desc(msg))
        m = mk("front_pb.FrontClientConsumer")
        m.message_context.CopyFrom(ctx)
        m.error = 0                             # ERROR_OK
        out.append(m)

    return out


def front_disconnected(cfg, peer):
    """nettoyage quand une connexion front se ferme (client quitte/erreur)."""
    s = FRONTS.pop(peer, None)
    if s is not None:
        s.closed = True
        s.out.put(None)
    # Le groupe est netoye AVANT le salon : sans cela, un chef de groupe qui
    # se deconnecte laisse les autres membres avec un Party fantome (le client
    # ne le vide que sur PartyDisbandedNotification).
    leader = PARTY_OF.get(peer)
    if leader == peer:
        members = party_disband(peer)
        if members:
            n = notify_party_disbanded(cfg, members, except_peer=peer)
            log("    groupe dissous (chef deconnecte), %d membre(s) notifie(s)"
                % n)
    elif leader is not None:
        party_remove(peer)
    lb = LOBBIES.get(peer)
    if lb is None:
        return
    LOBBIES.pop(peer, None)
    lb.drop(peer)
    if not lb.peers:
        LOBBIES.pop(lb.host, None)
        log("    salon dissous (connexion fermee)")
        return
    if lb.started:
        return
    lb.state.lobby_status = min(lb.state.lobby_status, LOBBY_READY_TO_START)
    lobby_broadcast(cfg, lb)
    log("    salon : %d joueur(s) restant(s) apres deconnexion"
        % len(lb.peers))


class FrontServicer(front_grpc.FrontServiceServicer):
    def FrontConnection(self, request_iterator, context):
        peer = next_conn_key(context.peer())
        sess = FrontSession(peer)
        with FRONTS_LOCK:
            FRONTS[peer] = sess
        log("=== FrontConnection ouverte  (peer=%s)" % peer)

        # Le flux est lu dans un THREAD pour que le generateur puisse aussi
        # envoyer les messages pousses par les AUTRES clients (file `out`).
        def reader():
            try:
                for msg in request_iterator:
                    msg = tap_mod.apply("in", msg, peer)
                    if msg is None:
                        continue
                    if tap_mod.enabled():
                        tap_mod.record("in", msg, peer)
                    log("<<<", desc(msg))
                    try:
                        for r in process_front(msg, CFG, peer):
                            sess.out.put(r)
                    except Exception:
                        log("!!! erreur traitement message front :\n" +
                            traceback.format_exc())
            except grpc.RpcError as e:
                # grpc.RpcError (classe de base levee par _raise_rpc_error
                # quand le client coupe le flux) n'a PAS de methode .code() :
                # un e.code() ici tuait la connexion avec un AttributeError au
                # lieu de simplement tracer sa fermeture.
                code = getattr(e, "code", None)
                log("--- flux ferme par le client (%s)" %
                    (code() if callable(code) else repr(e)))
            except Exception:
                log("!!! erreur FrontConnection :\n" + traceback.format_exc())
            finally:
                sess.closed = True
                sess.out.put(None)

        threading.Thread(target=reader, name="front-%s" % peer,
                         daemon=True).start()
        try:
            while True:
                r = sess.out.get()
                if r is None:
                    break
                r = tap_mod.apply("out", r, peer)
                if r is None:
                    continue
                if tap_mod.enabled():
                    tap_mod.record("out", r, peer)
                log(">>>", desc(r))
                yield r
        finally:
            front_disconnected(CFG, peer)
            log("=== FrontConnection fermee  (peer=%s)" % peer)


class DiscoveryServicer(disc_grpc.DiscoveryServiceServicer):
    def DiscoveryConnection(self, request_iterator, context):
        log("=== DiscoveryConnection ouverte  (peer=%s)" % context.peer())
        try:
            for msg in request_iterator:
                msg = tap_mod.apply("in", msg, context.peer())
                if msg is None:
                    continue
                if tap_mod.enabled():
                    tap_mod.record("in", msg, context.peer())
                log("<<<", desc(msg))
                if msg.HasField("get_environments_request"):
                    e = mk("common_pb.EnvironmentConfig")
                    e.name = CFG.env_name
                    e.front_config.name = "local-front"
                    e.front_config.address = CFG.game_address
                    e.front_config.port = CFG.port
                    r = mk("discovery_pb.DiscoveryClientConsumer")
                    r.message_context.CopyFrom(context_of(msg))
                    r.get_environments_response.environments.append(e)
                    r = tap_mod.apply("out", r, context.peer())
                    if r is None:
                        continue
                    if tap_mod.enabled():
                        tap_mod.record("out", r, context.peer())
                    log(">>>", desc(r))
                    yield r
        except grpc.RpcError as e:
            code = getattr(e, "code", None)
            log("--- DiscoveryConnection : flux ferme (%s)" %
                (code() if callable(code) else repr(e)))
        except Exception:
            log("!!! erreur DiscoveryConnection :\n" + traceback.format_exc())
        log("=== DiscoveryConnection fermee")


# ===========================================================================
#  Service de PARTIE (GameService.GameConnection)
# ===========================================================================
#  Architecture reelle du jeu (verifiee dans le binaire) :
#
#   * le client se connecte au serveur de partie (adresse/port recus dans
#     CreateGameResponse), envoie connect_request, join_game, ready_to_play ;
#   * le serveur renvoie joined_game { game_data_encoded = gzip(GameData) }.
#     C'est LA source de la configuration de jeu : le client n'en a pas.
#   * ensuite le serveur pousse, frame par frame, des InputActions compresses
#     (input_actions_encoded = gzip(protobuf InputActions)). Le client rejoue la
#     simulation en lockstep local : la simulation tourne DONC chez le client.
#
#  Consequence : un serveur "miroir" suffit a faire tourner une vraie partie.
#  Il collecte les actions de chaque joueur et les rediffuse a tous : c'est un
#  serveur de relais lockstep. Les replays montrent la cadence reelle : 20 fps.
#
#  C'est ce qui rend le multijoueur LAN possible sans le moindre serveur Uncapped.

GAME = None          # la partie courante (GameRoom), creee dans main()


class GameSession:
    """un participant : une connexion GameConnection = un joueur (ou un IA hote)"""

    def __init__(self, peer):
        self.peer = peer
        self.out = queue.Queue()        # GameClientConsumer a envoyer
        self.player_handle = None       # common_pb.PlayerGameHandle du connect_request
        self.game_handle = None         # common_pb.GameHandle du join_game
        self.pending = []               # InputAction recus, publies au frame suivant
        self.ready = False
        self.closed = False
        self.n_frames = 0
        self.is_ai = False              # connexion d'une IA (ai_player_conn_info)
        self.ai_sent = False            # assignations IA deja envoyees
        self.ai_seq = 0                 # dernier sequence_id d'assignation IA
        self.started = False            # game_started deja envoye a CE participant
        self.ctx = None                 # message_context du dernier message recu

    def take_pending(self):
        acts, self.pending = self.pending, []
        return acts


class GameRoom:
    """la partie en cours. Une seule a la fois : suffisant pour le FTUE et le LAN."""

    def __init__(self, cfg):
        self.cfg = cfg
        self.lock = threading.Lock()
        self.sessions = []
        self.frame = 0
        self.thread = None
        self.ev = None
        self.started = False            # partie lancee (game_started envoye)
        # Trames deja publiees (bytes InputActions, index = numero de frame).
        # Elles permettent de rattraper une session qui se connecte apres le
        # demarrage (l'hote IA arrive souvent 2 a 5 s apres le joueur humain)
        # au lieu de lui faire rater les create_entity du debut de partie.
        self.history = []
        # nombre de joueurs humains ATTENDUS avant de lancer (0 = des que tous
        # les humains connectes sont prets). Renseigne par salon LAN : sans ca,
        # le 1er client qui se declare pret lancait la partie AVANT que le 2e
        # client ne se connecte au service de partie.
        self.expected_humans = 0
        # Un hote IA s'est-il connecte puis deconnecte AVANT la frame 0 ?
        # Dans ce cas il ne faut plus l'attendre : le client resterait bloque
        # sur l'ecran de chargement (cf. maybe_start).
        self.ai_lost = False
        # Timer du demarrage differe (delai de prechargement ou grace IA).
        self.start_timer = None

    def add(self, s):
        with self.lock:
            if s not in self.sessions:
                self.sessions.append(s)

    def remove(self, s):
        lost_ai = False
        with self.lock:
            if s in self.sessions:
                self.sessions.remove(s)
            if s.is_ai and not self.started:
                self.ai_lost = True
                lost_ai = True
        if lost_ai:
            log("    IA : hote deconnecte avant la frame 0 -> on ne l'attend plus")
            self.maybe_start("hote IA deconnecte")

    def reset_if_empty(self):
        """nouvelle partie : on repart de la frame 0, mais seulement si personne
        n'est deja connecte (sinon on casserait une partie LAN en cours)."""
        with self.lock:
            if self.sessions:
                return False
        self.halt()
        self.frame = 0
        self.started = False
        self.expected_humans = 0
        self.history = []
        self.ai_lost = False
        return True

    def attach_late_session(self, s):
        """Rattrape une session qui arrive apres le demarrage.

        L'hote IA ouvre sa GameConnection apres le joueur humain : sans
        rattrapage il demarre sa simulation a la frame courante et ne voit
        jamais les actions deja publiees (dans le tutoriel 2, les 113
        create_entity scriptes des frames 41-42). On lui envoie donc
        game_started puis toutes les trames 0..frame-1 avant de l'ajouter
        aux destinataires des trames suivantes.
        """
        with self.lock:
            # Deja demarree : soit elle a recu les trames en direct depuis la
            # frame 0 (broadcast_started), soit le rattrapage a deja eu lieu.
            # Rejouer l'historique une 2e fois la desynchroniserait.
            if s.started:
                return 0
            if s not in self.sessions:
                self.sessions.append(s)
            s.ready = True
            if not s.started:
                m = mk("game_pb.GameClientConsumer")
                if s.ctx is not None:
                    m.message_context.CopyFrom(s.ctx)
                gs = mk("game_pb.GameStarted")
                if s.game_handle is not None:
                    gs.game_handle.CopyFrom(s.game_handle)
                gs.server_state = 1                     # SIMULATING
                m.game_started.CopyFrom(gs)
                s.out.put(m)
                s.started = True
            for raw in self.history:
                wrap = mk("game_pb.GameClientConsumer")
                wrap.input_actions_encoded.input_actions = raw
                s.out.put(wrap)
            return len(self.history)

    def human_state(self):
        """'ready' (tous les joueurs humains attendus sont prets), 'waiting'
        (il en manque un) ou 'none' (aucun joueur humain connecte : partie
        100% IA)."""
        with self.lock:
            humans = [s for s in self.sessions if not s.is_ai and not s.closed]
            need = self.expected_humans
        if not humans:
            return "waiting" if need else "none"
        if need and len(humans) < need:
            return "waiting"
        return "ready" if all(s.ready for s in humans) else "waiting"

    def ai_state(self):
        """Etat des hotes IA attendus dans le GameData servi.

        Le serveur ne doit PAS lancer la simulation avant que l'hote IA soit
        pret : l'hote IA est un participant a part entiere et le vrai serveur
        attend tout le monde avant la frame 0. Demarrer sans lui oblige a lui
        rejouer l'historique ; ce rattrapage fonctionne pour une premiere
        partie, mais dans une deuxieme partie de la meme session l'IA garde
        l'etat natif de la partie precedente et le rejeu la fait deraper
        (aiprogram.dll+0xe383). Renvoie 'ready', 'waiting' ou 'none'.
        """
        need = len(ai_armies(self.cfg))
        if not need:
            return "none"
        with self.lock:
            ais = [s for s in self.sessions if s.is_ai and not s.closed]
        if len(ais) < need:
            return "waiting"
        return "ready" if all(s.ready for s in ais) else "waiting"

    def maybe_start(self, why="ready_to_play"):
        """Lance la frame 0 des que les participants attendus sont prets.

        L'hote IA est attendu, mais avec une soupape : s'il ne s'est jamais
        connecte on lui laisse `ai_grace_ms` ; s'il s'est deconnecte avant la
        frame 0 on demarre tout de suite (attach_late_session le rattrapera
        s'il revient). Sans ca, un hote IA qui ferme sa connexion pendant le
        chargement du joueur laisse le client bloque sur l'ecran de
        chargement : 24/10, IA partie a 04:42:09, joueur pret a 04:42:23,
        plus personne pour lancer la partie.
        """
        if self.started:
            return
        etat_h = self.human_state()
        if etat_h == "waiting":
            log("    demarrage (%s) : en ATTENTE du joueur humain "
                "(le sim ne doit pas demarrer sans lui)" % why)
            return
        etat_ia = self.ai_state()
        if etat_ia != "waiting":
            self.schedule_start(why, etat_h, etat_ia)
            return
        if self.ai_lost:
            log("    demarrage (%s) : hote IA absent (deconnecte avant la "
                "frame 0) -> on demarre, il sera rattrape a sa reconnexion"
                % why)
            self.schedule_start(why, etat_h, "absent")
            return
        grace = int(getattr(self.cfg, "ai_grace_ms", 0) or 0)
        if grace <= 0:
            # Ancien comportement : attendre l'hote IA sans limite.
            log("    demarrage (%s) : en ATTENTE de l'hote IA "
                "(le sim ne doit pas demarrer sans lui)" % why)
            return
        if self.start_timer is not None and self.start_timer.is_alive():
            return
        log("    demarrage (%s) : en ATTENTE de l'hote IA (grace de %d ms)"
            % (why, grace))
        self.start_timer = threading.Timer(grace / 1000.0,
                                           self._ai_grace_expired)
        self.start_timer.daemon = True
        self.start_timer.start()

    def _ai_grace_expired(self):
        if self.started or self.human_state() == "waiting":
            return
        etat_ia = self.ai_state()
        log("    demarrage : grace IA expiree (IA=%s) -> game_started sans "
            "l'hote IA ; rattrapage s'il se connecte plus tard" % etat_ia)
        self.schedule_start("grace IA expiree", self.human_state(), etat_ia)

    def schedule_start(self, why, etat_h, etat_ia):
        """Envoie game_started apres `start_delay_ms` (prechargement client)."""
        delay = int(getattr(self.cfg, "start_delay_ms", 0) or 0)
        if self.start_timer is not None:
            self.start_timer.cancel()
            self.start_timer = None
        if delay > 0:
            log("    %s (humains=%s, IA=%s) -> game_started dans %d ms "
                "(prechargement des prefabs cote client)"
                % (why, etat_h, etat_ia, delay))
            self.start_timer = threading.Timer(delay / 1000.0,
                                               self.broadcast_started)
            self.start_timer.daemon = True
            self.start_timer.start()
        else:
            log("    %s (humains=%s, IA=%s) -> game_started"
                % (why, etat_h, etat_ia))
            self.broadcast_started()

    def broadcast_started(self):
        """Envoie game_started a tous les participants DEJA prets (une seule fois
        chacun) puis (re)lance la boucle lockstep.

        Le client qui heberge l'IA se declare pret des sa connexion, AVANT que le
        client du joueur ait fini de charger ses modeles. Demarrer la partie a ce
        moment-la donne : unites sans modele cote joueur, objectifs du didacticiel
        deja remplis et IA (profil non encore resolu) qui plante dans le sim."""
        with self.lock:
            sessions = [s for s in self.sessions if not s.closed]
        for s in sessions:
            if not s.ready or s.started:
                continue
            m = mk("game_pb.GameClientConsumer")
            if s.ctx is not None:
                m.message_context.CopyFrom(s.ctx)
            gs = mk("game_pb.GameStarted")
            if s.game_handle is not None:
                gs.game_handle.CopyFrom(s.game_handle)
            gs.server_state = 1                     # SIMULATING
            m.game_started.CopyFrom(gs)
            s.out.put(m)
            s.started = True
            log("    game_started -> %s (peer=%s)" %
                ("IA" if s.is_ai else "joueur", s.peer))
        self.started = True
        self.start()

    def start(self):
        if self.thread is not None and self.thread.is_alive():
            return
        self.frame = 0
        self.history = []
        self.ev = threading.Event()
        self.thread = threading.Thread(target=self._run, args=(self.ev,), daemon=True)
        self.thread.start()

    def halt(self):
        if self.start_timer is not None:
            self.start_timer.cancel()
            self.start_timer = None
        if self.ev is not None:
            self.ev.set()
        self.thread = None

    def _run(self, ev):
        fps = self.cfg.fps or 20
        dt = 1.0 / float(fps)
        step_ms = int(round(1000.0 / fps))
        log("=== partie : boucle lockstep demarree (%d fps, pas de %d ms)" % (fps, step_ms))
        nxt = time.time()
        while not ev.is_set():
            nxt += dt
            wait = nxt - time.time()
            if wait > 0:
                time.sleep(wait)
            with self.lock:
                frame = self.frame
                self.frame += 1
                # Ne pas envoyer de trames a une session qui n'a pas encore
                # recu game_started : sinon l'hote IA, qui se connecte apres
                # le demarrage, recevrait les trames 100+ AVANT son
                # game_started et avant le rattrapage des frames 0..99.
                sessions = [s for s in self.sessions
                            if not s.closed and s.ready and s.started]
                # lockstep : les entrees de TOUS les participants doivent etre
                # diffusees a TOUS (y compris l'IA, qui se connecte avec sa
                # propre GameConnection -- connect_request.ai_player_conn_info).
                pend = []
                for s in sessions:
                    acts = s.take_pending()
                    if acts:
                        pend.append((s, acts))
                if sessions:
                    ia = mk("game_pb.InputActions")
                    ia.game_frame = frame
                    ia.debug_frames_per_second = fps
                    ia.debug_game_time_step_ms = step_ms
                    # Le client lit debug_game_speed dans CHAQUE trame et, si la
                    # valeur differe de la precedente, poste GameSpeedChangedSignal
                    # -> TimeSystem.SetTimeScale(valeur). Champ absent = 0 : sur le
                    # 1er match apres lancement, la 1re trame fait donc passer
                    # l'horloge de presentation a 0 et, comme toutes les trames
                    # suivantes valent aussi 0, plus aucun signal n'est poste :
                    # pod d'atterrissage et animations de spawn restent figes
                    # (TimeScale 0 pendant tout le match). Envoyer 1.0 = vitesse
                    # normale, et resynchronise l'horloge si elle a ete mise a 0.
                    ia.debug_game_speed = 1.0
                    for src, acts in pend:
                        byp = ia.player_input_actions.add()
                        if src.player_handle is not None:
                            byp.player_handle.CopyFrom(fix_handle(src.player_handle))
                        for a in acts:
                            byp.actions.add().CopyFrom(a)
                    raw = ia.SerializeToString()
                    # Conserve la trame pour rattraper une session tardive.
                    self.history.append(raw)
            if not sessions:
                log("=== partie : plus aucun participant, arret de la boucle")
                self.halt()
                break
            for s in sessions:
                wrap = mk("game_pb.GameClientConsumer")
                # ATTENTION : dans le flux de frames, input_actions_encoded.input_actions
                # est du protobuf BRUT (le client fait InputActions.Parser.ParseFrom).
                # Le gzip ne concerne que JoinedGame.input_actions_encoded
                # (UnityGetInputActionsMessageFromZipStream). Verifie en direct :
                # avec du gzip le client leve "Protocol message contained a tag with
                # an invalid wire type" (0x1f = champ 3, wire type 7).
                wrap.input_actions_encoded.input_actions = raw
                s.out.put(wrap)
        log("=== partie : boucle lockstep arretee (frame %d)" % self.frame)

def ai_armies(cfg):
    """(PlayerGameHandle, army_id, ai_profile_id) des armees pilotees par l'IA
    presentes dans le GameData servi (army 1 du tutoriel, par exemple)."""
    out = []
    gd = getattr(cfg, "game_data", None)
    if gd is None:
        return out
    for a in gd.game_config.armies:
        for p in a.players:
            if p.HasField("ai_profile_id") and p.ai_profile_id:
                fix_handle(p)
                out.append((p, a.army_id if a.HasField("army_id") else 0,
                            p.ai_profile_id))
    return out


def send_ai_assignments(s, why="join_game", force=False):
    """Envoie les ai_assignment_notification a une session HUMAINE.

    Le serveur ne simule pas l'IA : il designe un client hote. En recevant ce
    message le client appelle OnAddAI puis ouvre une 2e GameConnection
    (connect_request.ai_player_conn_info) pour envoyer les entrees de l'IA.
    Sans lui, l'armee 1 n'a aucun joueur connecte : le client ne cree/rend pas
    les unites scriptees et le cercle du didacticiel reste vide.

    `force` permet de renvoyer l'assignation apres la perte de l'hote IA
    (cf. ready_to_play) ; `sequence_id` est alors incremente.
    """
    if s.is_ai or not CFG.ai_assign:
        return 0
    if s.ai_sent and not force:
        return 0
    ctx = s.ctx if s.ctx is not None else mk("common_pb.MessageContext")
    n = 0
    for ph, army_id, prof in ai_armies(CFG):
        s.ai_seq += 1
        notif = mk("game_pb.AIPlayerAssignmentNotification")
        notif.ai_player_game_handle.CopyFrom(ph)
        notif.army_id = army_id
        notif.sequence_id = s.ai_seq
        m = mk("game_pb.GameClientConsumer")
        m.message_context.CopyFrom(ctx)
        m.ai_assignment_notification.CopyFrom(notif)
        s.out.put(m)
        log("    ai_assignment_notification (%s) -> armee %d, joueur %r, "
            "profil IA %d, sequence %d" %
            (why, army_id, ph.player_handle_with_name.player_name, prof,
             s.ai_seq))
        n += 1
    if n:
        s.ai_sent = True
    return n


def refresh_ai_assign(cfg):
    """Recalcule cfg.ai_assign pour la partie COURANTE.

    `ai_assign` ne doit pas etre un cache de session : apres un didacticiel
    sans armee IA il restait False, et les parties suivantes (1v1 vs IA du
    24/10 06:07 et 06:09) ne recevaient plus `ai_assignment_notification`.
    Le serveur attendait alors 20 s un hote IA qui n'avait jamais ete
    demande, puis lancait la partie sans IA.

    `--ai` / `--no-ai` restent prioritaires (cfg.ai_assign_force). Retourne
    la liste des armees IA trouvees (pour le journal / les notifications).
    """
    found = ai_armies(cfg)
    if cfg.ai_assign_force is not None:
        cfg.ai_assign = bool(cfg.ai_assign_force)
        log("    IA : %s force par --ai/--no-ai (GameData = %d armee(s) "
            "avec ai_profile_id)" %
            ("assignation ACTIVE" if cfg.ai_assign else
             "assignation DESACTIVEE", len(found)))
    else:
        cfg.ai_assign = bool(found)
        log("    IA : %s (GameData = %d armee(s) avec ai_profile_id)" %
            ("assignation ACTIVE" if cfg.ai_assign else "activee seulement "
             "si necessaire, aucune armee IA", len(found)))
    return found


def game_state_name(v):
    return {0: "WAITING_TO_START", 1: "SIMULATING", 2: "PAUSED",
            3: "FINISHED"}.get(v, str(v))


def dump_end_of_game(eo):
    """ecrit le bilan de la partie dans resultats/.

    Le journal coupe les lignes trop longues : le bilan complet (statistiques,
    armees, gagnant, duree) est donc ecrit a cote, en JSON, pour pouvoir
    repondre a << qu'est-ce qui s'est vraiment passe dans cette partie ? >>
    sans relire un dump tronque.
    """
    try:
        d = os.path.join(HERE, "resultats")
        os.makedirs(d, exist_ok=True)
        name = eo.game_handle.game_name or "partie"
        stamp = time.strftime("%Y%m%d-%H%M%S")
        p = os.path.join(d, "%s_%s.json" % (stamp, name))
        with open(p, "w", encoding="utf-8") as f:
            f.write(json_format.MessageToJson(eo, indent=1))
        log("    bilan de partie ecrit : %s (%d octets)"
            % (p, os.path.getsize(p)))
    except Exception as e:                  # jamais bloquant pour la partie
        log("    !! bilan de partie non ecrit : %s" % e)


def rewrite_ftue_wave(pi, game_mode):
    """Replace la vague d'un didacticiel dans le cercle de l'objectif.

    Le script de mission du client cree la vague a Team_0_Choke
    (74.55, 54.66). Ce point est a 11.55 unites du centre du cercle jaune
    (MyChoke_AttackTarget : 70.10, 44.00 ; rayon 10). Avec
    minEntityAgroRange = 10, un attack-move au centre s'arrete 1.55 unite
    avant l'aggro : la vague ne s'engage pas et l'objectif suivant boucle en
    DependencyFailed. On deplace les create_entity dans le cercle, en
    direction du choke. La distance au centre depend du didacticiel (5
    unites au tuto 1, 9.5 au tuto 2 ou l'armee du joueur occupe le centre) :
    la vague est visible, l'attaque du centre l'engage, et son origine de
    retour (2 s d'inactivite) reste dans le cercle.

    Correctif optionnel (--ftue-wave-fix), desactive par defaut : le client
    retail n'en a pas besoin. Le tuto 1 (mode 3) utilise des Wasps type 2 ;
    le tuto 2 (mode 100) utilise 5 Crabs type 75 et 5 Ballistas type 76. Ne
    touche que l'armee 1 et la position du choke : les 110 unites de la base
    ennemie du tuto 2 (-92.4, -72.1 et -87.09, -65.56) restent intactes.
    Retourne le nombre d'actions modifiees.
    """
    types = FTUE_WAVE_TYPES.get(game_mode)
    inside = FTUE_WAVE_INSIDE.get(game_mode)
    if pi is None or not types or inside is None:
        return 0
    dx = FTUE_WAVE_SPAWN[0] - FTUE_WAVE_TARGET[0]
    dz = FTUE_WAVE_SPAWN[1] - FTUE_WAVE_TARGET[1]
    dist = math.hypot(dx, dz)
    if dist <= 0.0:
        return 0
    wx = FTUE_WAVE_TARGET[0] + dx * inside / dist
    wz = FTUE_WAVE_TARGET[1] + dz * inside / dist
    fx = int(round(wx * FIXED_POINT))
    fz = int(round(wz * FIXED_POINT))
    n = 0
    for a in pi.actions:
        if not a.HasField("create_entity"):
            continue
        ce = a.create_entity
        if ce.entity_type not in types or ce.army_id != 1:
            continue
        p = ce.initial_position
        if abs(p.x / FIXED_POINT - FTUE_WAVE_SPAWN[0]) > 1.0:
            continue
        if abs(p.z / FIXED_POINT - FTUE_WAVE_SPAWN[1]) > 1.0:
            continue
        p.x = fx
        p.z = fz
        n += 1
    if n:
        log("    FTUE mode %d : %d unite(s) de la vague replacee(s) dans "
            "le cercle (%.2f, %.2f), distance %.1f"
            % (game_mode, n, wx, wz, inside))
    return n


def build_end_of_game_response(cfg, eo, ident=None):
    """Construit un `common_pb.EndOfGameResponse` complet depuis `cfg`.

    Extrait de `process_game` pour etre testable sans GameSession. Le client
    applique cette reponse en revenant au menu (`AccountService.
    HandleProgressionUpdate` / `HandleNewRewards`) : elle doit porter la
    progression COMPLETE (piste Proving Grounds reelle, battle pass, daily
    login, quetes) sinon la saison et le rang repartent a zero / l'ecran de fin
    affiche `18446744073709551615/0`.

    Applique d'abord le resultat de la partie via `RewardService`
    (`reward_service.apply_end_of_game`) : XP de saison, victoires, quetes,
    notes, login quotidien, idempotence.
    """
    deltas = None
    if ident is not None:
        deltas = reward_service.apply_end_of_game(cfg, eo, ident)
        if deltas.get("duplicate"):
            log("    end_of_game : partie deja accordee (%s) -> idempotent"
                % deltas.get("game_key"))
        else:
            log("    RewardService : %s, XP +%d (%d total), %d recompense(s)"
                % ("victoire" if deltas.get("won") else "defaite",
                   deltas.get("xp_gained", 0), deltas.get("season_xp", 0),
                   len(deltas.get("new_rewards") or [])))
        refresh_profile(cfg, ident)      # reconstruit CFG.profile (etat a jour)
    r = mk("common_pb.EndOfGameResponse")
    deep_fill(r, 6)
    prof = getattr(cfg, "profile", None)
    if prof is not None and prof.progression.ByteSize():
        r.progression.CopyFrom(prof.progression)
    else:
        fill_player_progression(r.progression)
    if prof is not None:
        rt = prof.account_data.ratings
        for src_rt in (rt.rating_1v1, rt.rating_2v2, rt.rating_2vAI):
            if src_rt.ByteSize():
                r.player_ratings.add().CopyFrom(src_rt)
    # Delta de classement : le client calcule `RatingChange = Rating - PrevRating`
    # (`LocalPlayerInfoCache`, `MatchResultModel.RatingChange`). Il lit
    # `external_rating[_prev]` : sans `prev` distinct, le delta affiche 0.
    if deltas is not None and ident is not None:
        before = deltas.get("mmr_before")
        after = deltas.get("mmr_after")
        for pr in r.player_ratings:
            ph = pr.player_handle.player_handle_with_name
            if ph.player_handle.steam_id != ident[0]:
                continue
            if before is not None and after is not None:
                pr.external_rating_prev = int(before)
                pr.external_rating = int(after)
                pr.mmr = float(after)
                pr.league_prev = league_for_rating(int(before))
                pr.league = league_for_rating(int(after))
                pr.updated_external_team_rating = int(after)
    r.feature_flags = cfg.feature_flags
    if deltas is not None:
        for nr in deltas.get("new_rewards") or []:
            r.new_rewards.add().CopyFrom(nr)
    # --- note de l'IA gagnante (test) -------------------------------------
    if getattr(cfg, "ai_rating", False):
        gd = getattr(cfg, "game_data", None)
        if gd is not None:
            for a in gd.game_config.armies:
                for p in a.players:
                    if not (p.HasField("ai_profile_id") and p.ai_profile_id):
                        continue
                    mr = r.player_ratings.add()
                    mr.player_handle.CopyFrom(p)
                    mr.mmr = float(cfg.rating)
                    mr.min_mmr = float(cfg.rating)
                    ai_league = served_league(cfg)
                    mr.league = ai_league
                    mr.league_prev = ai_league
                    if eo.HasField("game_mode"):
                        mr.game_mode = eo.game_mode
                    log("    note IA ajoutee (test) : profil %d, ligue %d (%s)"
                        % (p.ai_profile_id, ai_league, league_name(ai_league)))
    # on renvoie le resultat tel que le client l'a calcule (ecran de fin)
    if deltas is not None and int(deltas.get("winner_alliance", -1)) >= 0:
        r.winning_alliance_id = int(deltas["winner_alliance"])
    elif eo.HasField("winning_alliance_id"):
        r.winning_alliance_id = eo.winning_alliance_id
    if eo.HasField("game_mode"):
        r.game_mode = eo.game_mode
    # Le client n'envoie PAS game_mode dans end_of_game_request : on reprend
    # celui du GameData servi (sinon "Aucun(e)" dans l'entete).
    if not r.game_mode:
        gd = getattr(cfg, "game_data", None)
        if gd is not None and gd.game_config.game_mode:
            r.game_mode = gd.game_config.game_mode
            log("    game_mode de la reponse : %d (repris du GameData)"
                % r.game_mode)
    log("    end_of_game_response -> progression + feature_flags=0x%x, "
        "gagnant=alliance %d, mode=%d" %
        (cfg.feature_flags, r.winning_alliance_id, r.game_mode))
    return r


def process_game(msg, s):
    """traite un GameServerConsumer et pousse les reponses dans s.out"""
    ctx = context_of(msg)
    s.ctx = ctx                 # reutilise pour les envois diffuses (game_started)

    def emit(field, sub=None):
        m = mk("game_pb.GameClientConsumer")
        m.message_context.CopyFrom(ctx)
        if sub is not None:
            getattr(m, field).CopyFrom(sub)
        s.out.put(m)
        return m

    # ---------------------------------------------------------------- connexion
    if msg.HasField("connect_request"):
        cr = msg.connect_request
        s.player_handle = mk("common_pb.PlayerGameHandle")
        s.player_handle.CopyFrom(cr.player_handle)
        fix_handle(s.player_handle)      # cf. fix_handle : jamais de sous-message nul
        ph = cr.player_handle.player_handle_with_name.player_handle
        log("    connect_request : steam_id=%d ticket=%d octets front=%s ai=%s" %
            (ph.steam_id, len(cr.steam_auth_ticket),
             cr.front_handle.handle if cr.HasField("front_handle") else "-",
             cr.HasField("ai_player_conn_info")))
        if cr.HasField("ai_player_conn_info"):
            ai = cr.ai_player_conn_info
            s.is_ai = True
            log("      IA hote par le client : sequence_id=%d" % ai.sequence_id)
        emit("connect_response", mk("game_pb.ConnectResponse"))

    # ------------------------------------------------------------------- entree
    elif msg.HasField("join_game"):
        jgi = msg.join_game
        s.game_handle = mk("common_pb.GameHandle")
        s.game_handle.CopyFrom(jgi.game_handle)
        log("    join_game : partie=%r spectateur=%s frame=%d reconnexion=%s" %
            (jgi.game_handle.game_name, jgi.spectator, jgi.current_game_frame,
             jgi.reconnecting))
        if not jgi.reconnecting:
            GAME.reset_if_empty()
        jg = mk("game_pb.JoinedGame")
        jg.game_handle.CopyFrom(s.game_handle)
        if s.player_handle is not None:
            jg.player_handle.CopyFrom(s.player_handle)
        jg.server_state = 0                     # WAITING_TO_START
        jg.spectator = bool(jgi.spectator)
        jg.reconnected = bool(jgi.reconnecting)
        sid = 0
        if s.player_handle is not None:
            sid = s.player_handle.player_handle_with_name.player_handle.steam_id
        jg.game_connection_info.CopyFrom(
            game_connection_info(CFG, jgi.game_handle.game_name or "lan-game-1",
                                 sid))
        if CFG.game_data_gz:
            jg.game_data_encoded = CFG.game_data_gz
            log("    joined_game -> game_data_encoded %d octets" %
                len(CFG.game_data_gz))
        else:
            log("    !! joined_game SANS game_data_encoded (aucun replay source ?)")
        emit("joined_game", jg)
        GAME.add(s)

        # ------------------------------------------------------------------ IA
        # Le serveur ne simule pas l'IA : il DESIGNE un client hote. Ce client
        # appelle alors OnAddAI et ouvre une 2e GameConnection avec
        # connect_request.ai_player_conn_info pour envoyer les entrees de l'IA.
        # Sans ca l'ennemi ne produit RIEN : le tutoriel reste bloque sur
        # l'objectif "3b_AttackEnemy_Stage_1_Step_4_KillAny" (rien a tuer) et
        # les etapes scriptees suivantes (atterrissage de la base principale,
        # vagues) ne se declenchent jamais.
        # ai_assign est un etat PAR PARTIE : le recalculer a chaque join_game.
        # Le cache de session (precedent) gardait False apres un tuto sans
        # armee IA et les parties suivantes ne recevaient plus
        # ai_assignment_notification -> 20 s de grace pour rien, puis
        # demarrage sans hote IA (1v1 du 24/10 06:07 et 06:09).
        refresh_ai_assign(CFG)
        send_ai_assignments(s, why="join_game")

    # ------------------------------------------------------------------ pret
    elif msg.HasField("ready_to_play"):
        who = "IA" if s.is_ai else "joueur"
        if GAME.started:
            # Partie deja en cours : on confirme au nouveau venu (2e joueur LAN,
            # client hote de l'IA qui se connecte apres le depart...) et on lui
            # rejoue les trames deja publiees. Sans ce rattrapage l'hote IA
            # demarre sa simulation a la frame courante et rate les actions du
            # debut de partie (create_entity scriptes du tutoriel 2).
            n = GAME.attach_late_session(s)
            log("    ready_to_play (%s) : partie deja lancee -> game_started "
                "+ %d trame(s) de rattrapage" % (who, n))
        else:
            # L'hote IA n'est pas cree par le serveur : c'est le CLIENT qui le
            # lance en recevant ai_assignment_notification, puis qui abandonne
            # au bout de 40 s si la frame 0 n'est pas arrivee
            # (AIPlayerProcess.TimeOut -> DestroyAI). Un joueur qui lit l'ecran
            # de briefing plus de 40 s perd donc son IA : le tuto demarre sans
            # armee 1 pilotee et le cercle jaune reste vide (24/10 08:18).
            # On renvoie l'assignation juste avant le demarrage : le client
            # recree un hote, qui aura sa propre fenetre de 40 s.
            if not s.is_ai and GAME.ai_lost:
                if send_ai_assignments(s, why="hote IA perdu", force=True):
                    GAME.ai_lost = False
            s.ready = True
            GAME.add(s)
            GAME.maybe_start("ready_to_play (%s)" % who)

    # ------------------------------------------------------------- entrees joueur
    elif msg.HasField("player_input"):
        pi = msg.player_input
        # Correctif optionnel : la vague du didacticiel doit etre dans le
        # cercle de l'objectif pour que l'attaque du centre l'engage (modes 3
        # et 100 uniquement, cf. rewrite_ftue_wave).
        if CFG.ftue_wave_fix:
            try:
                mode = CFG.game_data.game_config.game_mode
            except Exception:
                mode = 0
            rewrite_ftue_wave(pi, mode)
        for a in pi.actions:
            c = mk("game_pb.InputAction")
            c.CopyFrom(a)
            s.pending.append(c)
        if pi.actions:
            log("    player_input (%s) : %d action(s) [frame client %d]" %
                ("IA" if s.is_ai else "joueur", len(pi.actions),
                 pi.debug_client_game_frame))

    elif msg.HasField("debug_change_game_instance_speed"):
        d = msg.debug_change_game_instance_speed
        log("    debug_change_game_instance_speed : fps=%d vitesse=%.2f" %
            (d.frames_per_second, d.game_speed))

    elif msg.HasField("leave_game"):
        log("    leave_game")
        lf = mk("game_pb.LeftGame")
        if s.game_handle is not None:
            lf.game_handle.CopyFrom(s.game_handle)
        if s.player_handle is not None:
            lf.player_handle.CopyFrom(s.player_handle)
        emit("left_game", lf)

    elif msg.HasField("end_game"):
        log("    end_game")

    elif msg.HasField("end_of_game_request"):
        eo = msg.end_of_game_request
        log("    end_of_game_request : gagnant=alliance %d, frame %d" %
            (eo.winning_alliance_id, eo.frame_game_ended))
        r = build_end_of_game_response(CFG, eo, game_identity(CFG, s))
        dump_end_of_game(eo)
        emit("end_of_game_response", r)

    else:
        log("    !! message de partie non gere :", desc(msg))


def log_game_out(s, m):
    if m.HasField("input_actions_encoded"):
        s.n_frames += 1
        n, frame = -1, "?"
        try:
            ia = mk("game_pb.InputActions")
            ia.ParseFromString(m.input_actions_encoded.input_actions)
            frame = ia.game_frame
            n = sum(len(p.actions) for p in ia.player_input_actions)
        except Exception:
            pass
        if n > 0 or s.n_frames <= 2 or s.n_frames % 100 == 0:
            log(">>>GAME frame %s du serveur (%s action(s) de ce client)" %
                (frame, n))
        return
    log(">>>GAME", desc_cut(m))


class GameServicer(game_grpc.GameServiceServicer):
    def GameConnection(self, request_iterator, context):
        s = GameSession(context.peer())
        log("=== GameConnection ouverte  (peer=%s)" % s.peer)

        def reader():
            try:
                for m in request_iterator:
                    m = tap_mod.apply("in", m, s.peer)
                    if m is None:
                        continue
                    if tap_mod.enabled():
                        tap_mod.record("in", m, s.peer, {"service": "game"})
                    log("<<<GAME", desc_cut(m))
                    try:
                        process_game(m, s)
                    except Exception:
                        log("!!! erreur traitement message de partie :\n" +
                            traceback.format_exc())
            except grpc.RpcError as e:
                # grpc.RpcError (classe de base) n'a pas .code() : seule
                # _RpcError / Call l'a. On ne veut surtout pas masquer la
                # vraie raison par un AttributeError dans le journal.
                try:
                    why = "%s %s" % (e.code(), e.details())
                except Exception:
                    why = "%s: %s" % (type(e).__name__, e)
                log("--- GameConnection : flux entrant ferme (%s)" % why)
            except Exception:
                log("!!! erreur lecture GameConnection :\n" + traceback.format_exc())
            s.closed = True
            s.out.put(None)                 # reveille le generateur

        threading.Thread(target=reader, daemon=True).start()
        try:
            while True:
                m = s.out.get()
                if m is None:
                    break
                m = tap_mod.apply("out", m, s.peer)
                if m is None:
                    continue
                if tap_mod.enabled():
                    tap_mod.record("out", m, s.peer, {"service": "game"})
                log_game_out(s, m)
                yield m
        finally:
            s.closed = True
            if GAME is not None:
                GAME.remove(s)
            log("=== GameConnection fermee  (peer=%s, frames envoyees=%d)" %
                (s.peer, s.n_frames))


def build_server(bind, port, workers=8, cert=None, key=None):
    """cree le serveur gRPC avec les trois services (front + discovery + partie)"""
    from concurrent.futures import ThreadPoolExecutor
    server = grpc.server(ThreadPoolExecutor(max_workers=workers),
                         options=[("grpc.max_receive_message_length", 64 * 1024 * 1024),
                                  ("grpc.max_send_message_length", 64 * 1024 * 1024),
                                  ("grpc.so_reuseport", 0)])
    front_grpc.add_FrontServiceServicer_to_server(FrontServicer(), server)
    disc_grpc.add_DiscoveryServiceServicer_to_server(DiscoveryServicer(), server)
    game_grpc.add_GameServiceServicer_to_server(GameServicer(), server)
    # LOT-24 : services backend (data/external/game manager/matchmaking/party/
    # reward/account) exposes sur le meme endpoint. Le client ne les ouvre pas
    # directement ; ils sont la pour l'emulation et les tests de conformite.
    backend_state = backend_services.BackendState()
    inventory_catalog = os.path.normpath(
        os.path.join(HERE, "..", "analysis", "_steam_inventory.txt"))
    loaded = backend_state.load_inventory(inventory_catalog)
    log("backend: inventaire initialise (%d item(s), %s)"
        % (loaded, inventory_catalog))
    if CFG is not None:
        backend_state.address = getattr(CFG, "game_address", "127.0.0.1")
        backend_state.port = getattr(CFG, "game_port", 7777)
        try:
            backend_state.profile.CopyFrom(profile_data(CFG))
        except Exception as exc:      # noqa: BLE001
            log("backend: profil non initialise (%s)" % exc)
        try:
            fill_player_progression(backend_state.progression)
        except Exception as exc:      # noqa: BLE001
            log("backend: progression non initialisee (%s)" % exc)
    backend_services.add_to_server(server, backend_state)
    try:
        if cert and key:
            with open(cert, "rb") as f:
                cert_bytes = f.read()
            with open(key, "rb") as f:
                key_bytes = f.read()
            creds = grpc.ssl_server_credentials([(key_bytes, cert_bytes)])
            bound = server.add_secure_port("%s:%d" % (bind, port), creds)
        else:
            bound = server.add_insecure_port("%s:%d" % (bind, port))
    except RuntimeError:
        log("")
        log("!! IMPOSSIBLE D'ECOUTER SUR %s:%d" % (bind, port))
        log("   Le port est deja utilise : une autre instance du FrontEmu tourne")
        log("   peut-etre deja (fenetre ouverte, ou processus reste en arriere-plan).")
        log("   -> fermez les autres instances, ou lancez sur un autre port :")
        log("        lancer_frontemu.bat --port 10149")
        log("   Pour voir qui occupe le port :")
        log("        netstat -ano | findstr :%d" % port)
        log("")
        raise SystemExit(1)
    return server, bound


def main():
    tap_mod.init(desc)
    global CFG, GAME
    ap = argparse.ArgumentParser(description="FrontEmu Battle Aces")
    ap.add_argument("--port", type=int, default=10148, help="port d'ecoute du front")
    ap.add_argument("--bind", default="0.0.0.0")
    ap.add_argument("--env-name", default="local-namespace-none")
    ap.add_argument("--player-name", default="LANPlayer")
    ap.add_argument("--game-address", default="127.0.0.1",
                    help="adresse annoncee aux clients pour la partie")
    ap.add_argument("--game-port", type=int, default=10148)
    ap.add_argument("--replay", default=None,
                    help="replay .rep servant de source de GameData "
                         "(defaut : le plus recent de AutoSaveReplays)")
    ap.add_argument("--fps", type=int, default=20,
                    help="cadence de simulation poussee aux clients (defaut 20)")
    ap.add_argument("--ai", dest="ai_assign", action="store_true", default=None,
                    help="assigne l'armee IA au client (il execute alors "
                         "lui-meme le programme d'IA). Par defaut : automatique, "
                         "active si le GameData servi contient une armee avec "
                         "ai_profile_id (tutoriel)")
    ap.add_argument("--no-ai", dest="ai_assign", action="store_false", default=None,
                    help="n'assigne jamais l'IA, meme si le GameData en contient")
    ap.add_argument("--ai-profile", type=int, default=None,
                    help="remplace le profil IA des armees IA servies (defaut : "
                         "celui de la difficulte, cf. --ai-difficulty). "
                         "Ids utiles : 2 Easy Bot I, 6 Normal Bot I, "
                         "17/18/19 bots 1vAI, 64 Timing Attack Specialist")
    ap.add_argument("--ai-difficulty", choices=("easy", "normal", "hard"),
                    default="normal",
                    help="difficulte de l'IA servie (defaut normal) : choisit le "
                         "profil dans l'asset AIProfileTable du client "
                         "(1v1 2/6/64, 1vAI 17/18/19, 2vAI 14/15/16)")
    ap.add_argument("--free-units", default="all", metavar="all|off|1,2,3",
                    help="unites servies dans LoginResponse.free_unit_rotation "
                         "(deverrouille le deck). 'all' (defaut) = cles de "
                         "l'asset UnitTable (1..64) + ids vus dans les decks ; "
                         "'off' = aucune ; sinon liste d'ids separee par des "
                         "virgules")
    ap.add_argument("--cosmetic", action="append", default=[], metavar="SLOT=ID",
                    help="equipe un cosmetique dans LoginResponse.cosmetic_loadout "
                         "(et ProfileData.cosmetic_loadout). SLOT parmi fatality, "
                         "army_color, hq_skin, expansion_skin, worker_skin, "
                         "portrait, banner, emote_1..4, spray. ID = id de "
                         "l'asset CosmeticItemTable (analysis/cosmetic_ids.tsv). "
                         "Exemple : --cosmetic hq_skin=11")
    ap.add_argument("--cosmetic-key", action="append", default=[], metavar="ID",
                    help="cle de cosmetique injectee dans le deck du joueur "
                         "local (ArmyConfig.deck.entitlements). C'est la voie "
                         "qui fonctionne hors-Steam (le sim n'exige aucun "
                         "entitlement) : le cosmetique est porte EN JEU mais "
                         "reste absent de la liste des objets equipes. "
                         "Ids : analysis/cosmetic_ids.tsv. "
                         "12 = skin de QG 'QG Ultra 78', 158/96 = couleurs "
                         "d'armee, 12/11 = core skins. Repetable.")
    fg = ap.add_mutually_exclusive_group()
    fg.add_argument("--ftue", dest="ftue_flags", action="store_true", default=None,
                    help="force is_ftue_mode / show_dynamic_tutorial dans le "
                         "GlobalConfig servi (defaut : automatique pour les "
                         "modes FTUE)")
    fg.add_argument("--no-ftue", dest="ftue_flags", action="store_false",
                    help="ne met jamais les drapeaux FTUE")
    ap.add_argument("--ftue-data", choices=("playable", "asset", "template"),
                    default="playable", metavar="playable|asset|template",
                    help="valeurs de GameConfig servies pour les didacticiels "
                         "(modes 3 et 100). 'playable' (defaut) = manche "
                         "retail jouable : 400/400 ressources et 600 s "
                         "(10:00), IA non auto-jointe, financement 60 min, "
                         "supply 300/200 et worker 5/60 s. 'asset' = valeurs "
                         "litterales des assets FTUEGame / FTUEGame_II "
                         "(3600 s, et 0/0 pour le didacticiel 1). 'template' "
                         "garde le GlobalConfig du replay temoin (ancien "
                         "comportement).")
    ap.add_argument("--ftue-wave-fix", dest="ftue_wave_fix",
                    action="store_true", default=False,
                    help="replace la vague scriptee des didacticiels (modes 3 "
                         "et 100) dans le cercle de l'objectif, a Team_0_Choke "
                         "vers MyChoke_AttackTarget. Desactive par defaut : "
                         "correctif de l'objectif de kills bloquant en "
                         "DependencyFailed (11.55 unites > aggro 10).")
    ap.add_argument("--feature-flags", type=lambda s: int(s, 0), default=0,
                    help="common_pb.FeatureUnlockBit servis dans "
                         "AccountData.feature_flags (bitmask, accepte 0x..). "
                         "0 = compte neuf (didacticiel force) ; "
                         "15 = 0x0F = PROVING_GROUNDS|TUTORIAL01|TUTORIAL02|"
                         "ONBOARDING termines (saute le didacticiel)")
    ap.add_argument("--pg-wins", type=int, default=0,
                    help="force les stats de progression du didacticiel "
                         "(CriterionStatType 18/19/20, 'Proving Grounds') a cette "
                         "valeur. 0 = comportement normal (didacticiel joue) ; "
                         "99 = didacticiel considere termine (menu principal "
                         "normal + parties personnalisees accessibles)")
    ap.add_argument("--pg-items", type=int, default=-1, metavar="N",
                    help="piste 'Proving Grounds' servie. -1 (defaut) = piste "
                         "REELLE des assets (ProvingGroundsDefinition, 6 "
                         "paliers, seuils 1..5) ; 0 = piste VIDE (bug connu "
                         "18446744073709551615/0) ; N > 0 = piste FABRIQUEE de "
                         "N niveaux (critere : victoires PG >= 1..N)")
    ap.add_argument("--pg-ent-reward", type=int, default=1, metavar="ID",
                    help="id d'entitlement place dans les recompenses de la "
                         "piste Proving Grounds (defaut 1). Indispensable : "
                         "ProvingGroundsMatchResultVM.UpdateDisplay lit "
                         "Reward.Items[0] sans verifier la longueur, et une "
                         "recompense FEATURE_UNLOCK laisse ce tableau vide -> "
                         "IndexOutOfRangeException au 'CONTINUER' du debrief. "
                         "0 = revenir aux recompenses FEATURE_UNLOCK (crash).")
    ap.add_argument("--bp-items", type=int, default=20, metavar="N",
                    help="nombre de paliers de battle pass servis (defaut 20). "
                         "0 = piste vide : le client n'affiche aucun palier")
    ap.add_argument("--bp-level", type=int, default=0, metavar="N",
                    help="nombre de paliers deja franchis (defaut 0 = niveau 1)")
    ap.add_argument("--bp-step", type=int, default=1000, metavar="XP",
                    help="XP exigee par palier (defaut 1000)")
    ap.add_argument("--rating", type=int, default=1500, metavar="N",
                    help="note externe servie pour le rang 1v1/2v2/2vAI "
                         "(defaut 1500)")
    ap.add_argument("--league", type=int, default=-1, metavar="N",
                    help="ligue servie (common_pb.MatchmakingLeague) ; -1 "
                         "(defaut) = deduite de --rating, sinon valeur forcee "
                         "(0 = NONE, 1 = IRON .. 8 = LEGEND)")
    ap.add_argument("--ai-rating", dest="ai_rating", action="store_true",
                    help="ajoute une note (MatchmakingRating) pour les armees IA "
                         "dans end_of_game_response : test de l'entete "
                         "'Aucun(e)' de l'ecran de resultat")
    g = ap.add_mutually_exclusive_group()
    g.add_argument("--client-config", dest="client_config", action="store_true",
                   default=None,
                   help="force le remplacement du contenu par la config locale "
                        "du client (dump Frida)")
    g.add_argument("--no-client-config", dest="client_config",
                   action="store_false",
                   help="sert le GameConfig du replay temoin tel quel")
    ap.add_argument("--map-cell-from", dest="map_cell_from", default=None,
                    metavar="REP",
                    help="copie map.cell_data (grille de placement) depuis ce "
                         "replay : diagnostic quand le temoin vient d'un build "
                         "qui ne l'embarque pas (replays 31240)")
    ap.add_argument("--start-delay-ms", dest="start_delay_ms", type=int,
                    default=0, metavar="MS",
                    help="delai entre le dernier ready_to_play et game_started. "
                         "Le client precharge ses prefabs d'unites apres s'etre "
                         "declare pret : a froid (1re partie), un delai de "
                         "1500-3000 ms laisse les animations se charger "
                         "(defaut 0)")
    ap.add_argument("--ai-grace-ms", dest="ai_grace_ms", type=int,
                    default=20000, metavar="MS",
                    help="fenetre accordee a l'hote IA avant la frame 0 quand "
                         "il ne s'est pas encore connecte. S'il s'est "
                         "deconnecte avant le depart, la partie demarre "
                         "immediatement sans lui (rattrapage a sa reconnexion). "
                         "0 = attendre indefiniment (defaut 20000)")
    ap.add_argument("--tls-cert", default=None,
                    help="certificat PEM : active TLS (si le jeu l'exige)")
    ap.add_argument("--tls-key", default=None, help="cle privee PEM")
    a = ap.parse_args()

    CFG = Cfg()
    CFG.port = a.port
    CFG.env_name = a.env_name
    CFG.player_name = a.player_name
    CFG.game_address = a.game_address
    CFG.game_port = a.game_port
    CFG.replay_path = a.replay
    CFG.fps = a.fps
    CFG.start_delay_ms = a.start_delay_ms
    CFG.ai_grace_ms = a.ai_grace_ms
    CFG.ai_assign_force = a.ai_assign
    CFG.ai_profile = a.ai_profile
    CFG.ai_difficulty = a.ai_difficulty
    CFG.free_units = a.free_units
    CFG.ftue_flags = a.ftue_flags
    CFG.ftue_data = a.ftue_data
    CFG.ftue_wave_fix = a.ftue_wave_fix
    CFG.feature_flags = a.feature_flags
    CFG.pg_wins = a.pg_wins
    CFG.pg_items = a.pg_items
    CFG.pg_ent_reward = a.pg_ent_reward
    CFG.bp_items = a.bp_items
    CFG.bp_level = a.bp_level
    CFG.bp_step = a.bp_step
    CFG.rating = a.rating
    CFG.league = a.league
    CFG.ai_rating = a.ai_rating
    CFG.use_client_config = a.client_config
    CFG.map_cell_from = a.map_cell_from
    CFG.cosmetics = parse_cosmetic_args(a.cosmetic)
    CFG.cosmetic_keys = [int(x, 0) for x in a.cosmetic_key]
    GAME = GameRoom(CFG)
    install_error_logging()

    server, bound = build_server(a.bind, a.port, cert=a.tls_cert, key=a.tls_key)
    if not bound:
        log("!! impossible d'ecouter sur %s:%d (deja utilise ?)" % (a.bind, a.port))
        sys.exit(1)
    log("FrontEmu ecoute sur %s:%d | env=%s | partie annoncee=%s:%d" %
        (a.bind, bound, CFG.env_name, CFG.game_address, CFG.game_port))
    log("journal : %s" % LOG_FILE)
    server.start()
    try:
        server.wait_for_termination()
    except KeyboardInterrupt:
        log("arret demande")
        server.stop(0)


if __name__ == "__main__":
    main()
