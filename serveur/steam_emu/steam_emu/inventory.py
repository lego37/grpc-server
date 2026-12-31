"""Émulation de `Uncapped.SteamInventory`.

Reproduit les primitives prouvées :

- cache d'inventaire + cache d'achats en attente ;
- `IsOwned`, `GetTotalItemCount` ;
- `CraftItems` (max 50, recette, consommation d'ingrédient) ;
- `ConvertDuplicatesToCurrency` ;
- `RunSteamGenerator` + continuations ;
- `StartPurchase` + callback micro-transaction.

Le moteur est indépendant de toute DLL : il sert de backend à l'émulateur Steam
et à l'implémentation serveur de référence.
"""

from __future__ import annotations

import random
from dataclasses import dataclass, field
from typing import Callable, Dict, Iterable, List, Optional, Tuple

from .model import (
    CraftItemStatus,
    EntitlementConfig,
    EntitlementItemType,
    EntitlementType,
    InventoryItem,
    PurchaseItemStatus,
    SteamDigitalCurrencyType,
)


MAX_CRAFT_ITEMS_PER_CALL = 50
GENERATOR_PER_REQUEST_MAX = 10_000
GENERATOR_PER_STEAM_CALL_MAX = 200


@dataclass
class GeneratorResult:
    results: Dict[int, int] = field(default_factory=dict)
    continuation_results: Dict[int, int] = field(default_factory=dict)
    was_successful: bool = True
    generations_this_batch: int = 0
    generations_with_continuation: int = 0


