# 10 — Annexe : énumérations et hashs

**Rôle** : source unique des valeurs numériques utilisées par les fiches.
Toutes les valeurs sont extraites des fichiers `DiffableCs` de la build `37822`.

**Convention** : un `0` est presque toujours une valeur « par défaut » ou
« aucune » ; les entrées préfixées `Unused_` / `Deprecated_` / `Unussed_`
existent dans l'enum mais ne doivent pas être utilisées pour de nouveaux
contenus.

---

## 1. Moteur flou

### 1.1 `FuzzySetId` (176 entrées)

Identifie un ensemble flou. Les valeurs 0–91 sont utilisées par les assets
retail ; au-delà, ce sont des ensembles de réglage fins.

| Nom | Valeur |
|---|---:|
| `Custom` | 0 |
| `Unused_AttackRange_Medium` | 1 |
| `Unused_AttackRange_Melee` | 2 |
| `EnemyDistance_Far` | 3 |
| `EnemyDistance_Medium` | 4 |
| `EnemyDistance_Close` | 5 |
| `FundPrimary_Overflow` | 6 |
| `FundPrimary_Lots` | 7 |
| `FundPrimary_Medium` | 8 |
| `FundPrimary_Low` | 9 |
| `FundSecondary_Overflow` | 10 |
| `FundSecondary_Lots` | 11 |
| `FundSecondary_Medium` | 12 |
| `FundSecondary_Low` | 13 |
| `Supply_WellUsed` | 14 |
| `Supply_MediumUsed` | 15 |
| `Supply_LowUsed` | 16 |
| `EnemyArmySize_Large` | 17 |
| `EnemyArmySize_Medium` | 18 |
| `EnemyArmySize_Small` | 19 |
| `MyArmySize_Large` | 20 |
| `MyArmySize_Medium` | 21 |
| `MyArmySize_Small` | 22 |
| `AirThreatDefenseless_Absolutely` | 23 |
| `AirThreatDefenseless_High` | 24 |
| `AirThreatDefenseless_Medium` | 25 |
| `AirThreatDefenseless_Low` | 26 |
| `AttackSpeed_Medium` | 27 |
| `AttackSpeed_Slow` | 28 |
| `TurnSpeed_Fast` | 29 |
| `TurnSpeed_Medium` | 30 |
| `TurnSpeed_Slow` | 31 |
| `TimeSinceLastCombat_Long` | 32 |
| `TimeSinceLastCombat_Medium` | 33 |
| `TimeSinceLastCombat_Recent` | 34 |
| `EnemyDistance_OutOfReach` | 35 |
| `SiegeUnitCount_Few` | 36 |
| `SiegeUnitCount_Medium` | 37 |
| `SiegeUnitCount_Large` | 38 |
| `ArmySizeDeltaPercent_Disadvantage` | 39 |
| `ArmySizeDeltaPercent_Even` | 40 |
| `ArmySizeDeltaPercent_Advantage` | 41 |
| `DefenceDistance_OutOfReach` | 42 |
| `DefenceDistance_Far` | 43 |
| `DefenceDistance_Medium` | 44 |
| `DefenceDistance_Close` | 45 |
| `Opponent_Expansions` | 46 |
| `HealthPercent_Healthy` | 47 |
| `HealthPercent_Medium` | 48 |
| `HealthPercent_Danger` | 49 |
| `Opponent_SupplyUsed` | 50 |
| `TechUpCount_None` | 51 |
| `TechUpCount_Beginner` | 52 |
| `TechUpCount_Advanced` | 53 |
| `TechUpCount_Max` | 54 |
| `GameTime_EarlyGame` | 55 |
| `GameTime_MidGame` | 56 |
| `GameTime_LateGame` | 57 |
| `BalanceOfPower_Winning` | 58 |
| `BalanceOfPower_Even` | 59 |
| `BalanceOfPower_Losing` | 60 |
| `FundLostRatio_LosingALot` | 61 |
| `FundLostRatio_Losing` | 62 |
| `FundLostRatio_Even` | 63 |
| `FundLostRatio_Winning` | 64 |
| `FundLostRatio_WinningALot` | 65 |
| `TimeSinceEnemyExpand_Long` | 66 |
| `TimeSinceEnemyExpand_Medium` | 67 |
| `TimeSinceEnemyExpand_Recent` | 68 |
| `SiegeUnitCount_Any` | 69 |
| `TimeSinceScout_Long` | 70 |
| `TimeSinceScout_Medium` | 71 |
| `TimeSinceScout_Recent` | 72 |
| `Scout_Unit_Count_Few` | 73 |
| `Scout_Unit_Count_Medium` | 74 |
| `Scout_Unit_Count_Lots` | 75 |
| `Scout_Unit_Count_None` | 76 |
| `Army_Size_Max` | 77 |
| `WaitToAttackAgain` | 78 |
| `ArmySizeDistanceScaler` | 79 |
| `LowSupplyNewbieStatus` | 80 |
| `TimeToFullScout` | 81 |
| `Zero` | 82 |
| `PeaceTime` | 83 |
| `IsBehind` | 84 |
| `Tech_Upgrade_Remain_Long` | 85 |
| `Tech_Upgrade_Remain_Medium` | 86 |
| `Tech_Upgrade_Remain_AlmostDone` | 87 |
| `TimeSinceTechComplete_Recent` | 88 |
| `TimeSinceTechComplete_Medium` | 89 |
| `TimeSinceTechComplete_Long` | 90 |
| `Ratio100Percent` | 91 |
| `Ratio0Percent` | 92 |
| `AirUnitRatio_ALot` | 93 |
| `AirUnitRatio_Medium` | 94 |
| `AirUnitRatio_Few` | 95 |
| `AirHarassGroupSize_Small` | 96 |
| `AirHarassGroupSize_Medium` | 97 |
| `AirHarassGroupSize_Large` | 98 |
| `TimeAgoUsingTacticalGroup_Recent` | 99 |
| `TimeAgoUsingTacticalGroup_Medium` | 100 |
| `TimeAgoUsingTacticalGroup_Long` | 101 |
| `ArrivedDistance` | 102 |
| `FundPrimary_Depleted` | 103 |
| `FundSecondary_Depleted` | 104 |
| `SituationChangeAwarenessResponseTime_Quick` | 105 |
| `SituationChangeAwarenessResponseTime_Medium` | 106 |
| `SituationChangeAwarenessResponseTime_Long` | 107 |
| `FriendlyPlayerCount_ShareLoad` | 108 |
| `IsEqualAndBehind` | 109 |
| `EnableRecallAfterDamageTaken` | 110 |
| `Unused_Patience_Med` | 111 |
| `Unused_Patience_High` | 112 |
| `ArmySizeDelta_AHead_Large` | 113 |
| `ArmySizeDelta_AHead_Medium` | 114 |
| `ArmySizeDelta_AHead_Small` | 115 |
| `ArmySizeDelta_Even` | 116 |
| `ArmySizeDelta_Behind_Small` | 117 |
| `ArmySizeDelta_Behind_Medium` | 118 |
| `ArmySizeDelta_Behind_Large` | 119 |
| `BuildUnit_FundPrimary_Scale` | 120 |
| `BuildUnit_FundSecondary_Scale` | 121 |
| `IsEqualAndAhead` | 122 |
| `Unused_Concede_Scale` | 123 |
| `AntiAirPowerIsBehindPercentage` | 124 |
| `CancelGroundBaseAttackSupplyBehindPercentage` | 125 |
| `CancelGroundBaseAttackAntiAirBehindPercentage` | 126 |
| `CancelAirBaseAttackAirPowBehindPercentage` | 127 |
| `WinMoreThresholdPrimeFund` | 128 |
| `WinMoreThresholdSecondaryFund` | 129 |
| `Deprecated_WinMoreByBuildMoreExpansion` | 130 |
| `Deprecated_WinMoreMaxAllowedExpansion` | 131 |
| `One` | 132 |
| `Deprecated_WinMoreMaxAllowedTech` | 133 |
| `GameTime_BeginningInit` | 134 |
| `ArmySupplyAheadThreasholdPercentForAttacking` | 135 |
| `MoveSpeed_Fast` | 136 |
| `MoveSpeed_Medium` | 137 |
| `MoveSpeed_Slow` | 138 |
| `DefendPriorityScore_Low` | 139 |
| `DefendPriorityScore_Medium` | 140 |
| `DefendPriorityScore_High` | 141 |
| `DefendPriorityScore_AllIn` | 142 |
| `ArmySizeDeltaPercent_Lost` | 143 |
| `ArmySizeDeltaPercent_Won` | 144 |
| `FundWealthAHead_Low` | 145 |
| `FundWealthAHead_Medium` | 146 |
| `FundWealthAHead_High` | 147 |
| `ArmyPower_Large` | 148 |
| `ArmyPower_Medium` | 149 |
| `ArmyPower_Small` | 150 |
| `FundWealthBehind_Low` | 151 |
| `FundWealthBehind_Medium` | 152 |
| `FundWealthBehind_High` | 153 |
| `FundWealthEven` | 154 |
| `Spread_Very` | 155 |
| `Spread_Medium` | 156 |
| `Spread_Concentrated` | 157 |
| `ExpansionIsBehind` | 158 |
| `NotEnoughExpansion` | 159 |
| `EarlyTechUp` | 160 |
| `TechCount_Few` | 161 |
| `TechCount_Med` | 162 |
| `TechCount_Full` | 163 |
| `EnoughFundToBuildBlue` | 164 |
| `BuildUnit_ArmySize_Even` | 165 |
| `BuildUnit_ArmySize_Behind` | 166 |
| `BuildUnit_ArmySize_AHead` | 167 |
| `BuildUnit_FundSecondary_Floating` | 168 |
| `BuildUnit_HasTech` | 169 |
| `BuildUnit_MaxSupply` | 170 |
| `BuildUnit_DueToThreat` | 171 |
| `KeepSafeDistance_Close` | 172 |
| `KeepSafeDistance_Med` | 173 |
| `KeepSafeDistance_Far` | 174 |
| `KeepSafeDistance_OutOfReach` | 175 |

