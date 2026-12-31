# 15 — Dialogues secondaires

Dernière mise à jour : 01/11/2026.

Statut : **complet** pour l'inventaire, les classes racines, les liaisons
Bindy et les déclencheurs. Les déclencheurs de `33`, `35`, `37` et `41` sont
**prouvés par modèle unique et par désassemblage** ; ceux de `38`, `43`, `44`,
`45` et `75` n'existent **ni en sérialisé ni dans le code** de ce build
(assets de catalogue non ouverts). Le contenu dynamique de six coquilles sans
bindings reste décrit par ses tables.

## 1. Périmètre

Cette fiche prolonge
[14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md), qui
couvre les trois écrans principaux. Elle documente les prefabs que ces écrans
ouvrent par-dessus eux-mêmes : achat d'un objet, achat de monnaie dure,
ouverture de loot box, achat de niveaux de battlepass, confirmation de
récompense, écrans de fin de saison, récompenses post-partie et dialogues
communs.

Les 22 dialogues retenus sont ceux de `UIPrefabTable` qui portent une classe
`ViewModel` de dialogue et qui sont référencés par les flux boutique,
battlepass, post-partie ou menu :

| id | Prefab | Classe racine | Script racine | Taille | Composants / liaisons / cibles |
|---:|---|---|---:|---:|---:|
| `31` | `Menu/Shop/Shop_HCPurchaseDialog.prefab` | `Uncapped.UI.HCPurchaseVM` | `-1601797828` | 728 575 o | 6 / 11 / 11 |
| `33` | `Menu/Shop/Shop_LootBoxInfoDialog.prefab` | `Uncapped.UI.UILootBoxInfoVM` | `159289548` | 270 542 o | 0 / 0 / 0 |
| `35` | `Menu/Shop/Shop_OpenLootBoxDialog.prefab` | `Uncapped.UI.UIShopOpenLootBoxVM` | `847178728` | 318 000 o | 1 / 2 / 2 |
| `36` | `Menu/Shop/Shop_RewardConfirmationDialog.prefab` | `Uncapped.UI.ShopRewardConfirmationVM` | `1447364896` | 268 934 o | 1 / 1 / 1 |
| `37` | `Menu/Shop/Shop_RewardSummaryDialog.prefab` | `Uncapped.UI.UIShopRewardSummaryVM` | `-1073441808` | 274 250 o | 1 / 4 / 4 |
| `38` | `Menu/Shop/Shop_RewardUnlockDialog.prefab` | `Uncapped.UI.UIShopRewardUnlockVM` | `2123637490` | 375 670 o | 3 / 13 / 13 |
| `39` | `Menu/Shop/Shop_PurchaseItemDialog.prefab` | `Uncapped.UI.ShopPurchaseItemVM` | `-1893645737` | 385 572 o | 7 / 12 / 21 |
| `41` | `Menu/Battlepass/Battlepass_PurchaseLevelsDialog.prefab` | `Uncapped.UI.UIBattlepassPurchaseLevelsVM` | `1112506397` | 606 314 o | 3 / 5 / 8 |
| `43` | `Menu/Battlepass/Battlepass_SeasonEndDialog.prefab` | `Uncapped.UI.UIBattlepassSeasonEndVM` | `-927622054` | 319 536 o | 0 / 0 / 0 |
| `44` | `Menu/Battlepass/Battlepass_SeasonWelcomeDialog.prefab` | `Uncapped.UI.UIBattlepassSeasonWelcomeVM` | `-1671075633` | 283 266 o | 0 / 0 / 0 |
| `45` | `Menu/Battlepass/Battlepass_SkipUnitTutorialDialog.prefab` | `Uncapped.UI.UIBattlepassSkipUnitTutorialVM` | `954285027` | 253 182 o | 0 / 0 / 0 |
| `70` | `Menu/Shop/Shop_PurchaseBattlepassDialog.prefab` | `Uncapped.UI.UIShopBPPurchaseVM` | `35558851` | 427 122 o | 5 / 8 / 11 |
| `71` | `Menu/Battlepass/BattlePass_ItemConfirmationDialog.prefab` | `Uncapped.UI.BattlePassItemConfirmationVM` | `-180546507` | 332 620 o | 1 / 2 / 3 |
| `74` | `Menu/Battlepass/PostGame_BattlepassRewardsScreen.prefab` | `Uncapped.UI.BattlepassPostGameVM` | `415048601` | 3 991 978 o | 61 / 158 / 233 |
| `75` | `Menu/PostGame/PostGame_LootBoxEarnedDialog.prefab` | `Uncapped.UI.PostGameLevelUpNoticeVM` | `1332166026` | 261 476 o | 1 / 2 / 2 |
| `88` | `Menu/Shop/Shop_PurchaseUnitDetailsDialog.prefab` | `Uncapped.UI.PurchaseUnitVM` | `1623131125` | 2 085 889 o | 40 / 74 / 99 |
| `89` | `Menu/Common_SimpleDialog.prefab` | `Uncapped.UI.SimpleDialogVM` | `-1923228025` | 318 051 o | 1 / 3 / 3 |
| `105` | `Menu/Play/Play_RewardGrantDialog.prefab` | `Uncapped.UI.RewardGrantedDialogVM` | `96403237` | 325 393 o | 0 / 0 / 0 |
| `107` | `Menu/Common_SpinnerDialog.prefab` | `Uncapped.UI.SpinnerDialogVM` | `875050371` | 260 109 o | 1 / 1 / 1 |
| `109` | `Menu/Shop/Shop_PurchaseProcessingConfirmDialog.prefab` | `Uncapped.UI.PurchaseProcessingVM` | `1089950253` | 274 691 o | 1 / 1 / 1 |
| `143` | `Menu/Menu_DailyRewards_Dialog.prefab` | `Uncapped.UI.DailyRewardDialogVM` | `2083369203` | 318 629 o | 1 / 2 / 2 |
| `145` | `Menu/Menu_ReturningPlayerDialog.prefab` | `Uncapped.UI.CBTReturningPlayerDialogVM` | `696889745` | 359 100 o | 0 / 0 / 0 |

Les chemins `Menu/...` sont les adresses logiques de `_uiprefab_table.json`.
Dans l'export 2026, les fichiers sont **aplatis à la racine** de
`ripped_2026_2_0_0\ExportedProject\Assets\` : le chemin
`Assets/RGame/Content/UI/Prefabs/Menu/...` n'est pas un chemin fichier. C'est
la cause du premier échec de `_dump_dialog_bindings.py` (voir § 11).

Sont **hors périmètre** de cette fiche, bien que présents dans
`UIPrefabTable` : `ModalConfirmVM` (`52`), `Common_ConnectionDialog` (`67`),
`LeagueInfo` (`108`), `BreakingNews` (`110`), `Common_RejoinGameDialog`
(`121`), `Menu_koKRComplianceDialog` (`129`), `DeckRecommendationDialog`
(`154`) et `Menu_SurveyContainer` (`157`). Ils relèvent d'autres flux.

## 2. Méthode et comptages

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
$a = 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
python -u _dump_dialog_bindings.py --assets "$a"
python -u _map_dialog_scripts.py --assets "$a" `
  --cs 'E:\Battle Aces (Beta)\work\DiffableCs' `
  --json _dialog_script_map.json
```

`_dump_dialog_bindings.py` lit `_uiprefab_table.json`, retrouve chaque prefab
par son **basename** (avec repli `rglob`), puis réutilise le parseur de
`unity_bindy_dump.py`. Il ne retient que les `MonoBehaviour` qui ont un bloc
`_bindings` non vide. Un ViewModel racine sans liaison n'apparaît donc pas
dans le dump, même s'il est le composant principal du prefab.

Les noms de classes racines du § 1 viennent du champ `type` de
`_uiprefab_table.json`, pas de `_map_dialog_scripts.py`. Ce dernier ne sert
qu'à proposer des classes pour les scripts enfants sans type déclaré ; son
score de recouvrement peut confondre deux classes qui partagent un champ
(`_rewardItemContainer` existe dans plusieurs VM).

| Famille | Prefabs | Composants | Liaisons | Cibles | Taille cumulée |
|---|---:|---:|---:|---:|---:|
| boutique et achats | 8 | 24 | 51 | 63 | 3 048 665 o |
| battlepass | 5 | 4 | 7 | 11 | 1 794 918 o |
| post-partie | 3 | 62 | 160 | 235 | 4 578 847 o |
| achat d'unité | 1 | 40 | 74 | 99 | 2 085 889 o |
| dialogues communs | 5 | 4 | 7 | 7 | 1 530 580 o |
| **total** | **22** | **134** | **299** | **415** | **13 038 899 o** |

