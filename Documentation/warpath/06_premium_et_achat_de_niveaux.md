# 06 — Premium et achat de niveaux

**Rôle** : documenter l'abonnement premium (Warpath payant), le prix, la
propriété, l'achat de niveaux et la consommation de monnaie.

Preuves : `BattlePassRuntime.IsSubscribed` `0x183E259C0`,
`SubscriptionPrice` `0x183E25A20`, `UpdatePaidBattlepassPrice` `0x183E25B00`,
`UIBattlepassPurchaseLevelsVM` (`UpdateTotalLevelPurchasePrice`,
`UpdateCurrencySufficiency`, `FinalizePurchase` `0x183C9A500`),
`ShopPurchaseItemVM.FinalizePurchaseWithSteam` `0x183D488F0`,
`SteamInventory.CraftItems` `0x183E84D10`,
`SteamInventory.StartPurchase` `0x183E85710`,
`EntitlementExchangeCost`.

---

## 1. Abonnement premium

### 1.1 Propriété

```csharp
public override bool IsSubscribed()
    => SteamInventory.IsOwned(BattlePassEntitlementKey);
```

`IsSubscribed` (`0x183E259C0`) est un simple `tail-call` vers
`SteamInventory.IsOwned(IntKey<Entitlement>)` avec `BattlePassEntitlementKey`
(`+0x98`), lui-même copié depuis `BattlePassRuntimeState.battlePassEntitlementId`
pendant `FromProto`.

Conséquence : **le premium est un entitlement Steam**, pas un booléen de profil.
Il devient vrai dès que l'inventaire Steam contient l'item correspondant
(`InventoryCache` ou `PendingInventoryCache`).

### 1.2 Prix

```csharp
public override uint SubscriptionPrice()
{
    var cost = EntitlementExchangeCost;   // +0xA0
    return cost != null ? (uint)cost.CostAmount : 0;   // +0x18
}
```

`UpdatePaidBattlepassPrice` (`0x183E25B00`) :

```text
key = BattlePassEntitlementKey
if SteamInventory.EntitlementCache.TryGetValue(key, out config):
    config.TryGetEntitlementExchangeCost(key, out cost)   // 0x183E76000
    EntitlementExchangeCost = cost
```

`EntitlementExchangeCost` :

```csharp
public class EntitlementExchangeCost
{
    public SteamDigitalCurrencyType CurrencyType;   // +0x10
    public IntKey<Entitlement> EntitlementKey;      // +0x14
    public int CostAmount;                          // +0x18
    public bool CanPurchase(int amount);
    public bool IsDigitalCurrency();
}
```

Le prix affiché est donc **le coût en monnaie numérique** de l'entitlement du
pass (pas un prix Steam réel). `SubscriptionPrice` est lié à `PriceText` sur
`BattlepassMainScreen` (voir [07](07_ui_et_scenes.md)).

---

## 2. Ce que l'abonnement débloque

| Élément | Effet |
|---|---|
| `RequiresSubscription` | vrai pour **tous** les paliers de la track `paid` |
| `IsSubscribed()` | gate l'affichage/claim des paliers premium |
| `BattlePassEntitlementKey` | entitlement Steam acheté |
| `PaidBattlePass` | track premium (`ProgressionItem`) |

Le joueur **gratuit** voit la track `free` ; le joueur **premium** voit les
deux. `InterleaveFreeAndPaidRewardItems` expose les deux dans l'UI, mais les
paliers premium restent verrouillés tant que `IsSubscribed()` est faux.

---

## 3. Achat de niveaux

### 3.1 Données

```csharp
public class BattlePassRuntime : ProgressionRuntime
{
    public uint PricePerLevel { get; }                       // +0xA8
    public SteamDigitalCurrencyType LevelPurchaseCurrencyType { get; }  // +0xAC
}
```

`UIBattlepassPurchaseLevelsVM` :

| Champ | Offset | Sens |
|---|---:|---|
| `_serviceManager` | `+0x58` | accès aux services |
| `_pool` | `+0x60` | pool d'items |
| `_levelPurchaseItems` | `+0x68` | pile d'items achetés |
| `_rewardItemContainer` | `+0x70` | conteneur UI |
| `_purchaseLevelCount` | `+0x78` | nombre de niveaux demandés |

### 3.2 Calcul du prix

```text
TotalPurchasePrice = PurchaseLevelCount * PricePerLevel
```

`UpdateTotalLevelPurchasePrice` (`0x183C9A480`) lit `_purchaseLevelCount`
(`+0x78`) et applique le prix unitaire du `BattlePassRuntime`.

```text
HasEnoughCurrency = digitalCurrencyBalance >= TotalPurchasePrice
```