> Les noms sont **la seule documentation** de la sémantique : `FundPrimary_Low`
> est l'ensemble « fonds primaires bas », pas un index. Un ensemble `Custom`
> (0) est défini par les quatre points du trapèze dans la règle.

### 1.2 `CrispWeight` (45 entrées)

Poids prédéfini d'une sortie crisp.

| Nom | Valeur |
|---|---:|
| `Custom` | 0 |
| `ArmySize_Max` | 1 |
| `ArmySize_Large` | 2 |
| `ArmySize_Medium` | 3 |
| `ArmySize_Small` | 4 |
| `ArmySize_insignificant` | 5 |
| `Unused_Max_Build_Expansion` | 6 |
| `Unused_Max_Upgrade_Tech_Count` | 7 |
| `Commitment_Small` | 8 |
| `Commitment_Medium` | 9 |
| `Commitment_Large` | 10 |
| `Discourage_Small` | 11 |
| `Discourage_Medium` | 12 |
| `Discourage_Large` | 13 |
| `HQHealthPercentBelowRequiredRageQuit` | 14 |
| `NoEmoteAllowed` | 15 |
| `DepthFirstUpgrade` | 16 |
| `Upgrade_FoundryTech_Count` | 17 |
| `Upgrade_StarForgeTech_Count` | 18 |
| `BaseDefenseScore` | 19 |
| `Unused_AllowToIgnoreUnsafeThreat` | 20 |
| `BaseDamagedTargetScore` | 21 |
| `AntiAirPowerMeasureDistance` | 22 |
| `GroundPowerMeasureDistance` | 23 |
| `AntiAirDirectCombatPowerMultiplier` | 24 |
| `RecallToAttackPowerLossThreshold` | 25 |
| `ChanceNeverRageQuit` | 26 |
| `BuiltBaseDefenseScore` | 27 |
| `OverSupplyAmountForMatchingArmySize` | 28 |
| `TargetRank_AirBias` | 29 |
| `EngageCommitTime_Min` | 30 |
| `EngageCommitTime_Max` | 31 |
| `Unused_RushReservePercent` | 32 |
| `ReserveCriticalMassLimit` | 33 |
| `Unused_BuildExpandBeforeTechChance` | 34 |
| `Unused_NumNearestBaseToConsiderForAttack` | 35 |
| `WorkerHarassArmySizePercentMax` | 36 |
| `AvoidAttackEnemyHQ` | 37 |
| `WorkerHarassArmySizePercentMin` | 38 |
| `HarassWaitForWorkerSpawn` | 39 |
| `MustTechAfterXEpansion` | 40 |
| `Unussed_AntiAirReservePercent` | 41 |
| `MinTimeBetweenTechOrExpansion` | 42 |
| `MatchArmyWhenBehind` | 43 |
| `Unused_EnemyNoDefenseBonusByPower` | 44 |

