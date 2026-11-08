# Annexe — `Sim` et `Uncapped.Flatbuffers`

Généré le 2026-11-08. **Ne pas éditer.**

Ces types ne sont pas du protobuf : ce sont des enums, structures et
tables FlatBuffers du runtime de simulation. Ils ne transitent pas par
les enveloppes gRPC ; ils servent à lire/écrire les tampons de
simulation et de debug.

## Namespace `Sim` — 10 fichiers

### `DeckSlotFlags` (enum)

- Fichier : `Sim/DeckSlotFlags.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `DeckSlotNone` |
| 1 | `DeckSlotCore` |
| 2 | `DeckSlotAdvancedCore` |
| 4 | `DeckSlotFoundry` |
| 8 | `DeckSlotAdvancedFoundry` |
| 16 | `DeckSlotStarforge` |
| 32 | `DeckSlotAdvancedStarforge` |
| 64 | `DeckSlotWild` |
| 128 | `DeckSlotWildAnyFoundry` |
| 256 | `DeckSlotWildAnyStarforge` |

### `SimBuffer` (struct)

- Fichier : `Sim/SimBuffer.cs`

| Membre | Type |
|---|---|
| `Data` | `IntPtr` |
| `DataSize` | `uint` |

### `SimCellDataHeader` (struct)

- Fichier : `Sim/SimCellDataHeader.cs`

| Membre | Type |
|---|---|
| `NumVertsX` | `int` |
| `NumVertsZ` | `int` |
| `CellSize` | `long` |

### `SimLogFlag` (enum)

- Fichier : `Sim/SimLogFlag.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `SimLogFlagNone` |
| 1 | `SimLogFlagToFile` |
| 2 | `SimLogFlagToConsole` |

### `SimLogType` (enum)

- Fichier : `Sim/SimLogType.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `SimLogInfo` |
| 1 | `SimLogDebug` |
| 2 | `SimLogWarning` |
| 3 | `SimLogError` |
| 4 | `SimLogFatalError` |

### `SimMapCellFlag` (enum)

- Fichier : `Sim/SimMapCellFlag.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `SimMapCellFlagNone` |
| 1 | `SimMapCellFlagPathable` |

### `SimMapData` (classe)

- Fichier : `Sim/SimMapData.cs`

| Membre | Type |
|---|---|
| `Cells` | `SimBuffer` |

### `SimSystemIdentificationAttribute` (struct)

- Fichier : `Sim/SimSystemIdentificationAttribute.cs`

| Membre | Type |
|---|---|
| `Name` | `string` |

### `TechBuilding` (enum)

- Fichier : `Sim/TechBuilding.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `TechBuildingNone` |
| 1 | `TechBuildingFoundry` |
| 2 | `TechBuildingStarforge` |
| 3 | `TechBuildingCount` |

### `TechTier` (enum)

- Fichier : `Sim/TechTier.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `TechTierNone` |
| 1 | `TechTierResearchedBasic` |
| 2 | `TechTierResearchedAdvanced` |
| 2 | `TechTierMaxResearchLevel` |

## Namespace `Uncapped.Flatbuffers` — 89 fichiers

### `AIDebugCommand` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AIDebugCommand.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Cmdtype` | `uint` |
| `Reason` | `uint` |
| `Target` | `uint` |
| `X` | `float` |
| `Z` | `float` |

### `AIDebugPosition` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AIDebugPosition.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Groupid` | `uint` |
| `X` | `float` |
| `Z` | `float` |

### `AIFuzzyInfo` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AIFuzzyInfo.cs`

| Membre | Type |
|---|---|
| `AiIssuedCommendsLength` | `int` |
| `AiMovePointsLength` | `int` |
| `Armyid` | `uint` |
| `ByteBufferPosition` | `int` |
| `HqLength` | `int` |
| `TacticalGroupLength` | `int` |
| `UnitGroupsAbilityLength` | `int` |
| `UnitGroupsLength` | `int` |

### `AIUnitDataFloat` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AIUnitDataFloat.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Datatype` | `AIUnitDataFloatType` |
| `Entitytype` | `uint` |
| `Value` | `float` |

### `AIUnitDataFloatType` (enum)

- Fichier : `Uncapped/Flatbuffers/AIUnitDataFloatType.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `AirPower` |
| 1 | `AntiAirPower` |
| 2 | `GroundPower` |
| 3 | `SupplyOverrideForBuilding` |

### `AIUnitDataTag` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AIUnitDataTag.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Datatype` | `AIUnitDataTagType` |
| `Entitytype` | `uint` |

### `AIUnitDataTagType` (enum)

- Fichier : `Uncapped/Flatbuffers/AIUnitDataTagType.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `AntiAirOnly` |

### `AbilityUseTrack` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AbilityUseTrack.cs`

| Membre | Type |
|---|---|
| `AbilityKey` | `int` |
| `ArmyId` | `uint` |
| `ByteBufferPosition` | `int` |
| `Count` | `int` |

### `ActivationDataBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ActivationDataBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `ProgressLength` | `int` |

### `Arithmetic` (enum)

- Fichier : `Uncapped/Flatbuffers/Arithmetic.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `Addition` |
| 1 | `Subtraction` |
| 2 | `Multiplication` |
| 3 | `Division` |
| 4 | `Min` |
| 5 | `Max` |

### `ArmyResources` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ArmyResources.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CurrentSupplyUsed` | `int` |
| `MaxSupply` | `int` |
| `Primary` | `int` |
| `PrimaryGathered` | `int` |
| `PrimaryLost` | `int` |
| `Secondary` | `int` |
| `SecondaryGathered` | `int` |
| `SecondaryLost` | `int` |

### `ArmyResourcesBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ArmyResourcesBuffer.cs`

| Membre | Type |
|---|---|
| `ArmyIdsLength` | `int` |
| `ArmyResourcesDataLength` | `int` |
| `ByteBufferPosition` | `int` |

### `ArrayRange` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ArrayRange.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `LookupFirstLength` | `int` |
| `LookupLastLength` | `int` |

### `AttackCycleInfo` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AttackCycleInfo.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CycleLength` | `float` |
| `CycleProgress` | `float` |
| `ElapsedTime` | `float` |
| `State` | `AttackCycleState` |

### `AttackCycleInfoBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/AttackCycleInfoBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CycleInfoLength` | `int` |
| `EntitiesLength` | `int` |

### `AttackCycleState` (enum)

