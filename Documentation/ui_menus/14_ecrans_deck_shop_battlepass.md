# 14 — Écrans deck, boutique et battlepass

Dernière mise à jour : 30/10/2026.

Statut : **complet** pour les liaisons Bindy des trois écrans principaux
(`EditDeckScreen`, `ShopMainScreen`, `BattlepassMainScreen`) : composants,
propriétés, cibles, comptages et classes vérifiés dans l'export 2026. Les
dialogues secondaires (achat, ouverture de loot box, saisons, post-partie)
sont traités dans [15_dialogues_secondaires.md](15_dialogues_secondaires.md).

> **Deck d'unité** : cette fiche couvre les **liaisons Bindy**. Le **runtime**
> du deck (modèle `Deck`, persistance TOML, `EditDeckVM`, `SelectDeckUnitVM`,
> aperçu 3D dans l'UI, scène Hangar + `UnitPreviewRT`, chargement des unités
> 3D et recettes) est documenté dans
> [`../deck_unite/README.md`](../deck_unite/README.md).

> **Cosmétiques** : les composants `CosmeticItemPreview`, `CosmeticVideoPreviewVM`,
> `EmoteDisplayVM` et le loadout 12 slots sont documentés dans
> [`../cosmetiques/README.md`](../cosmetiques/README.md).

## 1. Périmètre

Cette fiche prolonge [06_viewmodels_bindy.md](06_viewmodels_bindy.md), qui
couvre `MainMenu` et `OptionsMenu`. Elle documente les trois écrans où le
joueur passe le plus de temps hors partie :

| Écran | `UIPrefabTable` | Type racine | Prefab | Taille |
|---|---:|---|---|---:|
| deck / loadout | `3` | `Uncapped.UI.EditDeckVM` | `.../Menu/EditDeck/EditDeckScreen.prefab` | 3 650 119 o |
| boutique | `19` | `Uncapped.UI.ShopMainScreenVM` | `.../Menu/Shop/ShopMainScreen.prefab` | 2 430 960 o |
| battlepass | `40` | `Uncapped.UI.BattlepassMainScreenVM` | `.../Menu/Battlepass/BattlepassMainScreen.prefab` | 3 115 105 o |

Les trois prefabs sont dans
`E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\`.
`BattlepassMainScreenVM` hérite de `ProgressionVM` : c'est confirmé dans
`DiffableCs\RGame\Uncapped\UI\BattlepassMainScreenVM.cs`. `EditDeckVM` et
`ShopMainScreenVM` dérivent directement de `ViewModel`.

Le mot **loadout** n'existe pas dans les assets : l'écran de deck s'appelle
`EditDeckScreen`. Les classes `CosmeticLoadout` de `RGame.Generated` sont des
messages protobuf, sans rapport avec cet écran.

## 2. Méthode et comptages

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
$a = 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets'
python -u unity_bindy_dump.py "$a\EditDeckScreen.prefab" --json > _bind_editdeck_full.json
python -u unity_bindy_dump.py "$a\ShopMainScreen.prefab" --json > _bind_shop_full.json
python -u unity_bindy_dump.py "$a\BattlepassMainScreen.prefab" --json > _bind_battlepass_full.json
```

Le dump ne retient que les composants `MonoBehaviour` qui ont un bloc
`_bindings`. Les ViewModels racine sans liaison (ou dont les liaisons sont
portées par des sous-composants) n'y apparaissent donc pas.

| Écran | Composants avec bindings | Liaisons | Cibles | Scripts distincts |
|---|---:|---:|---:|---:|
| `EditDeckScreen` | 68 | 156 | 329 | 13 |
| `ShopMainScreen` | 17 | 35 | 36 | 6 |
| `BattlepassMainScreen` | 57 | 142 | 187 | 24 |

Ces nombres comptent les instances : les 8 emplacements d'unité de
`EditDeckScreen` répètent le même quatuor de ViewModels, et la boutique
répète 11 fois `EntitlementVM` pour ses cartes d'offre.

## 3. `EditDeckScreen` — deck et loadout

### 3.1 Structure