> `Custom = 0` : le poids réel est dans `CrispOutput.CustomWeight`.
> Pour toutes les autres valeurs, le poids est `CrispValues[Weight]`
> (voir `DefaultCrispValues.asset`).

### 1.3 `OperatorMode` (5 entrées)

| Nom | Valeur |
|---|---:|
| `Default` | 0 |
| `And` | 1 |
| `Or` | 2 |
| `Or_Post` | 3 |
| `And_Post` | 4 |

### 1.4 `Arithmetic` (6 entrées)

| Nom | Valeur |
|---|---:|
| `Addition` | 0 |
| `Subtraction` | 1 |
| `Multiplication` | 2 |
| `Division` | 3 |
| `Min` | 4 |
| `Max` | 5 |

---

## 2. Entrées et sorties de l'IA

### 2.1 `HQFuzzyInput` (76 entrées)

Entrées disponibles pour les règles de QG (`HQRule`).

| Nom | Valeur |
|---|---:|
| `FundPrimary` | 0 |
| `FundSecondary` | 1 |
| `TotalUsedSupply` | 2 |
| `ExpansionBuilt` | 3 |
| `ArmySizeDelta` | 4 |
| `HQThreat` | 5 |
| `AllBaseThreat` | 6 |
| `OpponentMaxExpansionBuilt` | 7 |
| `TimeSinceAnyCombat` | 8 |
| `TechCount` | 9 |
| `GameTimeSinceStart` | 10 |
| `Deprecated_FundLostRatio` | 11 |
| `TimeSinceEnemyExpand` | 12 |
| `Unused_TotalScoutingUnit` | 13 |
| `Unused_TimeSinceScoutFull` | 14 |
| `HighestThreatGroupSupplyValue` | 15 |
| `HighestThreatGroupDistanceToAllieBase` | 16 |
| `DetectedEnemyTotalSupply` | 17 |
| `HighestThreatBase` | 18 |
| `HighestThreatBaseHealthPercent` | 19 |
| `TimeSinceMyExpansionDestroy` | 20 |
| `NearestEnemyExpansionDefenseSupplyValue` | 21 |
| `AirThreatDefenseless` | 22 |
| `Unused_TimeSinceIssueScoutCommand` | 23 |
| `TimeSinceAttackNearestEnemyExpansion` | 24 |
| `SpyedEnemyTotalSupply` | 25 |
| `Unused_SpyedNearestEnemyExpansionDefenseAvgAwayDistance` | 26 |
| `AllianceArmyFundCost` | 27 |
| `SpyedEnemyTotalFund` | 28 |
| `TimeSinceAttackLargestEnemyGroup` | 29 |
| `TimeSinceAttackLargestSpyedEnemyGroup` | 30 |
| `DetectedEnemyTotalAirUnitSupply` | 31 |
| `TotalAntiAirArmySupply` | 32 |
| `FoundryTechCount` | 33 |
| `StarForgeTechCount` | 34 |
| `MaxEnemyTechCount` | 35 |
| `ExpansionBehindEnemy` | 36 |
| `TechBehindEnemy` | 37 |
| `TimeSinceSendAttackIssued` | 38 |
| `Tier2UpgradeRemaningTime` | 39 |
| `TimeSinceTier2Complete` | 40 |
| `TimeSinceAnyUpgradeComplete` | 41 |
| `TotalAirArmySupply` | 42 |
| `TimeSinceLastAirHarass` | 43 |
| `FriendlyPlayerCount` | 44 |
| `DetectedEnemyTotalFundCost` | 45 |
| `AllianceArmySize` | 46 |
| `TechBehindAlly` | 47 |
| `FoundryTechBehindAlly` | 48 |
| `StarForgeTechBehindAlly` | 49 |
| `ExpansionBehindAlly` | 50 |
| `Unused_Patience` | 51 |
| `ArmySizeDeltaPercent` | 52 |
| `TimeSinceCoreUnderAttack` | 53 |
| `CoreHealthPercent` | 54 |
| `ArmySupplyBehindSpyedEnemyArmy` | 55 |
| `TotalAntiAirPower` | 56 |
| `SpyedTotalAirPower` | 57 |
| `AntiAirPowerBehindSpyedTotalAirPowerPercent` | 58 |
| `FundInbalancePrimeBehindSecondary` | 59 |
| `PrimaryWealthAgainstEnemy` | 60 |
| `SecondaryWealthAgainstEnemy` | 61 |
| `PendingExpansionOrTechupRequest` | 62 |
| `TacticalGroupAttacking` | 63 |
| `ArmySupplyBehindSpyedEnemyArmyPercent` | 64 |
| `TacticalGroupDefending` | 65 |
| `AdvantageBehindEnemy` | 66 |
| `FinishedTechCount` | 67 |
| `ThreatDistanceToPossibleRallyPoints` | 68 |
| `IsSecondExpansionBuilt` | 69 |
| `RageQuitEnabled` | 70 |
| `GetAheadCount` | 71 |
| `Unused_NeedDefendAgainstRush` | 72 |
| `ReservedPrime` | 73 |
| `ReservedSecondary` | 74 |
| `TotalPowerBehindSpyedTotalPowerPercent` | 75 |

