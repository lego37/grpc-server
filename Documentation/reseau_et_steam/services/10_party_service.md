# 10 — `PartyService`

**Rôle** : gérer les invitations, les groupes, les lobbies, les contrôles
d'inventaire et la terminaison de sessions précédentes. C'est le service qui
transforme un ensemble de joueurs en groupe ou en lobby prêt à lancer une
partie.

**Appelé par le front**, pas par le client retail. Le client envoie ses
invitations au front ; le front les relaie au PartyService.

**Preuves** : `RGame.Generated/PartyPb/*`,
`party_server_pb.recovered.proto`, `05_services_serveur_et_bi.md` §4,
`front_emu.py` (invitations et lobbies locaux).

---

## 1. Rôle et frontière

`PartyService` possède :

- les invitations (`InvitePlayerToParty`, `CancelInvite`,
  `PartyInviteReply`) ;
- les réponses et notifications d'invitation ;
- la dissolution d'un groupe ;
- la validation croisée d'une invitation (`PartyTryInvite`) ;
- la terminaison d'une session précédente ;
- les lobbies (`CreateLobby`, `UpdateLobbyState`) ;
- le contrôle d'inventaire avant une partie custom ;
- le signal « le joueur doit vérifier ses quêtes ».

Il ne possède pas :

- la session : `AccountService` ;
- la file : `MatchmakingService` ;
- l'exécution : `GameService` ;
- l'inventaire réel : `ExternalService` / Steam.

---

## 2. Qui ouvre le flux

```text
front -- PartyConnection --> party
```

Un flux maintenu ouvert. Le client retail n'ouvre jamais ce flux.

---

## 3. Enveloppes

### 3.1 `PartyServerConsumer`

18 champs, 16 cas de 10 à 25. Champs 1 (`message_context`) et 2 (`error`).

| # | Cas | Type | Réponse |
|---:|---|---|---|
| 10 | `invite_player_to_party_request` | `FrontPb.InvitePlayerToPartyRequest` | 10 `invite_player_to_party_response` |
| 11 | `cancel_invite_to_party_request` | `FrontPb.CancelInviteToPartyRequest` | 11 `…response` |
| 12 | `party_invite_reply_request` | `FrontPb.PartyInviteReplyRequest` | 14 `…response` |
| 13 | `join_matchmaking_queue_as_party` | `GamePb.JoinMatchmakingQueueAsParty` | 17 `matchmaking_queue_update` |
| 14 | `disband_party_notification` | `FrontPb.DisbandPartyNotification` | 15 `party_disbanded_notification` |
| 15 | `party_try_invite_response` | `PartyPb.PartyTryInviteResponse` | **réponse à une demande sortante** |
| 16 | `connected_handshake_notification` | `CommonPb.ConnectedHandshakeNotification` | 18 `…` |
| 17 | `terminate_previous_session_request` | `PartyPb.TerminatePreviousSessionRequest` | 19 `…` |
| 18 | `terminate_previous_session_response` | `PartyPb.TerminatePreviousSessionResponse` | **réponse** |
| 19 | `create_lobby_request` | `FrontPb.CreateLobbyRequest` | 22 `create_lobby_response` |
| 20 | `update_lobby_state_request` | `FrontPb.UpdateLobbyStateRequest` | 23 `…response` |
| 21 | `debug_command_notification` | `FrontPb.DebugCommandNotification` | 26 `…` |
| 22 | `probe_connection_notification` | `CommonPb.ProbeConnectionNotification` | 27 `…` |
| 23 | `inventory_check_request` | `PartyPb.InventoryCheckRequest` | 28 `…` |
| 24 | `inventory_check_response` | `PartyPb.InventoryCheckResponse` | **réponse** |
| 25 | `player_should_check_for_new_quests_notification` | `FrontPb.…` | 30 `…` |

### 3.2 `PartyClientConsumer`