```text
EditDeckScreen
├─ FeatureToggleVM                 Is3DUIEnabled → 2DBackground.active
├─ GameFeatureUnlockVM             IsFeatureUnlocked → DeckRecommendation.active,
│                                                    TrainingButtonContainer.active
├─ Watermarks                      WatermarkVM (13 liaisons)
├─ Slot 1 … Slot 8                 UnitDeckSlotVM + UnitVM + AbilityVM
│                                  + BindableBoolLogicOperator
├─ DeckAbility1 … DeckAbility4     AbilityDeckSlotVM + DraggableVM
│                                  + DropTargetVM + AbilityVM
└─ 1vAIButton                      ValidateDeckVM + GameActivityVM
                                   + 3 × BindableBoolLogicOperator
```

Chaque `Slot n` est un bloc de 4 composants :

| Composant | Script | Liaisons / cibles | Rôle |
|---|---:|---:|---|
| `UnitDeckSlotVM` | `-305498281` | 7 / 18 | état et libellés de l'emplacement |
| `UnitVM` | `802719103` | 3 / 9 | unité, verrou, rotation, tags de type |
| `AbilityVM` | `-842201044` | 2 / 2 | icône et présence de la capacité active |
| `BindableBoolLogicOperator` | `1436145482` | 1 / 1 | combine `HasUnit` et `IsLocked` pour le cadenas |

### 3.2 `UnitDeckSlotVM`

| Propriété source | Cible | Effet |
|---|---|---|
| `SlotSprite` | `SlotIcon.sprite` | icône de l'emplacement |
| `ButtonName` | `UnitName.text` | nom localisé |
| `HasUnit` | `UnitView.active`, `BackgroundEmpty.active`, `SlotIcon.enabled`, `Hotkey.color`, `BackgroundActive.active`, `Corners.active`, `UnitName.color`, `UnitName.active`, `SlotName.active`, `BottomLine.active`, `BottomCorners.active`, `Slot n.FirstValue` | bascule vide / rempli |
| `SlotName` | `SlotName.Arg1` | libellé localisé |
| `IsHoveringActiveAbility` | `HoveringActiveAbility.active` | survol de la capacité |
| `SlotHasNewUnits` | `NewUnitsAvailableTag.active` | pastille « nouveau » |
| `IsUnitValidForSlot` | `Error.active` | unité incompatible |

`Slot n.FirstValue` alimente le `BindableBoolLogicOperator` du slot ; sa
sortie pilote `Locked.active` (cadenas). Le second opérande vient de
`UnitVM.IsLocked`.

### 3.3 `UnitVM`

| Propriété source | Cibles | Effet |
|---|---|---|
| `IsLocked` | `Slot n.SecondValue` | verrou de l'unité |
| `IsInRotation` | `InRotation.active` | unité en rotation |
| `UnitType` | `AttacksAir.active`, `Air.active`, `AntiAir.active`, `AntiBig.active`, `Big.active`, `Small.active`, `Splash.active` | tags de type |

`UnitVM` expose aussi `UnitSprite`, `UnitPreviewSprite`, `UnitName`,
`UnitDescription`, `UnitLore`, `UnitFaction`, `IsRevealed`, `IsNew`,
`IsValid`, `DeckSlot` et `SlotName`. Seules les propriétés listées ci-dessus
ont une liaison dans ce prefab.

### 3.4 Capacités du deck

Quatre blocs `DeckAbility1` à `DeckAbility4` :

| Composant | Script | Liaisons / cibles | Rôle |
|---|---:|---:|---|
| `AbilityDeckSlotVM` | `-1333088509` | 1 / 7 | `HasAbility` → `Ability Image.active`, `DeckAbility n.EnableHover`, `Hotkey.color`, `AbilityBG.sprite`, `HotkeyText.color`, `AbilityBGHover.active`, `DeckAbility n.CanDrag` |
| `DraggableVM` | `611427357` | 1 / 1 | `IsDragging` → `AbilityBG.alpha` |
| `DropTargetVM` | `-2026366415` | 1 / 1 | `IsDragPreviewOverlapping` → `TEMP_DropHighlight.active` |
| `AbilityVM` | `-842201044` | 2 / 2 | `Icon` → `Ability Image.sprite`, `Name` → texte localisé |
| `InputActionLocalizationVM` | `-1095163581` | 1 / 1 | `HotkeyName` → `HotkeyText.text` |