### 2.2 `UnitGroupInput` (33 entrées)

Entrées des règles d'unités (`UnitRule`, `UnitAbilityRule`).

| Nom | Valeur |
|---|---:|
| `TotalPower` | 0 |
| `EffectiveGroundPower` | 1 |
| `EffectiveAntiAirPower` | 2 |
| `MainEnemyDistance` | 3 |
| `AvgPosX` | 4 |
| `AvgPosY` | 5 |
| `GroupId` | 6 |
| `Unused_NextFallBackThesdhold` | 7 |
| `Unused_CurrentFallBackThreshold` | 8 |
| `MainKeepAwayDistance` | 9 |
| `NearestNonMainEnemyDistance` | 10 |
| `NearestNonMainKeepAwayDistance` | 11 |
| `MyBaseHealth` | 12 |
| `MaxPossibleReinforcementPercent` | 13 |
| `Unused_ClosestEnemyNextBuildableBaseThreatDelta` | 14 |
| `Unused_ClosestEnemyNextBuildableBaseDist` | 15 |
| `Unused_NextBuildableBaseThreatDelta` | 16 |
| `Unused_NextBuildableBaseDist` | 17 |
| `Unused_ClosestEnemyBaseHealthPercent` | 18 |
| `TotalUsedSupply` | 19 |
| `Unused_RetreatTargetDist` | 20 |
| `Unused_BopPercentageOfPower` | 21 |
| `Unused_FundLostRatio` | 22 |
| `Unused_HighestThreatBaseHealthPercent` | 23 |
| `Unused_TimeCampingInEmptyEnemyExpansion` | 24 |
| `Unused_TimeSinceWitnessEnemyBaseDestruction` | 25 |
| `Unused_SiegeAbilityCount` | 26 |
| `Unused_SiegeDeployeedCount` | 27 |
| `Unused_EnemyUnitSizeRating` | 28 |
| `MainEngagePowerBehindEnemyPower` | 29 |
| `MainRetreatPowerBehindEnemyPower` | 30 |
| `NearestNonMainEngagePowerBehindEnemyPower` | 31 |
| `NearestNonMainRetreatPowerBehindEnemyPower` | 32 |

