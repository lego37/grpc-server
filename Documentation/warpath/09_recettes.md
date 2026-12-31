# 09 — Recettes de reproduction

**Rôle** : recettes complètes, côté serveur et côté client, pour reproduire le
Warpath de bout en bout : données, progression, récompenses, premium, achat de
niveaux, UI et cosmétiques.

Chaque recette indique ce qui est **prouvé** et ce qui est **reconstruit**.

---

## 1. Données statiques

### 1.1 Créer une saison

```csharp
var season = ScriptableObject.CreateInstance<SeasonDefinition>();
season._battlePass = battlePass;              // BattlePassDefinition

var source = ScriptableObject.CreateInstance<SeasonSource>();
source._name = "Season1";
source._seasonDefinition = season;

var table = ScriptableObject.CreateInstance<SeasonTable>();
table.Set(1, source);                          // id de saison = 1
```

### 1.2 Créer un battle pass

```csharp
var free = ScriptableObject.CreateInstance<ProgressionItem>();
free._definition = freeProgression;            // ProgressionDefinition

var paid = ScriptableObject.CreateInstance<ProgressionItem>();
paid._definition = paidProgression;

var entry = ScriptableObject.CreateInstance<Entitlement>();
entry._definition = battlepassEntitlementDefinition;

var bp = new BattlePassDefinition
{
    _freeBattlePass = new IntKey<ProgressionItem>(free.Id),
    _paidBattlePass  = new IntKey<ProgressionItem>(paid.Id),
    _paidBattlePassEntitlement = new IntKey<Entitlement>(entry.Id),
};

var config = bp.ToProto();                      // BattlePassConfig
```

### 1.3 Créer un palier

```csharp
var reward = new Reward
{
    _rewardType = RewardType.Entitlement,
    _items = new[] { new RewardItemEntitlement { _id = cosmeticEntitlementKey } }
};

var criterion = new Criterion { /* stat = battlepass XP, valeur = seuil */ };
var criteria = new ProgressionCriteria
{
    _operator = ProgressionOperator.And,
    _criteria = new[] { criterion }
};

var item = new ProgressionRewardItemDefinition
{
    _id = nextId++,
    _reward = reward,
    _criteria = criteria
};

// ajouter item à ProgressionDefinition._items
```

> **Seuils** : `RequiredProgress` est lu sur le **premier** `Criterion` du
> palier ; les seuils doivent être **strictement croissants**
> (voir [04](04_progression_et_niveaux.md) §3).

### 1.4 Envoyer la config

```text
SeasonConfig {
  seasonId = 1,
  battlePass = BattlePassConfig {
    battlePassFreeProgressionId = <free.Id>,
    battlePassPaidProgressionId = <paid.Id>,
    battlePassEntitlementId     = <entry.Id>
  }
}
```

---

## 2. Progression (serveur)

### 2.1 État initial

```python
def initial_state(player):
    return SeasonRuntimeState(
        seasonId=1,
        battlePass=BattlePassRuntimeState(
            battlePassEntitlementId=premium_entitlement_id,
            battlePassFree=ProgressionRuntimeState(
                progressionConfig=free_config,
                progressionState=ProgressionState(key=free_key, items=[]),
                optionalStatSource=stats),
            battlePassPaid=ProgressionRuntimeState(...),
        ),
        seasonStatSource=season_stats,
    )
```

### 2.2 Ajouter de l'XP

```python
def add_xp(player, amount):
    player.stats["battlepass_xp"] += amount
    # le serveur recalcule les niveaux et les récompenses
    return reconcile(player)
```

### 2.3 Réconcilier

```python
def reconcile(player):
    resp = ReconcileProgressionResponse(
        playerProgression=player.progression,
        newRewards=granted_rewards(player),   # voir §3
        featureFlags=player.feature_flags,
    )
    return resp
```

Le client applique via `SeasonRuntime.UpdateState` (voir [02](02_flux_execution.md)).

---

## 3. Récompenses

### 3.1 Accorder un palier

```python
def grant_level(player, track, level):
    item = track.reward_items[level - 1]
    item.state = RewardState.GRANTED
    item.granted_reward = item.reward
    item.unix_time_seconds = now()
    for entitlement in item.reward.items:
        player.inventory.add(entitlement.id, 1)
    return EndOfGameProgressionReward(
        key=track.key,
        rewardState=item.to_state_proto())
```

### 3.2 Renvoyer

```python
resp = ReconcileProgressionResponse(
    playerProgression=player.progression,
    newRewards=[
        GrantedNewReward(progressionReward=grant_level(player, free_track, 3)),
        GrantedNewReward(progressionReward=grant_level(player, paid_track, 3)),
    ])
```

### 3.3 Côté client

```csharp
// AccountService.FrontServer_OnReconcileProgression
HandleNewRewards(response.NewRewards);
HandleProgressionUpdate(response.PlayerProgression, response.FeatureFlags, source);
// -> SeasonRuntime.UpdateState -> ProgressionRewardItemRuntime.UpdateState
// -> JustAcquired si transition vers Granted
```

