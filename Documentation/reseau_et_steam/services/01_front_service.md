# 01 — `FrontService`

**Rôle** : session principale du client hors partie. Le client y fait le
login, charge son profil, sauvegarde ses decks, entre en file, gère son
groupe et son lobby, réconcilie sa progression et reçoit les notifications.

**C'est le seul service, avec `GameService`, que le client retail ouvre
directement.** Tous les autres services backend sont appelés par le front, pas
par le client.

**Preuves** : `RGame.Generated/FrontPb/FrontServerConsumer.cs`,
`FrontClientConsumer.cs`, `Uncapped/FrontServerIntegration.cs`,
`front_emu.py` (`FrontServicer`), `04_contrats_front.md`.

---

## 1. Rôle et frontière

`FrontService` possède :

- l'ouverture de session et l'identité de session (`front_session_handle`) ;
- la version acceptée et les environnements accessibles ;
- le profil, les decks et les cosmétiques côté client ;
- la file de matchmaking vue par le client ;
- les invitations, le groupe et les lobbies ;
- la réconciliation de progression vue par le client ;
- les notifications de service, de partie trouvée, de lobby, de party et de
  déconnexion.

Il ne possède pas :

- la simulation : `GameService` ;
- le calcul de progression : `RewardService` (ou le front en monolithe) ;
- le stockage : `AccountService` / `DataService` ;
- la validation Steam : `ExternalService` ;
- l'inventaire Steam : `ExternalService`.

---

## 2. Qui ouvre le flux

Le client retail ouvre `FrontConnection` au démarrage, vers l'adresse
`address:port` de `frontconfig-client.toml` ou de `-frontoverride`. Le flux
reste ouvert pendant toute la session de menu. Il n'y a **pas** un RPC par
action : tout passe par ce flux duplex.

```text
client retail -- FrontConnection --> front
```

Le client envoie `steam_login_request` en premier (pas
`check_client_version` : ce chemin est du code mort dans ce build). Le front
doit pousser `version_response` de sa propre initiative pour que
`IsVersionAcceptable()` passe.

---

## 3. Enveloppes

### 3.1 `FrontServerConsumer` (client → serveur)

32 cas utiles, tags 10 à 42. Le champ 1 (`message_context`) existe ; le champ 2
n'existe pas : **pas de champ `error` côté client**. Le client ne signale pas
d'erreur dans cette enveloppe.

| # | Cas | Type | Réponse attendue |
|---:|---|---|---|
| 10 | `check_client_version` | `ClientCheckVersionRequest` | `version_response` (10) |
| 11 | `get_filtered_environments` | `GetFilteredEnvironmentsRequest` | `filtered_environments_response` (11) |
| 12 | `steam_login_request` | `SteamLoginRequest` | `login_response` (12) |
| 13 | `update_deck` | `UpdateDeck` | aucune réponse dédiée |
| 14 | `join_matchmaking_queue` | `JoinMatchmakingQueue` | `matchmaking_queue_update` (14) |
| 15 | `leave_matchmaking_queue` | `LeaveMatchmakingQueue` | `matchmaking_queue_update` (14) |
| 17 | `create_game_request` | `CreateGameRequest` | `create_game_response` (15) |
| 18 | `force_matchmaking_batch` | `ForceMatchmakingBatch` | aucun |
| 19 | `update_in_game_status_notification` | `UpdateInGameStatusNotification` | aucun |
| 20 | `profile_request` | `ProfileRequest` | `profile_response` (17) |
| 21 | `save_decks_request` | `SaveDecksRequest` | `save_decks_response` (18) |
| 22 | `get_game_versions` | `GetGameVersions` | `get_game_versions_response` (19) |
| 23 | `invite_player_to_party_request` | `InvitePlayerToPartyRequest` | `invite_player_to_party_response` (21) |
| 24 | `cancel_invite_to_party_request` | `CancelInviteToPartyRequest` | `cancel_invite_to_party_response` (22) |
| 25 | `party_invite_reply_request` | `PartyInviteReplyRequest` | `party_invite_reply_response` (25) |
| 26 | `join_matchmaking_queue_as_party` | `JoinMatchmakingQueueAsParty` | `matchmaking_queue_update` (14) |
| 27 | `disband_party_notification` | `DisbandPartyNotification` | `party_disbanded_notification` (26) |
| 28 | `save_deck_request` | `SaveDeckRequest` | `save_deck_response` (27) |
| 29 | `save_selected_deck_request` | `SaveSelectedDeckRequest` | aucune réponse dédiée |
| 30 | `sent_rich_presence_join_request_notification` | `SentRichPresenceJoinRequestNotification` | invitation |
| 31 | `bi_client_telemetry_notification` | `BIClientTelemetryNotification` | aucun |
| 32 | `debug_command_notification` | `DebugCommandNotification` | éventuellement `profile_response` |
| 33 | `create_lobby_request` | `CreateLobbyRequest` | `create_lobby_response` (29) |
| 34 | `update_lobby_state_request` | `UpdateLobbyStateRequest` | `update_lobby_state_response` (30) |
| 35 | `tutorial_part_complete_notification` | `TutorialPartCompleteNotification` | aucun |
| 36 | `reconcile_progression_request` | `ReconcileProgressionRequest` | `reconcile_progression_response` (34) |
| 37 | `save_cosmetic_loadout_request` | `SaveCosmeticLoadoutRequest` | `save_cosmetic_loadout_request` (36) |
| 38 | `clear_last_game_conn_info_request` | `ClearLastGameConnectionInfoRequest` | `clear_last_game_conn_info_response` (37) |
| 39 | `validate_judge_login_request` | `ValidateJudgeLoginRequest` | `validate_judge_login_response` (38) |
| 40 | `judge_pay_request` | `JudgePayRequest` | `judge_pay_response` (39) |
| 41 | `report_pay_notification` | `ReportPayNotification` | aucun |
| 42 | `survey_1_criteria_met_notification` | `Survey1CriteriaMetNotification` | aucun |

