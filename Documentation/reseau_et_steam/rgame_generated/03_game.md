# 03 — Jeu : les 18 cas du flux `GameConnection`

**Rôle** : documenter le contrat complet du service de partie : ouverture,
authentification de session, `join_game`, remise du `GameData`, démarrage,
boucle lockstep, entrées, checksums, fin de partie, hôte IA et reconnexion.

**Preuves** : `GamePb/GameServerConsumer.cs` (8 cas de charge utile),
`GamePb/GameClientConsumer.cs` (10 cas), les 127 messages `GamePb`,
`game_pb.recovered.proto`, `game_messages_pb.recovered.proto`,
`common_data_pb.recovered.proto`, `05_contrats_game_et_discovery.md` et les
journaux d'exécution de FrontEmu.

**Annexe exhaustive** : [`annexes/GamePb.md`](annexes/GamePb.md) (127 messages,
10 énumérations).

---

## 1. Forme du flux

```text
client → jeu : GameServerConsumer
jeu → client : GameClientConsumer
```

Les deux enveloppes ont `message_context = 1` ; `GameClientConsumer` ajoute
`error = 2`. Toute la charge utile commence à **10** et occupe un `oneof`.

| Enveloppe | Cas utiles | Plage | Remarque |
|---|---:|---|---|
| `GameServerConsumer` | 8 | 10–17 | pas de champ `error` |
| `GameClientConsumer` | 10 | 10–19 | `error` pour les refus métier |

Le client peut ouvrir **plusieurs** `GameConnection` en parallèle : une pour
lui, une ou plusieurs pour les hôtes IA. Le flux n'a pas de deadline et reste
ouvert pendant toute la partie.

Le chemin HTTP/2 est `/game_pb.GameService/GameConnection`. Le client ne le
contacte qu'après avoir reçu un `GameConnectionInfo` du front.

## 2. Table de routage complète

### 2.1 Client → serveur (`GameServerConsumer`)

| # | Cas | Type | Réponse attendue | Rôle |
|---:|---|---|---|---|
| 1 | `message_context` | `MessageContext` | — | corrélation |
| 10 | `join_game` | `JoinGame` | `joined_game` (11) | **première étape après `connect_request`** |
| 11 | `end_game` | `EndGame` (vide) | `game_ended` (13) | fin demandée |
| 12 | `leave_game` | `LeaveGame` (vide) | `left_game` (14) | quitter |
| 13 | `player_input` | `PlayerInput` | — | entrées de la frame |
| 14 | `debug_change_game_instance_speed` | `DebugChangeGameInstanceSpeed` | — | debug de vitesse |
| 15 | `ready_to_play` | `ReadyToPlay` (vide) | `game_started` (12) | prêt pour la frame 0 |
| 16 | `connect_request` | `ConnectRequest` | `connect_response` (16) | **authentification de partie** |
| 17 | `end_of_game_request` | `common_pb.EndOfGameRequest` | `end_of_game_response` (17) | résultat et progression |

### 2.2 Serveur → client (`GameClientConsumer`)

| # | Cas | Type | Déclencheur | Rôle |
|---:|---|---|---|---|
| 1 | `message_context` | `MessageContext` | — | corrélation |
| 2 | `error` | `Error` (enum) | — | refus métier |
| 10 | `input_actions_encoded` | `InputActionsEncoded` | boucle | **trame lockstep** |
| 11 | `joined_game` | `JoinedGame` | cas 10 | configuration de la partie |
| 12 | `game_started` | `GameStarted` | cas 15 | démarrage |
| 13 | `game_ended` | `GameEnded` | fin serveur | fin autoritaire |
| 14 | `left_game` | `LeftGame` | cas 12 | accusé de sortie |
| 15 | `create_game_response` | `CreateGameResponse` | création | adresse de partie |
| 16 | `connect_response` | `ConnectResponse` (vide) | cas 16 | accusé d'authentification |
| 17 | `end_of_game_response` | `common_pb.EndOfGameResponse` | cas 17 | progression et notes |
| 18 | `ai_assignment_notification` | `AIPlayerAssignmentNotification` | hôte IA | désignation |
| 19 | `disconnect_notification` | `common_pb.DisconnectNotification` | serveur | fermeture de session |