> Attention : plusieurs entrées `Unused_` sont **réellement référencées** par
> les assets retail (7, 18, 20, 21, 22, 23, 24). Le préfixe est historique.

### 2.3 `TacticalGroupInput` (44 entrées)

Entrées des règles de groupe tactique (`TacticalGroupRule`).

| Nom | Valeur |
|---|---:|
| `MoveToRemainingDist` | 0 |
| `DistanceToEnemyHQ` | 1 |
| `PurposeType` | 2 |
| `TimeSinceLastCombat` | 3 |
| `DistanceToNearestEnemyBase` | 4 |
| `TimeSinceGroupFilled` | 5 |
| `SupplySize` | 6 |
| `TimeSinceLastMoveToHarassPosition` | 7 |
| `SelfAntiAirPercent` | 8 |
| `DistanceToSelfHQ` | 9 |
| `DistanceToNearestEnemyBuiltBase` | 10 |
| `AttackingBaseDistance` | 11 |
| `AttackingBaseHealthPercent` | 12 |
| `EntityId` | 13 |
| `FriendlyPowerSize` | 14 |
| `DefendEnemyPowerSize` | 15 |
| `TargetEntityId` | 16 |
| `EngagePowerBehindEnemyPower` | 17 |
| `TargetAirUnitPercent` | 18 |
| `TargetRankScore` | 19 |
| `ThreateningScore` | 20 |
| `FundWealthAhead` | 21 |
| `Target_GroundPower` | 22 |
| `ArmySupplyUsed` | 23 |
| `AdvantageBehindEnemy` | 24 |
| `Target_AntiAirPower` | 25 |
| `AllInActive` | 26 |
| `DamageTakenSinceRetreat` | 27 |
| `TimeSinceRecallAttack` | 28 |
| `RetreatPowerBehindEnemyPower` | 29 |
| `LeaderEntity` | 30 |
| `MyBaseHealth` | 31 |
| `TargetX` | 32 |
| `TargetY` | 33 |
| `AirThreatDefenseless` | 34 |
| `AirThreatDistance` | 35 |
| `Concentration` | 36 |
| `NearestThreatToAnyUnitDist` | 37 |
| `RecallUnitPercent` | 38 |
| `AssistTargetEntityId` | 39 |
| `RecallEngagePowerBehindEnemyPower` | 40 |
| `BestArrvialRatio` | 41 |
| `KeepOffToggle` | 42 |
| `TargetBaseCount` | 43 |