23 champs, 21 cas de 10 à 30. Champs 1 et 2 (`error`).

| # | Cas | Type | Quand |
|---:|---|---|---|
| 10 | `invite_player_to_party_response` | `FrontPb.…` | invitation |
| 11 | `cancel_invite_to_party_response` | `FrontPb.…` | annulation |
| 12 | `party_invite_update_notification` | `FrontPb.…` | mise à jour |
| 13 | `party_invite_request_notification` | `FrontPb.…` | invitation reçue |
| 14 | `party_invite_reply_response` | `FrontPb.…` | réponse |
| 15 | `party_disbanded_notification` | `FrontPb.…` | dissolution |
| 16 | `party_try_invite_request` | `PartyPb.PartyTryInviteRequest` | **demande au front** |
| 17 | `matchmaking_queue_update` | `CommonPb.MatchmakingQueueUpdate` | file en groupe |
| 18 | `connected_handshake_notification` | `CommonPb.…` | handshake |
| 19 | `terminate_previous_session_request` | `PartyPb.…` | commande |
| 20 | `terminate_previous_session_response` | `PartyPb.…` | réponse |
| 21 | `custom_game_created_notification` | `FrontPb.…` | partie custom |
| 22 | `create_lobby_response` | `FrontPb.…` | création |
| 23 | `update_lobby_state_response` | `FrontPb.…` | mise à jour |
| 24 | `lobby_state_notification` | `FrontPb.…` | broadcast |
| 25 | `lobby_closed_notification` | `FrontPb.…` | fermeture |
| 26 | `debug_command_notification` | `FrontPb.…` | debug |
| 27 | `probe_connection_notification` | `CommonPb.…` | ping |
| 28 | `inventory_check_request` | `PartyPb.…` | **demande au front** |
| 29 | `inventory_check_response` | `PartyPb.…` | réponse |
| 30 | `player_should_check_for_new_quests_notification` | `FrontPb.…` | quêtes |

### 3.3 Les couples bidirectionnels

`PartyTryInvite` et `InventoryCheck` ne sont pas des requêtes/réponses
classiques : le front demande une validation au PartyService (entrant 15/23),
mais le PartyService peut aussi demander au front (sortant 16/28). La réponse
repart dans l'autre sens. C'est un aller-retour de validation entre deux
backends.

Un serveur minimal peut ignorer les demandes sortantes et répondre
directement aux requêtes entrantes. Le front ne bloquera pas s'il n'a pas
besoin de la validation croisée.

---

## 4. Séquence de référence

### 4.1 Invitation

```text
front                              party
  |-- 10 InvitePlayerToPartyRequest ->|
  |<-- 10 …Response ----------------|
  |<-- 12 PartyInviteUpdateNotification (push)
```

`InvitePlayerToPartyRequest` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerHandle` | invité |
| 2 | `front_handle` | `ServiceHandle` | front d'origine |
| 3 | `front_sender` | `PlayerHandleWithName` | inviteur |
| 6 | `rich_presence_join_request` | `bool` | invitation Steam |
| 7 | `automatic_acceptance` | `bool` | acceptation auto |
| 8 | `region` | `Region` | région |
| 10 | `custom_game_data` | `GameData` | partie custom |
| 11 | `sender_deck` | `Deck` | deck de l'inviteur |
| 12 | `game_mode` | `GameMode` | mode |
| 13 | `game_config_parameters` | `GameConfigParameters` | version |
| 14 | `party_type` | `PartyType` | type de groupe |
| 15 | `rating` | `MatchmakingRating` | note |
| 17 | `experiments` | repeated `ABetterChoiceExperiment` | A/B |
| 18 | `bi_common_fields` | `BICommonFields` | télémétrie |

Les tags 4, 5, 9 et 16 n'existent pas.

`InvitePlayerToPartyResponse` : `player_handle` (1),
`expiry_time_unix_milliseconds` (2), `automated_acceptance` (3),
`party_type` (4).

**Piège de libellé** : `automatic_acceptance` dans la requête,
`automated_acceptance` dans la réponse. Ce ne sont pas les mêmes noms.

### 4.2 Réponse à l'invitation

```text
front                              party
  |-- 12 PartyInviteReplyRequest ---->|
  |<-- 14 PartyInviteReplyResponse ---|
