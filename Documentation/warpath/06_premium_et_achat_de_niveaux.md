# 06 — Premium et achat de niveaux

**Rôle** : documenter l'abonnement premium (Warpath payant), le prix, la
propriété, l'achat de niveaux, la consommation de monnaie — et l'écart entre le
build retail (UI-only pour les niveaux) et une implémentation complète.

Preuves : `BattlePassRuntime.IsSubscribed` `0x183E259C0`,
`SubscriptionPrice` `0x183E25A20`, `UpdatePaidBattlepassPrice` `0x183E25B00`,
`UIBattlepassPurchaseLevelsVM` (`UpdateTotalLevelPurchasePrice` `0x183C9A480`,
`get_HasEnoughCurrency`/`UpdateCurrencySufficiency` `0x183C99AF0`,
`FinalizePurchase` `0x183C9A500`, `UpgradeBattlePassLevel` `0x183C9A850`,
`TravelToPurchaseSuccessPrompt` `0x183C9A520`),
`ShopPurchaseItemVM.FinalizePurchaseWithSteam` `0x183D488F0`,
`SteamInventory.CraftItems` `0x183E84D10`,
`SteamInventory.StartPurchase` `0x183E85710`,
`EntitlementExchangeCost`, et l'IL (`asm_tool dump`).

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
TotalPurchasePrice = _purchaseLevelCount * PricePerLevel
```

Preuve IL (`UIBattlepassPurchaseLevelsVM.UpdateTotalLevelPurchasePrice`,
`0x183C9A480`) :

```text
ldfld  _purchaseLevelCount
ldfld  BattlePassRuntime.<PricePerLevel>k__BackingField
mul
ret
```

### 3.3 Vérification du solde

```text
HasEnoughCurrency =
    SteamInventory.GetTotalItemCount(EntitlementExchangeCost.EntitlementKey)
        >= _purchaseLevelCount * PricePerLevel
```

Preuve native (`get_HasEnoughCurrency`, `0x183C99AF0`) :

| Étape | Instruction |
|---|---|
| coût | `Model.EntitlementExchangeCost` (`+0xA0`) |
| entitlement de monnaie | `[EntitlementExchangeCost + 0x14]` = `EntitlementKey` |
| solde | `SteamInventory.GetTotalItemCount(key)` (`0x183E86B70`) |
| prix | `_purchaseLevelCount` (`+0x78`) `imul` `PricePerLevel` (`+0xA8`) |
| comparaison | `cmp solde, prix` |

**Important** : la monnaie utilisée pour le contrôle est
`EntitlementExchangeCost.EntitlementKey`, **pas** `LevelPurchaseCurrencyType`
(`+0xAC`). Ce dernier n'est pas lu par la vérification de solde ; c'est une
propriété d'affichage/repli.

### 3.4 Validation — et absence de transaction

```text
FinalizePurchase():                       // 0x183C9A500
    UpgradeBattlePassLevel()              // 0x183C9A850
    TravelToPurchaseSuccessPrompt()       // 0x183C9A520
```

`UpgradeBattlePassLevel` a été **entièrement décodé** (IL + natif). Son corps
réel est une **validation d'index** :

```text
target = Model.CurrentLevel + _purchaseLevelCount
if target == Model._rewardItems.Count: return
_ = Model._rewardItems[target - 1]   // contrôle de bornes
_ = Model._rewardItems[target]       // contrôle de bornes
return
```

Preuve native (`0x183C9A850`) : les seuls appels sont
`ViewModel<BattlePassRuntime>.get_Model()` (`0x1829B92D0`) ; le reste est
`CurrentLevel` (`+0x34`), `_purchaseLevelCount` (`+0x78`), `_rewardItems`
(`+0x10`, `_size` en `+0x18`) et des `ret`. **Aucun** `SteamInventory.*`,
**aucun** store de `CurrentLevel`, **aucune** consommation.

Sorties IL conservées :
`serveur/analysis/_il_upgrade_level.txt`,
`serveur/analysis/_il_update_currency.txt`.

`TravelToPurchaseSuccessPrompt` (`0x183C9A520`) construit un
`InventoryItemCollectionModel` dont `ConfirmationItems` vient de
`_levelPurchaseItems`, puis ouvre un dialogue générique via `IUIObjectPool`
(callback `[vtable+0x238]`, helper `0x180013E00`). Il ne consomme rien non plus.

Le bouton de confirmation du prefab `Battlepass_PurchaseLevelsDialog`
(`PurchaseButton`) appelle bien `FinalizePurchase` :

```yaml
m_TargetAssemblyTypeName: Uncapped.UI.UIBattlepassPurchaseLevelsVM, RGame
m_MethodName: FinalizePurchase
```

### 3.5 Conclusion prouvée (négative)

**Dans le build retail 37822, l'achat de niveaux n'effectue aucune transaction :**

- le prix est calculé (`count × PricePerLevel`) ;
- le solde est vérifié (`EntitlementExchangeCost.EntitlementKey`) ;
- le bouton appelle `FinalizePurchase` ;
- `UpgradeBattlePassLevel` ne fait que valider des index ;
- aucun `CraftItems` / `StartPurchase` n'est appelé ;
- aucun message proto de « purchase levels » n'existe côté serveur.

C'est une fonctionnalité **UI-only / inachevée** dans ce build. Le pass premium,
lui, est fonctionnel : `UIShopBPPurchaseVM.FinalizeBattlePassPurchase` →
`ShopPurchaseItemVM.FinalizePurchaseWithSteam` → `SteamInventory.CraftItems`.

### 3.6 Reconstruction du maillon manquant

Pour un système « similaire » fonctionnel, il faut ajouter la transaction. Deux
options, toutes deux basées sur les données prouvées :

**Option A — client / Steam (`CraftItems`)** :

```csharp
// L'entitlement de niveau porte une recette : coût = PricePerLevel par instance.
var cost = battlePass.EntitlementExchangeCost;   // monnaie + prix
if (SteamInventory.GetTotalItemCount(cost.EntitlementKey)
        < purchaseLevelCount * battlePass.PricePerLevel)
    return InsufficientFunds;

