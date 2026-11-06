# 05 — UI : `ProgressionVM` et écrans Warpath

**Rôle** : comportement des ViewModels du battle pass, de l'ouverture des
écrans à la mise à jour de la barre et au post-partie.

Preuves : `ProgressionVM.cs`, `BattlepassMainScreenVM.cs`,
`BattlepassPostGameVM.cs`, `UIBattlepassPurchaseLevelsVM.cs`,
`BattlePassItemConfirmationVM.cs`, et
[`../../ui_menus/14_ecrans_deck_shop_battlepass.md`](../../ui_menus/14_ecrans_deck_shop_battlepass.md),
[`../../ui_menus/15_dialogues_secondaires.md`](../../ui_menus/15_dialogues_secondaires.md).

---

## 1. `ProgressionVM` (abstrait)

### 1.1 Champs

| Offset | Champ |
|---:|---|
| `+0x58` | `_signalRouter` |
| `+0x60` | `_pool` |
| `+0x68` | `_serviceManager` |
| `+0x70` | `_navigationStack` |
| `+0x78` | `_rewardsContainer` |
| `+0x80` | `_rewardItemPagerVM` |
| `+0x88` | `_pageButtonContainer` |
| `+0x90` | `_pageButtons` |
| `+0x98` | `_currentSelectedRewardItem` |
| `+0xA0` | `_cosmeticItemPreviewVM` |
| `+0xA8` | `_unitPreviewVM` |
| `+0xB0` | `_currencyPreviewVM` |
| `+0xB8` | `_bundlePreviewVM` |
| `+0xC0` | `_gameFeatureUnlockVM` |
| `+0xD0..+0x100` | état d'affichage (`_isSubscribed`, `_currentLevel`, ...) |

### 1.2 `RefreshViewModel` (contrat)

```text
RefreshViewModel():
    model = Model                      // ProgressionRuntime
    IsSubscribed      = model.IsSubscribed()
    SubscriptionPrice = model.SubscriptionPrice()
    CurrentLevel      = model.CurrentLevel
    CurrentLevelProgress = model.CurrentProgressToNextLevel
    TotalProgressToNextLevel = model.TotalProgressToNextLevel
    LevelProgressValue = TotalProgressToNextLevel == 0
        ? 1f
        : CurrentLevelProgress / TotalProgressToNextLevel
    HasReachedMaxLevel = CurrentLevel >= model.MaximumLevel
    ShowLevelPurchaseButton = !HasReachedMaxLevel
    InitializeProgressionRewardItems()
    AutoSelectItem()
```

### 1.3 `InitializeProgressionRewardItems`

```text
pour chaque item de model.RewardItems:
    vm = _pool.Get<ProgressionRewardItemVM>()
    vm.SetModel(item)
    vm.IsNextLevel = (item.RequiredLevel == model.CurrentLevel + 1)
    vm.IsSelected  = (item == _currentSelectedRewardItem)
    _rewardsContainer.Add(vm)
```

### 1.4 `AutoSelectItem`

Sélectionne le palier courant (ou le prochain) et met à jour l'aperçu :

```text
AutoSelectItem():
    item = GetRewardItemForLevel(CurrentLevel + 1) ?? GetRewardItemForLevel(CurrentLevel)
    if item == null: return
    _currentSelectedRewardItem = item
    UpdateRewardItemPreview(item)
```

`UpdateRewardItemPreview` choisit `CosmeticItemPreviewVM`, `UnitPreviewVM`,
`CurrencyPreviewVM`, `BundlePreviewVM` ou `UIGameFeatureUnlockVM`.

### 1.5 Navigation

| Méthode | Effet |
|---|---|
| `GoToNextPage` / `GoToPreviousPage` | pagination |
| `TravelToGivenPage(int)` | saut de page |
| `SelectItemByLevel(uint, bool isJustReached)` | sélection par niveau |
| `OnFinalRewardSelected(IntKey<Entitlement>)` | récompense finale |

### 1.6 Animations

| Propriété | Effet |
|---|---|
| `ShouldPlayItemClaimAnimation` | animation de claim |
| `ShouldPlayItemGlitchAnimation` | animation de « glitch » |
| `TriggerItemJustReachedAnimation(item)` | déclenché si `JustAcquired` |

---

## 2. `BattlepassMainScreenVM`

```csharp
public class BattlepassMainScreenVM : ProgressionVM
{
    public void OnPurchaseLevelClicked();
}
```

