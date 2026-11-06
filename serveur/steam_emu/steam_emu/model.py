"""Modèle de données de l'émulateur Steam / Warpath.

Ce module reprend les types prouvés dans `DiffableCs` et les protos
`RGame.Generated` :

- `Entitlement`, `EntitlementConfig`, `InventoryItem`
- `Reward`, `RewardState`, `RewardType`
- `ProgressionItemConfig`, `ProgressionItemState`, `ProgressionRuntime`
- `BattlePassRuntime`, `SeasonRuntime`
- `CosmeticDefinition`, `CosmeticLoadout`
- `Profile`

Les noms et sémantiques suivent le retail ; les valeurs numériques sont des
constantes de l'émulateur, pas des ids retail.
"""

from __future__ import annotations

import itertools
import time
from dataclasses import dataclass, field
from enum import IntEnum
from typing import Dict, Iterable, List, Optional, Sequence, Tuple


# ---------------------------------------------------------------------------
# Enums (valeurs prouvées)
# ---------------------------------------------------------------------------


class EntitlementType(IntEnum):
    Item = 0
    Bundle = 1
    Generator = 2


class EntitlementItemType(IntEnum):
    Invalid = 0
    Cosmetic = 1
    Unit = 2
    Currency = 3
    Other = 4


class RewardState(IntEnum):
    None_ = 0
    Pending = 1
    Granted = 2


class RewardType(IntEnum):
    Entitlement = 0
    FeatureUnlock = 1
    Stat = 2


class SteamDigitalCurrencyType(IntEnum):
    Invalid = 0
    UncappedHardCurrency = 2
    UncappedSoftCurrency = 3


class StateUpdateSource(IntEnum):
    Login = 0
    EndofGame = 1
    Reconcile = 2
    GrantQuest = 3


class ProgressionSourceType(IntEnum):
    Global = 0
    Season = 1
    Local = 2


class SteamRemoteStorageError(IntEnum):
    Ok = 0
    Uninitialized = 1
    MaxFilesInStorage = 2
    InsufficientStorage = 3


class CraftItemStatus(IntEnum):
    OK = 0
    TOO_MANY_ITEMS = 1
    MISSING_DEFINITION = 2
    NO_RECIPE_FOUND = 3
    REQUIRED_ITEMS_NOT_FOUND = 4
    UNIQUE_ITEM_ALREADY_PURCHASED = 5
    PENDING_INVENTORY_ACTION_EXISTS = 6
    FAILED = 7
    NONE = 8


class PurchaseItemStatus(IntEnum):
    OK = 0
    UNIQUE_ITEM_ALREADY_PURCHASED = 1
    PENDING_INVENTORY_ACTION_EXISTS = 2
    MISSING_DEFINITION = 3
    NONE = 4


# ---------------------------------------------------------------------------
# Entitlements / inventaire
# ---------------------------------------------------------------------------


@dataclass
class EntitlementExchangeCost:
    currency_type: SteamDigitalCurrencyType
    entitlement_key: int
    cost_amount: int

    def can_purchase(self, amount: int) -> bool:
        return amount >= 0 and self.cost_amount >= 0

    def is_digital_currency(self) -> bool:
        return self.currency_type in (
            SteamDigitalCurrencyType.UncappedHardCurrency,
            SteamDigitalCurrencyType.UncappedSoftCurrency,
        )