var status = SteamInventory.CraftItems(
    LevelEntitlementKey,          // item cible (recette : PricePerLevel / instance)
    cost.EntitlementKey,          // monnaie
    purchaseLevelCount);          // instances
```

**Option B — serveur (recommandé pour un vrai jeu)** :

```text
client -> PurchaseBattlePassLevelsRequest { count, expected_level }
serveur -> vérifie le solde / le prix
        -> consomme la monnaie (Steam Inventory Service ou wallet)
        -> met à jour ProgressionState
        -> ReconcileProgressionResponse { playerProgression, newRewards[] }
```

L'implémentation de référence (`serveur/steam_emu/`) utilise l'option A :
`BattlePassRuntime.purchase_levels(count)` consomme la monnaie de
`EntitlementExchangeCost.EntitlementKey` via `CraftItems`, puis avance le
niveau. Elle est explicitement marquée **reconstruction**, pas retail.

---

## 4. Recette de reproduction

### 4.1 Pass premium

```csharp
// 1. coût (EntitlementExchangeCost de l'entitlement du pass)
var cost = battlePass.EntitlementExchangeCost;
uint price = battlePass.SubscriptionPrice();

// 2. vérifier la monnaie (EntitlementKey, pas CurrencyType)
if (SteamInventory.GetTotalItemCount(cost.EntitlementKey) < price)
    return InsufficientFunds;

// 3. consommer la monnaie et accorder l'entitlement
var status = SteamInventory.CraftItems(
    battlePass.BattlePassEntitlementKey,      // item à obtenir
    cost.EntitlementKey,                      // ingrédient requis
    price / cost.CostAmount);                 // instances

// 4. rafraîchir
if (status == CraftItemStatus.OK)
    SteamInventory.ForceRefresh(includeDefinitions: true);
```

L'entitlement est ensuite visible via `SteamInventory.IsOwned`, donc
`BattlePassRuntime.IsSubscribed()` devient vrai au prochain `FromProto`/refresh.

### 4.2 Achat de niveaux (reconstruction)

> Le build retail 37822 **ne fait pas** cette transaction (voir §3.5). La
> recette ci-dessous est le maillon manquant, basé sur les données prouvées.

```csharp
// 1. total
uint total = purchaseLevelCount * battlePass.PricePerLevel;

// 2. monnaie = celle de l'EntitlementExchangeCost (prouvé)
var cost = battlePass.EntitlementExchangeCost;
if (SteamInventory.GetTotalItemCount(cost.EntitlementKey) < total)
    return InsufficientFunds;

// 3. consommer (primitive retail)
SteamInventory.CraftItems(
    battlePass.BattlePassEntitlementKey,  // ou l'entitlement de niveau
    cost.EntitlementKey,                  // monnaie
    total / cost.CostAmount);             // nombre d'unités de monnaie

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

Le battle pass **premium** utilise `CraftItems` : le pass se paie avec la monnaie
numérique Steam, pas directement en euros. L'achat de **niveaux** du build
retail ne consomme rien (voir §3.5) ; la reconstruction §3.6 utilise la même
primitive. `StartPurchase` sert à acheter les bundles de monnaie ou les offres
payantes (voir
[`../steam/07_achat_et_microtransactions.md`](../steam/07_achat_et_microtransactions.md)).

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| premium = booléen de profil | c'est un entitlement Steam |
| `SubscriptionPrice` = prix Steam réel | c'est le `CostAmount` en monnaie du jeu |
| acheter un niveau = transaction | le build retail ne fait que valider et afficher ; la transaction est à implémenter |
| utiliser `LevelPurchaseCurrencyType` pour le solde | le contrôle utilise `EntitlementExchangeCost.EntitlementKey` |
| `IsSubscribed` avant l'inventaire | faux tant que Steam n'a pas répondu |
| `PricePerLevel` en euros | c'est une quantité de monnaie numérique |
| confondre `StartPurchase` et `CraftItems` | deux primitives différentes |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E259C0 0x183E25A20 0x183E25B00
python -u il2cpp_disasm.py 0x183C9A480 0x183C9A850 0x183C9A500 0x183C99AF0
python -u il2cpp_disasm.py 0x183D488F0 0x183E84D10 0x183E85710
```

Vérification IL (preuve de l'absence de transaction) :

```powershell
$asm='E:\Battle Aces (Beta)\unity\cpp2il_il_recovery\RGame.dll'
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
.\asm_tool\bin\Release\net10.0\asm_tool.exe dump $asm `
  'Uncapped.UI.UIBattlepassPurchaseLevelsVM' 'UpgradeBattlePassLevel'
```

Attendu : uniquement des `get_Model`, `CurrentLevel`, `_purchaseLevelCount`,
`_rewardItems`, des contrôles de bornes et `ret` — aucun `SteamInventory`,
aucun `CraftItems`, aucun `StartPurchase`.

Voir aussi : [05_recompenses_et_claim.md](05_recompenses_et_claim.md),
[fonctions/04_premium_prix.md](fonctions/04_premium_prix.md),
[`../steam/07_achat_et_microtransactions.md`](../steam/07_achat_et_microtransactions.md).