### 3.2 `FrontClientConsumer` (serveur → client)

32 cas utiles, tags 10 à 41. Champs 1 (`message_context`) et 2 (`error`, enum
`CommonPb.Error`).

| # | Cas | Type | Quand |
|---:|---|---|---|
| 10 | `version_response` | `ClientCheckVersionResponse` | au login, poussé par le serveur |
| 11 | `filtered_environments_response` | `GetFilteredEnvironmentsResponse` | après demande |
| 12 | `login_response` | `LoginResponse` | après login |
| 13 | `debug_info_update` | `DebugInfoUpdateNotification` | au login / en dev |
| 14 | `matchmaking_queue_update` | `CommonPb.MatchmakingQueueUpdate` | file |
| 15 | `create_game_response` | `GamePb.CreateGameResponse` | création custom |
| 16 | `matchmaking_game_found_notification` | `MatchmakingGameFoundNotification` | match trouvé |
| 17 | `profile_response` | `ProfileResponse` | après demande |
| 18 | `save_decks_response` | `SaveDecksResponse` | après sauvegarde |
| 19 | `get_game_versions_response` | `GetGameVersionsResponse` | après demande |
| 20 | `save_profile_notification` | `SaveProfileNotification` | mise à jour asynchrone |
| 21 | `invite_player_to_party_response` | `InvitePlayerToPartyResponse` | invitation |
| 22 | `cancel_invite_to_party_response` | `CancelInviteToPartyResponse` | annulation |
| 23 | `party_invite_update_notification` | `PartyInviteUpdateNotification` | mise à jour |
| 24 | `party_invite_request_notification` | `PartyInviteRequestNotification` | invitation reçue |
| 25 | `party_invite_reply_response` | `PartyInviteReplyResponse` | réponse à l'invitation |
| 26 | `party_disbanded_notification` | `PartyDisbandedNotification` | groupe dissous |
| 27 | `save_deck_response` | `SaveDeckResponse` | après sauvegarde |
| 28 | `custom_game_created_notification` | `CustomGameCreatedNotification` | partie custom créée |
| 29 | `create_lobby_response` | `CreateLobbyResponse` | après création |
| 30 | `update_lobby_state_response` | `UpdateLobbyStateResponse` | après mise à jour |
| 31 | `lobby_state_notification` | `LobbyStateNotification` | état du lobby |
| 32 | `lobby_closed_notification` | `LobbyClosedNotification` | lobby fermé |
| 33 | `service_event_notification` | `ServiceEventNotification` | quêtes / récompenses |
| 34 | `reconcile_progression_response` | `CommonPb.ReconcileProgressionResponse` | après demande |
| 35 | `free_unit_rotation_changed_notification` | `FreeUnitRotationChangedNotification` | rotation |
| 36 | `save_cosmetic_loadout_request` | `SaveCosmeticLoadoutResponse` | réponse (nom historique) |
| 37 | `clear_last_game_conn_info_response` | `ClearLastGameConnectionInfoResponse` | après demande |
| 38 | `validate_judge_login_response` | `CommonPb.ValidateJudgeLoginResponse` | juge |
| 39 | `judge_pay_response` | `CommonPb.JudgePayResponse` | paiement |
| 40 | `judge_timing_notification` | `CommonPb.JudgeTimingNotification` | heartbeat juge |
| 41 | `disconnect_notification` | `CommonPb.DisconnectNotification` | déconnexion serveur |

