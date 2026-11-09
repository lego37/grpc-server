# 02 — `GameService`

**Rôle** : héberger une partie, accepter les connexions des joueurs et de
l'hôte IA, distribuer le `GameData`, collecter les entrées, diffuser les
trames et produire la fin de partie.

**Le client ouvre un `GameConnection` par partie**, vers l'adresse et le port
fournis par `CreateGameResponse` ou `MatchmakingGameFoundNotification`. C'est
le second et dernier service que le client retail ouvre directement.

**Preuves** : `RGame.Generated/GamePb/GameServerConsumer.cs`,
`GameClientConsumer.cs`, `Uncapped/GameServerIntegration.cs`,
`front_emu.py` (`GameServicer`, `GameRoom`), `05_contrats_game_et_discovery.md`.

---

## 1. Rôle et frontière

`GameService` possède :

- l'état de la partie (`WaitingToStart`, `Simulating`, `Paused`, `Finished`) ;
- la distribution de `GameData` compressé ;
- la désignation de l'hôte IA ;
- la collecte des `PlayerInput` et la diffusion des `InputActionsEncoded` ;
- les checksums de lockstep ;
- la fin de partie et le `EndOfGameRequest`.

Il ne possède pas :

- la progression ni les récompenses : `RewardService` ;
- l'identité longue durée : `AccountService` ;
- la création/allocation de l'instance : `GameManagerService` ;
- le matchmaking : `MatchmakingService`.

---

## 2. Qui ouvre le flux

```text
client retail -- GameConnection --> serveur de jeu
hôte IA       -- GameConnection --> serveur de jeu   (2e flux, même client)
```

Le client principal ouvre un flux après avoir reçu une `GameConnectionInfo`.
S'il est désigné hôte IA (`ai_assignment_notification`), il ouvre un **second**
flux `GameConnection` avec `connect_request.ai_player_conn_info` pour envoyer
les entrées de l'IA. Le serveur ne simule pas l'IA : il délègue.

---

## 3. Enveloppes

### 3.1 `GameServerConsumer` (client → serveur)

8 cas, tags 10 à 17.

| # | Cas | Type | Réponse |
|---:|---|---|---|
| 10 | `join_game` | `JoinGame` | `joined_game` (11) |
| 11 | `end_game` | `EndGame` | aucun (le serveur décide) |
| 12 | `leave_game` | `LeaveGame` | `left_game` (14) |
| 13 | `player_input` | `PlayerInput` | aucune réponse directe ; trames diffusées |
| 14 | `debug_change_game_instance_speed` | `DebugChangeGameInstanceSpeed` | aucun |
| 15 | `ready_to_play` | `ReadyToPlay` | `game_started` (12) quand tous prêts |
| 16 | `connect_request` | `ConnectRequest` | `connect_response` (16) |
| 17 | `end_of_game_request` | `CommonPb.EndOfGameRequest` | `end_of_game_response` (17) |

Pas de champ `error` côté client.

### 3.2 `GameClientConsumer` (serveur → client)

10 cas, tags 10 à 19. Champs 1 (`message_context`) et 2 (`error` enum).

| # | Cas | Type | Quand |
|---:|---|---|---|
| 10 | `input_actions_encoded` | `InputActionsEncoded` | à chaque frame |
| 11 | `joined_game` | `JoinedGame` | après `join_game` |
| 12 | `game_started` | `GameStarted` | quand la partie démarre |
| 13 | `game_ended` | `GameEnded` | fin de simulation |
| 14 | `left_game` | `LeftGame` | après `leave_game` |
| 15 | `create_game_response` | `GamePb.CreateGameResponse` | cas hérité, rarement utilisé ici |
| 16 | `connect_response` | `ConnectResponse` | après `connect_request` |
| 17 | `end_of_game_response` | `CommonPb.EndOfGameResponse` | après règlement |
| 18 | `ai_assignment_notification` | `AIPlayerAssignmentNotification` | désignation de l'hôte IA |
| 19 | `disconnect_notification` | `CommonPb.DisconnectNotification` | déconnexion serveur |

---

## 4. Séquence de référence

### 4.1 Connexion et entrée

```text
client                              serveur de jeu
  |-- GameConnection -------------->|
  |-- 16 connect_request ---------->|
  |<-- 16 connect_response ---------|
  |-- 10 join_game ---------------->|
  |<-- 11 joined_game --------------|  game_data_encoded (gzip)
  |<-- 18 ai_assignment_notification|  si IA
  |-- 15 ready_to_play ------------>|
  |<-- 12 game_started -------------|
```

### 4.2 Boucle de jeu

```text
client                              serveur de jeu
  |-- 13 player_input ------------->|
  |<-- 10 input_actions_encoded ----|  trame lockstep
  |-- 13 player_input ------------->|
  |<-- 10 input_actions_encoded ----|
  ...
  |<-- 13 game_ended ---------------|
  |-- 17 end_of_game_request ------>|
  |<-- 17 end_of_game_response -----|
```

