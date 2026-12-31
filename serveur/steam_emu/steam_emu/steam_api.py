"""Émulation de la surface Steam utilisée par Battle Aces.

Couvre :

- `SteamClient` (App ID, identité, init/shutdown) ;
- `SteamUser` (ticket d'authentification) ;
- `SteamRemoteStorage` (Cloud, quotas) ;
- `SteamFriends` + rich presence ;
- `SteamUtils` (langue, pays) ;
- `SteamApps` (propriété de l'app) ;
- la Web API `AuthenticateUserTicket` / `GetPlayerSummaries` ;
- les helpers `SteamUtil` (SteamID 32/64, watermark).

Ce module ne dépend que de la bibliothèque standard.
"""

from __future__ import annotations

import base64
import hashlib
import os
import struct
import time
from dataclasses import dataclass, field
from typing import Callable, Dict, List, Optional

from .model import SteamRemoteStorageError


STEAM_APP_ID = 2820350
STEAM_ID_BASE_64 = 76561197960265728


# ---------------------------------------------------------------------------
# Client / identité
# ---------------------------------------------------------------------------


@dataclass
class SteamClient:
    app_id: int = STEAM_APP_ID
    steam_id: int = 76561198090297144
    name: str = "Player"
    language: str = "english"
    ip_country: str = "FR"
    initialized: bool = False

    def init(self, app_id: Optional[int] = None) -> bool:
        if app_id is not None:
            self.app_id = app_id
        self.initialized = True
        return True

    def shutdown(self) -> None:
        self.initialized = False

    @property
    def is_valid(self) -> bool:
        return self.initialized


@dataclass
class AuthTicket:
    data: bytes
    handle: int

    def cancel(self) -> None:
        self.data = b""


class SteamUser:
    def __init__(self, client: SteamClient):
        self.client = client
        self._next_handle = 1
        self.emitted_tickets: List[AuthTicket] = []

    def get_auth_session_ticket(self, timeout: float = 10.0) -> Optional[AuthTicket]:
        if not self.client.initialized:
            return None
        # Ticket opaque, non vide, lié à l'identité et à l'App ID.
        payload = b"EMU:%d:%d:%d" % (
            self.client.app_id,
            self.client.steam_id,
            int(time.time() * 1000),
        )
        digest = hashlib.sha256(payload).digest()
        ticket = AuthTicket(
            data=payload + b":" + digest[:16],
            handle=self._next_handle,
        )
        self._next_handle += 1
        self.emitted_tickets.append(ticket)
        return ticket

    def cancel_auth_ticket(self, handle: int) -> None:
        for t in self.emitted_tickets:
            if t.handle == handle:
                t.cancel()
                return

    def begin_auth_session(self, ticket: bytes, steam_id: int) -> Dict:
        if not ticket:
            return {"success": False, "error": "EmptyTicket"}
        decoded = _decode_ticket(ticket)
        if decoded is None:
            return {"success": False, "error": "InvalidTicket"}
        app_id, ticket_steam_id = decoded
        if app_id != self.client.app_id:
            return {"success": False, "error": "WrongAppId", "app_id": app_id}
        if ticket_steam_id != steam_id:
            return {"success": False, "error": "WrongSteamId"}
        return {"success": True, "steam_id": steam_id, "app_id": app_id}


def _decode_ticket(ticket: bytes) -> Optional[tuple[int, int]]:
    try:
        if ticket.startswith(b"EMU:"):
            parts = ticket.split(b":")
            return int(parts[1]), int(parts[2])
        # Ticket hexadécimal (Web API) : on accepte un blob non vide.
        if len(ticket) >= 4:
            return STEAM_APP_ID, 0
    except (IndexError, ValueError):
        pass
    return None


# ---------------------------------------------------------------------------
# Remote Storage
# ---------------------------------------------------------------------------