**Piège de nom** : le tag 36 sortant s'appelle `save_cosmetic_loadout_request`
dans le C# généré, alors que c'est une **réponse**. Le tag 37 entrant est
`clear_last_game_conn_info_request`, le sortant est
`clear_last_game_conn_info_response`. Toujours se fier au tag et au sens, pas
au nom seul.

---

## 4. Séquence de référence

### 4.1 Login et menu

```text
client                              front
  |-- FrontConnection ------------->|
  |-- 12 steam_login_request ------>|
  |<-- 10 version_response ---------|  (push)
  |<-- 12 login_response -----------|
  |<-- 13 debug_info_update --------|  (push, dev)
  |-- 20 profile_request ---------->|
  |<-- 17 profile_response ---------|
  |-- 22 get_game_versions -------->|
  |<-- 19 get_game_versions_response|
```

Le client peut envoyer `check_client_version` (10), mais ce n'est pas ce qu'il
fait dans ce build. Le front doit répondre aux deux chemins si on veut être
robuste.

### 4.2 Deck

```text
client                              front
  |-- 21 save_decks_request ------->|
  |<-- 18 save_decks_response ------|
  |-- 28 save_deck_request -------->|
  |<-- 27 save_deck_response -------|
  |-- 29 save_selected_deck_request->|
  |   (pas de réponse dédiée)
```

`SaveSelectedDeckRequest` n'a **pas** de réponse : ne pas attendre un tag 13.
Le front peut renvoyer `save_deck_response` (27) pour acquitter, mais le client
ne l'exige pas.

### 4.3 Matchmaking

```text
client                              front
  |-- 14 join_matchmaking_queue ---->|
  |<-- 14 matchmaking_queue_update --|  in_queue = true
  |<-- 16 matchmaking_game_found ----|  created_game
  |   puis GameConnection vers created_game.address:port
  |-- 15 leave_matchmaking_queue --->|
  |<-- 14 matchmaking_queue_update --|  in_queue = false
```

`MatchmakingQueueUpdate` doit porter `game_mode`, sinon
`ProcessMatchmakingGameFound` sort sans rien faire. C'est un piège observé
dans FrontEmu.

### 4.4 Lobby et party

```text
client                              front
  |-- 33 create_lobby_request ------>|
  |<-- 29 create_lobby_response -----|
  |-- 34 update_lobby_state_request->|
  |<-- 30 update_lobby_state_response|
  |<-- 31 lobby_state_notification --|  (broadcast)
  |-- 23 invite_player_to_party ---->|
  |<-- 21 invite_player_response ----|
  |<-- 24 party_invite_request ------|  (pour l'invité)
```

### 4.5 Progression

```text
client                              front
  |-- 36 reconcile_progression ----->|
  |<-- 34 reconcile_progression_resp-|
  |<-- 33 service_event_notification-|  (push)
```

---

## 5. Contrat des messages principaux

### 5.1 `SteamLoginRequest`

Champs : `steam_login_request_data` (1), `dev_login_data` (2).

`SteamLoginRequestData` :

| # | Champ | Type | Obligatoire |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerHandle` | oui (`steam_id`) |
| 2 | `steam_auth_ticket` | `bytes` | recommandé ; vide en debug |
| 3 | `deck` | `Deck` | non |
| 4 | `client_config` | `ClientConfig` | oui en pratique |
| 5 | `player_name` | `string` | oui |
| 6 | `region` | `Region` | recommandé |
| 7 | `country` | `Country` | non |
| 8 | `lobby_game_data_hash` | `string` | non |