Le dump `_bind_dialogs_full.json` fait 154 634 o après conversion UTF-8. Les
42 scripts distincts qui portent des liaisons se répartissent entre les
classes racines (§ 10.1), les scripts enfants spécifiques aux dialogues
(§ 10.2) et les scripts partagés documentés dans la fiche 14 (§ 10.2). Les
deux gros prefabs (`74` et `88`) concentrent 101 des 134 composants liés et
232 des 299 liaisons ; les vingt autres dialogues sont des coquilles légères.

## 3. Boutique et achats

### 3.1 `31` — `Shop_HCPurchaseDialog` / `HCPurchaseVM`

Ce dialogue n'est pas une confirmation d'achat d'objet : c'est le sélecteur de
**packs de monnaie dure** (HC). La racine `HCPurchaseVM` ne porte aucune
liaison ; elle référence cinq blocs `HardCurrencyPurchaseVM` via
`_purchaseVMs`.

| Composant | Script | Liaison source → cible |
|---|---:|---|
| `HCContainer` | `-508172582` `DigitalCurrencyVM` | `Count` → `HCText.text` |
| `HC1` … `HC5` | `1717395440` `HardCurrencyPurchaseVM` | `Price` → `HCPrice.text` ; `PurchaseCount` → `PriceText.text` |

Chaque bloc `HCn` est une offre distincte. `HardCurrencyPurchaseVM` expose
`Price`, `PurchaseCount` et `Bonus`, et sa méthode `StartPurchase()` lance le
flux Steam. Le bonus n'est pas lié dans ce prefab (**limite** : lu par le
modèle ou affiché ailleurs). Les cinq composants enfants ne sérialisent que
`_bindings` ; les prix et quantités sont injectés à l'exécution.

### 3.2 `39` — `Shop_PurchaseItemDialog` / `ShopPurchaseItemVM`

Dialogue d'achat d'un objet ou d'un lot, avec prix en SC ou HC. Avec 7
composants, 12 liaisons et 21 cibles, c'est le dialogue d'achat d'objet le
plus complet de la famille boutique ; seuls `74` et `88` font plus dans
l'ensemble de la sélection :

| Composant | Script | Liaisons |
|---|---:|---|
| racine | `-1893645737` `ShopPurchaseItemVM` | `DisplayPrice` → `PriceText.text` ; `IsHardCurrencyPurchase` → `HC.active`, `HCIcon.active`, `SCIcon.active` ; `IsSoftCurrencyPurchase` → `SC.active`, `SCIcon.active`, `HCIcon.active` ; `InsufficientType` → `ErrorTag.active`, `PurchaseButton.active`, `ErrorText.text`, `Shop_PurchaseItemDialog.FirstValue` ; `PurchaseMoreThanOne` → `Title_Loc_One.active`, `Title_Loc_Multiple.active` ; `Amount` → `Title_Loc_Multiple.Arg2` |
| racine | `-2102293368` `RewardItemVM` | `ItemIntKey` → `Title_Loc_One.Arg1`, `Title_Loc_Multiple.Arg1` |
| racine | `46744114` `SteamInventoryStateVM` | `HasPendingRequest` → `PurchaseButton.interactable` |
| racine | `1957982039` `FeatureToggleVM` | `ReleasesInOB` → `Shop_PurchaseItemDialog.SecondValue` |
| racine | `1436145482` `BindableBoolLogicOperator` | `OutputValue` → `PurchaseHCButton.active` |
| `SC` | `-508172582` `DigitalCurrencyVM` | `Count` → `SCText.text` |
| `HC` | `-508172582` `DigitalCurrencyVM` | `Count` → `HCText.text` |

Le `BindableBoolLogicOperator` combine `ReleasesInOB` avec la valeur booléenne
`FirstValue` de `ShopPurchaseItemVM` (**limite** : `CanPurchaseItem` est le
candidat cohérent) pour piloter le bouton HC. `InsufficientType` alimente aussi `FirstValue`, donc le
bouton et le message d'erreur partagent la même source.

`ShopPurchaseItemVM` référence un `RewardItemVM` par `_entitlementRewardVM`.
Ce `RewardItemVM` porte les clés des cinq aperçus de récompense `81` à `85` :

| Clé | Prefab |
|---:|---|
| `81` | `CosmeticItemRewardPreview.prefab` (`Uncapped.CosmeticItemVM`) |
| `82` | `UnitRewardPreview.prefab` (`Uncapped.UI.UnitVM`) |
| `83` | `LootboxRewardPreview.prefab` (`Uncapped.UI.LootboxPreviewVM`) |
| `84` | `BundleRewardPreview.prefab` (`Uncapped.UI.BundlePreviewVM`) |
| `85` | `CurrencyRewardPreview.prefab` (`Uncapped.UI.CurrencyPreviewVM`) |

### 3.3 `70` — `Shop_PurchaseBattlepassDialog` / `UIShopBPPurchaseVM`

Achat du battlepass complet. `UIShopBPPurchaseVM` a
`[RequireComponent(typeof(ShopPurchaseItemVM))]` : le même GameObject porte
les deux ViewModels, et le prefab contient bien les deux composants.

| Composant | Script | Liaisons |
|---|---:|---|
| racine | `35558851` `UIShopBPPurchaseVM` | `BattlePassId` → `SeasonText.Arg1` |
| racine | `-1893645737` `ShopPurchaseItemVM` | `DisplayPrice` → `PriceText.text` ; `IsHardCurrencyPurchase` → `HC.active` ; `IsSoftCurrencyPurchase` → `SC.active` ; `InsufficientType` → `PurchaseHCButton.active`, `ErrorTag.active`, `PurchaseButton.active`, `ErrorText.text` |
| racine | `-2102293368` `RewardItemVM` | `ItemIntKey` → `Title_Loc.text` |
| `SC` | `-508172582` `DigitalCurrencyVM` | `Count` → `SCText.text` |
| `HC` | `-508172582` `DigitalCurrencyVM` | `Count` → `HCText.text` |

Différences avec `39` : pas de `Amount`, pas de `PurchaseMoreThanOne`, pas de
`Title_Loc_One`/`Title_Loc_Multiple`, et un `BattlePassId` en plus. Le
`RewardItemVM` référence aussi `81` à `85` pour la liste des récompenses du
pass. `FinalizeBattlePassPurchase()` débloque les récompenses du pass acheté.

### 3.4 `36` et `109` — confirmation et traitement d'achat

`109` `Shop_PurchaseProcessingConfirmDialog` est l'écran d'attente du
traitement Steam. C'est le **seul** dialogue non modal de la sélection
(`IsModal: 0`) : il peut rester affiché pendant que la boutique est encore
là.

| Prefab | Composant | Liaison / champ |
|---|---|---|
| `109` | `PurchaseProcessingVM` `1089950253` | `Item` → `ItemName.text` ; `_minimumDisplayTime` ; `_rewardConfirmationKey: 36` |
| `36` | `ShopRewardConfirmationVM` `1447364896` | `IntKey` → `ItemName.text` ; `_itemsGrid` |

Le champ `_rewardConfirmationKey` vaut `36` dans
`Shop_PurchaseProcessingConfirmDialog.prefab`. C'est la preuve sérialisée que
`109` ouvre `36` à la fin du traitement. `ShopRewardConfirmationVM` construit
sa grille avec `InitializeNewRewardItem()` et des `RewardItemVM` ; `IntKey`
identifie l'objet acheté.

Chaîne de navigation (`109` → `36` **prouvée** par `_rewardConfirmationKey=36` ;
`39`/`70` → `109` **non sérialisé** = limite) :

```text
39 Shop_PurchaseItemDialog ──┐
70 Shop_PurchaseBattlepassDialog ──► 109 PurchaseProcessing ──► 36 RewardConfirmation
```

`ShopPurchaseItemVM` porte `_purchaseProcessingVM` et `FinalizePurchase()`,
mais le lien `39`/`70` → `109` n'est pas sérialisé : il est déduit du champ et
du flux Steam.

### 3.5 `35` — `Shop_OpenLootBoxDialog` / `UIShopOpenLootBoxVM`

| Source | Cible |
|---|---|
| `SeasonLootBoxCount` | `OpenLootBoxText.Arg1` |
| `LootBoxIntKey` | `OpenLootBoxText.Arg2` |

