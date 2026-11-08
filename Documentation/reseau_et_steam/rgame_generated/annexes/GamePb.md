# Annexe — namespace `GamePb`

Généré le 2026-11-08 depuis l'inventaire C#. **Ne pas éditer.**

- Messages : **127**
- Énumérations : **10**
- Énumérations oneof : **10**
- Services : **1**
- Types d'infrastructure (gRPC) : **8**

## Messages

### `AbilityConfig`

- **Fichier C#** : `GamePb/AbilityConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 32

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CanExecuteImmediately` | `can_execute_immediately` | `bool` | `bool` | singulier | ability |
| 2 | `ResourceCost` | `resource_cost` | `game_pb.ResourceCost` | `ResourceCost` | singulier | ability |
| 3 | `Prerequisite` | `prerequisite` | `game_pb.Prerequisite` | `Prerequisite` | singulier | ability |
| 4 | `Charges` | `charges` | `game_pb.Charges` | `Charges` | singulier | ability |
| 5 | `OptionalTargetAbilityConstraint` | `optional_target_ability_constraint` | `game_pb.TargetAbilityConstraint` | `TargetAbilityConstraint` | singulier | ability |
| 6 | `Delayable` | `delayable` | `bool` | `bool` | singulier | ability |
| 7 | `ExecuteImmediately` | `execute_immediately` | `bool` | `bool` | singulier | ability |
| 8 | `Key` | `key` | `uint32` | `uint` | singulier | ability |
| 10 | `MoveAbility` | `move_ability` | `game_pb.MoveAbility` | `MoveAbility` | singulier | ability |
| 11 | `AttackAbility` | `attack_ability` | `game_pb.AttackAbility` | `AttackAbility` | singulier | ability |
| 12 | `ApplyStatusEffectsAbility` | `apply_status_effects_ability` | `game_pb.ApplyStatusEffectsAbility` | `ApplyStatusEffectsAbility` | singulier | ability |
| 13 | `HoldPositionAbility` | `hold_position_ability` | `game_pb.HoldPositionAbility` | `HoldPositionAbility` | singulier | ability |
| 14 | `UpgradeAbility` | `upgrade_ability` | `game_pb.UpgradeAbility` | `UpgradeAbility` | singulier | ability |
| 15 | `RallyPointAbility` | `rally_point_ability` | `game_pb.RallyPointAbility` | `RallyPointAbility` | singulier | ability |
| 16 | `PatrolAbility` | `patrol_ability` | `game_pb.PatrolAbility` | `PatrolAbility` | singulier | ability |
| 17 | `SpawnWorkerAbility` | `spawn_worker_ability` | `game_pb.SpawnWorkerAbility` | `SpawnWorkerAbility` | singulier | ability |
| 18 | `WorkerAbility` | `worker_ability` | `game_pb.WorkerAbility` | `WorkerAbility` | singulier | ability |
| 19 | `BuildExpansionAbility` | `build_expansion_ability` | `game_pb.BuildExpansionAbility` | `BuildExpansionAbility` | singulier | ability |
| 20 | `SetupAbility` | `setup_ability` | `game_pb.SetupAbility` | `SetupAbility` | singulier | ability |
| 21 | `LoadtargetAbility` | `loadtarget_ability` | `game_pb.LoadTargetAbility` | `LoadTargetAbility` | singulier | ability |
| 22 | `EntertargetAbility` | `entertarget_ability` | `game_pb.EnterTargetAbility` | `EnterTargetAbility` | singulier | ability |
| 23 | `UnloadAbility` | `unload_ability` | `game_pb.UnloadAbility` | `UnloadAbility` | singulier | ability |
| 24 | `SelfDestructAbility` | `self_destruct_ability` | `game_pb.SelfDestructAbility` | `SelfDestructAbility` | singulier | ability |
| 25 | `CreateUnitFromDeckAbility` | `create_unit_from_deck_ability` | `game_pb.CreateUnitFromDeckAbility` | `CreateUnitFromDeckAbility` | singulier | ability |
| 26 | `PerformActionAbility` | `perform_action_ability` | `game_pb.PerformActionAbility` | `PerformActionAbility` | singulier | ability |
| 27 | `ContinuesAreaDamageAbility` | `continues_area_damage_ability` | `game_pb.ContinuesAreaDamageAbility` | `ContinuesAreaDamageAbility` | singulier | ability |
| 28 | `DespawnAbility` | `despawn_ability` | `game_pb.DespawnAbility` | `DespawnAbility` | singulier | ability |
| 29 | `CancelDelayedCommandAbility` | `cancel_delayed_command_ability` | `game_pb.CancelDelayedCommandAbility` | `CancelDelayedCommandAbility` | singulier | ability |
| 30 | `SelfDestructDeniedAbility` | `self_destruct_denied_ability` | `game_pb.SelfDestructDeniedAbility` | `SelfDestructDeniedAbility` | singulier | ability |
| 31 | `AttachUnitArmyAbility` | `attach_unit__army_ability` | `game_pb.AttachUnitArmyAbility` | `AttachUnitArmyAbility` | singulier | ability |
| 32 | `GrantImmunityArmyAbility` | `grant_immunity__army_ability` | `game_pb.GrantImmunityArmyAbility` | `GrantImmunityArmyAbility` | singulier | ability |
| 33 | `GrantModifierArmyAbility` | `grant_modifier_army_ability` | `game_pb.GrantModifierArmyAbility` | `GrantModifierArmyAbility` | singulier | ability |

### `AIPlayerAssignmentNotification`

- **Fichier C#** : `GamePb/AIPlayerAssignmentNotification.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AiPlayerGameHandle` | `ai_player_game_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |
| 3 | `SequenceId` | `sequence_id` | `uint32` | `uint` | singulier | — |

### `AIPlayerConnectInfo`

- **Fichier C#** : `GamePb/AIPlayerConnectInfo.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `HostClientPlayerHandle` | `host_client_player_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `SequenceId` | `sequence_id` | `uint32` | `uint` | singulier | — |

### `ApplyStatusEffectsAbility`

- **Fichier C#** : `GamePb/ApplyStatusEffectsAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `StatusEffectKeys` | `status_effect_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `ArmyConfig`

- **Fichier C#** : `GamePb/ArmyConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |
| 2 | `Players` | `players` | `common_pb.PlayerGameHandle` | `RepeatedField<PlayerGameHandle>` | répété | — |
| 3 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 4 | `AllianceId` | `alliance_id` | `uint32` | `uint` | singulier | — |
| 5 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 6 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |
| 7 | `Modifiers` | `modifiers` | `game_pb.ArmyModifiers` | `ArmyModifiers` | singulier | — |

### `ArmyModifiers`

- **Fichier C#** : `GamePb/ArmyModifiers.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ResourcingMultiplier` | `resourcing_multiplier` | `int64` | `long` | singulier | — |
| 2 | `ArmyBuffs` | `army_buffs` | `game_pb.ModifierConfig` | `RepeatedField<ModifierConfig>` | répété | — |

### `AttachUnitArmyAbility`

- **Fichier C#** : `GamePb/AttachUnitArmyAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityType` | `entity_type` | `uint32` | `uint` | singulier | — |
| 2 | `AttachTargetFilter` | `attach_target_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |

### `AttackAbility`

- **Fichier C#** : `GamePb/AttackAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `AttackAbilityUpgrade`

- **Fichier C#** : `GamePb/AttackAbilityUpgrade.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Prerequisite` | `prerequisite` | `game_pb.Prerequisite` | `Prerequisite` | singulier | — |
| 2 | `AttackModifierKey` | `attack_modifier_key` | `uint32` | `uint` | singulier | — |

### `AttackConfig`

- **Fichier C#** : `GamePb/AttackConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 10

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AllowWhileMoving` | `allow_while_moving` | `bool` | `bool` | singulier | — |
| 2 | `WarmUpTime` | `warm_up_time` | `int64` | `long` | singulier | — |
| 3 | `FiringArcHalfAngle` | `firing_arc_half_angle` | `int64` | `long` | singulier | — |
| 4 | `ProjectileData` | `projectile_data` | `game_pb.ProjectileConfig` | `ProjectileConfig` | singulier | — |
| 5 | `SelfDestruct` | `self_destruct` | `bool` | `bool` | singulier | — |
| 6 | `Upgrades` | `upgrades` | `game_pb.AttackAbilityUpgrade` | `RepeatedField<AttackAbilityUpgrade>` | répété | — |
| 7 | `SecondaryWeaponData` | `secondary_weapon_data` | `game_pb.WeaponConfig` | `RepeatedField<WeaponConfig>` | répété | — |
| 8 | `TargetAbilityConstraint` | `target_ability_constraint` | `game_pb.TargetAbilityConstraint` | `TargetAbilityConstraint` | singulier | — |
| 9 | `TargetPriorityFiltersKey` | `target_priority_filters_key` | `uint32` | `uint` | singulier | — |
| 10 | `SplashDamageFilter` | `splash_damage_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |

### `AttackModifierConfig`

- **Fichier C#** : `GamePb/AttackModifierConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `uint32` | `uint` | singulier | — |
| 2 | `AttackFilter` | `attack_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 3 | `TargetFilter` | `target_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 4 | `DamageModifierType` | `damage_modifier_type` | `game_pb.AttributeModifierType` | `AttributeModifierType` | singulier | — |
| 5 | `DamageModifierValue` | `damage_modifier_value` | `int64` | `long` | singulier | — |

### `BuildExpansionAbility`

- **Fichier C#** : `GamePb/BuildExpansionAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `CadenceRules`

- **Fichier C#** : `GamePb/CadenceRules.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ExecutionsPerCadence` | `executions_per_cadence` | `int64` | `long` | singulier | — |
| 2 | `CadenceTime` | `cadence_time` | `int64` | `long` | singulier | — |

### `CameraCommand`

- **Fichier C#** : `GamePb/CameraCommand.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Location` | `location` | `game_pb.Position` | `Position` | singulier | — |

### `CancelDelayedCommandAbility`

- **Fichier C#** : `GamePb/CancelDelayedCommandAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `Charges`

- **Fichier C#** : `GamePb/Charges.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MaxAmount` | `max_amount` | `int64` | `long` | singulier | — |
| 2 | `StartCount` | `start_count` | `int64` | `long` | singulier | — |
| 3 | `Cooldown` | `cooldown` | `int64` | `long` | singulier | — |
| 4 | `LifetimeMaxRecharges` | `lifetime_max_recharges` | `int64` | `long` | singulier | — |

### `CommandData`

