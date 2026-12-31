# 05 — Services serveur, backend et télémétrie BI

**Rôle** : documenter les neuf services qui ne sont pas ouverts par le client
retail, leurs enveloppes et leurs messages, puis la télémétrie BI. Un serveur
minimal peut ignorer ces flux ; un serveur complet qui remplace le backend
d'origine doit les implémenter ou les simuler.

**Preuves** : `RGame.Generated/AccountPb`, `DataPb`, `PartyPb`,
`MatchmakingPb`, `RewardPb`, `ExternalPb`, `GameManagerPb`, `DiscoveryPb`,
`BusinessIntelligencePb`, les descripteurs `*.recovered.proto` et
`01_modele_des_echanges.md`.

**Contrats opérationnels** : pour savoir qui ouvre chaque flux, dans quel
ordre envoyer les messages, quels champs remplir et quelle réponse produire,
voir [`../services/README.md`](../services/README.md) et ses onze fiches. La
fiche [`../services/11_reward_service.md`](../services/11_reward_service.md)
détaille le calcul de fin de partie et la conversion vers
`CommonPb.EndOfGameResponse`.

**Annexes** : [`AccountPb.md`](annexes/AccountPb.md),
[`DataPb.md`](annexes/DataPb.md), [`PartyPb.md`](annexes/PartyPb.md),
[`MatchmakingPb.md`](annexes/MatchmakingPb.md),
[`RewardPb.md`](annexes/RewardPb.md),
[`ExternalPb.md`](annexes/ExternalPb.md),
[`GameManagerPb.md`](annexes/GameManagerPb.md),
[`DiscoveryPb.md`](annexes/DiscoveryPb.md),
[`BusinessIntelligencePb.md`](annexes/BusinessIntelligencePb.md).

---

## 1. Vue d'ensemble

| Service | RPC | Entrant | Sortant | Cas utiles | Rôle |
|---|---|---|---:|---:|---|
| `AccountService` | `AccountConnection` | `AccountServerConsumer` | `AccountClientConsumer` | 24 / 21 | compte, session, decks, ratings, progression |
| `DataService` | `DataConnection` | `DataServerConsumer` | `DataClientConsumer` | 28 / 23 | persistance, profils Steam, social |
| `PartyService` | `PartyConnection` | `PartyServerConsumer` | `PartyClientConsumer` | 16 / 21 | invitations, lobby, inventaire |
| `MatchmakingService` | `MatchmakingConnection` | `MatchmakingServerConsumer` | `MatchmakingClientConsumer` | 7 / 8 | file, deck courant, création |
| `RewardService` | `RewardConnection` | `RewardServerConsumer` | `RewardClientConsumer` | 3 / 3 | événements de service, fin de partie |
| `ExternalService` | `ExternalConnection` | `ExternalServerConsumer` | `ExternalClientConsumer` | 14 / 13 | Steam, A/B, juge, social, sondages |
| `GameManagerService` | `GameManagerConnection` | `GameManagerServerConsumer` | `GameManagerClientConsumer` | 3 / 4 | création et liste de parties |
| `GameManagerInternalGameService` | `GameManagerInternalGameConnection` | `GameManagerInternalGameServerConsumer` | `GameManagerInternalGameClientConsumer` | 5 / 5 | cycle de vie d'une instance de jeu |
| `DiscoveryService` | `DiscoveryConnection` | `DiscoveryServerConsumer` | `DiscoveryClientConsumer` | 1 / 1 | liste des environnements |

Tous les flux sont duplex, sans deadline, avec `MessageContext` au champ 1 et
`Error` au champ 2 quand l'enveloppe peut signaler une erreur. `Discovery` est
l'exception : charge utile au **champ 4**, pas au bloc 10+.

Le client retail n'ouvre que `FrontConnection` et `GameConnection`. Les autres
flux sont **internes au backend** : c'est le front qui les ouvre. La topologie
est une **limite externe** déduite des enveloppes et de `FrontServerIntegration` ; elle n'a pas été
capturée en fonctionnement réel (backend non livré).

## 2. `AccountService`

### 2.1 Enveloppes

`AccountServerConsumer` a 27 champs : `message_context` (1), `error` (2),
`experiments` (3), puis 24 cas de 10 à 34.

`AccountClientConsumer` a 23 champs : `message_context` (1), `error` (2), puis
21 cas de 10 à 31.