Le texte est un format localisé à deux arguments : nombre de coffres de la
saison et clé de l'objet. `UIShopOpenLootBoxVM.OpenOneLootBox()` et
`OpenAllLootBoxes()` déclenchent l'ouverture ; `OnCraftChestGenerator` et
`OnGenratorDuplicatesToCurrency` traitent les résultats Steam.

**Déclencheur prouvé** : `ShopLootBoxVM.OnClickOpenNormalLootBox()` et
`OnClickClaimLegendaryLootBox()` construisent un `ShopOpenLootBoxModel`. Ce
modèle n'a **qu'un seul consommateur** dans tout l'assembly :
`UIShopOpenLootBoxVM` (`ViewModel<ShopOpenLootBoxModel>`), donc l'id `35`.
Preuve : `ShopOpenLootBoxModel..ctor` et le `TypeInfo:ShopOpenLootBoxModel`
apparaissent uniquement dans ces deux méthodes (scan `_il2cpp_type_refs.py`).

### 3.6 `37` — `Shop_RewardSummaryDialog` / `UIShopRewardSummaryVM`

| Source | Cible |
|---|---|
| `HasSeasonItem` | `ProgressContainer.active` |
| `NumberOfOwnedSeasonItem` | `ProgressText.Arg1` |
| `TotalNumberOfSeasonItem` | `ProgressText.Arg2` |
| `SeasonItemProgress` | `Fill.fillAmount` |

Le modèle est `OpenChestItemCollectionModel` ; `UIShopRewardSummaryVM` crée
une liste de `ShopRewardSummaryItemVM` dans `_rewardSummaryContainer`. C'est
le récapitulatif d'ouverture de plusieurs coffres, avec la progression des
objets de saison.

**Déclencheur prouvé** : `UIShopOpenLootBoxVM.ShowChestOpenResultUI()` est la
seule méthode qui référence `TypeInfo:OpenChestItemCollectionModel`. Ce modèle
n'a qu'un consommateur, `UIShopRewardSummaryVM` (`ViewModel<
OpenChestItemCollectionModel>`), donc l'id `37`. L'ouverture réelle des coffres
(`OpenOneLootBox`/`OpenAllLootBoxes`) précède cet affichage.

### 3.7 `38` — `Shop_RewardUnlockDialog` / `UIShopRewardUnlockVM`

Trois composants, treize liaisons :

| Composant | Script | Liaisons |
|---|---:|---|
| racine | `2123637490` `UIShopRewardUnlockVM` | `TitleText` → `Title_Loc.text` ; `ShowSeasonProgress` → `ProgressContainer.active` ; `SeasonProgressCounter` → `ProgressText.text` ; `ShowPackageRemaining` → `PackagesRemainingText.active` ; `PackageRemainingText` → `PackagesRemainingText.text` ; `ShowEquipButton` → `EquipButton.active` ; `ShowContinueButton` → `CancelButton.active` ; `ShowSkipButton` → `SkipButton.active` |
| `CosmeticItem` | `-318385883` `CosmeticItemVM` | `Color` → `PreviewImage.color` ; `Sprite` → `PreviewImage.sprite` |
| `CosmeticItem` | `1112502233` `EntitlementVM` | `Rarity` → `RarityBorder.color` ; `HasItem` → `Locked.active` ; `Name` → `ItemName.text` |

C'est l'écran de déblocage d'un cosmétique après ouverture de coffre :
aperçu, rareté, bouton équiper, continuer ou passer. Le modèle
`UIShopRewardUnlockModel` porte les booléens `ShowEquipButton`,
`ShowContinueButton` et `ShowSkipButton` ; les méthodes
`OnEquipButtonClicked`, `OnContinueButtonClicked` et `OnSkipButtonClicked`
les consomment.

**Pas de déclencheur identifié** : `UIShopRewardUnlockModel` n'est construit
par aucune méthode de l'assembly (aucune référence hors de son propre fichier),
les signaux `UIShopRewardUnlockContinueSignal` / `UIShopRewardUnlockEquipSignal`
n'ont aucun abonné, et aucun `ShowUIObject` ne pointe l'id `38`. Le prefab est
catalogue mais **jamais ouvert** dans ce build. À traiter comme un écran
hérité, au même titre que `PlayMainScreen`.

### 3.8 `33` — `Shop_LootBoxInfoDialog` / `UILootBoxInfoVM`

Aucune liaison Bindy. La racine `UILootBoxInfoVM` ne sérialise que
`_lootBoxDropItemContainer`. Le contenu est généré par code :
`GenerateLootBoxDropItems()` et `ClearGrid()` créent des
`ShopProbabilityItemVM` (catégorie, chances commune/rare/épique/légendaire,
chance de catégorie). C'est une coquille statique + grille code-driven, pas un
prefab cassé.

**Déclencheur prouvé** : `ShopLootBoxVM.OnClickNormalLootBoxDropInfo()` et
`OnClickLegendaryLootBoxDropInfo()` construisent un `LootBoxInfoModel`. Ce
modèle n'a qu'un consommateur, `UILootBoxInfoVM` (`ViewModel<LootBoxInfoModel>`),
donc l'id `33`. Ce sont les boutons « info de drop » des coffres dans la
boutique (coffre normal et coffre légendaire).

## 4. Battlepass

### 4.1 `41` — `Battlepass_PurchaseLevelsDialog` / `UIBattlepassPurchaseLevelsVM`

| Source | Cible |
|---|---|
| `TotalPurchasePrice` | `PriceText.text` |
| `PurchaseLevelCount` | `LevelInput.text`, `Label_loc.Arg1` |
| `HasEnoughCurrency` | `ErrorTag.active`, `PurchaseButton.active`, `PurchaseHCButton.active` |
| `Count` (SC) | `SCText.text` |
| `Count` (HC) | `HCText.text` |

Le ViewModel expose `PurchaseLevelCount`, `TotalPurchasePrice`,
`HasEnoughCurrency`, et les méthodes `PurchaseOneLessLevel()`,
`PurchaseOneMoreLevel()`, `OnLevelCountInputSubmitted(string)`,
`FinalizePurchase()` et `CancelLevelPurchase()`. `_rewardItemContainer`
reçoit les `RewardItemVM` des niveaux achetés.

**Déclencheur prouvé** : `BattlepassMainScreenVM.OnPurchaseLevelClicked()`
appelle le `Take<T>` du pool (`IUIObjectPool`, slot d'interface) puis
`UIBattlepassPurchaseLevelsVM.PurchaseOneMoreLevel()` sur l'instance obtenue
(adresse `0x183C9A060`). Les locals de la méthode contiennent
`IUIObjectPool` et `UIBattlepassPurchaseLevelsVM`. Le bouton « acheter des
niveaux » du battlepass ouvre donc l'id `41` **par type**, sans `IntKey`
sérialisé.

### 4.2 `71` — `BattlePass_ItemConfirmationDialog` / `BattlePassItemConfirmationVM`

| Source | Cible |
|---|---|
| `LevelPurchased` | `PurchaseLevelCount.Arg1` |
| `IsSingleItem` | `EquipCosmetic.active`, `ViewCosmetics.active` |

Le modèle `InventoryItemCollectionModel` alimente `_rewardItemContainer` en
`RewardItemVM`. `IsSingleItem` bascule entre l'équipement direct d'un
cosmétique et l'ouverture de la vue cosmétiques. C'est la confirmation
attendue après l'achat de niveaux (`41`), pas après un achat d'objet
quelconque.

Piège : `BattlePass_ItemConfirmationDialog.prefab` contient un
`ShowUIObjectComponent` sur `EquipCosmetic` qui cible `71`, c'est-à-dire
**lui-même**. Ce n'est pas un prefab distinct ni une preuve d'ouverture
externe ; c'est un bouton d'équipement qui recharge la même confirmation avec
un autre modèle (**limite** : pas de prefab distinct).

### 4.3 `43` — `Battlepass_SeasonEndDialog` / `UIBattlepassSeasonEndVM`

Aucune liaison, classe vide. Le prefab est une coquille statique de fin de
saison. Les textes viennent des tables :

| Table | Clé |
|---|---|
| `Battlepass` | `SeasonHasEndedTitle` |
| `Battlepass` | `SeasonEndText` |
| `PlayerProfile` | `SeasonRatingFormat` |
| `Battlepass` | `SeasonEndLevelsLabel` |
| `Battlepass` | `SeasonEndValueText` |
| `PlayerProfile` | `TotalWins` |
| `PlayerProfile` | `HighestRank` |
| `PlayerProfile` | `HighestRankStatFormat` |
| `GlobalUI` | `Btn/Ok`, `Close`, `BackTooltip` |

Les valeurs `{0}` / `{1}` sont des arguments de format (saison, rating,
niveau, nombre de victoires, rang). Comme la classe est vide, ces arguments
sont fournis par le modèle ou par un `LocalizeStringEvent` extérieur, pas par
Bindy.

### 4.4 `44` — `Battlepass_SeasonWelcomeDialog` / `UIBattlepassSeasonWelcomeVM`

Aucune liaison, classe vide. Coquille statique d'accueil de saison :

| Table | Clé |
|---|---|
| `Battlepass` | `WelcomeTo` |
| `PlayMain` | `SeasonNumber` |
| `Battlepass` | `SeasonDialogDisclaimer` |
| `Battlepass` | `SeasonDialogPurchaseText` |
| `Battlepass` | `PurchaseBPText` |
| `GlobalUI` | `Close`, `BackTooltip` |

### 4.5 `45` — `Battlepass_SkipUnitTutorialDialog` / `UIBattlepassSkipUnitTutorialVM`

Aucune liaison, classe vide. Confirmation de saut du tutoriel de révélation
d'unité :

| Table | Clé |
|---|---|
| `Battlepass` | `SkipUnitRevealTitle` |
| `Battlepass` | `SkipUnitRevealText` |
| `Battlepass` | `RevealAllUnitsNow` |
| `GlobalUI` | `Cancel`, `BackTooltip` |

**Pas de déclencheur identifié** pour `43`, `44` et `45`. Les trois classes
partagent le même constructeur vide replié (`0x2273FE0`) et n'ont **aucune
méthode** ; leur nom n'apparaît que dans `UIPrefabTable.asset` (champ
`UIObjectType._typeName`), jamais dans un `ShowUIObject`, un `UILink` ou un
`ShowUIObjectComponent`. Aucune méthode du binaire ne les référence. Les noms
et les modèles (`SeasonRuntime`, `BattlePassRuntime`) suggèrent un enchaînement
`fin de saison → accueil → saut du tutoriel`, mais **cet enchaînement n'est pas
implémenté dans ce build** : ce sont des prefabs de catalogue non ouverts.