@dataclass
class EntitlementConfig:
    key: int
    name: str = ""
    inventory_def_id: int = 0
    entitlement_type: EntitlementType = EntitlementType.Item
    item_type: EntitlementItemType = EntitlementItemType.Other
    cosmetic_key: Optional[int] = None
    entity_key: Optional[int] = None
    rarity: int = 0
    exchange_costs: List[EntitlementExchangeCost] = field(default_factory=list)
    soft_currency_cost: int = 0
    hard_currency_cost: int = 0
    is_cbt_only: bool = False
    # Recettes : ingrédient -> coût par instance (émulation de CraftItems).
    recipes: Dict[int, int] = field(default_factory=dict)
    # Générateur : liste (entitlement_id, weight)
    generator_items: List[Tuple[int, int]] = field(default_factory=list)
    # Bundle : liste (entitlement_id, quantity)
    bundle_items: List[Tuple[int, int]] = field(default_factory=list)

    def try_get_exchange_cost(
        self, exchange_entitlement: int
    ) -> Optional[EntitlementExchangeCost]:
        for cost in self.exchange_costs:
            if cost.entitlement_key == exchange_entitlement:
                return cost
        return None


@dataclass
class InventoryItem:
    entitlement_id: int
    quantity: int = 1
    instance_id: int = field(default_factory=lambda: next(_instance_ids))

    def __post_init__(self) -> None:
        if self.quantity < 0:
            raise ValueError("quantity must be >= 0")


_instance_ids = itertools.count(1)


@dataclass
class RewardItemEntitlement:
    id: int


@dataclass
class Reward:
    reward_type: RewardType = RewardType.Entitlement
    entitlements: List[int] = field(default_factory=list)
    features: List[str] = field(default_factory=list)
    stats: Dict[str, int] = field(default_factory=dict)

    def is_empty(self) -> bool:
        return not self.entitlements and not self.features and not self.stats

    def merge_with(self, other: "Reward") -> None:
        for e in other.entitlements:
            if e not in self.entitlements:
                self.entitlements.append(e)
        for f in other.features:
            if f not in self.features:
                self.features.append(f)
        for k, v in other.stats.items():
            self.stats[k] = self.stats.get(k, 0) + v

    def copy(self) -> "Reward":
        return Reward(
            reward_type=self.reward_type,
            entitlements=list(self.entitlements),
            features=list(self.features),
            stats=dict(self.stats),
        )


# ---------------------------------------------------------------------------
# Progression / Warpath
# ---------------------------------------------------------------------------


@dataclass
class ProgressionItemConfig:
    id: int
    reward: Reward
    required_progress: int
    requires_subscription: bool = False


@dataclass
class ProgressionItemState:
    id: int
    state: RewardState = RewardState.None_
    granted_reward: Optional[Reward] = None
    steam_request_id: int = 0
    unix_time_seconds: int = 0

    @classmethod
    def granted(cls, item_id: int, reward: Reward) -> "ProgressionItemState":
        return cls(
            id=item_id,
            state=RewardState.Granted,
            granted_reward=reward.copy(),
            unix_time_seconds=int(time.time()),
        )


@dataclass
class ProgressionRewardItemRuntime:
    id: int
    requires_subscription: bool = False
    state: RewardState = RewardState.None_
    reward: Reward = field(default_factory=Reward)
    criteria_progress: int = 0
    required_level: int = 0
    required_progress: int = 0
    just_acquired: bool = False
    last_actioned: int = 0

    @classmethod
    def from_config(
        cls, config: ProgressionItemConfig, state: Optional[ProgressionItemState]
    ) -> "ProgressionRewardItemRuntime":
        reward = config.reward.copy()
        st = RewardState.None_
        last = 0
        if state is not None:
            st = state.state
            last = state.unix_time_seconds
            if state.granted_reward is not None:
                reward = state.granted_reward.copy()
        return cls(
            id=config.id,
            requires_subscription=config.requires_subscription,
            state=st,
            reward=reward,
            criteria_progress=config.required_progress,
            required_progress=config.required_progress,
            last_actioned=last,
        )

    def update_state(self, state: ProgressionItemState) -> None:
        old = self.state
        self.just_acquired = (
            old != RewardState.Granted and state.state == RewardState.Granted
        )
        self.state = state.state
        self.last_actioned = state.unix_time_seconds
        if state.granted_reward is not None:
            self.reward = state.granted_reward.copy()

    @property
    def item_claimed(self) -> bool:
        return self.state == RewardState.Granted

    @property
    def item_pending(self) -> bool:
        return self.state == RewardState.Pending

    @property
    def item_locked(self) -> bool:
        return self.state == RewardState.None_


