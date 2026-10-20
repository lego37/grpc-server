# Inventaire protobuf (genere)

Genere le 2026-10-20 22:38 par `analysis/proto_inventory.py`.

Source : `frontemu/proto/*.proto` + `frontemu/front_emu.py`.

**Ne pas editer a la main** : relancer le script apres toute modification du serveur ou des protos.


## 1. Services declares

| proto | service | rpc | utilise par le client |
|---|---|---|---|
| account_server_pb.proto | AccountService | `AccountConnection(account_pb.AccountServerConsumer) -> account_pb.AccountClientConsumer` | non (server<->server) |
| data_server_pb.proto | DataService | `DataConnection(data_pb.DataServerConsumer) -> data_pb.DataClientConsumer` | non (server<->server) |
| discovery_server_pb.proto | DiscoveryService | `DiscoveryConnection(discovery_pb.DiscoveryServerConsumer) -> discovery_pb.DiscoveryClientConsumer` | non (server<->server) |
| external_server_pb.proto | ExternalService | `ExternalConnection(external_pb.ExternalServerConsumer) -> external_pb.ExternalClientConsumer` | non (server<->server) |
| front_pb.proto | FrontService | `FrontConnection(front_pb.FrontServerConsumer) -> front_pb.FrontClientConsumer` | **oui** |
| game_manager_server_pb.proto | GameManagerService | `GameManagerConnection(game_manager_pb.GameManagerServerConsumer) -> game_manager_pb.GameManagerClientConsumer` | non (server<->server) |
| game_manager_server_pb.proto | GameManagerInternalGameService | `GameManagerInternalGameConnection(game_manager_pb.GameManagerInternalGameServerConsumer) -> game_manager_pb.GameManagerInternalGameClientConsumer` | non (server<->server) |
| game_pb.proto | GameService | `GameConnection(game_pb.GameServerConsumer) -> game_pb.GameClientConsumer` | **oui** |
| matchmaking_server_pb.proto | MatchmakingService | `MatchmakingConnection(matchmaking_pb.MatchmakingServerConsumer) -> matchmaking_pb.MatchmakingClientConsumer` | non (server<->server) |
| party_server_pb.proto | PartyService | `PartyConnection(party_pb.PartyServerConsumer) -> party_pb.PartyClientConsumer` | non (server<->server) |
| reward_server_pb.proto | RewardService | `RewardConnection(reward_pb.RewardServerConsumer) -> reward_pb.RewardClientConsumer` | non (server<->server) |

## 2. Enveloppes du protocole client

Lecture : `statut` = ce que fait FrontEmu aujourd'hui ; `reponse` = le ou les champs emis en retour.


### front_pb.FrontServerConsumer  (client -> serveur)