## 5. Post-partie

### 5.1 `74` — `PostGame_BattlepassRewardsScreen` / `BattlepassPostGameVM`

C'est le plus gros dialogue secondaire : 61 composants liés, 158 liaisons,
233 cibles, 24 scripts distincts. `BattlepassPostGameVM` hérite de
`ProgressionVM`, comme `BattlepassMainScreenVM` ; il réutilise donc la pile
d'aperçu de la fiche 14.

Champs racine sérialisés :

```text
_rewardsContainer, _rewardItemPagerVM, _pageButtonContainer,
_cosmeticItemPreviewVM, _unitPreviewVM, _currencyPreviewVM,
_bundlePreviewVM, _gameFeatureUnlockVM, _selectedItemChanged,
_levelProgressBar, _glitchAnimationPauseTime, _claimAnimationPauseTime
```

Blocs principaux :

| Bloc | Script | Rôle |
|---|---:|---|
| racine | `415048601` `BattlepassPostGameVM` | `PreviewItemEntitlementType` → `CosmeticItemPreview.active`, `UnitPreview.active`, `CurrencyPreview.active` ; `ShowBundleItemList` → `BundlePreview.active` ; progression XP ; animations de claim et de glitch |
| pagination | `-1721375001` `PagerVM` | `IsFirstPage` → `PrevPageButton.interactable` ; `IsLastPage` → `NextPageButton.interactable`, `TempRewardsGrid.active` ; `HasPages` → `PagingContainer.active` |
| watermark | `1230007570` `WatermarkVM` | 8 blocs de couleur + identifiants Steam (32/64, hex, obfusqués) |
| aperçu unité | `-518709747` `UnitPreviewVM`, `802719103` `UnitVM` | icône de bâtiment, nom, nom d'unité |
| stats d'unité | `1336253934` `UnitStatsVM`, `-1344532323` `UnitStatVM` (×10), `-2096388861` `TextMeshProVM` (×10) | 10 statistiques, modificateurs, textes tronqués |
| traits et compteurs | `757539775` `UnitTraitsVM`, `723679504` `UnitCountersVM` | types, description, contre/contré par |
| aperçu cosmétique | `-1684978658` `CosmeticItemPreviewVM`, `1112502233` `EntitlementVM` | catégorie, nom, rareté, vidéo, emote |
| aperçus de récompense | `-393401270` `CurrencyPreviewVM`, `1410434979` `BundlePreviewVM`, `-127999965` `CosmeticVideoPreviewVM`, `581111434` `EmoteDisplayVM` | monnaie, bundle, vidéo, emotes |
| tuile temporaire | `-516581233` `BattlepassFinalRewardVM` | `IsSelected` → `SelectedBorder.active` |
| progression | `1910142337` `ProgressBarVM` | `FromValue`/`ToValue` → `ProgressBar.fromValue/toValue` |
| monnaie | `-508172582` `DigitalCurrencyVM` (SC et HC) | `Count` → `SCText.text` / `HCText.text` |

Le prefab est parenté à `UIPostGameCanvas` : `_overrideCanvasLayer: 1` et
`_parent: {fileID: 80}` dans `RGameManagers.unity`. Il n'est donc pas dans le
canvas `Popup` générique. `UIPostGameController.BattlepassState` le pilote via
`_showBattlepassContent`.

Pour le détail des 10 `UnitStatVM`, des 6 `UnitView`, des 4 `EmoteDisplayVM`
et des 2 `VideoPreviewVM`, voir
[14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md), § 5.
La seule différence notable est la présence de
`Battlepass_TEMP_ProgressionTrackItem_Final`, qui porte
`BattlepassFinalRewardVM` et non `ProgressionRewardItemVM`.

### 5.2 `75` — `PostGame_LootBoxEarnedDialog` / `PostGameLevelUpNoticeVM`

| Source | Cible |
|---|---|
| `LevelUpText` | `DescriptionText.text` |
| `ItemName` | `ItemText.text` |

Le nom du prefab est trompeur : il ne contient **aucun** VM de loot box. La
racine est `PostGameLevelUpNoticeVM`, avec `LevelUpText`, `ItemName`,
`OnOk()` et `OnCancel()`. C'est une notification de niveau ou d'objet obtenu
en post-partie.

**Pas de déclencheur identifié** : `PostGameLevelUpNoticeModel` n'est construit
par aucune méthode, `BattlepassPostGameVM.OnProgressionLevelUp()` ne fait que
lancer l'animation de glitch, et `UIPostGameController` ne référence pas l'id
`75`. Le prefab est catalogue mais **jamais ouvert** dans ce build.

### 5.3 `105` — `Play_RewardGrantDialog` / `RewardGrantedDialogVM`

Aucune liaison. La racine ne sérialise que `_rewardDisplayList`, un
`RewardDisplayListVM` qui construit la liste par code. Textes statiques :

| Table | Clé |
|---|---|
| `PlayMain` | `Congratulations` |
| `PlayMain` | `PreviousRewardGrantText` |
| `GlobalUI` | `Btn/Ok`, `Close`, `BackTooltip` |

`RewardGrantedDialogVM.Continue()` ferme le dialogue.
`UIPostGameController.AdditionalRewardsState` l'ouvre via
`_showAdditionalRewardsGranted`, avec `_overrideCanvasLayer: 1` et
`_parent: {fileID: 80}` (`UIPostGameCanvas`). C'est le dialogue des
récompenses accordées après une partie, pas un écran de boutique.

## 6. Achat d'unité

### 6.1 `88` — `Shop_PurchaseUnitDetailsDialog` / `PurchaseUnitVM`

40 composants, 74 liaisons, 99 cibles, 15 scripts distincts. La racine
`PurchaseUnitVM` ne porte que trois références sérialisées :

```text
_unitPreviewVM, _scPurchaseVM, _hcPurchaseVM
```

Le prefab réutilise la pile d'aperçu d'unité de la fiche 14 (statistiques,
traits, compteurs, capacité) et ajoute les deux conteneurs d'achat SC/HC.