### 4.3 Départ et reconnexion

```text
client                              serveur de jeu
  |-- 12 leave_game --------------->|
  |<-- 14 left_game ----------------|
```

En reconnexion, le client renvoie `connect_request` puis `join_game` avec
`reconnecting = true` et `current_game_frame`. Le serveur renvoie
`joined_game` avec `reconnected = true` et, si possible, les trames de
rattrapage.

---

## 5. Contrat des messages principaux

### 5.1 `ConnectRequest`

| # | Champ | Type | Obligatoire |
|---:|---|---|---|
| 1 | `player_handle` | `PlayerGameHandle` | oui |
| 2 | `client_config` | `ClientConfig` | recommandé |
| 3 | `steam_auth_ticket` | `bytes` | recommandé |
| 4 | `country` | `Country` | non |
| 5 | `front_session_handle` | `PlayerSessionHandle` | recommandé |
| 6 | `front_handle` | `ServiceHandle` | recommandé |
| 7 | `ai_player_conn_info` | `AIPlayerConnectInfo` | si hôte IA |
| 8 | `practice_vs_ai_init` | `PracticeVsAIInitiation` | si mode VS IA |

Le serveur valide :

- `player_handle.player_handle_with_name.player_handle.steam_id` non nul ;
- la partie existe et n'est pas terminée ;
- le joueur est attendu, ou la partie accepte les spectateurs ;
- le ticket Steam si le serveur fait une validation réelle (sinon, mode
  local : ne pas bloquer).

Réponse : `ConnectResponse` vide. Le succès est implicite ; une erreur passe
par `error` dans l'enveloppe.

### 5.2 `JoinGame`

| # | Champ | Type | Obligatoire |
|---:|---|---|---|
| 1 | `game_handle` | `GameHandle` | oui |
| 2 | `spectator` | `bool` | non |
| 3 | `current_game_frame` | `int32` | en reconnexion |
| 4 | `reconnecting` | `bool` | en reconnexion |
| 5 | `spectate_player_handle` | `PlayerHandle` | si spectateur |
| 6 | `spectate_player_is_friend` | `bool` | non |

### 5.3 `JoinedGame`

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `game_handle` | `GameHandle` | identifiant |
| 2 | `player_handle` | `PlayerGameHandle` | joueur accepté |
| 3 | `server_state` | `GameInstanceState` | `WaitingToStart` (0) au départ |
| 4 | `game_data_encoded` | `bytes` | `GamePb.GameData` **gzippé** |
| 5 | `spectator` | `bool` | |
| 6 | `game_connection_info` | `GameConnectionInfo` | adresse/port de la partie |
| 8 | `input_actions_encoded` | `bytes` | rattrapage, non exercé |
| 9 | `reconnected` | `bool` | |

`game_data_encoded` est obligatoire : sans lui, le client ne peut pas
construire la simulation. Le contenu est un `GameData` protobuf compressé en
gzip. `input_actions_encoded` n'est pas exercé par le retail ; ne pas s'y
appuyer.

### 5.4 `ReadyToPlay` / `GameStarted`

`ReadyToPlay` est vide. Le serveur attend tous les joueurs (et l'hôte IA si
nécessaire), puis envoie `GameStarted` :

| # | Champ | Type |
|---:|---|---|
| 1 | `game_handle` | `GameHandle` |
| 2 | `server_state` | `GameInstanceState` (`Simulating` = 1) |

Le client démarre la simulation à la réception. Un `game_started` sans
`server_state` peut être accepté, mais remplir `Simulating` est plus sûr.

### 5.5 `PlayerInput`

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `actions` | repeated `InputAction` | actions du joueur |
| 2 | `debug_client_frame_marker` | `int32` | debug |
| 3 | `debug_client_game_frame` | `int32` | debug |
| 4 | `debug_system_checksums` | repeated `uint64` | checksums |

Le serveur ne renvoie pas de réponse directe. Il accumule les actions et
diffuse `InputActionsEncoded` :

```text
InputActionsEncoded {
  input_actions: <InputActions protobuf, brut>
}
```

Le nom `encoded` est trompeur : ce n'est **pas** du gzip. C'est un
`GamePb.InputActions` sérialisé.

### 5.6 `EndGame` / `LeaveGame`

`EndGame` est vide : le client signale qu'il arrête la partie. Le serveur
décide de la fin réelle et envoie `GameEnded` (`GameInstanceState.Finished`).
`LeaveGame` est vide ; le serveur répond `LeftGame` avec `game_handle` et
`player_handle`.

### 5.7 `EndOfGameRequest` / `EndOfGameResponse`

Le client envoie `CommonPb.EndOfGameRequest` au tag 17. Le serveur doit :

1. si un `RewardService` est disponible, envoyer la requête à Reward
   (tag 10) et attendre `RewardPb.EndOfGameResponse` ;