- **Fichier C#** : `GamePb/CommandData.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `InstantCommandData` | `instant_command_data` | `game_pb.InstantCommandData` | `InstantCommandData` | singulier | command_data |
| 2 | `TargetUnitCommandData` | `target_unit_command_data` | `game_pb.TargetUnitCommandData` | `TargetUnitCommandData` | singulier | command_data |
| 3 | `TargetGroundCommandData` | `target_ground_command_data` | `game_pb.TargetGroundCommandData` | `TargetGroundCommandData` | singulier | command_data |

### `ConnectRequest`

- **Fichier C#** : `GamePb/ConnectRequest.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `ClientConfig` | `client_config` | `common_pb.ClientConfig` | `ClientConfig` | singulier | — |
| 3 | `SteamAuthTicket` | `steam_auth_ticket` | `bytes` | `ByteString` | singulier | — |
| 4 | `Country` | `country` | `common_pb.Country` | `Country` | singulier | — |
| 5 | `FrontSessionHandle` | `front_session_handle` | `common_pb.PlayerSessionHandle` | `PlayerSessionHandle` | singulier | — |
| 6 | `FrontHandle` | `front_handle` | `common_pb.ServiceHandle` | `ServiceHandle` | singulier | — |
| 7 | `AiPlayerConnInfo` | `ai_player_conn_info` | `game_pb.AIPlayerConnectInfo` | `AIPlayerConnectInfo` | singulier | — |
| 8 | `PracticeVsAiInit` | `practice_vs_ai_init` | `common_pb.PracticeVsAIInitiation` | `PracticeVsAIInitiation` | singulier | — |

### `ConnectResponse`

- **Fichier C#** : `GamePb/ConnectResponse.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `ContinuesAreaDamageAbility`

- **Fichier C#** : `GamePb/ContinuesAreaDamageAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PulseTimeGap` | `pulse_time_gap` | `int64` | `long` | singulier | — |
| 2 | `DamagePerSecond` | `damage_per_second` | `int64` | `long` | singulier | — |
| 3 | `AllowStacking` | `allow_stacking` | `bool` | `bool` | singulier | — |
| 4 | `AreaPresentationLabel` | `area_presentation_label` | `uint32` | `uint` | singulier | — |
| 5 | `DamagePresentationLabel` | `damage_presentation_label` | `uint32` | `uint` | singulier | — |

### `CreateEntityAction`

- **Fichier C#** : `GamePb/CreateEntityAction.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityType` | `entity_type` | `uint32` | `uint` | singulier | — |
| 2 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |
| 3 | `InitialPosition` | `initial_position` | `game_pb.Position` | `Position` | singulier | — |
| 4 | `InitialRotation` | `initial_rotation` | `game_pb.Rotation` | `Rotation` | singulier | — |
| 5 | `UnitSetupData` | `unit_setup_data` | `game_pb.UnitSetupData` | `RepeatedField<UnitSetupData>` | répété | — |

### `CreateGameNotification`

- **Fichier C#** : `GamePb/CreateGameNotification.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CreatedGame` | `created_game` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |

### `CreateGameRequest`

- **Fichier C#** : `GamePb/CreateGameRequest.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 9

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 2 | `GameData` | `game_data` | `game_pb.GameData` | `GameData` | singulier | — |
| 3 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 4 | `MatchmakingGame` | `matchmaking_game` | `bool` | `bool` | singulier | — |
| 5 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 6 | `GameConfigParameters` | `game_config_parameters` | `common_pb.GameConfigParameters` | `GameConfigParameters` | singulier | — |
| 7 | `IsCustomGame` | `is_custom_game` | `bool` | `bool` | singulier | — |
| 8 | `PlayersQueuedTogether` | `players_queued_together` | `common_pb.PlayersQueuedTogether` | `RepeatedField<PlayersQueuedTogether>` | répété | — |
| 10 | `DynamicGameData` | `dynamic_game_data` | `game_pb.DynamicGameConfig` | `DynamicGameConfig` | singulier | — |
| 11 | `MatchmakingContext` | `matchmaking_context` | `common_pb.MatchmakingContext` | `MatchmakingContext` | singulier | — |

### `CreateGameResponse`

- **Fichier C#** : `GamePb/CreateGameResponse.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `CreatedGame` | `created_game` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |
| 2 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |

### `CreateUnitAbility`

- **Fichier C#** : `GamePb/CreateUnitAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityType` | `entity_type` | `uint32` | `uint` | singulier | — |
| 2 | `DebugIgnoreCost` | `debug_ignore_cost` | `bool` | `bool` | singulier | — |

### `CreateUnitFromDeckAbility`

- **Fichier C#** : `GamePb/CreateUnitFromDeckAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DeckSlot` | `deck_slot` | `int32` | `int` | singulier | — |

### `DebugAddResourceCommand`

- **Fichier C#** : `GamePb/DebugAddResourceCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |
| 2 | `PrimaryResource` | `primary_resource` | `int32` | `int` | singulier | — |
| 3 | `SecondaryResource` | `secondary_resource` | `int32` | `int` | singulier | — |

### `DebugChangeArmyCommand`

- **Fichier C#** : `GamePb/DebugChangeArmyCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |
| 2 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 3 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 4 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |

### `DebugChangeGameInstanceSpeed`

- **Fichier C#** : `GamePb/DebugChangeGameInstanceSpeed.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FramesPerSecond` | `frames_per_second` | `int32` | `int` | singulier | — |
| 2 | `GameSpeed` | `game_speed` | `float` | `float` | singulier | — |

### `DebugCommand`

- **Fichier C#** : `GamePb/DebugCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 9

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ModifyPlayerControl` | `modify_player_control` | `game_pb.DebugModifyPlayerControlCommand` | `DebugModifyPlayerControlCommand` | singulier | command |
| 2 | `ModifyDamage` | `modify_damage` | `game_pb.DebugModifyDamageCommand` | `DebugModifyDamageCommand` | singulier | command |
| 3 | `ModifyFogOfWar` | `modify_fog_of_war` | `game_pb.DebugModifyFogOfWarCommand` | `DebugModifyFogOfWarCommand` | singulier | command |
| 4 | `KillAllCombatUnit` | `kill_all_combat_unit` | `game_pb.DebugKillAllCombatUnitCommand` | `DebugKillAllCombatUnitCommand` | singulier | command |
| 5 | `AddResources` | `add_resources` | `game_pb.DebugAddResourceCommand` | `DebugAddResourceCommand` | singulier | command |
| 6 | `Teleport` | `teleport` | `game_pb.DebugTeleportCommand` | `DebugTeleportCommand` | singulier | command |
| 7 | `KillUnits` | `kill_units` | `game_pb.DebugKillUnitsCommand` | `DebugKillUnitsCommand` | singulier | command |
| 8 | `UpdateGameConfig` | `update_game_config` | `game_pb.DebugUpdateGameConfigCommand` | `DebugUpdateGameConfigCommand` | singulier | command |
| 9 | `ChangeArmy` | `change_army` | `game_pb.DebugChangeArmyCommand` | `DebugChangeArmyCommand` | singulier | command |

### `DebugKillAllCombatUnitCommand`

- **Fichier C#** : `GamePb/DebugKillAllCombatUnitCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |

### `DebugKillUnitsCommand`

- **Fichier C#** : `GamePb/DebugKillUnitsCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 2 | `EntityIds` | `entity_ids` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `DebugModifyDamageCommand`

- **Fichier C#** : `GamePb/DebugModifyDamageCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EnableDamage` | `enable_damage` | `bool` | `bool` | singulier | — |

### `DebugModifyFogOfWarCommand`

- **Fichier C#** : `GamePb/DebugModifyFogOfWarCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EnableFogOfWar` | `enable_fog_of_war` | `bool` | `bool` | singulier | — |

### `DebugModifyPlayerControlCommand`

- **Fichier C#** : `GamePb/DebugModifyPlayerControlCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyIdToggleAllControl` | `army_id_toggle_all_control` | `uint32` | `uint` | singulier | — |

### `DebugTeleportCommand`

- **Fichier C#** : `GamePb/DebugTeleportCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `X` | `x` | `int64` | `long` | singulier | — |
| 2 | `Y` | `y` | `int64` | `long` | singulier | — |
| 3 | `Z` | `z` | `int64` | `long` | singulier | — |
| 4 | `EntityIds` | `entity_ids` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `DebugUpdateGameConfigCommand`

- **Fichier C#** : `GamePb/DebugUpdateGameConfigCommand.cs`
- **Descripteur** : `game_debug_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameConfig` | `game_config` | `game_pb.GameConfig` | `GameConfig` | singulier | — |

### `DeckConfig`

- **Fichier C#** : `GamePb/DeckConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DeckSlotFlags` | `deck_slot_flags` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `DespawnAbility`

- **Fichier C#** : `GamePb/DespawnAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TimeToDespawn` | `time_to_despawn` | `int64` | `long` | singulier | — |

### `DynamicArmyConfig`

- **Fichier C#** : `GamePb/DynamicArmyConfig.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyConfigOverrides` | `army_config_overrides` | `game_pb.ArmyConfig` | `ArmyConfig` | singulier | — |
| 2 | `UseCurrentPlayerDeck` | `use_current_player_deck` | `bool` | `bool` | singulier | — |

### `DynamicGameConfig`

- **Fichier C#** : `GamePb/DynamicGameConfig.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyConfigOverrides` | `army_config_overrides` | `game_pb.DynamicArmyConfig` | `RepeatedField<DynamicArmyConfig>` | répété | — |

### `EmoteCommand`

- **Fichier C#** : `GamePb/EmoteCommand.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Index` | `index` | `uint32` | `uint` | singulier | — |

### `EndGame`

- **Fichier C#** : `GamePb/EndGame.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `EnterTargetAbility`

- **Fichier C#** : `GamePb/EnterTargetAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LoadSize` | `load_size` | `int64` | `long` | singulier | — |

### `EntityAttribute`

- **Fichier C#** : `GamePb/EntityAttribute.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Type` | `type` | `game_pb.AttributeType` | `AttributeType` | singulier | — |
| 2 | `Value` | `value` | `int64` | `long` | singulier | — |

### `EntityAttributeModifier`

- **Fichier C#** : `GamePb/EntityAttributeModifier.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ModifierType` | `modifier_type` | `game_pb.AttributeModifierType` | `AttributeModifierType` | singulier | — |
| 2 | `Attribute` | `attribute` | `game_pb.EntityAttribute` | `EntityAttribute` | singulier | — |