```

`PartyInviteReplyRequest` : `party_leader_handle` (1), `front_sender` (2),
`accepted` (3), `deck` (4), `banner_id` (5), `portrait_id` (6),
`party_type` (7), `rating` (8), `experiments` (10), `game_mode` (11),
`bi_common_fields` (12). Le tag 9 n'existe pas.

`PartyInviteReplyResponse` : `in_party` (1), repeated `members` (2),
`inviter` (3), `party_type` (4), `external_team_rating` (5).

### 4.3 Annulation et dissolution

`CancelInviteToPartyRequest` : `player_handle` (1), `front_sender` (2).
`CancelInviteToPartyResponse` : `player_handle` (1).

`DisbandPartyNotification` : `front_sender` (1).
`PartyDisbandedNotification` : `front_receiver` (1).

### 4.4 Groupe en file

```text
front                              party
  |-- 13 JoinMatchmakingQueueAsParty ->|
  |<-- 17 MatchmakingQueueUpdate ------|
```

`JoinMatchmakingQueueAsParty` : `party_leader` (2), `game_mode` (3),
`game_config_parameters` (4). Le tag 1 n'existe pas.

### 4.5 Lobby

```text
front                              party
  |-- 19 CreateLobbyRequest --------->|
  |<-- 22 CreateLobbyResponse --------|
  |-- 20 UpdateLobbyStateRequest ----->|
  |<-- 23 UpdateLobbyStateResponse ----|
  |<-- 24 LobbyStateNotification ------|  (broadcast)
```

`CreateLobbyRequest` : `host_player` (1), `host_front_handle` (2),
`game_mode` (3), `region` (4), `game_config_params` (5), `banner_id` (6),
`portrait_id` (7), `rating` (8).

`UpdateLobbyStateRequest` : repeated `update_actions` (1),
`player_handle` (2). Les actions sont un `oneof` qui commence à 10 :
`change_mode` (10), `update_member` (11), `promote_host` (12),
`kick_member` (13), `leave_lobby` (14), `start_game` (15),
`ready_to_start` (16), `update_cosmetics` (17).

`LobbyState` : `lobby_status` (1), `host_handle` (2), repeated `members` (3),
`game_mode` (4), `region` (5),
`game_try_start_expiry_time_unix_milliseconds` (6).

`LobbyMember` : `player_handle` (1), `player_front_handle` (2), `is_host` (3),
`lobby_role` (4), `role_slot` (5), `banner_id` (6), `portrait_id` (7),
`external_rating` (8), `league` (9).

`LobbyStateNotification` : `lobby_state` (1), `permissions` (2),
`front_receiver` (3).

### 4.6 Inventaire

```text
front                              party
  |-- 23 InventoryCheckRequest ------>|
  |<-- 28 InventoryCheckRequest ------|  (party demande au front)
  |-- 24 InventoryCheckResponse ----->|
  |<-- 29 InventoryCheckResponse -----|
```

`InventoryCheckRequest` : `player_handle` (1), `service_handle` (2), repeated
`requirements` (3).
`InventoryRequirement` : `def_id` (1, uint64), `quantity` (2, uint64).
`InventoryCheckResponse` : `passed_inventory_requirements` (1).

C'est le contrôle utilisé avant une partie custom ou un lobby : vérifier que
chaque joueur possède les unités/cosmétiques requis.

### 4.7 Session précédente

```text
party                              front
  |-- 19 TerminatePreviousSessionRequest -->|
  |<-- 20 TerminatePreviousSessionResponse -|
