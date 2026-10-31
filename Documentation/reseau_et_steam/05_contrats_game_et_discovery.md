# 05 — Contrats de partie et découverte

**Rôle** : documenter le service `GameService`, l'ouverture de la connexion de
partie, le `GameData`, la boucle lockstep, les entrées, la fin de partie et la
reconnexion. C'est le contrat minimal pour faire tourner une vraie simulation
chez le client.

**Preuves** : `serveur/frontemu/proto/game_pb.proto`,
`serveur/frontemu/proto/game_messages_pb.proto`,
`serveur/frontemu/proto/common_game_pb.proto`,
`serveur/frontemu/front_emu.py`, `serveur/analysis/proto_inventory.md`,
`serveur/frontemu/FONCTIONNEMENT_FR.md`, journal retail du 29/10/2026.

**Renvois** : [`03_transport_grpc.md`](03_transport_grpc.md),
[`04_contrats_front.md`](04_contrats_front.md),
[`../RGame/05_partie_simulation_et_gameplay.md`](../RGame/05_partie_simulation_et_gameplay.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Service et flux

```proto
service GameService {
  rpc GameConnection(stream game_pb.GameServerConsumer)
      returns (stream game_pb.GameClientConsumer);
}
```

Chemin HTTP/2 :

```text
/game_pb.GameService/GameConnection
```

Le client ouvre ce flux **après** avoir reçu un `GameConnectionInfo` du front.
Il ne le contacte pas au démarrage. Dans le montage local, le front et le jeu
partagent le même port ; ce n'est pas une obligation du protocole.

Deux particularités :

- le client peut ouvrir **plusieurs** `GameConnection` simultanément : une pour
  le joueur, une pour l'hôte IA (voir §9) ;
- le flux n'a pas de deadline et reste ouvert pendant toute la partie.

---

## 2. Enveloppes

### 2.1 `GameServerConsumer` (client → serveur)

| Tag | Champ | Type | Usage |
|---:|---|---|---|
| 1 | `message_context` | `common_pb.MessageContext` | corrélation |
| 10 | `join_game` | `JoinGame` | rejoindre une partie |
| 11 | `end_game` | `EndGame` (vide) | fin demandée par le client |
| 12 | `leave_game` | `LeaveGame` (vide) | quitter |
| 13 | `player_input` | `PlayerInput` | actions de la frame |
| 14 | `debug_change_game_instance_speed` | `DebugChangeGameInstanceSpeed` | debug |
| 15 | `ready_to_play` | `ReadyToPlay` (vide) | prêt pour la frame 0 |
| 16 | `connect_request` | `ConnectRequest` | authentification de partie |
| 17 | `end_of_game_request` | `common_pb.EndOfGameRequest` | résultat de partie |

### 2.2 `GameClientConsumer` (serveur → client)

| Tag | Champ | Type | Usage |
|---:|---|---|---|
| 1 | `message_context` | `common_pb.MessageContext` | corrélation |
| 2 | `error` | `common_pb.Error` | erreur applicative |
| 10 | `input_actions_encoded` | `InputActionsEncoded` | **trame lockstep** |
| 11 | `joined_game` | `JoinedGame` | réponse à `join_game` |
| 12 | `game_started` | `GameStarted` | départ de la simulation |
| 13 | `game_ended` | `GameEnded` | fin côté serveur |
| 14 | `left_game` | `LeftGame` | réponse à `leave_game` |
| 15 | `create_game_response` | `CreateGameResponse` | création (aussi via front) |
| 16 | `connect_response` | `ConnectResponse` (vide) | réponse à `connect_request` |
| 17 | `end_of_game_response` | `common_pb.EndOfGameResponse` | progression/notes |
| 18 | `ai_assignment_notification` | `AIPlayerAssignmentNotification` | désigne l'hôte IA |
| 19 | `disconnect_notification` | `common_pb.DisconnectNotification` | déconnexion |

`GameEnded` et `DisconnectNotification` ne sont **jamais émis** par FrontEmu ;
cela ne prouve pas que le vrai serveur ne les utilise pas. Un serveur de test
peut les ignorer, un serveur complet doit au moins savoir les décoder.

---

## 3. Ouverture de la connexion de partie

### 3.1 Séquence

```text
front → client : GameConnectionInfo (adresse, port, game_handle)
client → jeu   : connect_request
jeu → client   : connect_response
client → jeu   : join_game
jeu → client   : joined_game { game_data_encoded = gzip(GameData) }
client → jeu   : ready_to_play
jeu → client   : game_started
jeu → client   : input_actions_encoded (frame 0, 1, 2, …)
```

L'ordre `connect_request` → `join_game` est observé dans FrontEmu et dans les
journaux. Le client tolère que `connect_response` et `joined_game` arrivent
dans le même lot ; il ne faut pas pour autant envoyer `joined_game` avant
`connect_request`.

### 3.2 `ConnectRequest`

| Tag | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `player_handle` | `common_pb.PlayerGameHandle` | identité de partie |
| 2 | `client_config` | `common_pb.ClientConfig` | même structure qu'au login |
| 3 | `steam_auth_ticket` | `bytes` | **optionnel** ; absent en debug |
| 4 | `country` | `common_pb.Country` | pays |
| 5 | `front_session_handle` | `common_pb.PlayerSessionHandle` | session rendue au login |
| 6 | `front_handle` | `common_pb.ServiceHandle` | handle du front |
| 7 | `ai_player_conn_info` | `AIPlayerConnectInfo` | présent pour l'hôte IA |
| 8 | `practice_vs_ai_init` | `common_pb.PracticeVsAIInitiation` | partie d'entraînement |

`PlayerGameHandle` :

```proto
message PlayerGameHandle {
  PlayerHandleWithName player_handle_with_name = 1;
  uint32 ai_profile_id = 2;      // non nul => joueur IA
}
```

`ConnectRequest.front_handle` et `front_session_handle` viennent du
`LoginResponse`. Un serveur qui les ignore peut fonctionner en solo, mais perd
la corrélation entre la session front et la session de partie. Les conserver
est nécessaire pour un serveur multi-utilisateurs.

### 3.3 Validation

FrontEmu journalise :

```text
connect_request : steam_id=... ticket=N octets front=... ai=...
```

Un serveur sécurisé doit, à ce stade :

1. vérifier que `front_session_handle.session_id` correspond à une session front
   ouverte et non expirée ;
2. vérifier que `player_handle` correspond au joueur de cette session ;
3. valider `steam_auth_ticket` s'il est présent (voir
   [`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md)) ;
4. refuser un `ai_player_conn_info` dont `host_client_player_handle` n'est pas
   un joueur autorisé à héberger l'IA ;
5. répondre `error` + `ERROR_GENERAL_FAILURE` plutôt que fermer le flux pour
   une erreur métier.

### 3.4 `ConnectResponse`

Message vide. Sa seule fonction est d'accuser réception. Le client peut
poursuivre sans lui, mais l'envoyer rend le diagnostic plus clair.

---

## 4. `join_game` et `joined_game`

### 4.1 `JoinGame`

| Tag | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `game_handle` | `common_pb.GameHandle` | `game_name` |
| 2 | `spectator` | `bool` | mode spectateur |
| 3 | `current_game_frame` | `sint32` | `-1` pour une nouvelle partie |
| 4 | `reconnecting` | `bool` | reprise |
| 5 | `spectate_player_handle` | `common_pb.PlayerHandle` | cible |
| 6 | `spectate_player_is_friend` | `bool` | UI |

Le journal client montre :

```text
JoinGame Attempt: { "address": "...", "port": ..., ... },
  isSpectator: False, isReconnect: False, frame: -1
```

`GameServerIntegration.JoinGame` construit le message
(`ProtocolUtil.BuildJoinGame`, `0x183DCCBE0`) et borne les tentatives à
`MaxJoinGameAttempts = 3`.

### 4.2 `JoinedGame`

| Tag | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `game_handle` | `common_pb.GameHandle` | repris du `JoinGame` |
| 2 | `player_handle` | `common_pb.PlayerGameHandle` | identité confirmée |
| 3 | `server_state` | `GameInstanceState` | `0` = `WAITING_TO_START` |
| 4 | `game_data_encoded` | `bytes` | **gzip(GameData)** |
| 5 | `spectator` | `bool` | |
| 6 | `game_connection_info` | `GameConnectionInfo` | adresse/port confirmés |
| 8 | `input_actions_encoded` | `bytes` | historique éventuel |
| 9 | `reconnected` | `bool` | |

`GameInstanceState` (`game_types_pb.proto`) :

| Valeur | Nom | Sens |
|---:|---|---|
| 0 | `WAITING_TO_START` | avant la frame 0 |
| 1 | `SIMULATING` | en cours |
| 2 | `PAUSED` | pause |
| 3 | `FINISHED` | terminé |

### 4.3 `game_data_encoded`

C'est **la** source de configuration de la partie. Le client n'a pas de
`GameData` local : sans ce champ, il ne peut pas simuler.

```text
JoinedGame.game_data_encoded
  = gzip( GameData.SerializeToString() )
```

`GameData` :

```proto
message GameData {
  GameConfig game_config = 1;
  repeated InputAction initial_actions = 2;
}
```

`GameConfig` (champs utiles) :

| Tag | Champ | Notes |
|---:|---|---|
| 1 | `entities` | définitions d'entités |
| 2 | `armies` | armées et joueurs |
| 3 | `global` | règles globales (ressources, durée, etc.) |
| 4 | `map` | carte, cellules, alliances |
| 5 | `modifiers` | |
| 10 | `abilities` | |
| 31 | `server_port_number` | |
| 32 | `version_config` | API jeu |
| 33 | `version_build` | build |
| 34 | `dll_profile` | |
| 36 | `game_mode` | `MODE_*` |
| 37 | `is_custom_game` | |
| 38 | `rng_seed_value` | graine |

`ArmyConfig` :

```proto
message ArmyConfig {
  uint32 army_id = 1;
  repeated PlayerGameHandle players = 2;
  Deck deck = 3;
  uint32 alliance_id = 4;
  uint32 banner_id = 5;
  uint32 portrait_id = 6;
  ArmyModifiers modifiers = 7;
}
```

Un joueur IA est reconnaissable à `PlayerGameHandle.ai_profile_id != 0`.

### 4.4 D'où vient le `GameData`

FrontEmu ne le génère pas : il part d'un **replay local** `.rep`, qui contient
un `GameData` complet (entités, carte, actions initiales), puis :

- choisit un témoin selon le nombre d'armées (1v1 = 2, 2v2 = 4) ;
- fusionne avec la configuration locale du client si le replay vient d'un autre
  build, pour ne pas référencer des unités inconnues ;
- remplit les armées avec les decks des joueurs ;
- applique les overrides FTUE pour les modes `MODE_FTUE` et
  `MODE_TEMP_FTUE_TUTORIAL2`.

Conséquence pour un serveur : il faut soit disposer d'un `GameData` valide,
soit accepter que le client ne puisse pas jouer. Un `GameData` vide ne
fonctionne pas : `game_config.global` nul provoque une
`NullReferenceException` dans `GlobalConfig.FromProto`.

### 4.5 `JoinedGame.input_actions_encoded`

Le champ existe (tag 8). FrontEmu ne le remplit pas. Un commentaire du code
indique qu'il serait gzippé, mais **aucun test récent ne le confirme** et le
chemin actif n'est pas exercé. Ne pas l'utiliser pour transmettre l'historique
initial : préférer `GameData.initial_actions` et les trames normales.

---

## 5. `ready_to_play` et `game_started`

### 5.1 `ReadyToPlay`

Message vide. Le client le envoie quand il a fini de charger la carte et les
prefabs. Le serveur ne doit pas démarrer avant.

### 5.2 `GameStarted`

```proto
message GameStarted {
  common_pb.GameHandle game_handle = 1;
  GameInstanceState server_state = 2;   // 1 = SIMULATING
}
```

FrontEmu envoie `server_state = 1`. Le client démarre alors sa simulation
locale et attend les trames.

### 5.3 Conditions de démarrage

FrontEmu attend :

- tous les joueurs humains attendus, prêts ;
- tous les hôtes IA attendus, prêts (avec une grâce configurable
  `ai_grace_ms`) ;
- un délai optionnel `start_delay_ms` pour le préchargement client.

Un serveur qui démarre trop tôt provoque :

- des unités sans modèle côté joueur ;
- des objectifs de tutoriel déjà validés ;
- un plantage de l'IA dont le profil n'est pas encore résolu.

Un serveur qui attend indéfiniment un hôte IA absent bloque le client sur
l'écran de chargement. Prévoir un timeout et un rattrapage.

---

## 6. Boucle lockstep

### 6.1 Principe

Le serveur ne simule pas : il **diffuse** les entrées de tous les participants
à tous les participants, frame par frame. Chaque client simule localement.

```text
toutes les 50 ms (20 fps) :
  frame = n
  pour chaque session prête :
    actions = actions en attente de cette session
  InputActions {
    game_frame = n
    debug_frames_per_second = 20
    debug_game_time_step_ms = 50
    debug_game_speed = 1.0
    player_input_actions = [ { player_handle, actions } ]
  }
  envoyer input_actions_encoded.input_actions = protobuf brut à toutes les sessions
```

`DefaultSimTickRate = 20` est aussi une constante du client
(`GameServerIntegration`), ce qui confirme le pas de 50 ms.

### 6.2 `InputActions`

| Tag | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `game_frame` | `int32` | numéro de frame |
| 2 | `debug_frames_per_second` | `int32` | 20 |
| 3 | `debug_game_time_step_ms` | `int32` | 50 |
| 4 | `debug_game_speed` | `float` | **doit valoir 1.0** |
| 5 | `debug_system_checksum_mismatches` | repeated `bool` | diagnostic |
| 6 | `player_input_actions` | repeated `InputActionsByPlayer` | entrées |
| 7 | `spectator_count` | `int32` | |

`InputActionsByPlayer` :

```proto
message InputActionsByPlayer {
  common_pb.PlayerGameHandle player_handle = 1;
  repeated InputAction actions = 2;
  repeated int32 debug_client_frame_markers = 3;
}
```

### 6.3 Piège `debug_game_speed`

Le client lit `debug_game_speed` à **chaque** trame et poste un
`GameSpeedChangedSignal` si la valeur diffère de la précédente. Un champ absent
vaut `0` : la première trame met la vitesse de présentation à zéro, et comme
les suivantes valent aussi zéro, plus aucun signal n'est posté. Résultat : pod
d'atterrissage et animations de spawn figés pendant tout le match.

**Toujours envoyer `debug_game_speed = 1.0`.**

### 6.4 `InputActionsEncoded.input_actions`

Dans le flux de frames, ce champ contient un `InputActions` **protobuf brut**,
pas du gzip. Le client fait `InputActions.Parser.ParseFrom`.

Avec du gzip, le client lève :

```text
Protocol message contained a tag with an invalid wire type
```

Le gzip ne concerne que `JoinedGame.game_data_encoded` (et, historiquement,
peut-être `JoinedGame.input_actions_encoded`, non exercé).

### 6.5 Taille et rythme

- 20 trames/s, 50 ms de pas ;
- une trame même vide est nécessaire pour faire avancer la simulation ;
- le client ne renvoie pas d'accusé de réception de trame ;
- le serveur doit conserver un historique des trames pour rattraper une session
  tardive (hôte IA, reconnexion).

---

## 7. Entrées du client

### 7.1 `PlayerInput`

| Tag | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `actions` | repeated `InputAction` | actions de la frame |
| 2 | `debug_client_frame_marker` | `int32` | marqueur de rendu |
| 3 | `debug_client_game_frame` | `int32` | frame client |
| 4 | `debug_system_checksums` | repeated `uint64` | checksums par système |

Le serveur ne doit pas rejouer les actions : il les stocke pour la frame
suivante et les rediffuse.

### 7.2 `InputAction`

`InputAction` est un `oneof` :

| Tag | Champ | Type |
|---:|---|---|
| 1 | `execute_command` | `ExecuteCommand` |
| 2 | `create_entity` | `CreateEntityAction` |
| 3 | `join_army` | `JoinArmyAction` |
| 4 | `debug_command` | `DebugCommand` |
| 5 | `ui_command` | `UICommand` |

Le contenu des commandes est un contrat client/simulation : un serveur miroir
n'a pas besoin de l'interpréter, seulement de le relayer. Un serveur
autoritaire, lui, doit le valider (voir
[`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md)).

