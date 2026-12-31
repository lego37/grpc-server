"""Tests de l'émulateur Steam / Warpath.

Exécution :

    cd serveur/steam_emu
    python -m unittest discover -s tests -v
"""

from __future__ import annotations

import http.client
import json
import os
import sys
import threading
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from steam_emu.data import (  # noqa: E402
    BANNER_1,
    EMOTE_1,
    HARD,
    PORTRAIT_1,
    PREMIUM,
    PREMIUM_BUNDLE,
    SEASON_CHEST,
    SOFT,
    SPRAY_1,
    UNIT_1,
    add_xp,
    build_profile,
    grant_level,
    grant_premium,
)
from steam_emu.inventory import InventoryEngine  # noqa: E402
from steam_emu.model import (  # noqa: E402
    CraftItemStatus,
    EntitlementExchangeCost,
    RewardState,
    StateUpdateSource,
    SteamDigitalCurrencyType,
)
from steam_emu.server import EmulatorState, serve  # noqa: E402
from steam_emu.steam_api import (  # noqa: E402
    SteamEmulator,
    get_startup_locale,
    to_32bit_steam_id,
    to_64bit_steam_id,
    to_watermark,
    try_read_watermark,
)


class TestProgression(unittest.TestCase):
    def test_level_math(self):
        profile = build_profile(progress=300)
        bp = profile.season.battlepass
        self.assertEqual(bp.current_level, 3)
        self.assertEqual(bp.current_progress_to_next_level, 50)
        self.assertEqual(bp.total_progress_to_next_level, 200)
        self.assertEqual(bp.maximum_level, 5)

    def test_level_math_before_first_threshold(self):
        profile = build_profile(progress=0)
        bp = profile.season.battlepass
        # seuil[0]=0 : à 0, le palier 1 est déjà atteint
        self.assertEqual(bp.current_level, 1)
        self.assertEqual(bp.current_progress_to_next_level, 0)
        self.assertEqual(bp.total_progress_to_next_level, 100)

    def test_max_level(self):
        profile = build_profile(progress=10_000)
        bp = profile.season.battlepass
        self.assertEqual(bp.current_level, bp.maximum_level)
        self.assertEqual(bp.total_progress_to_next_level, 0)

    def test_interleave_merges_same_threshold(self):
        profile = build_profile()
        bp = profile.season.battlepass
        self.assertEqual(len(bp.reward_items), 5)
        first = bp.reward_items[0]
        self.assertIn(SOFT, first.reward.entitlements)
        self.assertIn(PORTRAIT_1, first.reward.entitlements)

    def test_assign_required_level_is_1_based(self):
        profile = build_profile()
        bp = profile.season.battlepass
        levels = [i.required_level for i in bp.reward_items]
        self.assertEqual(levels, [1, 2, 3, 4, 5])

    def test_update_progression_previous_on_endofgame(self):
        profile = build_profile(progress=100)
        bp = profile.season.battlepass
        old_level = bp.current_level
        add_xp(profile, 150, StateUpdateSource.EndofGame)
        self.assertEqual(bp.free.previous_level, old_level)
        self.assertEqual(bp.current_level, 3)


class TestRewards(unittest.TestCase):
    def test_grant_free_level(self):
        profile = build_profile()
        state = grant_level(profile, "free", 2)
        self.assertIsNotNone(state)
        self.assertEqual(state.state, RewardState.Granted)
        self.assertTrue(profile.inventory.is_owned(BANNER_1))
        item = profile.season.battlepass.free.get_reward_item_for_level(2)
        self.assertEqual(item.state, RewardState.Granted)
        self.assertTrue(item.just_acquired)

    def test_paid_level_requires_premium(self):
        profile = build_profile()
        self.assertIsNone(grant_level(profile, "paid", 2))
        grant_premium(profile)
        self.assertTrue(profile.season.battlepass.is_subscribed())
        state = grant_level(profile, "paid", 2)
        self.assertIsNotNone(state)
        self.assertTrue(profile.inventory.is_owned(UNIT_1))

    def test_has_claimed_all_rewards(self):
        profile = build_profile()
        bp = profile.season.battlepass
        self.assertFalse(bp.free.has_claimed_all_rewards())
        for level in range(1, 6):
            grant_level(profile, "free", level)
        self.assertTrue(bp.free.has_claimed_all_rewards())

    def test_grant_unknown_level(self):
        profile = build_profile()
        self.assertIsNone(grant_level(profile, "free", 99))