### 2.4 `HQDecisionOutputs` (63 entrées)

Sorties de décision du QG.

| Nom | Valeur |
|---|---:|
| `DoNothing` | 0 |
| `BuildExpansion` | 1 |
| `BuildAnyUnit` | 2 |
| `BuildAirUnit` | 3 |
| `BuildAntiAirUnitMatchSpyedPowerIncrement` | 4 |
| `BuildAnyUpgrade` | 5 |
| `SendScout` | 6 |
| `SendAttackNearestEnemyExpansion` | 7 |
| `SendAttackSupplyAmount` | 8 |
| `SendDefenseToHighestThreatedBase` | 9 |
| `SendDefenseBySupply` | 10 |
| `SendAttackSupplyArrivePerSecondPercent` | 11 |
| `SendAttackLargestEnemyGroup` | 12 |
| `SendAttackLargestSpyedEnemyGroupMatchingStrength` | 13 |
| `SendAttackArmySizePercentMod` | 14 |
| `SendDefenseArmySizePercentMod` | 15 |
| `BuildFoundryUpgrade` | 16 |
| `BuildStarForgeUpgrade` | 17 |
| `SendAttack` | 18 |
| `SendAttackRandomEnemyExpansionByMatchStrength` | 19 |
| `BuildPrimeFundUnit` | 20 |
| `BuildAnyUnitMatchingSpyedPercent` | 21 |
| `BuildTier2Bias_BySupply` | 22 |
| `SendAttackTier2Bias_Percent` | 23 |
| `SendAttackGlobalMod` | 24 |
| `SendAttackStyleRandomEnemyExpansionBySupply` | 25 |
| `TacticalAllocationAirHarassArmySizeMin` | 26 |
| `TacticalAllocationAnyHarassArmySize` | 27 |
| `NextAirHarassTimeMin` | 28 |
| `NextAirHarassTimeMax` | 29 |
| `TacticalAllocationAirHarassArmySizeMax` | 30 |
| `DelayBetweenAllianceAttackMin` | 31 |
| `DelayBetweenAllianceAttackMax` | 32 |
| `SendDefenseMatchPercent` | 33 |
| `BuildExpansionIncremental` | 34 |
| `MaxRallyAHeadDistancePercent` | 35 |
| `Unused_DelayBetweenAllianceDefenseMin` | 36 |
| `Unused_DelayBetweenAllianceDefenseMax` | 37 |
| `BuildUnitIncrementalAny` | 38 |
| `BuildPrimeORSecondaryCostUnitGate` | 39 |
| `BuildUnitPrimeFundMatchSecondaryFund` | 40 |
| `SendAttackStyleRandomEnemyExpansionBySupplyWithTacticalGroup` | 41 |
| `Deprecated_GainExpansionAdvantageOverEnemy` | 42 |
| `Deprecated_GainTechAdvantageOverEnemy` | 43 |
| `RallyPointOffsetX` | 44 |
| `RallyPointOffsetY` | 45 |
| `Unused_DepthFirstUpgrade` | 46 |
| `DefendStyleTacticalGroup` | 47 |
| `GetAheadByTechOrExpansion` | 48 |
| `GetAheadByTechOrExpansionPerPlayer` | 49 |
| `HarassEnemyBase` | 50 |
| `RushTactic` | 51 |
| `NoBaseAttackAllowed` | 52 |
| `AttackOnlyHQ` | 53 |
| `AttackInDescendingExpansionOrder` | 54 |
| `Unused_IgnoreUnsafeGroundThreatForBaseTradePercent` | 55 |
| `MaxUpgradeTechCount` | 56 |
| `EnemyIgnoreEnemyTargetRankByPowerAmount` | 57 |
| `AntiAirReservePercent` | 58 |
| `MaxExpansionCount` | 59 |
| `BuildExpandBeforeTechChance` | 60 |
| `RushReservePercent` | 61 |
| `UseAllowedUnitSetting` | 62 |