| Bloc | Script | Liaisons principales |
|---|---:|---|
| `UnitContainer` | `-518709747` `UnitPreviewVM` | `SlotName` → `BuildingText.text`, `Section_Building.active` ; `SlotSprite` → `BuildingIcon.sprite` |
| `UnitContainer` | `802719103` `UnitVM` | `UnitName` → `UnitName.text` ; `IsInRotation` → `FreeRotationContainer.active` ; `UnitSprite` → `UnitIcon.sprite` ; `UnitFaction` → `FactionLogo.sprite` |
| `UnitContainer` | `-941901862` `EntitlementUnlockSourceVM` | `UnlockSource` → `UnlockErrorContainer.SecondValue`, `PurchaseSCContainer.active`, `LockedSourceText.text` ; `IsUnlocked` → `UnlockErrorContainer.FirstValue` |
| `OverviewContent`, `DetailedStatsContainer` | `-1409974244` `BoolVM` | `Value` → `UnitDetailedStatsPanel.active`, `ToggleDetailedStatsButton.IsSelected` |
| `UnitDetailedStatsPanel` | `1336253934` `UnitStatsVM` | `HasModifiers` → `AttackModifierTitle.active` ; `UnitType` → `ToggleDetailedStatsButton.interactable` |
| `UnitStatItem_*` ×10 | `-1344532323` `UnitStatVM` | `StatValue` → `StatValue.text`, `UnitStatItem_*.active` |
| `StatName` ×10 | `-2096388861` `TextMeshProVM` | `Text` → `Text (TMP) Localized.text` ; `IsTextTruncated` → `EnableHover` |
| `ToggleDetailedStatsButton` | `-1980566878` `BoundButtonHotkeyVM` | `HotkeyText` → `Label_Loc.Arg1` |
| `UnitTraitList` | `757539775` `UnitTraitsVM` | types, description, tags anti-air/gros/petit/splash |
| `Section_Ability` | `-842201044` `AbilityVM` | `Icon`, `Name`, `Description`, `HasAbility` |
| `CountersContent` | `723679504` `UnitCountersVM` | `Filter`, `CountersCount`, `CounteredByCount`, `ShouldAutoExpand*` |
| `PurchaseSCContainer` | `-1893645737` `ShopPurchaseItemVM` | `IsItemOwned` → `OwnedContainer.active`, `UnitPriceContainer.active` ; `ShowCurrencyInsufficiency` → `ErrorTagSC.active` ; `DisplayPrice` → `PriceText.text` ; `CanPurchaseItem` → `FirstValue` |
| `PurchaseSCContainer` | `46744114` `SteamInventoryStateVM` | `HasPendingRequest` → `SecondValue` |
| `PurchaseSCContainer` | `1436145482` `BindableBoolLogicOperator` | `OutputValue` → `PurchaseSCButton.interactable` |
| `PurchaseHCContainer` | `-1893645737` `ShopPurchaseItemVM` | `IsItemOwned` → `OwnedContainer.active` ; `DisplayPrice` → `PriceText.text` ; `CanPurchaseItem` → `UnitPriceContainer.active`, `FirstValue` |
| `PurchaseHCContainer` | `46744114` `SteamInventoryStateVM` | `HasPendingRequest` → `SecondValue` |
| `PurchaseHCContainer` | `1436145482` `BindableBoolLogicOperator` | `OutputValue` → `PurchaseHCButton.interactable` |

Le lien d'ouverture est **prouvé** : `UnitCounterItem.prefab` porte un
`ShowUIObjectComponent` (`_showPurchaseUnitVM`) qui cible `88`.
`PurchaseUnitVM.FinalizePurchase()` finalise l'achat ; `ManageLifecycleInEditor`
vaut `1` pour ce prefab, particularité à conserver si on le prévisualise dans
l'éditeur.

## 7. Dialogues communs

### 7.1 `89` — `Common_SimpleDialog` / `SimpleDialogVM`

| Source | Cible |
|---|---|
| `Button1Enabled` | `OkButton.active` |
| `Button2Enabled` | `CancelButton.active` |
| `Button3Enabled` | `QuitGameButton.active` |

La racine sérialise `_title`, `_body`, `_button1`, `_button2`, `_button3`
(cinq `LocalizeStringEvent`) et les trois booléens `Button1Enabled` à
`Button3Enabled`. Les textes ne passent pas par Bindy : le modèle
`SimpleDialogModel` les injecte dans les `LocalizeStringEvent`, puis Bindy
active ou masque les boutons. `OnButton1Click()`, `OnButton2Click()` et
`OnButton3Click()` remontent l'action.

Ouverture prouvée : `RGameManagers.unity`, composant `UIPopupController`
(`-249147439`) sur `UIPopupCanvas`, champ `_simpleDialog` → `89`, canvas
`Popup` (`0`).

### 7.2 `107` — `Common_SpinnerDialog` / `SpinnerDialogVM`

| Source | Cible |
|---|---|
| `Text` (`WaitType`) | `Title_Loc.StringReference` |

Le texte est une énumération `WaitType`, pas une chaîne libre : la cible est
un `LocalizeStringEvent`. Ouverture prouvée par `UIPopupController`
(`_spinnerDialog` → `107`, canvas `Popup`).

### 7.3 `109` — `Shop_PurchaseProcessingConfirmDialog` / `PurchaseProcessingVM`

Voir § 3.4. C'est le seul dialogue `IsModal: 0` de la sélection. Il affiche
`Item` → `ItemName.text`, attend `_minimumDisplayTime`, puis ouvre `36` via
`_rewardConfirmationKey`.

### 7.4 `143` — `Menu_DailyRewards_Dialog` / `DailyRewardDialogVM`

| Source | Cible |
|---|---|
| `HasNextReward` | `NextRewardAvailableContainer.active` |
| `NextRewardCountdown` | `NextAvailableText.Arg1` |

La racine sérialise `_rewardsContainer` ; les récompenses sont des
`DailyRewardItemVM` créés par code. Le prefab contient aussi un composant
`1567900604` avec `StreamId`, `Callback`, `OnSignal` (écouteur de signal) et
`Vignette` avec un `Animator`. `DailyRewardDialogVM` a une coroutine
`ProcessTimeUpdate` pour le compte à rebours.

Ouverture prouvée : `MainMenu.prefab`, `UIMainMenuEntryPopupFlow`
(`1011773157`), champ `_showDailyLoginReward` → `143`, canvas `Popup`.
La méthode `CheckNewDailyLoginRewardFlow()` est le déclencheur fonctionnel.

### 7.5 `145` — `Menu_ReturningPlayerDialog` / `CBTReturningPlayerDialogVM`

Aucune liaison ; la classe `CBTReturningPlayerDialogVM` est vide. Le prefab
est entièrement statique :

| Table | Clé |
|---|---|
| `Menu` | `ClosedBeta_ReturningPlayerTitle` |
| `Menu` | `ClosedBeta_ReturningPlayerText` |
| `GlobalUI` | `Btn/Ok`, `Continue`, `BackTooltip` |

Ouverture prouvée : `MainMenu.prefab`, `UIMainMenuEntryPopupFlow`, champ
`_showReturningPlayerDialog` → `145`, canvas `Popup`.
`CheckReturningBetaPlayerFlow()` est le déclencheur fonctionnel.

## 8. Déclencheurs, canvas et pooling

### 8.1 Liens d'ouverture prouvés