Les noms `AbilityDeckSlotVM` et `DraggableVM` sont confirmés par recoupement
avec `DiffableCs` : `AbilityDeckSlotVM` porte `HasAbility`, et `DraggableVM`
est le seul composant à exposer `CanDrag` (en plus de `IsDragging`).
`DragAndDropVM` porte aussi `IsDragging`, mais pas `CanDrag`.
La cible `CanDrag` de `HasAbility` appartient donc au composant `DraggableVM`,
pas à `AbilityDeckSlotVM`.

### 3.5 Validation avant lancement

`1vAIButton` combine plusieurs conditions avant d'être cliquable :

```text
ValidateDeckVM.IsDeckValid ─────────────┐
                                        ├─ 1vAIButton.FirstValue / SecondValue
GameActivityVM.IsInQueueOrActiveGameOrParty ─┘
                                        │
                        3 × BindableBoolLogicOperator
                                        ├─ opérateur 1 → Icon.active, …
                                        ├─ opérateur 2 → LockedIconContainer.active, …
                                        └─ opérateur 3 → 1vAIButton.interactable, …
```

Chaîne observée dans le dump (les numéros suivent l'ordre du dump, pas un
ordre logique) :

| Source | Cibles |
|---|---|
| `ValidateDeckVM.IsDeckValid` (`-1826870752`) | `1vAIButton.FirstValue` (deux fois), `1vAIButton.SecondValue`, `InvalidDeckTooltipContainer.active` |
| `GameActivityVM.IsInQueueOrActiveGameOrParty` (`-218231429`) | `1vAIButton.FirstValue`, `1vAIButton.SecondValue` (deux fois) |
| `BindableBoolLogicOperator` n° 1 (`1vAIButton`) | `Icon.active`, `TrainingButtonContainer.EnableHover`, `InvalidDeckTooltipContainer.active` |
| `BindableBoolLogicOperator` n° 2 (`1vAIButton`) | `LockedIconContainer.EnableHover`, `LockedIconContainer.active`, `TrainingButtonContainer.EnableHover` |
| `BindableBoolLogicOperator` n° 3 (`1vAIButton`) | `1vAIButton.interactable`, `TrainingButtonContainer.EnableHover`, `InvalidDeckTooltipContainer.active` |