@dataclass
class ProgressionKey:
    season_id: int
    progression_id: int


class ProgressionRuntime:
    """Réplique de `Uncapped.UI.ProgressionRuntime`."""

    def __init__(self, key: ProgressionKey, reward_items: Sequence[ProgressionRewardItemRuntime]):
        self.key = key
        self.reward_items: List[ProgressionRewardItemRuntime] = list(reward_items)
        self.max_level_progress: int = 0
        self.current_level: int = 0
        self.current_total_progress: int = 0
        self.current_progress_to_next_level: int = 0
        self.total_progress_to_next_level: int = 0
        self.previous_level: int = 0
        self.previous_progress_to_next_level: int = 0
        self.previous_total_progress_to_next_level: int = 0
        self.previous_total_progress: int = 0
        self.updated_callbacks: List = []
        self.assign_progression_required_level()

    # -- construction -----------------------------------------------------

    @classmethod
    def from_configs(
        cls, key: ProgressionKey, configs: Sequence[ProgressionItemConfig],
        states: Dict[int, ProgressionItemState], is_free: bool,
    ) -> "ProgressionRuntime":
        items = [
            ProgressionRewardItemRuntime.from_config(
                ProgressionItemConfig(
                    id=c.id,
                    reward=c.reward,
                    required_progress=c.required_progress,
                    requires_subscription=not is_free,
                ),
                states.get(c.id),
            )
            for c in configs
        ]
        runtime = cls(key, items)
        runtime.merge_rewards_by_required_progress()
        runtime.assign_progression_required_level()
        return runtime

    # -- algorithmes -------------------------------------------------------

    def assign_progression_required_level(self) -> None:
        for i, item in enumerate(self.reward_items):
            item.required_level = i + 1
            item.required_progress = item.criteria_progress
            if i > 0 and item.required_progress <= self.reward_items[i - 1].required_progress:
                # Le retail log une erreur ; on lève pour rendre le problème visible.
                raise ValueError(
                    "Required progress for level %d is the same as the previous "
                    "level in progression %d." % (i + 1, self.key.progression_id)
                )

    def merge_rewards_by_required_progress(self) -> None:
        """Fusionne les paliers de même seuil (gratuit + premium)."""
        merged: List[ProgressionRewardItemRuntime] = []
        for item in sorted(self.reward_items, key=lambda x: x.required_progress):
            if merged and merged[-1].required_progress == item.required_progress:
                merged[-1].reward.merge_with(item.reward)
                merged[-1].requires_subscription = (
                    merged[-1].requires_subscription and item.requires_subscription
                )
            else:
                merged.append(item)
        self.reward_items = merged

    def update_progression_level(
        self, progress: int, source: StateUpdateSource = StateUpdateSource.Reconcile
    ) -> None:
        if progress < 0:
            raise ValueError("progress must be >= 0")

        if source == StateUpdateSource.EndofGame:
            self.previous_total_progress = self.current_total_progress
            self.previous_level = self.current_level
            self.previous_progress_to_next_level = self.current_progress_to_next_level
            self.previous_total_progress_to_next_level = self.total_progress_to_next_level

        self.current_total_progress = progress

        level = 0
        while (
            level < len(self.reward_items)
            and self.reward_items[level].required_progress <= progress
        ):
            level += 1

        if level >= len(self.reward_items):
            self.current_level = len(self.reward_items)
            total = self.reward_items[-1].required_progress if self.reward_items else 0
            self.current_progress_to_next_level = progress - total
            self.total_progress_to_next_level = 0
        else:
            current = self.reward_items[level].required_progress
            previous = 0 if level == 0 else self.reward_items[level - 1].required_progress
            self.current_level = level
            self.current_progress_to_next_level = progress - previous
            self.total_progress_to_next_level = current - previous

        self.max_level_progress = (
            self.reward_items[-1].required_progress if self.reward_items else 0
        )
        for cb in self.updated_callbacks:
            cb(self)

    def update_state(self, states: Iterable[ProgressionItemState]) -> None:
        by_id = {s.id: s for s in states}
        for item in self.reward_items:
            st = by_id.get(item.id)
            if st is not None:
                item.update_state(st)

    def get_reward_item_for_level(self, level: int) -> Optional[ProgressionRewardItemRuntime]:
        if level < 1 or level > len(self.reward_items):
            return None
        return self.reward_items[level - 1]

    def get_all_locked_items_to_level(self, level: int) -> List[ProgressionRewardItemRuntime]:
        out = []
        for i in range(1, level + 1):
            item = self.get_reward_item_for_level(i)
            if item is not None and item.state != RewardState.Granted:
                out.append(item)
        return out

    def has_claimed_all_rewards(self) -> bool:
        return all(i.state == RewardState.Granted for i in self.reward_items)

    def get_total_progress_to_level(self, level: int) -> int:
        item = self.get_reward_item_for_level(level)
        return item.required_progress if item is not None else self.max_level_progress

    @property
    def maximum_level(self) -> int:
        return len(self.reward_items)


