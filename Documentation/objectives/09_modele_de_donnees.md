# 09 — Modèle de données

**Rôle** : décrire les définitions d'objectifs, de mission, de tips et de
popups.

---

## 1. `ObjectiveDefinition` (asset, 136)

| Offset | Champ | Type | Rôle |
|---:|---|---|---|
| `+0x18` | `Title` | `LocalizedString` | titre |
| `+0x20` | `Description` | `LocalizedString` | description |
| `+0x28` | `Dependency` | `ObjectiveDefinition` | objectif prérequis |
| `+0x30` | `SkipIfObjectiveComplete` | `ObjectiveDefinition` | saute si celui-ci est déjà terminé |
| `+0x38` | `CleanUpTaskHistory_OnEnter` | bool | nettoyage à l'entrée |
| `+0x39` | `ShouldShowPointer` | bool | pointeur |
| `+0x40` | `MetaDataArray` | `IObjectiveMeta[]` | méta appliquées |
| `+0x48` | `Conditions` | `Condition[]` | conditions de progression |

Chaînage : `Dependency` impose un ordre ; `SkipIfObjectiveComplete` évite de
rejouer une étape déjà vue. Les `MetaDataArray`/`Conditions` sont sérialisés en
`[SerializeReference]` (`rid`) — voir [`10_assets_et_graphes.md`](10_assets_et_graphes.md) §5.

## 2. `MissionDefinition` (asset, 1)

| Offset | Champ | Type |
|---:|---|---|
| `+0x18` | `GameMode` | `GameDataConverter` |
| `+0x20` | `GameScene` | `GameSceneSO` |
| `+0x28` | `MissionMusic` | `AssetReference` |
| `+0x30` | `TaskCompleteSFX` | `AssetReference` |
| `+0x38` | `TaskPendingColor` | `IntKey<ColorType>` |
| `+0x3C` | `TaskCompleteColor` | `IntKey<ColorType>` |

Asset : `DefaultFTUETutorialMission.asset` (`fileID 1070452320`).

## 3. `OpponentObjectiveDefinition` (asset, 1)

| Offset | Champ | Type |
|---:|---|---|
| `+0x0` | `UnitType` | `UnitDefinition` |
| `+0x8` | `UnitCount` | uint |
| `+0x50` | `SpawnLocation` | `MapMarkerDef` |
| `+0x58` | `UnitsToProduce` | `UnitTypeProductionDef[]` |
| `+0x60` | `ShouldUnitsAttackLocation` | bool |
| `+0x68` | `AttackLocation` | `MapMarkerDef` |

`UnitTypeProductionDef` (struct) : `UnitDefinition` (`+0x0`), `UnitCount`
(`+0x8`). Asset : `2_8_OpponentBuildCounter.asset`.

## 4. `DynamicObjectiveDefinition`

| Offset | Champ | Type |
|---:|---|---|
| `+0x18` | `Cadence` | `CadenceRules` |
| `+0x20` | `TriggerConditions` | `Condition[]` |
| `+0x28` | `Objectives` | `ObjectiveDefinition[]` |

## 5. Tips dynamiques

| Type | Champs |
|---|---|
| `DynamicTutorialTipDefinition` | `TriggerConditions` `Condition[]` `+0x18`, `Objectives` `ObjectiveDefinition` `+0x20` |
| `DynamicTutorialTipGroupDefinition` | `TriggerConditions` `+0x18`, `TutorialTips` `DynamicTutorialTipDefinition[]` `+0x20`, `CompletionCondition` `Condition[]` `+0x28` |

## 6. Étape de tutoriel menu

| Type | Champs |
|---|---|
| `MenuObjectiveStepDefinition` | `Highlighter` `ShowUIObject` `+0x18`, `Text` `LocalizedString` `+0x20` |

## 7. Popups ciblés

| Type | Champs |
|---|---|
| `TargetPopupUIDefinition` | définition d'un popup ciblé |
| `TargetPopupUITypeEnum` | `TargetingAbility=0`, `Conditional=1` |
| `TargetedPopupUIProperties` (struct) | propriétés d'instanciation |
| `TargetedPopupUIDependencies` | dépendances (caméras, pools) |
| `TargetedPopupUIBase` | `<`...`>` (base) |
| `TargetedPopupUITrigger` | base des triggers (`Init`, `Release`, `TriggerPopup`) |
| `FocusFirePopupUI` / `FocusFirePopupUITrigger` | popup focus fire (`_refAbility`) |
| `GuardianShieldPopupUI` / `GuardianShieldPopupUITrigger` | popup bouclier (`_hqId`, `_unitInDeck`) |
| `ReleasePopup` | liberation d'un popup (`Follow(uiCamera, worldCamera, popup, target, canvas)`) |

## 8. Contexte d'objectif

| Type | Champs |
|---|---|
| `IContextValue` | interface marqueur |
| `IObjectiveContextProvider` | `LocStringArgsContext`, `UIFloatingKeyboardContext`, `UIFocusContext`, `WorldFocusContext` |
| `UIFocusContextValue` (struct) | focus UI |
| `UIFocusContextValues` | liste de focuses UI |
| `WorldFocusContextValue` | focus monde |
| `UIFloatingKeyboardContextValue` | clavier flottant |
| `LocStringArgsContextValue` | arguments de localisation (`Variables`) |
| `CurrentOutOfRequired` | `CurrentValue` `+0x10`, `RequiredValue` `+0x14` |

## 9. Proving Grounds

`ProvingGroundsDefinition` (2 assets : `ProvingGroundsDefinition`,
`ProvingGroundsDefinitionTestGroup`) — hors des 119 types `ObjectiveFramework`
(assembly/namespace distinct), référencé ici. Les tips `PG*` sont des
`DynamicTutorialTipDefinition`/`GroupDefinition`.

## 10. Méta et événements

| Type | Champs |
|---|---|
| `IObjectiveMeta` | interface marqueur (données) |
| `UIElementFlag : IObjectiveMeta` | `ShowObjective`/`ShowHighlight`/`ShowPointer`/`ShowTutorialTip`/`ShowPointerArrows`/`ShowKeyboardHelper` (`+0x10..+0x15`) |
| `IExectuableMeta` | `Execute(IObjectiveContextProvider, IEventOwner, IGameDependenciesProvider)` |
| `ConditionalExectuable` | `MetaID` `+0x10`, `ExecutableMetaList` `IExectuableMeta[]` `+0x18`, `Conditions` `Condition[]` `+0x20` |
| `ObjectiveStartEvent` / `ObjectiveCompleteEvent` / `ObjectiveOnActivateEvent` / `ObjectiveOnExitEvent` / `ObjectiveSkippedEvent` / `ObjectiveCanSkipEvent` | `ExecutableMetaList` `IExectuableMeta[]` `+0x10` |
| `ObjectiveMetaID` | `ScriptableObject` (identifiant de méta) |
| `ObjectiveRuntimeData` | `EntryCount` `+0x10` |

## 11. Voir aussi

- [`10_assets_et_graphes.md`](10_assets_et_graphes.md)
- [`11_cycle_de_vie_objectif.md`](11_cycle_de_vie_objectif.md)
- [`services/01_definitions_objectifs.md`](services/01_definitions_objectifs.md)