# 07 — UI et scènes

**Rôle** : documenter les écrans Warpath, leurs ViewModels, leurs prefabs, la
scène dans laquelle ils sont chargés et le flux de navigation.

Preuves : prefabs `UIPrefabTable` (export 2026), `BattlepassMainScreenVM`,
`ProgressionVM`, `BattlepassPostGameVM`, `UIBattlepassPurchaseLevelsVM`,
`BattlePassItemConfirmationVM`, `UIBattlepassSeasonEndVM`,
`UIBattlepassSeasonWelcomeVM`, `UIShopBPPurchaseVM`, et
[`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md),
[`../ui_menus/15_dialogues_secondaires.md`](../ui_menus/15_dialogues_secondaires.md).

---

## 1. Scène et chargement

Tous les écrans de menu (deck, boutique, battle pass) vivent dans la **scène de
menu** `RGameMenuScene` (chargée par `MenuSceneManager`, voir
[`../ui_menus/02_boot.md`](../ui_menus/02_boot.md) et
[`../ui_menus/services/01_bootstrap_et_ordre_de_chargement.md`](../ui_menus/services/01_bootstrap_et_ordre_de_chargement.md)).

```text
RGameInit
  -> PersistentManagersSO -> RGameManagers
  -> RGameMenuScene (Additive)
       ├─ UIMenuCanvas
       ├─ MenuSceneManager
       ├─ Hangar / UnitPreviewRT
       └─ écrans instanciés à la demande via UIPrefabTable + Addressables
```

Les prefabs Warpath ne sont **pas** chargés au boot : ils sont instanciés par
`UIPrefabTable` (`AssetReference`) quand le joueur ouvre l'écran ou le dialogue.

### 1.1 Table des prefabs Warpath

| Id | Prefab | ViewModel racine | Rôle |
|---:|---|---|---|
| `40` | `Menu/Battlepass/BattlepassMainScreen.prefab` | `BattlepassMainScreenVM` | écran principal |
| `41` | `Menu/Battlepass/Battlepass_PurchaseLevelsDialog.prefab` | `UIBattlepassPurchaseLevelsVM` | achat de niveaux |
| `43` | `Menu/Battlepass/Battlepass_SeasonEndDialog.prefab` | `UIBattlepassSeasonEndVM` | fin de saison |
| `44` | `Menu/Battlepass/Battlepass_SeasonWelcomeDialog.prefab` | `UIBattlepassSeasonWelcomeVM` | accueil de saison |
| `45` | `Menu/Battlepass/Battlepass_SkipUnitTutorialDialog.prefab` | `UIBattlepassSkipUnitTutorialVM` | saut de tutoriel |
| `70` | `Menu/Shop/Shop_PurchaseBattlepassDialog.prefab` | `UIShopBPPurchaseVM` | achat du pass |
| `71` | `Menu/Battlepass/BattlePass_ItemConfirmationDialog.prefab` | `BattlePassItemConfirmationVM` | confirmation d'item |
| `74` | `Menu/Battlepass/PostGame_BattlepassRewardsScreen.prefab` | `BattlepassPostGameVM` | récompenses post-partie |
| `75` | `Menu/PostGame/PostGame_LootBoxEarnedDialog.prefab` | `PostGameLevelUpNoticeVM` | coffre gagné |

---

## 2. `BattlepassMainScreen` (id `40`)

### 2.1 Structure

```text
BattlepassMainScreen
├─ BattlepassMainScreenVM (ProgressionVM)
│    ├─ CurrentLevel            -> LevelText.Arg1
│    ├─ CurrentLevelProgress    -> XPText.Arg1
│    ├─ TotalProgressToNextLevel-> XPText.Arg2
│    ├─ LevelProgressValue      -> Fill.fillAmount
│    ├─ SubscriptionPrice       -> PriceText.text
│    ├─ ShowLevelPurchaseButton -> PurchaseLevelsButton.active
│    ├─ ShowBundleItemList      -> BundlePreview.active
│    └─ HasReachedMaxLevel      -> ProgressContainer.active
├─ PagerVM                      -> Prev/NextPageButton, TempRewardsGrid
├─ SeasonProgressVM             -> SeasonText / SeasonEndText
├─ CosmeticItemPreviewVM        -> aperçu cosmétique
├─ UnitPreviewVM / UnitVM       -> aperçu unité
├─ BundlePreviewVM / CurrencyPreviewVM
└─ Watermarks / SC / HC
```

### 2.2 `ProgressionVM` (classe de base)

| Propriété | Type | Sens |
|---|---|---|
| `CurrentLevel` | `uint` | niveau courant (0-based) |
| `CurrentLevelProgress` | `ulong` | XP dans le niveau |
| `TotalProgressToNextLevel` | `ulong` | XP requise |
| `LevelProgressValue` | `float` | ratio pour la barre |
| `IsSubscribed` | `bool` | premium |
| `SubscriptionPrice` | `uint` | prix |
| `ShowLevelPurchaseButton` | `bool` | bouton d'achat |
| `HasReachedMaxLevel` | `bool` | fin de track |
| `IsFeature` / `IsPreviewItemLocked` | `bool` | aperçu |
| `ShouldPlayItemClaimAnimation` / `ShouldPlayItemGlitchAnimation` | `bool` | animations |

`RefreshViewModel` recalcule ces valeurs depuis `ProgressionRuntime` et
`BattlePassRuntime`, puis met à jour les `RewardItemVM` via
`InitializeProgressionRewardItems`.

### 2.3 Paliers

`ProgressionRewardItemPagerVM` instancie un `ProgressionRewardItemVM` par
palier (prefab `Progression_TrackItem`, ids `58`/`118`). Chaque VM expose
`ItemClaimed`, `ItemLocked`, `ItemPending`, `RequiredLevel`, `RequiredProgress`,
`RequiresSubscription`, `RewardType`, `IsCBTOnly`.

`ProgressionRewardItemPagerVM` pagine les paliers :
`IsFirstPage`/`IsLastPage`/`HasPages` pilotent les boutons.

### 2.4 Aperçu

`ProgressionVM` sélectionne le bon aperçu selon le type de récompense :

| Type | Aperçu |
|---|---|
| cosmétique | `CosmeticItemPreviewVM` (3D/vidéo/2D) |
| unité | `UnitPreviewVM` + `UnitVM` |
| monnaie | `CurrencyPreviewVM` |
| bundle | `BundlePreviewVM` (avec `BundlePreviewVM.ItemCount`) |
| feature | `UIGameFeatureUnlockVM` |

Le détail des aperçus cosmétiques est dans
[`../cosmetiques/06_apercu_et_rendu.md`](../cosmetiques/06_apercu_et_rendu.md).

---

## 3. Achat de niveaux (id `41`)

`BattlepassMainScreenVM.OnPurchaseLevelClicked()` ouvre le dialogue `41`
**par type** (pas par `IntKey`) et l'initialise avec le `BattlePassRuntime`.

| Propriété | Cible |
|---|---|
| `PurchaseLevelCount` | `LevelInput.text`, `Label_loc.Arg1` |
| `TotalPurchasePrice` | `PriceText` |
| `HasEnoughCurrency` | état du bouton d'achat |

Méthodes : `PurchaseOneMoreLevel`, `PurchaseOneLessLevel`,
`OnLevelCountInputSubmitted(string)`, `FinalizePurchase`, `CancelLevelPurchase`.
`_rewardItemContainer` reçoit les `RewardItemVM` des niveaux achetés.

Flux prouvé :

```text
OnPurchaseLevelClicked
  -> open 41 (UIBattlepassPurchaseLevelsVM)
       -> PurchaseOneMoreLevel / OnLevelCountInputSubmitted
       -> FinalizePurchase()                       // 0x183C9A500
            -> UpgradeBattlePassLevel()            // 0x183C9A850 : validation d'index
            -> TravelToPurchaseSuccessPrompt()     // 0x183C9A520 : dialogue générique
                 InventoryItemCollectionModel { ConfirmationItems }
```

> **Le build retail 37822 ne consomme pas la monnaie et n'accorde pas les
> niveaux** : `UpgradeBattlePassLevel` ne fait que valider les index (voir
> [06](06_premium_et_achat_de_niveaux.md) §3.5). `TravelToPurchaseSuccessPrompt`
> ouvre le dialogue de confirmation d'items (modèle `InventoryItemCollectionModel`,
> le même type que `71`) mais n'effectue aucune transaction.

Voir [06](06_premium_et_achat_de_niveaux.md) pour le prix, le solde et la
reconstruction du maillon manquant.

---

## 4. Achat du pass premium (id `70`)

`UIShopBPPurchaseVM` :

| Propriété | Cible |
|---|---|
| `BattlePassId` | `SeasonText.Arg1` |
| `IsHardCurrencyPurchase` / `IsSoftCurrencyPurchase` | affichage du prix |
| `DisplayPrice` | `PriceText.text` |
| `CanPurchaseItem` | bouton |

`FinalizeBattlePassPurchase()` :

```text
FinalizeBattlePassPurchase()
  -> ShopPurchaseItemVM.FinalizePurchaseWithSteam()
       -> SteamInventory.CraftItems(BattlePassEntitlementKey, currency, price)
  -> GetAllLockedItemsToLevel(CurrentLevel)
  -> construit la liste des entitlements débloqués
  -> ouvre 109 (PurchaseProcessing) puis 36 (RewardConfirmation)
```

Voir [`../ui_menus/15_dialogues_secondaires.md`](../ui_menus/15_dialogues_secondaires.md)
§3.3.

---

## 5. Post-partie (id `74`)

`BattlepassPostGameVM` :

| Méthode | Rôle |
|---|---|
| `OnProgressChange(float)` | met à jour la barre |
| `OnProgressionLevelUp()` | déclenche l'animation de niveau |
| `FinishClaimRewardItemAnimation(item)` | animation de claim |
| `FinishGlitchRewardItemAnimation(item)` | animation de « glitch » |
| `UpdateLevelProgress()` | recalcule la barre |
| `OnContinue()` | ferme l'écran |

Il est piloté par `UIPostGameController+BattlepassState` (état FSM
`TransitionIn` / `Update` / `TransitionOut`). Le déclencheur est
`JustAcquired` sur un `ProgressionRewardItemRuntime`.

---

## 6. Saison (ids `43`, `44`)

| Écran | ViewModel | Textes |
|---|---|---|
| `43` fin de saison | `UIBattlepassSeasonEndVM` | `SeasonHasEndedTitle`, `SeasonEndText`, `SeasonEndLevelsLabel`, `SeasonEndValueText` |
| `44` accueil | `UIBattlepassSeasonWelcomeVM` | textes de saison |

`SeasonProgressVM` (présent dans le menu et la boutique) lit `SeasonRuntime` :

| Propriété | Cible |
|---|---|
| `SeasonId` | `SeasonText.Arg1` / `SeasonNumber.Arg1` |
| `SeasonRemainingDays` | `SeasonEndText.Arg1` / `Text.Arg1` |

`SeasonStatsVM`, `SeasonBadgesVM` affichent le rang de saison (rating, ligue).

---

## 7. Navigation résumée

```text
Menu principal
  ├─ Go To Warpath -> 40 BattlepassMainScreen
  │     ├─ PurchaseLevelsButton -> 41
  │     ├─ RewardItem -> 71 (confirmation)
  │     └─ SeasonInfo -> 43/44
  └─ ShopMainScreen
        └─ Shop_PurchaseBattlepassDialog -> 70

Fin de partie
  └─ PostGame -> 74 BattlepassPostGameVM
```

---

## 8. Pièges

| Piège | Réalité |
|---|---|
| chercher une scène « battlepass » | c'est la scène de menu |
| charger les prefabs au boot | ils sont instanciés à la demande |
| `CurrentLevel` 1-based dans l'UI | la VM ajoute l'affichage, le runtime est 0-based |
| confondre `41` et `70` | `41` = niveaux, `70` = pass complet |
| croire que `71` est un achat | c'est une confirmation |
| oublier `SeasonProgressVM` | la date de fin manque |

## 9. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183C9A500 0x183C9B780 0x183D488F0
python -u -c "import json;d=json.load(open('_bind_battlepass_full.json',encoding='utf-8'));print(len(d))"
```

Attendu : `57` composants Bindy sur `BattlepassMainScreen`.

Voir aussi : [`../ui_menus/14_ecrans_deck_shop_battlepass.md`](../ui_menus/14_ecrans_deck_shop_battlepass.md),
[`../ui_menus/15_dialogues_secondaires.md`](../ui_menus/15_dialogues_secondaires.md),
[fonctions/05_ui_progressionvm.md](fonctions/05_ui_progressionvm.md).