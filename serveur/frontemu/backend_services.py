# -*- coding: utf-8 -*-
"""LOT-24 - emulation des services backend du client retail.

Services implementes (contrats `stack/services/05..10`) :

    AccountService, DataService, ExternalService, GameManagerService,
    GameManagerInternalGameService, MatchmakingService, PartyService,
    RewardService.

Chaque service est un flux **bidirectionnel** (`XxxConnection`) : le client
(front) envoie des enveloppes `XxxServerConsumer`, le serveur repond des
enveloppes `XxxClientConsumer`. Les messages sont ceux generes dans
`serveur/frontemu/gen/`.

Le module expose :
    start_backend_server(port, state=None, host="127.0.0.1") -> (server, state)
    add_to_server(server, state)   # ajoute les servicers a un serveur existant
    BackendState                    # etat partage

Etat : `prouve` pour les contrats (messages), `reconstruction` pour la logique
(le backend retail n'est pas livre). Voir Documentation/stack/services/15*.
"""
import threading
import time

import grpc
from concurrent import futures

import common_pb_pb2
import common_data_pb_pb2
import common_reward_pb_pb2
import common_game_pb_pb2
import common_matchmaking_pb_pb2
import game_messages_pb_pb2
import front_party_pb_pb2

import account_server_pb_pb2 as account_pb
import account_server_pb_pb2_grpc as account_grpc
import data_server_pb_pb2 as data_pb
import data_server_pb_pb2_grpc as data_grpc
import external_server_pb_pb2 as ext_pb
import external_server_pb_pb2_grpc as ext_grpc
import game_manager_server_pb_pb2 as gm_pb
import game_manager_server_pb_pb2_grpc as gm_grpc
import matchmaking_server_pb_pb2 as mm_pb
import matchmaking_server_pb_pb2_grpc as mm_grpc
import party_server_pb_pb2 as party_pb
import party_server_pb_pb2_grpc as party_grpc
import reward_server_pb_pb2 as reward_pb
import reward_server_pb_pb2_grpc as reward_grpc


IGNORED_FIELDS = ("message_context", "error", "experiments")


class BackendState:
    """Etat partage des services backend (en memoire)."""

    def __init__(self, address="127.0.0.1", port=7777):
        self.address = address
        self.port = port
        self.profile = common_data_pb_pb2.ProfileData()
        self.decks = None
        self.selected_deck = None
        self.rating = common_pb_pb2.MatchmakingRating()
        self.rating.mmr = 1500
        self.progression = common_reward_pb_pb2.PlayerProgression()
        self.feature_flags = 0
        self.social = {}
        self.inventory = []            # list[common_pb_pb2.SteamItem]
        self.party = {}                # steam_id -> role
        self.queue = []                # players queued
        self.games = []                # allocated games
        self.lock = threading.RLock()

    # -- helpers -----------------------------------------------------------
    def load_inventory(self, path):
        """Charge un catalogue `steam_inventory.txt` (lignes `item <def> <qty>`)."""
        try:
            lines = open(path, encoding="utf-8").read().splitlines()
        except OSError:
            return 0
        count = 0
        for line in lines:
            if not line.startswith("item "):
                continue
            parts = line.split()
            if len(parts) < 3:
                continue
            try:
                self.add_item(int(parts[1]), int(parts[2]))
                count += 1
            except ValueError:
                continue
        return count

    def add_item(self, item_def_id, quantity=1):
        with self.lock:
            for it in self.inventory:
                if it.item_def_id == item_def_id:
                    it.quantity += quantity
                    return it
            item = common_pb_pb2.SteamItem()
            item.item_id = (0xBA00000000000000 | (item_def_id & 0xFFFFFFFF))
            item.original_item_id = item.item_id
            item.item_def_id = item_def_id
            item.quantity = quantity
            item.acquired = int(time.time())
            item.state_changed_timestamp = item.acquired
            self.inventory.append(item)
            return item


def _first_set(envelope):
    """Retourne (nom_du_champ, message) du premier champ message non vide."""
    for field in envelope.DESCRIPTOR.fields:
        if field.name in IGNORED_FIELDS:
            continue
        if field.message_type is not None and envelope.HasField(field.name):
            return field.name, getattr(envelope, field.name)
    return None, None