2. convertir la réponse en `CommonPb.EndOfGameResponse` pour ce joueur ;
3. envoyer le résultat au tag 17.

La conversion est détaillée dans
[`11_reward_service.md`](11_reward_service.md) §5.6.

En monolithe, le serveur fabrique directement `CommonPb.EndOfGameResponse` :
c'est ce que fait FrontEmu. Le minimum est de remplir `progression`,
`player_ratings`, `feature_flags`, `game_mode` et `winning_alliance_id`.

**Piège observé** : le client n'envoie pas toujours `game_mode` dans
`end_of_game_request`. Si la réponse a `game_mode = MODE_NONE`, l'écran de
résultat affiche « Aucun(e) ». Reprendre le mode du `GameData` servi.

### 5.8 `AIPlayerAssignmentNotification`

| # | Champ | Type |
|---:|---|---|
| 1 | `ai_player_game_handle` | `PlayerGameHandle` |
| 2 | `army_id` | `uint32` |
| 3 | `sequence_id` | `uint32` |

Le serveur désigne un client comme hôte d'une IA. Ce client ouvre une seconde
`GameConnection` avec `connect_request.ai_player_conn_info` et envoie les
entrées de l'IA. Sans cette désignation, l'IA ne produit rien.

Délai observé : le client abandonne l'hôte IA après **40 secondes** si la
frame 0 n'arrive pas. Renvoyer l'assignation juste avant `game_started` si
nécessaire.

---

## 6. Erreurs

| Situation | Réponse |
|---|---|
| `game_handle` inconnu | `error = GeneralFailure` |
| joueur non attendu | `error = GeneralFailure` |
| partie terminée | `error = GeneralFailure` |
| serveur plein | `error = Backoff` |
| données de partie indisponibles | `error = GeneralFailure` |
| déconnexion volontaire | `disconnect_notification` (19) |
| checksum invalide | `error = GeneralFailure` ou fin de partie forcée |

Une erreur sur `connect_request` doit être envoyée avant `joined_game`. Ne pas
envoyer `joined_game` avec un `game_data_encoded` vide.

---

## 7. Minimum implémentable

1. Accepter `GameConnection`.
2. Répondre à `connect_request` par `connect_response` vide.
3. Répondre à `join_game` par `joined_game` avec un `GameData` gzip valide.
4. Envoyer `ai_assignment_notification` si le mode contient une IA.
5. Attendre `ready_to_play`, puis envoyer `game_started`.
6. Recevoir `player_input`, diffuser des `InputActionsEncoded` à intervalle
   fixe (le client attend des trames).
7. Envoyer `game_ended`.
8. Répondre à `end_of_game_request` par un `EndOfGameResponse` non vide.
9. Répondre à `leave_game` par `left_game`.

Le point le plus fragile est le `GameData` : un `GameData` invalide bloque le
chargement de la carte. Utiliser un `GameData` capturé ou généré par le
serveur, puis le gzipper.

---

## 8. Exemple de connexion

```text
message_context { id: 10 }
connect_request {
  player_handle {
    player_handle_with_name {
      player_handle { steam_id: 76561198000000001 }
      player_name: "Alice"
    }
  }
  front_handle { handle: "front-1" }
  front_session_handle { session_id: "session-1" }
  client_config {
    game_api_version { major: 32 }
    client_build { build: "37822" }
  }
}
```

```text
message_context { id: 10 }
connect_response { }
```

```text
message_context { id: 11 }
join_game {
  game_handle { game_name: "ranked-1v1-0001" }
}
```

```text
message_context { id: 11 }
joined_game {
  game_handle { game_name: "ranked-1v1-0001" }
  player_handle {
    player_handle_with_name {
      player_handle { steam_id: 76561198000000001 }
      player_name: "Alice"
    }
  }
  server_state: WAITING_TO_START
  game_data_encoded: "\x1f\x8b..."
  game_connection_info {
    address: "127.0.0.1"
    port: 10148
    game_handle { game_name: "ranked-1v1-0001" }
  }
}
```

---

## 9. Preuves et limites

**Prouvé** : les 8 + 10 cas, les tags, les types, `game_data_encoded` en
`bytes`, `input_actions_encoded` en `bytes`.

**Observé** : la séquence connect → join → ready → started ; le gzip du
`GameData` ; le protobuf brut des inputs ; l'hôte IA et son second flux ; le
délai de 40 s ; le traitement local de `end_of_game_request`.

**Limite (externe)** : l'appel à `RewardService` depuis le serveur de jeu n'est
pas observable (backend non livré ; `../../LEDGER/04_points_ouverts.md` §2).

**Limite** : aucun `EndOfGameRequest` complet produit par le retail n'a été
capturé avec tous ses champs. Les champs obligatoires indiqués sont ceux que
le calcul de Reward utilise ; les autres peuvent rester vides.