---

## 4. Premium

### 4.1 Accorder (test)

```python
def grant_premium(player):
    player.inventory.add(premium_entitlement_id, 1)
    player.battlepass_entitlement_id = premium_entitlement_id
    return reconcile(player)
```

### 4.2 Vérifier côté client

```csharp
bool premium = SteamInventory.IsOwned(battlePass.BattlePassEntitlementKey);
Debug.Assert(premium == battlePass.IsSubscribed());
```

### 4.3 Acheter (retail)

Voir [06](06_premium_et_achat_de_niveaux.md) §4.1 :
`CraftItems(BattlePassEntitlementKey, currency, price)`.

---

## 5. Achat de niveaux

> **Important** : dans le build retail 37822, `UpgradeBattlePassLevel` ne
> consomme rien (voir [06](06_premium_et_achat_de_niveaux.md) §3.5). La recette
> ci-dessous est le **maillon manquant** à implémenter.

```csharp
uint total = purchaseLevelCount * battlePass.PricePerLevel;

// La monnaie est celle de l'EntitlementExchangeCost (prouvé), pas
// LevelPurchaseCurrencyType.
var cost = battlePass.EntitlementExchangeCost;
if (SteamInventory.GetTotalItemCount(cost.EntitlementKey) < total)
    return InsufficientFunds;

SteamInventory.CraftItems(
    LevelEntitlementKey,                   // recette : PricePerLevel / instance
    cost.EntitlementKey,                   // monnaie
    purchaseLevelCount);                   // instances
SteamInventory.ForceRefresh(true);
```

Puis le serveur met à jour `CurrentLevel` via `ReconcileProgressionResponse`.

---

## 6. UI

### 6.1 Ouvrir l'écran

```csharp
// UIPrefabTable id 40
var screen = uiPrefabTable.Instantiate(40, parent);
screen.GetComponent<BattlepassMainScreenVM>()
      .SetModel(seasonRuntime.BattlePass);
```

### 6.2 Rafraîchir

```csharp
progression.ProgressionUpdated += () =>
{
    vm.CurrentLevel             = progression.CurrentLevel;
    vm.CurrentLevelProgress     = progression.CurrentProgressToNextLevel;
    vm.TotalProgressToNextLevel = progression.TotalProgressToNextLevel;
    vm.LevelProgressValue       = progression.TotalProgressToNextLevel == 0
        ? 1f
        : (float)progression.CurrentProgressToNextLevel / progression.TotalProgressToNextLevel;
    vm.IsSubscribed             = progression.IsSubscribed();
    vm.SubscriptionPrice        = progression.SubscriptionPrice();
    vm.HasReachedMaxLevel       = progression.CurrentLevel >= progression.MaximumLevel;
};
```

### 6.3 Acheter des niveaux

```csharp
// BattlepassMainScreenVM
public void OnPurchaseLevelClicked()
{
    var dialog = OpenDialog(41, model: progression);
    // UIBattlepassPurchaseLevelsVM
    //   PurchaseLevelCount, TotalPurchasePrice, HasEnoughCurrency
    //   FinalizePurchase() -> UpgradeBattlePassLevel()
}
```

### 6.4 Post-partie

```csharp
// BattlepassPostGameVM
foreach (var item in progression.RewardItems)
    if (item.JustAcquired)
        StartCoroutine(FinishClaimRewardItemAnimation(item));
```

---

## 7. Cosmétiques

Voir [08](08_acquisition_cosmetiques.md) et
[`../cosmetiques/11_recettes.md`](../cosmetiques/11_recettes.md).

```text
palier -> RewardItemEntitlement -> Entitlement
       -> EntitlementConfig.CosmeticKey -> CosmeticItem
       -> CosmeticDefinition -> EquipCosmeticAsset -> loadout
```

---

## 8. Jeu de test minimal

| Étape | Attendu |
|---|---|
| 1. Config valide | `SeasonConfig` + `BattlePassConfig` |
| 2. `FromProto` | 2 tracks, paliers intercalés |
| 3. `add_xp(300)` | niveau 3, barre 50/200 |
| 4. `grant_level(3)` | `Granted`, cosmétique possédé |
| 5. `grant_premium` | `IsSubscribed() == true` |
| 6. `PurchaseLevelCount = 2` | `TotalPurchasePrice = 2 × PricePerLevel` |
| 7. équiper le cosmétique | `CosmeticLoadout` mis à jour |

---

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E25390 0x183E25910 0x183D2F510 0x183D317C0
python -u il2cpp_disasm.py 0x183E259C0 0x183E25A20 0x183D2D570
```

Voir aussi : [02_flux_execution.md](02_flux_execution.md),
[10_pieges_et_limites.md](10_pieges_et_limites.md),
[`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md).