class TestInventory(unittest.TestCase):
    def test_craft_bundle(self):
        profile = build_profile()
        inv = profile.inventory
        before = inv.get_total_item_count(HARD)
        status = inv.craft_items(PREMIUM_BUNDLE, HARD, 1)
        self.assertEqual(status, CraftItemStatus.OK)
        self.assertEqual(inv.get_total_item_count(HARD), before - 150 + 50)
        self.assertTrue(inv.is_owned(BANNER_1))
        self.assertTrue(inv.is_owned(PORTRAIT_1))

    def test_craft_too_many(self):
        profile = build_profile()
        status = profile.inventory.craft_items(PREMIUM_BUNDLE, HARD, 51)
        self.assertEqual(status, CraftItemStatus.TOO_MANY_ITEMS)

    def test_craft_missing_recipe(self):
        profile = build_profile()
        status = profile.inventory.craft_items(PREMIUM_BUNDLE, SOFT, 1)
        self.assertEqual(status, CraftItemStatus.NO_RECIPE_FOUND)

    def test_convert_duplicates(self):
        profile = build_profile()
        inv = profile.inventory
        inv.add(BANNER_1, 3)
        hard_before = inv.get_total_item_count(HARD)
        result = inv.convert_duplicates()
        self.assertEqual(inv.get_total_item_count(BANNER_1), 1)
        self.assertEqual(inv.get_total_item_count(HARD), hard_before + 2)
        self.assertIn(HARD, result)

    def test_generator(self):
        profile = build_profile()
        result = profile.inventory.run_generator(SEASON_CHEST, 10)
        self.assertTrue(result.was_successful)
        self.assertEqual(sum(result.results.values()), 10)

    def test_generator_invalid(self):
        profile = build_profile()
        result = profile.inventory.run_generator(999_999, 1)
        self.assertFalse(result.was_successful)

    def test_start_purchase(self):
        profile = build_profile()
        status = profile.inventory.start_purchase(PREMIUM, 1)
        self.assertEqual(int(status), 0)
        self.assertTrue(profile.inventory.is_owned(PREMIUM))


class TestPremiumAndLevels(unittest.TestCase):
    def test_subscription_price(self):
        profile = build_profile()
        self.assertEqual(profile.season.battlepass.subscription_price(), 500)

    def test_purchase_levels(self):
        profile = build_profile()
        bp = profile.season.battlepass
        hard_before = profile.inventory.get_total_item_count(HARD)
        self.assertTrue(bp.has_enough_currency(2))
        status = bp.purchase_levels(2)
        self.assertEqual(int(status), 0)
        self.assertEqual(profile.inventory.get_total_item_count(HARD), hard_before - 200)
        self.assertEqual(bp.current_level, 3)

    def test_purchase_levels_insufficient(self):
        profile = build_profile()
        bp = profile.season.battlepass
        profile.inventory.remove(HARD, profile.inventory.get_total_item_count(HARD))
        self.assertFalse(bp.has_enough_currency(2))

    def test_level_purchase_currency_uses_exchange_cost(self):
        # Prouvé retail : le solde est contrôlé sur
        # EntitlementExchangeCost.EntitlementKey, pas LevelPurchaseCurrencyType.
        profile = build_profile()
        bp = profile.season.battlepass
        bp.entitlement_exchange_cost = EntitlementExchangeCost(
            SteamDigitalCurrencyType.UncappedSoftCurrency, SOFT, 500
        )
        self.assertEqual(bp.level_purchase_currency(), SOFT)
        self.assertFalse(bp.has_enough_currency(1))   # solde soft = 0
        profile.inventory.add(SOFT, 1000)
        self.assertTrue(bp.has_enough_currency(1))