### `EntityConfig`

- **Fichier C#** : `GamePb/EntityConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 29

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityType` | `entity_type` | `uint32` | `uint` | singulier | — |
| 2 | `UnitRadius` | `unit_radius` | `int64` | `long` | singulier | — |
| 4 | `SupplyCost` | `supply_cost` | `int64` | `long` | singulier | — |
| 5 | `TurnSpeed` | `turn_speed` | `int64` | `long` | singulier | — |
| 6 | `VisionRange` | `vision_range` | `int64` | `long` | singulier | — |
| 7 | `Abilities` | `abilities` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 8 | `Attributes` | `attributes` | `game_pb.EntityAttribute` | `RepeatedField<EntityAttribute>` | répété | — |
| 9 | `Labels` | `labels` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 10 | `Upgrades` | `upgrades` | `game_pb.UnitUpgrade` | `RepeatedField<UnitUpgrade>` | répété | — |
| 11 | `Hardpoints` | `hardpoints` | `game_pb.Hardpoint` | `RepeatedField<Hardpoint>` | répété | — |
| 12 | `OutOfCombatUpgrades` | `out_of_combat_upgrades` | `game_pb.OutOfCombatUpgrade` | `RepeatedField<OutOfCombatUpgrade>` | répété | — |
| 13 | `FowPersistence` | `fow_persistence` | `game_pb.FoWPersistenceType` | `FoWPersistenceType` | singulier | — |
| 14 | `PlacementRadius` | `placement_radius` | `int64` | `long` | singulier | — |
| 15 | `OverrideActivationTime` | `override_activation_time` | `sint64` | `long` | singulier | — |
| 16 | `ResourceCost` | `resource_cost` | `game_pb.ResourceCost` | `ResourceCost` | singulier | — |
| 17 | `Prerequisite` | `prerequisite` | `game_pb.Prerequisite` | `Prerequisite` | singulier | — |
| 18 | `Charges` | `charges` | `game_pb.Charges` | `Charges` | singulier | — |
| 20 | `ValidPlacementRadius` | `valid_placement_radius` | `int64` | `long` | singulier | — |
| 21 | `DeckSlotFlags` | `deck_slot_flags` | `uint32` | `uint` | singulier | — |
| 22 | `AimingTurnSpeed` | `aiming_turn_speed` | `sint64` | `long` | singulier | — |
| 23 | `AimingReturnDelay` | `aiming_return_delay` | `int64` | `long` | singulier | — |
| 24 | `LeaderPriority` | `leader_priority` | `int64` | `long` | singulier | — |
| 25 | `Selectable` | `selectable` | `bool` | `bool` | singulier | — |
| 26 | `Targetable` | `targetable` | `bool` | `bool` | singulier | — |
| 27 | `PlacementRandomRotation` | `placement_random_rotation` | `int64` | `long` | singulier | — |
| 28 | `AttackConfig` | `attack_config` | `game_pb.AttackConfig` | `AttackConfig` | singulier | — |
| 29 | `CastType` | `cast_type` | `game_pb.EntityCast` | `EntityCast` | singulier | — |
| 30 | `PlacementNeedsVision` | `placement_needs_vision` | `bool` | `bool` | singulier | — |
| 31 | `UseGridLockedPlacementRules` | `use_grid_locked_placement_rules` | `bool` | `bool` | singulier | — |

### `EntityLabel`

- **Fichier C#** : `GamePb/EntityLabel.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LabelString` | `label_string` | `string` | `string` | singulier | — |
| 2 | `Id` | `id` | `int32` | `int` | singulier | — |

### `ExecuteCommand`

- **Fichier C#** : `GamePb/ExecuteCommand.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityTypeData` | `entity_type_data` | `game_pb.ExecuteCommandEntityTypeData` | `RepeatedField<ExecuteCommandEntityTypeData>` | répété | — |
| 2 | `Queued` | `queued` | `bool` | `bool` | singulier | — |
| 3 | `CommandData` | `command_data` | `game_pb.CommandData` | `CommandData` | singulier | — |

### `ExecuteCommandEntityTypeData`

- **Fichier C#** : `GamePb/ExecuteCommandEntityTypeData.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityType` | `entity_type` | `uint32` | `uint` | singulier | — |
| 2 | `AbilityId` | `ability_id` | `uint32` | `uint` | singulier | — |
| 3 | `EntityIds` | `entity_ids` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `ExpansionComponent`

- **Fichier C#** : `GamePb/ExpansionComponent.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Order` | `order` | `int32` | `int` | singulier | — |

### `FundSourceComponent`

- **Fichier C#** : `GamePb/FundSourceComponent.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PrimaryFundPerWorkerPerMinute` | `primary_fund_per_worker_per_minute` | `int64` | `long` | singulier | — |
| 2 | `SecondaryFundPerWorkerPerMinute` | `secondary_fund_per_worker_per_minute` | `int64` | `long` | singulier | — |
| 3 | `TotalFundingTimePerWorker` | `total_funding_time_per_worker` | `int64` | `long` | singulier | — |
| 4 | `MaxWorkerCount` | `max_worker_count` | `int64` | `long` | singulier | — |

### `GameClientConsumer`

- **Fichier C#** : `GamePb/GameClientConsumer.cs`
- **Descripteur** : `game_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 12

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | game_client_messages |
| 2 | `Error` | `error` | `common_pb.Error` | `Error` | singulier | game_client_messages |
| 10 | `InputActionsEncoded` | `input_actions_encoded` | `game_pb.InputActionsEncoded` | `InputActionsEncoded` | singulier | game_client_messages |
| 11 | `JoinedGame` | `joined_game` | `game_pb.JoinedGame` | `JoinedGame` | singulier | game_client_messages |
| 12 | `GameStarted` | `game_started` | `game_pb.GameStarted` | `GameStarted` | singulier | game_client_messages |
| 13 | `GameEnded` | `game_ended` | `game_pb.GameEnded` | `GameEnded` | singulier | game_client_messages |
| 14 | `LeftGame` | `left_game` | `game_pb.LeftGame` | `LeftGame` | singulier | game_client_messages |
| 15 | `CreateGameResponse` | `create_game_response` | `game_pb.CreateGameResponse` | `CreateGameResponse` | singulier | game_client_messages |
| 16 | `ConnectResponse` | `connect_response` | `game_pb.ConnectResponse` | `ConnectResponse` | singulier | game_client_messages |
| 17 | `EndOfGameResponse` | `end_of_game_response` | `common_pb.EndOfGameResponse` | `EndOfGameResponse` | singulier | game_client_messages |
| 18 | `AiAssignmentNotification` | `ai_assignment_notification` | `game_pb.AIPlayerAssignmentNotification` | `AIPlayerAssignmentNotification` | singulier | game_client_messages |
| 19 | `DisconnectNotification` | `disconnect_notification` | `common_pb.DisconnectNotification` | `DisconnectNotification` | singulier | game_client_messages |

### `GameConfig`

- **Fichier C#** : `GamePb/GameConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 18

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Entities` | `entities` | `game_pb.EntityConfig` | `RepeatedField<EntityConfig>` | répété | — |
| 2 | `Armies` | `armies` | `game_pb.ArmyConfig` | `RepeatedField<ArmyConfig>` | répété | — |
| 3 | `Global` | `global` | `game_pb.GlobalConfig` | `GlobalConfig` | singulier | — |
| 4 | `Map` | `map` | `game_pb.MapConfig` | `MapConfig` | singulier | — |
| 5 | `Modifiers` | `modifiers` | `game_pb.ModifierConfig` | `RepeatedField<ModifierConfig>` | répété | — |
| 6 | `LabelTable` | `label_table` | `game_pb.EntityLabel` | `RepeatedField<EntityLabel>` | répété | — |
| 7 | `AttackModifiers` | `attack_modifiers` | `game_pb.AttackModifierConfig` | `RepeatedField<AttackModifierConfig>` | répété | — |
| 8 | `StatusEffects` | `status_effects` | `game_pb.StatusEffectConfig` | `RepeatedField<StatusEffectConfig>` | répété | — |
| 9 | `TargetPriorityFilters` | `target_priority_filters` | `game_pb.TargetPriorityFilterConfig` | `RepeatedField<TargetPriorityFilterConfig>` | répété | — |
| 10 | `Abilities` | `abilities` | `game_pb.AbilityConfig` | `RepeatedField<AbilityConfig>` | répété | — |
| 31 | `ServerPortNumber` | `server_port_number` | `int32` | `int` | singulier | — |
| 32 | `VersionConfig` | `version_config` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |
| 33 | `VersionBuild` | `version_build` | `common_pb.VersionBuild` | `VersionBuild` | singulier | — |
| 34 | `DllProfile` | `dll_profile` | `common_pb.DllProfile` | `DllProfile` | singulier | — |
| 35 | `DevelopmentEnvironment` | `development_environment` | `bool` | `bool` | singulier | — |
| 36 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 37 | `IsCustomGame` | `is_custom_game` | `bool` | `bool` | singulier | — |
| 38 | `RngSeedValue` | `rng_seed_value` | `uint64` | `ulong` | singulier | — |

### `GameData`

- **Fichier C#** : `GamePb/GameData.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameConfig` | `game_config` | `game_pb.GameConfig` | `GameConfig` | singulier | — |
| 2 | `InitialActions` | `initial_actions` | `game_pb.InputAction` | `RepeatedField<InputAction>` | répété | — |

### `GameEnded`

- **Fichier C#** : `GamePb/GameEnded.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 2 | `ServerState` | `server_state` | `game_pb.GameInstanceState` | `GameInstanceState` | singulier | — |

### `GameFilters`