def _client_cls(module, name):
    return getattr(module, name)


def _copy_context(req, resp):
    try:
        if req.HasField("message_context"):
            resp.message_context.CopyFrom(req.message_context)
    except ValueError:
        pass


def _fill_response(resp, sub, payload):
    """Copie les champs scalaires/enums de meme nom, et les messages de meme type."""
    if sub is None or payload is None:
        return
    for field in sub.DESCRIPTOR.fields:
        src_field = payload.DESCRIPTOR.fields_by_name.get(field.name)
        if src_field is None:
            continue
        try:
            if field.message_type is not None:
                src = getattr(payload, field.name)
                if src.DESCRIPTOR.full_name == field.message_type.full_name:
                    getattr(sub, field.name).CopyFrom(src)
            else:
                setattr(sub, field.name, getattr(payload, field.name))
        except (AttributeError, TypeError, ValueError):
            continue


class _BaseServicer:
    """Dispatch generique : <x>_request -> <x>_response, avec cas speciaux."""

    MODULE = None
    CLIENT = None

    def __init__(self, state):
        self.state = state

    def _new_client(self):
        return _client_cls(self.MODULE, self.CLIENT)()

    def handle(self, name, payload):
        """Retourne une enveloppe client, ou None."""
        resp = self._new_client()
        target = self._target_field(name)
        if target is None or not hasattr(resp, target):
            return None
        sub = getattr(resp, target)
        try:
            sub.SetInParent()          # marque le champ (meme si vide)
        except (AttributeError, ValueError):
            pass
        _fill_response(sub, sub, payload)
        self._special(name, payload, resp, sub)
        return resp

    def _target_field(self, name):
        return name.replace("_request", "_response")

    def _special(self, name, payload, resp, sub):
        pass

    def _stream(self, requests, context):
        for req in requests:
            name, payload = _first_set(req)
            if name is None:
                continue
            try:
                out = self.handle(name, payload)
            except Exception as exc:  # noqa: BLE001 - journalise et continue
                context.set_details("backend error: %s" % exc)
                continue
            if out is None:
                continue
            _copy_context(req, out)
            yield out


# --------------------------------------------------------------------------
# Account / Data (contrats quasi identiques)
# --------------------------------------------------------------------------
class AccountServicer(_BaseServicer, account_grpc.AccountServiceServicer):
    MODULE = account_pb
    CLIENT = "AccountClientConsumer"

    def AccountConnection(self, requests, context):
        yield from self._stream(requests, context)

    def _special(self, name, payload, resp, sub):
        if name in ("profile_request", "start_session_request"):
            sub.profile_data.CopyFrom(self.state.profile)
            if name == "start_session_response":
                sub.account_created = False
        elif name == "get_progression_request":
            sub.progression.CopyFrom(self.state.progression)
        elif name == "get_player_rating_request":
            sub.rating.CopyFrom(self.state.rating)
            sub.feature_flags = self.state.feature_flags
        elif name == "get_account_feature_flags_request":
            sub.feature_flags = self.state.feature_flags
        elif name == "save_progression_request":
            self.state.progression.CopyFrom(payload.player_progression)
        elif name == "save_decks_request":
            self.state.decks = payload
            sub.save_successful = True
        elif name == "save_deck_request":
            self.state.decks = payload
            sub.save_successful = True
        elif name == "save_account_feature_flags_request":
            self.state.feature_flags = payload.feature_flags
        elif name == "save_rating_request":
            self.state.rating.CopyFrom(payload.rating)


