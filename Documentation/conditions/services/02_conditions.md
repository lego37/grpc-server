# services/02 — Conditions (55)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 55.

Toutes dérivent de `Condition` et implémentent `Evaluate(EventContext)`.
Offset du premier champ = `0x18` (sauf mention). Les méthodes non listées
(`FetchContextValue`) existent pour chaque type.

---

## Économie (7)

| Condition | Champs (offset) | `Evaluate` VA |
|---|---|---:|
| `FundCondition` | `PrimeFund`@`0x18`, `SecondaryFund`@`0x20` (`RangeCheckInt`) | `0x183BC2DE0` |
| `SupplyCondition` | `SupplyPercent`@`0x18` (`RangeCheckFloat`) | `0x183BC63F0` |
| `SupplyPercentageCondition` | `EqualOrGreaterPercent`@`0x18` | `0x183BC65F0` |
| `ResourceBuildingOwned` | `BuildingsOwned`@`0x18` (`RangeCheckInt`) | `0x183BC4D60` |
| `ResourceBuildingIsBuilt` | `IsBuilt`@`0x18` | `0x183BC4B80` |
| `ResourceBuildingDestroyed` | `Destroyed`@`0x18` | `0x183BC47C0` |
| `ResourceBuildingExhausted` | `Exhausted`@`0x18` | `0x183BC49A0` |

## Temps et tech (6)

| Condition | Champs (offset) | `Evaluate` VA |
|---|---|---:|
| `GameTimeCondition` | `TimeRange`@`0x18` | `0x183BC3150` |
| `GameModeCondition` | `GameMode`@`0x18` | `0x183BC3020` |
| `WaitTimeCondition` | `Seconds`@`0x18` | `0x183BCF9A0` |
| `AnyTechUpCondition` | `ArmyId`@`0x18`, `MustBeComplete`@`0x1C` | `0x183BBDAB0` |
| `TechUpCondition` | `ArmyId`@`0x18`, `UpgradeAbilityButton`@`0x1C`, `UpgradeAbility`@`0x20`, `MustBeComplete`@`0x28`, `ShowHighlight`@`0x29`, `Highlight`@`0x30` | `0x183BC70A0` |
| `TechUpStartedCondition` | `UpgradeAbilityButton`@`0x18`, `UpgradeAbility`@`0x20`, `ExecuteOnce`@`0x28`, `_executedOnce`@`0x48` | `0x183BC7DD0` |

## Combat et unités (16)

| Condition | Champs (offset) | `Evaluate` VA |
|---|---|---:|
| `AbilityUsageCountCondition` | `ArmyId`@`0x18`, `Ability`@`0x1C`, `Count`@`0x20` | `0x183BBC950` |
| `FromAbilityCondition` | `Ability`@`0x18` | `0x183BC2C60` |
| `AllUnitsIdleCondition` | `ArmyId`@`0x18`, `Exclude`@`0x20`, `_unitFilter`@`0x28` | `0x183BBD520` |
| `AllUnitsKilledCondition` | `ArmyId`@`0x18`, `Exclude`@`0x20` | `0x183BBD930` |
| `ArmySizeBelowThreshold` | `ArmyId`@`0x18`, `Size`@`0x1C`, `Exclude`@`0x20` | `0x183BBE0C0` |
| `ArmyAllianceCondition` | `ArmyFilter`@`0x18` (`ArmyFilterType`) | `0x183BBDCE0` |
| `ArmyColorCondition` | `ArmyColor`@`0x18` (`IntKey<CosmeticItem>`) | `0x183BBDF40` |
| `TotalOfUnitTypeInPlay` | `ArmyId`@`0x18`, `UnitType`@`0x1C`, `Filter`@`0x20`, `RequiredCountNumber`@`0x28` | `0x183BC9160` |
| `TotalUnitTypeProduced` | `UnitType`@`0x18`, `Filter`@`0x20`, `RequiredCountNumber`@`0x28` | `0x183BC9320` |
| `TwoUnitTypesProduced` | `UnitType1`@`0x18`, `_filter1`@`0x20`, `RequiredCountNumber1`@`0x28`, `UnitType2`@`0x38`, `_filter2`@`0x40`, `RequiredCountNumber2`@`0x48` | `0x183BC94D0` |
| `UnitTypeProduced` | `UnitType`@`0x18`, `Filter`@`0x20`, `UnitTypeButtonFilter`@`0x28`, `RequiredCountNumber`@`0x30` | `0x183BCC380` |
| `UnitTypeKilled` | `UnitType`@`0x18`, `Filter`@`0x20`, `RequiredCount`@`0x28`, `HighlightMapLocation`@`0x2C`, `MapLocation`@`0x30` | `0x183BCBA20` |
| `UnitTypeOwnedConsiftion` | `UnitType`@`0x18` | `0x183BCC290` |
| `UnitTypeSelected` | `UnitType`@`0x18`, `Highlight`@`0x20`, `Filter`@`0x28` | `0x183BCE080` |
| `UnitCountInRegionEqualsCondition` | `PrimaryMapMarker`@`0x18`, `SecondaryMapMarker`@`0x20`, `Radius`@`0x28`, `ArmyId`@`0x2C`, `TargetCount`@`0x30`, `IncludeBuildingsAndWorkers`@`0x34` | `0x183BCAD70` |
| `UnitTypeInDeckCondition` | `UnitType`@`0x18`, `_commandPanel`@`0x20` | `0x183BCB5D0` |