- Fichier : `Uncapped/Flatbuffers/AttackCycleState.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `None` |
| 1 | `Warmup` |
| 2 | `Attack` |
| 3 | `Cooldown` |

### `BalanceOfPower` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/BalanceOfPower.cs`

| Membre | Type |
|---|---|
| `BalanceOfPowerActive` | `bool` |
| `BalanceOfPowerTimeLeft` | `float` |
| `ByteBufferPosition` | `int` |
| `HealthAsPercentageLength` | `int` |
| `PercentageOfPowerLength` | `int` |
| `ScoreLength` | `int` |
| `SuddenDeathActive` | `bool` |

### `CellShape` (enum)

- Fichier : `Uncapped/Flatbuffers/CellShape.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `OpenCell` |
| 7 | `OpenMinMax` |
| 11 | `OpenMaxMax` |
| 13 | `OpenMaxMin` |
| 14 | `OpenMinMin` |
| 15 | `BlockedCell` |

### `ConvexCorner` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ConvexCorner.cs`

| Membre | Type |
|---|---|
| `Apex` | `Vec2` |
| `ByteBufferPosition` | `int` |
| `DualWedge` | `DualWedge` |

### `ConvexCornerData` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ConvexCornerData.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `ConvexCornersLength` | `int` |
| `CornerConnectedComponentLength` | `int` |

### `CrispOutput` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/CrispOutput.cs`

| Membre | Type |
|---|---|
| `ApplyTo` | `uint` |
| `Arithmetic` | `Arithmetic` |
| `ByteBufferPosition` | `int` |
| `CrispWeight` | `float` |

### `CrispWeight` (enum)

- Fichier : `Uncapped/Flatbuffers/CrispWeight.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `Custom` |
| 1 | `ArmySize_Max` |
| 2 | `ArmySize_Large` |
| 3 | `ArmySize_Medium` |
| 4 | `ArmySize_Small` |
| 5 | `ArmySize_insignificant` |
| 6 | `Unused_Max_Build_Expansion` |
| 7 | `Unused_Max_Upgrade_Tech_Count` |
| 8 | `Commitment_Small` |
| 9 | `Commitment_Medium` |
| 10 | `Commitment_Large` |
| 11 | `Discourage_Small` |
| 12 | `Discourage_Medium` |
| 13 | `Discourage_Large` |
| 14 | `HQHealthPercentBelowRequiredRageQuit` |
| 15 | `NoEmoteAllowed` |
| 16 | `DepthFirstUpgrade` |
| 17 | `Upgrade_FoundryTech_Count` |
| 18 | `Upgrade_StarForgeTech_Count` |
| 19 | `BaseDefenseScore` |
| 20 | `Unused_AllowToIgnoreUnsafeThreat` |
| 21 | `BaseDamagedTargetScore` |
| 22 | `AntiAirPowerMeasureDistance` |
| 23 | `GroundPowerMeasureDistance` |
| 24 | `AntiAirDirectCombatPowerMultiplier` |
| 25 | `RecallToAttackPowerLossThreshold` |
| 26 | `ChanceNeverRageQuit` |
| 27 | `BuiltBaseDefenseScore` |
| 28 | `OverSupplyAmountForMatchingArmySize` |
| 29 | `TargetRank_AirBias` |
| 30 | `EngageCommitTime_Min` |
| 31 | `EngageCommitTime_Max` |
| 32 | `Unused_RushReservePercent` |
| 33 | `ReserveCriticalMassLimit` |
| 34 | `Unused_BuildExpandBeforeTechChance` |
| 35 | `Unused_NumNearestBaseToConsiderForAttack` |
| 36 | `WorkerHarassArmySizePercentMax` |
| 37 | `AvoidAttackEnemyHQ` |
| 38 | `WorkerHarassArmySizePercentMin` |
| 39 | `HarassWaitForWorkerSpawn` |
| 40 | `MustTechAfterXEpansion` |
| 41 | `Unussed_AntiAirReservePercent` |
| 42 | `MinTimeBetweenTechOrExpansion` |
| 43 | `MatchArmyWhenBehind` |
| 44 | `Unused_EnemyNoDefenseBonusByPower` |

### `CrispWeightValue` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/CrispWeightValue.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CrispWeight` | `CrispWeight` |
| `Value` | `float` |

### `Deck` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Deck.cs`

| Membre | Type |
|---|---|
| `AbilitiesLength` | `int` |
| `ByteBufferPosition` | `int` |
| `EntitlementsLength` | `int` |
| `TypesLength` | `int` |

### `DualWedge` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/DualWedge.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `FromNormalAngle` | `float` |
| `ToNormalAngle` | `float` |

### `EdgeData` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EdgeData.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `End` | `Vec2` |
| `Start` | `Vec2` |

### `Entitlement` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Entitlement.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CosmeticAssetKeysLength` | `int` |
| `InventoryServiceId` | `uint` |

### `EntityAbilityChargesBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityAbilityChargesBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `ChargesLength` | `int` |
| `Lookup` | `Nullable<ArrayRange>` |

### `EntityCapacityBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityCapacityBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CapacitiesLength` | `int` |
| `EntitiesLength` | `int` |

### `EntityCommands` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityCommands.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CommandsLength` | `int` |
| `Lookup` | `Nullable<ArrayRange>` |

### `EntityHQDataBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityHQDataBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `HqDataLength` | `int` |

### `EntityHealthBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityHealthBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CurrentDamageLength` | `int` |
| `EntitiesLength` | `int` |
| `MaxHealthLength` | `int` |

### `EntityIntBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityIntBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `ValuesLength` | `int` |

### `EntityStatusEffectsBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityStatusEffectsBuffer.cs`

| Membre | Type |
|---|---|
| `ActiveStatusLength` | `int` |
| `ByteBufferPosition` | `int` |
| `Lookup` | `Nullable<ArrayRange>` |
| `RelativeTimeLength` | `int` |

### `EntityTechInfoBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityTechInfoBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `TechInfoLength` | `int` |

### `EntityVec3Buffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityVec3Buffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `VectorsLength` | `int` |

### `EntityVec4Buffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/EntityVec4Buffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `VectorsLength` | `int` |

### `ExpansionTimeStamp` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ExpansionTimeStamp.cs`

| Membre | Type |
|---|---|
| `ArmyId` | `uint` |
| `ByteBufferPosition` | `int` |
| `Frame` | `int` |
| `Order` | `int` |

### `Fuzzy` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Fuzzy.cs`

