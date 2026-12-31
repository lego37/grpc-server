# 01 — Cartographie de la stack

**Rôle** : inventaire des **118 types** `Uncapped` du domaine capacités, avec
genre, famille et champs (offsets). Les messages protobuf sont en
[`annexes/protos.md`](annexes/protos.md), les buffers de simulation en
[`annexes/flatbuffers.md`](annexes/flatbuffers.md).

**Source** : `serveur/analysis/_abilities_types.txt` (liste figée) +
`_abilities_api.txt` (champs). Audit : `_audit_roadmap_types.py --types-file`.

---

## 1. Enums du domaine (valeurs prouvées)

### 1.1 `AbilityCastType`

| Valeur | Nom | Caster concret |
|---:|---|---|
| 2 | `Instant` | `InstantAbilityCaster` |
| 3 | `TargetUnit` | `TargetUnitAbilityCaster` |
| 4 | `TargetGround` | `TargetGroundAbilityCaster` |
| 5 | `TargetUnitOrGround` | `CompositeAbilityCaster(2)` = ground + unit |
| 6 | `PlaceUnit` | `PlaceUnitAbilityCaster` |
| 7 | `PingGround` | `PingGroundCaster` |
| 8 | `SprayGround` | `SprayGroundCaster` |
| 9 | `Passive` | **`null`** (aucun caster) |
| 10 | `PingInstant` | `PingInstantCaster` |

Preuve : `AbilityCasterFactory.InstantiateCasterForAbility` (`0x18379DF10`) +
table de saut `0x18379E538`. Valeurs : `DiffableCs/RGame/Uncapped/AbilityCastType.cs`.

### 1.2 `AbilityButton`

`None = -1`, `Q=0`, `W=1`, `E=2`, `R=3`, `A=4`, `S=5`, `D=6`, `F=7`, `Z=8`,
`X=9`, `C=10`, `V=11`.

### 1.3 `AbilityGroupType`

`None=0`, `Move=1`, `Attack=2`, `DEPRECATED_Patrol=3`, `RallyPoint=4`, `Ping=5`.

### 1.4 `AbilityGroupUIVisibilityState`

`EmptyIfUnassigned=0`, `EmptyWhileInactive=1`, `Hidden=2`, `Visible=3`.

### 1.5 `AbilityButtonActivationStatus` (imbriqué dans `UnitSelector`)

`NotActive=0`, `Pending=1`, `Activated=2`.

### 1.6 `TargetState` (`[Flags]`)

`None=0`, `BeingTargeted=1`.

---

## 2. Familles

| Famille | Rôle | Exemples |
|---|---|---|
| Définitions | assets `ScriptableObject` authorés | `AttackAbilityDefinition`, `MoveAbilityDefinition` |
| Configs | pendant runtime converti du proto | `AbilityConfig`, `AttackAbilityConfig` |
| Groupes | style + type de cast | `AbilityGroup`, `SetupAbilityGroup`, `UpgradeTechAbilityGroup` |
| Casters | logique d'entrée par type | `TargetUnitAbilityCaster`, `CompositeAbilityCaster` |
| Ciblage | contraintes, filtres, état | `TargetAbilityConstraintConfig`, `TargetPriorityFilter`, `TargetState` |
| Statuts | effets de durée | `StatusEffect`, `StatusEffectDefinition`, `ApplyStatusEffectAbilityDefinition` |
| Coûts | ressources, charges, prérequis | `ResourceCost`, `Charges`, `Prerequisite`, `AbilityCostResult` |
| Commandes | payload envoyé à la simulation | `ExecuteTargetUnitCommand`, `ExecuteTargetGroundCommand` |
| UI / entrée | boutons et infobulles | `AbilityButtonAction`, `AbilityTooltip`, `UnitAbilityPanel` |
| Tables | catalogues d'assets | `AbilityTable`, `StatusEffectTable`, `TargetPriorityFilterTable` |
| Interfaces | contrats | `IAbilityCaster`, `ITargetAbility`, `IAbilityGrid` |

---

## 3. Les 118 types

| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `Ability` | class | Aptitude specifique | _definition:AbilityDefinition@0x18 |
| `AbilityButton` | enum | Enum | ÔÇö |
| `AbilityButtonAction` | class | UI / entree | _visualsRoot:GameObject@0x60 ; _traitToggles:UIUnitDetailsToggleField[]@0x68 ; _slot:AbilityButton@0x70 ; EmptyVisual:IntKey<ButtonElement>@0x74 ; OnPointerEnterCB:Action<AbilityButtonAction>@0x78 ; OnPointerExitCB:Action<AbilityButtonAction>@0x80 ; _targetGraphicImage:Image@0x88 ; _toggleButtonGraphicImage:Image@0x90 ; _largestCurrentChargesSeen:int@0x98 ; _totalChargeSeen:int@0x9C ; _shortestRemainingCooldown:float@0xA0 ; _largestMaxChargesSeen:int@0xA4 ; _shortestRemainingStatusEffect:Nullable<Single>@0xA8 ; _mappedCasters:UnitSelectionSet@0xB0 ; _mappedAbilityGroup:AbilityGroup@0xB8 ; _hotkeyText:TMP_Text@0xC0 ; _glow:Image@0xC8 ; _abilityIconImage:Image@0xD0 ; _abilityIconImageShadow:Image@0xD8 ; _cooldownOverlayImage:Image@0xE0 ; _chargeCooldownBgImage:Image@0xE8 ; _chargeCooldownProgressImage:Image@0xF0 ; _chargesText:TMP_Text@0xF8 ; _fullChargesContent:GameObject@0x100 ; _fullChargesColor:Color@0x108 ; _defaultChargesColor:Color@0x118 ; _completedState:GameObject@0x128 ; _cooldownActiveColor:IntKey<ColorType>@0x130 ; _cooldownInactiveColor:IntKey<ColorType>@0x134 ; _readyHighlightContainer:UIContainer@0x138 ; _notEnoughFundHighlightContainer:UIContainer@0x140 ; _pressedHighlightContainer:UIContainer@0x148 ; _notEnoughResourcesTweenHandle:int@0x150 ; _buttonDisabledTweenHandle:int@0x154 ; _notEnoughResourcesTween:UITween@0x158 ; _buttonDisabledTween:UITween@0x160 ; _timeSinceLastRepeat:float@0x168 ; _repeatInvocationDuration:float@0x16C ; _buttonDown:bool@0x170 ; _isSelfDisplayingTooltip:bool@0x171 ; _abilityRepeatTimeElement:AbilityRepeatTimeElement@0x178 ; _abilityInputHandler:IAbilityInputHandler@0x180 ; _buttonActivatedInfo:ButtonActivationInfo@0x188 ; _signalRouter:SignalRouter@0x190 ; _simulation:Simulation@0x198 ; _globalConfig:GlobalConfigDefinition@0x1A0 ; _abilityRepeatTimeTable:AbilityRepeatTimeTable@0x1A8 ; _wasNotEnoughResources:bool@0x1B0 ; _stateOverrides:Nullable<AbilityButtonStateOverrides>@0x1B1 |
| `AbilityButtonActivationStatus` | enum | Enum | currentFrameDoubleClickReferenceUnit:Unit@0x8 ; _confirmerOverride:Unit@0x18 ; _unitSelector:UnitSelector@0x20 ; _unitManager:UnitManager@0x28 ; _oldSelectionSet:PlainSelectionSet@0x30 ; _newlySelectedUnits:UnitSelectionSet@0x38 ; EmptySelectionSet:ISet<Unit>@0x0 ; _cameraController:CameraController@0x20 ; _doubleClickTime:float@0x28 ; _doubleClickDeltaThreshold:float@0x2C ; _dragSelectDeltaThreshold:float@0x30 ; _controlGroupPanel:ControlGroupPanel@0x38 ; _unitManager:UnitManager@0x40 ; _unitSelectionBox:UIUnitSelectionBox@0x48 ; _mapManager:MapManager@0x50 ; _serverManager:ServiceManager@0x58 ; _pointerChecker:IUIPointerChecker@0x60 ; _clientGlobalConfig:ClientGlobalConfigDefinition@0x68 ; _playerInputHandler:PlayerInputHandler@0x70 ; SelectionChanged:EventHandler<SelectionChangedArgs>@0x78 ; _selectionChangeHelper:SelectionChangeHelper@0x80 ; _previewSelectionSet:UnitSelectionSet@0x88 ; _selectionSet:UnitSelectionSet@0x90 ; _castingSet:UnitSelectionSet@0x98 ; _focusChaseControlGroup:int@0xA0 ; _repeatFocusUnit:Unit@0xA8 ; _repeatControlGroupFocusHandle:CoroutineHandle@0xB0 ; _startingPosition:Vector2@0xB4 ; _camera:Camera@0xC0 ; _commandPanel:CommandPanel@0xC8 ; _confirmationWidgetPool:ConfirmationWidgetPool@0xD0 ; _waypointManager:WaypointManager@0xD8 ; _hasCastOnce:bool@0xE0 ; _noDragUntilNextLeftClick:bool@0xE1 ; _abilityButtonActivationStatuses:AbilityButtonActivationStatus[]@0xE8 ; _hqAbilityCaster:IAbilityCaster@0xF0 ; _sprayCaster:IAbilityCaster@0xF8 ; _activeAbilityCaster:IAbilityCaster@0x100 ; _contextualAbilityCaster:ContextualAbilityCaster@0x108 ; _abilityCasterFactory:AbilityCasterFactory@0x110 ; _appendCommands:bool@0x118 ; _isDragging:bool@0x119 ; _pendingHideDragBox:CoroutineHandle@0x11C ; _frustumPlanes:Plane[]@0x120 ; _doubleClickFirstClickReferenceUnitEntityId:uint@0x128 ; _doubleClickFirstClickReferencePosition:Vector2@0x12C ; _simulation:Simulation@0x138 ; _cursorProvider:CursorManager@0x140 ; _mouseOverFriendly:bool@0x148 ; _mouseOverEnemy:bool@0x149 ; _currentPointerPosition:Vector2@0x14C ; _lastPointerUpTime:float@0x154 ; _currentPointerWorldPosition:Vector3@0x158 ; _pointerDownPosition:Vector2@0x164 ; _isPointerDown:bool@0x16C ; _isContextPointerDown:bool@0x16D ; _deferredClickMode:DeferredClickMode@0x170 ; _update:CoroutineHandle@0x174 ; _audioManager:AudioManager@0x178 ; _signalRouter:SignalRouter@0x180 ; _dragBoxData:HitTestData@0x188 ; _currentPlacingPreview:IUnitPlacementAbility@0x1A0 |
| `AbilityButtonStateOverrides` | struct | UI / entree | Interactable:bool@0x0 ; Completed:bool@0x1 |
| `AbilityCastType` | enum | Enum | ÔÇö |
| `AbilityCaster` | class | Caster | ContextualCasting:bool@0x20 ; _cursorProvider:CursorManager@0x28 |
| `AbilityCasterFactory` | class | Aptitude specifique | _confirmationWidgetPool:ConfirmationWidgetPool@0x10 ; _unitSelector:UnitSelector@0x18 ; _simulation:Simulation@0x20 ; _unitManager:UnitManager@0x28 ; _announcerManager:AnnouncerManager@0x30 ; _audioManager:IAudioManager@0x38 ; _cadenceManager:CadenceManager@0x40 ; _signalRouter:SignalRouter@0x48 ; _gameObjectPool:IGameObjectPool@0x50 ; _clientGlobalConfig:ClientGlobalConfigDefinition@0x58 ; _cursorProvider:CursorManager@0x60 ; _spraySystem:SpraySystem@0x68 ; _materialInstancePool:IMaterialInstancePool@0x70 ; _mapSystem:MapSystem@0x78 ; _instantiatedCasters:Dictionary<AbilityGroup, IAbilityCaster>@0x80 |
| `AbilityConfig` | class | Config | _resourceCost:ResourceCost@0x10 ; _prerequisite:Prerequisite@0x18 ; _charges:Charges@0x20 ; Delayable:bool@0x30 ; Key:IntKey<Ability>@0x34 ; _unitLabelCache:UnitLabelCache@0x38 |
| `AbilityCostResult` | struct | Aptitude specifique | HasEnoughPrimaryResource:bool@0x0 ; HasEnoughSecondaryResource:bool@0x1 ; HasEnoughSupply:bool@0x2 |
| `AbilityDefinition` | class | Definition | _showSecondaryGroup:bool@0x18 ; _showGroup:bool@0x19 ; _showResourceCost:bool@0x1A ; _showPrerequisite:bool@0x1B ; _showCharges:bool@0x1C ; _delayable:bool@0x1D ; _resourceCost:ResourceCost@0x20 ; _prerequisite:Prerequisite@0x28 ; _charges:Charges@0x30 ; _group:AbilityGroup@0x38 ; _secondaryGroup:AbilityGroup@0x40 |
| `AbilityDefinitionToProto` | class | Aptitude specifique | ÔÇö |
| `AbilityGroup` | class | Group | Name:string@0x18 ; _localizedName:LocalizedString@0x20 ; _localizedDesc:LocalizedString@0x28 ; _abilityVisualAsset:IntKey<AbilityPresentationElement>@0x30 ; ButtonVisual:IntKey<ButtonElement>@0x34 ; AbilityGroupType:AbilityGroupType@0x38 ; IsRepeatable:bool@0x3C ; SmartCasting:bool@0x3D ; CursorOverride:IntKey<CursorElement>@0x40 ; ContextHoverCursor:IntKey<CursorElement>@0x44 ; ContextHoverInvalidTargetCursor:IntKey<CursorElement>@0x48 ; MinimapAlertType:AlertType@0x4C ; ConfirmationColor:ConfirmationColor@0x50 ; _castType:AbilityCastType@0x54 ; _uiVisibilityState:AbilityGroupUIVisibilityState@0x58 ; NotEnoughResourcePing:IntKey<PingType>@0x5C ; ShowTooltipDetails:bool@0x60 ; InGameTooltipTag:LocalizedString@0x68 |
| `AbilityGroupType` | enum | Enum | ÔÇö |
| `AbilityGroupUIVisibilityState` | enum | Enum | ÔÇö |
| `AbilityPresentationElement` | class | Aptitude specifique | Icon:Sprite@0x18 |
| `AbilityPresentationTable` | class | Table d'assets | ÔÇö |
| `AbilityRepeatTimeElement` | class | Aptitude specifique | CastType:AbilityCastType@0x18 ; InitialDelay:float@0x1C ; RepeatCadence:float@0x20 |
| `AbilityRepeatTimeTable` | class | Table d'assets | ÔÇö |
| `AbilityTable` | class | Table d'assets | ÔÇö |
| `AbilityTooltip` | class | UI / entree | _buildingUnitDesc:LocalizedString@0x38 ; _abilityGroupNameText:TMP_Text@0x40 ; _middleContent:GameObject@0x48 ; _createUnitTechRequirement:TooltipRequirement@0x50 ; _unitAbilityCasters:TooltipUnitCasters@0x58 ; _unitUnlocks:TooltipUnitUnlocks@0x60 ; _taglineText:TooltipTagline@0x68 ; _notEnoughResourcesMaterial:Material@0x70 ; _unitTraitsContainer:GameObject@0x78 ; _unitTraitsVM:UnitTraitsVM@0x80 ; _bottomContent:GameObject@0x88 ; _primaryResource:GameObject@0x90 ; _primaryResourceCostText:TMP_Text@0x98 ; _secondaryResource:GameObject@0xA0 ; _secondaryResourceCostText:TMP_Text@0xA8 ; _supplyCost:GameObject@0xB0 ; _supplyCostText:TMP_Text@0xB8 ; _durationContainer:GameObject@0xC0 ; _durationText:TMP_Text@0xC8 ; _clientConfig:ClientGlobalConfigDefinition@0xD0 ; _deckProvider:IDeckProvider@0xD8 ; _resourceCost:ResourceCost@0xE0 ; _simulation:Simulation@0xE8 ; _signalRouter:SignalRouter@0xF0 ; _primaryResourceMaterial:Material@0xF8 ; _secondaryResourceMaterial:Material@0x100 |
| `AbilityUsageContextData` | class | Aptitude specifique | AbilityUsageCount:int@0x10 |
| `AbilityUsageCountCondition` | class | Aptitude specifique | ArmyId:uint@0x18 ; Ability:IntKey<Ability>@0x1C ; Count:uint@0x20 |
| `ActivateAbility` | class | Aptitude specifique | flow:Flow@0x20 ; Ability:ValueInput@0xA0 ; Count:ValueInput@0xA8 ; Delay:ValueInput@0xB0 ; GameUnit:ValueInput@0xB8 |
| `ActivateAbilityCondition` | class | Aptitude specifique | AbilityButton:AbilityButton@0x18 ; Ability:AbilityGroup@0x20 ; Highlight:AssetReference@0x28 ; _hotKeyName:StringVariable@0x30 ; _abilityName:StringVariable@0x38 ; _commandPanel:CommandPanel@0x40 |
| `ActiveAbilityGroup` | class | Group | _abilityGroup:AbilityGroup@0x18 |
| `ActiveAbilityGroupTable` | class | Table d'assets | ÔÇö |
| `AlwaysCastable` | class | Aptitude specifique | ÔÇö |
| `ApplyStatusEffectAbilityDefinition` | class | Definition | _statusEffects:IntKey<StatusEffect>[]@0x48 ; _eventData:IUnitEventData@0x50 |
| `ApplyStatusEffectsAbilityConfig` | class | Config | StatusEffects:List<IntKey`1<StatusEffect>>@0x40 |
| `AttachUnitArmyAbilityDefinition` | class | Definition | _unit:IntKey<UnitType>@0x48 ; _targetFilter:LabelFilter@0x50 |
| `AttackAbilityConfig` | class | Config | ÔÇö |
| `AttackAbilityDefinition` | class | Definition | ÔÇö |
| `AttackAbilityUpgrade` | class | Upgrade | _prerequisite:Prerequisite@0x10 ; _attackModifier:IntKey<AttackModifier>@0x18 |
| `AttackModifier` | class | Support de donnees | _definition:AttackModifierDefinition@0x18 |
| `BestPositionResult` | struct | Aptitude specifique | BestPosition:Nullable<Vector2>@0x0 ; NearestExpansion:Vector2@0xC ; Center:Vector2@0x0 ; Radius:float@0x8 ; WireColorPropertyId:int@0x0 ; _isActive:bool@0x68 ; _simulation:Simulation@0x70 ; _announcerManager:AnnouncerManager@0x78 ; _simMap:SimMap@0x80 ; _unitLabelCache:UnitLabelCache@0x88 ; _currentFrame:IReadOnlySimFrameComponentBuffers@0x90 ; _unitSelector:UnitSelector@0x98 ; _placeUnitPreviewTracker:PoolObject<GameObject>@0xA0 ; _placeUnitPreview:GameObject@0xB0 ; _previewRenderers:List<Renderer>@0xB8 ; _previewSharedMaterials:List<Material>@0xC0 ; _previewMaterialInstances:List<PoolObject`1<Material>>@0xC8 ; _casterEntity:uint@0xD0 ; _currentPrimaryResource:int@0xD4 ; _currentSecondaryResource:int@0xD8 ; _currentAvailableSupply:int@0xDC ; _searchOffsets:List<Vector2>@0xE0 ; _forcePrefabPosition:bool@0xE8 ; _filteredPlacementPositions:List<Vector2>@0xF0 ; _potentialPlacementObstacles:List<PlacementCircle2>@0xF8 ; _invalidPlacementResult:CasterInputResult@0x100 ; _signalRouter:SignalRouter@0x120 ; _gameObjectPool:IGameObjectPool@0x128 ; _materialInstancePool:IMaterialInstancePool@0x130 |
| `BuildExpansionAbilityConfig` | class | Config | ÔÇö |
| `BuildExpansionAbilityDefinition` | class | Definition | ÔÇö |
| `BuildUnitFromDeckAbilityDefinition` | class | Definition | _deckSlot:Slot@0x48 |
| `BuildUnitFromDeckAbilityGroup` | class | Group | _entityConfig:EntityConfig@0x70 ; _buildUnitFromDeckAbilityDefinition:BuildUnitFromDeckAbilityDefinition@0x78 |
| `CastAbilityCondition` | class | Aptitude specifique | Ability:AbilityGroup@0x18 ; _commandPanel:CommandPanel@0x20 |
| `CastAbilityNearLatestUnitCondition` | class | Aptitude specifique | Ability:IntKey<Ability>@0x18 ; ArmyId:uint@0x1C ; UnitTypes:List<IntKey`1<UnitType>>@0x20 ; Radius:float@0x28 ; HeightOffset:float@0x2C ; PreviewColor:ConfirmationColor@0x30 ; AttackPreview:AssetReference@0x38 ; UseObjectiveDescriptionAtUILocation:bool@0x40 ; UIOnLocation:AssetReference@0x48 ; TextOnLocation:LocalizedString@0x50 |
| `CastAbilityOnMapCondition` | class | Aptitude specifique | AbilityButton:AbilityButton@0x18 ; Ability:AbilityGroup@0x20 ; MapTarget:MapMarkerDef@0x28 ; Location:CastAbilityOnMapTranformSearch@0x30 ; Radius:float@0x38 ; ShowVisual:bool@0x3C ; PreviewColor:ConfirmationColor@0x40 ; HoverObject:AssetReference@0x48 ; HeightOffset:float@0x50 ; AttackPreview:AssetReference@0x58 ; UseObjectiveDescriptionAtUILocation:bool@0x60 ; UIOnLocation:AssetReference@0x68 ; _commandPanel:CommandPanel@0x70 |
| `CastAbilityOnMapTranformSearch` | class | Aptitude specifique | ÔÇö |
| `CasterInputResult` | struct | Commande | Command:ICommand@0x0 ; ContinueCasting:bool@0x8 ; AbilityGroup:AbilityGroup@0x10 ; IsHoveringOverUnit:bool@0x18 |
| `Charges` | class | Support de donnees | _maxNumberOfCharges:int@0x10 ; _startingNumberOfCharges:int@0x14 ; _chargeCooldownTime:float@0x18 ; _useLifetimeLimit:bool@0x1C ; _lifetimeRecharges:int@0x20 |
| `CompositeAbilityCaster` | class | Caster | _abilityCasterStack:Stack<IAbilityCaster>@0x10 ; _cachedCasterInputResults:List<CasterInputResult>@0x18 ; _queueCast:bool@0x20 ; _isRepeatCast:bool@0x21 ; _mapPerspective:Perspective@0x24 |
| `ContextualAbilityCaster` | class | Caster | _unitManager:UnitManager@0x30 |
| `ContinuesAreaDamageAbility` | class | Aptitude specifique | TargetAbilityConstraint:TargetAbilityConstraintDefinition@0x48 ; DamagePerSecond:float@0x50 ; PulseTimeGap:float@0x54 ; AllowStacking:bool@0x58 ; _areaPresentationLabel:IntKey<PresentationLabel>@0x5C ; _damagePresentationLabel:IntKey<PresentationLabel>@0x60 |
| `CreateUnitFromDeckAbilityConfig` | class | Config | _simPlayers:SimPlayersBuffer@0x48 ; _staticGameData:StaticGameData@0x50 |
| `DespawnAbility` | class | Aptitude specifique | TimeToDespawn:float@0x48 |
| `EnterTargetAbilityConfig` | class | Config | ÔÇö |
| `EnterTargetAbilityDefinition` | class | Definition | _targetAbilityConstraint:TargetAbilityConstraintDefinition@0x48 ; _loadSize:int@0x50 |
| `ExecuteTargetGroundCommand` | class | Ciblage | _mapPerspective:Perspective@0x28 |
| `ExecuteTargetUnitCommand` | class | Ciblage | ÔÇö |
| `FromAbilityCondition` | class | Aptitude specifique | Ability:IntKey<Ability>@0x18 |
| `FromAbilityContextData` | class | Aptitude specifique | Ability:IntKey<Ability>@0x10 |
| `GenericLabelFilter` | class | Support de donnees | RequiredLabels:IntKey<TElement>[]@0x0 ; ExcludedLabels:IntKey<TElement>[]@0x0 ; _requiredLabelSet:IReadOnlySparseSet@0x0 ; _excludedLabelSet:IReadOnlySparseSet@0x0 |
| `GrantImmunityArmyAbilityDefinition` | class | Definition | _immunityTargetFilter:LabelFilter@0x48 |
| `GrantModifierArmyAbilityDefinition` | class | Definition | _modifier:IntKey<Modifier>@0x48 ; _modifierTargetFilter:LabelFilter@0x50 |
| `HoldPositionAbilityDefinition` | class | Definition | ÔÇö |
| `IAbilityCaster` | interface | Interface | ÔÇö |
| `IAbilityGrid` | interface | Interface | ÔÇö |
| `IAbilityInputHandler` | interface | Interface | ÔÇö |
| `ICreateUnitDeckAbility` | interface | Interface | ÔÇö |
| `IExecuteAbilityCommand` | interface | Interface | ÔÇö |
| `ITargetAbility` | interface | Interface | ÔÇö |
| `ITargetConstrainedAbility` | interface | Interface | ÔÇö |
| `IUnitPlacementAbility` | interface | Interface | ÔÇö |
| `IUnitTargetInputData` | interface | Interface | ÔÇö |
| `InstantAbilityCaster` | class | Caster | _unitManager:UnitManager@0x38 |
| `LabelFilter` | class | Support de donnees | ÔÇö |
| `LoadTargetAbilityConfig` | class | Config | ÔÇö |
| `LoadTargetAbilityDefinition` | class | Definition | _whileContainingModifier:IntKey<Modifier>[]@0x48 ; _targetAbilityConstraint:TargetAbilityConstraintDefinition@0x50 ; _loadCapacity:int@0x58 |
| `Modifier` | class | Support de donnees | _definition:ModifierDefinition@0x18 |
| `MoveAbilityConfig` | class | Config | ÔÇö |
| `MoveAbilityDefinition` | class | Definition | ÔÇö |
| `PerformActionAbilityConfig` | class | Config | _performSummonUnit:IntKey<UnitType>@0x40 ; _staticGameData:StaticGameData@0x48 |
| `PerformActionAbilityDefinition` | class | Definition | _targetAbilityConstraint:TargetAbilityConstraintDefinition@0x48 ; PerformTime:float@0x50 ; PerformArc:float@0x54 ; PerformActions:PerformAction[]@0x58 ; AddModifiersOnPerformStart:IntKey<Modifier>[]@0x60 ; RemoveModifiersOnPerformStart:IntKey<Modifier>[]@0x68 ; RemoveModifiersOnPerformEnd:IntKey<Modifier>[]@0x70 ; AddModifiersOnPerformEnd:IntKey<Modifier>[]@0x78 |
| `PingGroundCaster` | class | Caster | _signalRouter:SignalRouter@0x58 ; _mapSystem:MapSystem@0x60 ; _pingType:IntKey<PingType>@0x68 |
| `PingInstantCaster` | class | Caster | _simulation:Simulation@0x40 ; _signalRouter:SignalRouter@0x48 ; _mapSystem:MapSystem@0x50 ; _pingType:IntKey<PingType>@0x58 |
| `PlaceUnitAbilityCaster` | class | Caster | BestPosition:Nullable<Vector2>@0x0 ; NearestExpansion:Vector2@0xC ; Center:Vector2@0x0 ; Radius:float@0x8 ; WireColorPropertyId:int@0x0 ; _isActive:bool@0x68 ; _simulation:Simulation@0x70 ; _announcerManager:AnnouncerManager@0x78 ; _simMap:SimMap@0x80 ; _unitLabelCache:UnitLabelCache@0x88 ; _currentFrame:IReadOnlySimFrameComponentBuffers@0x90 ; _unitSelector:UnitSelector@0x98 ; _placeUnitPreviewTracker:PoolObject<GameObject>@0xA0 ; _placeUnitPreview:GameObject@0xB0 ; _previewRenderers:List<Renderer>@0xB8 ; _previewSharedMaterials:List<Material>@0xC0 ; _previewMaterialInstances:List<PoolObject`1<Material>>@0xC8 ; _casterEntity:uint@0xD0 ; _currentPrimaryResource:int@0xD4 ; _currentSecondaryResource:int@0xD8 ; _currentAvailableSupply:int@0xDC ; _searchOffsets:List<Vector2>@0xE0 ; _forcePrefabPosition:bool@0xE8 ; _filteredPlacementPositions:List<Vector2>@0xF0 ; _potentialPlacementObstacles:List<PlacementCircle2>@0xF8 ; _invalidPlacementResult:CasterInputResult@0x100 ; _signalRouter:SignalRouter@0x120 ; _gameObjectPool:IGameObjectPool@0x128 ; _materialInstancePool:IMaterialInstancePool@0x130 |
| `PlayerGroundCaster` | class | Caster | _simulation:Simulation@0x50 |
| `Prerequisite` | class | Support de donnees | _requiredFilter:LabelFilter@0x10 ; _techBuilding:TechBuilding@0x18 ; _techTier:TechTier@0x1C |
| `RallyPointAbilityDefinition` | class | Definition | ÔÇö |
| `ResourceCost` | class | Support de donnees | _healthPercent:float@0x10 ; _primaryResource:int@0x14 ; _secondaryResource:int@0x18 |
| `SelfDestructAbilityConfig` | class | Config | ÔÇö |
| `SelfDestructAbilityDefinition` | class | Definition | ÔÇö |
| `SelfDestructDeniedAbilityConfig` | class | Config | ÔÇö |
| `SelfDestructDeniedAbilityDefinition` | class | Definition | ÔÇö |
| `SetupAbilityDefinition` | class | Definition | _setupTime:float@0x48 ; _addModifiersInstant:IntKey<Modifier>[]@0x50 ; _addModifiersComplete:IntKey<Modifier>[]@0x58 ; _removeModifiersInstant:IntKey<Modifier>[]@0x60 ; _removeModifiersComplete:IntKey<Modifier>[]@0x68 |
| `SetupAbilityGroup` | class | Group | UnsetupAbilityGroup:AbilityGroup@0x70 |
| `SimAbilityChargeExtensions` | class | Aptitude specifique | ÔÇö |
| `SpawnWorkerAbilityDefinition` | class | Definition | ÔÇö |
| `SprayGroundCaster` | class | Caster | SprayPreviewMode:int@0x0 ; _signalRouter:SignalRouter@0x58 ; _spraySystem:SpraySystem@0x60 ; _settings:SpraySystemSettings@0x68 ; _sprayPreviewTracker:PoolObject<GameObject>@0x70 ; _sprayPreview:GameObject@0x80 ; _sprayPreviewDecal:DecalProjector@0x88 ; _sprayPreviewMaterial:Material@0x90 ; _gameObjectPool:IGameObjectPool@0x98 |
| `StatusEffect` | class | Statut | _definition:StatusEffectDefinition@0x18 |
| `StatusEffectDefinition` | class | Statut | _lifetime:float@0x18 ; _interruptOnAttack:bool@0x1C ; _modifiers:IntKey<Modifier>[]@0x20 |
| `StatusEffectTable` | class | Statut | ÔÇö |
| `TargetAbilityCaster` | class | Caster | _unitManager:UnitManager@0x40 ; _rayHitCache:RaycastHit[]@0x48 |
| `TargetAbilityConstraintConfig` | class | Ciblage | RequiredFilter:LabelFilter@0x10 ; TargetFilter:LabelFilter@0x18 ; Range:float@0x20 ; ActivatedArmyFilterType:ArmyFilterType@0x24 |
| `TargetAbilityConstraintDefinition` | class | Ciblage | RequiredFilter:LabelFilter@0x10 ; TargetFilter:LabelFilter@0x18 ; Range:float@0x20 ; ActivatedArmyFilterType:ArmyFilterType@0x24 |
| `TargetGroundAbilityCaster` | class | Caster | abilityId:uint@0x10 ; frameBuffers:IReadOnlySimFrameComponentBuffers@0x18 ; _simulation:Simulation@0x58 ; _signalRouter:SignalRouter@0x60 |
| `TargetGroundOrUnitAbilityCaster` | class | Caster | ÔÇö |
| `TargetPriorityFilter` | struct | Ciblage | Filter:LabelFilter@0x0 ; LowThreat:bool@0x8 |
| `TargetPriorityFilterConfig` | class | Ciblage | TargetFilters:TargetPriorityFilter[]@0x10 |
| `TargetPriorityFilterTable` | class | Ciblage | ÔÇö |
| `TargetPriorityFilterType` | class | Ciblage | Name:string@0x18 ; TargetFilters:TargetPriorityFilter[]@0x20 |
| `TargetState` | enum | Enum | ÔÇö |
| `TargetUnitAbilityCaster` | class | Caster | frameBuffers:IReadOnlySimFrameComponentBuffers@0x10 ; abilityId:uint@0x18 ; excludeSelf:bool@0x1C ; _targetEntity:uint@0x50 ; _simulation:Simulation@0x58 ; _signalRouter:SignalRouter@0x60 |
| `TooltipUnitCasters` | class | UI / entree | _unitImages:Image[]@0x20 |
| `UnitAbilityCrispOutput` | class | UI / entree | ÔÇö |
| `UnitAbilityPanel` | class | UI / entree | MappedSlots:AbilityGroup[]@0x18 ; _attack:AbilityGroup@0x20 ; _holdPosition:AbilityGroup@0x28 ; _triggerAbility1Button:AbilityButton@0x30 ; _triggerAbility2Button:AbilityButton@0x34 ; _triggerAbility3Button:AbilityButton@0x38 ; _triggerAbility4Button:AbilityButton@0x3C ; _attackButton:AbilityButton@0x40 ; _holdPositionButton:AbilityButton@0x44 |
| `UnitPlacementRules` | class | Support de donnees | _blockingRadius:float@0x10 ; _validPlacementRadius:FloatInfiniteOption@0x14 ; _placementNeedsVision:bool@0x1C ; _useGridLockedPlacementRules:bool@0x1D ; _randomRotationRangeDeg:float@0x20 ; _validColor:ConfirmationColor@0x24 ; _invalidPlacementColor:ConfirmationColor@0x28 ; _insufficientResourcesColor:ConfirmationColor@0x2C ; _previewPrefab:GameObject@0x30 |
| `UnloadAbilityDefinition` | class | Definition | _unloadRange:float@0x48 ; _unloadDelay:float@0x4C |
| `UpgradeTechAbilityGroup` | class | Group | TechTiers:AbilityGroup[]@0x70 |
| `UpgradeTechBuildingAbilityConfig` | class | Config | TechBuilding:TechBuilding@0x40 ; TechTier:TechTier@0x44 ; ResearchTime:float@0x48 ; _simPlayers:SimPlayersBuffer@0x50 ; _staticGameData:StaticGameData@0x58 |
| `UpgradeTechBuildingAbilityDefinition` | class | Definition | _building:TechBuilding@0x48 ; _tier:TechTier@0x4C ; _researchTime:float@0x50 |
| `WorkerAbilityDefinition` | class | Definition | ÔÇö |

