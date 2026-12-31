# 04 — Premium, prix et achat

**Rôle** : comportement par méthode de `IsSubscribed`, `SubscriptionPrice`,
`UpdatePaidBattlepassPrice` et de la primitive d'achat `SteamInventory.CraftItems`.

| Méthode | VA | Signature |
|---|---|---|
| `BattlePassRuntime.Init` | `0x180845F80` | `void (AccountService)` |
| `BattlePassRuntime.IsSubscribed` | `0x183E259C0` | `bool ()` |
| `BattlePassRuntime.SubscriptionPrice` | `0x183E25A20` | `uint ()` |
| `BattlePassRuntime.UpdatePaidBattlepassPrice` | `0x183E25B00` | `void ()` |
| `UIBattlepassPurchaseLevelsVM.UpgradeBattlePassLevel` | `0x183C9A850` | `void ()` |
| `SteamInventory.CraftItems` | `0x183E84D10` | `CraftItemStatus (IntKey<Entitlement>, IntKey<Entitlement>, uint)` |

---

## 0. `BattlePassRuntime.Init` — `0x180845F80`

```text
Init(AccountService accountService):
    this._accountService = accountService   // this + 0x78
```

Preuve IL :

```text
ldarg.0
ldc.i4 120          // 0x78
add
stloc V_0
ldarg accountService
stloc V_0
ret
```

Preuve native : `lea r8, [rcx+0x78]` / `mov [r8], rdx` + write barrier GC.

L'adresse `0x180845F80` est **partagée** par de nombreux setters identiques
(*identical code folding*) : `il2cpp_disasm.py` peut afficher
`DecalSystem.set_Handle` ou un autre nom. C'est bien `Init` :
`il2cpp.json` mappe `0x180845F80` → `BattlePassRuntime.Init(AccountService)`,
et l'IL confirme `+0x78`.

---

## 1. `IsSubscribed` — `0x183E259C0`

```text
IsSubscribed():
    return SteamInventory.IsOwned(BattlePassEntitlementKey)   // 0x183E86920
```

### Points prouvés

- chargement de `BattlePassEntitlementKey` depuis `[this+0x98]` (`0x183E259F1`) ;
- `jmp 0x183E86920` (`SteamInventory.IsOwned`) — tail-call.

### Contrat de `SteamInventory.IsOwned`

```text
IsOwned(key):
    if PendingInventoryCache.Contains(key): return true
    if InventoryCache.TryGetValue(key, out items) and items.Count > 0: return true
    return false
```

### Pièges

| Piège | Réalité |
|---|---|
| `IsSubscribed` lit un booléen de profil | il interroge Steam |
| vrai avant le premier inventaire | faux, car `InventoryCache` est vide |
| `PendingInventoryCache` ignoré | un achat en cours compte comme possédé |

---

## 2. `SubscriptionPrice` — `0x183E25A20`

```text
SubscriptionPrice():
    cost = EntitlementExchangeCost      // [this+0xa0]
    if cost == null: return 0
    return (uint)cost.CostAmount        // [cost+0x18]
```

### Points prouvés

- `mov rax,[rcx+0xa0]` (`0x183E25A20`) ;
- `mov eax,[rax+0x18]` (`0x183E25A2C`) ;
- retour 0 si `null` (`0x183E25A2A`).

### Piège

`EntitlementExchangeCost` peut être `null` si `UpdatePaidBattlepassPrice` n'a
pas trouvé de config ; le prix vaut alors `0`.

---

## 3. `UpdatePaidBattlepassPrice` — `0x183E25B00`

```text
UpdatePaidBattlepassPrice():
    key = BattlePassEntitlementKey                       // [this+0x98]
    if SteamInventory.EntitlementCache.TryGetValue(key, out config):
        if config.TryGetEntitlementExchangeCost(key, out cost):
            EntitlementExchangeCost = cost               // [this+0xa0]
```

### Points prouvés

- accès à `SteamInventory.EntitlementCache` (`0x183E25B9B`) ;
- `TryGetEntitlementExchangeCost` (`0x183E76000`) ;
- stockage à `[rdi+0xa0]` (`0x183E25C6D`).