| Membre | Type |
|---|---|
| `AiunitdataFloatsLength` | `int` |
| `AiunitdataTagsLength` | `int` |
| `AllowedBuildUnitTypeLength` | `int` |
| `ByteBufferPosition` | `int` |
| `CrispWeightsLength` | `int` |
| `FuzzesetsLength` | `int` |
| `HqRulesLength` | `int` |
| `TacticalGroupRulesLength` | `int` |
| `UnitAbilityRulesLength` | `int` |
| `UnitRulesLength` | `int` |

### `FuzzyDebug` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/FuzzyDebug.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `InputsLength` | `int` |
| `OutputLength` | `int` |
| `RulesSetsLength` | `int` |

### `FuzzyRule` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/FuzzyRule.cs`

| Membre | Type |
|---|---|
| `A` | `float` |
| `B` | `float` |
| `ByteBufferPosition` | `int` |
| `C` | `float` |
| `D` | `float` |
| `FuzzySetId` | `FuzzySetId` |
| `Input` | `uint` |
| `Operator` | `OperatorMode` |

### `FuzzyRules` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/FuzzyRules.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CrispOutputsLength` | `int` |
| `Id` | `uint` |
| `RulesLength` | `int` |

### `FuzzySet` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/FuzzySet.cs`

| Membre | Type |
|---|---|
| `A` | `float` |
| `B` | `float` |
| `ByteBufferPosition` | `int` |
| `C` | `float` |
| `D` | `float` |
| `FuzzySetId` | `FuzzySetId` |

### `FuzzySetId` (enum)

- Fichier : `Uncapped/Flatbuffers/FuzzySetId.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `Custom` |
| 1 | `Unused_AttackRange_Medium` |
| 2 | `Unused_AttackRange_Melee` |
| 3 | `EnemyDistance_Far` |
| 4 | `EnemyDistance_Medium` |
| 5 | `EnemyDistance_Close` |
| 6 | `FundPrimary_Overflow` |
| 7 | `FundPrimary_Lots` |
| 8 | `FundPrimary_Medium` |
| 9 | `FundPrimary_Low` |
| 10 | `FundSecondary_Overflow` |
| 11 | `FundSecondary_Lots` |
| 12 | `FundSecondary_Medium` |
| 13 | `FundSecondary_Low` |
| 14 | `Supply_WellUsed` |
| 15 | `Supply_MediumUsed` |
| 16 | `Supply_LowUsed` |
| 17 | `EnemyArmySize_Large` |
| 18 | `EnemyArmySize_Medium` |
| 19 | `EnemyArmySize_Small` |
| 20 | `MyArmySize_Large` |
| 21 | `MyArmySize_Medium` |
| 22 | `MyArmySize_Small` |
| 23 | `AirThreatDefenseless_Absolutely` |
| 24 | `AirThreatDefenseless_High` |
| 25 | `AirThreatDefenseless_Medium` |
| 26 | `AirThreatDefenseless_Low` |
| 27 | `AttackSpeed_Medium` |
| 28 | `AttackSpeed_Slow` |
| 29 | `TurnSpeed_Fast` |
| 30 | `TurnSpeed_Medium` |
| 31 | `TurnSpeed_Slow` |
| 32 | `TimeSinceLastCombat_Long` |
| 33 | `TimeSinceLastCombat_Medium` |
| 34 | `TimeSinceLastCombat_Recent` |
| 35 | `EnemyDistance_OutOfReach` |
| 36 | `SiegeUnitCount_Few` |
| 37 | `SiegeUnitCount_Medium` |
| 38 | `SiegeUnitCount_Large` |
| 39 | `ArmySizeDeltaPercent_Disadvantage` |
| 40 | `ArmySizeDeltaPercent_Even` |
| 41 | `ArmySizeDeltaPercent_Advantage` |
| 42 | `DefenceDistance_OutOfReach` |
| 43 | `DefenceDistance_Far` |
| 44 | `DefenceDistance_Medium` |
| 45 | `DefenceDistance_Close` |
| 46 | `Opponent_Expansions` |
| 47 | `HealthPercent_Healthy` |
| 48 | `HealthPercent_Medium` |
| 49 | `HealthPercent_Danger` |
| 50 | `Opponent_SupplyUsed` |
| 51 | `TechUpCount_None` |
| 52 | `TechUpCount_Beginner` |
| 53 | `TechUpCount_Advanced` |
| 54 | `TechUpCount_Max` |
| 55 | `GameTime_EarlyGame` |
| 56 | `GameTime_MidGame` |
| 57 | `GameTime_LateGame` |
| 58 | `BalanceOfPower_Winning` |
| 59 | `BalanceOfPower_Even` |
| 60 | `BalanceOfPower_Losing` |
| 61 | `FundLostRatio_LosingALot` |
| 62 | `FundLostRatio_Losing` |
| 63 | `FundLostRatio_Even` |
| 64 | `FundLostRatio_Winning` |
| 65 | `FundLostRatio_WinningALot` |
| 66 | `TimeSinceEnemyExpand_Long` |
| 67 | `TimeSinceEnemyExpand_Medium` |
| 68 | `TimeSinceEnemyExpand_Recent` |
| 69 | `SiegeUnitCount_Any` |
| 70 | `TimeSinceScout_Long` |
| 71 | `TimeSinceScout_Medium` |
| 72 | `TimeSinceScout_Recent` |
| 73 | `Scout_Unit_Count_Few` |
| 74 | `Scout_Unit_Count_Medium` |
| 75 | `Scout_Unit_Count_Lots` |
| 76 | `Scout_Unit_Count_None` |
| 77 | `Army_Size_Max` |
| 78 | `WaitToAttackAgain` |
| 79 | `ArmySizeDistanceScaler` |
| 80 | `LowSupplyNewbieStatus` |
| 81 | `TimeToFullScout` |
| 82 | `Zero` |
| 83 | `PeaceTime` |
| 84 | `IsBehind` |
| 85 | `Tech_Upgrade_Remain_Long` |
| 86 | `Tech_Upgrade_Remain_Medium` |
| 87 | `Tech_Upgrade_Remain_AlmostDone` |
| 88 | `TimeSinceTechComplete_Recent` |
| 89 | `TimeSinceTechComplete_Medium` |
| 90 | `TimeSinceTechComplete_Long` |
| 91 | `Ratio100Percent` |
| 92 | `Ratio0Percent` |
| 93 | `AirUnitRatio_ALot` |
| 94 | `AirUnitRatio_Medium` |
| 95 | `AirUnitRatio_Few` |
| 96 | `AirHarassGroupSize_Small` |
| 97 | `AirHarassGroupSize_Medium` |
| 98 | `AirHarassGroupSize_Large` |
| 99 | `TimeAgoUsingTacticalGroup_Recent` |
| 100 | `TimeAgoUsingTacticalGroup_Medium` |
| 101 | `TimeAgoUsingTacticalGroup_Long` |
| 102 | `ArrivedDistance` |
| 103 | `FundPrimary_Depleted` |
| 104 | `FundSecondary_Depleted` |
| 105 | `SituationChangeAwarenessResponseTime_Quick` |
| 106 | `SituationChangeAwarenessResponseTime_Medium` |
| 107 | `SituationChangeAwarenessResponseTime_Long` |
| 108 | `FriendlyPlayerCount_ShareLoad` |
| 109 | `IsEqualAndBehind` |
| 110 | `EnableRecallAfterDamageTaken` |
| 111 | `Unused_Patience_Med` |
| 112 | `Unused_Patience_High` |
| 113 | `ArmySizeDelta_AHead_Large` |
| 114 | `ArmySizeDelta_AHead_Medium` |
| 115 | `ArmySizeDelta_AHead_Small` |
| 116 | `ArmySizeDelta_Even` |
| 117 | `ArmySizeDelta_Behind_Small` |
| 118 | `ArmySizeDelta_Behind_Medium` |
| 119 | `ArmySizeDelta_Behind_Large` |
| 120 | `BuildUnit_FundPrimary_Scale` |
| 121 | `BuildUnit_FundSecondary_Scale` |
| 122 | `IsEqualAndAhead` |
| 123 | `Unused_Concede_Scale` |
| 124 | `AntiAirPowerIsBehindPercentage` |
| 125 | `CancelGroundBaseAttackSupplyBehindPercentage` |
| 126 | `CancelGroundBaseAttackAntiAirBehindPercentage` |
| 127 | `CancelAirBaseAttackAirPowBehindPercentage` |
| 128 | `WinMoreThresholdPrimeFund` |
| 129 | `WinMoreThresholdSecondaryFund` |
| 130 | `Deprecated_WinMoreByBuildMoreExpansion` |
| 131 | `Deprecated_WinMoreMaxAllowedExpansion` |
| 132 | `One` |
| 133 | `Deprecated_WinMoreMaxAllowedTech` |
| 134 | `GameTime_BeginningInit` |
| 135 | `ArmySupplyAheadThreasholdPercentForAttacking` |
| 136 | `MoveSpeed_Fast` |
| 137 | `MoveSpeed_Medium` |
| 138 | `MoveSpeed_Slow` |
| 139 | `DefendPriorityScore_Low` |
| 140 | `DefendPriorityScore_Medium` |
| 141 | `DefendPriorityScore_High` |
| 142 | `DefendPriorityScore_AllIn` |
| 143 | `ArmySizeDeltaPercent_Lost` |
| 144 | `ArmySizeDeltaPercent_Won` |
| 145 | `FundWealthAHead_Low` |
| 146 | `FundWealthAHead_Medium` |
| 147 | `FundWealthAHead_High` |
| 148 | `ArmyPower_Large` |
| 149 | `ArmyPower_Medium` |
| 150 | `ArmyPower_Small` |
| 151 | `FundWealthBehind_Low` |
| 152 | `FundWealthBehind_Medium` |
| 153 | `FundWealthBehind_High` |
| 154 | `FundWealthEven` |
| 155 | `Spread_Very` |
| 156 | `Spread_Medium` |
| 157 | `Spread_Concentrated` |
| 158 | `ExpansionIsBehind` |
| 159 | `NotEnoughExpansion` |
| 160 | `EarlyTechUp` |
| 161 | `TechCount_Few` |
| 162 | `TechCount_Med` |
| 163 | `TechCount_Full` |
| 164 | `EnoughFundToBuildBlue` |
| 165 | `BuildUnit_ArmySize_Even` |
| 166 | `BuildUnit_ArmySize_Behind` |
| 167 | `BuildUnit_ArmySize_AHead` |
| 168 | `BuildUnit_FundSecondary_Floating` |
| 169 | `BuildUnit_HasTech` |
| 170 | `BuildUnit_MaxSupply` |
| 171 | `BuildUnit_DueToThreat` |
| 172 | `KeepSafeDistance_Close` |
| 173 | `KeepSafeDistance_Med` |
| 174 | `KeepSafeDistance_Far` |
| 175 | `KeepSafeDistance_OutOfReach` |

### `GameState` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/GameState.cs`