@dataclass
class SteamRemoteStorage:
    quota_bytes: int = 1_000_000
    max_files: int = 10
    bytes_error_buffer: int = 500
    cloud_enabled_for_account: bool = True
    cloud_enabled_for_app: bool = True
    files: Dict[str, bytes] = field(default_factory=dict)

    def is_cloud_enabled_for_account(self) -> bool:
        return self.cloud_enabled_for_account

    def is_cloud_enabled_for_app(self) -> bool:
        return self.cloud_enabled_for_app

    def quota_used_bytes(self) -> int:
        return sum(len(v) for v in self.files.values())

    def quota_remaining_bytes(self) -> int:
        return max(0, self.quota_bytes - self.quota_used_bytes())

    def file_write(self, name: str, data: bytes) -> bool:
        if name not in self.files and len(self.files) >= self.max_files:
            return False
        if self.quota_used_bytes() + len(data) > self.quota_bytes:
            return False
        self.files[name] = data
        return True

    def file_read(self, name: str) -> Optional[bytes]:
        return self.files.get(name)

    def file_exists(self, name: str) -> bool:
        return name in self.files

    def file_delete(self, name: str) -> bool:
        return self.files.pop(name, None) is not None

    def validate_quota_usages(self) -> SteamRemoteStorageError:
        if len(self.files) > self.max_files:
            return SteamRemoteStorageError.MaxFilesInStorage
        if self.quota_remaining_bytes() < self.bytes_error_buffer:
            return SteamRemoteStorageError.InsufficientStorage
        return SteamRemoteStorageError.Ok

    def evaluate_is_cloud_enabled(self) -> bool:
        return self.cloud_enabled_for_account and self.cloud_enabled_for_app

    def to_proto(self) -> Dict:
        return {
            "files": {k: base64.b64encode(v).decode("ascii") for k, v in self.files.items()},
            "quota_bytes": self.quota_bytes,
            "quota_used": self.quota_used_bytes(),
            "cloud": self.evaluate_is_cloud_enabled(),
            "error": int(self.validate_quota_usages()),
        }


# ---------------------------------------------------------------------------
# Amis / rich presence
# ---------------------------------------------------------------------------


@dataclass
class Friend:
    steam_id: int
    name: str
    persona_state: int = 1
    game_played: int = 0
    rich_presence: Dict[str, str] = field(default_factory=dict)


class SteamFriends:
    STEAM_FRIEND_ADD = "friendadd"

    def __init__(self, client: SteamClient):
        self.client = client
        self.friends: Dict[int, Friend] = {}
        self.rich_presence: Dict[str, str] = {}
        self.last_overlay: Optional[str] = None

    def add_friend(self, steam_id: int, name: str) -> Friend:
        friend = self.friends.get(steam_id) or Friend(steam_id, name)
        friend.name = name
        self.friends[steam_id] = friend
        return friend

    def get_friends(self) -> List[Friend]:
        return list(self.friends.values())

    def set_rich_presence(self, key: str, value: str) -> bool:
        self.rich_presence[key] = value
        return True

    def open_overlay(self, dialog: str) -> None:
        self.last_overlay = dialog

    def open_add_friend(self, steam_id: int) -> None:
        self.open_overlay(self.STEAM_FRIEND_ADD + str(steam_id))

    def to_proto(self) -> Dict:
        return {
            "friends": [
                {
                    "steam_id": f.steam_id,
                    "name": f.name,
                    "game_played": f.game_played,
                    "rich_presence": dict(f.rich_presence),
                }
                for f in self.friends.values()
            ],
            "rich_presence": dict(self.rich_presence),
            "overlay": self.last_overlay,
        }


# ---------------------------------------------------------------------------
# Utils / locale / watermark
# ---------------------------------------------------------------------------


STEAM_LANGUAGE_TO_LOCALE = {
    "english": "en-US",
    "french": "fr-FR",
    "german": "de-DE",
    "spanish": "es-ES",
    "latam": "es-419",
    "italian": "it-IT",
    "portuguese": "pt-BR",
    "russian": "ru-RU",
    "japanese": "ja-JP",
    "koreana": "ko-KR",
    "schinese": "zh-CN",
    "tchinese": "zh-HK",
    "polish": "pl-PL",
    "turkish": "tr-TR",
}


@dataclass
class SteamUtils:
    app_id: int = STEAM_APP_ID
    language: str = "english"
    ip_country: str = "FR"

    @property
    def game_language(self) -> str:
        return self.language


def get_startup_locale(language: str, available: Optional[List[str]] = None) -> Optional[str]:
    """Réplique de `SteamLocaleSelector.GetStartupLocale`."""
    locale = STEAM_LANGUAGE_TO_LOCALE.get(language.lower())
    if locale is None:
        return None
    if available is not None and locale not in available:
        return None
    return locale


WATERMARK_COLORS = [
    (0, 0, 0, 255),
    (255, 255, 255, 255),
    (255, 0, 0, 255),
    (0, 255, 0, 255),
    (0, 0, 255, 255),
    (255, 255, 0, 255),
    (0, 255, 255, 255),
    (255, 0, 255, 255),
    (128, 0, 0, 255),
    (0, 128, 0, 255),
    (0, 0, 128, 255),
    (128, 128, 0, 255),
    (0, 128, 128, 255),
    (128, 0, 128, 255),
    (64, 64, 64, 255),
    (192, 192, 192, 255),
]


def to_32bit_steam_id(steam_id64: int) -> int:
    return steam_id64 & 0xFFFFFFFF


def to_64bit_steam_id(steam_id32: int) -> int:
    return STEAM_ID_BASE_64 + steam_id32


def to_watermark_color(steam_id32: int, pos: int) -> tuple:
    return WATERMARK_COLORS[(steam_id32 >> (pos & 31)) & 0xF]