- **Fichier C#** : `GamePb/GameFilters.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 29

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EngagedPresentationLabel` | `engaged_presentation_label` | `uint32` | `uint` | singulier | — |
| 2 | `CloakFilter` | `cloak_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 3 | `DetectorFilter` | `detector_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 4 | `ImmobileFilter` | `immobile_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 5 | `DeployedFilter` | `deployed_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 6 | `FlyingFilter` | `flying_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 7 | `HoverFilter` | `hover_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 8 | `IncludeInSelectAllArmy` | `include_in_select_all_army` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 9 | `RevealedFilter` | `revealed_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 10 | `KillingBlowPresentationLabel` | `killing_blow_presentation_label` | `uint32` | `uint` | singulier | — |
| 11 | `TeleportOutPresentationLabel` | `teleport_out_presentation_label` | `uint32` | `uint` | singulier | — |
| 12 | `TeleportInPresentationLabel` | `teleport_in_presentation_label` | `uint32` | `uint` | singulier | — |
| 13 | `VariableBlockerFilter` | `variable_blocker_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 14 | `InCombatPresentationLabel` | `in_combat_presentation_label` | `uint32` | `uint` | singulier | — |
| 15 | `UnitMoveFlagLabel` | `unit_move_flag_label` | `uint32` | `uint` | singulier | — |
| 16 | `UnitWarmupFlagLabel` | `unit_warmup_flag_label` | `uint32` | `uint` | singulier | — |
| 17 | `UnitAttackFlagLabel` | `unit_attack_flag_label` | `uint32` | `uint` | singulier | — |
| 18 | `UnitCooldownFlagLabel` | `unit_cooldown_flag_label` | `uint32` | `uint` | singulier | — |
| 19 | `OnlyRevealedFlagLabel` | `only_revealed_flag_label` | `uint32` | `uint` | singulier | — |
| 20 | `HqShockwaveFilter` | `hq_shockwave_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 21 | `HqShockwaveArmyFilter` | `hq_shockwave_army_filter` | `game_pb.ArmyFilterType` | `ArmyFilterType` | singulier | — |
| 22 | `UnitActivatingFlagLabel` | `unit_activating_flag_label` | `uint32` | `uint` | singulier | — |
| 23 | `UnitNotMovingFlagLabel` | `unit_not_moving_flag_label` | `uint32` | `uint` | singulier | — |
| 24 | `UnitNotAttackingFlagLabel` | `unit_not_attacking_flag_label` | `uint32` | `uint` | singulier | — |
| 25 | `SelfDestructFlagLabel` | `self_destruct_flag_label` | `uint32` | `uint` | singulier | — |
| 26 | `UnitInAttackCycleFlagLabel` | `unit_in_attack_cycle_flag_label` | `uint32` | `uint` | singulier | — |
| 27 | `SmallLabel` | `small_label` | `uint32` | `uint` | singulier | — |
| 28 | `BigLabel` | `big_label` | `uint32` | `uint` | singulier | — |
| 29 | `CoreUnitLabel` | `core_unit_label` | `uint32` | `uint` | singulier | — |

### `GamelModeInformation`

- **Fichier C#** : `GamePb/GamelModeInformation.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 2 | `GlobalConfig` | `global_config` | `game_pb.GlobalConfig` | `GlobalConfig` | singulier | — |
| 3 | `MapConfig` | `map_config` | `game_pb.MapConfig` | `MapConfig` | singulier | — |

### `GameServerConsumer`

- **Fichier C#** : `GamePb/GameServerConsumer.cs`
- **Descripteur** : `game_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 9

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MessageContext` | `message_context` | `common_pb.MessageContext` | `MessageContext` | singulier | game_server_messages |
| 10 | `JoinGame` | `join_game` | `game_pb.JoinGame` | `JoinGame` | singulier | game_server_messages |
| 11 | `EndGame` | `end_game` | `game_pb.EndGame` | `EndGame` | singulier | game_server_messages |
| 12 | `LeaveGame` | `leave_game` | `game_pb.LeaveGame` | `LeaveGame` | singulier | game_server_messages |
| 13 | `PlayerInput` | `player_input` | `game_pb.PlayerInput` | `PlayerInput` | singulier | game_server_messages |
| 14 | `DebugChangeGameInstanceSpeed` | `debug_change_game_instance_speed` | `game_pb.DebugChangeGameInstanceSpeed` | `DebugChangeGameInstanceSpeed` | singulier | game_server_messages |
| 15 | `ReadyToPlay` | `ready_to_play` | `game_pb.ReadyToPlay` | `ReadyToPlay` | singulier | game_server_messages |
| 16 | `ConnectRequest` | `connect_request` | `game_pb.ConnectRequest` | `ConnectRequest` | singulier | game_server_messages |
| 17 | `EndOfGameRequest` | `end_of_game_request` | `common_pb.EndOfGameRequest` | `EndOfGameRequest` | singulier | game_server_messages |

### `GameStarted`

- **Fichier C#** : `GamePb/GameStarted.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 2 | `ServerState` | `server_state` | `game_pb.GameInstanceState` | `GameInstanceState` | singulier | — |

### `GetGameVersion`

- **Fichier C#** : `GamePb/GetGameVersion.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `GetGameVersionResponse`

- **Fichier C#** : `GamePb/GetGameVersionResponse.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameVersion` | `game_version` | `common_pb.VersionConfig` | `VersionConfig` | singulier | — |

### `GlobalConfig`

- **Fichier C#** : `GamePb/GlobalConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 50

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `MaxEntityFollowDistance` | `max_entity_follow_distance` | `int64` | `long` | singulier | — |
| 2 | `MinEntityAgroRange` | `min_entity_agro_range` | `int64` | `long` | singulier | — |
| 3 | `CallForHelpDistance` | `call_for_help_distance` | `int64` | `long` | singulier | — |
| 4 | `ActivationTime` | `activation_time` | `int64` | `long` | singulier | — |
| 5 | `StartingAmountPrimaryResource` | `starting_amount_primary_resource` | `int64` | `long` | singulier | — |
| 6 | `StartingAmountSecondaryResource` | `starting_amount_secondary_resource` | `int64` | `long` | singulier | — |
| 7 | `IdleTimeBeforeReturningToOrigin` | `idle_time_before_returning_to_origin` | `int64` | `long` | singulier | — |
| 8 | `IdleTimeAfterArrivalAcceptingDisplacement` | `idle_time_after_arrival_accepting_displacement` | `int64` | `long` | singulier | — |
| 9 | `VisionLingerTime` | `vision_linger_time` | `int64` | `long` | singulier | — |
| 10 | `WorkerEntityType` | `worker_entity_type` | `uint32` | `uint` | singulier | — |
| 11 | `WorkerBuildTime` | `worker_build_time` | `int64` | `long` | singulier | — |
| 12 | `SupplyCapacity` | `supply_capacity` | `int64` | `long` | singulier | — |
| 13 | `ExpansionBuiltEntityType` | `expansion_built_entity_type` | `uint32` | `uint` | singulier | — |
| 14 | `ExpansionDormantEntityType` | `expansion_dormant_entity_type` | `uint32` | `uint` | singulier | — |
| 15 | `FlyingHeight` | `flying_height` | `int64` | `long` | singulier | — |
| 16 | `InheritLabelsToLingerVision` | `inherit_labels_to_linger_vision` | `bool` | `bool` | singulier | — |
| 17 | `HqFundBaseMultiplier` | `hq_fund_base_multiplier` | `int64` | `long` | singulier | — |
| 18 | `HqEntityType` | `hq_entity_type` | `uint32` | `uint` | singulier | — |
| 19 | `TimeUntilOutOfCombat` | `time_until_out_of_combat` | `int64` | `long` | singulier | — |
| 20 | `OutOfCombat` | `out_of_combat` | `game_pb.GlobalOutOfCombat` | `GlobalOutOfCombat` | singulier | — |
| 21 | `FleeDistance` | `flee_distance` | `int64` | `long` | singulier | — |
| 22 | `HqHealthIncreasePerSupply` | `hq_health_increase_per_supply` | `int64` | `long` | singulier | — |
| 23 | `GameLength` | `game_length` | `int64` | `long` | singulier | — |
| 24 | `DeckConfig` | `deck_config` | `game_pb.DeckConfig` | `DeckConfig` | singulier | — |
| 25 | `BalanceOfPowerLength` | `balance_of_power_length` | `int64` | `long` | singulier | — |
| 26 | `SuddenDeathRules` | `sudden_death_rules` | `game_pb.SuddenDeathRules` | `RepeatedField<SuddenDeathRules>` | répété | — |
| 27 | `GameStartShowDecksLength` | `game_start_show_decks_length` | `int64` | `long` | singulier | — |
| 28 | `GameStartShowDecks` | `game_start_show_decks` | `bool` | `bool` | singulier | — |
| 29 | `DelayedCommandTime` | `delayed_command_time` | `int64` | `long` | singulier | — |
| 30 | `SurrenderCooldownTime` | `surrender_cooldown_time` | `int64` | `long` | singulier | — |
| 31 | `PingCadenceRules` | `ping_cadence_rules` | `game_pb.CadenceRules` | `CadenceRules` | singulier | — |
| 32 | `GameFilters` | `game_filters` | `game_pb.GameFilters` | `GameFilters` | singulier | — |
| 33 | `MaxQueuedCommands` | `max_queued_commands` | `int32` | `int` | singulier | — |
| 34 | `AllowSpawnCheat` | `allow_spawn_cheat` | `bool` | `bool` | singulier | — |
| 35 | `AllowBuildAnyArmyExpansion` | `allow_build_any_army_expansion` | `bool` | `bool` | singulier | — |
| 36 | `HideGameClock` | `hide_game_clock` | `bool` | `bool` | singulier | — |
| 37 | `SprayCadenceRules` | `spray_cadence_rules` | `game_pb.CadenceRules` | `CadenceRules` | singulier | — |
| 38 | `IsFtueMode` | `is_ftue_mode` | `bool` | `bool` | singulier | — |
| 39 | `AllowResourcesCheat` | `allow_resources_cheat` | `bool` | `bool` | singulier | — |
| 40 | `AiAutoJoin` | `ai_auto_join` | `bool` | `bool` | singulier | — |
| 41 | `ShowDynamicTutorial` | `show_dynamic_tutorial` | `bool` | `bool` | singulier | — |
| 42 | `Player0AlwaysWinBalanceOfPower` | `player_0_always_win_balance_of_power` | `bool` | `bool` | singulier | — |
| 43 | `HqShockwaveRadius` | `hq_shockwave_radius` | `int64` | `long` | singulier | — |
| 44 | `HqShockwaveSpeed` | `hq_shockwave_speed` | `int64` | `long` | singulier | — |
| 45 | `HqShockwaveDelay` | `hq_shockwave_delay` | `int64` | `long` | singulier | — |
| 46 | `StickyTargetForgetRange` | `sticky_target_forget_range` | `int64` | `long` | singulier | — |
| 47 | `AllowDualResearch` | `allow_dual_research` | `bool` | `bool` | singulier | — |
| 48 | `EmoteCadenceRules` | `emote_cadence_rules` | `game_pb.CadenceRules` | `CadenceRules` | singulier | — |
| 49 | `AllowIssueAnyArmyCommand` | `allow_issue_any_army_command` | `bool` | `bool` | singulier | — |
| 50 | `PingAdditionalCadenceRules` | `ping_additional_cadence_rules` | `game_pb.CadenceRules` | `CadenceRules` | singulier | — |