`UpdateCurrencySufficiency` (`0x183C99AF0`) compare le solde de la monnaie
`LevelPurchaseCurrencyType` (via l'inventaire Steam) au total.

### 3.3 Validation

```text
FinalizePurchase():                       // 0x183C9A500
    UpgradeBattlePassLevel()
    TravelToPurchaseSuccessPrompt()
```

`FinalizePurchase` est **petit et prouvé** : il appelle `UpgradeBattlePassLevel`
puis `TravelToPurchaseSuccessPrompt`. `CancelLevelPurchase` ferme le dialogue
sans rien consommer.

### 3.4 Consommation de la monnaie

Le achat de niveaux consomme la monnaie numérique du joueur. Cette monnaie est
un **item Steam** (voir [`../steam/06_craft_et_doublons.md`](../steam/06_craft_et_doublons.md)).
La primitive de consommation observée dans le build est :

```text
ShopPurchaseItemVM.FinalizePurchaseWithSteam()   // 0x183D488F0
    -> SteamInventory.CraftItems(
           entitlementToCraft,          // item acheté
           recipeMustRequireThisKey,    // entitlement de monnaie
           instances)                   // quantité
```

`SteamInventory.CraftItems` (voir [`../steam/06_craft_et_doublons.md`](../steam/06_craft_et_doublons.md))
consomme les items de la recette et rend l'item cible. C'est le même mécanisme
pour le pass premium (`UIShopBPPurchaseVM.FinalizeBattlePassPurchase` appelle
`FinalizePurchaseWithSteam` avec l'entitlement du pass) et pour les niveaux.

> **Limite de preuve** : le corps exact de `UpgradeBattlePassLevel` n'est pas
> récupérable de façon fiable (RVA aliasé / code inliné). Les **données**
> (`PricePerLevel`, `LevelPurchaseCurrencyType`), le **prix** (`count × price`),
> la **vérification de solde** et la **primitive de consommation**
> (`ShopPurchaseItemVM.FinalizePurchaseWithSteam` → `CraftItems`) sont, eux,
> prouvés. La recette de reproduction (§4) n'en dépend pas.

---

## 4. Recette de reproduction

### 4.1 Pass premium

```csharp
// 1. vérifier le prix
uint price = battlePass.SubscriptionPrice();

// 2. vérifier la monnaie
var currency = battlePass.EntitlementExchangeCost.CurrencyType;
if (SteamInventory.GetTotalItemCount(currency.ToEntitlement()) < price)
    return InsufficientFunds;

// 3. consommer la monnaie et accorder l'entitlement
var status = SteamInventory.CraftItems(
    battlePass.BattlePassEntitlementKey,      // item à obtenir
    currency.ToEntitlement(),                 // ingrédient requis
    price);                                   // quantité

// 4. rafraîchir
if (status == CraftItemStatus.OK)
    SteamInventory.ForceRefresh(includeDefinitions: true);
```

L'entitlement est ensuite visible via `SteamInventory.IsOwned`, donc
`BattlePassRuntime.IsSubscribed()` devient vrai au prochain `FromProto`/refresh.

### 4.2 Achat de niveaux

```csharp
// 1. total
uint total = purchaseLevelCount * battlePass.PricePerLevel;

// 2. solde
var currency = battlePass.LevelPurchaseCurrencyType;
if (SteamInventory.GetTotalItemCount(currency.ToEntitlement()) < total)
    return InsufficientFunds;

// 3. consommer (même primitive)
SteamInventory.CraftItems(
    /* entitlement du niveau ou du pass */,
    currency.ToEntitlement(),
    total);

// 4. le serveur met à jour la progression
//    (ReconcileProgressionResponse -> CurrentLevel)
```

### 4.3 Serveur de test

Un serveur de test peut **accorder directement** l'entitlement sans passer par
Steam :

```python
def grant_premium(profile, entitlement_id):
    profile.inventory.add(entitlement_id, 1)
    profile.battlepass_entitlement_id = entitlement_id
    # le prochain ReconcileProgressionResponse porte le nouvel état
    return profile
```

Voir [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md)
pour l'implémentation.

---

## 5. `SteamInventory.StartPurchase` vs `CraftItems`

| Primitive | Usage | Preuve |
|---|---|---|
| `StartPurchase(entitlement, amount)` | achat réel (overlay Steam, micro-transaction) | `0x183E85710` |
| `CraftItems(cible, ingrédient, n)` | consommation de monnaie/objet | `0x183E84D10` |

Le battle pass utilise **`CraftItems`** : le pass et les niveaux se paient avec
la monnaie numérique Steam, pas directement en euros. `StartPurchase` sert à
acheter les bundles de monnaie ou les offres payantes (voir
[`../steam/07_achat_et_microtransactions.md`](../steam/07_achat_et_microtransactions.md)).

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| premium = booléen de profil | c'est un entitlement Steam |
| `SubscriptionPrice` = prix Steam réel | c'est le `CostAmount` en monnaie du jeu |
| acheter un niveau = requête serveur | consommation locale Steam puis réconciliation |
| `IsSubscribed` avant l'inventaire | faux tant que Steam n'a pas répondu |
| `PricePerLevel` en euros | c'est une quantité de monnaie numérique |
| confondre `StartPurchase` et `CraftItems` | deux primitives différentes |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E259C0 0x183E25A20 0x183E25B00
python -u il2cpp_disasm.py 0x183D488F0 0x183E84D10 0x183E85710
python -u il2cpp_disasm.py 0x183C9A480 0x183C9A500
```

Voir aussi : [05_recompenses_et_claim.md](05_recompenses_et_claim.md),
[fonctions/04_premium_prix.md](fonctions/04_premium_prix.md),
[`../steam/07_achat_et_microtransactions.md`](../steam/07_achat_et_microtransactions.md).