| Membre | Type |
|---|---|
| `ArmyConcededFlag` | `uint` |
| `ByteBufferPosition` | `int` |
| `GameComplete` | `bool` |
| `GameOverChecksum` | `ulong` |
| `GameOverFrame` | `int` |
| `WinningAlliance` | `uint` |

### `HQData` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/HQData.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CanBuildExpansion` | `bool` |
| `CanCancelDelayCommand` | `bool` |

### `HQDecisionOutputs` (enum)

- Fichier : `Uncapped/Flatbuffers/HQDecisionOutputs.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `DoNothing` |
| 1 | `BuildExpansion` |
| 2 | `BuildAnyUnit` |
| 3 | `BuildAirUnit` |
| 4 | `BuildAntiAirUnitMatchSpyedPowerIncrement` |
| 5 | `BuildAnyUpgrade` |
| 6 | `SendScout` |
| 7 | `SendAttackNearestEnemyExpansion` |
| 8 | `SendAttackSupplyAmount` |
| 9 | `SendDefenseToHighestThreatedBase` |
| 10 | `SendDefenseBySupply` |
| 11 | `SendAttackSupplyArrivePerSecondPercent` |
| 12 | `SendAttackLargestEnemyGroup` |
| 13 | `SendAttackLargestSpyedEnemyGroupMatchingStrength` |
| 14 | `SendAttackArmySizePercentMod` |
| 15 | `SendDefenseArmySizePercentMod` |
| 16 | `BuildFoundryUpgrade` |
| 17 | `BuildStarForgeUpgrade` |
| 18 | `SendAttack` |
| 19 | `SendAttackRandomEnemyExpansionByMatchStrength` |
| 20 | `BuildPrimeFundUnit` |
| 21 | `BuildAnyUnitMatchingSpyedPercent` |
| 22 | `BuildTier2Bias_BySupply` |
| 23 | `SendAttackTier2Bias_Percent` |
| 24 | `SendAttackGlobalMod` |
| 25 | `SendAttackStyleRandomEnemyExpansionBySupply` |
| 26 | `TacticalAllocationAirHarassArmySizeMin` |
| 27 | `TacticalAllocationAnyHarassArmySize` |
| 28 | `NextAirHarassTimeMin` |
| 29 | `NextAirHarassTimeMax` |
| 30 | `TacticalAllocationAirHarassArmySizeMax` |
| 31 | `DelayBetweenAllianceAttackMin` |
| 32 | `DelayBetweenAllianceAttackMax` |
| 33 | `SendDefenseMatchPercent` |
| 34 | `BuildExpansionIncremental` |
| 35 | `MaxRallyAHeadDistancePercent` |
| 36 | `Unused_DelayBetweenAllianceDefenseMin` |
| 37 | `Unused_DelayBetweenAllianceDefenseMax` |
| 38 | `BuildUnitIncrementalAny` |
| 39 | `BuildPrimeORSecondaryCostUnitGate` |
| 40 | `BuildUnitPrimeFundMatchSecondaryFund` |
| 41 | `SendAttackStyleRandomEnemyExpansionBySupplyWithTacticalGroup` |
| 42 | `Deprecated_GainExpansionAdvantageOverEnemy` |
| 43 | `Deprecated_GainTechAdvantageOverEnemy` |
| 44 | `RallyPointOffsetX` |
| 45 | `RallyPointOffsetY` |
| 46 | `Unused_DepthFirstUpgrade` |
| 47 | `DefendStyleTacticalGroup` |
| 48 | `GetAheadByTechOrExpansion` |
| 49 | `GetAheadByTechOrExpansionPerPlayer` |
| 50 | `HarassEnemyBase` |
| 51 | `RushTactic` |
| 52 | `NoBaseAttackAllowed` |
| 53 | `AttackOnlyHQ` |
| 54 | `AttackInDescendingExpansionOrder` |
| 55 | `Unused_IgnoreUnsafeGroundThreatForBaseTradePercent` |
| 56 | `MaxUpgradeTechCount` |
| 57 | `EnemyIgnoreEnemyTargetRankByPowerAmount` |
| 58 | `AntiAirReservePercent` |
| 59 | `MaxExpansionCount` |
| 60 | `BuildExpandBeforeTechChance` |
| 61 | `RushReservePercent` |
| 62 | `UseAllowedUnitSetting` |

### `HQFuzzyInput` (enum)

- Fichier : `Uncapped/Flatbuffers/HQFuzzyInput.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `FundPrimary` |
| 1 | `FundSecondary` |
| 2 | `TotalUsedSupply` |
| 3 | `ExpansionBuilt` |
| 4 | `ArmySizeDelta` |
| 5 | `HQThreat` |
| 6 | `AllBaseThreat` |
| 7 | `OpponentMaxExpansionBuilt` |
| 8 | `TimeSinceAnyCombat` |
| 9 | `TechCount` |
| 10 | `GameTimeSinceStart` |
| 11 | `Deprecated_FundLostRatio` |
| 12 | `TimeSinceEnemyExpand` |
| 13 | `Unused_TotalScoutingUnit` |
| 14 | `Unused_TimeSinceScoutFull` |
| 15 | `HighestThreatGroupSupplyValue` |
| 16 | `HighestThreatGroupDistanceToAllieBase` |
| 17 | `DetectedEnemyTotalSupply` |
| 18 | `HighestThreatBase` |
| 19 | `HighestThreatBaseHealthPercent` |
| 20 | `TimeSinceMyExpansionDestroy` |
| 21 | `NearestEnemyExpansionDefenseSupplyValue` |
| 22 | `AirThreatDefenseless` |
| 23 | `Unused_TimeSinceIssueScoutCommand` |
| 24 | `TimeSinceAttackNearestEnemyExpansion` |
| 25 | `SpyedEnemyTotalSupply` |
| 26 | `Unused_SpyedNearestEnemyExpansionDefenseAvgAwayDistance` |
| 27 | `AllianceArmyFundCost` |
| 28 | `SpyedEnemyTotalFund` |
| 29 | `TimeSinceAttackLargestEnemyGroup` |
| 30 | `TimeSinceAttackLargestSpyedEnemyGroup` |
| 31 | `DetectedEnemyTotalAirUnitSupply` |
| 32 | `TotalAntiAirArmySupply` |
| 33 | `FoundryTechCount` |
| 34 | `StarForgeTechCount` |
| 35 | `MaxEnemyTechCount` |
| 36 | `ExpansionBehindEnemy` |
| 37 | `TechBehindEnemy` |
| 38 | `TimeSinceSendAttackIssued` |
| 39 | `Tier2UpgradeRemaningTime` |
| 40 | `TimeSinceTier2Complete` |
| 41 | `TimeSinceAnyUpgradeComplete` |
| 42 | `TotalAirArmySupply` |
| 43 | `TimeSinceLastAirHarass` |
| 44 | `FriendlyPlayerCount` |
| 45 | `DetectedEnemyTotalFundCost` |
| 46 | `AllianceArmySize` |
| 47 | `TechBehindAlly` |
| 48 | `FoundryTechBehindAlly` |
| 49 | `StarForgeTechBehindAlly` |
| 50 | `ExpansionBehindAlly` |
| 51 | `Unused_Patience` |
| 52 | `ArmySizeDeltaPercent` |
| 53 | `TimeSinceCoreUnderAttack` |
| 54 | `CoreHealthPercent` |
| 55 | `ArmySupplyBehindSpyedEnemyArmy` |
| 56 | `TotalAntiAirPower` |
| 57 | `SpyedTotalAirPower` |
| 58 | `AntiAirPowerBehindSpyedTotalAirPowerPercent` |
| 59 | `FundInbalancePrimeBehindSecondary` |
| 60 | `PrimaryWealthAgainstEnemy` |
| 61 | `SecondaryWealthAgainstEnemy` |
| 62 | `PendingExpansionOrTechupRequest` |
| 63 | `TacticalGroupAttacking` |
| 64 | `ArmySupplyBehindSpyedEnemyArmyPercent` |
| 65 | `TacticalGroupDefending` |
| 66 | `AdvantageBehindEnemy` |
| 67 | `FinishedTechCount` |
| 68 | `ThreatDistanceToPossibleRallyPoints` |
| 69 | `IsSecondExpansionBuilt` |
| 70 | `RageQuitEnabled` |
| 71 | `GetAheadCount` |
| 72 | `Unused_NeedDefendAgainstRush` |
| 73 | `ReservedPrime` |
| 74 | `ReservedSecondary` |
| 75 | `TotalPowerBehindSpyedTotalPowerPercent` |