### 2.5 `UnitMutuallyExclusiveOutput` (11 entrées)

| Nom | Valeur |
|---|---:|
| `DoNothing` | 0 |
| `Unused_RecallAttack` | 1 |
| `RecallRetreat` | 2 |
| `GroupUpAtPosition` | 3 |
| `DefendClosestBase` | 4 |
| `DefendHighestThreatBase` | 5 |
| `AttackClosestEnemyBase` | 6 |
| `IdleOnSpot` | 7 |
| `RetreatToRally` | 8 |
| `MainEngageTargetThreshold` | 9 |
| `NearestNonMainEngageTargetThreshold` | 10 |

### 2.6 `UnitGroupAbilityOutput` (5 entrées)

| Nom | Valeur |
|---|---:|
| `Siege` | 0 |
| `UnSiege` | 1 |
| `Teleport` | 2 |
| `Recall` | 3 |
| `Overclock` | 4 |

### 2.7 `TacticalGroupOutput` (14 entrées)

| Nom | Valeur |
|---|---:|
| `AttackClosestEnemyBase` | 0 |
| `MoveToNextAirHarassTarget` | 1 |
| `BaseTradeAttack` | 2 |
| `Unused_AirAttackThreshold` | 3 |
| `EngageTargetThreshold` | 4 |
| `FocusKillBase` | 5 |
| `Unused_AttackBaseThreshold` | 6 |
| `Unused_AntiAirDefendThreshold` | 7 |
| `AllInCommit` | 8 |
| `StutterStepFrequency` | 9 |
| `ActivateRetreatRecall` | 10 |
| `ShouldGather` | 11 |
| `AllowAssist` | 12 |
| `ActivateAttackRecall` | 13 |

---

## 3. Carte et simulation

### 3.1 `CellShape` (6 entrées)

Masque 4 bits : un bit à 1 = coin **bloqué**. Voir
[04_pathfinding.md](04_pathfinding.md) §3.3.

| Nom | Valeur |
|---|---:|
| `OpenCell` | 0 |
| `OpenMinMax` | 7 |
| `OpenMaxMax` | 11 |
| `OpenMaxMin` | 13 |
| `OpenMinMin` | 14 |
| `BlockedCell` | 15 |

### 3.2 `SimMapCellFlag` (2 entrées)

| Nom | Valeur |
|---|---:|
| `SimMapCellFlagNone` | 0 |
| `SimMapCellFlagPathable` | 1 |

---

## 4. Jeu et profils

### 4.1 `CommonPb.GameMode` (7 entrées)

Enum utilisé par `AIProfile.GameMode` et `MapMeta.GameMode`.

| Nom | Valeur |
|---|---:|
| `ModeNone` | 0 |
| `Mode1V1` | 1 |
| `Mode2V2` | 2 |
| `ModeFtue` | 3 |
| `Mode1Vai` | 4 |
| `Mode2Vai` | 5 |
| `ModeTempFtueTutorial2` | 100 |

### 4.2 `Uncapped.UI.GameMode` (3 entrées)

Enum **différent**, réservé à l'interface. Ne pas l'utiliser pour les profils.

| Nom | Valeur |
|---|---:|
| `Q1v1` | 0 |
| `Q2v2` | 1 |
| `Q2v2Arranged` | 2 |

### 4.3 `AIType` (4 entrées)

| Nom | Valeur |
|---|---:|
| `Code` | 0 |
| `SmokeTest` | 1 |
| `DONothing` | 2 |
| `Dll` | 3 |