`GameEnded` et `DisconnectNotification` ne sont **pas émis par FrontEmu** :
leur existence est prouvée par le contrat, leur comportement client ne l'est
pas. Un serveur de production doit au moins savoir les décoder.

## 3. Ouverture et authentification

### 3.1 Séquence observée

```text
front → client : GameConnectionInfo { address, port, game_handle }
client → jeu   : connect_request
jeu → client   : connect_response
client → jeu   : join_game
jeu → client   : joined_game { game_data_encoded = gzip(GameData) }
client → jeu   : ready_to_play
jeu → client   : game_started { server_state = SIMULATING }
jeu → client   : input_actions_encoded (frame 0, 1, 2, …)
```

Le client tolère que `connect_response` et `joined_game` arrivent dans le même
lot, mais pas un `joined_game` avant `connect_request`. Le `game_handle` doit
être **le même** que celui du front ; un changement de `game_name` fait
échouer le join.

### 3.2 `ConnectRequest` (8 champs)

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `player_handle` | `common_pb.PlayerGameHandle` | identité de partie |
| 2 | `client_config` | `common_pb.ClientConfig` | versions, locale, device |
| 3 | `steam_auth_ticket` | `bytes` | optionnel ; absent en debug |
| 4 | `country` | `common_pb.Country` | pays |
| 5 | `front_session_handle` | `common_pb.PlayerSessionHandle` | session rendue au login |
| 6 | `front_handle` | `common_pb.ServiceHandle` | handle du front |
| 7 | `ai_player_conn_info` | `AIPlayerConnectInfo` | présent pour un hôte IA |
| 8 | `practice_vs_ai_init` | `common_pb.PracticeVsAIInitiation` | enum, pas un message |

`PlayerGameHandle` :

```proto
message PlayerGameHandle {
  PlayerHandleWithName player_handle_with_name = 1; // pseudo + steam_id
  uint32 ai_profile_id = 2;                         // non nul => IA
}
```

`PracticeVsAIInitiation` : `None = 0`, `InitiatedFromMainScreenUi = 1`,
`InitiatedFromDeckEditScreenUi = 2`.

### 3.3 Validation recommandée

1. Vérifier `front_session_handle.session_id` contre une session front ouverte.
2. Vérifier que `player_handle` correspond au joueur de cette session.
3. Valider `steam_auth_ticket` s'il est présent.
4. Refuser un `ai_player_conn_info` dont l'hôte n'est pas autorisé.
5. Répondre `error = GeneralFailure` plutôt que fermer le flux pour une erreur
   métier.

`ConnectResponse` est vide : il ne porte aucun état. Sans lui, le client peut
poursuivre, mais le diagnostic est moins clair.

## 4. `join_game` et `joined_game`

### 4.1 `JoinGame` (6 champs)

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `game_handle` | `common_pb.GameHandle` | `game_name` |
| 2 | `spectator` | `bool` | mode spectateur |
| 3 | `current_game_frame` | `sint32` | `-1` pour une nouvelle partie |
| 4 | `reconnecting` | `bool` | reprise |
| 5 | `spectate_player_handle` | `common_pb.PlayerHandle` | cible |
| 6 | `spectate_player_is_friend` | `bool` | UI |

`current_game_frame = -1` est la valeur observée pour un nouveau join. Le
client limite ses tentatives à `MaxJoinGameAttempts = 3`.

