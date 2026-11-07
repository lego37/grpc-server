# 01 — Cartographie de la stack

**Rôle** : inventaire des **119 types**, des enums, des **207 assets** et des
**4 graphes** du domaine.

---

## 1. Enums (valeurs prouvées)

### 1.1 `ObjectiveStatus`

| Valeur | Nom | Sens |
|---:|---|---|
| 0 | `Pending` | objectif actif |
| 1 | `DependencyFailed` | dépendance non remplie |
| 2 | `CanSkip` | peut être passé |
| 3 | `Complete` | terminé |

### 1.2 `AbilityButtonMapping`

`None = -1`, `Q=0`, `W=1`, `E=2`, `R=3`, `A=4`, `S=5`, `D=6`, `F=7`, `Z=8`,
`X=9`, `C=10`, `V=11`.

### 1.3 `MainMenuButtonEnum`

`ProvingGrounds=0`, `Loadout=1`, `PracticeVAI=2`.

### 1.4 `TutorialTipHighlightElement`

`None=0`, `CommandButton=1`, `BuildExpansion=2`, `UpgradeFoundry=3`,
`UpgradeStarForge=4`, `BuildMenu=5`, `SelectAllArmy=6`, `ResourcePanel=7`.

### 1.5 `TutorialTipPosition`

`Top=0`, `Middle=1`, `Bottom=2`.

### 1.6 `UICounterSquareEnum` (`[Flags]`)

`None=0`, `SmallAntiBig=1`, `BigSplash=2`, `SplashSmall=4`, `AntiBigBig=8`.

### 1.7 `TargetPopupUITypeEnum`

`TargetingAbility=0`, `Conditional=1`.

### 1.8 `DeckRecommendationUIEnum`

`EntranceButton=0`, `DeckContainer=1`.

### 1.9 `HighlightTarget` (imbriqué dans `HighlightDeckEdit`)

`UnitSlot=0`, `AbilitySlot=1`, `PracticeButton=2`, `BackButton=3`, `None=4`.

### 1.10 `HighlightArrowDirection` (imbriqué dans `ObjectiveUIController`)

`None=0`, `LeftSide_LeftArrow=1`, `LeftSide_RightArrow=2`,
`RightSide_LeftArrow=3`, `RightSide_RightArrow=4`.

---

## 2. Assets (207)

| Classe | `fileID` | Assets | Exemples |
|---|---|---:|---|
| `ObjectiveDefinition` | `868490889` | **136** | `0_AttackFailure`, `10_BuildAnArmy_1_BigArmy_SelectHQ` |
| `DynamicTutorialTipDefinition` | `501694324` | **26** | `PG00_Tip_Expand`, `PG01_Tip_Build_Butterfly` |
| `MenuObjectiveStepDefinition` | `-444890791` | **22** | `DeckEdit_GuardianShield_01_UnitSlotStep` |
| `DynamicTutorialTipGroupDefinition` | `579520227` | **16** | `PG00_Tip_01`, `PG00_Tip_01_1v1` |
| `ProvingGroundsDefinition` | `-569478085` | **2** | `ProvingGroundsDefinition`, `...TestGroup` |
| `OpponentObjectiveDefinition` | `-1104367014` | **1** | `2_8_OpponentBuildCounter` |
| `MissionDefinition` | `1070452320` | **1** | `DefaultFTUETutorialMission` |
| `ObjectiveController` | `1646351328` | **1** | `RGame/Content/FTUE/ObjectiveController` |
| **StateGraph** (FTUE/menu) | — | **2** | `FTUEtutorial`, `MainMenuTutorial` |
| **Total** | | **207** | |

Preuve : `_objectives_assets.py` (par **fileID + GUID**).

> Les deux StateGraph ont le **même fileID** `-1457404357` que la classe
> `OpponentObjectiveDefinition`, mais un GUID VisualScripting : ne pas les
> compter comme des objectifs adverses.

---

## 3. Graphes

| Asset | Type | Contenu |
|---|---|---|
| `FTUEtutorial` | **StateGraph** | 3 états, 3 transitions (`Tutorial1`, `Tutorial2`) |
| `MainMenuTutorial` | **StateGraph** | 6 états, 10 transitions |
| `AttackMissionCommon` | Macro | 40 éléments, 15 unités (dont 2 `ConditionCheck`) |
| `ObjectiveStage` | Macro | 52 éléments, 18 unités (`EnterObjective`, `ObjectiveUpdateNode`, `ExitObjective`) |

Détails : [`10_assets_et_graphes.md`](10_assets_et_graphes.md) et
[`annexes/graphes.md`](annexes/graphes.md).

---

## 4. Les 119 types

| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `AbilityButtonMapping` | enum | Enum | ÔÇö |
| `ArmyBuildExpansion` | class | Unite de graphe | <ArmyId>k__BackingField:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `ArmyTechUp` | class | Unite de graphe | <ArmyId>k__BackingField:ValueInput@0x90 ; <TechUpAbility>k__BackingField:ValueInput@0x98 ; <Enter>k__BackingField:ControlInput@0xA0 ; <Exit>k__BackingField:ControlOutput@0xA8 |
| `AttackMoveArmyToMarker` | class | Unite de graphe | <MapMarker>k__BackingField:ValueInput@0x90 ; <ArmyId>k__BackingField:ValueInput@0x98 ; <PerspectiveArmyId>k__BackingField:ValueInput@0xA0 ; <Enter>k__BackingField:ControlInput@0xA8 ; <Exit>k__BackingField:ControlOutput@0xB0 |
| `AttackMoveLastProducedUnitsToMarker` | class | Unite de graphe | <TargetMapMarker>k__BackingField:ValueInput@0x90 ; <ArmyId>k__BackingField:ValueInput@0x98 ; <PerspectiveArmyId>k__BackingField:ValueInput@0xA0 ; <Enter>k__BackingField:ControlInput@0xA8 ; <Exit>k__BackingField:ControlOutput@0xB0 |
| `CameraToMapMarker` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:CameraToMapMarker@0x28 ; <objectiveOwner>5__2:ObjectiveOwner@0x30 ; <MapMarker>k__BackingField:ValueInput@0xA0 |
| `CleanUpHistory` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:CleanUpHistory@0x28 ; <cleanUptask>5__2:bool@0x30 ; <cleanUpStats>5__3:bool@0x31 ; <objectiveOwner>5__4:ObjectiveOwner@0x38 ; <CleanUpTask>k__BackingField:ValueInput@0xA0 ; <CleanUpStats>k__BackingField:ValueInput@0xA8 ; <Seconds>k__BackingField:ValueInput@0xB0 |
| `CleanUpStats` | class | Unite de graphe | <StatsType>k__BackingField:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `ConditionCheck` | class | Unite de graphe | ObjectiveDefinition:ValueInput@0x90 ; <DefaultBehavior>k__BackingField:ValueInput@0x98 ; <Result>k__BackingField:ValueOutput@0xA0 ; <Enter>k__BackingField:ControlInput@0xA8 ; <Exit>k__BackingField:ControlOutput@0xB0 ; _checkResult:bool@0xB8 |
| `ConditionPrewarm` | class | Unite de graphe | ObjectiveDefinition:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `ConditionalExectuable` | class | Condition | MetaID:ObjectiveMetaID@0x10 ; ExecutableMetaList:IExectuableMeta[]@0x18 ; Conditions:Condition[]@0x20 |
| `CounterUIController` | class | UI | HighlightSmallAntiBig:GameObject@0x20 ; HighlightBigSplash:GameObject@0x28 ; HighlightSplashSmall:GameObject@0x30 ; HighlightAntiBigBig:GameObject@0x38 |
| `CurrentOutOfRequired` | class | Unite de graphe | CurrentValue:float@0x10 ; RequiredValue:float@0x14 |
| `DeckRecommendationUIEnum` | enum | Enum | ÔÇö |
| `DestroyGameObject` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:DestroyGameObject@0x28 ; Instance:ValueInput@0xA0 |
| `DynamicObjectiveDefinition` | class | Definition | Cadence:CadenceRules@0x18 ; TriggerConditions:Condition[]@0x20 ; Objectives:ObjectiveDefinition[]@0x28 |
| `DynamicTutorialTipDefinition` | class | Definition | TriggerConditions:Condition[]@0x18 ; Objectives:ObjectiveDefinition@0x20 |
| `DynamicTutorialTipGroupDefinition` | class | Definition | TriggerConditions:Condition[]@0x18 ; TutorialTips:DynamicTutorialTipDefinition[]@0x20 ; CompletionCondition:Condition[]@0x28 |
| `EndMainMenuTutorial` | class | Unite de graphe | <Enter>k__BackingField:ControlInput@0x90 ; <Exit>k__BackingField:ControlOutput@0x98 |
| `EnterObjective` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:EnterObjective@0x28 ; <objectiveOwner>5__2:ObjectiveOwner@0x30 ; ObjectiveDefinition:ValueInput@0xA0 ; Status:ValueOutput@0xA8 ; ShouldShowPointer:ValueOutput@0xB0 ; _result:ObjectiveStatus@0xB8 ; _shouldShowPointer:bool@0xBC |
| `EnterOpponentObjective` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:EnterOpponentObjective@0x28 ; <objectiveOwner>5__2:ObjectiveOwner@0x30 ; OpponentObjectiveDef:ValueInput@0xA0 ; Status:ValueOutput@0xA8 ; ShouldShowPointer:ValueOutput@0xB0 ; SpawnLocation:ValueOutput@0xB8 ; UnitsToProduce:ValueOutput@0xC0 ; ShouldAttackLocation:ValueOutput@0xC8 ; AttackLocation:ValueOutput@0xD0 ; _result:ObjectiveStatus@0xD8 ; _shouldShowPointer:bool@0xDC ; _spawnLocation:MapMarkerDef@0xE0 ; _unitsToProduce:UnitTypeProductionDef[]@0xE8 ; _shouldAttackLocation:bool@0xF0 ; _attackLocation:MapMarkerDef@0xF8 |
| `ExitObjective` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:ExitObjective@0x28 ; Status:ValueInput@0xA0 ; _result:ObjectiveStatus@0xA8 |
| `ExtractProductionUnit` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:ExtractProductionUnit@0x28 ; UnitToProduce:ValueInput@0xA0 ; UnitDefinition:ValueOutput@0xA8 ; UnitCount:ValueOutput@0xB0 ; _unitDefinition:UnitDefinition@0xB8 ; _unitCount:uint@0xC0 |
| `FindAbilityButton` | class | Unite de graphe | <Ability>k__BackingField:ValueInput@0x90 ; <AbilityButtonAction>k__BackingField:ValueOutput@0x98 ; <UITransform>k__BackingField:ValueOutput@0xA0 ; <Enter>k__BackingField:ControlInput@0xA8 ; <Exit>k__BackingField:ControlOutput@0xB0 ; _abilityButton:AbilityButtonAction@0xB8 |
| `FindBuildUnitButton` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:FindBuildUnitButton@0x20 ; Unit:ValueInput@0xA0 ; UITransform:ValueOutput@0xA8 |
| `FloatingKeyboardKeyModel` | class | UI | <KeyControlPath>k__BackingField:string@0x10 |
| `FloatingKeyboardKeyVM` | class | UI | _keyControlPath:string@0x58 ; KeyControlPath:string@0x60 ; _highLight:GameObject@0x68 ; _displayName:string@0x70 |
| `FocusFirePopupUI` | class | UI | UnitId:uint@0x10 ; CommandCache:SimCommandCache@0x14 ; HasEngagedTarget:bool@0x1C ; TempMarker:bool@0x1D ; AbilityId:uint@0x0 ; Target:uint@0x4 ; _unitsInvolved:Dictionary<UInt32, InvolvedUnitCache>@0xA0 ; _refAbility:IntKey<Ability>@0xA8 ; _unitIdRemoveCache:List<UInt32>@0xB0 |
| `FocusFirePopupUITrigger` | class | UI | ReferenceAbility:IntKey<Ability>@0x60 |
| `FocusLastUnit` | class | Unite de graphe | UnitType:IntKey<UnitType>@0x10 ; SmoothPan:bool@0x14 |
| `FocusOnLocation` | class | Unite de graphe | MapMarker:MapMarkerDef@0x10 ; SmoothPan:bool@0x18 |
| `GuardianShieldPopupUI` | class | UI | ÔÇö |
| `GuardianShieldPopupUITrigger` | class | UI | _hqId:uint@0x60 ; _unitInDeck:bool@0x64 |
| `HideCounterSquare` | class | Unite de graphe | <Enter>k__BackingField:ControlInput@0x90 ; <Exit>k__BackingField:ControlOutput@0x98 |
| `HighlightAbilityFromUnitSelect` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:HighlightAbilityFromUnitSelect@0x20 ; flow:Flow@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; <abilityStepDef>5__3:MenuObjectiveStepDefinition@0x38 ; <selectUnit>5__4:SelectDeckUnitVM@0x40 ; <waitTime>5__5:float@0x48 ; <currentTime>5__6:DateTime@0x50 ; <UnitType>k__BackingField:ValueInput@0xA0 ; <AbilityStepDefinition>k__BackingField:ValueInput@0xA8 ; <WaitTime>k__BackingField:ValueInput@0xB0 ; <Success>k__BackingField:ValueOutput@0xB8 ; <BackToUnitSelect>k__BackingField:ValueOutput@0xC0 ; <TargetUnitEquipped>k__BackingField:ValueOutput@0xC8 ; _success:bool@0xD0 ; _backToUnitSelect:bool@0xD1 ; _onSelectUnitScreen:bool@0xD2 ; _targetUnitEquipped:bool@0xD3 ; _unitType:IntKey<UnitType>@0xD4 ; _abilityHighlighter:UIObject@0xD8 |
| `HighlightArrowDirection` | enum | Enum | indexContext:int@0x10 ; <>4__this:ObjectiveUIController@0x18 ; FaderContainer:UIContainer@0x20 ; _highlighter:HighlightStyles@0x28 ; PointerContainer:UIContainer@0x30 ; _pointerLineRenderer:UILineRenderer@0x38 ; _originalLines:Vector2[]@0x40 ; _tweenGoalLines:Vector2[]@0x48 ; _elementFlag:UIElementFlag@0x50 ; _enableFader:bool@0x58 ; UIOnLocationRoot:UIContainer@0x60 ; ObjectiveBox:UIContainer@0x68 ; ObjectiveRefreshAnimation:ReactorController@0x70 ; Title:TextMeshProUGUI@0x78 ; Pointer:RectTransform@0x80 ; TaskPrefab:AssetReference@0x88 ; TaskStackTarget:RectTransform@0x90 ; ReadyButton:UIButton@0x98 ; ReadyAcknowledged:Action@0xA0 ; Director:PlayableDirector@0xA8 ; CounterUI:GameObject@0xB0 ; _counterUIController:CounterUIController@0xB8 ; ResourceUIHighlight:GameObject@0xC0 ; HighlightArrowLeftLeft:GameObject@0xC8 ; HighlightArrowLeftRight:GameObject@0xD0 ; HighlightArrowRightLeft:GameObject@0xD8 ; HighlightArrowRightRight:GameObject@0xE0 ; TutorialTipController:UITutorialTipController@0xE8 ; _forceHideElements:bool@0xF0 ; UIIndicator:UIDirectionalIndicator@0xF8 ; _pointerLineSequence:Sequence@0x100 ; _highlightArrowDirection:HighlightArrowDirection@0x108 |
| `HighlightCounterSquare` | class | Unite de graphe | <SmallVsAntiBig>k__BackingField:ValueInput@0x90 ; <BigVsSplash>k__BackingField:ValueInput@0x98 ; <SplashVsSmall>k__BackingField:ValueInput@0xA0 ; <AntiBigVsBig>k__BackingField:ValueInput@0xA8 ; <Enter>k__BackingField:ControlInput@0xB0 ; <Exit>k__BackingField:ControlOutput@0xB8 |
| `HighlightDeckAbilitySlot` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:HighlightDeckAbilitySlot@0x20 ; flow:Flow@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; <editDeck>5__3:EditDeckVM@0x38 ; <definition>5__4:MenuObjectiveStepDefinition@0x40 ; <dragDefinition>5__5:MenuObjectiveStepDefinition@0x48 ; <abilitySlot>5__6:int@0x50 ; <newSlot>5__7:int@0x54 ; <newSlotTransform>5__8:RectTransform@0x58 ; <targetSlotTransform>5__9:RectTransform@0x60 ; <Ability>k__BackingField:ValueInput@0xA0 ; <StepDefinition>k__BackingField:ValueInput@0xA8 ; <DragStepDefinition>k__BackingField:ValueInput@0xB0 ; <Success>k__BackingField:ValueOutput@0xB8 ; _highlighter:UIObject@0xC0 ; _highlighterNoText:UIObject@0xC8 ; _success:bool@0xD0 ; _deckChanged:bool@0xD1 ; _screenChanged:bool@0xD2 ; _isDragging:bool@0xD3 |
| `HighlightDeckEdit` | class | Unite de graphe | <Target>k__BackingField:ValueInput@0x90 ; <Slot>k__BackingField:ValueInput@0x98 ; <StepDefinition>k__BackingField:ValueInput@0xA0 ; <Mandatory>k__BackingField:ValueInput@0xA8 ; <HighlighterInstance>k__BackingField:ValueOutput@0xB0 ; <Success>k__BackingField:ValueOutput@0xB8 ; _instance:UIObject@0xC0 ; _success:bool@0xC8 ; <Enter>k__BackingField:ControlInput@0xD0 ; <Exit>k__BackingField:ControlOutput@0xD8 |
| `HighlightDeckRecommendationUIElement` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:HighlightDeckRecommendationUIElement@0x20 ; flow:Flow@0x28 ; <HighlightTarget>k__BackingField:ValueInput@0xA0 ; <StepDefinition>k__BackingField:ValueInput@0xA8 ; <Mandatory>k__BackingField:ValueInput@0xB0 ; Instance:ValueOutput@0xB8 ; Success:ValueOutput@0xC0 ; _instance:UIObject@0xC8 ; _success:bool@0xD0 |
| `HighlightEquipFromUnitSelect` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:HighlightEquipFromUnitSelect@0x20 ; flow:Flow@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; <equipStepDef>5__3:MenuObjectiveStepDefinition@0x38 ; <selectUnit>5__4:SelectDeckUnitVM@0x40 ; <equipButton>5__5:SelectUnitEquipButtonAccessor@0x48 ; <UnitType>k__BackingField:ValueInput@0xA0 ; <EquipStepDefinition>k__BackingField:ValueInput@0xA8 ; <Mandatory>k__BackingField:ValueInput@0xB0 ; <Success>k__BackingField:ValueOutput@0xB8 ; <BackToUnitSelect>k__BackingField:ValueOutput@0xC0 ; _success:bool@0xC8 ; _backToUnitSelect:bool@0xC9 ; _onSelectUnitScreen:bool@0xCA ; _unitType:IntKey<UnitType>@0xCC ; _equipHighlighter:UIObject@0xD0 |
| `HighlightMainMenuButton` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:HighlightMainMenuButton@0x20 ; flow:Flow@0x28 ; <Button>k__BackingField:ValueInput@0xA0 ; <StepDefinition>k__BackingField:ValueInput@0xA8 ; <Mandatory>k__BackingField:ValueInput@0xB0 ; Instance:ValueOutput@0xB8 ; Success:ValueOutput@0xC0 ; _instance:UIObject@0xC8 ; _success:bool@0xD0 |
| `HighlightProvingGroundsReward` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:HighlightProvingGroundsReward@0x20 ; flow:Flow@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; <currentTime>5__3:DateTime@0x38 ; <waitTime>5__4:float@0x40 ; <WaitTime>k__BackingField:ValueInput@0xA0 ; <RewardHighlightDefinition>k__BackingField:ValueInput@0xA8 ; <BackHighlightDefinition>k__BackingField:ValueInput@0xB0 ; Success:ValueOutput@0xB8 ; _instance:UIObject@0xC0 ; _success:bool@0xC8 ; _onProvingGroundsScreen:bool@0xC9 |
| `HighlightResourcesUI` | class | Unite de graphe | <Visible>k__BackingField:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `HighlightStyles` | class | Unite de graphe | width:float@0x10 ; height:float@0x14 ; position:Vector3@0x18 ; _highLighterContainer:UIContainer@0x20 ; _activeHighlights:List<AsyncOperationHandle`1<GameObject>>@0x28 |
| `HighlightTarget` | enum | Enum | <Target>k__BackingField:ValueInput@0x90 ; <Slot>k__BackingField:ValueInput@0x98 ; <StepDefinition>k__BackingField:ValueInput@0xA0 ; <Mandatory>k__BackingField:ValueInput@0xA8 ; <HighlighterInstance>k__BackingField:ValueOutput@0xB0 ; <Success>k__BackingField:ValueOutput@0xB8 ; _instance:UIObject@0xC0 ; _success:bool@0xC8 ; <Enter>k__BackingField:ControlInput@0xD0 ; <Exit>k__BackingField:ControlOutput@0xD8 |
| `IContextValue` | interface | Interface | ÔÇö |
| `IExectuableMeta` | interface | Interface | ÔÇö |
| `IObjectiveContextProvider` | interface | Interface | ÔÇö |
| `IObjectiveController` | interface | Interface | ÔÇö |
| `IObjectiveMeta` | interface | Interface | ÔÇö |
| `InvolvedUnitCache` | class | Unite de graphe | UnitId:uint@0x10 ; CommandCache:SimCommandCache@0x14 ; HasEngagedTarget:bool@0x1C ; TempMarker:bool@0x1D ; AbilityId:uint@0x0 ; Target:uint@0x4 ; _unitsInvolved:Dictionary<UInt32, InvolvedUnitCache>@0xA0 ; _refAbility:IntKey<Ability>@0xA8 ; _unitIdRemoveCache:List<UInt32>@0xB0 |
| `LocStringArgsContextValue` | class | Contexte UI | Variables:List<KeyValuePair`2<String, IVariable>>@0x10 |
| `MainMenuButtonEnum` | enum | Enum | ÔÇö |
| `MarkFTUEFullyComplete` | class | Unite de graphe | ÔÇö |
| `MarkMainMenuTutorialComplete` | class | Unite de graphe | <TutorialFlag>k__BackingField:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `MenuObjectiveOwner` | class | Execution | _gameDeps:IGameDependenciesProvider@0x10 ; _menuDeps:IMenuDependenciesProvider@0x18 ; _controller:UIMenuTutorialController@0x20 ; _audioOwner:AudioOwner@0x28 ; _signalRouter:SignalRouter@0x30 ; _dynamicGameObject:HashSet<GameObject>@0x38 ; _dynamicUIObject:HashSet<UIObject>@0x40 ; _completedObjectiveMeta:HashSet<ObjectiveMetaID>@0x48 ; <EventOwnerId>k__BackingField:Id@0x50 ; _eventContext:EventContext@0x58 ; _focusInfo:UIFocusContextValues@0x60 ; _worldFocusInfo:WorldFocusContextValue@0x68 ; _floatingKeyboardInfo:UIFloatingKeyboardContextValue@0x70 ; _locStringArgsInfo:LocStringArgsContextValue@0x78 |
| `MenuObjectiveStepDefinition` | class | Definition | Highlighter:ShowUIObject@0x18 ; Text:LocalizedString@0x20 |
| `MissionDefinition` | class | Definition | GameMode:GameDataConverter@0x18 ; GameScene:GameSceneSO@0x20 ; MissionMusic:AssetReference@0x28 ; TaskCompleteSFX:AssetReference@0x30 ; TaskPendingColor:IntKey<ColorType>@0x38 ; TaskCompleteColor:IntKey<ColorType>@0x3C |
| `ObjectiveCanSkipEvent` | class | Evenement / meta | ExecutableMetaList:IExectuableMeta[]@0x10 |
| `ObjectiveCompleteEvent` | class | Evenement / meta | ExecutableMetaList:IExectuableMeta[]@0x10 |
| `ObjectiveController` | class | Execution | <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:ObjectiveController@0x18 ; gameDeps:IGameDependenciesProvider@0x20 ; menuDeps:IMenuDependenciesProvider@0x28 ; game:IGameInstance@0x30 ; <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:ObjectiveController@0x18 ; UIConvasController:AssetReference@0x18 ; MissionDef:MissionDefinition@0x20 ; _uiControllerHandle:AsyncOperationHandle<GameObject>@0x28 ; _taskCompleteSFX:AsyncOperationHandle<AudioContainer>@0x48 ; _musicPlaybackcontext:PlaybackContextHandle@0x68 ; _objectiveOwner:ObjectiveOwner@0x70 ; _gameDeps:IGameDependenciesProvider@0x78 ; _uiCamera:Camera@0x80 ; _stateMachine:StateMachine@0x88 ; _loadingFinished:bool@0x90 ; _processUpdateHandle:CoroutineHandle@0x94 ; BuildExpansionAbilityGroup:AbilityGroup@0x98 ; FTUEIntroAnnouncerEvent:IntKey<AlertEventRequirementElement>@0xA0 |
| `ObjectiveDefinition` | class | Definition | Title:LocalizedString@0x18 ; Description:LocalizedString@0x20 ; Dependency:ObjectiveDefinition@0x28 ; SkipIfObjectiveComplete:ObjectiveDefinition@0x30 ; CleanUpTaskHistory_OnEnter:bool@0x38 ; ShouldShowPointer:bool@0x39 ; MetaDataArray:IObjectiveMeta[]@0x40 ; Conditions:Condition[]@0x48 |
| `ObjectiveExtensions` | class | Execution | ÔÇö |
| `ObjectiveOnActivateEvent` | class | Evenement / meta | ExecutableMetaList:IExectuableMeta[]@0x10 |
| `ObjectiveOnExitEvent` | class | Evenement / meta | ExecutableMetaList:IExectuableMeta[]@0x10 |
| `ObjectiveOwner` | class | Execution | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:ObjectiveOwner@0x20 ; instant:bool@0x28 ; <>7__wrap1:Enumerator<ObjectiveDefinition, AsyncOperationHandle<GameObject>>@0x30 ; <objective>5__3:KeyValuePair<ObjectiveDefinition, AsyncOperationHandle`1<GameObject>>@0x70 ; <animation>5__4:UIContainer@0x98 ; <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:ObjectiveOwner@0x20 ; <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:ObjectiveOwner@0x20 ; exitingStatus:ObjectiveStatus@0x28 ; skip:bool@0x2C ; <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:ObjectiveOwner@0x20 ; <taskhandle>5__2:AsyncOperationHandle<GameObject>@0x28 ; <titleLocHandle>5__3:AsyncOperationHandle<String>@0x48 ; <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:ObjectiveOwner@0x20 ; <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:ObjectiveOwner@0x18 ; <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:ObjectiveOwner@0x20 ; <descLocHandle>5__2:AsyncOperationHandle<String>@0x28 ; <uicontainer>5__3:UIContainer@0x48 ; <tmpText>5__4:TMP_Text@0x50 ; <altDescLocHandle>5__5:AsyncOperationHandle<String>@0x58 ; _deps:IGameDependenciesProvider@0x10 ; _objectiveController:IObjectiveController@0x18 ; _objectiveUIController:ObjectiveUIController@0x20 ; _objectiveRuntimeData:Dictionary<ObjectiveDefinition, ObjectiveRuntimeData>@0x28 ; _objectiveHistory:Dictionary<ObjectiveDefinition, AsyncOperationHandle`1<GameObject>>@0x30 ; _activeObjective:ObjectiveDefinition@0x38 ; _audioOwner:AudioOwner@0x40 ; _rangePreview:AsyncOperationHandle<GameObject>@0x48 ; _hoverObject:AsyncOperationHandle<GameObject>@0x68 ; _uiOnLocation:AsyncOperationHandle<GameObject>@0x88 ; _titleHandle:string@0xA8 ; _descHandle:string@0xB0 ; _onEnterSimFrame:int@0xB8 ; _showRangePreview:bool@0xBC ; _activeAbilityCaster:IAbilityCaster@0xC0 ; _uiCamera:Camera@0xC8 ; _signalRouter:SignalRouter@0xD0 ; _gameMode:GameMode@0xD8 ; _eventHandleManager:EventHandleManager@0xE0 ; _dynamicGameObject:HashSet<GameObject>@0xE8 ; _completedObjectiveMeta:HashSet<ObjectiveMetaID>@0xF0 ; _readyToStartHandle:CoroutineHandle@0xF8 ; <EventOwnerId>k__BackingField:Id@0xFC ; _eventContext:EventContext@0x100 ; _focusInfo:UIFocusContextValues@0x108 ; _worldFocusInfo:WorldFocusContextValue@0x110 ; _floatingKeyboardInfo:UIFloatingKeyboardContextValue@0x118 ; _locStringArgsInfo:LocStringArgsContextValue@0x120 |
| `ObjectiveRuntimeData` | class | Execution | EntryCount:int@0x10 |
| `ObjectiveSkippedEvent` | class | Evenement / meta | ExecutableMetaList:IExectuableMeta[]@0x10 |
| `ObjectiveStartEvent` | class | Evenement / meta | ExecutableMetaList:IExectuableMeta[]@0x10 |
| `ObjectiveStatus` | enum | Enum | ÔÇö |
| `ObjectiveTaskExtension` | class | Execution | ÔÇö |
| `ObjectiveUIController` | class | UI | indexContext:int@0x10 ; <>4__this:ObjectiveUIController@0x18 ; FaderContainer:UIContainer@0x20 ; _highlighter:HighlightStyles@0x28 ; PointerContainer:UIContainer@0x30 ; _pointerLineRenderer:UILineRenderer@0x38 ; _originalLines:Vector2[]@0x40 ; _tweenGoalLines:Vector2[]@0x48 ; _elementFlag:UIElementFlag@0x50 ; _enableFader:bool@0x58 ; UIOnLocationRoot:UIContainer@0x60 ; ObjectiveBox:UIContainer@0x68 ; ObjectiveRefreshAnimation:ReactorController@0x70 ; Title:TextMeshProUGUI@0x78 ; Pointer:RectTransform@0x80 ; TaskPrefab:AssetReference@0x88 ; TaskStackTarget:RectTransform@0x90 ; ReadyButton:UIButton@0x98 ; ReadyAcknowledged:Action@0xA0 ; Director:PlayableDirector@0xA8 ; CounterUI:GameObject@0xB0 ; _counterUIController:CounterUIController@0xB8 ; ResourceUIHighlight:GameObject@0xC0 ; HighlightArrowLeftLeft:GameObject@0xC8 ; HighlightArrowLeftRight:GameObject@0xD0 ; HighlightArrowRightLeft:GameObject@0xD8 ; HighlightArrowRightRight:GameObject@0xE0 ; TutorialTipController:UITutorialTipController@0xE8 ; _forceHideElements:bool@0xF0 ; UIIndicator:UIDirectionalIndicator@0xF8 ; _pointerLineSequence:Sequence@0x100 ; _highlightArrowDirection:HighlightArrowDirection@0x108 |
| `ObjectiveUpdateNode` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:ObjectiveUpdateNode@0x20 ; flow:Flow@0x28 ; <complete>5__2:bool@0x30 ; <Status>k__BackingField:ValueOutput@0xA0 ; _objectiveOwner:ObjectiveOwner@0xA8 ; _result:ObjectiveStatus@0xB0 |
| `OpponentObjectiveDefinition` | class | Definition | UnitType:UnitDefinition@0x0 ; UnitCount:uint@0x8 ; SpawnLocation:MapMarkerDef@0x50 ; UnitsToProduce:UnitTypeProductionDef[]@0x58 ; ShouldUnitsAttackLocation:bool@0x60 ; AttackLocation:MapMarkerDef@0x68 |
| `PlayAudio` | class | Unite de graphe | VoiceOver:AudioContainer@0x10 ; AudioChannel:AudioChannelType@0x18 ; SoundEventType:SoundEventType@0x1C |
| `PlayAudioContainer` | class | Unite de graphe | AudioContainer:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `RGameObjectiveUIController` | class | UI | _gameDeps:IGameDependenciesProvider@0x110 ; IntroAudioContainerSource:AudioContainerSourceComponent@0x118 ; UIFloatingKeyboardDisplay:UIFloatingKeyboardDisplay@0x120 |
| `ReleasePopup` | class | UI | _instance:AsyncOperationHandle<GameObject>@0x10 ; _updatePosition:CoroutineHandle@0x30 ; _worldCamera:Camera@0x38 ; _uiCamera:Camera@0x40 ; _follow:Transform@0x48 ; _rectTransform:RectTransform@0x50 ; _definition:TargetPopupUIDefinition@0x58 ; _popupText:UIMenuTutorialText@0x60 |
| `SelectUnitFromUnitSelect` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; <>4__this:SelectUnitFromUnitSelect@0x20 ; flow:Flow@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; <selectUnit>5__3:SelectDeckUnitVM@0x38 ; <unitStepDef>5__4:MenuObjectiveStepDefinition@0x40 ; <transform>5__5:RectTransform@0x48 ; <UnitType>k__BackingField:ValueInput@0xA0 ; <UnitStepDefinition>k__BackingField:ValueInput@0xA8 ; <Mandatory>k__BackingField:ValueInput@0xB0 ; <Success>k__BackingField:ValueOutput@0xB8 ; _success:bool@0xC0 ; _onSelectUnitScreen:bool@0xC1 ; _unitType:IntKey<UnitType>@0xC4 ; _unitHighlighter:UIObject@0xC8 |
| `SetAbilityButtonStateOverrides` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:SetAbilityButtonStateOverrides@0x28 ; <AbilityButtonAction>k__BackingField:ValueInput@0xA0 ; <StateOverrides>k__BackingField:ValueInput@0xA8 |
| `SetAllowRangePreview` | class | Unite de graphe | AllowRangePreview:bool@0x10 |
| `SetArmyResources` | class | Unite de graphe | <Primary>k__BackingField:ValueInput@0x90 ; <Secondary>k__BackingField:ValueInput@0x98 ; <ArmyId>k__BackingField:ValueInput@0xA0 ; <Enter>k__BackingField:ControlInput@0xA8 ; <Exit>k__BackingField:ControlOutput@0xB0 |
| `SetRallyPoint` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:SetRallyPoint@0x28 ; <MapMarker>k__BackingField:ValueInput@0xA0 ; <AsArmyId>k__BackingField:ValueInput@0xA8 |
| `SetTrackUnitsProduced` | class | Unite de graphe | <Enable>k__BackingField:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `ShowFloatingKeyboardState` | class | UI | <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:WaitForInputState@0x18 ; _countdownHandle:CoroutineHandle@0x20 ; _fsm:FSM<UIFloatingKeyboardDisplay>@0x38 ; _waitForInputState:WaitForInputState@0x40 ; _showFloatingKeyboardState:ShowFloatingKeyboardState@0x48 ; _inputKeyAction:InputActionReference@0x50 ; _displayKeyVMs:FloatingKeyboardKeyVM[]@0x58 ; _countdownTime:float@0x60 |
| `SimCommandCache` | struct | Unite de graphe | UnitId:uint@0x10 ; CommandCache:SimCommandCache@0x14 ; HasEngagedTarget:bool@0x1C ; TempMarker:bool@0x1D ; AbilityId:uint@0x0 ; Target:uint@0x4 ; _unitsInvolved:Dictionary<UInt32, InvolvedUnitCache>@0xA0 ; _refAbility:IntKey<Ability>@0xA8 ; _unitIdRemoveCache:List<UInt32>@0xB0 |
| `SpawnUIGameObject` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:SpawnUIGameObject@0x28 ; GameObject:ValueInput@0xA0 ; FocusOn:ValueInput@0xA8 ; Instance:ValueOutput@0xB0 ; _instance:GameObject@0xB8 |
| `SpawnUnitTypeOnMarker` | class | Unite de graphe | <MapMarker>k__BackingField:ValueInput@0x90 ; <UnitDefinition>k__BackingField:ValueInput@0x98 ; <Count>k__BackingField:ValueInput@0xA0 ; <SpawnAsArmyId>k__BackingField:ValueInput@0xA8 ; <Enter>k__BackingField:ControlInput@0xB0 ; <Exit>k__BackingField:ControlOutput@0xB8 |
| `TargetPopupUIDefinition` | class | Definition | TargetType:TargetPopupUITypeEnum@0x10 ; Conditions:Condition[]@0x18 ; TargetingAbilityGroup:AbilityGroup[]@0x20 ; IsTargetLocation:bool@0x28 ; LocationMarker:MapMarkerDef@0x30 ; LocationRadius:float@0x38 ; ArmyId:uint@0x3C ; TargetUnitType:IntKey<UnitType>@0x40 ; ShowUIOnTarget:AssetReference@0x48 ; Text:LocalizedString@0x50 ; VerticalOffset:float@0x58 ; LifeTime:float@0x5C ; OnlyTriggerOnce:bool@0x60 ; Triggered:bool@0x61 |
| `TargetPopupUITypeEnum` | enum | Enum | ÔÇö |
| `TargetedPopupUIBase` | class | UI | _properties:TargetedPopupUIProperties@0x10 ; _dependencies:TargetedPopupUIDependencies@0x50 ; _targetEntityId:uint@0x58 ; _targetTransform:Transform@0x60 ; _popupText:UIMenuTutorialText@0x68 ; _worldCamera:Camera@0x70 ; _rectTransform:RectTransform@0x78 ; _instance:AsyncOperationHandle<GameObject>@0x80 |
| `TargetedPopupUIDependencies` | class | UI | GameDependencies:IGameDependenciesProvider@0x10 ; MenuDependencies:IMenuDependenciesProvider@0x18 ; UICamera:Camera@0x20 ; RootCanvas:Canvas@0x28 ; Owner:ObjectiveOwner@0x30 |
| `TargetedPopupUIProperties` | struct | UI | IsTargetLocation:bool@0x0 ; LocationMarker:MapMarkerDef@0x8 ; LocationRadius:float@0x10 ; ArmyId:uint@0x14 ; TargetUnitType:IntKey<UnitType>@0x18 ; ShowUIOnTarget:AssetReference@0x20 ; Text:LocalizedString@0x28 ; VerticalOffset:float@0x30 ; LifeTime:float@0x34 ; OnlyTriggerOnce:bool@0x38 |
| `TargetedPopupUITrigger` | class | UI | Properties:TargetedPopupUIProperties@0x10 ; _dependencies:TargetedPopupUIDependencies@0x50 ; _popupList:List<TargetedPopupUIBase>@0x58 |
| `TogglePlayerInputState` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:TogglePlayerInputState@0x28 ; <Enabled>k__BackingField:ValueInput@0xA0 |
| `TriggerAnnouncerEvent` | class | Unite de graphe | FTUEEvent:IntKey<AlertEventRequirementElement>@0x10 ; ShouldPingType:AlertType@0x14 |
| `TutorialTargetPopup` | class | UI | <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:TutorialTargetPopup@0x18 ; TargetPopupList:List<TargetedPopupUITrigger>@0x10 ; _dependencies:TargetedPopupUIDependencies@0x18 ; _conditionalCoroutine:CoroutineHandle@0x20 ; _gameStarted:bool@0x24 |
| `TutorialTipHighlight` | class | UI | HighlightTarget:TutorialTipHighlightElement@0x10 ; Ability:AbilityGroup@0x18 ; UnitType:IntKey<UnitType>@0x20 |
| `TutorialTipHighlightElement` | enum | Enum | ÔÇö |
| `TutorialTipPosition` | enum | Enum | ÔÇö |
| `UICounterSquareEnum` | enum | Enum | ÔÇö |
| `UIElementFlag` | class | Contexte UI | ShowObjective:bool@0x10 ; ShowHighlight:bool@0x11 ; ShowPointer:bool@0x12 ; ShowTutorialTip:bool@0x13 ; ShowPointerArrows:bool@0x14 ; ShowKeyboardHelper:bool@0x15 |
| `UIFloatingKeyboardContextValue` | class | Contexte UI | <InputAction>k__BackingField:InputActionReference@0x10 |
| `UIFloatingKeyboardDisplay` | class | UI | <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:WaitForInputState@0x18 ; _countdownHandle:CoroutineHandle@0x20 ; _fsm:FSM<UIFloatingKeyboardDisplay>@0x38 ; _waitForInputState:WaitForInputState@0x40 ; _showFloatingKeyboardState:ShowFloatingKeyboardState@0x48 ; _inputKeyAction:InputActionReference@0x50 ; _displayKeyVMs:FloatingKeyboardKeyVM[]@0x58 ; _countdownTime:float@0x60 |
| `UIFocusContextValue` | struct | Contexte UI | UITransform:RectTransform@0x0 ; Highlight:AssetReference@0x8 |
| `UIFocusContextValues` | class | Contexte UI | Focuses:List<UIFocusContextValue>@0x10 |
| `UITutorialTipController` | class | UI | HighlightButton_Core:GameObject@0x20 ; HighlightButton_SelectAll:GameObject@0x28 ; HighlightFunds:GameObject@0x30 ; TutorialTip:GameObject@0x38 ; TutorialTipText:LocalizeStringEvent@0x40 ; HighlightButton_Abilities:List<GameObject>@0x48 ; _currentHighlights:List<GameObject>@0x50 |
| `UnitTypeProductionDef` | struct | Unite de graphe | UnitType:UnitDefinition@0x0 ; UnitCount:uint@0x8 ; SpawnLocation:MapMarkerDef@0x50 ; UnitsToProduce:UnitTypeProductionDef[]@0x58 ; ShouldUnitsAttackLocation:bool@0x60 ; AttackLocation:MapMarkerDef@0x68 |
| `UnloadUIObject` | class | Unite de graphe | <Instance>k__BackingField:ValueInput@0x90 ; <Enter>k__BackingField:ControlInput@0x98 ; <Exit>k__BackingField:ControlOutput@0xA0 |
| `UseHighlightArrowDirection` | class | Unite de graphe | ArrowDirection:HighlightArrowDirection@0x10 |
| `WaitForAnyRecommendedDeckSelected` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:WaitForAnyRecommendedDeckSelected@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; <maximumWaitTime>5__3:float@0x38 ; <timeElapsed>5__4:float@0x3C ; <MaximumWaitTime>k__BackingField:ValueInput@0xA0 ; <AnyDeckSelected>k__BackingField:ValueOutput@0xA8 ; _anyDeckSelected:bool@0xB0 ; _navigationComplete:bool@0xB1 |
| `WaitForAnyScreenTransition` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:WaitForAnyScreenTransition@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; _navigationComplete:bool@0xA0 |
| `WaitForArmyWin` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:WaitForArmyWin@0x28 ; <objectiveOwner>5__2:ObjectiveOwner@0x30 ; <army0Condition>5__3:ObjectiveDefinition@0x38 ; <army1Condition>5__4:ObjectiveDefinition@0x40 ; Army0WinCondition:ValueInput@0x90 ; Army1WinCondition:ValueInput@0x98 ; DefaultWinner:ValueInput@0xA0 ; <Enter>k__BackingField:ControlInput@0xA8 ; <Army0>k__BackingField:ControlOutput@0xB0 ; <Army1>k__BackingField:ControlOutput@0xB8 |
| `WaitForInputState` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:float@0x14 ; <>4__this:WaitForInputState@0x18 ; _countdownHandle:CoroutineHandle@0x20 ; _fsm:FSM<UIFloatingKeyboardDisplay>@0x38 ; _waitForInputState:WaitForInputState@0x40 ; _showFloatingKeyboardState:ShowFloatingKeyboardState@0x48 ; _inputKeyAction:InputActionReference@0x50 ; _displayKeyVMs:FloatingKeyboardKeyVM[]@0x58 ; _countdownTime:float@0x60 |
| `WaitForScreenTransition` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:WaitForScreenTransition@0x28 ; <objectiveOwner>5__2:MenuObjectiveOwner@0x30 ; <TargetScreen>k__BackingField:ValueInput@0xA0 ; <HasReachedTarget>k__BackingField:ValueOutput@0xA8 ; <ScreenReached>k__BackingField:ValueOutput@0xB0 ; _newRoot:IntKey<UIPrefabType>@0xB8 ; _targetScreen:IntKey<UIPrefabType>@0xBC ; _screenChanged:bool@0xC0 |
| `WaitForUnitSpawn` | class | Unite de graphe | <>1__state:int@0x10 ; <>2__current:object@0x18 ; flow:Flow@0x20 ; <>4__this:WaitForUnitSpawn@0x28 ; <unitType>5__2:UnitDefinition@0x30 ; <count>5__3:int@0x38 ; <filter>5__4:LabelFilter@0x40 ; <armyId>5__5:uint@0x48 ; <stats>5__6:ConditionStatsTrackingSystem@0x50 ; <result>5__7:bool@0x58 ; UnitDefinition:ValueInput@0xA0 ; UnitCount:ValueInput@0xA8 ; ArmyId:ValueInput@0xB0 |
| `WorldFocusContextValue` | class | Contexte UI | Transform:Transform@0x10 ; Color:ConfirmationColor@0x18 ; Radius:float@0x1C ; HoverObject:AssetReference@0x20 ; HeightOffset:float@0x28 ; AttackPreview:AssetReference@0x30 ; UIOnLocation:AssetReference@0x38 ; UseObjectiveDescriptionAtUILocation:bool@0x40 ; AlternativeOnLocationText:LocalizedString@0x48 |
| `ZipTie` | class | Unite de graphe | <Enter>k__BackingField:ControlInput@0x90 ; <Exit>k__BackingField:ControlOutput@0x98 |

---

## 5. Points de repère

| Type | Champ | Offset |
|---|---|---|
| `ObjectiveDefinition` | `Title` / `Description` / `Dependency` / `SkipIfObjectiveComplete` | `0x18` / `0x20` / `0x28` / `0x30` |
| `ObjectiveDefinition` | `MetaDataArray` / `Conditions` | `0x40` / `0x48` |
| `ObjectiveOwner` | `_objectiveRuntimeData` / `_objectiveHistory` / `_activeObjective` | `0x28` / `0x30` / `0x38` |
| `ObjectiveOwner` | `_eventContext` / `_gameMode` | `0x100` / `0xD8` |
| `ObjectiveController` | `MissionDef` / `_stateMachine` / `_loadingFinished` | `0x20` / `0x88` / `0x90` |
| `MissionDefinition` | `GameMode` / `GameScene` / `TaskPendingColor` | `0x18` / `0x20` / `0x38` |

---

## 6. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`10_assets_et_graphes.md`](10_assets_et_graphes.md)
- [`services/README.md`](services/README.md)