---

## 4. Points de repère de taille

| Type | Champ remarquable | Offset |
|---|---|---|
| `AbilityDefinition` | `_resourceCost` / `_prerequisite` / `_charges` / `_group` | `0x20` / `0x28` / `0x30` / `0x38` |
| `AbilityConfig` | `Delayable` / `Key` / `TargetAbilityConstraint` | `0x30` / `0x34` / `0x28` |
| `AbilityGroup` | `_castType` / `_uiVisibilityState` / `AbilityGroupType` | `0x54` / `0x58` / `0x38` |
| `AbilityCaster` | `<AbilityGroup>` / `ContextualCasting` / `_cursorProvider` | `0x10` / `0x20` / `0x28` |
| `AbilityCasterFactory` | `_instantiatedCasters` (`Dictionary<AbilityGroup,IAbilityCaster>`) | `0x80` |
| `UnitSelector` | `_abilityCasterFactory` / `_activeAbilityCaster` / `_contextualAbilityCaster` / `_abilityButtonActivationStatuses[]` | `0x110` / `0x100` / `0x108` / `0xE8` |
| `TargetAbilityConstraintConfig` | `RequiredFilter` / `TargetFilter` / `Range` / `ActivatedArmyFilterType` | `0x10`/`0x18`/`0x20`/`0x24` |
| `SimAbilityCharge` (flatbuffer) | `AbilityId`/`CurrentCharges`/`MaxCharges`/`AvailableRecharges`/`Cooldown` | `+0/+4/+8/+12/+16` |

---

## 5. Voir aussi

- [`09_modele_de_donnees.md`](09_modele_de_donnees.md)
- [`annexes/protos.md`](annexes/protos.md)
- [`services/README.md`](services/README.md)
