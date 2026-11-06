# 04 — Craft et conversion des doublons

**Rôle** : comportement de `CraftItems`, `ConvertDuplicatesToCurrency`,
`FinalizeConvertDuplicates` et `SplitStacksIfNecessary`.

| Méthode | VA |
|---|---|
| `CraftItems` | `0x183E84D10` |
| `ConvertDuplicatesToCurrency` | `0x183E88B00` |
| `FinalizeConvertDuplicates` | `0x183E89B70` |
| `SplitStacksIfNecessary` | `0x183E89D30` |

---

## 1. `CraftItems` — `0x183E84D10`

```text
CraftItems(entitlementToCraft, recipeMustRequireThisKey, instances):
    if instances == 0:
        LogWarning("Tried to SteamInventory.CraftItems with zero instances")
        return NO_INSTANCES
    if instances > MaxCraftItemsPerCall (50):
        LogWarning("Tried to craft more items than the maximum allowed in one call. EntitlementId: X Asked For: N Limit: 50")
        return TOO_MANY_ITEMS
    recipe = FindRecipe(entitlementToCraft, recipeMustRequireThisKey)
    if recipe == null:
        LogWarning("No viable recipe found for entitlement: X-Y")
        return NO_RECIPE_FOUND
    recipe.CraftItemAsync(instances) -> PostCraftItemsTaskAsync
    return OK
```

### Statuts

```csharp
enum CraftItemStatus
{
    OK = 0,
    TOO_MANY_ITEMS = 1,
    MISSING_DEFINITION = 2,
    NO_RECIPE_FOUND = 3,
    REQUIRED_ITEMS_NOT_FOUND = 4,
    UNIQUE_ITEM_ALREADY_PURCHASED = 5,
    PENDING_INVENTORY_ACTION_EXISTS = 6,
    FAILED = 7,
    NONE = 8,
}
```

### Usage

- Warpath premium / niveaux (voir
  [`../../warpath/06_premium_et_achat_de_niveaux.md`](../../warpath/06_premium_et_achat_de_niveaux.md)) ;
- boutique (`ShopPurchaseItemVM.FinalizePurchaseWithSteam`).

---

## 2. `ConvertDuplicatesToCurrency` — `0x183E88B00`

```text
ConvertDuplicatesToCurrency(InventoryItem[] items, bool forceInventoryUpdate):
    if !AutoDuplicateProtectionEnabled(): return
    callsLeft = items.Length
    foreach item in items:
        exchange = GetRarityExchangeForItem(item.Definition)   // RarityExchangeItemDefId
        CreateDuplicateCurrencySteamCallInternal(exchange, item, CountFor(item), ref callsLeft)
    FinalizeConvertDuplicates(forceInventoryUpdate)
```

### Rareté

`GetRarityExchangeForItem` lit la rareté dans `EntitlementConfig` (`Rarity`),
pas dans l'id d'item.

---

## 3. `FinalizeConvertDuplicates` — `0x183E89B70`

```text
FinalizeConvertDuplicates(forceInventoryUpdate):
    agréger les résultats dans LastDuplicateToCurrencyResults
    if forceInventoryUpdate:
        UpdateInventoryFromSteam(expectDifferent: true)
```

`SteamDuplicateToCurrencyResults` conserve le dernier résultat.

---

## 4. `SplitStacksIfNecessary` — `0x183E89D30`

```text
SplitStacksIfNecessary():
    pour chaque pile d'items:
        si la pile contient plusieurs instances non échangeables ensemble:
            la scinder en instances individuelles
```

Nécessaire avant la conversion (les échanges portent sur une instance).

---

## 5. Flux

```text
OnSteamInventoryUpdated
  -> ConvertDuplicatesToCurrency(GetAllSteamworksInventoryItems())
       -> SplitStacksIfNecessary
       -> pour chaque doublon: échange par rareté
       -> FinalizeConvertDuplicates
            -> LastDuplicateToCurrencyResults
            -> UpdateInventoryFromSteam(force)
```

---

## 6. Émulation

```python
RARITY_EXCHANGE = {1: EXCHANGE_COMMON, 2: EXCHANGE_RARE, 3: EXCHANGE_EPIC}

def convert_duplicates(items):
    out = {}
    for item in items:
        if item.quantity > 1 and not non_duplicable(item):
            ex = RARITY_EXCHANGE[rarity(item)]
            out[ex] = out.get(ex, 0) + item.quantity - 1
            item.quantity = 1
    return out
```

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| crafter > 50 | refus |
| `instances == 0` | refus |
| convertir sans protéger | `non_duplicable` |
| convertir les piles telles quelles | `SplitStacksIfNecessary` |
| rareté = id d'item | `EntitlementConfig.Rarity` |
| ignorer `LastCraftResults` | UI sans retour |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E84D10 0x183E88B00 0x183E89B70 0x183E89D30
```

Voir aussi : [../06_craft_et_doublons.md](../06_craft_et_doublons.md).