### `GlobalOutOfCombat`

- **Fichier C#** : `GamePb/GlobalOutOfCombat.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ModifierKeys` | `modifier_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `GrantImmunityArmyAbility`

- **Fichier C#** : `GamePb/GrantImmunityArmyAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ImmunityTargetFilter` | `immunity_target_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |

### `GrantModifierArmyAbility`

- **Fichier C#** : `GamePb/GrantModifierArmyAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ModifierTargetFilter` | `modifier_target_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 2 | `ModifierKey` | `modifier_key` | `uint32` | `uint` | singulier | — |

### `Hardpoint`

- **Fichier C#** : `GamePb/Hardpoint.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Position` | `position` | `game_pb.Position` | `Position` | singulier | — |
| 2 | `Rotation` | `rotation` | `game_pb.Rotation` | `Rotation` | singulier | — |
| 3 | `PayloadRotation` | `payload_rotation` | `game_pb.Rotation` | `Rotation` | singulier | — |

### `HoldPositionAbility`

- **Fichier C#** : `GamePb/HoldPositionAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `InputAction`

- **Fichier C#** : `GamePb/InputAction.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ExecuteCommand` | `execute_command` | `game_pb.ExecuteCommand` | `ExecuteCommand` | singulier | action |
| 2 | `CreateEntity` | `create_entity` | `game_pb.CreateEntityAction` | `CreateEntityAction` | singulier | action |
| 3 | `JoinArmy` | `join_army` | `game_pb.JoinArmyAction` | `JoinArmyAction` | singulier | action |
| 4 | `DebugCommand` | `debug_command` | `game_pb.DebugCommand` | `DebugCommand` | singulier | action |
| 5 | `UiCommand` | `ui_command` | `game_pb.UICommand` | `UICommand` | singulier | action |

### `InputActionQueue`

- **Fichier C#** : `GamePb/InputActionQueue.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Actions` | `actions` | `game_pb.InputAction` | `RepeatedField<InputAction>` | répété | — |

### `InputActions`

- **Fichier C#** : `GamePb/InputActions.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameFrame` | `game_frame` | `int32` | `int` | singulier | — |
| 2 | `DebugFramesPerSecond` | `debug_frames_per_second` | `int32` | `int` | singulier | — |
| 3 | `DebugGameTimeStepMs` | `debug_game_time_step_ms` | `int32` | `int` | singulier | — |
| 4 | `DebugGameSpeed` | `debug_game_speed` | `float` | `float` | singulier | — |
| 5 | `DebugSystemChecksumMismatches` | `debug_system_checksum_mismatches` | `bool` | `RepeatedField<Boolean>` | répété | — |
| 6 | `PlayerInputActions` | `player_input_actions` | `game_pb.InputActionsByPlayer` | `RepeatedField<InputActionsByPlayer>` | répété | — |
| 7 | `SpectatorCount` | `spectator_count` | `int32` | `int` | singulier | — |

### `InputActionsByPlayer`

- **Fichier C#** : `GamePb/InputActionsByPlayer.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PlayerHandle` | `player_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 2 | `Actions` | `actions` | `game_pb.InputAction` | `RepeatedField<InputAction>` | répété | — |
| 3 | `DebugClientFrameMarkers` | `debug_client_frame_markers` | `int32` | `RepeatedField<Int32>` | répété | — |

### `InputActionsEncoded`

- **Fichier C#** : `GamePb/InputActionsEncoded.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `InputActions` | `input_actions` | `bytes` | `ByteString` | singulier | — |

### `InstantCommandData`

- **Fichier C#** : `GamePb/InstantCommandData.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `JoinArmyAction`

- **Fichier C#** : `GamePb/JoinArmyAction.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ArmyId` | `army_id` | `uint32` | `uint` | singulier | — |
| 2 | `Deck` | `deck` | `common_pb.Deck` | `Deck` | singulier | — |
| 3 | `BannerId` | `banner_id` | `uint32` | `uint` | singulier | — |
| 4 | `PortraitId` | `portrait_id` | `uint32` | `uint` | singulier | — |

### `JoinedGame`

- **Fichier C#** : `GamePb/JoinedGame.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 8

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 3 | `ServerState` | `server_state` | `game_pb.GameInstanceState` | `GameInstanceState` | singulier | — |
| 4 | `GameDataEncoded` | `game_data_encoded` | `bytes` | `ByteString` | singulier | — |
| 5 | `Spectator` | `spectator` | `bool` | `bool` | singulier | — |
| 6 | `GameConnectionInfo` | `game_connection_info` | `common_pb.GameConnectionInfo` | `GameConnectionInfo` | singulier | — |
| 8 | `InputActionsEncoded` | `input_actions_encoded` | `bytes` | `ByteString` | singulier | — |
| 9 | `Reconnected` | `reconnected` | `bool` | `bool` | singulier | — |

### `JoinGame`

- **Fichier C#** : `GamePb/JoinGame.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 6

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 2 | `Spectator` | `spectator` | `bool` | `bool` | singulier | — |
| 3 | `CurrentGameFrame` | `current_game_frame` | `sint32` | `int` | singulier | — |
| 4 | `Reconnecting` | `reconnecting` | `bool` | `bool` | singulier | — |
| 5 | `SpectatePlayerHandle` | `spectate_player_handle` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 6 | `SpectatePlayerIsFriend` | `spectate_player_is_friend` | `bool` | `bool` | singulier | — |

### `JoinMatchmakingQueue`

- **Fichier C#** : `GamePb/JoinMatchmakingQueue.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 2 | `PartyMembers` | `party_members` | `common_pb.MatchmakingPartyMember` | `RepeatedField<MatchmakingPartyMember>` | répété | — |
| 3 | `TimeJoinedQueue` | `time_joined_queue` | `int64` | `long` | singulier | — |
| 4 | `Region` | `region` | `common_pb.Region` | `Region` | singulier | — |
| 5 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 6 | `GameConfigParameters` | `game_config_parameters` | `common_pb.GameConfigParameters` | `GameConfigParameters` | singulier | — |

### `JoinMatchmakingQueueAsParty`

- **Fichier C#** : `GamePb/JoinMatchmakingQueueAsParty.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 2 | `PartyLeader` | `party_leader` | `common_pb.PlayerHandle` | `PlayerHandle` | singulier | — |
| 3 | `GameMode` | `game_mode` | `common_pb.GameMode` | `GameMode` | singulier | — |
| 4 | `GameConfigParameters` | `game_config_parameters` | `common_pb.GameConfigParameters` | `GameConfigParameters` | singulier | — |

### `LabelFilter`

- **Fichier C#** : `GamePb/LabelFilter.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RequiredLabels` | `required_labels` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 2 | `UndesirableLabels` | `undesirable_labels` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `LeaveGame`

- **Fichier C#** : `GamePb/LeaveGame.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `LeftGame`

- **Fichier C#** : `GamePb/LeftGame.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : reçu par le client (`*ClientConsumer`)
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameHandle` | `game_handle` | `common_pb.GameHandle` | `GameHandle` | singulier | — |
| 2 | `PlayerHandle` | `player_handle` | `common_pb.PlayerGameHandle` | `PlayerGameHandle` | singulier | — |
| 3 | `ServerState` | `server_state` | `game_pb.GameInstanceState` | `GameInstanceState` | singulier | — |

### `LoadTargetAbility`

- **Fichier C#** : `GamePb/LoadTargetAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `LoadCapacity` | `load_capacity` | `int64` | `long` | singulier | — |
| 2 | `WhileContainingModifierKeys` | `while_containing_modifier_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `MapConfig`

- **Fichier C#** : `GamePb/MapConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `AssetRuntimeKey` | `asset_runtime_key` | `string` | `string` | singulier | — |
| 2 | `DisplayName` | `display_name` | `string` | `string` | singulier | — |
| 3 | `CheckSum` | `check_sum` | `uint32` | `uint` | singulier | — |
| 5 | `CellData` | `cell_data` | `bytes` | `ByteString` | singulier | — |
| 6 | `Alliances` | `alliances` | `common_pb.Alliance` | `RepeatedField<Alliance>` | répété | — |

### `ModifierConfig`

- **Fichier C#** : `GamePb/ModifierConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `uint32` | `uint` | singulier | — |
| 2 | `Modifiers` | `modifiers` | `game_pb.EntityAttributeModifier` | `RepeatedField<EntityAttributeModifier>` | répété | — |
| 3 | `ApplyLabels` | `apply_labels` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 4 | `RemoveLabels` | `remove_labels` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 5 | `PresentationLabel` | `presentation_label` | `uint32` | `uint` | singulier | — |

### `MoveAbility`

- **Fichier C#** : `GamePb/MoveAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `OptionalInt64`

- **Fichier C#** : `GamePb/OptionalInt64.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Value` | `value` | `int64` | `long` | singulier | — |

### `OutOfCombatUpgrade`

- **Fichier C#** : `GamePb/OutOfCombatUpgrade.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Prerequisite` | `prerequisite` | `game_pb.Prerequisite` | `Prerequisite` | singulier | — |
| 2 | `ModifierKey` | `modifier_key` | `uint32` | `uint` | singulier | — |

### `PatrolAbility`

- **Fichier C#** : `GamePb/PatrolAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `PerformActionAbility`

- **Fichier C#** : `GamePb/PerformActionAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 7

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PerformTime` | `perform_time` | `int64` | `long` | singulier | — |
| 2 | `PerformArcHalfAngle` | `perform_arc_half_angle` | `int64` | `long` | singulier | — |
| 3 | `PerformActions` | `perform_actions` | `game_pb.PerformActionConfig` | `RepeatedField<PerformActionConfig>` | répété | — |
| 4 | `AddModifierInstantKeys` | `add_modifier_instant_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 5 | `AddModifierCompleteKeys` | `add_modifier_complete_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 6 | `RemoveModifierInstantKeys` | `remove_modifier_instant_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 7 | `RemoveModifierCompleteKeys` | `remove_modifier_complete_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `PerformActionConfig`

- **Fichier C#** : `GamePb/PerformActionConfig.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PerformSummon` | `perform_summon` | `game_pb.PerformSummon` | `PerformSummon` | singulier | perform_action |
| 2 | `PerformTeleport` | `perform_teleport` | `game_pb.PerformTeleport` | `PerformTeleport` | singulier | perform_action |
| 3 | `PerformTeleportToNearest` | `perform_teleport_to_nearest` | `game_pb.PerformTeleportToNearest` | `PerformTeleportToNearest` | singulier | perform_action |

### `PerformSummon`

- **Fichier C#** : `GamePb/PerformSummon.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityType` | `entity_type` | `uint32` | `uint` | singulier | — |

### `PerformTeleport`

- **Fichier C#** : `GamePb/PerformTeleport.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `DistanceLimit` | `distance_limit` | `int64` | `long` | singulier | — |