### 7.3 Checksums

`PlayerInput.debug_system_checksums` et
`InputActions.debug_system_checksum_mismatches` servent à détecter une
désynchronisation. FrontEmu les journalise mais ne les compare pas. Un serveur
de production devrait :

- conserver le checksum de référence par frame ;
- signaler un mismatch ;
- éventuellement exclure ou resynchroniser le client fautif.

---

## 8. Fin de partie

### 8.1 `EndOfGameRequest`

| Tag | Champ | Type |
|---:|---|---|
| 1 | `winning_alliance_id` | `uint32` |
| 2 | `final_checksum` | `uint64` |
| 3 | `frame_game_ended` | `uint32` |
| 4 | `game_handle` | `GameHandle` |
| 5 | `build_version` | `VersionBuild` |
| 6 | `players` | repeated `GamePlayerInfo` |
| 7 | `update_rating` | `bool` |
| 8 | `game_length` | `uint32` |
| 9 | `region` | `Region` |
| 10 | `game_mode` | `GameMode` |
| 11 | `game_start_time_s` | `int64` |
| 12 | `game_end_time_s` | `int64` |
| 13 | `game_stats` | `GameStatTracker` |
| 14 | `game_analytics_stats` | `GameAnalyticsStatTracker` |
| 15 | `client_stats` | `ClientStatTracker` |
| 16 | `ms_per_frame` | `uint32` |
| 17 | `is_sudden_death` | `bool` |
| 18 | `was_zombie_game` | `bool` |