Le front doit :

1. valider le ticket via `ExternalService.SteamAuthenticationRequest` (10) si
   le ticket est présent ;
2. créer ou charger la session via `AccountService.StartSessionRequest` (10) ;
3. construire `LoginResponse` avec `profile_data`, `front_handle`,
   `unix_server_time_milliseconds`, `front_session_handle`,
   `player_handle`, et les blocs de progression / quêtes / saison ;
4. pousser `version_response` ;
5. éventuellement pousser `debug_info_update`.

**Règle des sous-messages non nuls** : le client déréférence certains
sous-messages de `LoginResponse` sans tester `HasField`. Remplir au minimum
`profile_data`, `front_handle`, `front_session_handle`, `player_handle`,
`progression_proving_grounds`, `current_season`, `daily_login_rewards_track`.
Voir `04_contrats_front.md` §5.2.

### 5.2 `ProfileRequest` / `ProfileResponse`

`ProfileRequest` est vide. `ProfileResponse` porte `profile_data` (1), un
`CommonPb.ProfileData` complet : identité, decks, deck sélectionné, verrous,
progression, `account_data` (feature flags, historique, notes, difficulté IA,
sondages), cosmétiques.

Le front peut répondre depuis son cache ou déléguer à `AccountService`
(`ProfileRequest` 11) / `DataService` (`ProfileRequest` 12).

### 5.3 `SaveDecksRequest` / `SaveDeckRequest`

`SaveDecksRequest` : `selected_deck` (1), repeated `decks` (2),
`player_handle` (3), `bi_common_fields` (4).
`SaveDeckRequest` : `deck` (1), `deck_index` (2), `player_handle` (3),
`bi_common_fields` (4).

Réponse : `save_ok` (1, bool). Un `false` doit être traité comme un échec
métier, pas comme un succès silencieux.

### 5.4 `JoinMatchmakingQueue`

Champs : repeated `party_members` (2), `time_joined_queue` (3), `region` (4),
`game_mode` (5), `game_config_parameters` (6). Pas de `player_handle` : le
front identifie le joueur par la session du flux.

`MatchmakingPartyMember` : `player_handle` (1), `deck` (2), `front_handle`
(3), `rating` (4), `feature_flags` (5), `experiments` (7),
`ai_difficulty_level` (8), `bi_common_fields` (9).

Réponse : `CommonPb.MatchmakingQueueUpdate` avec `in_queue`, `game_mode`,
`region`, `time_entered_queue_unix_milliseconds`, puis
`MatchmakingGameFoundNotification` avec `created_game`
(`CommonPb.GameConnectionInfo`).

### 5.5 `CreateLobbyRequest` / `UpdateLobbyStateRequest`

`CreateLobbyRequest` : `host_player` (1), `host_front_handle` (2),
`game_mode` (3), `region` (4), `game_config_params` (5), `banner_id` (6),
`portrait_id` (7), `rating` (8).
`CreateLobbyResponse` : `lobby_state` (1, `LobbyStateNotification`).

`UpdateLobbyStateRequest` : repeated `update_actions` (1),
`player_handle` (2). Les actions sont un `oneof` qui commence à 10 :
`change_mode` (10), `update_member` (11), `promote_host` (12),
`kick_member` (13), `leave_lobby` (14), `start_game` (15),
`ready_to_start` (16), `update_cosmetics` (17).

Réponse : `current_state` (1, `LobbyStateNotification`).

### 5.6 `ReconcileProgressionRequest`

Même type que côté Reward : `player_handle` (1), `front_handle` (2),
`region` (3), `bi_common_fields` (4). Réponse :
`CommonPb.ReconcileProgressionResponse` (`player_progression`, `new_rewards`,
`feature_flags`). Toujours remplir `player_progression`.

### 5.7 `ServiceEventNotification`

Six champs, identiques à `RewardPb.ServiceEventResponse` :

| # | Champ | Type |
|---:|---|---|
| 1 | `daily_quests` | repeated `QuestRuntimeState` |
| 2 | `weekly_quests` | repeated `WeeklyQuestsRuntimeState` |
| 3 | `player_progression` | `PlayerProgression` |
| 4 | `new_rewards` | repeated `GrantedNewReward` |
| 5 | `feature_flags` | `uint64` |
| 6 | `service_event_information` | `ServiceEventInformation` |