| Cible | Ouvreur | Champ / composant | Canvas |
|---:|---|---|---|
| `31` | `BattlepassMainScreen` | `ShowUIObjectComponent._showUIObject` sur `HCButton`, `PurchaseHCButton` | `Popup` (0) ; `Dialog` (2) pour `PurchaseHCButton` |
| `31` | `Battlepass_PurchaseLevelsDialog` | `_showUIObject` sur `PurchaseHCButton` | `Popup` |
| `31` | `CollectionUnitInfoScreen` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `GameCurrencyContainer` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `HCContainer` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `MainMenu` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `PostGame_BattlepassRewardsScreen` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `PostGame_QuestProgressScreen` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `SelectCosmeticScreen` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `SelectDeckUnitScreen` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `ShopItemPreviewScreen` | `_showUIObject` sur `HCButton`, `PurchaseButton` | `Popup` |
| `31` | `ShopMainScreen` | `_showUIObject` sur `HCButton` | `Popup` |
| `31` | `Shop_PurchaseBattlepassDialog` | `_showUIObject` sur `PurchaseHCButton` | `Popup` |
| `31` | `Shop_PurchaseItemDialog` | `_showUIObject` sur `PurchaseHCButton` | `Popup` |
| `39` | `ShopItemPreviewScreen` | `_purchaseDialogLinkPrefab` (champ `IntKey`, pas `ShowUIObjectComponent`) | `Popup` |
| `39` | `SelectCosmeticScreen` | `_showUIObject` sur `PurchaseHCButton`, `PurchaseSCButton` | `Popup` |
| `39` | `Shop_PurchaseAllUnitsDialog` | `_showUIObject` sur `PurchaseHCButton`, `PurchaseSCButton` | `Popup` |
| `70` | `BattlepassMainScreen` | `_showUIObject` sur `PurchaseButton` | `Dialog` (2) |
| `71` | `Battlepass_PurchaseLevelsDialog` | `_showUIObject` sur `PurchaseButton` | `Popup` |
| `71` | `BattlePass_ItemConfirmationDialog` | `_showUIObject` sur `EquipCosmetic` (auto-référence) | `Popup` |
| `88` | `UnitCounterItem` | `UnitCounterItemVM._showPurchaseUnitVM` | `Popup` |
| `89` | `RGameManagers.unity` | `UIPopupController._simpleDialog` | `Popup` |
| `107` | `RGameManagers.unity` | `UIPopupController._spinnerDialog` | `Popup` |
| `74` | `RGameManagers.unity` | `UIPostGameController._showBattlepassContent` | parent `UIPostGameCanvas` (`_overrideCanvasLayer: 1`, `_parent: 80`) |
| `105` | `RGameManagers.unity` | `UIPostGameController._showAdditionalRewardsGranted` | parent `UIPostGameCanvas` (`_overrideCanvasLayer: 1`, `_parent: 80`) |
| `143` | `MainMenu` | `UIMainMenuEntryPopupFlow._showDailyLoginReward` | `Popup` |
| `145` | `MainMenu` | `UIMainMenuEntryPopupFlow._showReturningPlayerDialog` | `Popup` |
| `33` | `ShopLootBoxVM` | `OnClickNormalLootBoxDropInfo()` / `OnClickLegendaryLootBoxDropInfo()` → `LootBoxInfoModel` | `Popup` |
| `35` | `ShopLootBoxVM` | `OnClickOpenNormalLootBox()` / `OnClickClaimLegendaryLootBox()` → `ShopOpenLootBoxModel` | `Popup` |
| `37` | `UIShopOpenLootBoxVM` | `ShowChestOpenResultUI()` → `OpenChestItemCollectionModel` | `Popup` |
| `41` | `BattlepassMainScreenVM` | `OnPurchaseLevelClicked()` → `Take<UIBattlepassPurchaseLevelsVM>()` puis `PurchaseOneMoreLevel()` | `Popup` |

`36` n'est pas un lien d'ouverture mais une **clé de suite** :
`PurchaseProcessingVM._rewardConfirmationKey: 36` dans
`Shop_PurchaseProcessingConfirmDialog.prefab`.

Les 16 liens vers `31` expliquent pourquoi ce dialogue est le plus
« générique » de la famille : tous les boutons HC de l'interface passent par
lui, y compris dans les écrans de collection et de post-partie.

### 8.2 Dialogues sans déclencheur dans ce build

| Cible | Constat | Preuve |
|---:|---|---|
| `38` | jamais ouvert | `UIShopRewardUnlockModel` n'est construit par aucune méthode ; signaux `Continue`/`Equip` sans abonné ; aucun `ShowUIObject` vers l'id `38` |
| `43` | jamais ouvert | `UIBattlepassSeasonEndVM` n'a aucune méthode ; type référencé seulement par `UIPrefabTable.asset` |
| `44` | jamais ouvert | `UIBattlepassSeasonWelcomeVM` n'a aucune méthode ; type référencé seulement par `UIPrefabTable.asset` |
| `45` | jamais ouvert | `UIBattlepassSkipUnitTutorialVM` n'a aucune méthode ; type référencé seulement par `UIPrefabTable.asset` |
| `75` | jamais ouvert | `PostGameLevelUpNoticeModel` n'est construit par aucune méthode ; `BattlepassPostGameVM.OnProgressionLevelUp()` ne fait que lancer l'animation de glitch |

Ces cinq prefabs sont **catalogueés mais non utilisés** dans ce build : ni
`ShowUIObjectComponent`, ni champ `IntKey<UIPrefabType>`, ni `UILink.PrefabKey`,
ni méthode de code ne les atteint. Ce n'est pas un oubli de recherche : les
GUID d'export des cinq prefabs n'apparaissent dans aucun `.prefab`, `.unity`
ou `.asset` hors `UIPrefabTable.asset`, et les noms de leurs ViewModels
n'apparaissent nulle part dans le binaire hors constructeurs.

> Ne pas les confondre avec les dialogues **prouvés mais non sérialisés**
> (`33`, `35`, `37`, `41`) : ceux-là sont ouverts par **type de ViewModel**
> (voir §8.5), pas par `id`.

### 8.3 Canvas et parenté

| Groupe | Canvas / parent | Preuves |
|---|---|---|
| majorité des dialogues | `Popup` (`CanvasType 0`) | liens `ShowUIObject` à `_canvasLayer: 0` |
| `70` depuis `BattlepassMainScreen.PurchaseButton` | `Dialog` (`2`) | `_canvasLayer: 2` |
| `31` depuis `BattlepassMainScreen.PurchaseHCButton` | `Dialog` (`2`) | `_canvasLayer: 2` |
| `74`, `105` | `UIPostGameCanvas` | `_overrideCanvasLayer: 1`, `_parent: {fileID: 80}` dans `RGameManagers.unity` |
| `89`, `107` | `UIPopupCanvas` | `UIPopupController` sur `UIPopupCanvas` |
| `143`, `145` | `Popup` | `MainMenu` `_show*` à `_canvasLayer: 0` |

Le canvas `Dialog` est au-dessus du `Popup` : acheter des niveaux ou des HC
depuis le battlepass empile donc le dialogue au-dessus de l'écran. Les autres
dialogues restent dans `Popup`, ce qui explique qu'ils puissent apparaître
au-dessus de n'importe quel écran.

### 8.4 Modalité et pooling

| id | `IsModal` | `DefaultCapacity` | `MaxSize` | `PrewarmAmount` | `ManageLifecycleInEditor` |
|---:|---:|---:|---:|---:|---:|
| les 20 autres dialogues | 1 | 1 | 1 | 0 | 0 |
| `88` | 1 | 1 | 1 | 0 | **1** |
| `109` | **0** | 1 | 1 | 0 | 0 |

`TakeByType` vaut `1` pour les 22. Le pool modal ne garde qu'une instance
active : une deuxième modale remplace ou masque la première. `109` échappe à
cette règle, ce qui est cohérent avec son rôle d'écran d'attente non bloquant
pendant que la boutique reste visible.

### 8.5 Mécanisme `Take<T>()` : pourquoi il n'y a pas d'`IntKey`

Les dialogues `33`, `35`, `37`, `41` n'ont **aucun** lien sérialisé parce que
le code les ouvre **par type de ViewModel**, pas par `id` :

```text
_pool.Take<UIBattlepassPurchaseLevelsVM>(canvas)
  → IUIObjectPool.Take<T>(CanvasType)
  → UIPoolManager.GetPool(Type)
  → _uiPrefabTypeCache[typeof(T)]        // Dictionary<Type, IntKey<UIPrefabType>>
  → TakeByKey(key, parent)
```

`_uiPrefabTypeCache` est construit à `UIPoolManager.Init` en parcourant les 131
entrées de `UIPrefabTable` et en indexant `UIPrefabType.UIObjectType` (champ
`_typeName`, par exemple `Uncapped.UI.UIBattlepassPurchaseLevelsVM`).

Conditions pour que cela fonctionne :

1. l'entrée doit avoir `TakeByType = 1` ;
2. le type doit être **unique** dans la table.

Sur les 131 entrées, 93 types sont uniques ; 13 types sont partagés :

| Occurrences | Type |
|---:|---|
| 15 | `UIMenuTutorialText` |
| 6 | `QuestItemVM` |
| 5 | `SelectCosmeticItemVM` |
| 3 | `ModalConfirmVM`, `CosmeticItemVM`, `UnitVM`, `CurrencyPreviewVM`, `LobbyMemberVM` |
| 2 | `SelectArmyColorPreviewUnitVM`, `RewardItemVM`, `ProgressionRewardItemVM`, `UIIntelligenceBar`, `UnitAttackModifierVM` |

Les neuf cibles de ce document (`33`, `35`, `37`, `38`, `41`, `43`, `44`, `45`,
`75`) ont chacune un type **unique** et `TakeByType = 1` : `Take<T>()` les
résout sans ambiguïté. C'est la raison pour laquelle un scan des `_prefabKey`
ne trouve rien — et pourquoi il ne faut pas conclure que le dialogue est
inutilisé.