class BattlePassRuntime:
    """Réplique de `BattlePassRuntime : ProgressionRuntime`."""

    def __init__(self, inventory, entitlement_key: int):
        self.inventory = inventory
        self.battlepass_entitlement_key = entitlement_key
        self.free: ProgressionRuntime = ProgressionRuntime(ProgressionKey(0, 0), [])
        self.paid: ProgressionRuntime = ProgressionRuntime(ProgressionKey(0, 0), [])
        self.reward_items: List[ProgressionRewardItemRuntime] = []
        self.entitlement_exchange_cost: Optional[EntitlementExchangeCost] = None
        self.price_per_level: int = 0
        self.level_purchase_currency_type = (
            SteamDigitalCurrencyType.UncappedHardCurrency
        )

        # Délègue les propriétés de progression à la track gratuite fusionnée.
        self.current_level = 0
        self.current_progress_to_next_level = 0
        self.total_progress_to_next_level = 0
        self.max_level_progress = 0
        self.maximum_level = 0
        self.updated_callbacks: List = []

    # -- construction -----------------------------------------------------

    def load(
        self,
        free_key: ProgressionKey,
        paid_key: ProgressionKey,
        free_configs: Sequence[ProgressionItemConfig],
        paid_configs: Sequence[ProgressionItemConfig],
        free_states: Dict[int, ProgressionItemState],
        paid_states: Dict[int, ProgressionItemState],
        entitlement_exchange_cost: Optional[EntitlementExchangeCost] = None,
        price_per_level: int = 100,
        level_currency: SteamDigitalCurrencyType = (
            SteamDigitalCurrencyType.UncappedHardCurrency
        ),
        progress: int = 0,
        source: StateUpdateSource = StateUpdateSource.Login,
    ) -> None:
        self.free = ProgressionRuntime.from_configs(free_key, free_configs, free_states, True)
        self.paid = ProgressionRuntime.from_configs(paid_key, paid_configs, paid_states, False)
        self.entitlement_exchange_cost = entitlement_exchange_cost
        self.price_per_level = price_per_level
        self.level_purchase_currency_type = level_currency
        self.interleave()
        self.update_progression_level(progress, source)

    def interleave(self) -> None:
        """Fusionne free + paid par `RequiredProgress` puis assigne les niveaux.

        Deux paliers de même seuil (un gratuit, un premium) sont regroupés en un
        palier synthétique : la récompense est l'union, et l'état est `Granted`
        dès qu'une des deux tracks l'est.
        """
        groups: Dict[int, List[ProgressionRewardItemRuntime]] = {}
        for item in list(self.free.reward_items) + list(self.paid.reward_items):
            groups.setdefault(item.required_progress, []).append(item)

        merged: List[ProgressionRewardItemRuntime] = []
        for threshold in sorted(groups.keys()):
            sources = groups[threshold]
            reward = Reward()
            state = RewardState.None_
            for src in sources:
                reward.merge_with(src.reward)
                if src.state == RewardState.Granted:
                    state = RewardState.Granted
                elif src.state == RewardState.Pending and state == RewardState.None_:
                    state = RewardState.Pending
            merged.append(
                ProgressionRewardItemRuntime(
                    id=min(s.id for s in sources),
                    requires_subscription=all(s.requires_subscription for s in sources),
                    state=state,
                    reward=reward,
                    criteria_progress=threshold,
                    required_progress=threshold,
                )
            )

        self.reward_items = merged
        for i, item in enumerate(self.reward_items):
            item.required_level = i + 1
        self.maximum_level = len(self.reward_items)
        self.max_level_progress = (
            self.reward_items[-1].required_progress if self.reward_items else 0
        )

    def update_progression_level(
        self, progress: int, source: StateUpdateSource = StateUpdateSource.Reconcile
    ) -> None:
        if source == StateUpdateSource.EndofGame:
            self.free.previous_total_progress = self.free.current_total_progress
        for runtime in (self.free, self.paid):
            runtime.update_progression_level(progress, source)
        self._sync_progress_fields()
        for cb in self.updated_callbacks:
            cb(self)

    def _sync_progress_fields(self) -> None:
        src = self.free
        self.current_level = src.current_level
        self.current_progress_to_next_level = src.current_progress_to_next_level
        self.total_progress_to_next_level = src.total_progress_to_next_level
        self.max_level_progress = src.max_level_progress
        self.maximum_level = len(self.reward_items)

    def update_state(
        self,
        free_states: Iterable[ProgressionItemState],
        paid_states: Iterable[ProgressionItemState],
        progress: Optional[int] = None,
        source: StateUpdateSource = StateUpdateSource.Reconcile,
    ) -> None:
        self.free.update_state(free_states)
        self.paid.update_state(paid_states)
        self.interleave()
        if progress is not None:
            self.update_progression_level(progress, source)

    # -- premium ----------------------------------------------------------

    def is_subscribed(self) -> bool:
        return self.inventory.is_owned(self.battlepass_entitlement_key)

    def subscription_price(self) -> int:
        if self.entitlement_exchange_cost is None:
            return 0
        return self.entitlement_exchange_cost.cost_amount

    # -- achat de niveaux -------------------------------------------------

    def total_level_purchase_price(self, count: int) -> int:
        if count < 0:
            raise ValueError("count must be >= 0")
        return count * self.price_per_level

    def level_purchase_currency(self) -> int:
        """Entitlement de monnaie du contrôle de solde.

        Prouvé (build retail) : `HasEnoughCurrency` utilise
        `EntitlementExchangeCost.EntitlementKey`, pas `LevelPurchaseCurrencyType`.
        """
        if self.entitlement_exchange_cost is not None:
            return self.entitlement_exchange_cost.entitlement_key
        return currency_to_entitlement(self.level_purchase_currency_type)

    def has_enough_currency(self, count: int) -> bool:
        return self.inventory.get_total_item_count(
            self.level_purchase_currency()
        ) >= self.total_level_purchase_price(count)

    def purchase_levels(self, count: int) -> PurchaseItemStatus:
        """Consomme la monnaie puis avance les niveaux.

        **Reconstruction** : le build retail 37822 ne fait que valider les index
        et afficher une confirmation (voir `Documentation/warpath/06` §3.5).
        Le maillon manquant est implémenté ici via `CraftItems`.
        """
        if count <= 0:
            return PurchaseItemStatus.NONE
        currency = self.level_purchase_currency()
        status = self.inventory.craft_items(
            LEVEL_ENTITLEMENT_ID, currency, count, allow_over_cap=True, grant_target=False
        )
        if status == CraftItemStatus.OK:
            # Le serveur renverrait un nouvel état de progression ; ici on
            # avance localement d'autant de niveaux pour la démo.
            self.apply_purchased_levels(count)
        return (
            PurchaseItemStatus.OK
            if status == CraftItemStatus.OK
            else PurchaseItemStatus.PENDING_INVENTORY_ACTION_EXISTS
        )

    def apply_purchased_levels(self, count: int) -> None:
        target_level = min(self.maximum_level, self.current_level + count)
        progress = self.get_total_progress_to_level(target_level)
        self.update_progression_level(progress, StateUpdateSource.Reconcile)

    def get_total_progress_to_level(self, level: int) -> int:
        if level <= 0:
            return 0
        if level > len(self.reward_items):
            return self.max_level_progress
        return self.reward_items[level - 1].required_progress