### 8.2 `EndOfGameResponse`

| Tag | Champ | Type |
|---:|---|---|
| 1 | `progression` | `PlayerProgression` |
| 2 | `new_rewards` | repeated `GrantedNewReward` |
| 3 | `feature_flags` | `uint64` |
| 4 | `player_ratings` | repeated `MatchmakingRating` |
| 5 | `game_mode` | `GameMode` |
| 6 | `winning_alliance_id` | `uint32` |

Le client applique cette réponse en revenant au menu
(`AccountService.HandleProgressionUpdate`, `HandleNewRewards`). Si le serveur
renvoie une réponse vide, la progression et le rang repartent de zéro après
chaque partie.

FrontEmu renvoie l'état complet construit au login. C'est la stratégie
recommandée pour un serveur de test.

### 8.3 `leave_game` / `left_game`

`LeaveGame` est vide. `LeftGame` reprend `game_handle` et `player_handle`. Le
serveur peut le renvoyer pour accuser réception, puis retirer la session de la
boucle.

### 8.4 `game_ended`

`GameEnded` existe mais FrontEmu ne l'envoie pas : c'est le client qui signale
la fin via `end_of_game_request`. Un serveur qui veut terminer une partie
autoritairement peut envoyer `game_ended` avec `server_state = FINISHED` ;
le comportement exact du client sur ce message n'est pas prouvé.