**Conséquence pour une reconstruction** : si on remplace les `Take<T>()` par
des `id` explicites, il faut conserver la correspondance type → id dans un
catalogue unique, sinon deux écrans partageant un type (par exemple
`SelectCosmeticItemVM`) deviennent indiscernables.

## 9. Coquilles sans bindings et contenu statique

Six dialogues n'ont **aucun** composant avec `_bindings` : `33`, `43`, `44`,
`45`, `105` et `145`. Ce n'est pas une erreur d'export : leurs classes sont
vides ou leur contenu est généré par code.

| id | Classe | Pourquoi aucun binding | Contenu |
|---:|---|---|---|
| `33` | `UILootBoxInfoVM` | grille générée par `GenerateLootBoxDropItems()` | `ShopProbabilityItemVM` (chances par rareté) |
| `43` | `UIBattlepassSeasonEndVM` | classe vide | textes statiques de fin de saison |
| `44` | `UIBattlepassSeasonWelcomeVM` | classe vide | textes statiques d'accueil |
| `45` | `UIBattlepassSkipUnitTutorialVM` | classe vide | textes statiques de saut de tutoriel |
| `105` | `RewardGrantedDialogVM` | liste générée par `RewardDisplayListVM` | récompenses post-partie |
| `145` | `CBTReturningPlayerDialogVM` | classe vide | textes statiques de retour de joueur |

Deux autres prefabs ont des bindings **uniquement sur les enfants** :
`31` (racine `HCPurchaseVM` vide, cinq `HardCurrencyPurchaseVM` liés) et
`88` (racine `PurchaseUnitVM` vide, blocs d'aperçu et d'achat liés). Ne pas
conclure qu'ils sont vides en lisant seulement la racine.

### 9.1 Tables de localisation utilisées

| Table | GUID `m_TableCollectionNameGuidString` | Dialogues |
|---|---|---|
| `Shop` | `77a0ecebf57127a4397ccdae648ca44b` | `31`, `33`, `35`, `36`, `37`, `38`, `39`, `41`, `70`, `71`, `74`, `75`, `88`, `109` |
| `Battlepass` | `99752922669771848b64bea452f3b88b` | `41`, `43`, `44`, `45`, `71`, `74` |
| `PlayMain` | `89e2cfd06f0cde546a2f89f1d6805b9e` | `36`, `44`, `70`, `71`, `74`, `75`, `88`, `105` |
| `EditDeck` | `5444a92bcd14be8449d73651b0d0c062` | `38`, `71`, `74`, `88` |
| `Menu` | `2a079b5146be0484b86461d0e32359b2` | `74`, `143`, `145` |
| `PlayerProfile` | `968d2a164613fa04daff4c9966d982db` | `43` |
| `Cosmetics` | `e490dda79107db64cae5a9d33ae453e7` | `88` |
| `TraitsLocalization` | `c5af98792ed95ca499f072973e88a0be` | `88` |
| `Watermark_DoNotLocalize` | `15c6ce217212ea14dbfb4811c2a3265e` | `74` |
| `GlobalUI` | `84a17138107aeb3438fad84d922c9c1c` | les 22 (boutons communs `Btn/Ok`, `Cancel`, `Close`, `Continue`, `BackTooltip`) |

Un même prefab peut puiser dans plusieurs tables : `75` utilise `PlayMain`
(`Congratulations`, `LootBoxRewardDialogText`), `Shop` (`EncryptedPackage`,
`BtnOpen`) et `GlobalUI`. `88` en utilise six, `74` en utilise huit.

Les clés sont dans `m_TableEntryReference.m_KeyId` : les prefabs ne stockent
pas la clé lisible, seulement l'ID numérique. Pour retrouver `SeasonEndText`
ou `EncryptedPackage`, il faut passer par le `Shared Data` de la collection
(voir [07_donnees_et_localisation.md](07_donnees_et_localisation.md) § 5.5).

## 10. Correspondance script → classe

### 10.1 Classes racines

| Script | Classe | Champs sérialisés utiles | Rôle |
|---:|---|---|---|
| `-1601797828` | `HCPurchaseVM` | `_purchaseVMs` | packs de monnaie dure |
| `159289548` | `UILootBoxInfoVM` | `_lootBoxDropItemContainer` | info loot box |
| `847178728` | `UIShopOpenLootBoxVM` | — | ouverture de coffres |
| `1447364896` | `ShopRewardConfirmationVM` | `_itemsGrid` | confirmation de récompense |
| `-1073441808` | `UIShopRewardSummaryVM` | `_rewardSummaryContainer` | récapitulatif de coffres |
| `2123637490` | `UIShopRewardUnlockVM` | `_cosmeticItemVM` | déblocage cosmétique |
| `-1893645737` | `ShopPurchaseItemVM` | `_entitlementRewardVM` | achat d'objet |
| `1112506397` | `UIBattlepassPurchaseLevelsVM` | `_rewardItemContainer` | achat de niveaux |
| `-927622054` | `UIBattlepassSeasonEndVM` | — | fin de saison |
| `-1671075633` | `UIBattlepassSeasonWelcomeVM` | — | accueil de saison |
| `954285027` | `UIBattlepassSkipUnitTutorialVM` | — | saut de tutoriel |
| `35558851` | `UIShopBPPurchaseVM` | `_rewardItemContainer` | achat du battlepass |
| `-180546507` | `BattlePassItemConfirmationVM` | `_rewardItemContainer` | confirmation d'items de pass |
| `415048601` | `BattlepassPostGameVM` | `_rewardsContainer`, `_rewardItemPagerVM`, `_cosmeticItemPreviewVM`, `_unitPreviewVM`, `_currencyPreviewVM`, `_bundlePreviewVM` | récompenses post-partie |
| `1332166026` | `PostGameLevelUpNoticeVM` | — | avis de niveau |
| `1623131125` | `PurchaseUnitVM` | `_unitPreviewVM`, `_scPurchaseVM`, `_hcPurchaseVM` | achat d'unité |
| `-1923228025` | `SimpleDialogVM` | `_title`, `_body`, `_button1..3` | dialogue simple |
| `96403237` | `RewardGrantedDialogVM` | `_rewardDisplayList` | récompenses accordées |
| `875050371` | `SpinnerDialogVM` | — | spinner |
| `1089950253` | `PurchaseProcessingVM` | `_rewardConfirmationKey`, `_minimumDisplayTime` | traitement d'achat |
| `2083369203` | `DailyRewardDialogVM` | `_rewardsContainer` | récompenses quotidiennes |
| `696889745` | `CBTReturningPlayerDialogVM` | — | retour de joueur |

### 10.2 Scripts enfants

Les scripts partagés avec la fiche 14 (`UnitVM`, `UnitStatVM`,
`TextMeshProVM`, `CosmeticItemPreviewVM`, `PagerVM`, `WatermarkVM`, etc.) sont
documentés dans
[14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) § 6.
Les scripts spécifiques aux dialogues sont :

| Script | Classe | Utilisé par | Rôle |
|---:|---|---|---|
| `1717395440` | `HardCurrencyPurchaseVM` | `31` | prix et quantité d'un pack HC |
| `-2102293368` | `RewardItemVM` | `39`, `70` | aperçu de récompense, clés `81`–`85` |
| `46744114` | `SteamInventoryStateVM` | `39`, `70`, `88` | requête Steam en cours |
| `-941901862` | `EntitlementUnlockSourceVM` | `88` | source de déblocage d'unité |
| `-508172582` | `DigitalCurrencyVM` | `31`, `39`, `41`, `70`, `74`, `88` | solde SC/HC |
| `1957982039` | `FeatureToggleVM` | `39`, `74` | `ReleasesInOB` |
| `1436145482` | `BindableBoolLogicOperator` | `39`, `88` | combinaison de booléens |
| `-518163228` | `Doozy.UIManager.UIContainer` | les 22 | conteneur Doozy, pas un VM de jeu (prouvé : champs `OnStartBehaviour`, `OnShowCallback`, `AutoSelectTarget` de `UIContainer`) |
| `1301386320`, `2055770883` | composants UI communs | plusieurs | plumbing de canvas/raycast, sans bindings |

Le script `-518163228` est présent sur presque tous les prefabs avec les
champs `OnStartBehaviour`, `OnShowCallback`, `AutoSelectTarget`, etc. Ses
champs correspondent à `Doozy.UIManager.UIContainer` dans `DiffableCs`. Ce
n'est pas la classe du dialogue : la classe du dialogue est le composant
suivant, avec un `fileID` négatif ou positif distinct.