| # | champ | message | statut | reponse / emetteur |
|---|---|---|---|---|
| 1 | `message_context` | `common_pb.MessageContext` | en-tete | - |
| 10 | `check_client_version` | `front_pb.ClientCheckVersionRequest` | traite | version_response |
| 11 | `get_filtered_environments` | `front_pb.GetFilteredEnvironmentsRequest` | traite | filtered_environments_response |
| 12 | `steam_login_request` | `front_pb.SteamLoginRequest` | traite | login_response, version_response, debug_info_update |
| 13 | `update_deck` | `front_pb.UpdateDeck` | traite | (aucune reponse) |
| 14 | `join_matchmaking_queue` | `game_pb.JoinMatchmakingQueue` | traite | matchmaking_queue_update, matchmaking_game_found_notification |
| 15 | `leave_matchmaking_queue` | `common_pb.LeaveMatchmakingQueue` | traite | matchmaking_queue_update |
| 17 | `create_game_request` | `game_pb.CreateGameRequest` | traite | create_game_response |
| 18 | `force_matchmaking_batch` | `common_pb.ForceMatchmakingBatch` | non reference | - |
| 19 | `update_in_game_status_notification` | `front_pb.UpdateInGameStatusNotification` | traite | matchmaking_queue_update |
| 20 | `profile_request` | `front_pb.ProfileRequest` | traite | profile_response |
| 21 | `save_decks_request` | `front_pb.SaveDecksRequest` | traite | save_decks_response |
| 22 | `get_game_versions` | `front_pb.GetGameVersions` | traite | get_game_versions_response |
| 23 | `invite_player_to_party_request` | `front_pb.InvitePlayerToPartyRequest` | traite | invite_player_to_party_response |
| 24 | `cancel_invite_to_party_request` | `front_pb.CancelInviteToPartyRequest` | traite | cancel_invite_to_party_response |
| 25 | `party_invite_reply_request` | `front_pb.PartyInviteReplyRequest` | traite | party_invite_reply_response |
| 26 | `join_matchmaking_queue_as_party` | `game_pb.JoinMatchmakingQueueAsParty` | traite | (aucune reponse) |
| 27 | `disband_party_notification` | `front_pb.DisbandPartyNotification` | traite | (aucune reponse) |
| 28 | `save_deck_request` | `front_pb.SaveDeckRequest` | traite | save_deck_response |
| 29 | `save_selected_deck_request` | `front_pb.SaveSelectedDeckRequest` | traite | save_deck_response |
| 30 | `sent_rich_presence_join_request_notification` | `front_pb.SentRichPresenceJoinRequestNotification` | traite | (aucune reponse) |
| 31 | `bi_client_telemetry_notification` | `business_intelligence_pb.BIClientTelemetryNotification` | traite | (aucune reponse) |
| 32 | `debug_command_notification` | `front_pb.DebugCommandNotification` | traite | profile_response |
| 33 | `create_lobby_request` | `front_pb.CreateLobbyRequest` | traite | create_lobby_response |
| 34 | `update_lobby_state_request` | `front_pb.UpdateLobbyStateRequest` | traite | update_lobby_state_response, lobby_closed_notification |
| 35 | `tutorial_part_complete_notification` | `front_pb.TutorialPartCompleteNotification` | traite | (aucune reponse) |
| 36 | `reconcile_progression_request` | `common_pb.ReconcileProgressionRequest` | traite | reconcile_progression_response |
| 37 | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutRequest` | traite | (aucune reponse) |
| 38 | `clear_last_game_conn_info_request` | `front_pb.ClearLastGameConnectionInfoRequest` | traite | clear_last_game_conn_info_response |
| 39 | `validate_judge_login_request` | `common_pb.ValidateJudgeLoginRequest` | traite | validate_judge_login_response |
| 40 | `judge_pay_request` | `common_pb.JudgePayRequest` | traite | judge_pay_response |
| 41 | `report_pay_notification` | `common_pb.ReportPayNotification` | traite | (aucune reponse) |
| 42 | `survey_1_criteria_met_notification` | `front_pb.Survey1CriteriaMetNotification` | traite | (aucune reponse) |

### front_pb.FrontClientConsumer  (serveur -> client)

| # | champ | message | statut | reponse / emetteur |
|---|---|---|---|---|
| 1 | `message_context` | `common_pb.MessageContext` | en-tete | - |
| 2 | `error` | `common_pb.Error` | emis | dans emit |
| 10 | `version_response` | `front_pb.ClientCheckVersionResponse` | emis | reponse a check_client_version, steam_login_request |
| 11 | `filtered_environments_response` | `front_pb.GetFilteredEnvironmentsResponse` | emis | reponse a get_filtered_environments |
| 12 | `login_response` | `front_pb.LoginResponse` | emis | reponse a steam_login_request |
| 13 | `debug_info_update` | `front_pb.DebugInfoUpdateNotification` | emis | reponse a steam_login_request |
| 14 | `matchmaking_queue_update` | `common_pb.MatchmakingQueueUpdate` | emis | reponse a join_matchmaking_queue, leave_matchmaking_queue, update_in_game_status_notification |
| 15 | `create_game_response` | `game_pb.CreateGameResponse` | emis | reponse a create_game_request |
| 16 | `matchmaking_game_found_notification` | `front_pb.MatchmakingGameFoundNotification` | emis | reponse a join_matchmaking_queue |
| 17 | `profile_response` | `front_pb.ProfileResponse` | emis | reponse a debug_command_notification, profile_request |
| 18 | `save_decks_response` | `front_pb.SaveDecksResponse` | emis | reponse a save_decks_request |
| 19 | `get_game_versions_response` | `front_pb.GetGameVersionsResponse` | emis | reponse a get_game_versions |
| 20 | `save_profile_notification` | `front_pb.SaveProfileNotification` | jamais emis | - |
| 21 | `invite_player_to_party_response` | `front_pb.InvitePlayerToPartyResponse` | emis | reponse a invite_player_to_party_request |
| 22 | `cancel_invite_to_party_response` | `front_pb.CancelInviteToPartyResponse` | emis | reponse a cancel_invite_to_party_request |
| 23 | `party_invite_update_notification` | `front_pb.PartyInviteUpdateNotification` | jamais emis | - |
| 24 | `party_invite_request_notification` | `front_pb.PartyInviteRequestNotification` | jamais emis | - |
| 25 | `party_invite_reply_response` | `front_pb.PartyInviteReplyResponse` | emis | reponse a party_invite_reply_request |
| 26 | `party_disbanded_notification` | `front_pb.PartyDisbandedNotification` | jamais emis | - |
| 27 | `save_deck_response` | `front_pb.SaveDeckResponse` | emis | reponse a save_deck_request, save_selected_deck_request |
| 28 | `custom_game_created_notification` | `front_pb.CustomGameCreatedNotification` | jamais emis | - |
| 29 | `create_lobby_response` | `front_pb.CreateLobbyResponse` | emis | reponse a create_lobby_request |
| 30 | `update_lobby_state_response` | `front_pb.UpdateLobbyStateResponse` | emis | reponse a update_lobby_state_request |
| 31 | `lobby_state_notification` | `front_pb.LobbyStateNotification` | jamais emis | - |
| 32 | `lobby_closed_notification` | `front_pb.LobbyClosedNotification` | emis | reponse a update_lobby_state_request |
| 33 | `service_event_notification` | `front_pb.ServiceEventNotification` | jamais emis | - |
| 34 | `reconcile_progression_response` | `common_pb.ReconcileProgressionResponse` | emis | reponse a reconcile_progression_request |
| 35 | `free_unit_rotation_changed_notification` | `front_pb.FreeUnitRotationChangedNotification` | jamais emis | - |
| 36 | `save_cosmetic_loadout_request` | `common_pb.SaveCosmeticLoadoutResponse` | jamais emis | - |
| 37 | `clear_last_game_conn_info_response` | `front_pb.ClearLastGameConnectionInfoResponse` | emis | reponse a clear_last_game_conn_info_request |
| 38 | `validate_judge_login_response` | `common_pb.ValidateJudgeLoginResponse` | emis | reponse a validate_judge_login_request |
| 39 | `judge_pay_response` | `common_pb.JudgePayResponse` | emis | reponse a judge_pay_request |
| 40 | `judge_timing_notification` | `common_pb.JudgeTimingNotification` | jamais emis | - |
| 41 | `disconnect_notification` | `common_pb.DisconnectNotification` | jamais emis | - |

### game_pb.GameServerConsumer  (client -> serveur)

| # | champ | message | statut | reponse / emetteur |
|---|---|---|---|---|
| 1 | `message_context` | `common_pb.MessageContext` | en-tete | - |
| 10 | `join_game` | `game_pb.JoinGame` | traite | joined_game, ai_assignment_notification |
| 11 | `end_game` | `game_pb.EndGame` | traite | (aucune reponse) |
| 12 | `leave_game` | `game_pb.LeaveGame` | traite | left_game |
| 13 | `player_input` | `game_pb.PlayerInput` | traite | (aucune reponse) |
| 14 | `debug_change_game_instance_speed` | `game_pb.DebugChangeGameInstanceSpeed` | traite | (aucune reponse) |
| 15 | `ready_to_play` | `game_pb.ReadyToPlay` | traite | game_started (differe) |
| 16 | `connect_request` | `game_pb.ConnectRequest` | traite | connect_response |
| 17 | `end_of_game_request` | `common_pb.EndOfGameRequest` | traite | end_of_game_response |

### game_pb.GameClientConsumer  (serveur -> client)

| # | champ | message | statut | reponse / emetteur |
|---|---|---|---|---|
| 1 | `message_context` | `common_pb.MessageContext` | en-tete | - |
| 2 | `error` | `common_pb.Error` | emis | dans emit |
| 10 | `input_actions_encoded` | `game_pb.InputActionsEncoded` | emis | dans _run, log_game_out |
| 11 | `joined_game` | `game_pb.JoinedGame` | emis | reponse a join_game |
| 12 | `game_started` | `game_pb.GameStarted` | emis | dans broadcast_started |
| 13 | `game_ended` | `game_pb.GameEnded` | jamais emis | - |
| 14 | `left_game` | `game_pb.LeftGame` | emis | reponse a leave_game |
| 15 | `create_game_response` | `game_pb.CreateGameResponse` | emis | reponse a create_game_request |
| 16 | `connect_response` | `game_pb.ConnectResponse` | emis | reponse a connect_request |
| 17 | `end_of_game_response` | `common_pb.EndOfGameResponse` | emis | reponse a end_of_game_request |
| 18 | `ai_assignment_notification` | `game_pb.AIPlayerAssignmentNotification` | emis | reponse a join_game |
| 19 | `disconnect_notification` | `common_pb.DisconnectNotification` | jamais emis | - |

## 3. Detail des messages de reponse

Champs a remplir pour chaque reponse listee ci-dessus (numeros = tags protobuf).


#### `front_pb.ClientCheckVersionResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `front_version_response` | `common_pb.VersionResponse` | optional |

#### `front_pb.GetFilteredEnvironmentsResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `accessible_environments` | `common_pb.EnvironmentConfig` | repeated |
| 2 | `inaccessible_environments` | `common_pb.EnvironmentConfig` | repeated |

#### `front_pb.LoginResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 2 | `profile_data` | `common_pb.ProfileData` | optional |
| 3 | `front_handle` | `common_pb.ServiceHandle` | optional |
| 4 | `unix_server_time_milliseconds` | `int64` | optional |
| 5 | `environment_name` | `string` | optional |
| 6 | `progression_proving_grounds` | `common_pb.ProgressionRuntimeState` | optional |
| 7 | `stat_source_collections` | `common_pb.StatSourceCollection` | repeated |
| 8 | `free_unit_rotation` | `common_pb.FreeUnitRotationConfig` | optional |
| 9 | `account_created` | `bool` | optional |
| 10 | `matchmaking_region` | `common_pb.Region` | optional |
| 11 | `server_flags` | `front_pb.ServerFlags` | optional |
| 12 | `front_session_handle` | `common_pb.PlayerSessionHandle` | optional |
| 13 | `current_season` | `common_pb.SeasonRuntimeState` | optional |
| 14 | `daily_quests` | `common_pb.QuestRuntimeState` | repeated |
| 15 | `a_better_choice_experiments` | `common_pb.ABetterChoiceExperiment` | repeated |
| 16 | `cosmetic_loadout` | `common_pb.CosmeticLoadout` | optional |
| 17 | `judge_login_data` | `common_pb.JudgeLoginData` | optional |
| 18 | `lobby_game_data` | `game_pb.GameConfig` | optional |
| 19 | `daily_login_rewards_track` | `common_pb.DailyLoginRewardTrackRuntimeState` | optional |
| 20 | `player_handle` | `common_pb.PlayerHandleWithName` | optional |
| 21 | `name_restricted_region` | `bool` | optional |