`AnyUnitType()` protégé sur `TotalOfUnitTypeInPlay`, `TotalUnitTypeProduced`,
`UnitTypeProduced`, `UnitTypeKilled`, `UnitTypeSelected` (« n'importe quel
type »).

## État et label (7)

| Condition | Champs (offset) | `Evaluate` VA |
|---|---|---:|
| `InStateCondition` | `IsState`@`0x18` | `0x183BC37C0` |
| `ExitStateCondition` | `ExitState`@`0x18` | `0x183BC2B10` |
| `NotCondition` | `Condition`@`0x18` (`Condition[]`) | `0x183BC4140` |
| `GroupCondition` | `Conditions`@`0x18` (`Condition[]`) | `0x183BC31F0` |
| `SelfLabelCondition` | `LabelFilter`@`0x18`, `PresentationLabelFilter`@`0x20` | `0x183BC6E10` |
| `TargetLabelCondition` | `LabelFilter`@`0x18`, `PresentationLabelFilter`@`0x20` | `0x183BC6C50` |
| `TargetUnitTypeCondition` | `TargetType`@`0x18` | `0x183BC6F00` |

## UI, caméra et tutoriel (19)

| Condition | Champs clés (offset) | `Evaluate` VA |
|---|---|---:|
| `ActivateAbilityCondition` | `AbilityButton`@`0x18`, `Ability`@`0x20` | `0x183BBCA00` |
| `CameraMoveCondition` | `MapMarker`@`0x18`, `DistanceThreshold`@`0x20` | `0x183BBE240` |
| `CameraOnLocation` | `Marker`@`0x18`, `PercentageWithinView`@`0x20` | `0x183BBEE90` |
| `CastAbilityCondition` | `Ability`@`0x18`, `_commandPanel`@`0x20` | `0x183BBF1C0` |
| `CastAbilityNearLatestUnitCondition` | `Ability`@`0x18`, `ArmyId`@`0x1C`, `UnitTypes`@`0x20`, `Radius`@`0x28` | `0x183BC0510` |
| `CastAbilityOnMapCondition` | `AbilityButton`@`0x18`, `Ability`@`0x20`, `MapTarget`@`0x28`, `Location`@`0x30` | `0x183BC1270` |
| `CommandPanelStateCondition` | `InBuildMenu`@`0x18`, `_commandPanel`@`0x20` | `0x183BC1EF0` |
| `CoreButtonPressCondition` | `TargetCoreAbilityButton`@`0x18` | `0x183BC20E0` |
| `HighlightLocation` | `MapTarget`@`0x18`, `Radius`@`0x20` | `0x1806D5BA0` |
| `MainMenuTutorialCompletedCondition` | `Tutorial`@`0x18`, `State`@`0x1C` | `0x183BC3880` |
| `MouseoverIntelligenceBarUnit` | `ArmyId`@`0x18`, `UnitType`@`0x1C` | `0x183BC39D0` |
| `ObjectiveCondition` | `Objective`@`0x18` | `0x183BC41F0` |
| `ProvingGroundsCompletionCondition` | `Complete`@`0x18` | `0x183BC42C0` |
| `ProvingGroundsProgressionCondition` | `State`@`0x18`, `Wins`@`0x20` | `0x183BC4360` |
| `SetRallyPointCondition` | `MapTarget`@`0x18`, `Location`@`0x20`, `Radius`@`0x28` | `0x183BC5520` |
| `ShowIntelligenceBar` | `_intelligenceBar`@`0x18` | `0x183BC5EE0` |
| `TimedHighlightCondition` | `MapTarget`@`0x18`, `WaitTime`@`0x20` | `0x183BC8B70` |
| `TutorialCompleteCondition` | `Tutorial1Completed`@`0x18`, `Tutorial2Completed`@`0x19` | `0x183BC9410` |
| `WaitIntelligenceBarRelease` | `ArmyId`@`0x18`, `UnitType`@`0x1C` | `0x183BCF060` |

## Conditions d'état d'UI (`IMenuUIStateCondition`)

Hors `Condition` mais liées : `TriggerAfterTimeCondition`,
`TriggerOnceCondition`, `RepeatTriggerCondition` implémentent
`IMenuUIStateCondition` (`EvaluateNextTriggerState`,
`UpdateCurrentTriggerState` sur un `MenuUIState`). Voir
[`../10_conditions_par_domaine.md`](../10_conditions_par_domaine.md).

---

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_cond_api.txt` |
| VAs `Evaluate` | prouvé | `names_index.tsv` |
| combineur | prouvé | `0x183BD1650` |
| conditions label | prouvé | `0x183BC6E10` / `0x183BC6C50` |

**État** : complet.

---

## Voir aussi

- [`../10_conditions_par_domaine.md`](../10_conditions_par_domaine.md)
- [`01_contrat.md`](01_contrat.md)
