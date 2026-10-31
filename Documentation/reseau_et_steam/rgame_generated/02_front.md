# 02 — Front : les 64 cas du flux

**Rôle** : documenter chaque message du flux `FrontConnection` : qui l'envoie,
quand, quels champs comptent, quelle réponse le serveur doit produire. C'est
le contrat le plus important : le client retail ouvre ce flux avant tout.

**Preuves** : `FrontPb/FrontServerConsumer.cs` (32 cas utiles),
`FrontPb/FrontClientConsumer.cs` (32 cas utiles), les 93 messages `FrontPb`,
`front_pb.recovered.proto`, `front_party_pb`, `front_matchmaking_pb`,
`front_debug_pb`. Les séquences observées viennent de FrontEmu et des captures
`h2_dumps` (voir [`../04_contrats_front.md`](../04_contrats_front.md)).

**Annexe exhaustive** : [`annexes/FrontPb.md`](annexes/FrontPb.md).

---

## 1. Forme du flux

Le client envoie un `FrontServerConsumer` et reçoit un `FrontClientConsumer`.
Les deux enveloppes ont `message_context = 1` ; le client peut aussi recevoir
`error = 2`. La charge utile commence à 10.

Le client **n'envoie pas** de RPC par action : il écrit dans le flux et attend
les notifications. Un serveur doit donc :

1. lire en boucle les `FrontServerConsumer` ;
2. traiter le cas `oneof` présent ;
3. répondre dans le même flux avec le `FrontClientConsumer` correspondant ;
4. conserver l'état de session (identité, deck, partie, lobby) entre les
   messages.

## 2. Table de routage complète

### 2.1 Client → serveur (`FrontServerConsumer`)

| # | Cas | Type | Réponse attendue | Rôle |
|---:|---|---|---|---|
| 1 | `message_context` | `MessageContext` | — | corrélation |
| 10 | `check_client_version` | `ClientCheckVersionRequest` | `version_response` (10) | **code mort** côté client |
| 11 | `get_filtered_environments` | `GetFilteredEnvironmentsRequest` | `filtered_environments_response` (11) | liste des environnements |
| 12 | `steam_login_request` | `SteamLoginRequest` | `login_response` (12) | **premier message réel** |
| 13 | `update_deck` | `UpdateDeck` | aucun dédié | met à jour le deck de session |
| 14 | `join_matchmaking_queue` | `JoinMatchmakingQueue` | `matchmaking_queue_update` (14) | entre en file |
| 15 | `leave_matchmaking_queue` | `LeaveMatchmakingQueue` | `matchmaking_queue_update` (14) | quitte la file |
| 17 | `create_game_request` | `CreateGameRequest` | `create_game_response` (15) | création explicite |
| 18 | `force_matchmaking_batch` | `ForceMatchmakingBatch` | `matchmaking_queue_update` (14) | debug |
| 19 | `update_in_game_status_notification` | `UpdateInGameStatusNotification` | — | signale « en partie » |
| 20 | `profile_request` | `ProfileRequest` | `profile_response` (17) | profil |
| 21 | `save_decks_request` | `SaveDecksRequest` | `save_decks_response` (18) | sauvegarde tous les decks |
| 22 | `get_game_versions` | `GetGameVersions` | `get_game_versions_response` (19) | versions de jeu |
| 23 | `invite_player_to_party_request` | `InvitePlayerToPartyRequest` | `invite_player_to_party_response` (21) | invite |
| 24 | `cancel_invite_to_party_request` | `CancelInviteToPartyRequest` | `cancel_invite_to_party_response` (22) | annule |
| 25 | `party_invite_reply_request` | `PartyInviteReplyRequest` | `party_invite_reply_response` (25) | accepte/refuse |
| 26 | `join_matchmaking_queue_as_party` | `JoinMatchmakingQueueAsParty` | `matchmaking_queue_update` (14) | file en groupe |
| 27 | `disband_party_notification` | `DisbandPartyNotification` | `party_disbanded_notification` (26) | dissout |
| 28 | `save_deck_request` | `SaveDeckRequest` | `save_deck_response` (27) | sauvegarde un deck |
| 29 | `save_selected_deck_request` | `SaveSelectedDeckRequest` | **aucun type dédié** | deck sélectionné |
| 30 | `sent_rich_presence_join_request_notification` | `SentRichPresenceJoinRequestNotification` | — | join via Steam |
| 31 | `bi_client_telemetry_notification` | `BIClientTelemetryNotification` | — | télémétrie |
| 32 | `debug_command_notification` | `DebugCommandNotification` | — | commandes debug |
| 33 | `create_lobby_request` | `CreateLobbyRequest` | `create_lobby_response` (29) | crée un lobby |
| 34 | `update_lobby_state_request` | `UpdateLobbyStateRequest` | `update_lobby_state_response` (30) | actions lobby |
| 35 | `tutorial_part_complete_notification` | `TutorialPartCompleteNotification` | — | tutoriel |
| 36 | `reconcile_progression_request` | `ReconcileProgressionRequest` | `reconcile_progression_response` (34) | rattrapage progression |
| 37 | `save_cosmetic_loadout_request` | `SaveCosmeticLoadoutRequest` | `save_cosmetic_loadout_request` (36, type `Response`) | cosmétiques |
| 38 | `clear_last_game_conn_info_request` | `ClearLastGameConnectionInfoRequest` | `clear_last_game_conn_info_response` (37) | oublie l'ancienne partie |
| 39 | `validate_judge_login_request` | `ValidateJudgeLoginRequest` | `validate_judge_login_response` (38) | juge (AIS) |
| 40 | `judge_pay_request` | `JudgePayRequest` | `judge_pay_response` (39) | paiement juge |
| 41 | `report_pay_notification` | `ReportPayNotification` | — | rapport paiement |
| 42 | `survey1_criteria_met_notification` | `Survey1CriteriaMetNotification` | — | sondage |