Le front peut pousser ce message après un `ServiceEventResponse` de Reward,
ou intégrer les mêmes champs dans `LoginResponse`.

---

## 6. Erreurs

`FrontClientConsumer.error` est une enum `CommonPb.Error` au tag 2.

| Situation | Réponse |
|---|---|
| ticket Steam invalide | `error = GeneralFailure` (ou `Backoff` si temporaire) |
| version de build refusée | `version_response.build_version_ok = false`, pas `error` |
| joueur inconnu | `error = GeneralFailure` |
| session déjà ouverte | `error = DuplicateLogin` |
| données verrouillées | `error = DataLocked` |
| maintenance | `error = UnderMaintenance` |
| service qui s'arrête | `error = ServiceDraining` |
| déconnexion volontaire | `disconnect_notification` (41), puis fermeture |

Ne pas envoyer `error != Ok` avec un `login_response` complet : le client
pourrait appliquer le profil malgré l'erreur.

---

## 7. Minimum implémentable

Le minimum pour atteindre le menu et jouer :

1. Accepter `FrontConnection`.
2. Répondre à `steam_login_request` par un `login_response` complet.
3. Pousser `version_response` avec `api_version_ok = true` et
   `build_version_ok = true`.
4. Répondre à `profile_request` par un profil avec au moins un deck.
5. Répondre à `save_decks_request` / `save_deck_request` par `save_ok = true`.
6. Répondre à `get_game_versions` avec au moins une version majeure.
7. Répondre à `join_matchmaking_queue` par un `matchmaking_queue_update`
   avec `in_queue = true`, `game_mode`, puis un
   `matchmaking_game_found_notification` avec une adresse/port joignable.
8. Répondre à `reconcile_progression_request` avec une progression non vide.
9. Répondre à `create_lobby_request` / `update_lobby_state_request` si on
   utilise les lobbies.
10. Ignorer ou acquitter les notifications.

C'est exactement ce que fait FrontEmu. Le reste peut être ajouté sans bloquer
le client.

---

## 8. Exemple de login

```text
message_context { id: 1 }
steam_login_request {
  steam_login_request_data {
    player_handle { steam_id: 76561198000000001 }
    steam_auth_ticket: "\x14\x00..."
    player_name: "Alice"
    region: REGION_EU
    client_config {
      front_api_version { major: 1 }
      game_api_version { major: 32 }
      client_build { build: "37822" }
      locale: "fr"
    }
  }
}
```

```text
message_context { id: 1 }
login_response {
  profile_data {
    id { ... }
    name: "Alice"
    steam_id: 76561198000000001
    decks { units: 101 units: 102 units: 103 }
    selected_deck { units: 101 units: 102 units: 103 }
    progression { ... }
    account_data {
      feature_flags: 0
      ratings {
        rating_1v1 { mmr: 1000 variance: 100 game_mode: MODE_1V1 }
      }
    }
  }
  front_handle { handle: "front-1" }
  unix_server_time_milliseconds: 1730000000000
  front_session_handle { session_id: "session-1" }
  player_handle {
    player_handle { steam_id: 76561198000000001 }
    player_name: "Alice"
  }
  progression_proving_grounds { ... }
  current_season { ... }
  daily_login_rewards_track { ... }
}
```

---

## 9. Preuves et limites

**Prouvé** : les 32 + 32 cas, les tags, les types, `MessageContext` hors
`oneof`, `error` enum.

**Observé** : l'ordre login → version → profil → decks → file → partie ;
le fait que `check_client_version` n'est pas envoyé ; la nécessité de remplir
`game_mode` dans `MatchmakingQueueUpdate` ; le traitement local de
`end_of_game_request` et `reconcile_progression_request`.

**Limite (externe)** : le routage exact vers Account/Data/Party/Matchmaking/Reward
n'est pas observable — le backend retail n'est pas livré (voir
[`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md) §2).

**Limite** : le client tolère certains champs absents, mais pas tous. Les
sous-messages de `LoginResponse` et `ProfileData` sont les plus sensibles :
voir `04_contrats_front.md` §5.2 et §10.
