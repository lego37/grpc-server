"""Serveur HTTP de l'émulateur Steam / Warpath.

Expose :

1. une **Web API Steam** minimale (`AuthenticateUserTicket`,
   `GetPlayerSummaries`, `CheckAppOwnership`) ;
2. une **API d'émulation** (`/emu/...`) pour l'inventaire, les générateurs,
   le craft, les achats, le battle pass et les cosmétiques.

Aucune dépendance externe : `http.server` + `json`.
"""

from __future__ import annotations

import base64
import json
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from typing import Any, Dict, Optional, Tuple
from urllib.parse import parse_qs, urlparse

from .data import (
    add_xp,
    build_profile,
    grant_currency,
    grant_level,
    grant_premium,
    season_proto,
)
from .model import (
    CraftItemStatus,
    PurchaseItemStatus,
    SteamDigitalCurrencyType,
)
from .steam_api import SteamEmulator, get_startup_locale, to_32bit_steam_id


class EmulatorState:
    """État partagé entre les requêtes (un seul joueur par défaut)."""

    def __init__(self, steam_id: int = 76561198090297144, name: str = "Player"):
        self.lock = threading.RLock()
        self.profile = build_profile(steam_id=steam_id, name=name)
        self.steam = SteamEmulator(inventory=self.profile.inventory)
        self.steam.client.steam_id = steam_id
        self.steam.client.name = name
        self.steam.init()
        self.steam.on_inventory_updated.append(lambda _inv: None)
        self.steam.on_micro_txn.append(self._on_microtxn)
        self.last_microtxn: Optional[Dict] = None

    def _on_microtxn(self, app_id: int, order_id: int, authorized: bool) -> None:
        self.last_microtxn = {
            "app_id": app_id,
            "order_id": order_id,
            "authorized": authorized,
        }
        self.steam.publish_inventory_updated()

    # -- assistants --------------------------------------------------------

    @property
    def battlepass(self):
        return self.profile.season.battlepass

    def profile_json(self) -> Dict:
        return {
            "profile": season_proto(self.profile),
            "steam": self.steam.to_proto(),
            "microtxn": self.last_microtxn,
        }


# ---------------------------------------------------------------------------
# Handler
# ---------------------------------------------------------------------------