| Entrant | Sortant | Notes |
|---|---|---|
| 10 `StartSessionRequest` | 10 `StartSessionResponse` | ouverture de session |
| 11 `ProfileRequest` | 11 `ProfileResponse` | profil complet |
| 12 `SaveDecksRequest` | 12 `SaveDecksResponse` | tous les decks |
| 14 `SaveDeckRequest` | 14 `SaveDeckResponse` | un deck par index |
| 15 `SaveSelectedDeckRequest` | — | **pas de réponse dédiée** (tag 13 absent) |
| 16 `GetPlayerRatingRequest` | 15 `GetPlayerRatingResponse` | décalage de tag |
| 17 `SaveRatingRequest` | 16 `SaveRatingResponse` | |
| 18 `GetProgressionRequest` | 17 `GetProgressionResponse` | |
| 19 `SaveProgressionRequest` | 18 `SaveProgressionResponse` | |
| 20 `SteamIdBlockRequest` | 19 `SteamIdBlockResponse` | allocation de SteamID |
| 21 `GetLastSessionRequest` | 20 `GetLastSessionResponse` | dernier front |
| 22 `EndSessionNotification` | — | fermeture |
| 23 `GetAccountFeatureFlagsRequest` | 21 `GetAccountFeatureFlagsResponse` | |
| 24 `SaveAccountFeatureFlagsRequest` | 22 `SaveAccountFeatureFlagsResponse` | |
| 25 `GetEndOfGameRateMatchDependenciesRequest` | 23 `…Response` | |
| 26 `UpdateLastGameConnInfoRequest` | 24 `…Response` | |
| 27 `SaveCosmeticLoadoutRequest` | 25 `SaveCosmeticLoadoutResponse` | |
| 28 `ClearLastGameConnInfoRequest` | 26 `…Response` | |
| 29 `LockProgressionRequest` | 27 `LockProgressionResponse` | |
| 30 `UnlockProgressionNotification` | — | |
| 31 `GetEndOfGameProgressionDependenciesRequest` | 28 `…Response` | |
| 32 `GetSocialLinkRewardsRequest` | 29 `GetSocialLinkRewardsResponse` | |
| 33 `DebugCommandRequest` | 30 `DebugCommandResponse` | |
| 34 `SaveAccountSurveysCompletedRequest` | 31 `…Response` | |

`LockProgressionRequest`, `UnlockProgressionNotification` et
`SaveCosmeticLoadoutRequest` sont dans `CommonPb`. `SaveSelectedDeckRequest`
existe en trois variantes : `AccountPb` (deck, joueur, champs BI),
`DataPb` (deck, joueur) et `FrontPb` (deck seul). Ce ne sont pas les mêmes
messages.

### 2.2 `StartSession`

`StartSessionRequest` :

| # | Champ | Type |
|---:|---|---|
| 1 | `player_handle` | `PlayerHandleWithName` |
| 2 | `region` | `Region` |
| 3 | `country` | `Country` |
| 4 | `build` | `VersionBuild` |
| 5 | `service_handle` | `ServiceHandle` |
| 6 | `dev_login_data` | `DevLoginData` |
| 7 | `bi_common_fields` | `BICommonFields` |

`StartSessionResponse` : `login_successful` (1), `profile_data` (2),
`account_created` (3). C'est la réponse **autoritaire** : elle contient le
profil complet, pas seulement un booléen.

`DevLoginData` ne porte qu'un champ, `delete_account_before_login` (1). C'est
le seul levier de suppression de compte côté client.

### 2.3 Decks et ratings

`SaveDecksRequest` : `selected_deck` (1), repeated `decks` (2),
`player_handle` (3), `bi_common_fields` (4).
`SaveDeckRequest` : `deck` (1), `deck_index` (2), `player_handle` (3),
`bi_common_fields` (4).

`SaveDecksResponse` : `save_successful` (1). Un `false` doit être traité
comme une erreur métier, pas comme un succès silencieux.

`GetPlayerRatingRequest` : `player_handle` (1), `game_mode` (2).
`GetPlayerRatingResponse` : `player_handle` (1), `rating` (2),
`feature_flags` (3), `ai_difficulty_level` (4).

`SaveRatingRequest` : `player_handle` (1), `rating` (2),
`ai_difficulty_level` (3). `SaveRatingResponse` est vide : le succès est
implicite.

Même schéma pour la progression : `GetProgressionResponse` renvoie
`progression`, `SaveProgressionRequest` accepte `progression` **et**
`recent_game_history`. Une sauvegarde de progression peut donc écrire
l'historique des parties en même temps.

### 2.4 Verrous et cycle de session

`LockProgressionRequest` et `UnlockProgressionNotification` protègent la
progression pendant une fin de partie. `ProfileLocks` (dans `ProfileData`)
expose `login_lock_ms` et `progression_lock_ms`.

`EndSessionNotification` ne porte que `player_handle`. Un backend doit
supprimer la session et libérer les verrous à sa réception.

`SteamIdBlockRequest` : `app_id` (1, string) et `block_size` (2, uint64).
`SteamIdBlockResponse` renvoie un bloc de SteamID ; c'est un mécanisme
d'allocation pour les comptes sans Steam réel. Ne pas confondre avec
`SteamIdBlock` côté profil.

### 2.5 Debug

`DebugCommandRequest` est un `oneof` qui commence à **10** :

| # | Cas | Type |
|---:|---|---|
| 10 | `reset_fulfilled_twitch_drops` | `DebugResetFulfilledTwitchDropsCommand` |

`DebugCommandResponse` est vide. Un serveur de production doit refuser ce
message ou le journaliser, jamais l'exécuter sans contrôle.

## 3. `DataService`

### 3.1 Enveloppes