**Trous normatifs** : 16, 43+ ne sont pas utilisés. Ne pas les réaffecter.

### 2.2 Serveur → client (`FrontClientConsumer`)

| # | Cas | Type | Déclencheur | Rôle |
|---:|---|---|---|---|
| 1 | `message_context` | `MessageContext` | — | corrélation |
| 2 | `error` | `Error` (enum) | — | erreur |
| 10 | `version_response` | `ClientCheckVersionResponse` | login (poussé) | version API/build |
| 11 | `filtered_environments_response` | `GetFilteredEnvironmentsResponse` | cas 11 | environnements accessibles |
| 12 | `login_response` | `LoginResponse` | cas 12 | **réponse de login** |
| 13 | `debug_info_update` | `DebugInfoUpdateNotification` | login (poussé) | instances, files |
| 14 | `matchmaking_queue_update` | `MatchmakingQueueUpdate` | cas 14/15/18/26 | état de file |
| 15 | `create_game_response` | `CreateGameResponse` | cas 17 | partie créée |
| 16 | `matchmaking_game_found_notification` | `MatchmakingGameFoundNotification` | partie trouvée | adresse de jeu |
| 17 | `profile_response` | `ProfileResponse` | cas 20 | profil |
| 18 | `save_decks_response` | `SaveDecksResponse` | cas 21 | `save_ok` |
| 19 | `get_game_versions_response` | `GetGameVersionsResponse` | cas 22 | versions |
| 20 | `save_profile_notification` | `SaveProfileNotification` | sauvegarde | `save_ok` |
| 21 | `invite_player_to_party_response` | `InvitePlayerToPartyResponse` | cas 23 | invitation envoyée |
| 22 | `cancel_invite_to_party_response` | `CancelInviteToPartyResponse` | cas 24 | annulation |
| 23 | `party_invite_update_notification` | `PartyInviteUpdateNotification` | suivi | état d'invitation |
| 24 | `party_invite_request_notification` | `PartyInviteRequestNotification` | invitation reçue | boîte de réception |
| 25 | `party_invite_reply_response` | `PartyInviteReplyResponse` | cas 25 | réponse à l'invitation |
| 26 | `party_disbanded_notification` | `PartyDisbandedNotification` | cas 27 | groupe dissous |
| 27 | `save_deck_response` | `SaveDeckResponse` | cas 28 | `save_ok` |
| 28 | `custom_game_created_notification` | `CustomGameCreatedNotification` | lobby | partie custom |
| 29 | `create_lobby_response` | `CreateLobbyResponse` | cas 33 | état du lobby |
| 30 | `update_lobby_state_response` | `UpdateLobbyStateResponse` | cas 34 | accusé |
| 31 | `lobby_state_notification` | `LobbyStateNotification` | lobby | état complet |
| 32 | `lobby_closed_notification` | `LobbyClosedNotification` | lobby | fermeture |
| 33 | `service_event_notification` | `ServiceEventNotification` | événement | quêtes, rewards, flags |
| 34 | `reconcile_progression_response` | `ReconcileProgressionResponse` | cas 36 | progression |
| 35 | `free_unit_rotation_changed_notification` | `FreeUnitRotationChangedNotification` | rotation | unités gratuites |
| 36 | `save_cosmetic_loadout_request` | `SaveCosmeticLoadoutResponse` | cas 37 | **nom de champ trompeur** |
| 37 | `clear_last_game_conn_info_response` | `ClearLastGameConnectionInfoResponse` | cas 38 | vide |
| 38 | `validate_judge_login_response` | `ValidateJudgeLoginResponse` | cas 39 | juge |
| 39 | `judge_pay_response` | `JudgePayResponse` | cas 40 | paiement |
| 40 | `judge_timing_notification` | `JudgeTimingNotification` | juge | instructions |
| 41 | `disconnect_notification` | `DisconnectNotification` | serveur | déconnexion |

