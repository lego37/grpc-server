# 09 — `MatchmakingService`

**Rôle** : gérer la file d'attente, former les matchs et demander la création
d'une instance de partie. Il fait le lien entre le front, qui connaît les
joueurs, et le gestionnaire de parties, qui alloue l'instance.

**Appelé par le front**, pas par le client retail. Le client voit seulement
les `matchmaking_queue_update` et `matchmaking_game_found_notification` que le
front lui pousse.

**Preuves** : `RGame.Generated/MatchmakingPb/*`,
`matchmaking_server_pb.recovered.proto`, `05_services_serveur_et_bi.md` §5,
`front_emu.py` (file locale).

---

## 1. Rôle et frontière

`MatchmakingService` possède :

- l'entrée et la sortie de file ;
- l'état de la file par joueur ou par groupe ;
- la formation des matchs ;
- la demande de création de partie ;
- la demande du deck courant au front.

Il ne possède pas :

- l'identité : `AccountService` ;
- la création de l'instance : `GameManagerService` ;
- l'exécution : `GameService` ;
- les invitations : `PartyService`.

---

## 2. Qui ouvre le flux

```text
front -- MatchmakingConnection --> matchmaking
```

Un flux maintenu ouvert. Le client retail n'ouvre jamais ce flux.

---

## 3. Enveloppes

### 3.1 `MatchmakingServerConsumer`

10 champs : `message_context` (1), `error` (2), `experiments` (3), puis 7 cas
de 10 à 16.

| # | Cas | Type | Réponse |
|---:|---|---|---|
| 10 | `join_matchmaking_queue` | `GamePb.JoinMatchmakingQueue` | 10 `matchmaking_update` |
| 11 | `leave_matchmaking_queue` | `CommonPb.LeaveMatchmakingQueue` | 14 `matchmaking_update_notification` |
| 12 | `force_matchmaking_batch` | `CommonPb.ForceMatchmakingBatch` | 11 `debug_matchmaking_queue_updates_notification` |
| 13 | `current_deck_response` | `CommonPb.CurrentDeckResponse` | **réponse à une demande sortante** |
| 14 | `connected_handshake_notification` | `CommonPb.ConnectedHandshakeNotification` | 15 `connected_handshake_notification` |
| 15 | `create_game_request` | `GamePb.CreateGameRequest` | 16 `create_game_response` |
| 16 | `probe_connection_notification` | `CommonPb.ProbeConnectionNotification` | 17 `probe_connection_notification` |

### 3.2 `MatchmakingClientConsumer`

10 champs : `message_context` (1), `error` (2), puis 8 cas de 10 à 17.

| # | Cas | Type | Quand |
|---:|---|---|---|
| 10 | `matchmaking_update` | `CommonPb.MatchmakingQueueUpdate` | état de file |
| 11 | `debug_matchmaking_queue_updates_notification` | `FrontPb.DebugMatchmakingQueueNotification` | debug |
| 12 | `create_game_notification` | `GamePb.CreateGameNotification` | partie formée |
| 13 | `current_deck_request` | `CommonPb.CurrentDeckRequest` | **demande au front** |
| 14 | `matchmaking_update_notification` | `CommonPb.MatchmakingQueueUpdateNotification` | mise à jour ciblée |
| 15 | `connected_handshake_notification` | `CommonPb.ConnectedHandshakeNotification` | handshake |
| 16 | `create_game_response` | `GamePb.CreateGameResponse` | réponse de création |
| 17 | `probe_connection_notification` | `CommonPb.ProbeConnectionNotification` | ping |

### 3.3 Les deux inversions

1. **`CurrentDeck`** : le matchmaking **demande** le deck au front
   (`current_deck_request`, 13 sortant) ; le front **répond**
   (`current_deck_response`, 13 entrant). Ne pas attendre une requête du front.
2. **`CreateGame`** : le front (ou le composant qui pilote la file) **envoie**
   `create_game_request` (15) au matchmaking, qui répond
   `create_game_response` (16) après avoir obtenu une instance. Le
   matchmaking peut déléguer la création à `GameManagerService`, mais ce
   n'est pas visible dans son enveloppe. Le tag 15 est entrant, le tag 16
   sortant : c'est le point de vue du service.

---

## 4. Séquence de référence

### 4.1 Entrée en file

```text
front                              matchmaking
  |-- 10 JoinMatchmakingQueue ----->|
  |<-- 10 MatchmakingQueueUpdate ----|
  |   (in_queue = true, game_mode, region)
```

`JoinMatchmakingQueue` (GamePb) n'a **pas** de `player_handle` : l'identité
vient du flux ou du contexte. Champs :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 2 | `party_members` | repeated `MatchmakingPartyMember` | joueurs et decks |
| 3 | `time_joined_queue` | `int64` | timestamp |
| 4 | `region` | `Region` | région |
| 5 | `game_mode` | `GameMode` | mode |
| 6 | `game_config_parameters` | `GameConfigParameters` | version/build |

`MatchmakingPartyMember` : `player_handle` (1), `deck` (2), `front_handle`
(3), `rating` (4), `feature_flags` (5), `experiments` (7),
`ai_difficulty_level` (8), `bi_common_fields` (9).

`MatchmakingQueueUpdate` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `in_queue` | `bool` | dans la file |
| 3 | `members_in_party` | repeated `MatchmakingPartyMember` | groupe |
| 4 | `required_version` | `string` | version requise |
| 5 | `required_dll_profile` | `string` | profil DLL |
| 6 | `game_mode` | `GameMode` | **obligatoire** |
| 7 | `game_found` | `bool` | match trouvé |
| 9 | `time_entered_queue_unix_milliseconds` | `int64` | entrée |
| 10 | `region` | `Region` | région |