`DataServerConsumer` : 31 champs, 28 cas de 10 à 38.
`DataClientConsumer` : 25 champs, 23 cas de 10 à 34.

Le service de données est le **magasin** : le front lui délègue la
persistance. Ses messages recouvrent ceux du compte, avec quelques ajouts :

| Entrant | Sortant | Rôle |
|---|---|---|
| 10 `CheckDataRequest` | 10 `CheckDataResponse` | vérification de version du magasin |
| 11 `ProfileFromSteamRequest` | 11 `ProfileResponse` | profil par SteamID |
| 12 `ProfileRequest` | 11 `ProfileResponse` | profil par handle |
| 13 `GetLastSessionRequest` | 12 `GetLastSessionResponse` | |
| 14 `SaveDecksRequest` | 13 `SaveDecksResponse` | |
| 16 `SaveDeckRequest` | 15 `SaveDeckResponse` | |
| 17 `SaveSelectedDeckRequest` | — | pas de réponse |
| 18–21 | 16–19 | ratings et progression |
| 22 `SteamIdBlockRequest` | 20 `SteamIdBlockResponse` | |
| 23 `StartSessionRequest` | 22 `StartSessionResponse` | |
| 24 `EndSessionNotification` | — | |
| 25–30 | 23–28 | flags, dépendances, cosmétiques |
| 31 `SteamWipeAccountResponse` | 29 `SteamWipeAccountRequest` | **direction inversée** |
| 32 `LockProgressionRequest` | 30 `LockProgressionResponse` | |
| 33 `UnlockProgressionNotification` | — | |
| 34 `GetEndOfGameProgressionDependenciesRequest` | 31 `…Response` | |
| 35 `UnlockSocialAccountLinkNotification` | — | |
| 36 `GetAccountSocialLinkDataRequest` | 32 `…Response` | |
| 37 `UpdateAccountSocialLinkDataRequest` | 33 `…Response` | |
| 38 `SaveAccountSurveysCompletedRequest` | 34 `…Response` | |

Deux particularités :

- `SteamWipeAccountRequest` / `Response` sont des types `ExternalPb`
  (réexportés) et apparaissent dans le sens inverse de l'habitude : le
  **serveur de données envoie** `SteamWipeAccountResponse` et le **client
  reçoit** `SteamWipeAccountRequest`. C'est un flux de commande, pas une
  requête/réponse classique.
- Les tags 14 et 21 sont absents côté client, 15 côté serveur. Ils
  correspondent à `SaveSelectedDeckResponse` (non défini) et à des champs
  retirés.

### 3.2 `LoginError`

`DataPb.LoginError` est une énumération propre au magasin :

| Nombre | Valeur |
|---:|---|
| 0 | `ErrorOk` |
| 1 | `ErrorGeneral` |
| 2 | `ErrorBackoff` |
| 3 | `ErrorNotFound` |
| 4 | `ErrorCreationFailure` |

`StartSessionResponse` porte ce `LoginError` (champ 2), pas le `CommonPb.Error`
de l'enveloppe. Les deux peuvent coexister : l'enveloppe dit « le message est
traité », le champ dit « le login a échoué ».

### 3.3 `CheckData`

`CheckDataRequest` : `data_config` (1).
`DataConfig` : `name` (1), `address` (2), `port` (3), `data_api_version` (4).
`CheckDataResponse` : `data_version_response` (1), un `VersionResponse`.

`VersionResponse` : `api_version_ok` (1), `build_version_ok` (3),
`server_api_version` (5), repeated `server_allowed_build_versions` (6). Les
tags 2 et 4 n'existent pas.

### 3.4 Social

`GetAccountSocialLinkDataResponse` : `player_social_links` (1).
`PlayerSocialLinks` : repeated `account_social_links` (1).
`AccountSocialLinkData` : `social_link_type` (1, `SocialLinkTypeFlag`),
`linked_account_id` (2), `access_token` (3), `refresh_token` (4).

Les jetons sont en clair dans le message. Un serveur de test ne doit pas les
journaliser ; un serveur réel doit les chiffrer au repos.

## 4. `PartyService`

### 4.1 Enveloppes

`PartyServerConsumer` : 18 champs, 16 cas de 10 à 25 ; il fait partie des
enveloppes « serveur » qui portent un champ `error` (2), avec `Account`,
`Data`, `Matchmaking` et `GameManagerInternalGame`.
`PartyClientConsumer` : 23 champs, 21 cas de 10 à 30.