class DataServicer(_BaseServicer, data_grpc.DataServiceServicer):
    MODULE = data_pb
    CLIENT = "DataClientConsumer"

    def DataConnection(self, requests, context):
        yield from self._stream(requests, context)

    def _special(self, name, payload, resp, sub):
        if name in ("profile_request", "profile_from_steam_request"):
            sub.profile_data.CopyFrom(self.state.profile)
        elif name == "get_progression_request":
            sub.progression.CopyFrom(self.state.progression)
        elif name == "get_player_rating_request":
            sub.rating.CopyFrom(self.state.rating)
            sub.feature_flags = self.state.feature_flags
        elif name == "get_account_feature_flags_request":
            sub.feature_flags = self.state.feature_flags
        elif name == "save_progression_request":
            self.state.progression.CopyFrom(payload.player_progression)
        elif name in ("save_decks_request", "save_deck_request"):
            self.state.decks = payload
            sub.save_successful = True
        elif name == "save_account_feature_flags_request":
            self.state.feature_flags = payload.feature_flags
        elif name == "save_rating_request":
            self.state.rating.CopyFrom(payload.rating)


# --------------------------------------------------------------------------
# External
# --------------------------------------------------------------------------
class ExternalServicer(_BaseServicer, ext_grpc.ExternalServiceServicer):
    MODULE = ext_pb
    CLIENT = "ExternalClientConsumer"

    def ExternalConnection(self, requests, context):
        yield from self._stream(requests, context)

    def _special(self, name, payload, resp, sub):
        if name == "steam_get_inventory_request":
            sub.items.extend(self.state.inventory)
        elif name == "steam_add_items_request":
            for ent in getattr(payload.entitlements, "entitlements", []):
                def_id = getattr(ent, "entitlement", 0) or getattr(ent, "id", 0)
                if def_id:
                    self.state.add_item(def_id, 1)
        elif name == "steam_wipe_account_request":
            self.state.inventory = []


# --------------------------------------------------------------------------
# GameManager (+ internal game)
# --------------------------------------------------------------------------
class GameManagerServicer(_BaseServicer, gm_grpc.GameManagerServiceServicer):
    MODULE = gm_pb
    CLIENT = "GameManagerClientConsumer"

    def GameManagerConnection(self, requests, context):
        yield from self._stream(requests, context)

    def _target_field(self, name):
        if name == "get_game_versions":
            return "get_game_versions_response"
        return name.replace("_request", "_response")

    def _special(self, name, payload, resp, sub):
        if name == "create_game_request":
            game = common_game_pb_pb2.GameConnectionInfo()
            game.address = self.state.address
            game.port = self.state.port
            game.game_creation_time_unix_s = int(time.time())
            sub.created_game.CopyFrom(game)
            with self.state.lock:
                self.state.games.append(game)
        elif name == "get_game_versions":
            v = sub.versions.add() if hasattr(sub, "versions") else None
            if v is not None:
                v.major = 37822


class GameManagerInternalGameServicer(
        _BaseServicer, gm_grpc.GameManagerInternalGameServiceServicer):
    MODULE = gm_pb
    CLIENT = "GameManagerInternalGameClientConsumer"

    def GameManagerInternalGameConnection(self, requests, context):
        yield from self._stream(requests, context)


# --------------------------------------------------------------------------
# Matchmaking
# --------------------------------------------------------------------------
class MatchmakingServicer(_BaseServicer, mm_grpc.MatchmakingServiceServicer):
    MODULE = mm_pb
    CLIENT = "MatchmakingClientConsumer"

    def MatchmakingConnection(self, requests, context):
        yield from self._stream(requests, context)

    def _target_field(self, name):
        if name in ("join_matchmaking_queue", "leave_matchmaking_queue"):
            return "matchmaking_update"
        if name == "force_matchmaking_batch":
            return "create_game_notification"
        if name == "current_deck_response":
            return "matchmaking_update"
        return name.replace("_request", "_response")

    def _special(self, name, payload, resp, sub):
        if name == "join_matchmaking_queue":
            with self.state.lock:
                self.state.queue.append(payload)
            sub.in_queue = True
            sub.game_found = False
            sub.time_entered_queue_unix_milliseconds = int(time.time() * 1000)
            _fill_response(sub, sub, payload)
        elif name == "leave_matchmaking_queue":
            with self.state.lock:
                self.state.queue = []
            sub.in_queue = False
        elif name == "force_matchmaking_batch":
            game = common_game_pb_pb2.GameConnectionInfo()
            game.address = self.state.address
            game.port = self.state.port
            game.game_creation_time_unix_s = int(time.time())
            sub.created_game.CopyFrom(game)