#### `front_pb.DebugInfoUpdateNotification`  (front_matchmaking_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `instances` | `common_pb.GameConnectionInfo` | repeated |
| 2 | `queue_states` | `front_pb.MatchmakingQueueInfo` | repeated |
| 3 | `connected_client_count` | `int32` | optional |
| 4 | `time_travel_server_time_unix_seconds` | `int64` | optional |

#### `common_pb.MatchmakingQueueUpdate`  (common_matchmaking_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `in_queue` | `bool` | optional |
| 3 | `members_in_party` | `common_pb.MatchmakingPartyMember` | repeated |
| 4 | `required_version` | `string` | optional |
| 5 | `required_dll_profile` | `string` | optional |
| 6 | `game_mode` | `common_pb.GameMode` | optional |
| 7 | `game_found` | `bool` | optional |
| 9 | `time_entered_queue_unix_milliseconds` | `int64` | optional |
| 10 | `region` | `common_pb.Region` | optional |

#### `game_pb.CreateGameResponse`  (game_messages_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `created_game` | `common_pb.GameConnectionInfo` | optional |
| 2 | `game_mode` | `common_pb.GameMode` | optional |

#### `front_pb.MatchmakingGameFoundNotification`  (front_matchmaking_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `created_game` | `common_pb.GameConnectionInfo` | optional |

