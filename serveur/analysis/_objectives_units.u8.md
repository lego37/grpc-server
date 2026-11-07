| Unite | Base | Ports (offset) | Await |
|---|---|---|---|
| `ArmyBuildExpansion` | `Unit` | ValueInput ArmyId@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `ArmyTechUp` | `Unit` | ValueInput ArmyId@144 ; ValueInput TechUpAbility@152 ; ControlInput Enter@160 ; ControlOutput Exit@168 | non |
| `AttackMoveArmyToMarker` | `Unit` | ValueInput MapMarker@144 ; ValueInput ArmyId@152 ; ValueInput PerspectiveArmyId@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `AttackMoveLastProducedUnitsToMarker` | `Unit` | ValueInput TargetMapMarker@144 ; ValueInput ArmyId@152 ; ValueInput PerspectiveArmyId@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `CameraToMapMarker` | `WaitUnit` | ValueInput MapMarker@160 | oui |
| `CleanUpHistory` | `WaitUnit` | ValueInput CleanUpTask@160 ; ValueInput CleanUpStats@168 ; ValueInput Seconds@176 | oui |
| `CleanUpStats` | `Unit` | ValueInput StatsType@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `ConditionCheck` | `Unit` | ValueInput DefaultBehavior@152 ; ValueOutput Result@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `ConditionPrewarm` | `Unit` | ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `DestroyGameObject` | `WaitUnit` | ÔÇö | oui |
| `EndMainMenuTutorial` | `Unit` | ControlInput Enter@144 ; ControlOutput Exit@152 | non |
| `EnterObjective` | `WaitUnit` | ÔÇö | oui |
| `EnterOpponentObjective` | `WaitUnit` | ÔÇö | oui |
| `ExitObjective` | `WaitUnit` | ÔÇö | oui |
| `ExtractProductionUnit` | `WaitUnit` | ÔÇö | oui |
| `FindAbilityButton` | `Unit` | ValueInput Ability@144 ; ValueOutput AbilityButtonAction@152 ; ValueOutput UITransform@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `FindBuildUnitButton` | `WaitUnit` | ÔÇö | oui |
| `HideCounterSquare` | `Unit` | ControlInput Enter@144 ; ControlOutput Exit@152 | non |
| `HighlightAbilityFromUnitSelect` | `WaitUnit` | ValueInput UnitType@160 ; ValueInput AbilityStepDefinition@168 ; ValueInput WaitTime@176 ; ValueOutput Success@184 ; ValueOutput BackToUnitSelect@192 ; ValueOutput TargetUnitEquipped@200 | oui |
| `HighlightCounterSquare` | `Unit` | ValueInput SmallVsAntiBig@144 ; ValueInput BigVsSplash@152 ; ValueInput SplashVsSmall@160 ; ValueInput AntiBigVsBig@168 ; ControlInput Enter@176 ; ControlOutput Exit@184 | non |
| `HighlightDeckAbilitySlot` | `WaitUnit` | ValueInput Ability@160 ; ValueInput StepDefinition@168 ; ValueInput DragStepDefinition@176 ; ValueOutput Success@184 | oui |
| `HighlightDeckEdit` | `Unit` | ValueInput Target@144 ; ValueInput Slot@152 ; ValueInput StepDefinition@160 ; ValueInput Mandatory@168 ; ValueOutput HighlighterInstance@176 ; ValueOutput Success@184 ; ControlInput Enter@208 ; ControlOutput Exit@216 | non |
| `HighlightDeckRecommendationUIElement` | `WaitUnit` | ValueInput HighlightTarget@160 ; ValueInput StepDefinition@168 ; ValueInput Mandatory@176 | oui |
| `HighlightEquipFromUnitSelect` | `WaitUnit` | ValueInput UnitType@160 ; ValueInput EquipStepDefinition@168 ; ValueInput Mandatory@176 ; ValueOutput Success@184 ; ValueOutput BackToUnitSelect@192 | oui |
| `HighlightMainMenuButton` | `WaitUnit` | ValueInput Button@160 ; ValueInput StepDefinition@168 ; ValueInput Mandatory@176 | oui |
| `HighlightProvingGroundsReward` | `WaitUnit` | ValueInput WaitTime@160 ; ValueInput RewardHighlightDefinition@168 ; ValueInput BackHighlightDefinition@176 | oui |
| `HighlightResourcesUI` | `Unit` | ValueInput Visible@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `MarkMainMenuTutorialComplete` | `Unit` | ValueInput TutorialFlag@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `ObjectiveUpdateNode` | `WaitUnit` | ValueOutput Status@160 | oui |
| `PlayAudioContainer` | `Unit` | ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `SelectUnitFromUnitSelect` | `WaitUnit` | ValueInput UnitType@160 ; ValueInput UnitStepDefinition@168 ; ValueInput Mandatory@176 ; ValueOutput Success@184 | oui |
| `SetAbilityButtonStateOverrides` | `WaitUnit` | ValueInput AbilityButtonAction@160 ; ValueInput StateOverrides@168 | oui |
| `SetArmyResources` | `Unit` | ValueInput Primary@144 ; ValueInput Secondary@152 ; ValueInput ArmyId@160 ; ControlInput Enter@168 ; ControlOutput Exit@176 | non |
| `SetRallyPoint` | `WaitUnit` | ValueInput MapMarker@160 ; ValueInput AsArmyId@168 | oui |
| `SetTrackUnitsProduced` | `Unit` | ValueInput Enable@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `SpawnUIGameObject` | `WaitUnit` | ÔÇö | oui |
| `SpawnUnitTypeOnMarker` | `Unit` | ValueInput MapMarker@144 ; ValueInput UnitDefinition@152 ; ValueInput Count@160 ; ValueInput SpawnAsArmyId@168 ; ControlInput Enter@176 ; ControlOutput Exit@184 | non |
| `TogglePlayerInputState` | `WaitUnit` | ValueInput Enabled@160 | oui |
| `UnloadUIObject` | `Unit` | ValueInput Instance@144 ; ControlInput Enter@152 ; ControlOutput Exit@160 | non |
| `WaitForAnyRecommendedDeckSelected` | `WaitUnit` | ValueInput MaximumWaitTime@160 ; ValueOutput AnyDeckSelected@168 | oui |
| `WaitForAnyScreenTransition` | `WaitUnit` | ÔÇö | oui |
| `WaitForArmyWin` | `Unit` | ControlInput Enter@168 ; ControlOutput Army0@176 ; ControlOutput Army1@184 | oui |
| `WaitForScreenTransition` | `WaitUnit` | ValueInput TargetScreen@160 ; ValueOutput HasReachedTarget@168 ; ValueOutput ScreenReached@176 | oui |
| `WaitForUnitSpawn` | `WaitUnit` | ÔÇö | oui |
| `ZipTie` | `Unit` | ControlInput Enter@144 ; ControlOutput Exit@152 | non |

<!-- 45 unites -->
