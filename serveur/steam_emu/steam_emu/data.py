"""Données de démonstration et constructeurs de profils.

Les ids et les seuils sont **propres à l'émulateur** : ils illustrent la forme
des données retail sans prétendre reproduire la saison commerciale. Les valeurs
de seuils reprennent l'exemple documenté (`0, 100, 250, 450, 700`).
"""

from __future__ import annotations

from typing import Dict, Optional

from .inventory import InventoryEngine
from .model import (
    BattlePassRuntime,
    CosmeticCollection,
    CosmeticDefinition,
    EntitlementConfig,
    EntitlementExchangeCost,
    EntitlementItemType,
    EntitlementType,
    HARD_CURRENCY_ENTITLEMENT_ID,
    LEVEL_ENTITLEMENT_ID,
    Profile,
    ProgressionItemConfig,
    ProgressionItemState,
    ProgressionKey,
    Reward,
    SeasonRuntime,
    SOFT_CURRENCY_ENTITLEMENT_ID,
    SteamDigitalCurrencyType,
    to_proto_battlepass,
)


# Entitlements de démonstration.
SOFT = SOFT_CURRENCY_ENTITLEMENT_ID          # 1
HARD = HARD_CURRENCY_ENTITLEMENT_ID          # 2
PREMIUM = 100
BANNER_1 = 200
PORTRAIT_1 = 201
SPRAY_1 = 202
EMOTE_1 = 203
UNIT_1 = 300
SEASON_CHEST = 400
PREMIUM_BUNDLE = 500

THRESHOLDS = [0, 100, 250, 450, 700]


def build_configs() -> Dict[int, EntitlementConfig]:
    return {
        SOFT: EntitlementConfig(
            key=SOFT,
            name="Soft Currency",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Currency,
        ),
        HARD: EntitlementConfig(
            key=HARD,
            name="Hard Currency",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Currency,
        ),
        PREMIUM: EntitlementConfig(
            key=PREMIUM,
            name="Warpath Premium",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Other,
            exchange_costs=[
                EntitlementExchangeCost(
                    SteamDigitalCurrencyType.UncappedHardCurrency, HARD, 500
                )
            ],
            hard_currency_cost=500,
            recipes={HARD: 500},
        ),
        LEVEL_ENTITLEMENT_ID: EntitlementConfig(
            key=LEVEL_ENTITLEMENT_ID,
            name="Warpath Level",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Other,
            recipes={HARD: 100},
        ),
        BANNER_1: EntitlementConfig(
            key=BANNER_1,
            name="Banner 1",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Cosmetic,
            cosmetic_key=1,
            rarity=2,
        ),
        PORTRAIT_1: EntitlementConfig(
            key=PORTRAIT_1,
            name="Portrait 1",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Cosmetic,
            cosmetic_key=2,
            rarity=2,
        ),
        SPRAY_1: EntitlementConfig(
            key=SPRAY_1,
            name="Spray 1",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Cosmetic,
            cosmetic_key=3,
            rarity=1,
        ),
        EMOTE_1: EntitlementConfig(
            key=EMOTE_1,
            name="Emote 1",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Cosmetic,
            cosmetic_key=4,
            rarity=1,
        ),
        UNIT_1: EntitlementConfig(
            key=UNIT_1,
            name="Unit 1",
            entitlement_type=EntitlementType.Item,
            item_type=EntitlementItemType.Unit,
            entity_key=1,
            rarity=3,
        ),
        SEASON_CHEST: EntitlementConfig(
            key=SEASON_CHEST,
            name="Season Chest",
            entitlement_type=EntitlementType.Generator,
            item_type=EntitlementItemType.Other,
            generator_items=[
                (BANNER_1, 10),
                (PORTRAIT_1, 10),
                (SPRAY_1, 25),
                (EMOTE_1, 25),
                (UNIT_1, 5),
                (SOFT, 25),
            ],
        ),
        PREMIUM_BUNDLE: EntitlementConfig(
            key=PREMIUM_BUNDLE,
            name="Premium Bundle",
            entitlement_type=EntitlementType.Bundle,
            item_type=EntitlementItemType.Other,
            bundle_items=[(BANNER_1, 1), (PORTRAIT_1, 1), (HARD, 50)],
            recipes={HARD: 150},
        ),
    }


def build_free_items() -> list[ProgressionItemConfig]:
    return [
        ProgressionItemConfig(1001, Reward(entitlements=[SOFT]), THRESHOLDS[0]),
        ProgressionItemConfig(1002, Reward(entitlements=[BANNER_1]), THRESHOLDS[1]),
        ProgressionItemConfig(1003, Reward(entitlements=[SOFT]), THRESHOLDS[2]),
        ProgressionItemConfig(1004, Reward(entitlements=[SPRAY_1]), THRESHOLDS[3]),
        ProgressionItemConfig(1005, Reward(entitlements=[HARD]), THRESHOLDS[4]),
    ]