### `HitByBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/HitByBuffer.cs`

| Membre | Type |
|---|---|
| `AbilityIdsLength` | `int` |
| `ByteBufferPosition` | `int` |
| `HitByEntitiesLength` | `int` |
| `HitEntitiesLength` | `int` |
| `ProjectileHitLength` | `int` |
| `SourceTypeLength` | `int` |
| `SplashHitLength` | `int` |

### `InsufficienciesBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/InsufficienciesBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `InsufficienciesLength` | `int` |

### `Insufficiency` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Insufficiency.cs`

| Membre | Type |
|---|---|
| `AbilityId` | `uint` |
| `ArmyId` | `uint` |
| `ByteBufferPosition` | `int` |
| `InsufficientHealth` | `bool` |
| `InsufficientPrimaryResource` | `bool` |
| `InsufficientSecondaryResource` | `bool` |
| `InsufficientSupply` | `bool` |

### `JoinedPlayer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/JoinedPlayer.cs`

| Membre | Type |
|---|---|
| `Alliance` | `uint` |
| `Army` | `uint` |
| `BannerId` | `uint` |
| `ByteBufferPosition` | `int` |
| `Deck` | `Nullable<Deck>` |
| `Handle` | `Nullable<PlayerHandle>` |
| `PortraitId` | `uint` |