**Piège** : le cas 36 s'appelle `save_cosmetic_loadout_request` mais son type
est `SaveCosmeticLoadoutResponse`. C'est une erreur de nommage du proto
d'origine, pas un message de requête.

## 3. Login

### 3.1 Séquence observée

```text
client → front : steam_login_request
front  → client : login_response
front  → client : version_response
front  → client : debug_info_update
client → front : get_game_versions
front  → client : get_game_versions_response
```

`check_client_version` est du **code mort** : le client ne l'envoie jamais.
FrontEmu pousse `version_response` et `debug_info_update` juste après
`login_response` pour contourner ce trou. Un serveur qui attend
`check_client_version` avant de répondre au login bloque le client.

### 3.2 `SteamLoginRequest`

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `steam_login_request_data` | `SteamLoginRequestData` | login Steam réel |
| 2 | `dev_login_data` | `DevLoginData` | login debug (`delete_account_before_login`) |

`SteamLoginRequestData` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerHandle` | Steam ID déclaré |
| 2 | `steam_auth_ticket` | `bytes` | ticket Steam (234 octets observés) |
| 3 | `deck` | `Deck` | deck courant |
| 4 | `client_config` | `ClientConfig` | versions, build, DLL, device, locale |
| 5 | `player_name` | `string` | pseudo |
| 6 | `region` | `Region` | région demandée |
| 7 | `country` | `Country` | pays |
| 8 | `lobby_game_data_hash` | `string` | hash des données de lobby |

Le ticket et le `player_handle` sont **déclaratifs**. Un serveur sécurisé doit
valider le ticket auprès de Steam (ou d'un service externe) et ne pas faire
confiance au Steam ID envoyé. Voir
[`../07_securite_et_modele_de_confiance.md`](../07_securite_et_modele_de_confiance.md).

### 3.3 `LoginResponse`

20 champs utiles (le champ 1 n'existe pas dans le C#) :

| # | Champ | Type | Obligation pratique |
|---:|---|---|---|
| 2 | `profile_data` | `ProfileData` | **oui** : identité, decks, progression |
| 3 | `front_handle` | `ServiceHandle` | **oui** : handle du front pour les appels suivants |
| 4 | `unix_server_time_milliseconds` | `int64` | oui : horloge serveur |
| 5 | `environment_name` | `string` | oui : nom d'environnement |
| 6 | `progression_proving_grounds` | `ProgressionRuntimeState` | oui si progression |
| 7 | `stat_source_collections` | `repeated StatSourceCollection` | selon progression |
| 8 | `free_unit_rotation` | `FreeUnitRotationConfig` | oui : rotation |
| 9 | `account_created` | `bool` | oui |
| 10 | `matchmaking_region` | `Region` | oui |
| 11 | `server_flags` | `ServerFlags` | oui : capacités |
| 12 | `front_session_handle` | `PlayerSessionHandle` | **oui** : session |
| 13 | `current_season` | `SeasonRuntimeState` | oui si saison |
| 14 | `daily_quests` | `repeated QuestRuntimeState` | oui |
| 15 | `a_better_choice_experiments` | `repeated ABetterChoiceExperiment` | oui (peut être vide) |
| 16 | `cosmetic_loadout` | `CosmeticLoadout` | oui |
| 17 | `judge_login_data` | `JudgeLoginData` | si juge activé |
| 18 | `lobby_game_data` | `GameConfig` | si lobby |
| 19 | `daily_login_rewards_track` | `DailyLoginRewardTrackRuntimeState` | oui |
| 20 | `player_handle` | `PlayerHandleWithName` | oui : pseudo affiché |
| 21 | `name_restricted_region` | `bool` | oui |

**Règle des sous-messages** : les champs message non nuls doivent être
**présents**. Un `ProfileData` vide ou un `front_handle` absent casse l'écran
de menu ou les appels suivants. Les détails et le pseudo-code sont dans
[`../04_contrats_front.md`](../04_contrats_front.md) §5.

`ServerFlags` :

| # | Champ | Effet |
|---:|---|---|
| 1 | `two_vs_two_enabled` | active le 2v2 |
| 2 | `custom_games_enabled` | active les parties custom |
| 3 | `spectating_enabled` | active le spectateur |
| 4 | `eu_region_enabled` | région EU |
| 5 | `asia_region_enabled` | région Asie |
| 6 | `us_region_enabled` | région US |

## 4. Version et environnements

### 4.1 `check_client_version` (mort)

`ClientCheckVersionRequest { client_config = 1; }` →
`ClientCheckVersionResponse { front_version_response = 1; }`.

Le type existe, mais le client ne l'envoie pas. Implémentez-le quand même : un
client modifié ou une future build peut l'utiliser.

`VersionResponse` :

| # | Champ | Type |
|---:|---|---|
| 1 | `api_version_ok` | `bool` |
| 3 | `build_version_ok` | `bool` |
| 5 | `server_api_version` | `VersionConfig` |
| 6 | `server_allowed_build_versions` | `repeated VersionBuild` |

Les champs 2 et 4 n'existent pas.

### 4.2 `get_filtered_environments`

`GetFilteredEnvironmentsRequest { client_config = 1; }` →
`GetFilteredEnvironmentsResponse { accessible_environments = 1; inaccessible_environments = 2; }`.

Chaque `EnvironmentConfig` contient :

| # | Champ | Type |
|---:|---|---|
| 1 | `name` | `string` |
| 2 | `front_config` | `ServerConfig` |
| 3 | `parties` | `repeated ServerConfig` |
| 4 | `character` | `string` |
| 5 | `vip` | `bool` |

`ServerConfig` porte `name`, `address`, `port`, `service_api_version`,
`build_allow_list`, `min_build_version`, `service_handle`, `region`.

### 4.3 `get_game_versions`

`GetGameVersions {}` → `GetGameVersionsResponse { repeated VersionConfig game_versions = 1; }`.

Le client l'envoie après le login pour connaître les versions de jeu
acceptées. Un serveur peut renvoyer une liste vide ; le client ne bloque pas
si le front a déjà validé la version.

## 5. Profil, decks, progression

| Requête | Champs | Réponse | Remarque |
|---|---|---|---|
| `ProfileRequest` | aucun | `ProfileResponse { profile_data = 1; }` | le serveur identifie la session par le flux |
| `SaveDecksRequest` | `selected_deck = 1`, `decks = 2` | `SaveDecksResponse { save_ok = 1; }` | remplace tous les decks |
| `SaveDeckRequest` | `deck = 1`, `deck_index = 2` | `SaveDeckResponse { save_ok = 1; }` | un seul deck |
| `SaveSelectedDeckRequest` | `deck = 1` | **aucun type dédié** | répondre `save_profile_notification` ou rien |
| `UpdateDeck` | `deck = 1` | — | met à jour le deck de session, pas forcément le profil |
| `SaveCosmeticLoadoutRequest` | `player_handle = 1`, `cosmetic_loadout = 2` | `SaveCosmeticLoadoutResponse` (vide) | cosmétiques |
| `ReconcileProgressionRequest` | `player_handle`, `front_handle`, `region`, `bi_common_fields` | `ReconcileProgressionResponse { progression, new_rewards, feature_flags }` | rattrapage |

`ProfileData` (16 champs) est le pivot : `id`, `name`, `steam_id`, `is_alias`,
`decks`, `selected_deck`, `last_session`, `profile_locks`, `is_developer`,
`progression`, `migration_version`, `session_start`, `session_end`,
`account_data`, `last_game_info`, `cosmetic_loadout`.

`ServiceEventNotification` pousse les changements sans requête :

| # | Champ | Type |
|---:|---|---|
| 1 | `daily_quests` | `repeated QuestRuntimeState` |
| 2 | `weekly_quests` | `repeated WeeklyQuestsRuntimeState` |
| 3 | `player_progression` | `PlayerProgression` |
| 4 | `new_rewards` | `repeated GrantedNewReward` |
| 5 | `feature_flags` | `uint64` |
| 6 | `service_event_information` | `ServiceEventInformation` |

## 6. Matchmaking

### 6.1 Entrée en file

`JoinMatchmakingQueue` n'a **pas** de `player_handle` : l'identité vient de la
session du flux. Champs :

| # | Champ | Type |
|---:|---|---|
| 2 | `party_members` | `repeated MatchmakingPartyMember` |
| 3 | `time_joined_queue` | `int64` |
| 4 | `region` | `Region` |
| 5 | `game_mode` | `GameMode` |
| 6 | `game_config_parameters` | `GameConfigParameters` |

`JoinMatchmakingQueueAsParty` : `party_leader = 2`, `game_mode = 3`,
`game_config_parameters = 4`.

`LeaveMatchmakingQueue { player_handle = 1; }`.

`ForceMatchmakingBatch {}` : debug, force un batch immédiat.

### 6.2 Mises à jour

`MatchmakingQueueUpdate` :

| # | Champ | Type | Sens |
|---:|---|---|---|
| 1 | `in_queue` | `bool` | présent en file |
| 3 | `members_in_party` | `repeated MatchmakingPartyMember` | composition |
| 4 | `required_version` | `string` | version requise |
| 5 | `required_dll_profile` | `string` | profil DLL |
| 6 | `game_mode` | `GameMode` | mode |
| 7 | `game_found` | `bool` | partie trouvée |
| 9 | `time_entered_queue_unix_milliseconds` | `int64` | horodatage |
| 10 | `region` | `Region` | région |

`MatchmakingGameFoundNotification { created_game = 1; }` contient un
`GameConnectionInfo` : `address`, `port`, `game_handle`,
`spectate_target_handle`, `game_creation_time_unix_s`, `is_spectator`.

`CreateGameRequest` (côté front, champ 17) est le même type que celui du jeu :
`game_data`, `region`, `matchmaking_game`, `game_mode`,
`game_config_parameters`, `is_custom_game`, `players_queued_together`,
`dynamic_game_data`, `matchmaking_context`.

`CreateGameResponse { created_game = 1; game_mode = 2; }`.

### 6.3 Debug matchmaking

`DebugInfoUpdateNotification` :

| # | Champ | Type |
|---:|---|---|
| 1 | `instances` | `repeated GameConnectionInfo` |
| 2 | `queue_states` | `repeated MatchmakingQueueInfo` |
| 3 | `connected_client_count` | `int32` |
| 4 | `time_travel_server_time_unix_seconds` | `int64` |

`DebugMatchmakingQueueNotification` et `DebugGameInstanceListNotification`
complètent le débogage. Un serveur de production peut les laisser vides.

## 7. Party

### 7.1 Invitation

```text
A → front : invite_player_to_party_request (cible = B)
front → party : party_try_invite_request
party → front : party_try_invite_response
front → B : party_invite_request_notification
B → front : party_invite_reply_request
front → A : party_invite_update_notification (accepted/declined/canceled)
front → B : party_invite_reply_response
```

`InvitePlayerToPartyRequest` (14 champs) :

| # | Champ | Type |
|---:|---|---|
| 1 | `player_handle` | `PlayerHandle` (cible) |
| 2 | `front_handle` | `ServiceHandle` |
| 3 | `front_sender` | `PlayerHandleWithName` |
| 6 | `rich_presence_join_request` | `bool` |
| 7 | `automatic_acceptance` | `bool` |
| 8 | `region` | `Region` |
| 10 | `custom_game_data` | `GameData` |
| 11 | `sender_deck` | `Deck` |
| 12 | `game_mode` | `GameMode` |
| 13 | `game_config_parameters` | `GameConfigParameters` |
| 14 | `party_type` | `PartyType` |
| 15 | `rating` | `MatchmakingRating` |
| 17 | `experiments` | `repeated ABetterChoiceExperiment` |
| 18 | `bi_common_fields` | `BICommonFields` |

`PartyInviteRequestNotification` :

| # | Champ | Type |
|---:|---|---|
| 1 | `player_handle` | `PlayerHandleWithName` (inviteur) |
| 2 | `expiry_time_unix_milliseconds` | `int64` |
| 3 | `front_receiver` | `PlayerHandle` |
| 4 | `party_type` | `PartyType` |
| 5 | `game_mode` | `GameMode` |

`PartyInviteReplyRequest` (11 champs) : `party_leader_handle`,
`front_sender`, `accepted`, `deck`, `banner_id`, `portrait_id`, `party_type`,
`rating`, `experiments`, `game_mode`, `bi_common_fields`.

`PartyInviteUpdateNotification` (7 champs) : `player_handle`, `invite_state`,
`front_receiver`, `party_leader`, `party_type`, `external_team_rating`,
`game_mode`.

`PartyInviteState` : `Accepted = 0`, `Declined = 1`, `Canceled = 2`.

`PartyType` : `None = 0`, `Group = 1`, `Challenge1V1 = 2`, `CustomLobby = 3`,
`Debug2Vai = 4`.

### 7.2 Cycle de vie

| Message | Sens | Effet |
|---|---|---|
| `CancelInviteToPartyRequest` | client → front | annule une invitation |
| `DisbandPartyNotification` | client → front | dissout le groupe |
| `PartyDisbandedNotification` | front → client | groupe dissous |
| `PartyTryInviteRequest` | front → party | vérification d'invitation |
| `PartyTryInviteResponse` | party → front | `can_invite`, `automatic_acceptance` |
| `TerminatePreviousSessionRequest` | front → party | tue une session précédente |
| `TerminatePreviousSessionResponse` | party → front | `existing_session_kicked` |

`PartyTryInviteRequest` porte `player_handle`, `version_build`, `dll_profile`,
`rich_presence_join_request`, `rich_presence_join_sender`, `region`,
`party_type`, `game_mode`. `PartyTryInviteResponse` porte
`player_handle`, `can_invite`, `automatic_acceptance`, `rating`,
`bi_common_fields`.

## 8. Lobby

### 8.1 Création

`CreateLobbyRequest` (8 champs) :

| # | Champ | Type |
|---:|---|---|
| 1 | `host_player` | `PlayerHandleWithName` |
| 2 | `host_front_handle` | `ServiceHandle` |
| 3 | `game_mode` | `GameMode` |
| 4 | `region` | `Region` |
| 5 | `game_config_params` | `GameConfigParameters` |
| 6 | `banner_id` | `uint32` |
| 7 | `portrait_id` | `uint32` |
| 8 | `rating` | `MatchmakingRating` |

`CreateLobbyResponse { lobby_state = 1; }` contient un
`LobbyStateNotification`.

`LobbyStateNotification` :

| # | Champ | Type |
|---:|---|---|
| 1 | `lobby_state` | `LobbyState` |
| 2 | `permissions` | `LobbyPermissions` |
| 3 | `front_receiver` | `PlayerHandle` |

`LobbyState` : `lobby_status`, `host_handle`, `members`, `game_mode`, `region`,
`game_try_start_expiry_time_unix_milliseconds`.

`LobbyMember` : `player_handle`, `player_front_handle`, `is_host`, `lobby_role`,
`role_slot`, `banner_id`, `portrait_id`, `external_rating`, `league`.

`LobbyStatus` : `None = 0`, `Open = 1`, `Full = 2`, `Closed = 3`,
`GameReadyToStart = 4`, `GameStarting = 5`.

`LobbyRole` : `None = 0`, `Player = 1`, `Spectator = 2`.

### 8.2 Actions

`UpdateLobbyStateRequest` :

| # | Champ | Type |
|---:|---|---|
| 1 | `update_actions` | `repeated LobbyStateUpdateAction` |
| 2 | `player_handle` | `PlayerHandleWithName` |

`LobbyStateUpdateAction` est un `oneof` de 8 cas :

| # | Cas | Type |
|---:|---|---|
| 10 | `change_mode` | `ChangeLobbyGameMode` |
| 11 | `update_member` | `UpdateLobbyMember` |
| 12 | `promote_host` | `PromoteLobbyHost` |
| 13 | `kick_member` | `KickLobbyMember` |
| 14 | `leave_lobby` | `LeaveLobby` |
| 15 | `start_game` | `TryStartLobbyGame` |
| 16 | `ready_to_start` | `ReadyToStartLobbyGame` |
| 17 | `update_cosmetics` | `UpdateCosmetics` |

`TryStartLobbyGame` et `ReadyToStartLobbyGame` portent `deck`, `banner_id`,
`portrait_id`. `UpdateLobbyStateResponse` est vide (accusé).

### 8.3 Fin de lobby

| Message | Sens | Champs |
|---|---|---|
| `LobbyClosedNotification` | front → client | `front_receiver = 2`, `closure_type = 3` |
| `CustomGameCreatedNotification` | front → client | `created_game = 1`, `player_handle = 2` |
| `MatchmakingGameFoundNotification` | front → client | `created_game = 1` |

`LobbyCloseType` : `None = 0`, `Disbanded = 1`, `Kicked = 2`,
`GameStart = 3`.

`PermissionType` : `ChangeMode = 0`, `UpdateMember = 1`, `PromoteHost = 2`,
`KickMember = 3`, `Leave = 4`, `StartGame = 5`, `InvitePlayer = 6`.

## 9. État en jeu, événements, cosmétiques

- `UpdateInGameStatusNotification { in_game = 1; }` : le client signale qu'il
  entre ou sort d'une partie. Le front s'en sert pour le statut social et le
  matchmaking.
- `FreeUnitRotationChangedNotification { free_unit_rotation = 1; }` : pousse
  la rotation courante.
- `ServiceEventNotification` : voir §5.
- `TutorialPartCompleteNotification` : `oneof` de deux messages vides
  `Tutorial01Complete` (10) et `Tutorial02Complete` (11).
- `Survey1CriteriaMetNotification` : vide.
- `DisconnectNotification` : vide ; le serveur l'envoie pour fermer la session.

## 10. Télémétrie BI

`BIClientTelemetryNotification` (client → front) contient 9 tables
optionnelles :

| # | Champ | Table |
|---:|---|---|
| 1 | `sample_client_telemetry` | `SampleClientTelemetryEventTable` |
| 2 | `client_wallet_telemetry` | `ClientWalletEventTable` |
| 3 | `client_ftue_telemetry` | `ClientFTUEEventTable` |
| 4 | `client_wallet_balance_telemetry` | `ClientWalletBalanceTable` |
| 5 | `client_error_event_telemetry` | `ClientErrorEventTable` |
| 6 | `client_shop_error_telemetry` | `ClientShopErrorEventTable` |
| 7 | `client_option_telemetry` | `ClientOptionModifiedEventTable` |
| 9 | `client_deck_modified_telemetry` | `ClientDeckModifiedTable` |
| 10 | `client_cosmetics_modified_telemetry` | `ClientCosmeticsModifiedTable` |

Le front n'a **pas** de service BI dédié : il relaie ou stocke ces tables.
Détail des tables : [`annexes/BusinessIntelligencePb.md`](annexes/BusinessIntelligencePb.md).

## 11. Debug

`DebugCommandNotification` est un `oneof` de 27 commandes, numéros 10 à 36.
Chaque cas porte un message `DebugXxxCommand` avec un ou plusieurs champs.

| # | Cas | # | Cas |
|---:|---|---:|---|
| 10 | `clear_progression` | 24 | `force_ab_ftue_grad_conds_group` |
| 11 | `modify_stat_source` | 25 | `force_ab_battlepass_xp_multiplier` |
| 12 | `clear_feature_flags` | 26 | `add_judge_timing` |
| 13 | `set_feature_flag` | 27 | `force_next_daily_login_reward_grant` |
| 14 | `set_external_rating` | 28 | `force_server_based_disconnect` |
| 15 | `set_server_time_travel` | 29 | `force_ab_ftue_grad_conds` |
| 16 | `clear_matchmaking_rating` | 30 | `force_ab_post_grad_losing_bot_prob` |
| 17 | `set_matchmaking_rating` | 31 | `reset_fulfilled_twitch_drops` |
| 18 | `force_grant_quests` | 32 | `force_ab_pg_progression_group` |
| 19 | `force_ab_quest_group` | 33 | `force_ab_pg_bot_difficulty_group` |
| 20 | `complete_all_quests` | 34 | `fake_social_link_rewards` |
| 21 | `force_ab_losing_bot_pg_prob` | 35 | `force_ab_show_intel_bar_at_start` |
| 22 | `force_ab_losing_bot_post_grad_group` | 36 | `clear_survey_status` |
| 23 | `force_ab_losing_bot_post_pg_group` |  |  |

Ces commandes sont **prouvées par le contrat**. Leur usage en retail n'est pas
observé : un serveur de production peut les ignorer, mais doit accepter le
message sans casser le flux.

## 12. Juge, paiement, sondages

| Message | Champs | Sens |
|---|---|---|
| `ValidateJudgeLoginRequest` | `player_handle`, `country`, `locale` | client → front |
| `ValidateJudgeLoginResponse` | `ais_country`, `is_adult`, `enabled_config`, `game_tracking_report` | front → client |
| `JudgePayRequest` | `player_handle`, `pay_amount` | client → front |
| `JudgePayResponse` | repeated `AIS_Instructions` `instructions` | front → client |
| `ReportPayNotification` | `player_handle`, `pay_amount`, `pay_order_id` | client → front |
| `JudgeTimingNotification` | `repeated AIS_Instructions instructions` | front → client |
| `Survey1CriteriaMetNotification` | — | client → front |

`JudgeLoginData` (dans `LoginResponse`) porte les instructions AIS et les
quatre mêmes champs que `ValidateJudgeLoginResponse` (`ais_country`,
`is_adult`, `enabled_config`, `game_tracking_report`).

## 13. Pièges

1. **Ne pas attendre `check_client_version`** : il n'arrive jamais.
2. **Répondre au login avec les handles** : sans `front_handle` et
   `front_session_handle`, les appels suivants n'ont pas d'identité.
3. **Le cas 36 est mal nommé** : c'est une réponse.
4. **`SaveSelectedDeckRequest` n'a pas de réponse dédiée** : ne pas bloquer.
5. **`JoinMatchmakingQueue` n'a pas de `player_handle`** : utiliser la session.
6. **Le champ `error` est un enum**, pas un message.
7. **Les trous de numérotation sont normatifs**.
8. **Les 27 commandes debug sont dans un seul `oneof`** : ne pas les traiter
   comme des champs indépendants.

## 14. Limites

- L'ordre exact des messages après le login varie ; seule la présence de
  `login_response` et `version_response` est critique.
- Les réponses aux commandes debug ne sont pas observées.
- Les règles de validation des invitations (expiration, permissions) sont
  portées par le service party, pas par le client.