def to_watermark(steam_id32: int) -> List[tuple]:
    return [to_watermark_color(steam_id32, p) for p in range(0, 32, 4)]


def try_read_watermark(watermark: List[tuple]) -> Optional[int]:
    if not watermark:
        raise ValueError("array")
    steam_id32 = 0
    for i, color in enumerate(watermark):
        try:
            nibble = WATERMARK_COLORS.index(color)
        except ValueError:
            return None
        steam_id32 |= nibble << ((i * 4) & 31)
    return steam_id32


# ---------------------------------------------------------------------------
# Façade
# ---------------------------------------------------------------------------


class SteamEmulator:
    """Façade qui assemble client, utilisateur, inventaire, Cloud et amis."""

    def __init__(self, inventory=None, client: Optional[SteamClient] = None):
        self.client = client or SteamClient()
        self.user = SteamUser(self.client)
        self.utils = SteamUtils(self.client.app_id, self.client.language, self.client.ip_country)
        self.remote_storage = SteamRemoteStorage()
        self.friends = SteamFriends(self.client)
        self.inventory = inventory

        # Callbacks façon Facepunch.
        self.on_inventory_updated: List[Callable] = []
        self.on_micro_txn: List[Callable] = []
        self.on_rich_presence_join_requested: List[Callable] = []
        self.pending_callbacks: List[Callable] = []

    # -- cycle de vie ------------------------------------------------------

    def init(self, app_id: Optional[int] = None) -> bool:
        return self.client.init(app_id or STEAM_APP_ID)

    def shutdown(self) -> None:
        self.client.shutdown()

    def run_callbacks(self) -> None:
        pending, self.pending_callbacks = self.pending_callbacks, []
        for cb in pending:
            cb()

    # -- inventaire --------------------------------------------------------

    def publish_inventory_updated(self) -> None:
        for cb in self.on_inventory_updated:
            cb(self.inventory)

    def queue_microtxn(self, order_id: int, authorized: bool) -> None:
        def fire():
            for cb in self.on_micro_txn:
                cb(self.client.app_id, order_id, authorized)

        self.pending_callbacks.append(fire)

    # -- auth --------------------------------------------------------------

    def authenticate_user_ticket(
        self, app_id: int, ticket_hex: str, steam_id: int
    ) -> Dict:
        try:
            ticket = bytes.fromhex(ticket_hex)
        except ValueError:
            return {"success": False, "error": "InvalidHexTicket"}
        if not ticket:
            return {"success": False, "error": "EmptyTicket"}
        if app_id != self.client.app_id:
            return {"success": False, "error": "WrongAppId"}
        if steam_id != self.client.steam_id:
            return {"success": False, "error": "WrongSteamId"}
        return {
            "success": True,
            "steam_id": steam_id,
            "app_id": app_id,
            "owner_steam_id": steam_id,
            "ticket_size": len(ticket),
        }

    def check_app_ownership(self, steam_id: int, app_id: int) -> Dict:
        owned = app_id == self.client.app_id and steam_id == self.client.steam_id
        return {
            "appid": app_id,
            "steamid": steam_id,
            "ownersteamid": steam_id,
            "ownsapp": owned,
            "permanent": owned,
            "timestamp": int(time.time()),
        }

    def get_player_summaries(self, steam_ids: List[int]) -> Dict:
        players = []
        for sid in steam_ids:
            if sid == self.client.steam_id:
                players.append(
                    {
                        "steamid": str(sid),
                        "personaname": self.client.name,
                        "personastate": 1,
                        "loccountrycode": self.client.ip_country,
                    }
                )
            elif sid in self.friends.friends:
                f = self.friends.friends[sid]
                players.append(
                    {
                        "steamid": str(sid),
                        "personaname": f.name,
                        "personastate": f.persona_state,
                    }
                )
        return {"response": {"players": players}}

    # -- rich presence join ------------------------------------------------

    def request_join(self, friend_steam_id: int, connect: str) -> None:
        friend = self.friends.friends.get(friend_steam_id)
        signal = {
            "friend_steam_id": friend_steam_id,
            "friend_name": friend.name if friend else "",
            "connect": connect,
        }
        for cb in self.on_rich_presence_join_requested:
            cb(signal)

    # -- watermark ---------------------------------------------------------

    def watermark(self) -> List[tuple]:
        return to_watermark(to_32bit_steam_id(self.client.steam_id))

    # -- sérialisation -----------------------------------------------------

    def to_proto(self) -> Dict:
        return {
            "app_id": self.client.app_id,
            "steam_id": self.client.steam_id,
            "name": self.client.name,
            "language": self.client.language,
            "initialized": self.client.initialized,
            "inventory": self.inventory.to_proto() if self.inventory else None,
            "remote_storage": self.remote_storage.to_proto(),
            "friends": self.friends.to_proto(),
            "watermark": self.watermark(),
        }