### `LabelSet` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/LabelSet.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `LabelsLength` | `int` |

### `LabelSets` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/LabelSets.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `LabelSets_Length` | `int` |
| `LabelStringsLength` | `int` |

### `LoadCapacity` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/LoadCapacity.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `LoadedCapacitiesLength` | `int` |
| `LoadedCount` | `uint` |
| `MaxCapacity` | `uint` |

### `MapFrame` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/MapFrame.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `ConvexCornerData` | `Nullable<ConvexCornerData>` |
| `GridData` | `Nullable<MapGridData>` |
| `MapBoundaryEdgesLength` | `int` |
| `MinObstacleWidth` | `float` |
| `MinObstacleWidthInv` | `float` |
| `Rect` | `Nullable<Rect>` |

### `MapGridData` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/MapGridData.cs`

| Membre | Type |
|---|---|
| `BaseGridData` | `Nullable<RegularGridData>` |
| `ByteBufferPosition` | `int` |
| `CellConnectedComponentsLength` | `int` |
| `CellShapesLength` | `int` |
| `EdgeObstacleMapLength` | `int` |

### `OperatorMode` (enum)

- Fichier : `Uncapped/Flatbuffers/OperatorMode.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `Default` |
| 1 | `And` |
| 2 | `Or` |
| 3 | `Or_Post` |
| 4 | `And_Post` |

### `OutputInfoDebug` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/OutputInfoDebug.cs`

| Membre | Type |
|---|---|
| `ApplyTo` | `uint` |
| `Arithmetic` | `Arithmetic` |
| `ByteBufferPosition` | `int` |
| `CrispWeight` | `float` |
| `Final` | `float` |
| `Result` | `float` |

### `PlayerHandle` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/PlayerHandle.cs`

| Membre | Type |
|---|---|
| `AiProfileId` | `uint` |
| `ByteBufferPosition` | `int` |
| `FilterName` | `string` |
| `IsAliased` | `bool` |
| `Name` | `string` |
| `PlayerNameLocKeyId` | `long` |
| `SteamId` | `ulong` |

### `Rect` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Rect.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Max` | `Vec2` |
| `Min` | `Vec2` |

### `RegularGridData` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/RegularGridData.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CellCountX` | `uint` |
| `CellCountY` | `uint` |
| `CellSize` | `float` |

### `ResourceBuildingData` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ResourceBuildingData.cs`

| Membre | Type |
|---|---|
| `ActiveWorkerCount` | `uint` |
| `ByteBufferPosition` | `int` |
| `ExpansionOrder` | `uint` |
| `IsBuilt` | `bool` |
| `MaximumWorkerCount` | `uint` |
| `MaxWorkersTotalMiningTime` | `float` |
| `MaxWorkersTotalMiningTimeLeft` | `float` |
| `WasDestroyed` | `bool` |
| `WorkersBeingBuilt` | `uint` |
| `WorkerSpawnLocationsLength` | `int` |
| `WorkerSpawnProgressLength` | `int` |

### `ResourceBuildingDataBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ResourceBuildingDataBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `ResourceBuildingDataLength` | `int` |

### `ResourceTrack` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/ResourceTrack.cs`

| Membre | Type |
|---|---|
| `ArmyId` | `uint` |
| `ByteBufferPosition` | `int` |
| `Primary` | `float` |
| `Secondary` | `float` |

### `RuleInfoDebug` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/RuleInfoDebug.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Fuzzyset` | `FuzzySetId` |
| `Inputindex` | `uint` |
| `Operator` | `OperatorMode` |
| `Result` | `float` |

### `RuleSetDebug` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/RuleSetDebug.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Id` | `uint` |
| `ResultsLength` | `int` |
| `RulesLength` | `int` |

### `SelfDestructAuthorizationBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/SelfDestructAuthorizationBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `DeniedLength` | `int` |
| `EntitiesLength` | `int` |
| `SelfDestructAuthTimeLeftLength` | `int` |

### `SetupTimeBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/SetupTimeBuffer.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EntitiesLength` | `int` |
| `TimeLength` | `int` |

### `SimAbilityCharge` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/SimAbilityCharge.cs`

| Membre | Type |
|---|---|
| `AbilityId` | `uint` |
| `AvailableRecharges` | `int` |
| `ByteBufferPosition` | `int` |
| `Cooldown` | `float` |
| `CurrentCharges` | `float` |
| `MaxCharges` | `int` |

### `SimCommand` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/SimCommand.cs`

| Membre | Type |
|---|---|
| `AbilityId` | `uint` |
| `ByteBufferPosition` | `int` |
| `Position` | `Vec3` |
| `Target` | `uint` |

### `SimFrame` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/SimFrame.cs`