# --------------------------------------------------------------------------
# Party
# --------------------------------------------------------------------------
class PartyServicer(_BaseServicer, party_grpc.PartyServiceServicer):
    MODULE = party_pb
    CLIENT = "PartyClientConsumer"

    def PartyConnection(self, requests, context):
        yield from self._stream(requests, context)

    def _target_field(self, name):
        mapping = {
            "invite_player_to_party_request": "party_invite_update_notification",
            "cancel_invite_to_party_request": "party_invite_update_notification",
            "party_invite_reply_request": "party_invite_update_notification",
            "create_lobby_request": "create_lobby_response",
            "update_lobby_state_request": "update_lobby_state_response",
            "inventory_check_request": "inventory_check_response",
            "terminate_previous_session_request":
                "terminate_previous_session_reponse",
            "join_matchmaking_queue_as_party": "matchmaking_queue_update",
            "disband_party_notification": "party_disbanded_notification",
        }
        return mapping.get(name, name.replace("_request", "_response"))

    def _special(self, name, payload, resp, sub):
        if name == "inventory_check_request":
            sub.passed_inventory_requirements = True
        elif name == "join_matchmaking_queue_as_party":
            sub.in_queue = True
        elif name == "create_lobby_request":
            if hasattr(sub, "lobby_state"):
                _fill_response(sub.lobby_state, sub.lobby_state, payload)
        elif name == "update_lobby_state_request":
            if hasattr(sub, "current_state"):
                _fill_response(sub.current_state, sub.current_state, payload)


# --------------------------------------------------------------------------
# Reward
# --------------------------------------------------------------------------
class RewardServicer(_BaseServicer, reward_grpc.RewardServiceServicer):
    MODULE = reward_pb
    CLIENT = "RewardClientConsumer"

    def RewardConnection(self, requests, context):
        yield from self._stream(requests, context)

    def _special(self, name, payload, resp, sub):
        if name == "end_of_game_request":
            slot = (sub.progression_data.add()
                    if hasattr(sub.progression_data, "add")
                    else sub.progression_data)
            slot.player_progression.CopyFrom(self.state.progression)
            if hasattr(payload, "game_mode"):
                sub.game_mode = payload.game_mode
            if hasattr(payload, "winning_alliance_id"):
                sub.winning_alliance_id = payload.winning_alliance_id
        elif name in ("reconcile_progression_request", "service_event_request"):
            if hasattr(sub, "player_progression"):
                sub.player_progression.CopyFrom(self.state.progression)


# --------------------------------------------------------------------------
# Serveur
# --------------------------------------------------------------------------
SERVICERS = (
    (account_grpc.add_AccountServiceServicer_to_server, AccountServicer),
    (data_grpc.add_DataServiceServicer_to_server, DataServicer),
    (ext_grpc.add_ExternalServiceServicer_to_server, ExternalServicer),
    (gm_grpc.add_GameManagerServiceServicer_to_server, GameManagerServicer),
    (gm_grpc.add_GameManagerInternalGameServiceServicer_to_server,
     GameManagerInternalGameServicer),
    (mm_grpc.add_MatchmakingServiceServicer_to_server, MatchmakingServicer),
    (party_grpc.add_PartyServiceServicer_to_server, PartyServicer),
    (reward_grpc.add_RewardServiceServicer_to_server, RewardServicer),
)


def add_to_server(server, state):
    for adder, cls in SERVICERS:
        adder(cls(state), server)


def start_backend_server(port, state=None, host="127.0.0.1",
                         max_workers=8):
    """Demarre un serveur gRPC dedie aux services backend.

    `port=0` choisit un port libre (utile aux tests). Retourne (server, port).
    """
    state = state or BackendState()
    server = grpc.server(futures.ThreadPoolExecutor(max_workers=max_workers))
    add_to_server(server, state)
    bound = server.add_insecure_port("%s:%d" % (host, port))
    if bound == 0:
        raise RuntimeError("backend: impossible de lier %s:%d" % (host, port))
    server.start()
    return server, bound