#### `front_pb.ProfileResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `profile_data` | `common_pb.ProfileData` | optional |

#### `front_pb.SaveDecksResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `save_ok` | `bool` | optional |

#### `front_pb.GetGameVersionsResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `game_versions` | `common_pb.VersionConfig` | repeated |

#### `front_pb.InvitePlayerToPartyResponse`  (front_party_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `player_handle` | `common_pb.PlayerHandleWithName` | optional |
| 2 | `expiry_time_unix_milliseconds` | `int64` | optional |
| 3 | `automated_acceptance` | `bool` | optional |
| 4 | `party_type` | `common_pb.PartyType` | optional |

#### `front_pb.CancelInviteToPartyResponse`  (front_party_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `player_handle` | `common_pb.PlayerHandle` | optional |

#### `front_pb.PartyInviteReplyResponse`  (front_party_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `inParty` | `bool` | optional |
| 2 | `members` | `common_pb.PlayerHandleWithName` | repeated |
| 3 | `inviter` | `common_pb.PlayerHandleWithName` | optional |
| 4 | `party_type` | `common_pb.PartyType` | optional |
| 5 | `external_team_rating` | `int32` | optional |

#### `front_pb.SaveDeckResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `save_ok` | `bool` | optional |

#### `front_pb.CreateLobbyResponse`  (front_party_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `lobby_state` | `front_pb.LobbyStateNotification` | optional |

#### `front_pb.UpdateLobbyStateResponse`  (front_party_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `current_state` | `front_pb.LobbyStateNotification` | optional |

#### `front_pb.LobbyClosedNotification`  (front_party_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 2 | `front_receiver` | `common_pb.PlayerHandle` | optional |
| 3 | `closure_type` | `front_pb.LobbyCloseType` | optional |

#### `common_pb.ReconcileProgressionResponse`  (common_data_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `player_progression` | `common_pb.PlayerProgression` | optional |
| 2 | `new_rewards` | `common_pb.GrantedNewReward` | repeated |
| 3 | `feature_flags` | `uint64` | optional |

#### `front_pb.ClearLastGameConnectionInfoResponse`  (front_pb.proto)

| # | champ | type | label |
|---|---|---|---|