class SeasonRuntime:
    """Réplique de `SeasonRuntime` (sous-ensemble utile)."""

    def __init__(self, season_id: int, battlepass: BattlePassRuntime):
        self.season_id = season_id
        self.battlepass = battlepass
        self.season_items: set[int] = set()

    def init_season_items(self, entitlement_ids: Iterable[int]) -> None:
        self.season_items = set(entitlement_ids)

    def is_season_item(self, entitlement_id: int) -> bool:
        return entitlement_id in self.season_items

    def season_item_count(self) -> int:
        return len(self.season_items)

    def owned_season_item_count(self) -> int:
        return sum(1 for e in self.season_items if self.battlepass.inventory.is_owned(e))


# ---------------------------------------------------------------------------
# Cosmétiques
# ---------------------------------------------------------------------------


COSMETIC_SLOTS = [
    "Fatality",
    "ArmyColor",
    "HqSkin",
    "ExpansionSkin",
    "WorkerSkin",
    "Portrait",
    "Banner",
    "Emote1",
    "Emote2",
    "Emote3",
    "Emote4",
    "Spray",
]


@dataclass
class CosmeticDefinition:
    item_id: int
    entitlement_key: int
    label: str
    dev_name: str = ""
    rarity: int = 0
    faction: int = 0
    metadata: Dict[str, str] = field(default_factory=dict)