class InventoryEngine:
    def __init__(self, configs: Optional[Dict[int, EntitlementConfig]] = None):
        self.configs: Dict[int, EntitlementConfig] = configs or {}
        self.cache: Dict[int, List[InventoryItem]] = {}
        self.pending: set[int] = set()
        self.is_connected = True
        self.has_received_first_inventory_update = True
        self.microtxn_callbacks: List[Callable[[int, int, bool], None]] = []
        self.rng = random.Random(0xBA7ACE)

        # Rareté -> entitlement de monnaie d'échange (convention émulateur).
        self.rarity_exchange: Dict[int, int] = {
            0: 0,
            1: 1,   # commune -> monnaie douce
            2: 2,   # rare    -> monnaie dure
            3: 2,   # épique  -> monnaie dure
        }

    # -- configuration -----------------------------------------------------

    def register(self, config: EntitlementConfig) -> None:
        self.configs[config.key] = config

    def config(self, key: int) -> Optional[EntitlementConfig]:
        return self.configs.get(key)

    def require_config(self, key: int) -> EntitlementConfig:
        cfg = self.configs.get(key)
        if cfg is None:
            raise KeyError("unknown entitlement: %s" % key)
        return cfg

    # -- cache -------------------------------------------------------------

    def add(self, key: int, quantity: int = 1) -> None:
        if quantity <= 0:
            return
        items = self.cache.setdefault(key, [])
        items.append(InventoryItem(key, quantity))

    def remove(self, key: int, quantity: int = 1) -> bool:
        if quantity <= 0:
            return True
        items = self.cache.get(key, [])
        remaining = quantity
        while remaining > 0 and items:
            item = items[-1]
            take = min(item.quantity, remaining)
            item.quantity -= take
            remaining -= take
            if item.quantity == 0:
                items.pop()
        if not items:
            self.cache.pop(key, None)
        return remaining == 0

    def is_owned(self, key: int) -> bool:
        if key in self.pending:
            return True
        return bool(self.cache.get(key))

    def get_total_item_count(self, key: int) -> int:
        return sum(i.quantity for i in self.cache.get(key, []))

    def add_pending(self, key: int) -> None:
        self.pending.add(key)

    def clear_pending(self, key: int) -> None:
        self.pending.discard(key)

    # -- craft -------------------------------------------------------------

    def craft_items(
        self,
        entitlement_to_craft: int,
        recipe_must_require: int,
        instances: int,
        allow_over_cap: bool = False,
        grant_target: bool = True,
    ) -> CraftItemStatus:
        if instances == 0:
            return CraftItemStatus.NONE
        if instances > MAX_CRAFT_ITEMS_PER_CALL and not allow_over_cap:
            return CraftItemStatus.TOO_MANY_ITEMS

        target = self.configs.get(entitlement_to_craft)
        if target is None:
            return CraftItemStatus.MISSING_DEFINITION

        cost_per_instance = target.recipes.get(recipe_must_require)
        if cost_per_instance is None:
            return CraftItemStatus.NO_RECIPE_FOUND

        required = cost_per_instance * instances
        if self.get_total_item_count(recipe_must_require) < required:
            return CraftItemStatus.REQUIRED_ITEMS_NOT_FOUND

        self.remove(recipe_must_require, required)
        if grant_target:
            self.add(entitlement_to_craft, instances)
            # Un bundle accorde son contenu.
            if target.entitlement_type == EntitlementType.Bundle:
                self._grant_bundle(target, instances)
        return CraftItemStatus.OK

    def _grant_bundle(self, config: EntitlementConfig, instances: int) -> None:
        for entitlement_id, quantity in config.bundle_items:
            self.add(entitlement_id, quantity * instances)

    # -- doublons ----------------------------------------------------------

    def convert_duplicates(self, auto_protection: bool = True) -> Dict[int, int]:
        """Garde un exemplaire, convertit le reste en monnaie de rareté."""
        if not auto_protection:
            return {}
        results: Dict[int, int] = {}
        for key in list(self.cache.keys()):
            cfg = self.configs.get(key)
            if cfg is None:
                continue
            if cfg.item_type == EntitlementItemType.Currency:
                continue
            total = self.get_total_item_count(key)
            if total <= 1:
                continue
            duplicates = total - 1
            exchange = self.rarity_exchange.get(cfg.rarity, 0)
            if exchange == 0:
                continue
            # Garde un exemplaire.
            self._keep_only(key, 1)
            self.add(exchange, duplicates)
            results[exchange] = results.get(exchange, 0) + duplicates
        return results

    def _keep_only(self, key: int, quantity: int) -> None:
        items = self.cache.get(key, [])
        kept = 0
        for item in list(items):
            if kept >= quantity:
                items.remove(item)
                continue
            take = min(item.quantity, quantity - kept)
            kept += take
            if item.quantity > take:
                item.quantity = take

    # -- générateurs -------------------------------------------------------

    def run_generator(self, generator_def_id: int, count: int = 1) -> GeneratorResult:
        if count <= 0 or count > GENERATOR_PER_REQUEST_MAX:
            return GeneratorResult(was_successful=False)

        config = self.configs.get(generator_def_id)
        if config is None or config.entitlement_type != EntitlementType.Generator:
            return GeneratorResult(was_successful=False)

        if not config.generator_items:
            return GeneratorResult(was_successful=False)

        result = GeneratorResult()
        remaining = count
        while remaining > 0:
            batch = min(remaining, GENERATOR_PER_STEAM_CALL_MAX)
            remaining -= batch
            result.generations_this_batch += 1
            for _ in range(batch):
                picked = self._weighted_pick(config.generator_items)
                if picked is None:
                    continue
                result.results[picked] = result.results.get(picked, 0) + 1
                self.add(picked, 1)

        # Les items tirés qui sont eux-mêmes des générateurs deviennent des
        # continuations (coffres imbriqués).
        for entitlement_id, quantity in result.results.items():
            cfg = self.configs.get(entitlement_id)
            if cfg is not None and cfg.entitlement_type == EntitlementType.Generator:
                result.continuation_results[entitlement_id] = quantity
                result.generations_with_continuation += 1

        return result

    def _weighted_pick(self, items: Iterable[Tuple[int, int]]) -> Optional[int]:
        entries = [(e, w) for e, w in items if w > 0]
        total = sum(w for _, w in entries)
        if total <= 0:
            return None
        r = self.rng.random() * total
        acc = 0
        for entitlement_id, weight in entries:
            acc += weight
            if r < acc:
                return entitlement_id
        return entries[-1][0]

    # -- achat -------------------------------------------------------------

    def start_purchase(self, entitlement: int, amount: int = 1) -> PurchaseItemStatus:
        if amount == 0:
            return PurchaseItemStatus.NONE
        cfg = self.configs.get(entitlement)
        if cfg is None:
            return PurchaseItemStatus.MISSING_DEFINITION
        if entitlement in self.pending:
            return PurchaseItemStatus.PENDING_INVENTORY_ACTION_EXISTS

        self.add_pending(entitlement)
        # Simule un paiement autorisé : accord + callback.
        self.add(entitlement, amount)
        self.clear_pending(entitlement)
        for cb in self.microtxn_callbacks:
            cb(2820350, 1, True)
        return PurchaseItemStatus.OK

    # -- sérialisation -----------------------------------------------------

    def to_proto(self) -> Dict:
        return {
            "connected": self.is_connected,
            "items": [
                {
                    "entitlement_id": key,
                    "quantity": self.get_total_item_count(key),
                    "name": (self.configs.get(key).name if self.configs.get(key) else ""),
                }
                for key in sorted(self.cache.keys())
                if self.get_total_item_count(key) > 0
            ],
            "pending": sorted(self.pending),
        }