| Membre | Type |
|---|---|
| `Activation` | `Nullable<ActivationDataBuffer>` |
| `AimingRotations` | `Nullable<EntityVec4Buffer>` |
| `ArmyIds` | `Nullable<EntityIntBuffer>` |
| `ArmyResources` | `Nullable<ArmyResourcesBuffer>` |
| `AttackCycles` | `Nullable<AttackCycleInfoBuffer>` |
| `BalanceOfPower` | `Nullable<BalanceOfPower>` |
| `ByteBufferPosition` | `int` |
| `Capacities` | `Nullable<EntityCapacityBuffer>` |
| `Charges` | `Nullable<EntityAbilityChargesBuffer>` |
| `Commands` | `Nullable<EntityCommands>` |
| `Frame` | `int` |
| `GameState` | `Nullable<GameState>` |
| `Health` | `Nullable<EntityHealthBuffer>` |
| `HitEvents` | `Nullable<HitByBuffer>` |
| `Hq` | `Nullable<EntityHQDataBuffer>` |
| `Insufficiencies` | `Nullable<InsufficienciesBuffer>` |
| `Labels` | `Nullable<EntityIntBuffer>` |
| `LocalAlliance` | `uint` |
| `Positions` | `Nullable<EntityVec3Buffer>` |
| `PresentationLabels` | `Nullable<EntityIntBuffer>` |
| `ResouceBuildings` | `Nullable<ResourceBuildingDataBuffer>` |
| `Rotations` | `Nullable<EntityVec4Buffer>` |
| `SelfDestructAuthorizations` | `Nullable<SelfDestructAuthorizationBuffer>` |
| `SetupTimes` | `Nullable<SetupTimeBuffer>` |
| `SimStats` | `Nullable<SimStats>` |
| `SpatialClusters` | `Nullable<EntityIntBuffer>` |
| `States` | `Nullable<EntityIntBuffer>` |
| `StatusEffects` | `Nullable<EntityStatusEffectsBuffer>` |
| `Targets` | `Nullable<EntityIntBuffer>` |
| `TechInfos` | `Nullable<EntityTechInfoBuffer>` |
| `Types` | `Nullable<EntityIntBuffer>` |
| `Velocities` | `Nullable<EntityVec3Buffer>` |

### `SimPlayers` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/SimPlayers.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `PlayersLength` | `int` |
| `Version` | `int` |

### `SimStats` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/SimStats.cs`

| Membre | Type |
|---|---|
| `AbilityUseLength` | `int` |
| `ArmySupplyLength` | `int` |
| `BuiltLength` | `int` |
| `ByteBufferPosition` | `int` |
| `DestroyedExpansionTimestampsLength` | `int` |
| `EffectiveArmyActionsLength` | `int` |
| `ExpansionTimestampsLength` | `int` |
| `KillsLength` | `int` |
| `LossesLength` | `int` |
| `MaxArmySupplyLength` | `int` |
| `ResourcesLength` | `int` |
| `ResourcesSpentLength` | `int` |
| `TechLength` | `int` |
| `TechTimestampsLength` | `int` |
| `TotalArmyActionsLength` | `int` |

### `TacticalGroupInput` (enum)

- Fichier : `Uncapped/Flatbuffers/TacticalGroupInput.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `MoveToRemainingDist` |
| 1 | `DistanceToEnemyHQ` |
| 2 | `PurposeType` |
| 3 | `TimeSinceLastCombat` |
| 4 | `DistanceToNearestEnemyBase` |
| 5 | `TimeSinceGroupFilled` |
| 6 | `SupplySize` |
| 7 | `TimeSinceLastMoveToHarassPosition` |
| 8 | `SelfAntiAirPercent` |
| 9 | `DistanceToSelfHQ` |
| 10 | `DistanceToNearestEnemyBuiltBase` |
| 11 | `AttackingBaseDistance` |
| 12 | `AttackingBaseHealthPercent` |
| 13 | `EntityId` |
| 14 | `FriendlyPowerSize` |
| 15 | `DefendEnemyPowerSize` |
| 16 | `TargetEntityId` |
| 17 | `EngagePowerBehindEnemyPower` |
| 18 | `TargetAirUnitPercent` |
| 19 | `TargetRankScore` |
| 20 | `ThreateningScore` |
| 21 | `FundWealthAhead` |
| 22 | `Target_GroundPower` |
| 23 | `ArmySupplyUsed` |
| 24 | `AdvantageBehindEnemy` |
| 25 | `Target_AntiAirPower` |
| 26 | `AllInActive` |
| 27 | `DamageTakenSinceRetreat` |
| 28 | `TimeSinceRecallAttack` |
| 29 | `RetreatPowerBehindEnemyPower` |
| 30 | `LeaderEntity` |
| 31 | `MyBaseHealth` |
| 32 | `TargetX` |
| 33 | `TargetY` |
| 34 | `AirThreatDefenseless` |
| 35 | `AirThreatDistance` |
| 36 | `Concentration` |
| 37 | `NearestThreatToAnyUnitDist` |
| 38 | `RecallUnitPercent` |
| 39 | `AssistTargetEntityId` |
| 40 | `RecallEngagePowerBehindEnemyPower` |
| 41 | `BestArrvialRatio` |
| 42 | `KeepOffToggle` |
| 43 | `TargetBaseCount` |

### `TacticalGroupOutput` (enum)

- Fichier : `Uncapped/Flatbuffers/TacticalGroupOutput.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `AttackClosestEnemyBase` |
| 1 | `MoveToNextAirHarassTarget` |
| 2 | `BaseTradeAttack` |
| 3 | `Unused_AirAttackThreshold` |
| 4 | `EngageTargetThreshold` |
| 5 | `FocusKillBase` |
| 6 | `Unused_AttackBaseThreshold` |
| 7 | `Unused_AntiAirDefendThreshold` |
| 8 | `AllInCommit` |
| 9 | `StutterStepFrequency` |
| 10 | `ActivateRetreatRecall` |
| 11 | `ShouldGather` |
| 12 | `AllowAssist` |
| 13 | `ActivateAttackRecall` |

### `TechBuilding` (enum)

- Fichier : `Uncapped/Flatbuffers/TechBuilding.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `TechBuildingNone` |
| 1 | `TechBuildingFoundry` |
| 2 | `TechBuildingStarforge` |

### `TechInfo` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/TechInfo.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `FoundryResearchProgress` | `float` |
| `FoundryTier` | `TechTier` |
| `StarForgeResearchProgress` | `float` |
| `StarForgeTier` | `TechTier` |

### `TechTier` (enum)

- Fichier : `Uncapped/Flatbuffers/TechTier.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `TechTierNone` |
| 1 | `TechTierResearchedBasic` |
| 2 | `TechTierResearchedAdvanced` |

### `TechTimeStamp` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/TechTimeStamp.cs`

| Membre | Type |
|---|---|
| `ArmyId` | `uint` |
| `Building` | `TechBuilding` |
| `ByteBufferPosition` | `int` |
| `Frame` | `int` |
| `Tier` | `TechTier` |