---

## 9. Hôte IA

### 9.1 Principe

Le serveur ne simule pas l'IA. Il **désigne un client hôte** :

```text
serveur → client humain : ai_assignment_notification
client humain → serveur : nouvelle GameConnection
client → serveur : connect_request { ai_player_conn_info { host_client_player_handle, sequence_id } }
client → serveur : join_game / ready_to_play
client → serveur : player_input (actions de l'IA)
```

`AIPlayerAssignmentNotification` :

```proto
message AIPlayerAssignmentNotification {
  common_pb.PlayerGameHandle ai_player_game_handle = 1;
  ...
}
```

Le champ exact au-delà de `ai_player_game_handle` est dans
`game_messages_pb.proto` ; le client s'en sert pour choisir le profil IA et
l'armée.

### 9.2 Délai de 40 s

Le client hôte IA abandonne s'il ne reçoit pas la frame 0 dans les 40 s
(`AIPlayerProcess.TimeOut` → `DestroyAI`). Un joueur qui reste plus de 40 s sur
l'écran de briefing perd son IA. Il faut donc :

- envoyer l'assignation au bon moment (juste avant le démarrage) ;
- ou renvoyer une assignation si elle a expiré.

### 9.3 Rattrapage

Une session qui se connecte après le démarrage doit recevoir :