def build_paid_items() -> list[ProgressionItemConfig]:
    return [
        ProgressionItemConfig(
            2001, Reward(entitlements=[PORTRAIT_1]), THRESHOLDS[0], requires_subscription=True
        ),
        ProgressionItemConfig(
            2002, Reward(entitlements=[UNIT_1]), THRESHOLDS[1], requires_subscription=True
        ),
        ProgressionItemConfig(
            2003, Reward(entitlements=[EMOTE_1]), THRESHOLDS[2], requires_subscription=True
        ),
        ProgressionItemConfig(
            2004, Reward(entitlements=[HARD]), THRESHOLDS[3], requires_subscription=True
        ),
        ProgressionItemConfig(
            2005, Reward(entitlements=[PREMIUM_BUNDLE]), THRESHOLDS[4], requires_subscription=True
        ),
    ]


def build_cosmetics() -> CosmeticCollection:
    collection = CosmeticCollection()
    collection.add_definition(CosmeticDefinition(1, BANNER_1, "Banner", "Banner_1"))
    collection.add_definition(CosmeticDefinition(2, PORTRAIT_1, "Portrait", "Portrait_1"))
    collection.add_definition(CosmeticDefinition(3, SPRAY_1, "Spray", "Spray_1"))
    collection.add_definition(CosmeticDefinition(4, EMOTE_1, "Emote1", "Emote_1"))
    return collection


def build_profile(
    steam_id: int = 76561198090297144,
    name: str = "Player",
    progress: int = 0,
    with_premium: bool = False,
) -> Profile:
    inventory = InventoryEngine(build_configs())
    inventory.add(SOFT, 0)
    inventory.add(HARD, 1000)
    if with_premium:
        inventory.add(PREMIUM, 1)

    battlepass = BattlePassRuntime(inventory, PREMIUM)
    battlepass.load(
        free_key=ProgressionKey(1, 100),
        paid_key=ProgressionKey(1, 200),
        free_configs=build_free_items(),
        paid_configs=build_paid_items(),
        free_states={},
        paid_states={},
        entitlement_exchange_cost=EntitlementExchangeCost(
            SteamDigitalCurrencyType.UncappedHardCurrency, HARD, 500
        ),
        price_per_level=100,
        level_currency=SteamDigitalCurrencyType.UncappedHardCurrency,
        progress=progress,
    )

    season = SeasonRuntime(1, battlepass)
    season.init_season_items(
        [BANNER_1, PORTRAIT_1, SPRAY_1, EMOTE_1, UNIT_1, PREMIUM_BUNDLE]
    )

    return Profile(
        steam_id=steam_id,
        name=name,
        stats={"battlepass_xp": progress},
        inventory=inventory,
        season=season,
        cosmetics=build_cosmetics(),
    )


# ---------------------------------------------------------------------------
# Opérations de haut niveau (utilisées par les tests et le serveur)
# ---------------------------------------------------------------------------


def grant_level(profile: Profile, track: str, level: int) -> Optional[ProgressionItemState]:
    """Accorde un palier et renvoie son état proto (comme le serveur retail)."""
    bp = profile.season.battlepass
    if track == "paid" and not bp.is_subscribed():
        return None
    runtime = bp.free if track == "free" else bp.paid
    item = runtime.get_reward_item_for_level(level)
    if item is None:
        return None
    state = ProgressionItemState.granted(item.id, item.reward)
    runtime.update_state([state])
    for entitlement_id in item.reward.entitlements:
        profile.inventory.add(entitlement_id, 1)
    bp.interleave()
    return state


def grant_premium(profile: Profile) -> None:
    profile.inventory.add(PREMIUM, 1)


def grant_currency(profile: Profile, entitlement_id: int, quantity: int) -> None:
    profile.inventory.add(entitlement_id, quantity)


def add_xp(profile: Profile, amount: int, source=None) -> None:
    from .model import StateUpdateSource

    profile.stats["battlepass_xp"] = profile.stats.get("battlepass_xp", 0) + amount
    profile.season.battlepass.update_progression_level(
        profile.stats["battlepass_xp"],
        source or StateUpdateSource.Reconcile,
    )


def season_proto(profile: Profile) -> Dict:
    return {
        "steam_id": profile.steam_id,
        "name": profile.name,
        "season_id": profile.season.season_id if profile.season else 0,
        "battlepass": to_proto_battlepass(profile.season.battlepass)
        if profile.season
        else None,
        "inventory": profile.inventory.to_proto(),
        "cosmetics": profile.cosmetics.to_loadout_proto(),
    }