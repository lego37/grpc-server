# services/06 — Enums, interfaces et signaux (31)

**Namespace** : `Uncapped.UI`. **État** : **complet**. **Types** : 31
(17 enums + 6 interfaces + 8 signaux/structs).

---

## Enums (17)

| Enum | Fichier | Rôle |
|---|---|---|
| `BindResultType` | `BindResultType.cs` | résultat d'un bind de touche |
| `CannotInviteReasonEnum` | `CustomGameInvitePlayerItemVM.cs` | raison de non-invitation |
| `DamageModifierSign` | `DamageModifierSign.cs` | signe du modificateur |
| `FriendOnlineStatus` | `FriendOnlineStatus.cs` | statut ami |
| `InputDisplayBehaviour` | `UIIntelligenceBar.cs` | affichage des decks |
| `MatchZeroXpReason` | `MatchZeroXpReason.cs` | gain 0 XP |
| `MusicFactionFilter` | `MusicFactionFilter.cs` | filtre de faction musicale |
| `PingCastType` | `PingCastType.cs` | type de ping |
| `PingDisplayType` | `PingDisplayType.cs` | affichage du ping |
| `ProvingGroundsRewardScreenState` | `ProvingGroundsRewardScreenState.cs` | état d'écran PG |
| `ProvingGroundsRewardSubtitleState` | `ProvingGroundsMatchResultVM.cs` | sous-titre PG |
| `RatingChangeStatus` | `MatchResultVM.cs` | variation de rating |
| `ScreenPercentageEnum` | `ScreenPercentageEnum.cs` | pourcentage d'écran |
| `UIRewardType` | `UIRewardType.cs` | type de récompense |
| `UncappedScreenMode` | `UncappedScreenMode.cs` | mode plein écran maison |
| `UpsamplingMethod` | `UpsamplingMethod.cs` | méthode d'upscale |
| `WaitReason` | `UILoadingScreen.cs` | raison d'attente |
| `OptionsTab` | `OptionsTab.cs` | onglet de l'écran d'options |

> `InputDisplayBehaviour`, `ProvingGroundsRewardSubtitleState`,
> `RatingChangeStatus`, `WaitReason` et `CannotInviteReasonEnum` sont
> déclarés dans le fichier d'un type parent : ce sont des enums **imbriqués**
> (ou co-localisés). Les champs listés dans la table pour ces lignes
> appartiennent au parent.

## Interfaces (6)

| Interface | Membres |
|---|---|
| `IModelObserver` | `OnModelChanged()` + surcharges 1–3 args |
| `IPlayerProfile` | `TotalWins`, `TotalSeasonLevels`, `Stats1v1/2v2/2v2Arranged`, `PreviousSeasonStats` |
| `ISeasonStats` | `Rank`, `Rating`, `League`, `GameMode`, `Season` |
| `IDamageModifierTextDisplay` | `TargetRequirementText`, `GetTooltipText(...)` |
| `IResetOptionItem` | `ResetSetting()`, `RequiresClientRestart()` |
| `IRevertOptionItem` | `RevertSetting()` |

## Signaux et structs (8)

| Type | Champs (offset) |
|---|---|
| `AllianceProfileVMs` | `PlayerVMs`@`0x0`, `EnemyVMs`@`0x8` |
| `BattlepassFinalRewardSelectedSignal` | — |
| `GameSceneAssetDisplayNamePair` | `GameSceneAsset`@`0x0`, `MapDisplayName`@`0x8` |
| `InvalidKeyBindRequestSignal` | `KeyControlPath`@`0x0` |
| `RefreshPresetDisplaySignal` | `NewPreset`@`0x0` |
| `SelectNextCollectionUnitSignal` | `CurrentUnit`@`0x0`, `IsPrevious`@`0x4` |
| `ShopPreviewElementClickedSignal` | `Model`@`0x0` |
| `ShopPreviewItemClickedSignal` | `Model`@`0x0` |

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| valeurs d'enums | prouvé | `_uivm_api.txt` / sources |
| signatures d'interfaces | prouvé | `_uivm_api.txt` |
| champs des structs | prouvé | `_uivm_api.txt` |

**État** : complet.

---

## Voir aussi

- [`../12_composants_ui_et_accessors.md`](../12_composants_ui_et_accessors.md)