### `PerformTeleportToNearest`

- **Fichier C#** : `GamePb/PerformTeleportToNearest.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `FindUnitTypes` | `find_unit_types` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 2 | `ArmyFilter` | `army_filter` | `uint32` | `uint` | singulier | — |
| 3 | `BiasTowardOrigin` | `bias_toward_origin` | `int64` | `long` | singulier | — |
| 4 | `PresentationLabelOnTarget` | `presentation_label_on_target` | `uint32` | `uint` | singulier | — |

### `PingCommand`

- **Fichier C#** : `GamePb/PingCommand.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Location` | `location` | `game_pb.Position` | `Position` | singulier | — |
| 2 | `PingId` | `ping_id` | `uint32` | `uint` | singulier | — |

### `PlaceUnitAbility`

- **Fichier C#** : `GamePb/PlaceUnitAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `EntityType` | `entity_type` | `uint32` | `uint` | singulier | — |

### `PlayerInput`

- **Fichier C#** : `GamePb/PlayerInput.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Actions` | `actions` | `game_pb.InputAction` | `RepeatedField<InputAction>` | répété | — |
| 2 | `DebugClientFrameMarker` | `debug_client_frame_marker` | `int32` | `int` | singulier | — |
| 3 | `DebugClientGameFrame` | `debug_client_game_frame` | `int32` | `int` | singulier | — |
| 4 | `DebugSystemChecksums` | `debug_system_checksums` | `uint64` | `RepeatedField<UInt64>` | répété | — |

### `Position`

- **Fichier C#** : `GamePb/Position.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `X` | `x` | `int64` | `long` | singulier | — |
| 2 | `Y` | `y` | `int64` | `long` | singulier | — |
| 3 | `Z` | `z` | `int64` | `long` | singulier | — |

### `Prerequisite`

- **Fichier C#** : `GamePb/Prerequisite.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TechBuilding` | `tech_building` | `uint32` | `uint` | singulier | — |
| 2 | `TechTier` | `tech_tier` | `uint32` | `uint` | singulier | — |
| 3 | `LabelFilter` | `label_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |

### `ProjectileConfig`

- **Fichier C#** : `GamePb/ProjectileConfig.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 10

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `ProjectileType` | `projectile_type` | `uint32` | `uint` | singulier | — |
| 2 | `Acceleration` | `acceleration` | `int64` | `long` | singulier | — |
| 3 | `LaunchSpeed` | `launch_speed` | `int64` | `long` | singulier | — |
| 4 | `HomeAbility` | `home_ability` | `int64` | `long` | singulier | — |
| 5 | `VisualRotationFactor` | `visual_rotation_factor` | `int64` | `long` | singulier | — |
| 6 | `SalvoCount` | `salvo_count` | `int32` | `int` | singulier | — |
| 7 | `IgnitionTimer` | `ignition_timer` | `int64` | `long` | singulier | — |
| 8 | `Gravity` | `gravity` | `int64` | `long` | singulier | — |
| 9 | `PreIgnitionLabel` | `pre_ignition_label` | `uint32` | `uint` | singulier | — |
| 10 | `LeadLagFactor` | `lead_lag_factor` | `int64` | `long` | singulier | — |

### `RallyPointAbility`

- **Fichier C#** : `GamePb/RallyPointAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `ReadyToPlay`

- **Fichier C#** : `GamePb/ReadyToPlay.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : envoyé par le client (`*ServerConsumer`)
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `Replay`

- **Fichier C#** : `GamePb/Replay.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `GameData` | `game_data` | `game_pb.GameData` | `GameData` | singulier | — |
| 2 | `InputActions` | `input_actions` | `game_pb.InputActions` | `RepeatedField<InputActions>` | répété | — |

### `ResourceCost`

- **Fichier C#** : `GamePb/ResourceCost.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `HealthPercent` | `health_percent` | `int64` | `long` | singulier | — |
| 2 | `PrimaryResource` | `primary_resource` | `int64` | `long` | singulier | — |
| 3 | `SecondaryResource` | `secondary_resource` | `int64` | `long` | singulier | — |

### `Rotation`

- **Fichier C#** : `GamePb/Rotation.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `X` | `x` | `int64` | `long` | singulier | — |
| 2 | `Y` | `y` | `int64` | `long` | singulier | — |
| 3 | `Z` | `z` | `int64` | `long` | singulier | — |
| 4 | `W` | `w` | `int64` | `long` | singulier | — |

### `SelfDestructAbility`

- **Fichier C#** : `GamePb/SelfDestructAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SelfDestructDeniedAbility`

- **Fichier C#** : `GamePb/SelfDestructDeniedAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SetupAbility`

- **Fichier C#** : `GamePb/SetupAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 5

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SetupTime` | `setup_time` | `int64` | `long` | singulier | — |
| 2 | `AddModifierInstantKeys` | `add_modifier_instant_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 3 | `AddModifierCompleteKeys` | `add_modifier_complete_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 4 | `RemoveModifierInstantKeys` | `remove_modifier_instant_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |
| 5 | `RemoveModifierCompleteKeys` | `remove_modifier_complete_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `SpawnWorkerAbility`

- **Fichier C#** : `GamePb/SpawnWorkerAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `SprayCommand`

- **Fichier C#** : `GamePb/SprayCommand.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Location` | `location` | `game_pb.Position` | `Position` | singulier | — |

### `StartGame`

- **Fichier C#** : `GamePb/StartGame.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `StatusEffectConfig`

- **Fichier C#** : `GamePb/StatusEffectConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `uint32` | `uint` | singulier | — |
| 2 | `Lifetime` | `lifetime` | `int64` | `long` | singulier | — |
| 3 | `InterruptOnAttack` | `interrupt_on_attack` | `bool` | `bool` | singulier | — |
| 4 | `ModifierKeys` | `modifier_keys` | `uint32` | `RepeatedField<UInt32>` | répété | — |

### `SuddenDeathRules`

- **Fichier C#** : `GamePb/SuddenDeathRules.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `BalanceOfPowerThreshold` | `balance_of_power_threshold` | `int64` | `long` | singulier | — |
| 2 | `TimeUntilDead` | `time_until_dead` | `int64` | `long` | singulier | — |

### `TargetAbilityConstraint`

- **Fichier C#** : `GamePb/TargetAbilityConstraint.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `RequiredFilter` | `required_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 2 | `TargetFilter` | `target_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 3 | `Range` | `range` | `int64` | `long` | singulier | — |
| 5 | `ActivatedArmyFilter` | `activated_army_filter` | `uint32` | `uint` | singulier | — |

### `TargetGroundCommandData`

- **Fichier C#** : `GamePb/TargetGroundCommandData.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Position` | `position` | `game_pb.Position` | `Position` | singulier | — |

### `TargetPriorityFilter`

- **Fichier C#** : `GamePb/TargetPriorityFilter.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Filter` | `filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 2 | `LowThreat` | `low_threat` | `bool` | `bool` | singulier | — |

### `TargetPriorityFilterConfig`

- **Fichier C#** : `GamePb/TargetPriorityFilterConfig.cs`
- **Descripteur** : `game_config_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Key` | `key` | `uint32` | `uint` | singulier | — |
| 2 | `TargetPriorityFilters` | `target_priority_filters` | `game_pb.TargetPriorityFilter` | `RepeatedField<TargetPriorityFilter>` | répété | — |

### `TargetUnitCommandData`

- **Fichier C#** : `GamePb/TargetUnitCommandData.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TargetEntityId` | `target_entity_id` | `uint32` | `uint` | singulier | — |
| 2 | `IsFocusFire` | `is_focus_fire` | `bool` | `bool` | singulier | — |
| 3 | `IsStickyPriorityTarget` | `is_sticky_priority_target` | `bool` | `bool` | singulier | — |

### `UICommand`

- **Fichier C#** : `GamePb/UICommand.cs`
- **Descripteur** : `game_messages_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `PingCommand` | `ping_command` | `game_pb.PingCommand` | `PingCommand` | singulier | command |
| 2 | `EmoteCommand` | `emote_command` | `game_pb.EmoteCommand` | `EmoteCommand` | singulier | command |
| 3 | `SprayCommand` | `spray_command` | `game_pb.SprayCommand` | `SprayCommand` | singulier | command |
| 4 | `CameraCommand` | `camera_command` | `game_pb.CameraCommand` | `CameraCommand` | singulier | command |

### `UnitSetupData`

- **Fichier C#** : `GamePb/UnitSetupData.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Expansion` | `expansion` | `game_pb.ExpansionComponent` | `ExpansionComponent` | singulier | unit_setup_data |
| 2 | `FundSource` | `fund_source` | `game_pb.FundSourceComponent` | `FundSourceComponent` | singulier | unit_setup_data |
| 3 | `WorkerLocations` | `worker_locations` | `game_pb.WorkerLocationsComponent` | `WorkerLocationsComponent` | singulier | unit_setup_data |

### `UnitUpgrade`

- **Fichier C#** : `GamePb/UnitUpgrade.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `Prerequisite` | `prerequisite` | `game_pb.Prerequisite` | `Prerequisite` | singulier | — |
| 2 | `AttributeModifierKey` | `attribute_modifier_key` | `uint32` | `uint` | singulier | — |

### `UnloadAbility`

- **Fichier C#** : `GamePb/UnloadAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 2

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `UnloadRange` | `unload_range` | `int64` | `long` | singulier | — |
| 2 | `UnloadDelay` | `unload_delay` | `int64` | `long` | singulier | — |

### `UpgradeAbility`

- **Fichier C#** : `GamePb/UpgradeAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `UpgradeTechBuilding` | `upgrade_tech_building` | `game_pb.UpgradeTechBuilding` | `UpgradeTechBuilding` | singulier | upgrade |

### `UpgradeTechBuilding`