| Entrant | Sortant | Rôle |
|---|---|---|
| 10 `InvitePlayerToPartyRequest` | 10 `InvitePlayerToPartyResponse` | invitation |
| 11 `CancelInviteToPartyRequest` | 11 `CancelInviteToPartyResponse` | annulation |
| 12 `PartyInviteReplyRequest` | 14 `PartyInviteReplyResponse` | réponse |
| 13 `JoinMatchmakingQueueAsParty` | 17 `MatchmakingQueueUpdate` | file en groupe |
| 14 `DisbandPartyNotification` | 15 `PartyDisbandedNotification` | dissolution |
| 15 `PartyTryInviteResponse` | 16 `PartyTryInviteRequest` | **validation croisée** |
| 16 `ConnectedHandshakeNotification` | 18 `ConnectedHandshakeNotification` | handshake |
| 17 `TerminatePreviousSessionRequest` | 19 `TerminatePreviousSessionRequest` | **commande** |
| 18 `TerminatePreviousSessionResponse` | 20 `TerminatePreviousSessionResponse` | |
| 19 `CreateLobbyRequest` | 22 `CreateLobbyResponse` | lobby |
| 20 `UpdateLobbyStateRequest` | 23 `UpdateLobbyStateResponse` | |
| 21 `DebugCommandNotification` | 26 `DebugCommandNotification` | debug |
| 22 `ProbeConnectionNotification` | 27 `ProbeConnectionNotification` | ping |
| 23 `InventoryCheckRequest` | 28 `InventoryCheckRequest` | **requête mirrored** |
| 24 `InventoryCheckResponse` | 29 `InventoryCheckResponse` | |
| 25 `PlayerShouldCheckForNewQuestsNotification` | 30 `PlayerShouldCheckForNewQuestsNotification` | |
| — | 12 `PartyInviteUpdateNotification` | mise à jour d'invitation |
| — | 13 `PartyInviteRequestNotification` | demande d'invitation |
| — | 21 `CustomGameCreatedNotification` | partie custom |
| — | 24 `LobbyStateNotification` | état du lobby |
| — | 25 `LobbyClosedNotification` | fermeture du lobby |

`PartyTryInvite` et `InventoryCheck` sont des couples **bidirectionnels** : le
front demande une validation au service party (entrant 15/23), le service
party peut aussi demander au front (sortant 16/28), et la réponse repart dans
l'autre sens. Ce n'est pas une erreur de nommage : c'est un aller-retour de
validation entre deux backends.

### 4.2 Invitations

`InvitePlayerToPartyRequest` (tags 1–3, 6–8, 10–15, 17–18) :

| # | Champ | Type |
|---:|---|---|
| 1 | `player_handle` | `PlayerHandle` |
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
| 17 | `experiments` | repeated `ABetterChoiceExperiment` |
| 18 | `bi_common_fields` | `BICommonFields` |

Les tags 4, 5, 9 et 16 n'existent pas. `custom_game_data` au tag 10 est un
`GameData` complet : une invitation à une partie custom peut donc transporter
toute la configuration de la partie.

`InvitePlayerToPartyResponse` : `player_handle` (1),
`expiry_time_unix_milliseconds` (2), `automated_acceptance` (3),
`party_type` (4). Attention au libellé : `automated_acceptance` (réponse) et
`automatic_acceptance` (requête) ne s'écrivent pas pareil.

`PartyInviteReplyRequest` : `party_leader_handle` (1), `front_sender` (2),
`accepted` (3), `deck` (4), `banner_id` (5), `portrait_id` (6),
`party_type` (7), `rating` (8), `experiments` (10), `game_mode` (11),
`bi_common_fields` (12). Le tag 9 n'existe pas.

`PartyInviteReplyResponse` : `in_party` (1), repeated `members` (2),
`inviter` (3), `party_type` (4), `external_team_rating` (5).

### 4.3 Lobby

`CreateLobbyRequest` (dans `FrontPb`) : `host_player` (1),
`host_front_handle` (2), `game_mode` (3), `region` (4),
`game_config_params` (5), `banner_id` (6), `portrait_id` (7), `rating` (8).

`LobbyStateUpdateAction` est un `oneof` qui commence à **10** :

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

`LobbyState` : `lobby_status` (1), `host_handle` (2), repeated `members` (3),
`game_mode` (4), `region` (5),
`game_try_start_expiry_time_unix_milliseconds` (6).

`LobbyMember` : `player_handle` (1), `player_front_handle` (2), `is_host` (3),
`lobby_role` (4), `role_slot` (5), `banner_id` (6), `portrait_id` (7),
`external_rating` (8), `league` (9).

`LobbyPermissions` : repeated `permissions` (1), `host_permissions` (2).
`RolePermissions` : `role` (1), repeated `allowed_actions` (2).

### 4.4 Inventaire

`InventoryCheckRequest` : `player_handle` (1), `service_handle` (2),
repeated `requirements` (3).
`InventoryRequirement` : `def_id` (1, `uint64`), `quantity` (2, `uint64`).
`InventoryCheckResponse` : `passed_inventory_requirements` (1).

C'est le contrôle utilisé avant de lancer une partie custom ou un lobby :
le service party vérifie que chaque joueur possède les unités/cosmétiques
requis.

## 5. `MatchmakingService`

### 5.1 Enveloppes

`MatchmakingServerConsumer` : 10 champs, 7 cas de 10 à 16.
`MatchmakingClientConsumer` : 10 champs, 8 cas de 10 à 17.