1. `game_started` ;
2. toutes les trames `0..frame-1` ;
3. puis les trames en direct.

Sans ce rattrapage, l'hôte IA démarre à la frame courante et rate les actions
scriptées du début (par exemple les `create_entity` du tutoriel).

Ne pas rejouer l'historique à une session qui l'a déjà reçu : cela la
désynchronise.

---

## 10. Reconnexion

Le client envoie `join_game` avec :

- `reconnecting = true` ;
- `current_game_frame = <frame locale>`.

`JoinedGame.reconnected = true` et `server_state` indiquent l'état. Le serveur
doit alors envoyer l'historique des trames manquantes, pas seulement les
suivantes.

Points non prouvés :

- la politique de retry côté client (`MaxJoinGameAttempts = 3` est une
  constante, pas une preuve du comportement observé) ;
- le délai exact de grâce avant abandon d'une session déconnectée ;
- le comportement du client si `current_game_frame` est supérieur à la frame
  serveur.

Un serveur de test peut se contenter de refuser la reconnexion avec
`ERROR_GENERAL_FAILURE` et laisser le client revenir au menu.

---

## 11. `DiscoveryService`

```proto
service DiscoveryService {
  rpc DiscoveryConnection(stream discovery_pb.DiscoveryServerConsumer)
      returns (stream discovery_pb.DiscoveryClientConsumer);
}
```

