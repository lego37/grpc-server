# 06 — Craft et conversion des doublons

**Rôle** : documenter le craft (recettes) et la conversion automatique des
doublons en monnaie numérique.

Preuves : `0x183E84D10` (`CraftItems`), `0x183E88B00`
(`ConvertDuplicatesToCurrency`), `0x183E89B70` (`FinalizeConvertDuplicates`),
`0x183E89D30` (`SplitStacksIfNecessary`).

---

## 1. `CraftItems` — VA `0x183E84D10`

**Signature** :

```csharp
public static CraftItemStatus CraftItems(
    IntKey<Entitlement> entitlementToCraft,
    IntKey<Entitlement> recipeMustRequireThisKey,
    uint instances);
```

**Contrat prouvé** (littéraux réels) :

```text
si recipe introuvable : LogWarning("No viable recipe found for entitlement: {0}-{1}")
si instances > MaxCraftItemsPerCall (50) :
    LogWarning("Tried to craft more items than the maximum allowed in one call. ...")
si instances == 0 : LogWarning("Tried to SteamInventory.CraftItems with zero instances")
... CraftItemsAsync(recipe, instances) -> PostCraftItemsTaskAsync
```

```csharp
public const int MaxCraftItemsPerCall = 50;

public static CraftItemStatus CraftItems(
    IntKey<Entitlement> toCraft, IntKey<Entitlement> recipeRequires, uint instances)
{
    if (instances == 0)
    {
        Debug.LogWarning("Tried to SteamInventory.CraftItems with zero instances");
        return CraftItemStatus.NoInstances;
    }
    if (instances > MaxCraftItemsPerCall)
    {
        Debug.LogWarning($"Tried to craft more items than the maximum allowed in one call. EntitlementId: {toCraft.Id} Asked For: {instances} Limit: {MaxCraftItemsPerCall}");
        return CraftItemStatus.TooMany;
    }

    var recipe = FindRecipe(toCraft, recipeRequires);
    if (recipe == null)
    {
        Debug.LogWarning($"No viable recipe found for entitlement: {toCraft.Id}-{recipeRequires.Id}");
        return CraftItemStatus.NoRecipe;
    }

    recipe.CraftItemAsync(instances).ContinueWith(PostCraftItemsTaskAsync);
    return CraftItemStatus.Started;
}
```

### 1.1 `SteamCraftingContainer` / `SteamCraftItemsResults`

```csharp
public class SteamCraftingContainer
{
    public Dictionary<InventoryItem, int> Results;
    // ...
}

public class SteamCraftItemsResults
{
    public List<ExchangeResult> Results;
    // ...
}
```

`SteamInventory.LastCraftResults` conserve le dernier craft.

### 1.2 Chemin natif : `ExchangeItems`

`CraftItems` construit la liste à détruire (`FindItemsForRecipe`,
`0x183E86EC0`) puis `CraftItemAsync` (`0x180A5E550`) fait un **P/Invoke
`ISteamInventory.ExchangeItems`** (mesuré dans `<CraftItemAsync>d__34.MoveNext`,
`0x180A5FEA0` : une génération, N destructions). Le proxy l'implémente (LOT-30) :
il détruit la monnaie, accorde l'item et déplie ses bundles — voir
[`../steam_stack/services/12_boutique.md`](../steam_stack/services/12_boutique.md)
§3.3.

---

## 2. `ConvertDuplicatesToCurrency` — VA `0x183E88B00`

**Rôle** : quand `AutoDuplicateProtectionEnabled()`, convertir les items en
double en monnaie numérique via un échange Steam.

**Algorithme prouvé** :

```text
si !AutoDuplicateProtectionEnabled() : return
pour chaque item en double :
    exchange = GetRarityExchangeForItem(def)     // RarityExchangeItemDefId
    CreateDuplicateCurrencySteamCallInternal(exchange, item, quantity, ref callsLeft)
    decrement calls
FinalizeConvertDuplicates(forceInventoryUpdate)
```

```csharp
private static void ConvertDuplicatesToCurrency(InventoryItem[] items,
                                                bool forceInventoryUpdate = false)
{
    if (!AutoDuplicateProtectionEnabled()) return;

    int callsLeft = items.Length;
    foreach (var item in items)
    {
        var exchange = GetRarityExchangeForItem(item.Definition);
        CreateDuplicateCurrencySteamCallInternal(exchange, item, CountFor(item), ref callsLeft);
    }

    FinalizeConvertDuplicates(forceInventoryUpdate);
}
```

### 2.1 `FinalizeConvertDuplicates` — VA `0x183E89B70`

Agrège les résultats dans `SteamDuplicateToCurrencyResults` (`LastDuplicateToCurrencyResults`),
puis force une mise à jour d'inventaire.

### 2.2 `SplitStacksIfNecessary` — VA `0x183E89D30`

Certains items sont en piles ; avant conversion, les piles sont scindées pour
obtenir des instances échangeables une par une.

---

## 3. `RarityExchangeItemDefId`

```csharp
private static RarityExchangeItemDefId GetRarityExchangeForItem(InventoryDef itemDef)
{
    // renvoie l'InventoryDefId de l'échange correspondant à la rareté
}
```

La rareté vient de `EntitlementConfig` (`ExplicitRarity`) ; le mécanisme retail
de rareté n'est pas fourni par ce build (LOT-26, voir
[`../steam_stack/services/11_rarete.md`](../steam_stack/services/11_rarete.md)).

---

## 4. Flux

```text
OnSteamInventoryUpdated
  -> ConvertDuplicatesToCurrency(GetAllSteamworksInventoryItems())
       -> SplitStacksIfNecessary
       -> pour chaque doublon : échange Steam (rareté -> monnaie)
       -> FinalizeConvertDuplicates
            -> LastDuplicateToCurrencyResults
            -> UpdateInventoryFromSteam(force)
```

---

## 5. Émulation

```python
RARITY_EXCHANGE = { 1: EXCHANGE_COMMON, 2: EXCHANGE_RARE, 3: EXCHANGE_EPIC }

def convert_duplicates(owned_items):
    results = {}
    for item in owned_items:
        if item.quantity > 1 and not non_duplicable(item):
            exchange = RARITY_EXCHANGE[rarity(item)]
            results[exchange] = results.get(exchange, 0) + item.quantity - 1
            owned_items[item.def_id] = 1   # garder un exemplaire
    return results
```

Un émulateur peut aussi refuser la conversion (comportement retail : dépend de
`AutoDuplicateProtectionEnabled`, piloté par la config client).

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| crafter plus de 50 d'un coup | refusé |
| `instances == 0` accepté | refusé |
| convertir sans protéger les uniques | `non_duplicable` |
| convertir les piles telles quelles | `SplitStacksIfNecessary` d'abord |
| rareté = id d'item | rareté = `EntitlementConfig` |
| ignorer `LastCraftResults` | l'UI ne voit pas le résultat |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E84D10 0x183E88B00 0x183E89B70
Select-String -Path names_index.tsv -Pattern 'CraftItems|ConvertDuplicates|SplitStacks'
```

Voir aussi : [05_generators_et_lootbox.md](05_generators_et_lootbox.md),
[07_achat_et_microtransactions.md](07_achat_et_microtransactions.md).