Les tags 2 et 8 n'existent pas. `game_mode` doit être rempli : sans lui, le
front ne peut pas traiter `matchmaking_game_found_notification`.

### 4.2 Sortie de file

```text
front                              matchmaking
  |-- 11 LeaveMatchmakingQueue ----->|
  |<-- 14 MatchmakingQueueUpdateNotif|
```

`LeaveMatchmakingQueue` : `player_handle` (1).
`MatchmakingQueueUpdateNotification` : `queue_update` (1),
`player_handle` (2).

### 4.3 Deck courant

```text
front                              matchmaking
  |<-- 13 CurrentDeckRequest --------|
  |-- 13 CurrentDeckResponse ------->|
```

`CurrentDeckRequest` : `player_handle` (1).
`CurrentDeckResponse` : `player_handle` (1), `player_deck` (2), `banner_id`
(3), `portrait_id` (4).

Le matchmaking demande le deck pour construire le match ou pour vérifier
qu'il est toujours valide. Le front doit répondre avec le deck sélectionné.

### 4.4 Formation du match

```text
front                              matchmaking
  |-- 15 CreateGameRequest ---------->|
  |<-- 16 CreateGameResponse ---------|
  |<-- 12 CreateGameNotification -----|  (notification asynchrone)
```

`CreateGameNotification` : `created_game` (1, `GameConnectionInfo`),
`player_handle` (2).

Le matchmaking peut envoyer `CreateGameNotification` dès qu'un match est
formé, sans attendre que le front ait demandé explicitement
`CreateGameRequest`. Le front transforme cette notification en
`matchmaking_game_found_notification` pour le client.

### 4.5 Handshake et ping

```text
front                              matchmaking
  |-- 14 ConnectedHandshakeNotification ->|
  |<-- 15 ConnectedHandshakeNotification -|
  |-- 16 ProbeConnectionNotification ----->|
  |<-- 17 ProbeConnectionNotification -----|
```

`ConnectedHandshakeNotification` : `service_handle` (1). Il annonce le handle
du service qui se connecte. Le répondre avec le handle local.

`ProbeConnectionNotification` est vide. Le renvoyer tel quel.

### 4.6 Debug

`ForceMatchmakingBatch` est vide. En debug, il force un lot ; en production,
il doit être refusé. `DebugMatchmakingQueueUpdatesNotification` est un message
de debug.

---

## 5. Erreurs

`MatchmakingClientConsumer.error` est une enum.

| Situation | Réponse |
|---|---|
| joueur déjà en file | `error = GeneralFailure` ou mise à jour `in_queue = true` |
| deck invalide | `error = GeneralFailure` |
| mode inconnu | `error = GeneralFailure` |
| aucune instance disponible | `error = Backoff` |
| service en drainage | `error = ServiceDraining` |
| debug en production | `error = GeneralFailure` |

Une erreur de file ne doit pas fermer le flux : le joueur doit pouvoir
réessayer.

---

## 6. Minimum implémentable

1. `JoinMatchmakingQueue` → `MatchmakingQueueUpdate` avec `in_queue = true`,
   `game_mode`, `region`, `time_entered_queue_unix_milliseconds`.
2. Former immédiatement un match (mode vs IA ou 1v1) et envoyer
   `CreateGameNotification` avec un `created_game` valide.
3. `LeaveMatchmakingQueue` → `MatchmakingQueueUpdateNotification` avec
   `in_queue = false`.
4. `CurrentDeckRequest` → répondre `CurrentDeckResponse`.
5. `CreateGameRequest` → `CreateGameResponse` (ou déléguer à GameManager).
6. Handshake et probe → renvoyer le même message.

En monolithe, le front peut former le match lui-même : c'est ce que fait
FrontEmu, sans MatchmakingService.

---

## 7. Exemple

```text
message_context { id: 600 }
join_matchmaking_queue {
  party_members {
    player_handle {
      player_handle { steam_id: 76561198000000001 }
      player_name: "Alice"
    }
    deck { units: 101 units: 102 units: 103 }
    front_handle { handle: "front-1" }
    rating { mmr: 1000 variance: 100 game_mode: MODE_1V1 }
  }
  region: REGION_EU
  game_mode: MODE_1V1
  game_config_parameters {
    game_api_version { major: 32 }
    build_version { build: "37822" }
  }
}
```

```text
message_context { id: 600 }
matchmaking_update {
  in_queue: true
  game_mode: MODE_1V1
  region: REGION_EU
  time_entered_queue_unix_milliseconds: 1730000000000
  required_version: "37822"
}
```

```text
message_context { id: 601 }
create_game_notification {
  created_game {
    address: "127.0.0.1"
    port: 10148
    game_handle { game_name: "ranked-1v1-0001" }
  }
  player_handle { steam_id: 76561198000000001 }
}
```

---

## 8. Preuves et limites

**Prouvé** : les 7 + 8 cas, les tags, l'inversion de `CurrentDeck`, les champs
de `MatchmakingQueueUpdate` et `MatchmakingPartyMember`.

**Observé** : FrontEmu forme localement la file et envoie
`matchmaking_queue_update` puis `matchmaking_game_found_notification` ; il
remplit `game_mode` parce que le client en a besoin.

**Limite (externe)** : le routage front → Matchmaking et Matchmaking → GameManager
n'est pas observable (backend non livré ; `../../LEDGER/04_points_ouverts.md` §2).

**Limite** : aucune capture d'un vrai matchmaking. Les règles de formation
(MMR, région, latence, groupe) ne sont pas dans le contrat protobuf.