### 4.2 `JoinedGame` (8 champs, tags 1–6, 8–9)

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `game_handle` | `common_pb.GameHandle` | repris du `JoinGame` |
| 2 | `player_handle` | `common_pb.PlayerGameHandle` | identité confirmée |
| 3 | `server_state` | `GameInstanceState` | `0` = attente |
| 4 | `game_data_encoded` | `bytes` | **gzip(GameData)** |
| 5 | `spectator` | `bool` | |
| 6 | `game_connection_info` | `common_pb.GameConnectionInfo` | adresse/port confirmés |
| 8 | `input_actions_encoded` | `bytes` | historique éventuel, **non exercé** |
| 9 | `reconnected` | `bool` | reprise |

Le tag 7 n'existe pas. `GameInstanceState` :

| Valeur | Nom | Sens |
|---:|---|---|
| 0 | `WaitingToStart` | avant la frame 0 |
| 1 | `Simulating` | en cours |
| 2 | `Paused` | pause |
| 3 | `Finished` | terminé |

### 4.3 `game_data_encoded`

C'est la **seule** source de configuration de la partie. Sans ce champ, le
client ne peut pas simuler.

```text
game_data_encoded = gzip( GameData.SerializeToString() )
```

`GameData` (2 champs) :

| # | Champ | Type |
|---:|---|---|
| 1 | `game_config` | `game_pb.GameConfig` |
| 2 | `initial_actions` | `repeated game_pb.InputAction` |

Un `GameData` vide ne fonctionne pas : `game_config.global` nul provoque une
`NullReferenceException` dans `GlobalConfig.FromProto`.

### 4.4 `GameConfig` (18 champs)

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `entities` | repeated `EntityConfig` | définitions d'unités et bâtiments |
| 2 | `armies` | repeated `ArmyConfig` | joueurs, decks, alliances |
| 3 | `global` | `GlobalConfig` | règles globales |
| 4 | `map` | `MapConfig` | carte et cellules |
| 5 | `modifiers` | repeated `ModifierConfig` | buffs et malus |
| 6 | `label_table` | repeated `EntityLabel` | table des labels |
| 7 | `attack_modifiers` | repeated `AttackModifierConfig` | filtres de dégâts |
| 8 | `status_effects` | repeated `StatusEffectConfig` | effets de statut |
| 9 | `target_priority_filters` | repeated `TargetPriorityFilterConfig` | priorité de cible |
| 10 | `abilities` | repeated `AbilityConfig` | capacités |
| 31 | `server_port_number` | `int32` | port de partie |
| 32 | `version_config` | `VersionConfig` | version d'API jeu |
| 33 | `version_build` | `VersionBuild` | build |
| 34 | `dll_profile` | `DllProfile` | profil de DLL |
| 35 | `development_environment` | `bool` | debug |
| 36 | `game_mode` | `GameMode` | mode |
| 37 | `is_custom_game` | `bool` | partie custom |
| 38 | `rng_seed_value` | `uint64` | graine déterministe |

Les tags 11–30 sont libres. Les tags 31+ forment le bloc « métadonnées de
service » ; ne pas les déplacer.

`ArmyConfig` :

| # | Champ | Type |
|---:|---|---|
| 1 | `army_id` | `uint32` |
| 2 | `players` | repeated `PlayerGameHandle` |
| 3 | `deck` | `Deck` |
| 4 | `alliance_id` | `uint32` |
| 5 | `banner_id` | `uint32` |
| 6 | `portrait_id` | `uint32` |
| 7 | `modifiers` | `ArmyModifiers` |

`ArmyModifiers` : `resourcing_multiplier` (`int64`), `army_buffs` (repeated
`ModifierConfig`).