| Enveloppe | Tag | Sous-message |
|---|---:|---|
| `DiscoveryServerConsumer` | 1 | `MessageContext` |
| `DiscoveryServerConsumer` | 4 | `GetEnvironmentsRequest` |
| `DiscoveryClientConsumer` | 1 | `MessageContext` |
| `DiscoveryClientConsumer` | 4 | `GetEnvironmentsResponse` |

`GetEnvironmentsResponse.environments` (tag 1) est une liste de
`common_pb.EnvironmentConfig`.

**Le client retail ne référence pas `DiscoveryServiceClient`** dans le code
managé analysé. FrontEmu l'expose pour compatibilité, mais ni le menu ni la
partie n'en dépendent. Un serveur peut l'omettre ; s'il l'implémente, il doit
répondre sur le même port et renvoyer une liste cohérente, sans attendre que
cela remplace la configuration locale.

Voir [`02_configuration_et_decouverte.md`](02_configuration_et_decouverte.md)
pour les environnements et `get_filtered_environments`.

---

## 12. Recette minimale d'une partie

### 12.1 Côté front

1. répondre au login avec un `front_handle` et un `front_session_handle` ;
2. répondre à `create_game_request` avec un `GameConnectionInfo` joignable ;
3. éventuellement répondre à `join_matchmaking_queue` avec
   `matchmaking_game_found_notification`.

### 12.2 Côté jeu