- **Fichier C#** : `GamePb/UpgradeTechBuilding.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 3

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TechBuilding` | `tech_building` | `uint32` | `uint` | singulier | — |
| 2 | `ResearchTimeMs` | `research_time_ms` | `int64` | `long` | singulier | — |
| 3 | `TechTier` | `tech_tier` | `uint32` | `uint` | singulier | — |

### `WeaponConfig`

- **Fichier C#** : `GamePb/WeaponConfig.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 4

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `TargetFilter` | `target_filter` | `game_pb.LabelFilter` | `LabelFilter` | singulier | — |
| 2 | `MaxTargetRange` | `max_target_range` | `game_pb.OptionalInt64` | `OptionalInt64` | singulier | — |
| 3 | `PresentationLabel` | `presentation_label` | `uint32` | `uint` | singulier | — |
| 4 | `Projectile` | `projectile` | `game_pb.ProjectileConfig` | `ProjectileConfig` | singulier | — |

### `WorkerAbility`

- **Fichier C#** : `GamePb/WorkerAbility.cs`
- **Descripteur** : `game_abilities_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 0

Message sans champ : marqueur de notification ou de réponse.

### `WorkerLocationsComponent`

- **Fichier C#** : `GamePb/WorkerLocationsComponent.cs`
- **Descripteur** : `game_structures_pb.proto` (package `game_pb`) — apparié par tags
- **Usage client** : interne / hors enveloppe consumer
- **Champs** : 1

| # | Champ C# | Nom proto | Type proto | Type C# | Label | oneof |
|---:|---|---|---|---|---|---|
| 1 | `SpawnLocations` | `spawn_locations` | `game_pb.Hardpoint` | `RepeatedField<Hardpoint>` | répété | — |

## Énumérations

### `AIPlayerAssignmentState`

- **Fichier C#** : `AIPlayerAssignmentState.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Unassigned` | `UNASSIGNED` |
| 1 | `Assigned` | `ASSIGNED` |
| 2 | `Connected` | `CONNECTED` |

### `ArmyFilterType`

- **Fichier C#** : `ArmyFilterType.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 5

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Any` | `ANY` |
| 1 | `SelfOnly` | `SELF_ONLY` |
| 2 | `AllyOnly` | `ALLY_ONLY` |
| 3 | `SelfAndAlly` | `SELF_AND_ALLY` |
| 4 | `Enemy` | `ENEMY` |

### `AttributeModifierType`

- **Fichier C#** : `AttributeModifierType.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 2

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `AttrModAdditive` | `ATTR_MOD_ADDITIVE` |
| 1 | `AttrModMultiplicative` | `ATTR_MOD_MULTIPLICATIVE` |

### `AttributeType`

- **Fichier C#** : `AttributeType.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 15

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `AttrSpeed` | `ATTR_SPEED` |
| 1 | `AttrDamage` | `ATTR_DAMAGE` |
| 2 | `AttrCycleLength` | `ATTR_CYCLE_LENGTH` |
| 3 | `AttrRegen` | `ATTR_REGEN` |
| 4 | `AttrHealth` | `ATTR_HEALTH` |
| 5 | `AttrSplashDamageMultiplier` | `ATTR_SPLASH_DAMAGE_MULTIPLIER` |
| 6 | `AttrRegenPercent` | `ATTR_REGEN_PERCENT` |
| 7 | `AttrSplashDamageRadius` | `ATTR_SPLASH_DAMAGE_RADIUS` |
| 8 | `AttrCount` | `ATTR_COUNT` |
| 100 | `Attr2V2Damage` | `ATTR_2V2_DAMAGE` |
| 101 | `Attr2V2Health` | `ATTR_2V2_HEALTH` |
| 102 | `Attr2V2CycleLength` | `ATTR_2V2_CYCLE_LENGTH` |
| 103 | `Attr2V2SplashDamageRadius` | `ATTR_2v2_SPLASH_DAMAGE_RADIUS` |
| 104 | `Attr2V2Count` | `ATTR_2v2_COUNT` |
| 200 | `AttrFtueHealth` | `ATTR_FTUE_HEALTH` |

### `EntityCast`

- **Fichier C#** : `EntityCast.cs`
- **Descripteur** : `game_config_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Instant` | `ENTITY_CAST_INSTANT` |
| 1 | `Placeable` | `ENTITY_CAST_PLACEABLE` |
| 2 | `Passive` | `ENTITY_CAST_PASSIVE` |

### `EntityFlag`

- **Fichier C#** : `EntityFlag.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `DoesNotAttack` | `ENTITY_FLAG_DOES_NOT_ATTACK` |
| 1 | `NotTargetable` | `ENTITY_FLAG_NOT_TARGETABLE` |
| 2 | `ClusterCandidate` | `ENTITY_FLAG_CLUSTER_CANDIDATE` |

### `EntityState`

- **Fichier C#** : `EntityState.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 16

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `Idle` | `ENTITY_STATE_IDLE` |
| 1 | `Move` | `ENTITY_STATE_MOVE` |
| 2 | `Warmup` | `ENTITY_STATE_WARMUP` |
| 3 | `Attack` | `ENTITY_STATE_ATTACK` |
| 4 | `Cooldown` | `ENTITY_STATE_COOLDOWN` |
| 5 | `Deprecated5` | `DEPRECATED_5` |
| 6 | `Dead` | `ENTITY_STATE_DEAD` |
| 7 | `Birth` | `ENTITY_STATE_BIRTH` |
| 8 | `HoldPosition` | `ENTITY_STATE_HOLD_POSITION` |
| 9 | `Activation` | `ENTITY_STATE_ACTIVATION` |
| 10 | `TargetAssigned` | `ENTITY_STATE_TARGET_ASSIGNED` |
| 11 | `Setup` | `ENTITY_STATE_SETUP` |
| 12 | `FowReplica` | `ENTITY_STATE_FOW_REPLICA` |
| 13 | `TeleportStart` | `ENTITY_STATE_TELEPORT_START` |
| 14 | `TeleportEnd` | `ENTITY_STATE_TELEPORT_END` |
| -1 | `Unintialized` | `ENTITY_STATE_UNINTIALIZED` |

### `FoWPersistenceType`

- **Fichier C#** : `FoWPersistenceType.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 3

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `None` | `NONE` |
| 1 | `Persistent` | `PERSISTENT` |
| 2 | `PersistentSpawnReveal` | `PERSISTENT_SPAWN_REVEAL` |

### `GameInstanceState`

- **Fichier C#** : `GameInstanceState.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 4

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `WaitingToStart` | `WAITING_TO_START` |
| 1 | `Simulating` | `SIMULATING` |
| 2 | `Paused` | `PAUSED` |
| 3 | `Finished` | `FINISHED` |

### `LabelRegistryType`

- **Fichier C#** : `LabelRegistryType.cs`
- **Descripteur** : `game_types_pb.proto`
- **Valeurs** : 4

| Nombre | Valeur C# | Libellé proto |
|---:|---|---|
| 0 | `TestFixture` | `TEST_FIXTURE` |
| 1 | `Unit` | `UNIT` |
| 2 | `DebugRendering` | `DEBUG_RENDERING` |
| 3 | `Presentation` | `PRESENTATION` |

## Énumérations `oneof`

### `AbilityOneofCase`

- **Fichier C#** : `AbilityConfig.cs`
- **Message** : `AbilityConfig`
- **Cas** : 24

| Nombre | Cas |
|---:|---|
| 10 | `MoveAbility` |
| 11 | `AttackAbility` |
| 12 | `ApplyStatusEffectsAbility` |
| 13 | `HoldPositionAbility` |
| 14 | `UpgradeAbility` |
| 15 | `RallyPointAbility` |
| 16 | `PatrolAbility` |
| 17 | `SpawnWorkerAbility` |
| 18 | `WorkerAbility` |
| 19 | `BuildExpansionAbility` |
| 20 | `SetupAbility` |
| 21 | `LoadtargetAbility` |
| 22 | `EntertargetAbility` |
| 23 | `UnloadAbility` |
| 24 | `SelfDestructAbility` |
| 25 | `CreateUnitFromDeckAbility` |
| 26 | `PerformActionAbility` |
| 27 | `ContinuesAreaDamageAbility` |
| 28 | `DespawnAbility` |
| 29 | `CancelDelayedCommandAbility` |
| 30 | `SelfDestructDeniedAbility` |
| 31 | `AttachUnitArmyAbility` |
| 32 | `GrantImmunityArmyAbility` |
| 33 | `GrantModifierArmyAbility` |

### `ActionOneofCase`

- **Fichier C#** : `InputAction.cs`
- **Message** : `InputAction`
- **Cas** : 5

| Nombre | Cas |
|---:|---|
| 1 | `ExecuteCommand` |
| 2 | `CreateEntity` |
| 3 | `JoinArmy` |
| 4 | `DebugCommand` |
| 5 | `UiCommand` |

### `CommandDataOneofCase`

- **Fichier C#** : `CommandData.cs`
- **Message** : `CommandData`
- **Cas** : 3

| Nombre | Cas |
|---:|---|
| 1 | `InstantCommandData` |
| 2 | `TargetUnitCommandData` |
| 3 | `TargetGroundCommandData` |

### `CommandOneofCase`

- **Fichier C#** : `DebugCommand.cs`
- **Message** : `DebugCommand`
- **Cas** : 9

| Nombre | Cas |
|---:|---|
| 1 | `ModifyPlayerControl` |
| 2 | `ModifyDamage` |
| 3 | `ModifyFogOfWar` |
| 4 | `KillAllCombatUnit` |
| 5 | `AddResources` |
| 6 | `Teleport` |
| 7 | `KillUnits` |
| 8 | `UpdateGameConfig` |
| 9 | `ChangeArmy` |

### `CommandOneofCase`

- **Fichier C#** : `UICommand.cs`
- **Message** : `UICommand`
- **Cas** : 4

| Nombre | Cas |
|---:|---|
| 1 | `PingCommand` |
| 2 | `EmoteCommand` |
| 3 | `SprayCommand` |
| 4 | `CameraCommand` |

### `GameClientMessagesOneofCase`

- **Fichier C#** : `GameClientConsumer.cs`
- **Message** : `GameClientConsumer`
- **Cas** : 10

| Nombre | Cas |
|---:|---|
| 10 | `InputActionsEncoded` |
| 11 | `JoinedGame` |
| 12 | `GameStarted` |
| 13 | `GameEnded` |
| 14 | `LeftGame` |
| 15 | `CreateGameResponse` |
| 16 | `ConnectResponse` |
| 17 | `EndOfGameResponse` |
| 18 | `AiAssignmentNotification` |
| 19 | `DisconnectNotification` |

### `GameServerMessagesOneofCase`

- **Fichier C#** : `GameServerConsumer.cs`
- **Message** : `GameServerConsumer`
- **Cas** : 8