| Entrant | Sortant | Rôle |
|---|---|---|
| 10 `JoinMatchmakingQueue` | 10 `MatchmakingUpdate` | entrée en file |
| 11 `LeaveMatchmakingQueue` | 14 `MatchmakingUpdateNotification` | sortie |
| 12 `ForceMatchmakingBatch` | 11 `DebugMatchmakingQueueUpdatesNotification` | debug |
| 13 `CurrentDeckResponse` | 13 `CurrentDeckRequest` | **direction inversée** |
| 14 `ConnectedHandshakeNotification` | 15 `ConnectedHandshakeNotification` | handshake |
| 15 `CreateGameRequest` | 16 `CreateGameResponse` | création |
| 16 `ProbeConnectionNotification` | 17 `ProbeConnectionNotification` | ping |
| — | 12 `CreateGameNotification` | partie créée |

`CurrentDeck` est un couple inversé : le matchmaking **demande** le deck au
front (sortant 13), le front **répond** (entrant 13). Le tag 11 sortant est un
message de debug (`DebugMatchmakingQueueUpdatesNotification`) ; le tag 12 est
`CreateGameNotification`, pas une réponse de `ForceMatchmakingBatch`.

### 5.2 Messages de file

`JoinMatchmakingQueue` (GamePb) n'a **pas** de `player_handle` : l'identité
vient du flux. Champs : `party_members` (2), `time_joined_queue` (3),
`region` (4), `game_mode` (5), `game_config_parameters` (6).

`MatchmakingQueueUpdate` : `in_queue` (1), repeated `members_in_party` (3),
`required_version` (4), `required_dll_profile` (5), `game_mode` (6),
`game_found` (7), `time_entered_queue_unix_milliseconds` (9), `region` (10).
Les tags 2 et 8 n'existent pas.

`MatchmakingPartyMember` : `player_handle` (1), `deck` (2), `front_handle` (3),
`rating` (4), `feature_flags` (5), `experiments` (7), `ai_difficulty_level` (8),
`bi_common_fields` (9). Le tag 6 n'existe pas.

`MatchmakingQueueUpdateNotification` : `queue_update` (1), `player_handle` (2).
`MatchmakingGameFoundNotification` : `created_game` (1).

`ForceMatchmakingBatch` est vide. En debug, il force un lot ; en production,
il doit être refusé.

## 6. `RewardService`

### 6.1 Enveloppes

`RewardServerConsumer` : 5 champs, 3 cas (10–12), avec `experiments` (2) mais
**sans `error`**. `RewardClientConsumer` : 5 champs, 3 cas, avec `error` (2).

| Entrant | Sortant | Rôle |
|---|---|---|
| 10 `EndOfGameRequest` | 10 `EndOfGameResponse` | règlement de partie |
| 11 `ReconcileProgressionRequest` | 11 `ReconcileProgressionResponse` | réconciliation |
| 12 `ServiceEventRequest` | 12 `ServiceEventResponse` | événement périodique |

### 6.2 `ServiceEvent`

`ServiceEventRequest` : `player_handle` (1), `front_handle` (2), `region` (3),
`time_travel_server_time_unix_seconds` (4),
`force_daily_grant_quests_count` (5),
`time_request_was_initiated_unix_microseconds` (6),
`force_daily_login_reward_grant` (7), `bi_common_fields` (8).

Les champs 4, 5 et 7 sont des **outils de debug** : voyage dans le temps,
grant forcé de quêtes, grant forcé de connexion quotidienne. Un serveur réel
doit les ignorer ou les refuser.

`ServiceEventResponse` : repeated `daily_quests` (1), repeated `weekly_quests`
(2), `player_progression` (3), repeated `new_rewards` (4), `feature_flags` (5),
`service_event_information` (6).

`ServiceEventInformation` : `next_daily_login_reward_unix_time_seconds` (1),
`next_daily_quests_unix_time_seconds` (2),
`next_seasonal_quests_unix_time_seconds` (3), `survey_config` (4).

### 6.3 Fin de partie côté récompenses

`RewardPb.EndOfGameResponse` est **différent** de
`CommonPb.EndOfGameResponse` :

| # | Champ | Type |
|---:|---|---|
| 1 | `progression_data` | repeated `PlayerProgressionData` |
| 2 | `player_ratings` | repeated `MatchmakingRating` |
| 3 | `game_mode` | `GameMode` |
| 4 | `winning_alliance_id` | `uint32` |

`PlayerProgressionData` : `player_handle` (1), `player_progression` (2),
repeated `new_rewards` (3), `feature_flags` (4),
`player_specific_error` (5).

Le front agrège ces `PlayerProgressionData` pour construire le
`CommonPb.EndOfGameResponse` envoyé au client. Un serveur qui fusionne les
deux services doit faire cette conversion.

`ReconcileProgressionResponse` : `player_progression` (1), repeated
`new_rewards` (2), `feature_flags` (3). C'est la version « joueur unique » de
la réconciliation.

## 7. `ExternalService`

### 7.1 Enveloppes

`ExternalServerConsumer` : 15 champs, 14 cas de 10 à 23, **sans `error`**.
`ExternalClientConsumer` : 15 champs, 13 cas de 10 à 22, avec `error` (2).