```

`TerminatePreviousSessionRequest` : `player_handle` (1),
`last_known_session_location` (2).
`TerminatePreviousSessionResponse` : `existing_session_kicked` (1).

Le PartyService peut aussi recevoir cette requête (tag 17 entrant) et y
répondre (tag 18 entrant). Les deux directions existent : c'est une commande
avec acquittement.

### 4.8 Handshake, ping, quêtes

- `ConnectedHandshakeNotification` : `service_handle` (1), échangé aux tags
  16/18.
- `ProbeConnectionNotification` : vide, échangé aux tags 22/27.
- `PlayerShouldCheckForNewQuestsNotification` : `player_handle` (1),
  `service_handle` (2), aux tags 25/30. C'est un signal, pas une requête.

---

## 5. Erreurs

`PartyClientConsumer.error` et `PartyServerConsumer.error` sont des enums.

| Situation | Réponse |
|---|---|
| invité introuvable | `error = GeneralFailure` |
| invitation expirée | `error = Timeout` ou `GeneralFailure` |
| groupe plein | `error = GeneralFailure` |
| joueur déjà dans un groupe | `error = GeneralFailure` |
| lobby fermé | `error = GeneralFailure` |
| inventaire insuffisant | `inventory_check_response.passed_inventory_requirements = false` |
| session précédente introuvable | `existing_session_kicked = false` |
| debug en production | `error = GeneralFailure` |

---

## 6. Minimum implémentable

1. `InvitePlayerToPartyRequest` → `InvitePlayerToPartyResponse` avec une
   expiration et `party_type`.
2. `PartyInviteReplyRequest` → `PartyInviteReplyResponse` avec `in_party` et
   les membres.
3. `CancelInviteToPartyRequest` → réponse avec le handle.
4. `DisbandPartyNotification` → `PartyDisbandedNotification`.
5. `CreateLobbyRequest` → `CreateLobbyResponse` avec un `LobbyStateNotification`.
6. `UpdateLobbyStateRequest` → `UpdateLobbyStateResponse` et broadcast.
7. `InventoryCheckRequest` → `InventoryCheckResponse` avec
   `passed_inventory_requirements = true`.
8. Handshake et probe → renvoyer le même message.

En monolithe, le front peut gérer les invitations et lobbies localement :
c'est ce que fait FrontEmu. PartyService devient utile dès qu'il y a
plusieurs fronts ou plusieurs processus.

---

## 7. Exemple d'invitation

```text
message_context { id: 700 }
invite_player_to_party_request {
  player_handle { steam_id: 76561198000000002 }
  front_handle { handle: "front-1" }
  front_sender {
    player_handle { steam_id: 76561198000000001 }
    player_name: "Alice"
  }
  region: REGION_EU
  game_mode: MODE_1V1
  party_type: GROUP
  sender_deck { units: 101 units: 102 units: 103 }
}
```

```text
message_context { id: 700 }
invite_player_to_party_response {
  player_handle {
    player_handle { steam_id: 76561198000000002 }
    player_name: "Bob"
  }
  expiry_time_unix_milliseconds: 1730000300000
  automated_acceptance: false
  party_type: GROUP
}
```

---

## 8. Preuves et limites

**Prouvé** : les 16 + 21 cas, les tags, les couples bidirectionnels
`PartyTryInvite` et `InventoryCheck`, les champs de lobby.

**Observé** : FrontEmu gère localement les invitations, les lobbies et la
validation d'inventaire ; il ne contacte pas PartyService.

**Limite (externe)** : le routage front → Party et Party → front pour les
validations n'est pas observable (backend non livré ;
`../../LEDGER/04_points_ouverts.md` §2).

**Limite** : aucune capture d'un vrai PartyService. Les règles de groupe
(nombre maximal, rôles, permissions) ne sont pas toutes dans le contrat ; les
messages `LobbyPermissions` et `RolePermissions` les décrivent partiellement.