#### `common_pb.ValidateJudgeLoginResponse`  (common_data_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `ais_country` | `string` | optional |
| 2 | `is_adult` | `bool` | optional |
| 3 | `enabled_config` | `common_pb.AIS_EnabledConf` | optional |
| 4 | `game_tracking_report` | `common_pb.AIS_GameTrackingReport` | optional |

#### `common_pb.JudgePayResponse`  (common_data_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `instructions` | `common_pb.AIS_Instructions` | repeated |

#### `game_pb.InputActionsEncoded`  (game_messages_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `input_actions` | `bytes` | optional |

#### `game_pb.JoinedGame`  (game_messages_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `game_handle` | `common_pb.GameHandle` | optional |
| 2 | `player_handle` | `common_pb.PlayerGameHandle` | optional |
| 3 | `server_state` | `game_pb.GameInstanceState` | optional |
| 4 | `game_data_encoded` | `bytes` | optional |
| 5 | `spectator` | `bool` | optional |
| 6 | `game_connection_info` | `common_pb.GameConnectionInfo` | optional |
| 8 | `input_actions_encoded` | `bytes` | optional |
| 9 | `reconnected` | `bool` | optional |

#### `game_pb.GameStarted`  (game_messages_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `game_handle` | `common_pb.GameHandle` | optional |
| 2 | `server_state` | `game_pb.GameInstanceState` | optional |

#### `game_pb.LeftGame`  (game_messages_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `game_handle` | `common_pb.GameHandle` | optional |
| 2 | `player_handle` | `common_pb.PlayerGameHandle` | optional |
| 3 | `server_state` | `game_pb.GameInstanceState` | optional |

#### `game_pb.ConnectResponse`  (game_messages_pb.proto)

| # | champ | type | label |
|---|---|---|---|

#### `common_pb.EndOfGameResponse`  (common_data_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `progression` | `common_pb.PlayerProgression` | optional |
| 2 | `new_rewards` | `common_pb.GrantedNewReward` | repeated |
| 3 | `feature_flags` | `uint64` | optional |
| 4 | `player_ratings` | `common_pb.MatchmakingRating` | repeated |
| 5 | `game_mode` | `common_pb.GameMode` | optional |
| 6 | `winning_alliance_id` | `uint32` | optional |

#### `game_pb.AIPlayerAssignmentNotification`  (game_messages_pb.proto)

| # | champ | type | label |
|---|---|---|---|
| 1 | `ai_player_game_handle` | `common_pb.PlayerGameHandle` | optional |
| 2 | `army_id` | `uint32` | optional |
| 3 | `sequence_id` | `uint32` | optional |

## 4. Champs jamais utilises

| sens | champ | remarque |
|---|---|---|
| client -> serveur | `force_matchmaking_batch` (#18) | debug / jamais envoye par ce build |
| serveur -> client | `save_profile_notification` (#20) | aucune trace dans FrontEmu |
| serveur -> client | `party_invite_update_notification` (#23) | aucune trace dans FrontEmu |
| serveur -> client | `party_invite_request_notification` (#24) | aucune trace dans FrontEmu |
| serveur -> client | `party_disbanded_notification` (#26) | aucune trace dans FrontEmu |
| serveur -> client | `custom_game_created_notification` (#28) | aucune trace dans FrontEmu |
| serveur -> client | `lobby_state_notification` (#31) | aucune trace dans FrontEmu |
| serveur -> client | `service_event_notification` (#33) | aucune trace dans FrontEmu |
| serveur -> client | `free_unit_rotation_changed_notification` (#35) | aucune trace dans FrontEmu |
| serveur -> client | `save_cosmetic_loadout_request` (#36) | aucune trace dans FrontEmu |
| serveur -> client | `judge_timing_notification` (#40) | aucune trace dans FrontEmu |
| serveur -> client | `disconnect_notification` (#41) | aucune trace dans FrontEmu |
| serveur -> client | `game_ended` (#13) | aucune trace dans FrontEmu |
| serveur -> client | `disconnect_notification` (#19) | aucune trace dans FrontEmu |