class TestSteamApi(unittest.TestCase):
    def test_auth_ticket(self):
        emu = SteamEmulator()
        emu.init()
        ticket = emu.user.get_auth_session_ticket()
        self.assertIsNotNone(ticket)
        result = emu.user.begin_auth_session(ticket.data, emu.client.steam_id)
        self.assertTrue(result["success"])

    def test_auth_wrong_app(self):
        emu = SteamEmulator()
        emu.init(480)
        self.assertFalse(emu.client.app_id == 2820350)
        emu2 = SteamEmulator()
        emu2.init()
        ticket = emu2.user.get_auth_session_ticket()
        result = emu.user.begin_auth_session(ticket.data, emu2.client.steam_id)
        self.assertFalse(result["success"])

    def test_remote_storage_quota(self):
        from steam_emu.steam_api import SteamRemoteStorage

        storage = SteamRemoteStorage()
        for i in range(10):
            self.assertTrue(storage.file_write("f%d" % i, b"x"))
        self.assertFalse(storage.file_write("f10", b"x"))
        self.assertEqual(storage.validate_quota_usages(), 0)

    def test_watermark_roundtrip(self):
        steam_id32 = to_32bit_steam_id(76561198090297144)
        wm = to_watermark(steam_id32)
        self.assertEqual(try_read_watermark(wm), steam_id32)

    def test_steam_id_conversion(self):
        self.assertEqual(to_64bit_steam_id(to_32bit_steam_id(76561198090297144)), 76561198090297144)

    def test_locale(self):
        self.assertEqual(get_startup_locale("french"), "fr-FR")
        self.assertEqual(get_startup_locale("english"), "en-US")
        self.assertIsNone(get_startup_locale("klingon"))


class TestServer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.state = EmulatorState()
        cls.httpd, _ = serve("127.0.0.1", 0, cls.state)
        cls.port = cls.httpd.server_address[1]
        cls.thread = threading.Thread(target=cls.httpd.serve_forever, daemon=True)
        cls.thread.start()

    @classmethod
    def tearDownClass(cls):
        cls.httpd.shutdown()
        cls.httpd.server_close()
        cls.thread.join(timeout=5)

    def _get(self, path):
        conn = http.client.HTTPConnection("127.0.0.1", self.port, timeout=5)
        conn.request("GET", path)
        resp = conn.getresponse()
        data = resp.read()
        conn.close()
        return resp.status, json.loads(data.decode("utf-8"))

    def _post(self, path, payload):
        body = json.dumps(payload).encode("utf-8")
        conn = http.client.HTTPConnection("127.0.0.1", self.port, timeout=5)
        conn.request("POST", path, body, {"Content-Type": "application/json"})
        resp = conn.getresponse()
        data = resp.read()
        conn.close()
        return resp.status, json.loads(data.decode("utf-8"))

    def test_get_battlepass(self):
        status, data = self._get("/emu/battlepass")
        self.assertEqual(status, 200)
        self.assertEqual(data["maximum_level"], 5)

    def test_post_xp(self):
        status, data = self._post("/emu/battlepass/xp", {"amount": 300})
        self.assertEqual(status, 200)
        self.assertEqual(data["current_level"], 3)

    def test_steam_ownership(self):
        status, data = self._get(
            "/ISteamUser/CheckAppOwnership/v1?steamid=%d&appid=2820350"
            % self.state.steam.client.steam_id
        )
        self.assertEqual(status, 200)
        self.assertTrue(data["ownsapp"])

    def test_post_login(self):
        status, data = self._post(
            "/emu/login",
            {"steam_auth_ticket": "", "steam_id": self.state.steam.client.steam_id},
        )
        self.assertEqual(status, 200)
        self.assertTrue(data["success"])


if __name__ == "__main__":
    unittest.main(verbosity=2)