### Contrat de `EntitlementConfig.TryGetEntitlementExchangeCost`

```text
TryGetEntitlementExchangeCost(IntKey<Entitlement> exchangeEntitlement,
                              out EntitlementExchangeCost cost):
    pour chaque c de EntitlementExchangeCosts:
        if c.EntitlementKey == exchangeEntitlement:
            cost = c; return true
    cost = null; return false
```

### Piège

Si l'entitlement du pass n'est pas encore dans `EntitlementCache` (Steam pas
prêt), le prix reste `null`/`0` jusqu'au prochain `FromProto`.

---

## 4. `SteamInventory.CraftItems` — `0x183E84D10`

```text
CraftItems(entitlementToCraft, recipeMustRequireThisKey, instances):
    if instances == 0:
        LogWarning("Tried to SteamInventory.CraftItems with zero instances")
        return CraftItemStatus.NO_INSTANCES
    if instances > MaxCraftItemsPerCall (50):
        LogWarning("Tried to craft more items than the maximum allowed in one call. ...")
        return CraftItemStatus.TOO_MANY_ITEMS
    recipe = FindRecipe(entitlementToCraft, recipeMustRequireThisKey)
    if recipe == null:
        LogWarning("No viable recipe found for entitlement: ...")
        return CraftItemStatus.NO_RECIPE_FOUND
    recipe.CraftItemAsync(instances) -> PostCraftItemsTaskAsync
    return CraftItemStatus.OK
```

### Constantes

| Constante | Valeur |
|---|---:|
| `MaxCraftItemsPerCall` | `50` |
| `CraftItemStatus.OK` | `0` |
| `CraftItemStatus.TOO_MANY_ITEMS` | `1` |
| `CraftItemStatus.NO_RECIPE_FOUND` | `3` |
| `CraftItemStatus.REQUIRED_ITEMS_NOT_FOUND` | `4` |

### Usage Warpath

- pass premium : `CraftItems(BattlePassEntitlementKey, currencyEntitlement, price)` ;
- niveaux : **le build retail ne l'appelle pas** (voir §4.1) ; la reconstruction
  utilise la même primitive avec `PricePerLevel × count`.

Voir [../06_premium_et_achat_de_niveaux.md](../06_premium_et_achat_de_niveaux.md).

### 4.1 `UIBattlepassPurchaseLevelsVM.UpgradeBattlePassLevel` — `0x183C9A850`

```text
UpgradeBattlePassLevel():
    target = Model.CurrentLevel + _purchaseLevelCount      // +0x34, +0x78
    if target == Model._rewardItems.Count: return
    _ = Model._rewardItems[target - 1]                     // contrôle de bornes
    _ = Model._rewardItems[target]                         // contrôle de bornes
    return
```

**Aucun** appel à `SteamInventory`, **aucun** store de `CurrentLevel`,
**aucune** consommation. `FinalizePurchase` (`0x183C9A500`) enchaîne
`UpgradeBattlePassLevel` puis `TravelToPurchaseSuccessPrompt` (dialogue de
confirmation). C'est une fonctionnalité **UI-only / inachevée** dans le build
37822.

Prix et solde, eux, sont prouvés :

- `TotalPurchasePrice = _purchaseLevelCount * PricePerLevel` (IL) ;
- `HasEnoughCurrency = GetTotalItemCount(EntitlementExchangeCost.EntitlementKey)
  >= _purchaseLevelCount * PricePerLevel` (`0x183C99AF0`).

### 4.2 Pièges

| Piège | Réalité |
|---|---|
| crafter > 50 | refusé |
| `instances == 0` | refusé |
| pas de recette | `NO_RECIPE_FOUND` |
| confondre avec `StartPurchase` | deux primitives |

---

## 5. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E259C0 0x183E25A20 0x183E25B00 0x183E84D10
```

Voir aussi : [../06_premium_et_achat_de_niveaux.md](../06_premium_et_achat_de_niveaux.md),
[`../../steam/06_craft_et_doublons.md`](../../steam/06_craft_et_doublons.md).