| Nombre | Cas |
|---:|---|
| 10 | `JoinGame` |
| 11 | `EndGame` |
| 12 | `LeaveGame` |
| 13 | `PlayerInput` |
| 14 | `DebugChangeGameInstanceSpeed` |
| 15 | `ReadyToPlay` |
| 16 | `ConnectRequest` |
| 17 | `EndOfGameRequest` |

### `PerformActionOneofCase`

- **Fichier C#** : `PerformActionConfig.cs`
- **Message** : `PerformActionConfig`
- **Cas** : 3

| Nombre | Cas |
|---:|---|
| 1 | `PerformSummon` |
| 2 | `PerformTeleport` |
| 3 | `PerformTeleportToNearest` |

### `UnitSetupDataOneofCase`

- **Fichier C#** : `UnitSetupData.cs`
- **Message** : `UnitSetupData`
- **Cas** : 3

| Nombre | Cas |
|---:|---|
| 1 | `Expansion` |
| 2 | `FundSource` |
| 3 | `WorkerLocations` |

### `UpgradeOneofCase`

- **Fichier C#** : `UpgradeAbility.cs`
- **Message** : `UpgradeAbility`
- **Cas** : 1

| Nombre | Cas |
|---:|---|
| 1 | `UpgradeTechBuilding` |

## Services

Chaque RPC est en flux duplex (`stream` en entrée et en sortie) : le client ouvre un seul flux par service.

### `GameService`

- **Fichier C#** : `GameService.cs`
- **Descripteur** : `game_pb.proto`

| RPC | Entrée | Sortie |
|---|---|---|
| `GameConnection` | `GameServerConsumer` | `GameClientConsumer` |

## Infrastructure gRPC

Classes générées par `grpc_csharp_plugin` : elles ne transportent pas de données mais portent le contrat (descripteur, base de service, cache de messages).

| Type | Genre | Fichier C# |
|---|---|---|
| `GameAbilitiesPbReflection` | reflection | `GameAbilitiesPbReflection.cs` |
| `GameConfigPbReflection` | reflection | `GameConfigPbReflection.cs` |
| `GameDebugPbReflection` | reflection | `GameDebugPbReflection.cs` |
| `GameMessagesPbReflection` | reflection | `GameMessagesPbReflection.cs` |
| `GamePbReflection` | reflection | `GamePbReflection.cs` |
| `GameServiceBase` | service base | `GameService.cs` |
| `GameServiceClient` | service client | `GameService.cs` |
| `__Helper_MessageCache` | cache de messages | `GameService.cs` |
| `GameStructuresPbReflection` | reflection | `GameStructuresPbReflection.cs` |
| `GameTypesPbReflection` | reflection | `GameTypesPbReflection.cs` |

## Inventaire des types

| Type | Genre | Éléments |
|---|---|---:|
| `__Helper_MessageCache` | cache de messages | 0 |
| `AIPlayerAssignmentState` | enum | 3 |
| `ArmyFilterType` | enum | 5 |
| `AttributeModifierType` | enum | 2 |
| `AttributeType` | enum | 15 |
| `EntityCast` | enum | 3 |
| `EntityFlag` | enum | 3 |
| `EntityState` | enum | 16 |
| `FoWPersistenceType` | enum | 3 |
| `GameInstanceState` | enum | 4 |
| `LabelRegistryType` | enum | 4 |
| `AbilityOneofCase` | enum oneof | 24 |
| `ActionOneofCase` | enum oneof | 5 |
| `CommandDataOneofCase` | enum oneof | 3 |
| `CommandOneofCase` | enum oneof | 9 |
| `CommandOneofCase` | enum oneof | 4 |
| `GameClientMessagesOneofCase` | enum oneof | 10 |
| `GameServerMessagesOneofCase` | enum oneof | 8 |
| `PerformActionOneofCase` | enum oneof | 3 |
| `UnitSetupDataOneofCase` | enum oneof | 3 |
| `UpgradeOneofCase` | enum oneof | 1 |
| `AbilityConfig` | message | 32 |
| `AIPlayerAssignmentNotification` | message | 3 |
| `AIPlayerConnectInfo` | message | 2 |
| `ApplyStatusEffectsAbility` | message | 1 |
| `ArmyConfig` | message | 7 |
| `ArmyModifiers` | message | 2 |
| `AttachUnitArmyAbility` | message | 2 |
| `AttackAbility` | message | 0 |
| `AttackAbilityUpgrade` | message | 2 |
| `AttackConfig` | message | 10 |
| `AttackModifierConfig` | message | 5 |
| `BuildExpansionAbility` | message | 0 |
| `CadenceRules` | message | 2 |
| `CameraCommand` | message | 1 |
| `CancelDelayedCommandAbility` | message | 0 |
| `Charges` | message | 4 |
| `CommandData` | message | 3 |
| `ConnectRequest` | message | 8 |
| `ConnectResponse` | message | 0 |
| `ContinuesAreaDamageAbility` | message | 5 |
| `CreateEntityAction` | message | 5 |
| `CreateGameNotification` | message | 2 |
| `CreateGameRequest` | message | 9 |
| `CreateGameResponse` | message | 2 |
| `CreateUnitAbility` | message | 2 |
| `CreateUnitFromDeckAbility` | message | 1 |
| `DebugAddResourceCommand` | message | 3 |
| `DebugChangeArmyCommand` | message | 4 |
| `DebugChangeGameInstanceSpeed` | message | 2 |
| `DebugCommand` | message | 9 |
| `DebugKillAllCombatUnitCommand` | message | 1 |
| `DebugKillUnitsCommand` | message | 1 |
| `DebugModifyDamageCommand` | message | 1 |
| `DebugModifyFogOfWarCommand` | message | 1 |
| `DebugModifyPlayerControlCommand` | message | 1 |
| `DebugTeleportCommand` | message | 4 |
| `DebugUpdateGameConfigCommand` | message | 1 |
| `DeckConfig` | message | 1 |
| `DespawnAbility` | message | 1 |
| `DynamicArmyConfig` | message | 2 |
| `DynamicGameConfig` | message | 1 |
| `EmoteCommand` | message | 1 |
| `EndGame` | message | 0 |
| `EnterTargetAbility` | message | 1 |
| `EntityAttribute` | message | 2 |
| `EntityAttributeModifier` | message | 2 |
| `EntityConfig` | message | 29 |
| `EntityLabel` | message | 2 |
| `ExecuteCommand` | message | 3 |
| `ExecuteCommandEntityTypeData` | message | 3 |
| `ExpansionComponent` | message | 1 |
| `FundSourceComponent` | message | 4 |
| `GameClientConsumer` | message | 12 |
| `GameConfig` | message | 18 |
| `GameData` | message | 2 |
| `GameEnded` | message | 2 |
| `GameFilters` | message | 29 |
| `GamelModeInformation` | message | 3 |
| `GameServerConsumer` | message | 9 |
| `GameStarted` | message | 2 |
| `GetGameVersion` | message | 0 |
| `GetGameVersionResponse` | message | 1 |
| `GlobalConfig` | message | 50 |
| `GlobalOutOfCombat` | message | 1 |
| `GrantImmunityArmyAbility` | message | 1 |
| `GrantModifierArmyAbility` | message | 2 |
| `Hardpoint` | message | 3 |
| `HoldPositionAbility` | message | 0 |
| `InputAction` | message | 5 |
| `InputActionQueue` | message | 1 |
| `InputActions` | message | 7 |
| `InputActionsByPlayer` | message | 3 |
| `InputActionsEncoded` | message | 1 |
| `InstantCommandData` | message | 0 |
| `JoinArmyAction` | message | 4 |
| `JoinedGame` | message | 8 |
| `JoinGame` | message | 6 |
| `JoinMatchmakingQueue` | message | 5 |
| `JoinMatchmakingQueueAsParty` | message | 3 |
| `LabelFilter` | message | 2 |
| `LeaveGame` | message | 0 |
| `LeftGame` | message | 3 |
| `LoadTargetAbility` | message | 2 |
| `MapConfig` | message | 5 |
| `ModifierConfig` | message | 5 |
| `MoveAbility` | message | 0 |
| `OptionalInt64` | message | 1 |
| `OutOfCombatUpgrade` | message | 2 |
| `PatrolAbility` | message | 0 |
| `PerformActionAbility` | message | 7 |
| `PerformActionConfig` | message | 3 |
| `PerformSummon` | message | 1 |
| `PerformTeleport` | message | 1 |
| `PerformTeleportToNearest` | message | 4 |
| `PingCommand` | message | 2 |
| `PlaceUnitAbility` | message | 1 |
| `PlayerInput` | message | 4 |
| `Position` | message | 3 |
| `Prerequisite` | message | 3 |
| `ProjectileConfig` | message | 10 |
| `RallyPointAbility` | message | 0 |
| `ReadyToPlay` | message | 0 |
| `Replay` | message | 2 |
| `ResourceCost` | message | 3 |
| `Rotation` | message | 4 |
| `SelfDestructAbility` | message | 0 |
| `SelfDestructDeniedAbility` | message | 0 |
| `SetupAbility` | message | 5 |
| `SpawnWorkerAbility` | message | 0 |
| `SprayCommand` | message | 1 |
| `StartGame` | message | 0 |
| `StatusEffectConfig` | message | 4 |
| `SuddenDeathRules` | message | 2 |
| `TargetAbilityConstraint` | message | 4 |
| `TargetGroundCommandData` | message | 1 |
| `TargetPriorityFilter` | message | 2 |
| `TargetPriorityFilterConfig` | message | 2 |
| `TargetUnitCommandData` | message | 3 |
| `UICommand` | message | 4 |
| `UnitSetupData` | message | 3 |
| `UnitUpgrade` | message | 2 |
| `UnloadAbility` | message | 2 |
| `UpgradeAbility` | message | 1 |
| `UpgradeTechBuilding` | message | 3 |
| `WeaponConfig` | message | 4 |
| `WorkerAbility` | message | 0 |
| `WorkerLocationsComponent` | message | 1 |
| `GameAbilitiesPbReflection` | reflection | 0 |
| `GameConfigPbReflection` | reflection | 0 |
| `GameDebugPbReflection` | reflection | 0 |
| `GameMessagesPbReflection` | reflection | 0 |
| `GamePbReflection` | reflection | 0 |
| `GameStructuresPbReflection` | reflection | 0 |
| `GameTypesPbReflection` | reflection | 0 |
| `GameService` | service | 1 |
| `GameServiceBase` | service base | 0 |
| `GameServiceClient` | service client | 0 |
