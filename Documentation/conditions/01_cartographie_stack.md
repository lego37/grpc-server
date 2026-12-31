# 01 — Cartographie de la stack

**Rôle** : inventaire des **135 types** et de leurs dépendances.

---

## 1. Enums et structures de référence

### 1.1 `LogicOperator` (`+0x10` de `Condition`)

`Default=0`, `AND=1`, `OR=2`. `LogicOperatorUtil.ToString(LogicOperator)`.

### 1.2 `QuestFilterType`

Enum sélectionnant le filtre de quête (`QuestFilterManager.GetQuestFilter`).

### 1.3 `TechRequirement` (struct)

`Building`@`0x0` (`TechBuilding`), `Tier`@`0x4` (`TechTier`),
`AbilityGroup`@`0x8`, `AbilityButton`@`0x10`.

### 1.4 `IntStreakTarget` (struct)

`Target`@`0x0` (int), `EqualityOperator`@`0x4`, `LogicOperator`@`0x8`.

### 1.5 `MenuUIState` (class)

`ScreenName`@`0x10` (`UI`), `StateLabelIntKey`@`0x14`
(`IntKey<MenuUIStateLabel>`), `CanTrigger`@`0x18`, `LastTriggeredUTCTime`@`0x20`,
`ScreenSignalStream` (backing field `@0x28`).

### 1.6 `SimPresentationLabelType` (struct)

`const uint Value = 3` : marqueur du **type** de label côté simulation.

### 1.7 `CallbackEventLabel` (struct)

`EventName`@`0x0`, `Timing`@`0x8`, `PresentationLabel`@`0xC`,
`ArgumentRef`@`0x10`, `SerializedData`@`0x18`, `EventIndex`@`0x20`.

### 1.8 `PresentationLabelCacheUpdateEventArgs` (struct)

`Type`@`0x0` (uint), `LabelBuffer`@`0x8` (`byte[]`).

---

## 2. Pile technique

```text
UnityEngine (ScriptableObject, LocalizedString, MonoBehaviour, [SerializeField])
      ▲
SignalStream / SignalRouter (Uncapped)
      ▲
Uncapped (conditions, exigences, labels, filtres de quête)
Uncapped.Collections (PresentationLabelCache, SimPresentationLabelType)
      ▲
Services : Simulation, StaticGameData, IGameDependenciesProvider,
      IEventOwner, EventRunner, CommandPanel, UIIntelligenceBar,
      TailoredUXManager, AIManager
      ▲
Moteur natif : AIProgram (via AIManager.UpdateLabelBufferFromSim)
```

---

## 3. Les 135 types

| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `ActivateAbilityCondition` | class | Conditions UI/tutoriel | AbilityButton:AbilityButton@0x18 ; Ability:AbilityGroup@0x20 ; Highlight:AssetReference@0x28 ; _hotKeyName:StringVariable@0x30 ; _abilityName:StringVariable@0x38 ; _commandPanel:CommandPanel@0x40 |
| `CameraMoveCondition` | class | Conditions UI/tutoriel | MapMarker:MapMarkerDef@0x18 ; DistanceThreshold:float@0x20 ; Highlight:AssetReference@0x28 ; _hotKeyName:StringVariable@0x30 ; _controlGroupPanel:ControlGroupPanel@0x38 |
| `CameraOnLocation` | class | Conditions UI/tutoriel | Marker:MapMarkerDef@0x18 ; PercentageWithinView:float@0x20 |
| `CastAbilityCondition` | class | Conditions UI/tutoriel | Ability:AbilityGroup@0x18 ; _commandPanel:CommandPanel@0x20 |
| `CastAbilityNearLatestUnitCondition` | class | Conditions UI/tutoriel | Ability:IntKey<Ability>@0x18 ; ArmyId:uint@0x1C ; UnitTypes:List<IntKey`1<UnitType>>@0x20 ; Radius:float@0x28 ; HeightOffset:float@0x2C ; PreviewColor:ConfirmationColor@0x30 ; AttackPreview:AssetReference@0x38 ; UseObjectiveDescriptionAtUILocation:bool@0x40 ; UIOnLocation:AssetReference@0x48 ; TextOnLocation:LocalizedString@0x50 |
| `CastAbilityOnMapCondition` | class | Conditions UI/tutoriel | AbilityButton:AbilityButton@0x18 ; Ability:AbilityGroup@0x20 ; MapTarget:MapMarkerDef@0x28 ; Location:CastAbilityOnMapTranformSearch@0x30 ; Radius:float@0x38 ; ShowVisual:bool@0x3C ; PreviewColor:ConfirmationColor@0x40 ; HoverObject:AssetReference@0x48 ; HeightOffset:float@0x50 ; AttackPreview:AssetReference@0x58 ; UseObjectiveDescriptionAtUILocation:bool@0x60 ; UIOnLocation:AssetReference@0x68 ; _commandPanel:CommandPanel@0x70 |
| `CommandPanelStateCondition` | class | Conditions UI/tutoriel | InBuildMenu:bool@0x18 ; _commandPanel:CommandPanel@0x20 |
| `CoreButtonPressCondition` | class | Conditions UI/tutoriel | TargetCoreAbilityButton:AbilityButton@0x18 ; Highlight:AssetReference@0x20 ; _hotKeyName:StringVariable@0x28 ; _commandPanel:CommandPanel@0x30 |
| `HighlightLocation` | class | Conditions UI/tutoriel | MapTarget:MapMarkerDef@0x18 ; Radius:float@0x20 ; PreviewColor:ConfirmationColor@0x24 ; AttackPreview:AssetReference@0x28 |
| `MainMenuTutorialCompletedCondition` | class | Conditions UI/tutoriel | Tutorial:MainMenuTutorialFlags@0x18 ; State:bool@0x1C |
| `MouseoverIntelligenceBarUnit` | class | Conditions UI/tutoriel | ArmyId:uint@0x18 ; UnitType:IntKey<UnitType>@0x1C ; Highlight:AssetReference@0x20 ; _intelligenceBar:UIIntelligenceBar@0x28 |
| `ObjectiveCondition` | class | Conditions UI/tutoriel | Objective:ObjectiveDefinition@0x18 |
| `ProvingGroundsCompletionCondition` | class | Conditions UI/tutoriel | Complete:bool@0x18 |
| `ProvingGroundsProgressionCondition` | class | Conditions UI/tutoriel | State:ProgressComparison@0x18 ; Wins:ulong@0x20 |
| `SetRallyPointCondition` | class | Conditions UI/tutoriel | MapTarget:MapMarkerDef@0x18 ; Location:CastAbilityOnMapTranformSearch@0x20 ; Radius:float@0x28 ; ShowVisual:bool@0x2C ; PreviewColor:ConfirmationColor@0x30 ; HoverObject:AssetReference@0x38 ; HeightOffset:float@0x40 ; RangePreviewStayIfComplete:bool@0x44 ; AttackPreview:AssetReference@0x48 ; UIOnLocation:AssetReference@0x50 ; AlternativeOnlocationText:LocalizedString@0x58 |
| `ShowIntelligenceBar` | class | Conditions UI/tutoriel | _intelligenceBar:UIIntelligenceBar@0x18 |
| `TimedHighlightCondition` | class | Conditions UI/tutoriel | MapTarget:MapMarkerDef@0x18 ; WaitTime:float@0x20 ; ShowVisual:bool@0x24 ; Highlighter:AssetReference@0x28 ; PreviewColor:ConfirmationColor@0x30 |
| `TutorialCompleteCondition` | class | Conditions UI/tutoriel | Tutorial1Completed:bool@0x18 ; Tutorial2Completed:bool@0x19 |
| `WaitIntelligenceBarRelease` | class | Conditions UI/tutoriel | ArmyId:uint@0x18 ; UnitType:IntKey<UnitType>@0x1C ; Highlight:AssetReference@0x20 ; _intelligenceBar:UIIntelligenceBar@0x28 |
| `AbilityUsageCountCondition` | class | Conditions combat/unites | ArmyId:uint@0x18 ; Ability:IntKey<Ability>@0x1C ; Count:uint@0x20 |
| `AllUnitsIdleCondition` | class | Conditions combat/unites | ArmyId:int@0x18 ; Exclude:IntKey<EntityLabel>[]@0x20 ; _unitFilter:LabelFilter@0x28 |
| `AllUnitsKilledCondition` | class | Conditions combat/unites | ArmyId:int@0x18 ; Exclude:IntKey<EntityLabel>[]@0x20 |
| `ArmyAllianceCondition` | class | Conditions combat/unites | ArmyFilter:ArmyFilterType@0x18 |
| `ArmyColorCondition` | class | Conditions combat/unites | ArmyColor:IntKey<CosmeticItem>@0x18 |
| `ArmySizeBelowThreshold` | class | Conditions combat/unites | ArmyId:int@0x18 ; Size:int@0x1C ; Exclude:IntKey<EntityLabel>[]@0x20 |
| `FromAbilityCondition` | class | Conditions combat/unites | Ability:IntKey<Ability>@0x18 |
| `TotalOfUnitTypeInPlay` | class | Conditions combat/unites | ArmyId:uint@0x18 ; UnitType:IntKey<UnitType>@0x1C ; Filter:LabelFilter@0x20 ; RequiredCountNumber:int@0x28 |
| `TotalUnitTypeProduced` | class | Conditions combat/unites | UnitType:IntKey<UnitType>@0x18 ; Filter:LabelFilter@0x20 ; RequiredCountNumber:int@0x28 |
| `TwoUnitTypesProduced` | class | Conditions combat/unites | UnitType1:IntKey<UnitType>@0x18 ; _filter1:LabelFilter@0x20 ; RequiredCountNumber1:int@0x28 ; Highlight1:AssetReference@0x30 ; UnitType2:IntKey<UnitType>@0x38 ; _filter2:LabelFilter@0x40 ; RequiredCountNumber2:int@0x48 ; Highlight2:AssetReference@0x50 ; _producedCount1:StringVariable@0x58 ; _requireCount1:StringVariable@0x60 ; _hotKeyNames1:StringVariable[]@0x68 ; _hotKeyName1:StringVariable@0x70 ; _unitName1:StringVariable@0x78 ; _producedCount2:StringVariable@0x80 ; _requireCount2:StringVariable@0x88 ; _hotKeyNames2:StringVariable[]@0x90 ; _hotKeyName2:StringVariable@0x98 ; _unitName2:StringVariable@0xA0 ; _commandPanel:CommandPanel@0xA8 |
| `UnitCountInRegionEqualsCondition` | class | Conditions combat/unites | PrimaryMapMarker:MapMarkerDef@0x18 ; SecondaryMapMarker:MapMarkerDef@0x20 ; Radius:float@0x28 ; ArmyId:uint@0x2C ; TargetCount:int@0x30 ; IncludeBuildingsAndWorkers:bool@0x34 |
| `UnitTypeInDeckCondition` | class | Conditions combat/unites | UnitType:IntKey<UnitType>@0x18 ; _commandPanel:CommandPanel@0x20 |
| `UnitTypeKilled` | class | Conditions combat/unites | UnitType:IntKey<UnitType>@0x18 ; Filter:LabelFilter@0x20 ; RequiredCount:int@0x28 ; HighlightMapLocation:bool@0x2C ; MapLocation:MapMarkerDef@0x30 ; Highlighter:AssetReference@0x38 ; Radius:float@0x40 ; PreviewColor:ConfirmationColor@0x44 ; _killedCount:StringVariable@0x48 ; _requireCount:StringVariable@0x50 |
| `UnitTypeOwnedConsiftion` | class | Conditions combat/unites | UnitType:IntKey<UnitType>@0x18 |
| `UnitTypeProduced` | class | Conditions combat/unites | UnitType:IntKey<UnitType>@0x18 ; Filter:LabelFilter@0x20 ; UnitTypeButtonFilter:UnitTypeLabelFilter@0x28 ; RequiredCountNumber:int@0x30 ; Highlight:AssetReference@0x38 ; _producedCount:StringVariable@0x40 ; _requireCount:StringVariable@0x48 ; _hotKeyNames:StringVariable[]@0x50 ; _hotKeyName:StringVariable@0x58 ; _unitName:StringVariable@0x60 ; _commandPanel:CommandPanel@0x68 |
| `UnitTypeSelected` | class | Conditions combat/unites | UnitType:IntKey<UnitType>@0x18 ; Highlight:AssetReference@0x20 ; Filter:LabelFilter@0x28 ; _hotKeyName:StringVariable@0x30 ; _controlGroupPanel:ControlGroupPanel@0x38 |
| `FundCondition` | class | Conditions economie | PrimeFund:RangeCheckInt@0x18 ; SecondaryFund:RangeCheckInt@0x20 |
| `ResourceBuildingDestroyed` | class | Conditions economie | Destroyed:bool@0x18 |
| `ResourceBuildingExhausted` | class | Conditions economie | Exhausted:bool@0x18 |
| `ResourceBuildingIsBuilt` | class | Conditions economie | IsBuilt:bool@0x18 |
| `ResourceBuildingOwned` | class | Conditions economie | BuildingsOwned:RangeCheckInt@0x18 |
| `SupplyCondition` | class | Conditions economie | SupplyPercent:RangeCheckFloat@0x18 |
| `SupplyPercentageCondition` | class | Conditions economie | EqualOrGreaterPercent:float@0x18 ; _resourcePercent:StringVariable@0x20 ; _resourceEqualOrGreaterPercent:StringVariable@0x28 |
| `ExitStateCondition` | class | Conditions etat/label | ExitState:EntityState@0x18 |
| `GroupCondition` | class | Conditions etat/label | Conditions:Condition[]@0x18 |
| `InStateCondition` | class | Conditions etat/label | IsState:EntityState@0x18 |
| `NotCondition` | class | Conditions etat/label | Condition:Condition[]@0x18 |
| `SelfLabelCondition` | class | Conditions etat/label | LabelFilter:LabelFilter@0x18 ; PresentationLabelFilter:PresentationLabelFilter@0x20 |
| `TargetLabelCondition` | class | Conditions etat/label | LabelFilter:LabelFilter@0x18 ; PresentationLabelFilter:PresentationLabelFilter@0x20 |
| `TargetUnitTypeCondition` | class | Conditions etat/label | TargetType:IntKey<UnitType>@0x18 |
| `AnyTechUpCondition` | class | Conditions temps/tech | ArmyId:uint@0x18 ; MustBeComplete:bool@0x1C |
| `GameModeCondition` | class | Conditions temps/tech | GameMode:GameMode@0x18 |
| `GameTimeCondition` | class | Conditions temps/tech | TimeRange:RangeCheckInt@0x18 |
| `TechUpCondition` | class | Conditions temps/tech | ArmyId:uint@0x18 ; UpgradeAbilityButton:AbilityButton@0x1C ; UpgradeAbility:AbilityGroup@0x20 ; MustBeComplete:bool@0x28 ; ShowHighlight:bool@0x29 ; Highlight:AssetReference@0x30 ; _hotKeyName:StringVariable@0x38 ; _abilityName:StringVariable@0x40 ; _commandPanel:CommandPanel@0x48 |
| `TechUpStartedCondition` | class | Conditions temps/tech | UpgradeAbilityButton:AbilityButton@0x18 ; UpgradeAbility:AbilityGroup@0x20 ; ExecuteOnce:bool@0x28 ; Highlight:AssetReference@0x30 ; _hotKeyName:StringVariable@0x38 ; _abilityName:StringVariable@0x40 ; _executedOnce:bool@0x48 ; _commandPanel:CommandPanel@0x50 |
| `WaitTimeCondition` | class | Conditions temps/tech | Seconds:float@0x18 |
| `Condition` | class | Contrat | LogicOperator:LogicOperator@0x10 |
| `IAudioStateCondition` | interface | Contrat | — |
| `ICastableCondition` | interface | Contrat | — |
| `ICondition` | interface | Contrat | — |
| `IEvaluateContext` | interface | Contrat | — |
| `IEvaluateContextConditional` | interface | Contrat | — |
| `IEventRequirement` | interface | Contrat | — |
| `IEventRequirementMonitor` | interface | Contrat | — |
| `IGenericLabelFilter` | interface | Contrat | — |
| `ILabelRequirement` | interface | Contrat | — |
| `IMenuUIStateCondition` | interface | Contrat | — |
| `IQuestFilter` | interface | Contrat | — |
| `IStateRequirement` | interface | Contrat | — |
| `IStreakRequirement` | interface | Contrat | — |
| `IStreakTarget` | interface | Contrat | — |
| `ITargetRequirement` | interface | Contrat | — |
| `IUnitStreakRequirement` | interface | Contrat | — |
| `LogicOperator` | enum | Contrat | — |
| `LogicOperatorUtil` | class | Contrat | — |
| `AlertEventRequirementElement` | class | Exigences | EventName:string@0x18 |
| `AlertEventRequirementTable` | class | Exigences | — |
| `ArmyColorChangedRequirement` | class | Exigences | — |
| `AssetCreationRequirement` | class | Exigences | — |
| `BoomStreakStateRequirement` | class | Exigences | Prereq:EntityStatePrereq@0x10 ; TargetUnitType:IntKey<UnitType>@0x18 ; BoomStreakTargets:List<IStreakTarget>@0x20 |
| `EntityStatePrereq` | class | Exigences | AnyState:bool@0x10 ; From:EntityState@0x14 ; State:EntityState@0x18 ; LabelFilter:LabelFilter@0x20 |
| `EventRequirementConditional` | class | Exigences | EventRequirementFromTable:IntKey<EventRequirementElement>@0x10 ; CustomRequirement:EventRequirementElement@0x18 ; LogicOperator:LogicOperator@0x20 |
| `EventRequirementDataElement` | class | Exigences | Name:string@0x18 ; EventConfig:IEvent@0x20 |
| `EventRequirementDataTable` | class | Exigences | — |
| `EventRequirementElement` | class | Exigences | Name:string@0x18 ; Requirement:IEventRequirement@0x20 ; Conditions:Condition[]@0x28 |
| `EventRequirementTable` | class | Exigences | — |
| `EventTriggerLabelSetIDContextData` | class | Exigences | CurrentLabelOverride:CachedLabel<PresentationLabelType>@0x10 |
| `EventTriggerRequirementCache` | class | Exigences | Empty:EventTriggerRequirementCache@0x0 ; EmptyEventList:List<UnitStateEvent>@0x8 ; MaxEntityState:EntityState@0x10 ; StateTransitionBitShift:byte@0x14 ; _noRequirementEvents:List<UnitStateEvent>@0x10 ; _labelEvents:List<UnitStateEvent>@0x18 ; _hitEvents:List<UnitStateEvent>@0x20 ; _assetCreationEvents:List<UnitStateEvent>@0x28 ; _armyColorChangedEvents:List<UnitStateEvent>@0x30 ; _interactionEvents:List<UnitStateEvent>@0x38 ; _streakEvents:List<UnitStateEvent>@0x40 ; _eventsByEntityState:SparseDataSet<List`1<UnitStateEvent>>@0x48 ; _eventsByEntityStateTransitions:SparseDataSet<List`1<UnitStateEvent>>@0x50 ; _immutable:bool@0x58 |
| `FromToStateRequirement` | class | Exigences | From:EntityState@0x10 ; To:EntityState@0x14 |
| `HitEventRequirement` | class | Exigences | AttackRequirement:IntKey<EventRequirementElement>@0x10 |
| `InteractionEventRequirement` | class | Exigences | Interaction:InteractionType@0x10 |
| `LabelFilterPrereq` | class | Exigences | LabelFilter:LabelFilter@0x10 ; PresentationLabelFilter:PresentationLabelFilter@0x18 |
| `MonitorRequirementContextData` | class | Exigences | EventRequirement:IEventRequirementMonitor@0x10 |
| `Prerequisite` | class | Exigences | _requiredFilter:LabelFilter@0x10 ; _techBuilding:TechBuilding@0x18 ; _techTier:TechTier@0x1C |
| `RequirementContextData` | class | Exigences | EventRequirement:IEventRequirementMonitor@0x10 |
| `RequirementList` | class | Exigences | Requirements:EventRequirementConditional[]@0x10 |
| `StateLabelRequirement` | class | Exigences | Prereq:EntityStatePrereq@0x10 ; PresentationLabelFilter:PresentationLabelFilter@0x18 |
| `TechRequirement` | struct | Exigences | Building:TechBuilding@0x0 ; Tier:TechTier@0x4 ; AbilityGroup:AbilityGroup@0x8 ; AbilityButton:AbilityButton@0x10 |
| `ToStateRequirement` | class | Exigences | State:EntityState@0x10 |
| `TooltipRequirement` | class | Exigences | _techText:TMP_Text@0x20 ; _hotkeyText:TMP_Text@0x28 ; _techImage:Image@0x30 ; _requirementsContent:GameObject@0x38 |
| `ActiveQuestsFilter` | class | Filtres de quete | _tailoredUXManager:TailoredUXManager@0x10 |
| `AllQuestsFilter` | class | Filtres de quete | — |
| `CompletedQuestsFilter` | struct | Filtres de quete | — |
| `CurrentQuestsFilter` | struct | Filtres de quete | — |
| `QuestFilterManager` | class | Filtres de quete | _allQuestsFilter:AllQuestsFilter@0x10 ; _currentQuestsFilter:CurrentQuestsFilter@0x18 ; _completedQuestsFilter:CompletedQuestsFilter@0x19 ; _activeQuestsFilter:ActiveQuestsFilter@0x20 ; _tailoredUXManager:TailoredUXManager@0x28 |
| `QuestFilterType` | enum | Filtres de quete | — |
| `CallbackEventLabel` | struct | Labels et caches | EventName:string@0x0 ; Timing:float@0x8 ; PresentationLabel:IntKey<PresentationLabel>@0xC ; ArgumentRef:PersistentArgument@0x10 ; SerializedData:Serializable@0x18 ; EventIndex:int@0x20 |
| `CosmeticSlotLabel` | class | Labels et caches | Name:string@0x18 |
| `CosmeticSlotLabelFilter` | class | Labels et caches | — |
| `CosmeticSlotLabelTable` | class | Labels et caches | — |
| `EntityLabel` | class | Labels et caches | _name:string@0x18 ; ShowDmgMods:bool@0x20 ; _modifierDisplay:IDamageModifierDisplay@0x28 |
| `EntityLabelTable` | class | Labels et caches | — |
| `EventCollectionLabel` | class | Labels et caches | Name:string@0x18 |
| `EventCollectionLabelFilter` | class | Labels et caches | — |
| `EventCollectionLabelTable` | class | Labels et caches | — |
| `GenericLabelFilter` | class | Labels et caches | RequiredLabels:IntKey<TElement>[]@0x0 ; ExcludedLabels:IntKey<TElement>[]@0x0 ; _requiredLabelSet:IReadOnlySparseSet@0x0 ; _excludedLabelSet:IReadOnlySparseSet@0x0 |
| `IntStreakTarget` | struct | Labels et caches | Target:int@0x0 ; EqualityOperator:EqualityOperator@0x4 ; LogicOperator:LogicOperator@0x8 |
| `LabelFilter` | class | Labels et caches | — |
| `MenuUIState` | class | Labels et caches | ScreenName:UI@0x10 ; StateLabelIntKey:IntKey<MenuUIStateLabel>@0x14 ; CanTrigger:bool@0x18 ; LastTriggeredUTCTime:DateTime@0x20 ; <ScreenSignalStream>k__BackingField:SignalStream@0x28 |
| `MenuUIStateLabel` | class | Labels et caches | Name:string@0x18 |
| `MenuUIStateTable` | class | Labels et caches | — |
| `PresentationLabel` | class | Labels et caches | _name:string@0x18 |
| `PresentationLabelCache` | class | Labels et caches | _lastSyncedSetCount:int@0x10 ; _simToPresSetMap:List<Int32>@0x18 ; _workingLabelSet:SparseSet@0x20 ; _simPresentationLabelsCache:LabelSetCache<SimPresentationLabelType>@0x28 ; _presentationLabelsCache:LabelSetCache<PresentationLabelType>@0x30 ; _algebraComparer:LabelSetAlgebraComaprer@0x38 ; _setAlgebra:List<LabelSetAlgebra>@0x40 |
| `PresentationLabelCacheUpdateEventArgs` | struct | Labels et caches | <Type>k__BackingField:uint@0x0 ; <LabelBuffer>k__BackingField:Byte[]@0x8 |
| `PresentationLabelFilter` | class | Labels et caches | — |
| `PresentationLabelTable` | class | Labels et caches | — |
| `SimPresentationLabelType` | struct | Labels et caches | — |
| `StreakData` | class | Labels et caches | _streak:int@0x10 ; _lastTrigger:float@0x14 ; _coolDownTime:float@0x18 |
| `TransformLabel` | class | Labels et caches | Name:string@0x18 |
| `TransformLabelComponent` | class | Labels et caches | Label:IntKey<TransformLabel>@0x20 |
| `TransformLabelTable` | class | Labels et caches | — |
| `UnitTypeLabelFilter` | class | Labels et caches | — |

---

## 4. Groupes de service

| Groupe | Types | Fiche |
|---|---:|---|
| Contrat | 19 | [services/01_contrat.md](services/01_contrat.md) |
| Conditions | 55 | [services/02_conditions.md](services/02_conditions.md) |
| Exigences | 25 | [services/03_exigences.md](services/03_exigences.md) |
| Labels et caches | 27 | [services/04_labels_et_caches.md](services/04_labels_et_caches.md) |
| Filtres de quête | 6 | [services/05_filtres_quete.md](services/05_filtres_quete.md) |
| Filtres de secteur (labels) | 3 | [services/04_labels_et_caches.md](services/04_labels_et_caches.md) |
| Énumérateurs et valeurs | — | inclus ci-dessus |
| **Total** | **135** | |

> La fiche [`services/06_recapitulatif.md`](services/06_recapitulatif.md)
> vérifie que la somme couvre les 135 types.

---

## 5. Points de repère (champs)

| Type | Champs clés | Offsets |
|---|---|---|
| `Condition` | `LogicOperator` | `0x10` |
| `GroupCondition` | `Conditions` (`Condition[]`) | `0x18` |
| `NotCondition` | `Condition` (`Condition[]`) | `0x18` |
| `EventRequirementElement` | `Name` / `Requirement` (`IEventRequirement`) / `Conditions` (`Condition[]`) | `0x18` / `0x20` / `0x28` |
| `EventRequirementConditional` | `EventRequirementFromTable` / `CustomRequirement` / `LogicOperator` | `0x10` / `0x18` / `0x20` |
| `StateLabelRequirement` | `Prereq` / `PresentationLabelFilter` | `0x10` / `0x18` |
| `FromToStateRequirement` | `From` / `To` | `0x10` / `0x14` |
| `ToStateRequirement` | `State` | `0x10` |
| `EntityStatePrereq` | `AnyState` / `From` / `State` / `LabelFilter` | `0x10` / `0x14` / `0x18` / `0x20` |
| `LabelFilterPrereq` | `LabelFilter` / `PresentationLabelFilter` | `0x10` / `0x18` |
| `GenericLabelFilter<T>` | `RequiredLabels` / `ExcludedLabels` | (générique) |
| `FundCondition` | `PrimeFund` / `SecondaryFund` (`RangeCheckInt`) | `0x18` / `0x20` |
| `GameTimeCondition` | `TimeRange` (`RangeCheckInt`) | `0x18` |
| `SupplyCondition` | `SupplyPercent` (`RangeCheckFloat`) | `0x18` |
| `TotalOfUnitTypeInPlay` | `ArmyId` / `UnitType` / `Filter` / `RequiredCountNumber` | `0x18` / `0x1C` / `0x20` / `0x28` |
| `PresentationLabelCache` | `_simToPresSetMap` / `_workingLabelSet` / `_simPresentationLabelsCache` / `_presentationLabelsCache` / `_setAlgebra` | `0x18` / `0x20` / `0x28` / `0x30` / `0x40` |

---

## 6. Voir aussi

- [`09_contrat_conditions.md`](09_contrat_conditions.md)
- [`10_conditions_par_domaine.md`](10_conditions_par_domaine.md)
- [`services/README.md`](services/README.md)