## 11. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| chercher les prefabs au chemin `Assets/RGame/...` | `introuvable` alors que le prefab existe | les fichiers 2026 sont aplatis à la racine ; utiliser le basename + `rglob` |
| conclure qu'un dialogue est vide en lisant la racine | `_bindings: []` sur `31`, `88` | les liaisons sont sur les enfants (`HardCurrencyPurchaseVM`, conteneurs d'achat) |
| confondre `HCPurchaseVM` et `ShopPurchaseItemVM` | les deux achètent quelque chose | `31` achète des packs HC ; `39` achète un objet |
| confondre `39` et `70` | mêmes propriétés `DisplayPrice`, `InsufficientType` | `70` ajoute `BattlePassId` et `UIShopBPPurchaseVM` ; `39` a `Amount` et `PurchaseMoreThanOne` |
| croire que `36` s'ouvre directement depuis la boutique | aucun bouton ne pointe vers `36` | c'est `109._rewardConfirmationKey` qui l'ouvre après le traitement |
| croire que `75` est un dialogue de loot box | le prefab s'appelle `PostGame_LootBoxEarnedDialog` | la racine est `PostGameLevelUpNoticeVM` ; aucun VM de loot box |
| compter le lien `EquipCosmetic` → `71` comme une ouverture externe | `71` semble s'ouvrir lui-même | c'est une auto-référence dans `BattlePass_ItemConfirmationDialog` |
| attribuer `_purchaseVMs` à `HardCurrencyPurchaseVM` | mauvais mapping de classe | `_purchaseVMs` est sur `HCPurchaseVM` ; les enfants `HCn` ne sérialisent que `_bindings` |
| prendre `-518163228` pour la classe du dialogue | le premier composant est un `UIContainer` Doozy | lire le composant qui porte `_bindings` et les champs du VM |
| croire que `43`/`44`/`45`/`145` sont cassés | aucun binding | classes vides, textes statiques de localisation |
| confondre `BattlepassFinalRewardVM` et `ProgressionRewardItemVM` | les deux exposent `IsSelected` | `-516581233` sérialise `_battlepassVM` seul ; c'est `BattlepassFinalRewardVM` |
| prendre `_dialog_script_map*.json/txt` pour une preuve | candidats faux (`-180546507` proposé comme `UIShopBPPurchaseVM`) | les noms racines viennent du champ `type` de `_uiprefab_table.json` ; la carte n'est qu'une heuristique de recouvrement de champs |
| conclure qu'un dialogue est inutilisé parce qu'aucun `_prefabKey` ne le référence | `33`, `35`, `37`, `41` n'ont aucun lien sérialisé | ils sont ouverts par `Take<ViewModelType>()` ; chercher le modèle unique et le type, pas l'`id` |
| conclure qu'un dialogue est utilisé parce qu'il est dans `UIPrefabTable` | `38`, `43`, `44`, `45`, `75` sont catalogués | vérifier qu'une méthode construit le modèle ou prend le type ; sinon c'est un asset hérité |

### 11.1 Ce qui n'a pas fonctionné

- **Recherche des liens manquants par `UILink.PrefabKey`** : aucun prefab ne
  sérialise ce champ pour les 22 dialogues. Les seuls liens trouvés sont des
  `ShowUIObjectComponent._showUIObject` ou des champs `IntKey` nommés
  explicitement (`_purchaseDialogLinkPrefab`, `_rewardConfirmationKey`,
  `_showPurchaseUnitVM`, `_showDailyLoginReward`,
  `_showReturningPlayerDialog`).
- **Recherche par `_prefabKey` seule** : elle rate les quatre dialogues ouverts
  par `Take<T>()` (`33`, `35`, `37`, `41`). Il faut croiser avec le **modèle**
  (`ViewModel<TModel>`) et scanner les références `TypeInfo` dans
  `GameAssembly.dll` (`_il2cpp_type_refs.py`).
- **Recherche par GUID de prefab hors `UIPrefabTable.asset`** : les 22 GUID
  n'apparaissent que dans `UIPrefabTable.asset`. Un scan de tous les
  `.prefab`, `.unity` et `.asset` ne trouve aucune autre référence.
- **Recherche d'un `PrefabType` de conteneur** : les composants
  `UIElementContainer<T>` ne sérialisent pas `PrefabType` pour ces dialogues.
- **`psycopg`/scan de 95 555 `MonoBehaviour`** : inutile ici ; l'export YAML
  contient déjà les `_prefabKey`, et les quatre liens code-only se prouvent par
  type, pas par UnityPy.
- **Premier `_dump_dialog_bindings.py`** : il cherchait
  `Assets/RGame/Content/UI/Prefabs/Menu/...`, chemin absent de l'export
  aplati. Corrigé par basename + `rglob`.
- **`_dialog_script_map_hc.json`** : généré avec une regex de champs trop
  large ; les candidats étaient faux. Le fichier est conservé comme trace mais
  ne doit pas servir de preuve.

## 12. Vérifications

| Vérification | Résultat |
|---|---|
| prefabs analysés | 22 |
| prefabs retrouvés dans l'export | 22 / 22 |
| composants avec bindings | 134 |
| liaisons | 299 |
| cibles | 415 |
| scripts distincts avec bindings | 42 |
| taille du dump | 154 634 o |
| `74` : composants / liaisons / cibles | 61 / 158 / 233 |
| `88` : composants / liaisons / cibles | 40 / 74 / 99 |
| `31` : composants / liaisons / cibles | 6 / 11 / 11 |
| `39` : composants / liaisons / cibles | 7 / 12 / 21 |
| `70` : composants / liaisons / cibles | 5 / 8 / 11 |
| `38` : composants / liaisons / cibles | 3 / 13 / 13 |
| dialogues non modaux | 1 (`109`) |
| dialogues avec `ManageLifecycleInEditor: 1` | 1 (`88`) |
| liens `ShowUIObjectComponent` vers `31` | 16 |
| liens vers `39` | 5 (1 champ + 4 `ShowUIObject`) |
| liens vers `71` | 2 (dont 1 auto-référence) |
| liens vers `88` | 1 |
| déclencheurs prouvés par modèle unique | 4 (`33`, `35`, `37`, `41`) |
| déclencheurs prouvés par type pris au pool | 1 (`41`, `Take<UIBattlepassPurchaseLevelsVM>`) |
| dialogues catalogués mais non ouverts | 5 (`38`, `43`, `44`, `45`, `75`) |
| types uniques dans `UIPrefabTable` | 93 types pour 131 entrées |
| liens prouvés vers `89`, `107`, `74`, `105`, `143`, `145` | 1 chacun |
| dialogues sans aucun lien sérialisé | 9 (`33`, `35`, `37`, `38`, `41`, `43`, `44`, `45`, `75`) |

Commandes :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json; d=json.load(open('_bind_dialogs_full.json',encoding='utf-8')); print(d['totals'])"
python -u -c "import json; d=json.load(open('_bind_dialogs_full.json',encoding='utf-8')); [print(p['id'], p['components'], p['bindings'], p['targets']) for p in d['prefabs']]"
```

Attendu : `{'prefabs': 22, 'found': 22, 'components': 134, 'bindings': 299, 'targets': 415}`,
puis les 22 lignes du tableau § 1.

## 13. Références

- [14_ecrans_deck_shop_battlepass.md](14_ecrans_deck_shop_battlepass.md) —
  écrans principaux, pile d'aperçu d'unité et de cosmétique.
- [06_viewmodels_bindy.md](06_viewmodels_bindy.md) — modèle Bindy.
- [04_canvas_et_prefabs.md](04_canvas_et_prefabs.md) — canvas, `CanvasType`,
  `UIPrefabTable`.
- [05_runtime.md](05_runtime.md) — pooling modal et `ShowUIObject.Show`.
- [07_donnees_et_localisation.md](07_donnees_et_localisation.md) — tables,
  GUID et audit de localisation.
- [10_outils.md](10_outils.md) — `_dump_dialog_bindings.py`,
  `_map_dialog_scripts.py`, dumps.
- [11_etat_et_verifications.md](11_etat_et_verifications.md) — preuves et
  questions ouvertes.
- `serveur/analysis/_bind_dialogs_full.json` — dump des 22 dialogues.
- `serveur/analysis/_dialogs_bindings_compact.txt` — toutes les liaisons,
  format compact (571 lignes).
- `serveur/analysis/_dialogs_roots.txt` — composants racine et champs
  sérialisés.
- `serveur/analysis/_dialog_script_map.json` — candidats de classes par
  recouvrement de champs.
- `E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\UI\` — classes des
  ViewModels.