Le dump ne permet pas d'affirmer que `IsDeckValid` alimente uniquement
`FirstValue` et `GameActivityVM` uniquement `SecondValue` : les deux sources
écrivent dans les deux champs, avec des doublons de cibles. La seule sortie
certaine est que l'un des trois opérateurs du bouton pilote
`1vAIButton.interactable` (le troisième dans l'ordre du dump).

Les 8 opérateurs des slots ne pilotent que `Locked.active` ; les 3 opérateurs
du bouton portent le total à 11 opérateurs et 17 cibles.

Le même écran réutilise `FeatureToggleVM`, `GameFeatureUnlockVM` et
`WatermarkVM` du menu principal (voir [06_viewmodels_bindy.md](06_viewmodels_bindy.md)).

## 4. `ShopMainScreen` — boutique

### 4.1 Structure

```text
ShopMainScreen
├─ GameCurrencyContainer           FeatureToggleVM.ReleasesInOB → HCButton.active
├─ SCContainer / HCContainer       DigitalCurrencyVM.Count → SCText/HCText
├─ FeaturedBundle + 10 offres      EntitlementVM (IntKey, prix)
├─ LootBoxContainer                ShopLootBoxVM
├─ SeasonInfoContainer             SeasonProgressVM
└─ LootBoxInfo                     LegendaryLootBoxProgressVM
```

`ShopMainScreenVM` (racine) ne porte pas de `_bindings` : l'écran est surtout
un assemblage de prefabs `Shop_DealItem_*`, chacun avec son propre
`EntitlementVM`.

### 4.2 Offres

`EntitlementVM` (`1112502233`) est instancié 11 fois :

| Propriété source | Cible | Cas |
|---|---|---|
| `IntKey` | `BundleName.text` | toutes les offres |
| `HardCurrencyPrice` | `PriceText.text` | offres à prix en monnaie dure |
| `Price` | `PriceText.text` | `FeaturedBundle` (prix Steam) |

Les noms de GameObjects varient (`FeaturedBundle`, `Shop_DealItem_Large`,
`Shop_DealItem_Small`, avec suffixes `(1)`, `(2)`…), mais le composant et les
liaisons sont identiques.

### 4.3 Loot box et saison

| Composant | Script | Liaisons / cibles | Propriétés |
|---|---:|---:|---|
| `ShopLootBoxVM` | `140981383` | 3 / 4 | `PurchaseOneLootBoxDisplayPrice`, `PurchaseTenLootBoxDisplayPrice` → `PriceText.text` ; `SeasonLootBoxCount` → `CountText.text`, `NumLootboxesText.Arg1` |
| `SeasonProgressVM` | `-752997735` | 2 / 2 | `SeasonId` → `SeasonNumber.Arg1` ; `SeasonRemainingDays` → `SeasonEndText.Arg1` |
| `LegendaryLootBoxProgressVM` | `-389431671` | 5 / 5 | `LegendaryChestShardCount`/`Requirement` → `ProgressText.Arg1/Arg2` ; `LegendaryChestProgress` → `Fill.fillAmount` ; `ShowClaimLegendaryChest` → `ClaimPrompt.active` ; `EarnedLegendaryChestCount` → `ClaimText.Arg1` |
| `DigitalCurrencyVM` | `-508172582` | 1 / 1 | `Count` → `SCText.text` ou `HCText.text` |

`ShopLootBoxVM` et `LegendaryLootBoxProgressVM` partagent le modèle
`SeasonRuntime` ; `SeasonProgressVM` aussi. Ce n'est pas un doublon de
composant : chaque bloc affiche une partie différente de la saison.

Les dialogues ouverts depuis ce bloc — information de coffre (`33`), ouverture
(`35`), récapitulatif (`37`), déblocage (`38`), achat d'unité (`88`) — sont
documentés dans [15_dialogues_secondaires.md](15_dialogues_secondaires.md).

## 5. `BattlepassMainScreen` — battlepass

### 5.1 Structure

```text
BattlepassMainScreen
├─ BattlepassMainScreenVM          ProgressionVM : niveau, progression, preview
├─ PagerVM                         pagination des récompenses
├─ Watermarks / SC / HC            filigrane et monnaies
├─ SeasonInfoContainer             SeasonProgressVM
├─ CosmeticItemPreview             CosmeticItemPreviewVM
├─ VideoPreview / EmotePreview     CosmeticVideoPreviewVM + EmoteDisplayVM
├─ UnitPreview / UnitView           UnitPreviewVM + UnitVM
├─ UnitDetails / AbilityInfo       stats, traits, counters, capacité
└─ BundlePreview / CurrencyPreview / ProgressBar / TrackItem
```

### 5.2 `BattlepassMainScreenVM` (`ProgressionVM`)

| Propriété source | Cibles | Effet |
|---|---|---|
| `PreviewItemEntitlementType` | `CosmeticItemPreview.active`, `UnitPreview.active`, `CurrencyPreview.active` | type d'aperçu |
| `SubscriptionPrice` | `PriceText.text` | prix de l'abonnement |
| `CurrentLevel` | `LevelText.Arg1` | niveau courant |
| `CurrentLevelProgress` | `XPText.Arg1` | XP dans le niveau |
| `TotalProgressToNextLevel` | `XPText.Arg2` | XP requise |
| `LevelProgressValue` | `Fill.fillAmount` | barre de progression |
| `ShowLevelPurchaseButton` | `PurchaseLevelsButton.active` | achat de niveaux |
| `ShowBundleItemList` | `BundlePreview.active` | liste du bundle |
| `HasReachedMaxLevel` | `ProgressContainer.active` | fin de saison |

`ProgressionVM` expose aussi `IsSubscribed`, `IsFeature`,
`IsPreviewItemLocked`, `ShouldPlayItemGlitchAnimation`,
`ShouldPlayItemClaimAnimation`. Ces propriétés n'ont pas de liaison directe
dans ce prefab : elles sont consommées par les sous-VMs.

### 5.3 Pagination

`PagerVM` (`-1721375001`), générique, est instancié une fois :

| Propriété source | Cible | Effet |
|---|---|---|
| `IsFirstPage` | `PrevPageButton.interactable` | désactive « précédent » |
| `IsLastPage` | `NextPageButton.interactable`, `TempRewardsGrid.active` | désactive « suivant » |
| `HasPages` | `PagingContainer.active` | affiche la pagination |

### 5.4 Aperçu cosmétique

| Composant | Script | Liaisons / cibles | Propriétés |
|---|---:|---:|---|
| `CosmeticItemPreviewVM` | `-1684978658` | 6 / 14 | `Category` → 9 conteneurs (`Cosmetic3DPreview`, `UnitCosmetic`, `ArmyColorParent_BPPreview`, `SprayCosmeticParent`, `CosmeticNameContainer`, `CosmeticDescription`, `Divider`, `Portriat_Generic`, `BannerContainer`) ; `CosmeticItemName` → `CosmeticName.text` ; `SlotLabel` → `CosmeticType.text` ; `CosmeticItemDesc` → `CosmeticDescription.text` ; `HasVideo` → `VideoPreview.active` ; `HasEmote` → `EmotePreviewParent.active` |
| `CosmeticItemVM` | `-318385883` | 5 instances | `Material` → `material`/`enabled` ; `Animation` → `Clip`/`enabled` ; `CosmeticType` → `CosmeticType` |
| `EmoteDisplayVM` | `581111434` | 5 / 6 | `Dialog` → `EmoteText.text` ; `IsTypeWriter` → `typewriterStartsAutomatically` ; `Material` → `Avatar.material` ; `Animation` → `Avatar.Clip`/`enabled` ; `Vfx` → `visualEffectAsset` |
| `CosmeticVideoPreviewVM` | `-127999965` | 2 / 3 | `VideoClip` → `VideoPreview.clip` ; `IsVideoLoaded` → `VideoPreview.enabled`, `Spinner.active` |

Les 5 instances de `CosmeticItemVM` couvrent `SprayCosmetic`,
`EquippedBanner`, `SelectedBanner`, `Selected Avatar` et `Equipped Avatar`.

### 5.5 Aperçu d'unité et statistiques

| Composant | Script | Liaisons / cibles | Propriétés |
|---|---:|---:|---|
| `UnitPreviewVM` | `-518709747` | 2 / 2 | `SlotSprite` → `BuildingIcon.sprite` ; `SlotName` → `BuildingText.Arg1` |
| `UnitVM` | `802719103` | 4 / 4 (×6 `UnitView`) + 1 / 1 (`UnitPreview`) | `UnitSprite` → `UnitImage.sprite` ; `IsRevealed` → `UnitImage.enabled` ; `UnitName` → texte ; `IsValid` → `Unit1/2/3.active` |
| `UnitStatsVM` | `1336253934` | 1 / 1 | `HasModifiers` → `AttackModifierTitle.active` |
| `UnitStatVM` | `-1344532323` | 1 / 2 (×10) | `StatValue` → `StatValue.text`, `UnitStatItem_*.active` |
| `TextMeshProVM` | `-2096388861` | 2 / 2 (×11) | `IsTextTruncated` → `EnableHover` ; `Text` → texte localisé |
| `UnitTraitsVM` | `757539775` | 5 / 11 (×2) | `NonDomainTraits` → `UnitTraitText.Arg1` ; `UnitTypeFormattedString` → `UnitTypeText.Arg1` ; `TargetDomains` → `UnitAttacksText.Arg1` ; `Description` → `StringReference` + `active` ; `UnitType` → 6 tags |
| `UnitCountersVM` | `723679504` | 2 / 2 | `CountersTraits` → `CounterText.Arg1` ; `CounteredByTraits` → `CounteredByText.Arg1` |
| `AbilityVM` | `-842201044` | 4 / 4 | `Icon`, `Description`, `Name`, `HasAbility` |
| `BoolVM` | `-1409974244` | 1 / 2 | `Value` → `UnitDetailedStatsPanel.active`, `ToggleDetailedStatsButton.IsSelected` |
| `BoundButtonHotkeyVM` | `-1980566878` | 1 / 1 | `HotkeyText` → `Label_Loc.Arg1` |

Les 10 `UnitStatVM` couvrent `Health`, `2v2Health`, `Speed`, `Cycle`,
`2v2Cycle`, `Range`, `SplashRadius`, `2v2SplashRadius`, `Damage` et
`2v2Damage`. Les 11 `TextMeshProVM` incluent les libellés de ces stats et la
description d'unité.

### 5.6 RenderTextures de prévisualisation

Les aperçus utilisent deux `RenderTexture` assets, retrouvées par UnityPy le
01/11 dans les bundles (elles sont absentes de l'export AssetRipper, d'où
l'ancienne note « inconnues »).

| Asset | Taille | Format | AA | Mips | sRGB | Filtre / wrap | GUID catalogue | Adresse |
|---|---:|---:|---:|---|---:|---|---|---|
| `CosmeticPreviewRenderTexture` | `1440 × 1440` | `8` | 1 | non (`m_MipMap: 0`, `m_GenerateMips: 1`) | 0 | bilinéaire / clamp | `962a4f0ab41dc0843829e5f20b6fdc53` | `Assets/RGame/Content/UI/Prefabs/Menu/Cosmetics/CosmeticPreviewRenderTexture.renderTexture` |
| `UnitPreviewRT` | `1024 × 1024` | `52` | 4 | non | 0 | bilinéaire / clamp | `39e9649be8fcbcf47976ba46191872d4` | `Assets/RGame/Scenes/Maps/RGameMenuScene/UnitPreviewRT.renderTexture` |

Rôles précis :

| Asset | Rôle | Preuve |
|---|---|---|
| `CosmeticPreviewRenderTexture` | **aperçu vidéo** d'un cosmétique : le `VideoPlayer` écrit dans la RT, affichée par 8 `RawImage` (`VideoPreview`, `VideoPreview_Glitch`) | scan des PPtr dans `2fa2…bundle` : `RawImage@VideoPreview`, `RawImage@VideoPreview_Glitch` |
| `UnitPreviewRT` | aperçu 3D d'unité, rendu par une caméra de la scène de menu | nom, adresse `RGameMenuScene`, format `52` (HDR), AA 4 |
| `MinimapFogOfWar` | brouillard de guerre (voir [shaders/05](shaders/05_sg_ui_minimap.md)) | 256², mips, `sRGB: 0` |

Les deux RT de preview sont **linéaires** (`m_SRGB: 0`) et sans mip.
`UnitPreviewRT` a un anti-aliasing `4` et `m_UseDynamicScale: 1` ;
`CosmeticPreviewRenderTexture` est en `1440²` sans dynamic scale.

Bundles :

| Asset | Bundle | `path_id` |
|---|---|---:|
| `CosmeticPreviewRenderTexture` | `2fa2b6e70fed51f3d26c422052c7443a.bundle` | `5548828476543298448` |
| `UnitPreviewRT` | `8779b549651992b1586b32e7d7927266.bundle` | `-8407193398643347221` |

Aucune caméra sérialisée ne pointe ces RT par `m_TargetTexture` dans leur
bundle : l'assignation se fait par code (`MenuSceneManager`/scène de
prévisualisation), comme pour `MinimapFogOfWar`. Pour une reconstruction :
créer les RT aux mêmes tailles/formats, brancher le `VideoPlayer` sur
`CosmeticPreviewRenderTexture`, la caméra d'unité sur `UnitPreviewRT`, et
afficher le résultat dans les `RawImage` correspondants.

### 5.6 Bundle, monnaie et récompense

| Composant | Script | Liaisons / cibles | Propriétés |
|---|---:|---:|---|
| `BundlePreviewVM` | `1410434979` | 1 / 1 | `ItemCount` → `BundleHeaderText.Arg1` |
| `CurrencyPreviewVM` | `-393401270` | 3 / 4 | `CurrencyType` → `SoftCurrencyContainer.active`, `HardCurrencyContainer.active` ; `CurrencyAmount` → `CurrencyAmt.Arg1` ; `IntKey` → `CurrencyAmt.Arg2` |
| `BattlepassFinalRewardVM` | `-516581233` | 1 / 1 | `IsSelected` → `SelectedBorder.active` |
| `ProgressBarVM` | `1910142337` | 2 / 2 | `FromValue`/`ToValue` → `ProgressBar.fromValue/toValue` |
| `SeasonProgressVM` | `-752997735` | 2 / 2 | `SeasonId` → `SeasonText.Arg1` ; `SeasonRemainingDays` → `Text.Arg1` |
| `DigitalCurrencyVM` | `-508172582` | 1 / 1 (×2) | `Count` → `SCText.text` / `HCText.text` |

## 6. Correspondance script → classe

Les classes marquées « confirmé » ont été rapprochées d'un fichier de
`DiffableCs`. Les autres sont identifiées par leurs propriétés et leur rôle.
Quand deux classes exposent la même propriété, les champs sérialisés du
`MonoBehaviour` dans le prefab tranchent : par exemple `_battlepassVM` seul
pour `BattlepassFinalRewardVM`, contre `_rewardItemVM`, `_bundlePreviewVM` et
les champs de progression pour `ProgressionRewardItemVM`.

| Script | Classe | Confiance | Écrans |
|---:|---|---|---|
| `1230007570` | `WatermarkVM` | confirmé | deck, battlepass |
| `1957982039` | `FeatureToggleVM` | confirmé | deck, boutique |
| `-86967006` | `GameFeatureUnlockVM` | confirmé | deck |
| `-305498281` | `UnitDeckSlotVM` | confirmé | deck |
| `802719103` | `UnitVM` | confirmé | deck, battlepass |
| `-842201044` | `AbilityVM` | confirmé | deck, battlepass |
| `1436145482` | `BindableBoolLogicOperator` | confirmé | deck |
| `-1333088509` | `AbilityDeckSlotVM` | confirmé | deck |
| `611427357` | `DraggableVM` | confirmé | deck |
| `-2026366415` | `DropTargetVM` | confirmé | deck |
| `-1826870752` | `ValidateDeckVM` | confirmé | deck |
| `-218231429` | `GameActivityVM` | confirmé | deck |
| `-1095163581` | `InputActionLocalizationVM` | confirmé | deck |
| `1112502233` | `EntitlementVM` | confirmé | boutique, battlepass |
| `140981383` | `ShopLootBoxVM` | confirmé | boutique |
| `-752997735` | `SeasonProgressVM` | confirmé | boutique, battlepass |
| `-389431671` | `LegendaryLootBoxProgressVM` | confirmé | boutique |
| `-508172582` | `DigitalCurrencyVM` | confirmé | boutique, battlepass |
| `-1344415476` | `BattlepassMainScreenVM` | confirmé | battlepass |
| `-1721375001` | `PagerVM` | confirmé | battlepass |
| `-1684978658` | `CosmeticItemPreviewVM` | confirmé | battlepass |
| `-318385883` | `CosmeticItemVM` | confirmé | battlepass |
| `581111434` | `EmoteDisplayVM` | confirmé | battlepass |
| `-127999965` | `CosmeticVideoPreviewVM` | confirmé | battlepass |
| `-518709747` | `UnitPreviewVM` | confirmé | battlepass |
| `1336253934` | `UnitStatsVM` | confirmé | battlepass |
| `-1344532323` | `UnitStatVM` | confirmé | battlepass |
| `-2096388861` | `TextMeshProVM` | confirmé | battlepass |
| `757539775` | `UnitTraitsVM` | confirmé | battlepass |
| `723679504` | `UnitCountersVM` | confirmé | battlepass |
| `-393401270` | `CurrencyPreviewVM` | confirmé | battlepass |
| `1410434979` | `BundlePreviewVM` | confirmé | battlepass |
| `1910142337` | `ProgressBarVM` | confirmé | battlepass |
| `-516581233` | `BattlepassFinalRewardVM` | confirmé | battlepass |
| `-1409974244` | `BoolVM` | confirmé | battlepass |
| `-1980566878` | `BoundButtonHotkeyVM` | confirmé | battlepass |

`-1684978658` n'est **pas** `ItemPreviewerVM`. Ses propriétés `Category`,
`CosmeticItemName`, `SlotLabel`, `CosmeticItemDesc`, `HasVideo` et `HasEmote`
sont celles de `CosmeticItemPreviewVM` (`Uncapped.UI`). `ItemPreviewerVM`
porte `PreviewItemEntitlementType` et `ItemIntKey`, mais n'apparaît pas dans le
dump du battlepass. Le nom du GameObject (`CosmeticItemPreview`) a longtemps
fait croire à l'inverse : c'est le script cible qu'il faut vérifier, pas le
nom du nœud.

`-516581233` est `BattlepassFinalRewardVM`, pas `ProgressionRewardItemVM`.
Le composant `114500795986809160` du prefab ne sérialise que `_bindings` et
`_battlepassVM`, exactement les champs de `BattlepassFinalRewardVM`
(`_battlepassVM`, `_isSelected`). `ProgressionRewardItemVM` aurait sérialisé
`_rewardItemVM`, `_gameFeatureUnlockVM`, `_bundlePreviewVM` et les champs
`_itemLocked`, `_itemClaimed`, `_requiredLevel`, etc. Le nom du GameObject
(`Battlepass_TEMP_ProgressionTrackItem_Final`) et la seule propriété
`IsSelected` ne suffisaient pas ; les champs sérialisés donnent la preuve.
`ProgressionRewardItemVM` reste la classe des prefabs `Progression_TrackItem`
(ids `58` et `118` de `UIPrefabTable`), pas de ce bloc temporaire.

## 7. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| chercher `LoadoutScreen` | aucun prefab de ce nom | utiliser `EditDeckScreen` |
| compter les composants uniques | 68 composants pour 13 scripts | les slots sont des instances répétées |
| confondre les deux aperçus | `PreviewItemEntitlementType` est sur `ProgressionVM`/`ItemPreviewerVM` ; `Category`/`CosmeticItemName` sur `CosmeticItemPreviewVM` | vérifier le script cible, pas le nom du GameObject |
| confondre `BattlepassFinalRewardVM` et `ProgressionRewardItemVM` | les deux exposent `IsSelected` | comparer les champs sérialisés : `_battlepassVM` seul = `BattlepassFinalRewardVM` |
| croire que `ShopMainScreenVM` porte les offres | aucun `_bindings` à la racine | les offres sont des `EntitlementVM` enfants |
| prendre `SeasonProgressVM` pour un doublon | trois blocs lisent `SeasonRuntime` | chaque bloc affiche une partie différente |
| oublier `BindableBoolLogicOperator` | bouton actif alors que le deck est invalide | la condition est combinée, pas directe |
| lire `IsLocked` comme état final | cadenas incohérent | `IsLocked` alimente un opérateur, qui pilote `Locked.active` |
| chercher un `Text` direct | texte vide | passer par `TextMeshProVM` / `LocalizeStringBindTMP` |

## 8. Vérifications

| Vérification | Résultat |
|---|---|
| `EditDeckScreen` : composants / liaisons / cibles | 68 / 156 / 329 |
| `ShopMainScreen` : composants / liaisons / cibles | 17 / 35 / 36 |
| `BattlepassMainScreen` : composants / liaisons / cibles | 57 / 142 / 187 |
| scripts distincts (deck / shop / battlepass) | 13 / 6 / 24 |
| `UnitDeckSlotVM` : liaisons / cibles | 7 / 18 par slot |
| `EntitlementVM` : instances dans la boutique | 11 |
| `CosmeticItemVM` : instances dans le battlepass | 5 instances, 11 liaisons / 16 cibles |
| `CosmeticItemPreviewVM` : liaisons / cibles | 6 / 14 |
| `UnitVM` : instances dans le battlepass | 7 (6 `UnitView` + 1 `UnitPreview`), 25 liaisons / 25 cibles |
| `UnitStatVM` : instances | 10 |
| `TextMeshProVM` : instances | 11 |
| dumps JSON | 86 512 o / 12 920 o / 58 307 o |

Commandes :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u -c "import json; print(len(json.load(open('_bind_editdeck_full.json',encoding='utf-8'))))"
python -u -c "import json; print(len(json.load(open('_bind_shop_full.json',encoding='utf-8'))))"
python -u -c "import json; print(len(json.load(open('_bind_battlepass_full.json',encoding='utf-8'))))"
```

Attendu : `68`, `17`, `57`.

## 9. Références

- [06_viewmodels_bindy.md](06_viewmodels_bindy.md) — modèle Bindy, menu
  principal et options.
- [15_dialogues_secondaires.md](15_dialogues_secondaires.md) — dialogues
  d'achat, loot box, saison, post-partie et dialogues communs.
- [04_canvas_et_prefabs.md](04_canvas_et_prefabs.md) — `UIPrefabTable` et
  anatomie des prefabs.
- [05_runtime.md](05_runtime.md) — pooling et cycle de vie des écrans.
- [07_donnees_et_localisation.md](07_donnees_et_localisation.md) — adresses
  Addressables et localisation.
- [`../deck_unite/README.md`](../deck_unite/README.md) — deck d'unité :
  modèle, persistance, `EditDeckVM`/`SelectDeckUnitVM`, 3D UI et scène Hangar.
- `serveur/analysis/_bind_editdeck_full.json`,
  `_bind_shop_full.json`, `_bind_battlepass_full.json` — dumps complets.
- `serveur/analysis/unity_bindy_dump.py` — producteur des dumps.
- `E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\UI\` — classes
  `UnitDeckSlotVM`, `UnitVM`, `AbilityVM`, `PagerVM`,
  `BattlepassMainScreenVM`, `ProgressionVM`, etc.