`GlobalConfig` a 50 champs (ressources de départ, supply, durée, règles de
sudden death, cadences de ping/spray/emote, filtres de partie, etc.). Les
valeurs sont des **unités de simulation** (`int64`), pas des secondes
flottantes. La table complète est dans
[`annexes/GamePb.md`](annexes/GamePb.md#gamepb-globalconfig).

`EntityConfig` a 29 champs, dont `entity_type`, `supply_cost`, `abilities`,
`attributes`, `labels`, `upgrades`, `hardpoints`, `resource_cost`,
`prerequisite`, `charges`, `attack_config`, `cast_type`, `placement_radius`.
Les champs 3 et 19 n'existent pas.

`MapConfig` : `asset_runtime_key`, `display_name`, `check_sum`,
`cell_data` (bytes), `alliances` (repeated `common_pb.Alliance`). Le tag 4
n'existe pas.

### 4.5 D'où vient le `GameData`

FrontEmu ne le génère pas : il part d'un replay local `.rep`, qui contient un
`GameData` complet, puis :

- choisit un témoin selon le nombre d'armées (1v1 = 2, 2v2 = 4) ;
- fusionne avec la configuration locale si le replay vient d'un autre build ;
- remplit les armées avec les decks des joueurs ;
- applique les overrides FTUE pour `ModeFtue` et `ModeTempFtueTutorial2`.

Un serveur qui n'a pas de `GameData` valide ne peut pas faire jouer le client.
Un `GameData` partiel (global absent, carte absente, entités manquantes) produit
un chargement infini ou un crash.

### 4.6 `JoinedGame.input_actions_encoded`

Le champ 8 existe, mais FrontEmu ne le remplit pas. Un commentaire historique
évoque du gzip ; **aucun test récent ne le confirme**. Ne pas l'utiliser pour
transmettre l'historique : préférer `GameData.initial_actions` et les trames
normales.

## 5. Démarrage

`ReadyToPlay` est vide. Le client l'envoie quand la carte, les prefabs et les
ressources sont chargés.

`GameStarted` :

| # | Champ | Type |
|---:|---|---|
| 1 | `game_handle` | `GameHandle` |
| 2 | `server_state` | `GameInstanceState` |

FrontEmu envoie `server_state = 1` (`Simulating`). Le client démarre alors sa
simulation et attend les trames.

Conditions observées côté FrontEmu :

- tous les joueurs humains attendus sont prêts ;
- tous les hôtes IA attendus sont prêts (grâce configurable `ai_grace_ms`) ;
- un délai optionnel `start_delay_ms` peut être ajouté.

Démarrer trop tôt produit des unités sans modèle, des objectifs de tutoriel
déjà validés ou un crash de l'IA dont le profil n'est pas résolu. Attendre
indéfiniment un hôte IA absent bloque le chargement : prévoir un timeout.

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
  envoyer input_actions_encoded.input_actions = protobuf brut
```

`DefaultSimTickRate = 20` est une constante du client. Une trame vide est
nécessaire pour faire avancer la simulation.

### 6.2 `InputActions` (7 champs)

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `game_frame` | `int32` | numéro de frame |
| 2 | `debug_frames_per_second` | `int32` | 20 |
| 3 | `debug_game_time_step_ms` | `int32` | 50 |
| 4 | `debug_game_speed` | `float` | **doit valoir 1.0** |
| 5 | `debug_system_checksum_mismatches` | repeated `bool` | diagnostic |
| 6 | `player_input_actions` | repeated `InputActionsByPlayer` | entrées |
| 7 | `spectator_count` | `int32` | spectateurs |

`InputActionsByPlayer` :

| # | Champ | Type |
|---:|---|---|
| 1 | `player_handle` | `PlayerGameHandle` |
| 2 | `actions` | repeated `InputAction` |
| 3 | `debug_client_frame_markers` | repeated `int32` |

### 6.3 `InputActionsEncoded`

```proto
message InputActionsEncoded {
  bytes input_actions = 1;
}
```

Dans le flux de frames, `input_actions` contient un `InputActions` **protobuf
brut**, pas du gzip. Le client fait `InputActions.Parser.ParseFrom`. Avec du
gzip, il lève :

```text
Protocol message contained a tag with an invalid wire type
```

Le gzip ne concerne que `JoinedGame.game_data_encoded` (et peut-être
`JoinedGame.input_actions_encoded`, non exercé).

### 6.4 Piège `debug_game_speed`

Le client lit `debug_game_speed` à **chaque** trame et poste un
`GameSpeedChangedSignal` si la valeur diffère de la précédente. Un champ absent
vaut `0` : la première trame met la vitesse de présentation à zéro, et comme
les suivantes valent aussi zéro, plus aucun signal n'est posté. Les animations
de spawn et de pod restent figées pendant tout le match.

**Toujours envoyer `debug_game_speed = 1.0`.**

### 6.5 Rythme et historique

- 20 trames/s, pas de 50 ms ;
- le client n'accuse pas réception d'une trame ;
- le serveur doit conserver les trames pour rattraper une session tardive
  (hôte IA, reconnexion) ;
- ne pas rejouer deux fois l'historique à une session qui l'a déjà reçu : cela
  la désynchronise.

## 7. Entrées du client

### 7.1 `PlayerInput` (4 champs)

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `actions` | repeated `InputAction` | actions de la frame |
| 2 | `debug_client_frame_marker` | `int32` | marqueur de rendu |
| 3 | `debug_client_game_frame` | `int32` | frame client |
| 4 | `debug_system_checksums` | repeated `uint64` | checksums par système |

Le serveur ne rejoue pas les actions : il les stocke pour la frame suivante et
les rediffuse.

### 7.2 `InputAction` (oneof de 5 cas)

| # | Cas | Type |
|---:|---|---|
| 1 | `execute_command` | `ExecuteCommand` |
| 2 | `create_entity` | `CreateEntityAction` |
| 3 | `join_army` | `JoinArmyAction` |
| 4 | `debug_command` | `DebugCommand` |
| 5 | `ui_command` | `UICommand` |

`ExecuteCommand` : `entity_type_data` (repeated), `queued` (bool),
`command_data` (`CommandData`). `CommandData` est un `oneof` :
`instant_command_data` (1), `target_unit_command_data` (2),
`target_ground_command_data` (3). `TargetUnitCommandData` porte
`target_entity_id`, `is_focus_fire`, `is_sticky_priority_target` ;
`TargetGroundCommandData` porte `position`.

`CreateEntityAction` : `entity_type`, `army_id`, `initial_position`,
`initial_rotation`, repeated `unit_setup_data`.

`JoinArmyAction` : `army_id`, `deck`, `banner_id`, `portrait_id`.

`UICommand` est un `oneof` : `ping_command` (1), `emote_command` (2),
`spray_command` (3), `camera_command` (4). `PingCommand` porte `location` et
`ping_id`; `EmoteCommand` porte `index`; `SprayCommand` et `CameraCommand`
portent `location`.

`DebugCommand` est un `oneof` de 9 cas :

| # | Cas | Type |
|---:|---|---|
| 1 | `modify_player_control` | `DebugModifyPlayerControlCommand` |
| 2 | `modify_damage` | `DebugModifyDamageCommand` |
| 3 | `modify_fog_of_war` | `DebugModifyFogOfWarCommand` |
| 4 | `kill_all_combat_unit` | `DebugKillAllCombatUnitCommand` |
| 5 | `add_resources` | `DebugAddResourceCommand` |
| 6 | `teleport` | `DebugTeleportCommand` |
| 7 | `kill_units` | `DebugKillUnitsCommand` |
| 8 | `update_game_config` | `DebugUpdateGameConfigCommand` |
| 9 | `change_army` | `DebugChangeArmyCommand` |

Un serveur miroir n'a pas besoin d'interpréter ces commandes : il les relaie.
Un serveur autoritaire doit les valider (army_id, entité, position, ressources).

### 7.3 Checksums

`PlayerInput.debug_system_checksums` et
`InputActions.debug_system_checksum_mismatches` servent à détecter une
désynchronisation. FrontEmu les journalise mais ne les compare pas.

Un serveur de production devrait :

- conserver le checksum de référence par frame ;
- signaler un mismatch ;
- exclure ou resynchroniser le client fautif.

Les checksums ne sont **pas** dans `InputActionsEncoded` : ils voyagent dans
`PlayerInput`, donc du client vers le serveur.

## 8. Vitesse et debug

`DebugChangeGameInstanceSpeed` :

| # | Champ | Type |
|---:|---|---|
| 1 | `frames_per_second` | `int32` |
| 2 | `game_speed` | `float` |

Ce message de debug ne remplace pas `InputActions.debug_game_speed` : le champ
de trame reste la source lue par la présentation.

## 9. Fin de partie

### 9.1 `EndOfGameRequest` (18 champs)

| # | Champ | Type | Notes |
|---:|---|---|---|
| 1 | `winning_alliance_id` | `uint32` | alliance gagnante |
| 2 | `final_checksum` | `uint64` | checksum final |
| 3 | `frame_game_ended` | `uint32` | frame de fin |
| 4 | `game_handle` | `GameHandle` | partie |
| 5 | `build_version` | `VersionBuild` | build |
| 6 | `players` | repeated `GamePlayerInfo` | résultats par joueur |
| 7 | `update_rating` | `bool` | mettre à jour le rang |
| 8 | `game_length` | `uint32` | durée |
| 9 | `region` | `Region` | région |
| 10 | `game_mode` | `GameMode` | mode |
| 11 | `game_start_time_s` | `int64` | début |
| 12 | `game_end_time_s` | `int64` | fin |
| 13 | `game_stats` | `GameStatTracker` | statistiques de jeu |
| 14 | `game_analytics_stats` | `GameAnalyticsStatTracker` | analytics |
| 15 | `client_stats` | `ClientStatTracker` | stats client |
| 16 | `ms_per_frame` | `uint32` | performance |
| 17 | `is_sudden_death` | `bool` | sudden death |
| 18 | `was_zombie_game` | `bool` | partie zombie |

`GamePlayerInfo` a 25 champs (tags 1–10, 16, 18–31). Il porte le deck,
l'alliance, l'armée, le rating, la progression, les flags, l'historique, les
infos IA, les récompenses et les champs BI. Les tags 11–15 et 17 ne sont pas
utilisés.

### 9.2 `EndOfGameResponse` (6 champs)

| # | Champ | Type |
|---:|---|---|
| 1 | `progression` | `PlayerProgression` |
| 2 | `new_rewards` | repeated `GrantedNewReward` |
| 3 | `feature_flags` | `uint64` |
| 4 | `player_ratings` | repeated `MatchmakingRating` |
| 5 | `game_mode` | `GameMode` |
| 6 | `winning_alliance_id` | `uint32` |

Le client applique cette réponse en revenant au menu. Une réponse vide fait
repartir la progression et le rang de zéro après chaque partie. FrontEmu
renvoie l'état complet construit au login : c'est la stratégie recommandée
pour un serveur de test.

### 9.3 `end_game`, `leave_game`, `game_ended`, `left_game`

- `EndGame` et `LeaveGame` sont vides.
- `LeftGame` reprend `game_handle`, `player_handle` et `server_state`.
- `GameEnded` reprend `game_handle` et `server_state` (`Finished`).
- `GameEnded` n'est pas émis par FrontEmu : c'est le client qui signale la fin
  via `end_of_game_request`. Un serveur peut terminer autoritairement avec
  `game_ended`, mais le comportement client n'est pas prouvé.

## 10. Hôte IA

### 10.1 Principe

Le serveur ne simule pas l'IA. Il **désigne un client hôte** :

```text
serveur → client humain : ai_assignment_notification
client humain → serveur : nouvelle GameConnection
client → serveur : connect_request { ai_player_conn_info { host_client_player_handle, sequence_id } }
client → serveur : join_game / ready_to_play
client → serveur : player_input (actions de l'IA)
```

`AIPlayerAssignmentNotification` (3 champs) :

| # | Champ | Type |
|---:|---|---|
| 1 | `ai_player_game_handle` | `PlayerGameHandle` |
| 2 | `army_id` | `uint32` |
| 3 | `sequence_id` | `uint32` |

`AIPlayerConnectInfo` (2 champs) : `host_client_player_handle`
(`PlayerGameHandle`) et `sequence_id` (`uint32`). Le `sequence_id` permet de
distinguer plusieurs IA et de rejeter une assignation périmée.

Un joueur IA est reconnaissable à `PlayerGameHandle.ai_profile_id != 0`.

### 10.2 Délai de 40 s

Le client hôte IA abandonne s'il ne reçoit pas la frame 0 dans les 40 s
(`AIPlayerProcess.TimeOut` → `DestroyAI`). Un joueur qui reste plus de 40 s sur
l'écran de briefing perd son IA. Il faut donc envoyer l'assignation juste avant
le démarrage, ou la renvoyer si elle a expiré.

### 10.3 Rattrapage

Une session qui se connecte après le démarrage doit recevoir :

1. `game_started` ;
2. toutes les trames `0..frame-1` ;
3. puis les trames en direct.

Sans ce rattrapage, l'hôte IA démarre à la frame courante et rate les actions
scriptées du début (par exemple les `create_entity` du tutoriel).

## 11. Reconnexion

Le client envoie `join_game` avec `reconnecting = true` et
`current_game_frame = <frame locale>`. `JoinedGame.reconnected = true` et
`server_state` indiquent l'état. Le serveur doit envoyer l'historique des
trames manquantes, pas seulement les suivantes.

Points non prouvés :

- la politique de retry côté client (`MaxJoinGameAttempts = 3` est une
  constante, pas une preuve du comportement observé) ;
- le délai exact de grâce avant abandon d'une session déconnectée ;
- le comportement du client si `current_game_frame` dépasse la frame serveur.

Un serveur de test peut refuser la reconnexion avec `error = GeneralFailure`
et laisser le client revenir au menu.

## 12. Création de partie

`CreateGameRequest` est partagé par le front, le matchmaking et le jeu :

| # | Champ | Type |
|---:|---|---|
| 2 | `game_data` | `GameData` |
| 3 | `region` | `Region` |
| 4 | `matchmaking_game` | `bool` |
| 5 | `game_mode` | `GameMode` |
| 6 | `game_config_parameters` | `GameConfigParameters` |
| 7 | `is_custom_game` | `bool` |
| 8 | `players_queued_together` | repeated `PlayersQueuedTogether` |
| 10 | `dynamic_game_data` | `DynamicGameConfig` |
| 11 | `matchmaking_context` | `MatchmakingContext` |

Le tag 1 n'existe pas. `CreateGameResponse` :

| # | Champ | Type |
|---:|---|---|
| 1 | `created_game` | `GameConnectionInfo` |
| 2 | `game_mode` | `GameMode` |

`CreateGameNotification` : `created_game` (1), `player_handle` (2).
`DynamicGameConfig` : repeated `army_config_overrides` (1).
`DynamicArmyConfig` : `army_config_overrides` (1), `use_current_player_deck` (2).

`GameConnectionInfo` :

| # | Champ | Type |
|---:|---|---|
| 1 | `address` | `string` |
| 2 | `port` | `int32` |
| 3 | `game_handle` | `GameHandle` |
| 4 | `spectate_target_handle` | `PlayerHandle` |
| 5 | `game_creation_time_unix_s` | `int64` |
| 6 | `is_spectator` | `bool` |

## 13. Matchmaking côté jeu

`JoinMatchmakingQueue` (5 champs) n'a **pas** de `player_handle` : l'identité
vient de la session du flux.

| # | Champ | Type |
|---:|---|---|
| 2 | `party_members` | repeated `MatchmakingPartyMember` |
| 3 | `time_joined_queue` | `int64` |
| 4 | `region` | `Region` |
| 5 | `game_mode` | `GameMode` |
| 6 | `game_config_parameters` | `GameConfigParameters` |

`JoinMatchmakingQueueAsParty` : `party_leader` (2), `game_mode` (3),
`game_config_parameters` (4). Le tag 1 n'existe pas.

Ces types sont utilisés par le front et le matchmaking ; le flux `Game` ne les
traite pas directement. Voir [`02_front.md`](02_front.md) §6.

## 14. `GetGameVersion`

`GetGameVersion` est vide ; `GetGameVersionResponse` porte
`game_version = 1` (`VersionConfig`). Ce couple appartient au service
`GameManagerInternalGame` (voir [`05_services_serveur_et_bi.md`](05_services_serveur_et_bi.md)),
pas au flux `GameConnection`.

## 15. Règles d'implémentation

1. **`connect_request` avant `join_game`** : le client envoie les deux, dans
   cet ordre.
2. **Réutiliser le `game_handle` du front** : ne pas en créer un nouveau.
3. **Gzipper uniquement `GameData`** : `InputActionsEncoded` est du protobuf
   brut.
4. **Toujours `debug_game_speed = 1.0`** dans chaque trame.
5. **Attendre tous les `ready_to_play`** avant `game_started`.
6. **Conserver l'historique des trames** pour l'IA et la reconnexion.
7. **Répondre `end_of_game_response` avec la progression complète**, sinon le
   client repart de zéro.
8. **Ne pas confondre `GameEnded` (serveur) et `end_of_game_request` (client)**.
9. **Le tag 1 de `CreateGameRequest` et `JoinMatchmakingQueue` n'existe pas** :
   ne pas l'inventer.
10. **Un `error` est un enum**, pas un message.

## 16. Pièges

| Piège | Symptôme | Correctif |
|---|---|---|
| `game_data_encoded` absent | chargement infini, crash `GlobalConfig` | fournir un `GameData` complet |
| `GameData` non gzippé | erreur de parsing | `gzip.compress` |
| `input_actions_encoded` gzippé | `invalid wire type` | envoyer le protobuf brut |
| `debug_game_speed` absent | animations figées, time scale 0 | envoyer `1.0` |
| démarrer avant `ready_to_play` | unités sans modèle, tutoriel cassé | attendre tous les prêts |
| attendre indéfiniment l'IA | blocage au chargement | timeout + rattrapage |
| historique rejoué deux fois | désynchronisation | suivre l'état de chaque session |
| `game_handle` différent du front | join refusé | réutiliser le même `game_name` |
| `player_handle` non copié | unités sans propriétaire | renvoyer l'identité du `connect_request` |
| pas de `left_game` | session zombie | retirer la session à la fermeture |
| `AIPlayerAssignmentNotification` sans `sequence_id` | IA périmée acceptée | vérifier la séquence |

## 17. Limites

- La structure complète de `GameData` (entités, abilities, carte) n'est pas
  reproduite champ par champ ici : elle est dans `annexes/GamePb.md` et dans
  la documentation de simulation.
- Le comportement client sur `game_ended` et `disconnect_notification` n'est
  pas prouvé : FrontEmu ne les envoie pas.
- La politique de reconnexion et de checksum n'est pas implémentée par
  FrontEmu ; elle est décrite comme exigence, pas comme comportement observé.
- `JoinedGame.input_actions_encoded` n'est pas exercé ; ne pas s'appuyer dessus.
- Les tests multi-clients existants utilisent des identités imposées par le
  serveur ; ils ne valident pas deux comptes Steam réels.