| Entrant | Sortant | Rôle |
|---|---|---|
| 10 `SteamAuthenticationRequest` | 10 `SteamAuthenticationResponse` | authentification Steam |
| 11 `SteamAddItemsRequest` | 11 `SteamAddItemsResponse` | crédit d'objets |
| 12 `SteamGetUserInfoRequest` | 12 `SteamGetUserInfoResponse` | pays |
| 13 `SteamGetInventoryRequest` | 13 `SteamGetInventoryResponse` | inventaire |
| 14 `SteamWipeAccountRequest` | 14 `SteamWipeAccountResponse` | suppression |
| 15 `ABetterChoiceGetUserExperimentsRequest` | 15 `…Response` | expériences |
| 16 `ValidateJudgeLoginRequest` | 16 `ValidateJudgeLoginResponse` | juge |
| 17 `JudgeTimingRequest` | 17 `JudgeTimingResponse` | juge |
| 18 `JudgePayRequest` | 18 `JudgePayResponse` | juge |
| 19 `ReportPayNotification` | — | paiement |
| 20 `GetSocialLinkRewardsRequest` | 19 `GetSocialLinkRewardsResponse` | social |
| 21 `MarkSocialLinkDropsHandledRequest` | 20 `…Response` | social |
| 22 `DebugCommandRequest` | 21 `DebugCommandResponse` | debug |
| 23 `MURGetSurveyStatusRequest` | 22 `MURGetSurveyStatusResponse` | sondage |

### 7.2 Authentification Steam

`SteamAuthenticationRequest` : `steam_login_request_data` (1),
`require_judge_login` (2).