### `TechTrack` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/TechTrack.cs`

| Membre | Type |
|---|---|
| `ArmyId` | `uint` |
| `ByteBufferPosition` | `int` |
| `FoundryTier` | `TechTier` |
| `StarForgeTier` | `TechTier` |

### `UnitCosmeticEvents` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/UnitCosmeticEvents.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EventCollectionKeysLength` | `int` |
| `Unit` | `uint` |

### `UnitGroupAbilityOutput` (enum)

- Fichier : `Uncapped/Flatbuffers/UnitGroupAbilityOutput.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `Siege` |
| 1 | `UnSiege` |
| 2 | `Teleport` |
| 3 | `Recall` |
| 4 | `Overclock` |

### `UnitGroupInput` (enum)

- Fichier : `Uncapped/Flatbuffers/UnitGroupInput.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `TotalPower` |
| 1 | `EffectiveGroundPower` |
| 2 | `EffectiveAntiAirPower` |
| 3 | `MainEnemyDistance` |
| 4 | `AvgPosX` |
| 5 | `AvgPosY` |
| 6 | `GroupId` |
| 7 | `Unused_NextFallBackThesdhold` |
| 8 | `Unused_CurrentFallBackThreshold` |
| 9 | `MainKeepAwayDistance` |
| 10 | `NearestNonMainEnemyDistance` |
| 11 | `NearestNonMainKeepAwayDistance` |
| 12 | `MyBaseHealth` |
| 13 | `MaxPossibleReinforcementPercent` |
| 14 | `Unused_ClosestEnemyNextBuildableBaseThreatDelta` |
| 15 | `Unused_ClosestEnemyNextBuildableBaseDist` |
| 16 | `Unused_NextBuildableBaseThreatDelta` |
| 17 | `Unused_NextBuildableBaseDist` |
| 18 | `Unused_ClosestEnemyBaseHealthPercent` |
| 19 | `TotalUsedSupply` |
| 20 | `Unused_RetreatTargetDist` |
| 21 | `Unused_BopPercentageOfPower` |
| 22 | `Unused_FundLostRatio` |
| 23 | `Unused_HighestThreatBaseHealthPercent` |
| 24 | `Unused_TimeCampingInEmptyEnemyExpansion` |
| 25 | `Unused_TimeSinceWitnessEnemyBaseDestruction` |
| 26 | `Unused_SiegeAbilityCount` |
| 27 | `Unused_SiegeDeployeedCount` |
| 28 | `Unused_EnemyUnitSizeRating` |
| 29 | `MainEngagePowerBehindEnemyPower` |
| 30 | `MainRetreatPowerBehindEnemyPower` |
| 31 | `NearestNonMainEngagePowerBehindEnemyPower` |
| 32 | `NearestNonMainRetreatPowerBehindEnemyPower` |

### `UnitMutuallyExclusiveOutput` (enum)

- Fichier : `Uncapped/Flatbuffers/UnitMutuallyExclusiveOutput.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `DoNothing` |
| 1 | `Unused_RecallAttack` |
| 2 | `RecallRetreat` |
| 3 | `GroupUpAtPosition` |
| 4 | `DefendClosestBase` |
| 5 | `DefendHighestThreatBase` |
| 6 | `AttackClosestEnemyBase` |
| 7 | `IdleOnSpot` |
| 8 | `RetreatToRally` |
| 9 | `MainEngageTargetThreshold` |
| 10 | `NearestNonMainEngageTargetThreshold` |

### `UnitTrack` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/UnitTrack.cs`

| Membre | Type |
|---|---|
| `ArmyId` | `uint` |
| `ByteBufferPosition` | `int` |
| `Count` | `int` |
| `Type` | `uint` |

### `Vec2` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Vec2.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `X` | `float` |
| `Y` | `float` |

### `Vec3` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Vec3.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `X` | `float` |
| `Y` | `float` |
| `Z` | `float` |

### `Vec4` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Vec4.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `W` | `float` |
| `X` | `float` |
| `Y` | `float` |
| `Z` | `float` |

## Namespace `Uncapped.Flatbuffers.Debug` — 10 fichiers

### `Color` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/Color.cs`

| Membre | Type |
|---|---|
| `A` | `byte` |
| `B` | `byte` |
| `ByteBufferPosition` | `int` |
| `G` | `byte` |
| `R` | `byte` |

### `DebugResources` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/DebugResources.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `PrimaryGathered` | `int` |
| `PrimaryLost` | `int` |
| `SecondaryGathered` | `int` |
| `SecondaryLost` | `int` |

### `DebugResourcesBuffer` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/DebugResourcesBuffer.cs`

| Membre | Type |
|---|---|
| `ArmyIdsLength` | `int` |
| `ArmyResourcesDataLength` | `int` |
| `ByteBufferPosition` | `int` |

### `DrawCommand` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/DrawCommand.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `Color` | `Nullable<Color>` |
| `Duration` | `float` |
| `PayloadLength` | `int` |
| `ShapeType` | `ShapeType` |
| `Text` | `string` |

### `DrawCommandList` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/DrawCommandList.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `CommandsLength` | `int` |
| `State` | `Nullable<DrawingStateObject>` |

### `DrawingStateObject` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/DrawingStateObject.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `IsClearing` | `bool` |
| `LineWidth` | `float` |

### `ShapeType` (enum)

- Fichier : `Uncapped/Flatbuffers/Debug/ShapeType.cs`

| Nombre | Valeur |
|---:|---|
| 0 | `Line` |
| 1 | `Ray` |
| 2 | `Sphere` |
| 3 | `RectangleXZ` |
| 4 | `RegularPolygon` |
| 5 | `CircleXZ` |
| 6 | `Text` |

### `SimDebugData` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/SimDebugData.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `EnableAllControlLength` | `int` |
| `EnableDamage` | `bool` |
| `EnableFogOfWar` | `bool` |

### `SimDebugInfoFrame` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/SimDebugInfoFrame.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `DebugResources` | `Nullable<DebugResourcesBuffer>` |
| `SimDebugData` | `Nullable<SimDebugData>` |
| `SystemChecksum` | `Nullable<SystemChecksums>` |

### `SystemChecksums` (table FlatBuffers)

- Fichier : `Uncapped/Flatbuffers/Debug/SystemChecksums.cs`

| Membre | Type |
|---|---|
| `ByteBufferPosition` | `int` |
| `ChecksumsLength` | `int` |