```python
def on_game_message(msg, session):
    if msg.HasField("connect_request"):
        session.player = msg.connect_request.player_handle
        session.front_session = msg.connect_request.front_session_handle
        # valider la session et le ticket ici
        send(game_pb.GameClientConsumer(connect_response=game_pb.ConnectResponse()))

    elif msg.HasField("join_game"):
        jg = game_pb.JoinedGame()
        jg.game_handle.CopyFrom(msg.join_game.game_handle)
        jg.player_handle.CopyFrom(session.player)
        jg.server_state = 0                       # WAITING_TO_START
        jg.game_data_encoded = gzip.compress(game_data.SerializeToString())
        jg.game_connection_info.CopyFrom(connection_info)
        send(game_pb.GameClientConsumer(joined_game=jg))

    elif msg.HasField("ready_to_play"):
        session.ready = True
        if all_ready():
            for s in sessions:
                gs = game_pb.GameStarted(
                    game_handle=game_handle,
                    server_state=1,               # SIMULATING
                )
                s.send(game_pb.GameClientConsumer(game_started=gs))
            start_frame_loop()

    elif msg.HasField("player_input"):
        session.pending.extend(msg.player_input.actions)

    elif msg.HasField("end_of_game_request"):
        send(game_pb.GameClientConsumer(
            end_of_game_response=build_end_of_game_response(msg.end_of_game_request),
        ))
```

### 12.3 Boucle de frames

```python
frame = 0
while running:
    ia = game_pb.InputActions(
        game_frame=frame,
        debug_frames_per_second=20,
        debug_game_time_step_ms=50,
        debug_game_speed=1.0,
    )
    for s in ready_sessions:
        if s.pending:
            byp = ia.player_input_actions.add()
            byp.player_handle.CopyFrom(s.player)
            byp.actions.extend(s.pending)
            s.pending.clear()
    raw = ia.SerializeToString()
    for s in ready_sessions:
        send(game_pb.GameClientConsumer(
            input_actions_encoded=game_pb.InputActionsEncoded(input_actions=raw),
        ))
    frame += 1
    time.sleep(0.05)
```

### 12.4 Critères d'acceptation

| Critère | Observation attendue |
|---|---|
| connexion jeu | `Connecting to: ... Service: game` |
| join réussi | `SucceededToJoinGame` / chargement de la carte |
| simulation démarre | `game_started` reçu, unités animées |
| pas de gel visuel | `debug_game_speed = 1.0` |
| entrées visibles | les unités bougent des deux côtés |
| fin de partie | écran de résultat, progression conservée |

---

## 13. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| `game_data_encoded` absent | écran de chargement infini, crash `GlobalConfig` | fournir un `GameData` complet |
| `GameData` non gzippé | erreur de parsing | `gzip.compress` |
| `input_actions_encoded` gzippé | `invalid wire type` | envoyer le protobuf brut |
| `debug_game_speed` absent | animations figées, time scale 0 | envoyer `1.0` |
| démarrer avant `ready_to_play` | unités sans modèle, tutoriel cassé | attendre tous les prêts |
| attendre indéfiniment l'IA | blocage au chargement | timeout + rattrapage |
| historique rejoué deux fois | désynchronisation | suivre l'état `started` de chaque session |
| `game_handle` différent entre front et jeu | join refusé | réutiliser le même `game_name` |
| `player_handle` non copié | unités sans propriétaire | renvoyer l'identité du `connect_request` |
| pas de `left_game` | session zombie dans la boucle | retirer la session à la fermeture |

---

## 14. Limites

- La structure complète de `GameData` (entités, abilities, map) n'est pas
  documentée champ par champ ici : elle appartient à la simulation et à
  [`../RGame/05_partie_simulation_et_gameplay.md`](../RGame/05_partie_simulation_et_gameplay.md).
- Le comportement du client sur `game_ended` et `disconnect_notification` n'est
  pas prouvé : FrontEmu ne les envoie pas.
- La politique de reconnexion et de checksum n'est pas implémentée par
  FrontEmu ; elle est décrite comme exigence, pas comme comportement observé.
- `JoinedGame.input_actions_encoded` n'est pas exercé ; ne pas s'appuyer dessus.
- Le contrat de `DiscoveryService` est documenté pour compatibilité, pas parce
  que le client retail l'utilise.
- Les tests multi-clients existants (`smoke_lan.log`) utilisent des identités
  imposées par le serveur ; ils ne valident pas deux comptes Steam réels.