`SteamLoginRequestData` (8 champs) :

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerHandle` | SteamID |
| 2 | `steam_auth_ticket` | `bytes` | ticket binaire |
| 3 | `deck` | `Deck` | deck au login |
| 4 | `client_config` | `ClientConfig` | versions, locale |
| 5 | `player_name` | `string` | pseudo |
| 6 | `region` | `Region` | |
| 7 | `country` | `Country` | |
| 8 | `lobby_game_data_hash` | `string` | hash de map custom |

`SteamLoginResponseData` a un trou au tag 1 :

| # | Champ | Type |
|---:|---|---|
| 2 | `http_response_code` | `uint32` |
| 3 | `judge_login_data` | `JudgeLoginData` |

Le ticket Steam observé fait **234 octets** pour un vrai compte ; les
captures de debug utilisent `76561198000000000` sans ticket. Un serveur réel
doit valider le ticket auprès de Steam et refuser un ticket absent sur un
compte non alias.

### 7.3 Objets et inventaire

`SteamAddItemsRequest` : `player_handle` (1), `entitlements` (2,
`RewardItemEntitlementList`), `steam_request_id` (3). Le `steam_request_id`
rend le crédit idempotent : deux appels avec le même ID ne doivent pas
créditer deux fois.

`SteamGetInventoryResponse` : repeated `items` (1).
`SteamItem` : `item_id` (1), `original_item_id` (2), `item_def_id` (3),
`quantity` (4), `acquired` (5), `state_changed_timestamp` (6), tous `uint64`.

### 7.4 Juge et sondages

`JudgeLoginData` : repeated `instructions` (1), `ais_country` (2, string),
`is_adult` (3), `game_tracking_report` (4), `enabled_config` (5).

`ValidateJudgeLoginResponse` : `ais_country` (1), `is_adult` (2),
`enabled_config` (3), `game_tracking_report` (4). Les quatre champs sont
identiques à `JudgeLoginData`, sans les instructions.

`JudgeTimingRequest` : `player_handle` (1), `duration_seconds` (2),
`fact_type` (3, `AIS_FactType`).
`JudgeTimingResponse` : repeated `instructions` (1).
`JudgePayRequest` : `player_handle` (1), `pay_amount` (2).
`JudgePayResponse` : repeated `instructions` (1), pas d'ID de paiement.
`ReportPayNotification` : `player_handle` (1), `pay_amount` (2),
`pay_order_id` (3) — c'est cette notification qui porte l'ID de commande.

`MURGetSurveyStatusRequest` : `player_handle` (1), `survey_id` (2).
`MURGetSurveyStatusResponse` : `survey_complete` (1), `unix_time_seconds` (2).

### 7.5 Social

`GetSocialLinkRewardsRequest` : `player_handle` (1), repeated
`account_social_links` (2, `AccountSocialLinkData`).
`GetSocialLinkRewardsResponse` : `active_social_links` (1, `uint64`),
repeated `updated_social_links` (2, `AccountSocialLinkData`), repeated
`social_link_drop_lists` (3, `SocialLinkDropList`).
`MarkSocialLinkDropsHandledRequest` : `player_handle` (1), repeated
`handled_drops` (2). `HandledDrops` : `social_link_type` (1,
`SocialLinkTypeFlag`) et repeated `handled_drop_ids` (2, string).

## 8. `GameManagerService` et `GameManagerInternalGameService`

### 8.1 `GameManagerService`

`GameManagerServerConsumer` : 4 champs, 3 cas (10–12).
`GameManagerClientConsumer` : 6 champs, 4 cas (10–13).

| Entrant | Sortant | Rôle |
|---|---|---|
| 10 `CreateGameRequest` | 11 `CreateGameResponse` | création |
| 11 `GetGameVersions` | 12 `GetGameVersionsResponse` | versions de jeu |
| 12 `ProbeConnectionNotification` | 13 `ProbeConnectionNotification` | ping |
| — | 10 `DebugGameInstanceListNotification` | liste de debug |

`CreateGameRequest` est le même type que côté front et jeu : `game_data` (2),
`region` (3), `matchmaking_game` (4), `game_mode` (5),
`game_config_parameters` (6), `is_custom_game` (7),
`players_queued_together` (8), `dynamic_game_data` (10),
`matchmaking_context` (11). Le tag 1 n'existe pas.

`CreateGameResponse` : `created_game` (1), `game_mode` (2).
`DebugGameInstanceListNotification` : repeated `instances` (1).

### 8.2 `GameManagerInternalGameService`

C'est le flux **serveur de jeu ↔ gestionnaire**. Les directions sont
inversées par rapport au flux public :

| Entrant (serveur de jeu reçoit) | Sortant (serveur de jeu envoie) |
|---|---|
| 10 `CreateGameResponse` | 10 `CreateGameRequest` |
| 11 `GameShutdownNotification` | 11 `GameShutdownNotification` |
| 12 `GetGameVersionResponse` | 12 `GetGameVersion` |
| 13 `GetGameServiceConfigResponse` | 13 `GetGameServiceConfigRequest` |
| 14 `ProbeConnectionNotification` | 14 `ProbeConnectionNotification` |

Autrement dit, le serveur de jeu **demande** sa configuration et **reçoit**
l'ordre de s'arrêter. `GameShutdownNotification` porte `shutdown_game` (1,
`GameConnectionInfo`) : c'est la partie à fermer.

`GameServiceConfig` : `service_handle` (1), `external_address` (2),
`external_port` (3), `game_version` (4), `region` (5). C'est l'adresse que le
gestionnaire doit annoncer au front pour que le client se connecte.

## 9. `DiscoveryService`

`DiscoveryServerConsumer` et `DiscoveryClientConsumer` n'ont que **2 champs**
chacun : `message_context` (1) et la charge utile au **champ 4**.

| Entrant | Sortant |
|---|---|
| 4 `GetEnvironmentsRequest` (vide) | 4 `GetEnvironmentsResponse` |

`GetEnvironmentsResponse` : repeated `environments` (1).
`EnvironmentConfig` : `name` (1), `front_config` (2), repeated `parties` (3),
`character` (4), `vip` (5).

`ServerConfig` : `name` (1), `address` (2), `port` (3),
`service_api_version` (4), repeated `build_allow_list` (5),
`min_build_version` (6), `service_handle` (7), `region` (8).

C'est le seul service qui permet au client de découvrir un front sans
configuration locale. Le client retail utilise surtout le TOML livré ; la
découverte est utile aux environnements de test.

## 10. Télémétrie BI

### 10.1 Périmètre

`BusinessIntelligencePb` : 32 messages, 7 énumérations, 46 fichiers. Il n'y a
**aucun service BI** : la télémétrie client voyage dans
`FrontServerConsumer.bi_client_telemetry_notification` (31), et les tables
serveur sont des charges utiles internes.

### 10.2 `BIClientTelemetryNotification`

9 champs utiles (tags 1–7, 9–10) ; le tag 8 n'existe pas :

| # | Champ | Type |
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

Chaque champ appartient au même `oneof bi_client_messages` : un message ne
transporte qu'une table. Le client peut en envoyer plusieurs à la suite.

### 10.3 Tables client

La plupart des tables client commencent au **tag 12** : les tags 1–11 sont
réservés à des colonnes communes définies dans un type de base qui n'est pas
généré dans la classe C#. C'est un point important pour un décodeur : un
message `ClientDeckModifiedTable` peut contenir des champs 1–11 inconnus du
C#.

| Table | Tags | Contenu |
|---|---|---|
| `ClientDeckModifiedTable` | 12–15 | `unit_id`, `deck_id`, `action`, `deck_units` |
| `ClientWalletEventTable` | 12–16 | devise, delta, raison, droits, solde précédent |
| `ClientWalletBalanceTable` | 12–13 | devise, solde |
| `ClientErrorEventTable` | 12 | type d'erreur |
| `ClientShopErrorEventTable` | 12–15 | droit, devise, solde, type d'erreur |
| `ClientOptionModifiedEventTable` | 12–13 | type d'option, valeur texte |
| `ClientFTUEEventTable` | 12–16 | type d'événement, parties et victoires PG, puis post-PG |
| `ClientCosmeticsModifiedTable` | **1–3** | nouvel ID, ancien ID, liste |

`ClientWalletBalanceTable` : `soft_currency_balance` (12),
`hard_currency_balance` (13).

`ClientCosmeticsModifiedTable` est l'exception : elle commence à 1 et ne
suit pas le schéma des autres tables client.

### 10.4 `BICommonFields` et tables serveur

`BICommonFields` (10 champs) est le préambule de presque tous les messages
serveur : `n_steam_id` (1), `i_region` (2), `s_client_build_id` (3),
`s_server_build_id` (4), `s_device_id` (5), `s_device_model` (6),
`s_country` (7), `s_steam_country` (8), `s_language` (9), `s_session_id` (10).

Les tables serveur notables :

| Table | Champs | Rôle |
|---|---|---|
| `BIPlayerInfo` | 19 | joueur, alliance, armée, IA, deck, MMR, stats |
| `BIPlayerGameStatistics` | 33 | ressources, supply, expansions, kills, APM, FPS |
| `BIPlayerMMRInfo` | 10 | MMR et ligue avant/après |
| `BIPlayerCheatModifiers` | 3 | multiplicateurs IA |
| `BIGameAnalyticsStats` | 1 | repeated `BIGameAnalyticsStat` |
| `BIGameAnalyticsStat` | 3 | type, sous-index, valeur |
| `EndOfGameEventTable` | 12 | événement de fin de partie |
| `MatchmakingEventTable` | 8 | événement de file |
| `PlayerMatchmakingInfo` | 12 | joueur et file |
| `EntitlementGrantedTable` | 6 | droit accordé |
| `QuestProgressionTable` | 8 | progression de quête |
| `QuestClaimedTable` | 7 | quête réclamée |
| `BattlepassEventTable` | 10 | événement de passe |
| `SessionStartTable` | 2 | début de session |
| `SessionEndTable` | 1 | durée de session |
| `AccountCreationTable` | 1 | création de compte |
| `DecksUpdatedTable` | 1 | decks modifiés |
| `ABExposureTable` | 2 | exposition A/B |

`DispatchBase` (sans descripteur) : `log_name` (1), `dataset` (2). C'est la
base des tables BI ; aucun message C# ne le référence directement.

## 11. Règles d'implémentation

1. **Le client n'ouvre que front et jeu.** Les neuf autres services sont des
   flux backend ; ne pas les exposer au client.
2. **Recopier `MessageContext.id`** dans chaque réponse, même en backend.
3. **`DataPb.LoginError` n'est pas `CommonPb.Error`** : les deux peuvent
   coexister.
4. **`SaveSelectedDeck` n'a pas de réponse** : ne pas attendre un tag 13.
5. **`PartyTryInvite` et `InventoryCheck` sont bidirectionnels** : prévoir les
   deux sens.
6. **`CurrentDeck` est inversé** dans le matchmaking.
7. **`GameManagerInternalGame` inverse les directions** : le serveur de jeu
   demande, le gestionnaire répond.
8. **`Discovery` utilise le champ 4**.
9. **`SteamLoginResponseData` commence à 2** : le tag 1 n'existe pas.
10. **Les tables BI client commencent à 12**, sauf
    `ClientCosmeticsModifiedTable` (1–3).
11. **Ne pas journaliser les jetons sociaux** (`access_token`,
    `refresh_token`) ni les tickets Steam.
12. **Refuser les champs de debug** (`time_travel`, `force_*`,
    `DebugCommand`) en production.

## 12. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| traiter `LoginError` comme `Error` | login refusé sans raison | lire le champ 2 de `StartSessionResponse` |
| attendre `SaveSelectedDeckResponse` | blocage | aucune réponse n'a pour l'instant été trouvé |
| ignorer `PartyTryInviteResponse` entrant | invitation jamais validée | répondre dans les deux sens |
| supposer `CurrentDeckRequest` sortant | mauvais sens | le matchmaking demande, le front répond |
| oublier `GameShutdownNotification` | instance zombie | fermer la partie et libérer le port |
| supposer 10+ pour Discovery | aucun message | lire le champ 4 |
| supposer le tag 1 de `SteamLoginResponseData` | parse incorrect | commencer à 2 |
| décoder les tables BI à partir de 1 | champs 1–11 pris pour de la donnée | ignorer les tags de base |
| exécuter `DebugCommand` | triche | refuser ou journaliser |

## 13. Limites

- La topologie exacte des flux backend (qui ouvre quoi, dans quel ordre) est
  **limite externe** déduite des enveloppes et du code client ; elle n'a pas été
  capturée (backend non livré).
- `DataService` et `AccountService` se recouvrent largement ; la frontière
  exacte (qui persiste, qui met en cache) n'est pas prouvée.
- Les colonnes communes 1–11 des tables BI ne sont pas générées dans le C# :
  leur contenu est inconnu.
- `DispatchBase` n'a aucun référent C# ; son rôle de base BI est une **limite
  externe** (backend non livré).
- Les champs de debug (voyage temporel, grants forcés) sont prouvés par le
  contrat mais leur usage réel n'est pas observé.
- Aucun flux backend n'a été testé avec deux comptes Steam réels.
