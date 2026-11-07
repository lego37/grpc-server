# annexes/protos — messages protobuf `GamePb` (capacités/combat)

**Rôle** : table exhaustive des **57 messages** `GamePb` liés aux capacités,
avec leurs champs et **numéros de champ**, tels qu'extraits du C# généré
(`DiffableCs/RGame.Generated/GamePb`).

**État** : **complet**.

**Conventions** :
- `N` = constante `*FieldNumber = N` ;
- `F` = champ déclaré (nom, type C#) ;
- `E` = enum ;
- les champs `long` sont des entiers (souvent ms ou scalaires).

**Production** :

```powershell
python -u _abilities_protos.py > _abilities_protos.txt
```

---

## Contenu

```text
// 57 messages GamePb
===== AbilityConfig =====
  N public const int PatrolAbilityFieldNumber = 16; //Field offset: 0x0
  N public const int SpawnWorkerAbilityFieldNumber = 17; //Field offset: 0x0
  N public const int WorkerAbilityFieldNumber = 18; //Field offset: 0x0
  N public const int BuildExpansionAbilityFieldNumber = 19; //Field offset: 0x0
  N public const int SetupAbilityFieldNumber = 20; //Field offset: 0x0
  N public const int LoadtargetAbilityFieldNumber = 21; //Field offset: 0x0
  N public const int EntertargetAbilityFieldNumber = 22; //Field offset: 0x0
  N public const int UnloadAbilityFieldNumber = 23; //Field offset: 0x0
  N public const int RallyPointAbilityFieldNumber = 15; //Field offset: 0x0
  N public const int SelfDestructAbilityFieldNumber = 24; //Field offset: 0x0
  N public const int PerformActionAbilityFieldNumber = 26; //Field offset: 0x0
  N public const int ContinuesAreaDamageAbilityFieldNumber = 27; //Field offset: 0x0
  N public const int DespawnAbilityFieldNumber = 28; //Field offset: 0x0
  N public const int CancelDelayedCommandAbilityFieldNumber = 29; //Field offset: 0x0
  N public const int SelfDestructDeniedAbilityFieldNumber = 30; //Field offset: 0x0
  N public const int AttachUnitArmyAbilityFieldNumber = 31; //Field offset: 0x0
  N public const int GrantImmunityArmyAbilityFieldNumber = 32; //Field offset: 0x0
  N public const int GrantModifierArmyAbilityFieldNumber = 33; //Field offset: 0x0
  N public const int CreateUnitFromDeckAbilityFieldNumber = 25; //Field offset: 0x0
  N public const int UpgradeAbilityFieldNumber = 14; //Field offset: 0x0
  N public const int HoldPositionAbilityFieldNumber = 13; //Field offset: 0x0
  N public const int ApplyStatusEffectsAbilityFieldNumber = 12; //Field offset: 0x0
  N public const int CanExecuteImmediatelyFieldNumber = 1; //Field offset: 0x0
  N public const int ResourceCostFieldNumber = 2; //Field offset: 0x0
  N public const int PrerequisiteFieldNumber = 3; //Field offset: 0x0
  N public const int ChargesFieldNumber = 4; //Field offset: 0x0
  N public const int DelayableFieldNumber = 6; //Field offset: 0x0
  N public const int OptionalTargetAbilityConstraintFieldNumber = 5; //Field offset: 0x0
  N public const int KeyFieldNumber = 8; //Field offset: 0x0
  N public const int MoveAbilityFieldNumber = 10; //Field offset: 0x0
  N public const int AttackAbilityFieldNumber = 11; //Field offset: 0x0
  N public const int ExecuteImmediatelyFieldNumber = 7; //Field offset: 0x0
  F bool canExecuteImmediately
  F ResourceCost resourceCost
  F Prerequisite prerequisite
  F Charges charges
  F TargetAbilityConstraint optionalTargetAbilityConstraint
  F bool delayable
  F bool executeImmediately
  F uint key
  F object ability
  F AbilityOneofCase abilityCase

===== ApplyStatusEffectsAbility =====
  N public const int StatusEffectKeysFieldNumber = 1; //Field offset: 0x0
  F readonly RepeatedField<UInt32> statusEffectKeys

===== ArmyModifiers =====
  N public const int ResourcingMultiplierFieldNumber = 1; //Field offset: 0x0
  N public const int ArmyBuffsFieldNumber = 2; //Field offset: 0x0
  F long resourcingMultiplier
  F readonly RepeatedField<ModifierConfig> armyBuffs

===== AttachUnitArmyAbility =====
  N public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
  N public const int AttachTargetFilterFieldNumber = 2; //Field offset: 0x0
  F uint entityType
  F LabelFilter attachTargetFilter

===== AttackAbility =====

===== AttackAbilityUpgrade =====
  N public const int PrerequisiteFieldNumber = 1; //Field offset: 0x0
  N public const int AttackModifierKeyFieldNumber = 2; //Field offset: 0x0
  F Prerequisite prerequisite
  F uint attackModifierKey

===== AttackConfig =====
  N public const int SecondaryWeaponDataFieldNumber = 7; //Field offset: 0x0
  N public const int TargetPriorityFiltersKeyFieldNumber = 9; //Field offset: 0x0
  N public const int UpgradesFieldNumber = 6; //Field offset: 0x0
  N public const int SplashDamageFilterFieldNumber = 10; //Field offset: 0x0
  N public const int SelfDestructFieldNumber = 5; //Field offset: 0x0
  N public const int ProjectileDataFieldNumber = 4; //Field offset: 0x0
  N public const int WarmUpTimeFieldNumber = 2; //Field offset: 0x0
  N public const int AllowWhileMovingFieldNumber = 1; //Field offset: 0x0
  N public const int FiringArcHalfAngleFieldNumber = 3; //Field offset: 0x0
  N public const int TargetAbilityConstraintFieldNumber = 8; //Field offset: 0x0
  F bool allowWhileMoving
  F long warmUpTime
  F long firingArcHalfAngle
  F ProjectileConfig projectileData
  F bool selfDestruct
  F readonly RepeatedField<AttackAbilityUpgrade> upgrades
  F readonly RepeatedField<WeaponConfig> secondaryWeaponData
  F TargetAbilityConstraint targetAbilityConstraint
  F uint targetPriorityFiltersKey
  F LabelFilter splashDamageFilter

===== AttackModifierConfig =====
  N public const int KeyFieldNumber = 1; //Field offset: 0x0
  N public const int AttackFilterFieldNumber = 2; //Field offset: 0x0
  N public const int TargetFilterFieldNumber = 3; //Field offset: 0x0
  N public const int DamageModifierTypeFieldNumber = 4; //Field offset: 0x0
  N public const int DamageModifierValueFieldNumber = 5; //Field offset: 0x0
  F uint key
  F LabelFilter attackFilter
  F LabelFilter targetFilter
  F AttributeModifierType damageModifierType
  F long damageModifierValue

===== AttributeModifierType =====
  E AttributeModifierType AttrModAdditive = 0, AttrModMultiplicative = 1,

===== BuildExpansionAbility =====

===== CancelDelayedCommandAbility =====

===== Charges =====
  N public const int MaxAmountFieldNumber = 1; //Field offset: 0x0
  N public const int StartCountFieldNumber = 2; //Field offset: 0x0
  N public const int CooldownFieldNumber = 3; //Field offset: 0x0
  N public const int LifetimeMaxRechargesFieldNumber = 4; //Field offset: 0x0
  F long maxAmount
  F long startCount
  F long cooldown
  F long lifetimeMaxRecharges

===== ContinuesAreaDamageAbility =====
  N public const int PulseTimeGapFieldNumber = 1; //Field offset: 0x0
  N public const int DamagePerSecondFieldNumber = 2; //Field offset: 0x0
  N public const int AllowStackingFieldNumber = 3; //Field offset: 0x0
  N public const int AreaPresentationLabelFieldNumber = 4; //Field offset: 0x0
  N public const int DamagePresentationLabelFieldNumber = 5; //Field offset: 0x0
  F long pulseTimeGap
  F long damagePerSecond
  F bool allowStacking
  F uint areaPresentationLabel
  F uint damagePresentationLabel

===== CreateEntityAction =====
  N public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
  N public const int ArmyIdFieldNumber = 2; //Field offset: 0x0
  N public const int InitialPositionFieldNumber = 3; //Field offset: 0x0
  N public const int InitialRotationFieldNumber = 4; //Field offset: 0x0
  N public const int UnitSetupDataFieldNumber = 5; //Field offset: 0x0
  F uint entityType
  F uint armyId
  F Position initialPosition
  F Rotation initialRotation
  F readonly RepeatedField<UnitSetupData> unitSetupData

===== CreateUnitAbility =====
  N public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
  N public const int DebugIgnoreCostFieldNumber = 2; //Field offset: 0x0
  F uint entityType
  F bool debugIgnoreCost

===== CreateUnitFromDeckAbility =====
  N public const int DeckSlotFieldNumber = 1; //Field offset: 0x0
  F int deckSlot

===== DespawnAbility =====
  N public const int TimeToDespawnFieldNumber = 1; //Field offset: 0x0
  F long timeToDespawn

===== EnterTargetAbility =====
  N public const int LoadSizeFieldNumber = 1; //Field offset: 0x0
  F long loadSize

===== EntityAttributeModifier =====
  N public const int ModifierTypeFieldNumber = 1; //Field offset: 0x0
  N public const int AttributeFieldNumber = 2; //Field offset: 0x0
  F AttributeModifierType modifierType
  F EntityAttribute attribute

===== GrantImmunityArmyAbility =====
  N public const int ImmunityTargetFilterFieldNumber = 1; //Field offset: 0x0
  F LabelFilter immunityTargetFilter

===== GrantModifierArmyAbility =====
  N public const int ModifierTargetFilterFieldNumber = 1; //Field offset: 0x0
  N public const int ModifierKeyFieldNumber = 2; //Field offset: 0x0
  F LabelFilter modifierTargetFilter
  F uint modifierKey

===== HoldPositionAbility =====

===== InputAction =====
  N public const int ExecuteCommandFieldNumber = 1; //Field offset: 0x0
  N public const int CreateEntityFieldNumber = 2; //Field offset: 0x0
  N public const int JoinArmyFieldNumber = 3; //Field offset: 0x0
  N public const int DebugCommandFieldNumber = 4; //Field offset: 0x0
  N public const int UiCommandFieldNumber = 5; //Field offset: 0x0
  F object action
  F ActionOneofCase actionCase

===== InputActionQueue =====
  N public const int ActionsFieldNumber = 1; //Field offset: 0x0
  F readonly RepeatedField<InputAction> actions

===== InputActions =====
  N public const int PlayerInputActionsFieldNumber = 6; //Field offset: 0x0
  N public const int DebugSystemChecksumMismatchesFieldNumber = 5; //Field offset: 0x0
  N public const int SpectatorCountFieldNumber = 7; //Field offset: 0x0
  N public const int DebugGameTimeStepMsFieldNumber = 3; //Field offset: 0x0
  N public const int DebugGameSpeedFieldNumber = 4; //Field offset: 0x0
  N public const int DebugFramesPerSecondFieldNumber = 2; //Field offset: 0x0
  N public const int GameFrameFieldNumber = 1; //Field offset: 0x0
  F int gameFrame
  F int debugFramesPerSecond
  F int debugGameTimeStepMs
  F float debugGameSpeed
  F readonly RepeatedField<Boolean> debugSystemChecksumMismatches
  F readonly RepeatedField<InputActionsByPlayer> playerInputActions
  F int spectatorCount

===== InputActionsByPlayer =====
  N public const int PlayerHandleFieldNumber = 1; //Field offset: 0x0
  N public const int ActionsFieldNumber = 2; //Field offset: 0x0
  N public const int DebugClientFrameMarkersFieldNumber = 3; //Field offset: 0x0
  F PlayerGameHandle playerHandle
  F readonly RepeatedField<InputAction> actions
  F readonly RepeatedField<Int32> debugClientFrameMarkers

===== InputActionsEncoded =====
  N public const int InputActionsFieldNumber = 1; //Field offset: 0x0
  F ByteString inputActions

===== JoinArmyAction =====
  N public const int ArmyIdFieldNumber = 1; //Field offset: 0x0
  N public const int DeckFieldNumber = 2; //Field offset: 0x0
  N public const int BannerIdFieldNumber = 3; //Field offset: 0x0
  N public const int PortraitIdFieldNumber = 4; //Field offset: 0x0
  F uint armyId
  F Deck deck
  F uint bannerId
  F uint portraitId

===== LoadTargetAbility =====
  N public const int LoadCapacityFieldNumber = 1; //Field offset: 0x0
  N public const int WhileContainingModifierKeysFieldNumber = 2; //Field offset: 0x0
  F long loadCapacity
  F readonly RepeatedField<UInt32> whileContainingModifierKeys

===== ModifierConfig =====
  N public const int KeyFieldNumber = 1; //Field offset: 0x0
  N public const int ModifiersFieldNumber = 2; //Field offset: 0x0
  N public const int ApplyLabelsFieldNumber = 3; //Field offset: 0x0
  N public const int RemoveLabelsFieldNumber = 4; //Field offset: 0x0
  N public const int PresentationLabelFieldNumber = 5; //Field offset: 0x0
  F uint key
  F readonly RepeatedField<EntityAttributeModifier> modifiers
  F readonly RepeatedField<UInt32> applyLabels
  F readonly RepeatedField<UInt32> removeLabels
  F uint presentationLabel

===== MoveAbility =====

===== OutOfCombatUpgrade =====
  N public const int PrerequisiteFieldNumber = 1; //Field offset: 0x0
  N public const int ModifierKeyFieldNumber = 2; //Field offset: 0x0
  F Prerequisite prerequisite
  F uint modifierKey

===== PatrolAbility =====

===== PerformActionAbility =====
  N public const int RemoveModifierCompleteKeysFieldNumber = 7; //Field offset: 0x0
  N public const int PerformTimeFieldNumber = 1; //Field offset: 0x0
  N public const int RemoveModifierInstantKeysFieldNumber = 6; //Field offset: 0x0
  N public const int PerformArcHalfAngleFieldNumber = 2; //Field offset: 0x0
  N public const int AddModifierCompleteKeysFieldNumber = 5; //Field offset: 0x0
  N public const int PerformActionsFieldNumber = 3; //Field offset: 0x0
  N public const int AddModifierInstantKeysFieldNumber = 4; //Field offset: 0x0
  F long performTime
  F long performArcHalfAngle
  F readonly RepeatedField<PerformActionConfig> performActions
  F readonly RepeatedField<UInt32> addModifierInstantKeys
  F readonly RepeatedField<UInt32> addModifierCompleteKeys
  F readonly RepeatedField<UInt32> removeModifierInstantKeys
  F readonly RepeatedField<UInt32> removeModifierCompleteKeys

===== PerformActionConfig =====
  N public const int PerformSummonFieldNumber = 1; //Field offset: 0x0
  N public const int PerformTeleportFieldNumber = 2; //Field offset: 0x0
  N public const int PerformTeleportToNearestFieldNumber = 3; //Field offset: 0x0
  F object performAction
  F PerformActionOneofCase performActionCase

===== PlaceUnitAbility =====
  N public const int EntityTypeFieldNumber = 1; //Field offset: 0x0
  F uint entityType

===== Prerequisite =====
  N public const int TechBuildingFieldNumber = 1; //Field offset: 0x0
  N public const int TechTierFieldNumber = 2; //Field offset: 0x0
  N public const int LabelFilterFieldNumber = 3; //Field offset: 0x0
  F uint techBuilding
  F uint techTier
  F LabelFilter labelFilter

===== ProjectileConfig =====
  N public const int PreIgnitionLabelFieldNumber = 9; //Field offset: 0x0
  N public const int GravityFieldNumber = 8; //Field offset: 0x0
  N public const int IgnitionTimerFieldNumber = 7; //Field offset: 0x0
  N public const int SalvoCountFieldNumber = 6; //Field offset: 0x0
  N public const int LeadLagFactorFieldNumber = 10; //Field offset: 0x0
  N public const int HomeAbilityFieldNumber = 4; //Field offset: 0x0
  N public const int VisualRotationFactorFieldNumber = 5; //Field offset: 0x0
  N public const int LaunchSpeedFieldNumber = 3; //Field offset: 0x0
  N public const int AccelerationFieldNumber = 2; //Field offset: 0x0
  N public const int ProjectileTypeFieldNumber = 1; //Field offset: 0x0
  F uint projectileType
  F long acceleration
  F long launchSpeed
  F long homeAbility
  F long visualRotationFactor
  F int salvoCount
  F long ignitionTimer
  F long gravity
  F uint preIgnitionLabel
  F long leadLagFactor

===== RallyPointAbility =====

===== ResourceCost =====
  N public const int HealthPercentFieldNumber = 1; //Field offset: 0x0
  N public const int PrimaryResourceFieldNumber = 2; //Field offset: 0x0
  N public const int SecondaryResourceFieldNumber = 3; //Field offset: 0x0
  F long healthPercent
  F long primaryResource
  F long secondaryResource

===== SelfDestructAbility =====

===== SelfDestructDeniedAbility =====

===== SetupAbility =====
  N public const int SetupTimeFieldNumber = 1; //Field offset: 0x0
  N public const int AddModifierInstantKeysFieldNumber = 2; //Field offset: 0x0
  N public const int AddModifierCompleteKeysFieldNumber = 3; //Field offset: 0x0
  N public const int RemoveModifierInstantKeysFieldNumber = 4; //Field offset: 0x0
  N public const int RemoveModifierCompleteKeysFieldNumber = 5; //Field offset: 0x0
  F long setupTime
  F readonly RepeatedField<UInt32> addModifierInstantKeys
  F readonly RepeatedField<UInt32> addModifierCompleteKeys
  F readonly RepeatedField<UInt32> removeModifierInstantKeys
  F readonly RepeatedField<UInt32> removeModifierCompleteKeys

===== SpawnWorkerAbility =====

===== StatusEffectConfig =====
  N public const int KeyFieldNumber = 1; //Field offset: 0x0
  N public const int LifetimeFieldNumber = 2; //Field offset: 0x0
  N public const int InterruptOnAttackFieldNumber = 3; //Field offset: 0x0
  N public const int ModifierKeysFieldNumber = 4; //Field offset: 0x0
  F uint key
  F long lifetime
  F bool interruptOnAttack
  F readonly RepeatedField<UInt32> modifierKeys

===== TargetAbilityConstraint =====
  N public const int RequiredFilterFieldNumber = 1; //Field offset: 0x0
  N public const int TargetFilterFieldNumber = 2; //Field offset: 0x0
  N public const int RangeFieldNumber = 3; //Field offset: 0x0
  N public const int ActivatedArmyFilterFieldNumber = 5; //Field offset: 0x0
  F LabelFilter requiredFilter
  F LabelFilter targetFilter
  F long range
  F uint activatedArmyFilter

===== TargetGroundCommandData =====
  N public const int PositionFieldNumber = 1; //Field offset: 0x0
  F Position position

===== TargetPriorityFilter =====
  N public const int FilterFieldNumber = 1; //Field offset: 0x0
  N public const int LowThreatFieldNumber = 2; //Field offset: 0x0
  F LabelFilter filter
  F bool lowThreat

===== TargetPriorityFilterConfig =====
  N public const int KeyFieldNumber = 1; //Field offset: 0x0
  N public const int TargetPriorityFiltersFieldNumber = 2; //Field offset: 0x0
  F uint key
  F readonly RepeatedField<TargetPriorityFilter> targetPriorityFilters

===== TargetUnitCommandData =====
  N public const int TargetEntityIdFieldNumber = 1; //Field offset: 0x0
  N public const int IsFocusFireFieldNumber = 2; //Field offset: 0x0
  N public const int IsStickyPriorityTargetFieldNumber = 3; //Field offset: 0x0
  F uint targetEntityId
  F bool isFocusFire
  F bool isStickyPriorityTarget

===== UnitSetupData =====
  N public const int ExpansionFieldNumber = 1; //Field offset: 0x0
  N public const int FundSourceFieldNumber = 2; //Field offset: 0x0
  N public const int WorkerLocationsFieldNumber = 3; //Field offset: 0x0
  F object unitSetupData
  F UnitSetupDataOneofCase unitSetupDataCase

===== UnitUpgrade =====
  N public const int PrerequisiteFieldNumber = 1; //Field offset: 0x0
  N public const int AttributeModifierKeyFieldNumber = 2; //Field offset: 0x0
  F Prerequisite prerequisite
  F uint attributeModifierKey

===== UnloadAbility =====
  N public const int UnloadRangeFieldNumber = 1; //Field offset: 0x0
  N public const int UnloadDelayFieldNumber = 2; //Field offset: 0x0
  F long unloadRange
  F long unloadDelay

===== UpgradeAbility =====
  N public const int UpgradeTechBuildingFieldNumber = 1; //Field offset: 0x0
  F object upgrade
  F UpgradeOneofCase upgradeCase

===== UpgradeTechBuilding =====
  N public const int TechBuildingFieldNumber = 1; //Field offset: 0x0
  N public const int ResearchTimeMsFieldNumber = 2; //Field offset: 0x0
  N public const int TechTierFieldNumber = 3; //Field offset: 0x0
  F uint techBuilding
  F long researchTimeMs
  F uint techTier

===== WorkerAbility =====

===== WorkerLocationsComponent =====
  N public const int SpawnLocationsFieldNumber = 1; //Field offset: 0x0
  F readonly RepeatedField<Hardpoint> spawnLocations
```

---

## Voir aussi

- [`../09_modele_de_donnees.md`](../09_modele_de_donnees.md)
- [`../14_aptitudes_specifiques.md`](../14_aptitudes_specifiques.md)
- [`../10_assets_et_chargement.md`](../10_assets_et_chargement.md)