### 4.4 `AIStatus` (5 entrées)

| Nom | Valeur |
|---|---:|
| `Connecting` | 0 |
| `Joining` | 1 |
| `WaitingForLocalPlayer` | 2 |
| `WaitingForHQ` | 3 |
| `Playing` | 4 |

---

## 5. Hashs de composants (prouvés)

`FNV-1a 32` de `"struct Uncapped::<Nom>"`. Ces valeurs sont celles chargées
dans le code natif (`mov edx, <hash>`).

| Composant | Hash |
|---|---:|
| `PathStateComponent` | `0x7BDB80E5` |
| `DestinationComponent` | `0x2E6DBF31` |
| `MovementIntentionComponent` | `0xFB2A2048` |
| `MovementComponent` | `0x2819A1FA` |
| `PositionComponent` | `0x4FD5B184` |
| `VelocityComponent` | `0xFC9BDF18` |
| `FootprintComponent` | `0x0BC75F94` |
| `CollisionComponent` | `0x6F37CC7D` |
| `CollisionFilterComponent` | `0xA6415C77` |
| `SystemCollision::CollidedComponent` | `0xB8122282` |
| `BoundaryEdgeComponent` | `0xF94A3904` |
| `AnchorComponent` | `0x93E140FA` |
| `ClusterComponent` | `0x52AA3BF7` |
| `SpatialClusterComponent` | `0x9FE7D027` |
| `TempMarkComponent` | `0x50BA40A0` |
| `TypeComponent` | `0xADB52B9D` |
| `ReplicaComponent` | `0x4E6DD725` |
| `IdleComponent` | `0xB50619E7` |
| `LocalSteeringComponent` | `0x43AA0C09` |
| `WaypointComponent` | `0x6A658B3C` |
| `HQPathComponent` | `0x9904F5A1` |
| `VisibilityComponent` | `0x6E3D286D` |
| `BypassSpatialHashComponent` | `0xE4D83805` |
| `AreaModifierComponent` | `0x6AB9A5A9` |
| `AttackSurroundComponent` | `0xC4B5443F` |
| `0x87D08F8F` | **clé de `entt::dense_map`** → `ClassPool<std::vector<Entity>>` (non composant ; voir [04_pathfinding.md](04_pathfinding.md) §6.2) |

### 5.1 Hashs d'événements (prouvés)

Même fonction (`FNV-1a 32` de `"struct Uncapped::<Nom>"`), mais ce sont des
**types d'événements** (`entt::dispatcher::pool_handler<T>`), pas des
composants.

| Événement | Hash | Taille du payload |
|---|---:|---:|
| `EntityEntityCollisionEvent` | `0x7323E51E` | `0x08` |
| `EntityBoundaryCollisionEvent` | `0xF6F10D6B` | `0x04` |
| `EntityAnchoredCollisionEvent` | `0xB9E6FB45` | `0x38` |

Vérification :

```python
assert entt_hash("EntityEntityCollisionEvent")   == 0x7323E51E
assert entt_hash("EntityBoundaryCollisionEvent") == 0xF6F10D6B
assert entt_hash("EntityAnchoredCollisionEvent") == 0xB9E6FB45
```

---

## 6. Couverture retail (rappel)

| Dimension | Valeur |
|---|---:|
| Règles totales | 242 |
| `HQRule` | 105 |
| `TacticalGroupRule` | 89 |
| `UnitRule` | 45 |
| `UnitAbilityRule` | 3 |
| Règles avec `SharedRuleInputs` | 194 |
| `AIProfileTable` | 63 profils |
| `AIDeckPresetTable` | 18 presets |
| Entrées `HQFuzzyInput` utilisées | 37 / 76 |
| Entrées `UnitGroupInput` utilisées | 23 / 33 |
| Entrées `TacticalGroupInput` utilisées | 28 / 44 |
| `OperatorMode.Default` | 202 |
| `OperatorMode.And` | 144 |
| `OperatorMode.Or` | 97 |
| `OperatorMode.And_Post` | 40 |
| `OperatorMode.Or_Post` | 3 |
| `Arithmetic.Addition` | 284 |
| `Arithmetic.Subtraction` | 14 |
| `Arithmetic.Multiplication` | 8 |
| `Arithmetic.Max` | 8 |
| `Arithmetic.Min` | 0 |
| `Arithmetic.Division` | 0 |