class EmulatorHandler(BaseHTTPRequestHandler):
    state: EmulatorState  # injecté par `serve`
    server_version = "BattleAcesSteamEmu/1.0"

    # -- helpers -----------------------------------------------------------

    def _send(self, status: int, payload: Any) -> None:
        body = json.dumps(payload, indent=2, ensure_ascii=False).encode("utf-8")
        self.send_response(status)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.send_header("Access-Control-Allow-Origin", "*")
        self.send_header("Access-Control-Allow-Headers", "*")
        self.end_headers()
        self.wfile.write(body)

    def _body(self) -> Dict:
        length = int(self.headers.get("Content-Length", "0") or 0)
        if length <= 0:
            return {}
        raw = self.rfile.read(length)
        try:
            return json.loads(raw.decode("utf-8"))
        except (UnicodeDecodeError, json.JSONDecodeError):
            return {}

    def _split(self) -> Tuple[str, Dict[str, list]]:
        parsed = urlparse(self.path)
        return parsed.path.rstrip("/") or "/", parse_qs(parsed.query)

    # -- routage -----------------------------------------------------------

    def do_OPTIONS(self) -> None:  # noqa: N802
        self._send(204, {})

    def do_GET(self) -> None:  # noqa: N802
        path, query = self._split()
        try:
            with self.state.lock:
                self._route_get(path, query)
        except Exception as exc:  # pragma: no cover - garde-fou
            self._send(500, {"error": type(exc).__name__, "message": str(exc)})

    def do_POST(self) -> None:  # noqa: N802
        path, query = self._split()
        body = self._body()
        try:
            with self.state.lock:
                self._route_post(path, query, body)
        except Exception as exc:  # pragma: no cover - garde-fou
            self._send(500, {"error": type(exc).__name__, "message": str(exc)})

    # -- GET ---------------------------------------------------------------

    def _route_get(self, path: str, query: Dict[str, list]) -> None:
        if path in ("/", "/emu"):
            self._send(200, self.state.profile_json())
            return

        if path == "/emu/profile":
            self._send(200, self.state.profile_json())
            return

        if path == "/emu/inventory":
            self._send(200, self.state.profile.inventory.to_proto())
            return

        if path == "/emu/battlepass":
            self._send(200, self.state.battlepass.to_proto())
            return

        if path == "/emu/cosmetics":
            self._send(
                200,
                {
                    "definitions": {
                        str(k): vars(v) for k, v in self.state.profile.cosmetics.definitions.items()
                    },
                    "loadout": self.state.profile.cosmetics.to_loadout_proto(),
                },
            )
            return

        if path == "/emu/steam":
            self._send(200, self.state.steam.to_proto())
            return

        if path == "/emu/locale":
            lang = self.state.steam.utils.game_language
            self._send(200, {"language": lang, "locale": get_startup_locale(lang)})
            return

        if path.startswith("/emu/steam/remote/"):
            name = path[len("/emu/steam/remote/") :]
            data = self.state.steam.remote_storage.file_read(name)
            if data is None:
                self._send(404, {"error": "NotFound", "name": name})
            else:
                self._send(
                    200,
                    {
                        "name": name,
                        "data_base64": base64.b64encode(data).decode("ascii"),
                        "size": len(data),
                    },
                )
            return

        # Web API Steam
        if path == "/ISteamUserAuth/AuthenticateUserTicket/v1":
            appid = int(query.get("appid", ["0"])[0])
            ticket = query.get("ticket", [""])[0]
            steam_id = int(query.get("steamid", [str(self.state.steam.client.steam_id)])[0])
            self._send(200, self.state.steam.authenticate_user_ticket(appid, ticket, steam_id))
            return

        if path == "/ISteamUser/GetPlayerSummaries/v2":
            raw = query.get("steamids", [""])[0]
            ids = [int(x) for x in raw.split(",") if x.strip().isdigit()]
            self._send(200, self.state.steam.get_player_summaries(ids))
            return

        if path == "/ISteamUser/CheckAppOwnership/v1":
            steam_id = int(query.get("steamid", [str(self.state.steam.client.steam_id)])[0])
            appid = int(query.get("appid", [str(self.state.steam.client.app_id)])[0])
            self._send(200, self.state.steam.check_app_ownership(steam_id, appid))
            return

        self._send(404, {"error": "NotFound", "path": path})

    # -- POST --------------------------------------------------------------

    def _route_post(self, path: str, query: Dict[str, list], body: Dict) -> None:
        if path == "/emu/login":
            self._login(body)
            return

        if path == "/emu/inventory/grant":
            entitlement_id = int(body["entitlement_id"])
            quantity = int(body.get("quantity", 1))
            grant_currency(self.state.profile, entitlement_id, quantity)
            self._send(200, self.state.profile.inventory.to_proto())
            return

        if path == "/emu/inventory/duplicates":
            result = self.state.profile.inventory.convert_duplicates(
                bool(body.get("auto_protection", True))
            )
            self._send(
                200,
                {"converted": {str(k): v for k, v in result.items()},
                 "inventory": self.state.profile.inventory.to_proto()},
            )
            return

        if path == "/emu/generator":
            generator_id = int(body["generator_id"])
            count = int(body.get("count", 1))
            result = self.state.profile.inventory.run_generator(generator_id, count)
            self._send(
                200,
                {
                    "results": {str(k): v for k, v in result.results.items()},
                    "continuation": {
                        str(k): v for k, v in result.continuation_results.items()
                    },
                    "success": result.was_successful,
                    "inventory": self.state.profile.inventory.to_proto(),
                },
            )
            return

        if path == "/emu/craft":
            target = int(body["target"])
            ingredient = int(body["ingredient"])
            instances = int(body.get("instances", 1))
            status = self.state.profile.inventory.craft_items(target, ingredient, instances)
            self._send(
                200,
                {"status": int(status), "name": CraftItemStatus(status).name,
                 "inventory": self.state.profile.inventory.to_proto()},
            )
            return

        if path == "/emu/purchase":
            entitlement = int(body["entitlement"])
            amount = int(body.get("amount", 1))
            status = self.state.profile.inventory.start_purchase(entitlement, amount)
            self.state.steam.queue_microtxn(1, status == PurchaseItemStatus.OK)
            self.state.steam.run_callbacks()
            self._send(
                200,
                {"status": int(status), "name": PurchaseItemStatus(status).name,
                 "microtxn": self.state.last_microtxn},
            )
            return

        if path == "/emu/battlepass/xp":
            amount = int(body["amount"])
            add_xp(self.state.profile, amount)
            self._send(200, self.state.battlepass.to_proto())
            return

        if path == "/emu/battlepass/grant-level":
            track = str(body.get("track", "free"))
            level = int(body["level"])
            state = grant_level(self.state.profile, track, level)
            if state is None:
                self._send(404, {"error": "LevelNotFound", "level": level})
                return
            self._send(
                200,
                {
                    "granted": {
                        "track": track,
                        "level": level,
                        "id": state.id,
                        "state": int(state.state),
                        "entitlements": list(state.granted_reward.entitlements)
                        if state.granted_reward
                        else [],
                    },
                    "battlepass": self.state.battlepass.to_proto(),
                },
            )
            return

        if path == "/emu/battlepass/grant-premium":
            grant_premium(self.state.profile)
            self._send(
                200,
                {
                    "is_subscribed": self.state.battlepass.is_subscribed(),
                    "battlepass": self.state.battlepass.to_proto(),
                },
            )
            return

        if path == "/emu/battlepass/purchase-levels":
            count = int(body["count"])
            enough = self.state.battlepass.has_enough_currency(count)
            status = self.state.battlepass.purchase_levels(count) if enough else None
            self._send(
                200,
                {
                    "has_enough_currency": enough,
                    "status": int(status) if status is not None else None,
                    "battlepass": self.state.battlepass.to_proto(),
                    "inventory": self.state.profile.inventory.to_proto(),
                },
            )
            return

        if path == "/emu/cosmetics/equip":
            slot = str(body["slot"])
            item_id = body.get("item_id")
            self.state.profile.cosmetics.equip(
                slot, int(item_id) if item_id is not None else None
            )
            self._send(200, {"loadout": self.state.profile.cosmetics.to_loadout_proto()})
            return

        if path == "/emu/steam/remote":
            name = str(body["name"])
            data = base64.b64decode(body.get("data_base64", ""))
            ok = self.state.steam.remote_storage.file_write(name, data)
            self._send(
                200 if ok else 409,
                {"ok": ok, "remote_storage": self.state.steam.remote_storage.to_proto()},
            )
            return

        if path == "/emu/steam/richpresence":
            key = str(body["key"])
            value = str(body["value"])
            ok = self.state.steam.friends.set_rich_presence(key, value)
            self._send(200, {"ok": ok, "friends": self.state.steam.friends.to_proto()})
            return

        if path == "/emu/steam/join":
            friend = int(body["friend_steam_id"])
            connect = str(body["connect"])
            received: list = []
            self.state.steam.on_rich_presence_join_requested.append(received.append)
            self.state.steam.request_join(friend, connect)
            self._send(200, {"signal": received[0] if received else None})
            return

        self._send(404, {"error": "NotFound", "path": path})

    # -- login -------------------------------------------------------------

    def _login(self, body: Dict) -> None:
        ticket_hex = body.get("steam_auth_ticket", "")
        steam_id = int(body.get("steam_id", self.state.steam.client.steam_id))
        name = body.get("name", self.state.steam.client.name)

        # Ticket factice accepté en mode émulation : on vérifie la forme.
        if ticket_hex:
            try:
                ticket = bytes.fromhex(ticket_hex)
            except ValueError:
                ticket = b""
        else:
            ticket = b""

        auth = self.state.steam.user.begin_auth_session(
            ticket or self.state.steam.user.get_auth_session_ticket().data, steam_id
        )
        self.state.steam.client.steam_id = steam_id
        self.state.steam.client.name = name
        self.state.profile.steam_id = steam_id
        self.state.profile.name = name
        self._send(
            200,
            {
                "success": auth.get("success", False),
                "auth": auth,
                "profile": season_proto(self.state.profile),
            },
        )

    # -- logs --------------------------------------------------------------

    def log_message(self, fmt: str, *args: Any) -> None:  # noqa: A003
        # Journal compact, sans bruit.
        print("[steam_emu] %s - %s" % (self.address_string(), fmt % args))


# ---------------------------------------------------------------------------
# Lancement
# ---------------------------------------------------------------------------


def serve(host: str = "127.0.0.1", port: int = 8765, state: Optional[EmulatorState] = None):
    state = state or EmulatorState()
    handler = type("BoundEmulatorHandler", (EmulatorHandler,), {"state": state})
    httpd = ThreadingHTTPServer((host, port), handler)
    return httpd, state