class CosmeticCollection:
    """Loadout 12 slots persisté (cf. `ProfileData.CosmeticLoadout`)."""

    def __init__(self) -> None:
        self.definitions: Dict[int, CosmeticDefinition] = {}
        self.slot_to_item: Dict[str, Optional[int]] = {s: None for s in COSMETIC_SLOTS}

    def add_definition(self, definition: CosmeticDefinition) -> None:
        self.definitions[definition.item_id] = definition

    def find_by_entitlement(self, entitlement_id: int) -> Optional[CosmeticDefinition]:
        for d in self.definitions.values():
            if d.entitlement_key == entitlement_id:
                return d
        return None

    def equip(self, slot: str, item_id: Optional[int]) -> None:
        if slot not in self.slot_to_item:
            raise KeyError("unknown cosmetic slot: %s" % slot)
        if item_id is not None:
            d = self.definitions.get(item_id)
            if d is None:
                raise KeyError("unknown cosmetic item: %s" % item_id)
            if d.label != slot:
                raise ValueError(
                    "cosmetic %s is for slot %s, not %s" % (item_id, d.label, slot)
                )
        self.slot_to_item[slot] = item_id

    def to_loadout_proto(self) -> Dict[str, Optional[int]]:
        return dict(self.slot_to_item)

    def load_from_proto(self, loadout: Dict[str, Optional[int]]) -> None:
        for slot in COSMETIC_SLOTS:
            self.slot_to_item[slot] = loadout.get(slot)