`OnPurchaseLevelClicked` ouvre le dialogue `41`
(`UIBattlepassPurchaseLevelsVM`) par type. Voir
[../07_ui_et_scenes.md](../07_ui_et_scenes.md) §3.

---

## 3. `ProgressionRewardItemVM`

| Propriété | Source | Cible |
|---|---|---|
| `ItemClaimed` | `item.ItemClaimed` | coche |
| `ItemLocked` | `item.ItemLocked` | cadenas |
| `ItemPending` | `item.ItemPending` | spinner |
| `RequiredLevel` | `item.RequiredLevel` | texte |
| `RequiredProgress` | `item.RequiredProgress` | texte |
| `RequiresSubscription` | `item.RequiresSubscription` | badge premium |
| `RewardType` | `item.ItemRewardType` | icône |
| `IsCBTOnly` | `AreAllItemsCBTOnly(reward)` | badge CBT |
| `IsNextLevel` | `RequiredLevel == CurrentLevel + 1` | surbrillance |
| `IsSelected` | sélection | bordure |

`OnItemSelected` publie `SelectedProgressionRewardItemChangedSignal`, consommé
par `ProgressionVM.UpdateCurrentSelectedItem`.

---

## 4. `UIBattlepassPurchaseLevelsVM`

| Propriété | Calcul |
|---|---|
| `PurchaseLevelCount` | `_purchaseLevelCount` (`+0x78`) |
| `TotalPurchasePrice` | `count × PricePerLevel` |
| `HasEnoughCurrency` | solde ≥ total |

| Méthode | Effet |
|---|---|
| `PurchaseOneMoreLevel` | `count++` |
| `PurchaseOneLessLevel` | `count--` (min 0) |
| `OnLevelCountInputSubmitted(string)` | parse et borne |
| `FinalizePurchase` | `UpgradeBattlePassLevel()` + `TravelToPurchaseSuccessPrompt()` |
| `CancelLevelPurchase` | ferme sans consommer |

`_rewardItemContainer` reçoit les `RewardItemVM` des niveaux achetés.

### Piège

`UpgradeBattlePassLevel` **ne consomme pas** la monnaie : son corps (IL + natif)
ne fait que valider `CurrentLevel + _purchaseLevelCount` contre
`_rewardItems.Count`. Le build retail 37822 est donc incomplet sur ce point.
Voir [../06_premium_et_achat_de_niveaux.md](../06_premium_et_achat_de_niveaux.md) §3.5–3.6.

---

## 5. `BattlepassPostGameVM`

| Méthode | Effet |
|---|---|
| `OnProgressChange(float)` | met à jour la barre |
| `OnProgressionLevelUp()` | animation de niveau |
| `FinishClaimRewardItemAnimation(item)` | animation de claim |
| `FinishGlitchRewardItemAnimation(item)` | animation de glitch |
| `UpdateLevelProgress()` | recalcule |
| `SetupProgressBarModel(...)` | configure la barre |
| `RefreshViewModel()` | rafraîchit |
| `OnContinue()` | ferme |

Piloté par `UIPostGameController+BattlepassState` (`TransitionIn` / `Update` /
`TransitionOut`).

---

## 6. `BattlePassItemConfirmationVM`

| Propriété | Source |
|---|---|
| `LevelPurchased` | `PurchaseLevelCount` |
| `IsSingleItem` | nombre d'items achetés |

`RefreshViewModel` construit la grille des items débloqués.

---

## 7. Pièges

| Piège | Réalité |
|---|---|
| `CurrentLevel` 1-based dans la VM | le runtime est 0-based |
| `GetRewardItemForLevel(CurrentLevel)` | renvoie le précédent |
| `LevelProgressValue` division par 0 | gérer `TotalProgressToNextLevel == 0` |
| oublier `IsNextLevel` | pas de surbrillance |
| `AutoSelectItem` sur liste vide | retourner sans sélection |

## 8. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json;print(len(json.load(open('_bind_battlepass_full.json',encoding='utf-8'))))"
python -u il2cpp_disasm.py 0x183C9A500 0x183C9A480
```

Attendu : `57` composants Bindy ; `FinalizePurchase` appelle
`UpgradeBattlePassLevel` puis `TravelToPurchaseSuccessPrompt`.

Voir aussi : [../07_ui_et_scenes.md](../07_ui_et_scenes.md),
[`../../ui_menus/14_ecrans_deck_shop_battlepass.md`](../../ui_menus/14_ecrans_deck_shop_battlepass.md).