# ---------------------------------------------------------------------------
# Profil
# ---------------------------------------------------------------------------


@dataclass
class Profile:
    steam_id: int
    name: str = ""
    language: str = "english"
    feature_flags: int = 0
    stats: Dict[str, int] = field(default_factory=dict)
    inventory: "InventoryEngine" = None  # type: ignore
    season: Optional[SeasonRuntime] = None
    cosmetics: CosmeticCollection = field(default_factory=CosmeticCollection)

    def __post_init__(self) -> None:
        if self.inventory is None:
            from .inventory import InventoryEngine

            self.inventory = InventoryEngine()

    def to_proto(self) -> Dict:
        return {
            "steam_id": self.steam_id,
            "name": self.name,
            "language": self.language,
            "feature_flags": self.feature_flags,
            "stats": dict(self.stats),
            "inventory": self.inventory.to_proto(),
            "cosmetic_loadout": self.cosmetics.to_loadout_proto(),
            "season": {
                "season_id": self.season.season_id if self.season else 0,
                "battlepass": (
                    to_proto_battlepass(self.season.battlepass)
                    if self.season
                    else None
                ),
            },
        }


# ---------------------------------------------------------------------------
# Helpers d'enum
# ---------------------------------------------------------------------------


# Entitlement pseudo-utilisé pour l'achat de niveaux (recette `price_per_level`).
LEVEL_ENTITLEMENT_ID = 900_001
SOFT_CURRENCY_ENTITLEMENT_ID = 1
HARD_CURRENCY_ENTITLEMENT_ID = 2


def currency_to_entitlement(currency: SteamDigitalCurrencyType) -> int:
    """Convertit une monnaie en entitlement (convention de l'émulateur)."""
    if currency == SteamDigitalCurrencyType.UncappedSoftCurrency:
        return SOFT_CURRENCY_ENTITLEMENT_ID
    if currency == SteamDigitalCurrencyType.UncappedHardCurrency:
        return HARD_CURRENCY_ENTITLEMENT_ID
    return 0


def to_proto_battlepass(bp: BattlePassRuntime) -> Dict:
    return {
        "entitlement_key": bp.battlepass_entitlement_key,
        "price_per_level": bp.price_per_level,
        "level_purchase_currency_type": int(bp.level_purchase_currency_type),
        "free": _runtime_to_proto(bp.free),
        "paid": _runtime_to_proto(bp.paid),
        "current_level": bp.current_level,
        "current_progress_to_next_level": bp.current_progress_to_next_level,
        "total_progress_to_next_level": bp.total_progress_to_next_level,
        "maximum_level": bp.maximum_level,
        "is_subscribed": bp.is_subscribed(),
        "subscription_price": bp.subscription_price(),
        "rewards": [
            {
                "id": i.id,
                "required_level": i.required_level,
                "required_progress": i.required_progress,
                "state": int(i.state),
                "requires_subscription": i.requires_subscription,
                "reward": {"entitlements": list(i.reward.entitlements)},
            }
            for i in bp.reward_items
        ],
    }


BattlePassRuntime.to_proto = to_proto_battlepass  # type: ignore[attr-defined]


def _runtime_to_proto(rt: ProgressionRuntime) -> Dict:
    return {
        "key": {"season_id": rt.key.season_id, "progression_id": rt.key.progression_id},
        "current_level": rt.current_level,
        "current_progress_to_next_level": rt.current_progress_to_next_level,
        "total_progress_to_next_level": rt.total_progress_to_next_level,
        "maximum_level": rt.maximum_level,
        "rewards": [
            {
                "id": i.id,
                "required_level": i.required_level,
                "required_progress": i.required_progress,
                "state": int(i.state),
                "requires_subscription": i.requires_subscription,
                "reward": {"entitlements": list(i.reward.entitlements)},
            }
            for i in rt.reward_items
        ],
    }