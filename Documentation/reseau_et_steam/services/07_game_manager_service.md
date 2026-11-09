# 07 — `GameManagerService`

**Rôle** : créer et localiser les instances de partie. Le front ou le
matchmaking lui demande une partie ; il répond avec l'adresse et le port du
serveur de jeu à utiliser.

**Appelé par le front ou le matchmaking**, pas par le client retail. Le
serveur de jeu, lui, utilise le service interne
[`08_game_manager_internal_game_service.md`](08_game_manager_internal_game_service.md).

**Preuves** : `RGame.Generated/GameManagerPb/*`,
`game_manager_server_pb.recovered.proto`, `05_services_serveur_et_bi.md` §8.

---

## 1. Rôle et frontière

`GameManagerService` possède :

- la création d'une instance de partie (`CreateGameRequest`) ;
- la liste des versions de jeu acceptées (`GetGameVersions`) ;
- la liste des instances actives, en debug
  (`DebugGameInstanceListNotification`) ;
- le ping de disponibilité (`ProbeConnectionNotification`).

Il ne possède pas :

- l'exécution de la partie : `GameService` ;
- le matchmaking : `MatchmakingService` ;
- la configuration interne du serveur de jeu : service interne.

---

## 2. Qui ouvre le flux

```text
front ou matchmaking -- GameManagerConnection --> game manager
```

Un flux maintenu ouvert. Le client retail n'ouvre jamais ce flux.

---

## 3. Enveloppes

### 3.1 `GameManagerServerConsumer`

4 champs, 3 cas de 10 à 12. **Pas de champ `error`** côté serveur.

| # | Cas | Type | Réponse |
|---:|---|---|---|
| 10 | `create_game_request` | `GamePb.CreateGameRequest` | 11 `create_game_response` |
| 11 | `get_game_versions` | `FrontPb.GetGameVersions` | 12 `get_game_versions_response` |
| 12 | `probe_connection_notification` | `CommonPb.ProbeConnectionNotification` | 13 `probe_connection_notification` |

### 3.2 `GameManagerClientConsumer`

6 champs, 4 cas de 10 à 13. Champs 1 (`message_context`) et 2 (`error`).

| # | Cas | Type | Quand |
|---:|---|---|---|
| 10 | `game_instance_list` | `FrontPb.DebugGameInstanceListNotification` | debug / état |
| 11 | `create_game_response` | `GamePb.CreateGameResponse` | après création |
| 12 | `get_game_versions_response` | `FrontPb.GetGameVersionsResponse` | après demande |
| 13 | `probe_connection_notification` | `CommonPb.ProbeConnectionNotification` | après ping |

---

## 4. Séquence de référence

### 4.1 Création d'une partie

```text
front/matchmaking                game manager
  |-- 10 CreateGameRequest ------->|
  |<-- 11 CreateGameResponse ------|
```

`CreateGameRequest` est le **même type** que côté front et côté jeu. Il a
9 champs utiles :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 2 | `game_data` | `GamePb.GameData` | configuration complète |
| 3 | `region` | `Region` | région |
| 4 | `matchmaking_game` | `bool` | partie matchmaking |
| 5 | `game_mode` | `GameMode` | mode |
| 6 | `game_config_parameters` | `GameConfigParameters` | version, build, DLL |
| 7 | `is_custom_game` | `bool` | partie custom |
| 8 | `players_queued_together` | repeated `PlayersQueuedTogether` | groupes |
| 10 | `dynamic_game_data` | `DynamicGameConfig` | configuration dynamique |
| 11 | `matchmaking_context` | `MatchmakingContext` | contexte de file |

Le tag 1 n'existe pas.

`CreateGameResponse` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `created_game` | `GameConnectionInfo` | adresse, port, handle |
| 2 | `game_mode` | `GameMode` | mode effectif |

`GameConnectionInfo` : `address` (1), `port` (2), `game_handle` (3),
`spectate_target_handle` (4), `game_creation_time_unix_s` (5),
`is_spectator` (6).

Le front renvoie ensuite ce `created_game` au client dans
`FrontClientConsumer.create_game_response` (15) ou
`matchmaking_game_found_notification` (16).

### 4.2 Versions

```text
front                            game manager
  |-- 11 GetGameVersions --------->|
  |<-- 12 GetGameVersionsResponse -|
```

`GetGameVersions` est vide. `GetGameVersionsResponse` : repeated
`game_versions` (1), des `VersionConfig`.

Le front compare `game_versions[i].major` à
`client_config.game_api_version.major`. Si la liste est vide, le client logue
« No game API version match … Cannot start games on this environment! » et
aucune partie ne peut démarrer. Toujours renvoyer au moins une version.

### 4.3 Ping et debug

```text
front                            game manager
  |-- 12 ProbeConnectionNotification ->|
  |<-- 13 ProbeConnectionNotification -|
  |<-- 10 DebugGameInstanceListNotification (push debug)
```

`ProbeConnectionNotification` est vide. Le renvoyer tel quel.

`DebugGameInstanceListNotification` : repeated `instances` (1), des
`GameConnectionInfo`. C'est un message de debug ; ne pas en dépendre.

---

## 5. Erreurs

`GameManagerClientConsumer.error` est une enum.

| Situation | Réponse |
|---|---|
| aucune instance disponible | `error = Backoff` |
| configuration invalide | `error = GeneralFailure` |
| région non supportée | `error = GeneralFailure` |
| service en drainage | `error = ServiceDraining` |
| maintenance | `error = UnderMaintenance` |

Si `create_game_request` échoue, ne pas renvoyer un `CreateGameResponse` avec
un `created_game` vide : le client tentera de se connecter à `:0`.

---

## 6. Minimum implémentable

1. `CreateGameRequest` → `CreateGameResponse` avec un `created_game` qui
   contient une adresse et un port joignables, et un `game_handle`.
2. `GetGameVersions` → au moins une `VersionConfig` dont le `major` correspond
   au client.
3. `ProbeConnectionNotification` → renvoyer le même message vide.
4. `DebugGameInstanceListNotification` → optionnel.

En monolithe, le front peut répondre directement à `create_game_request` avec
l'adresse de son propre `GameService`, sans GameManager.

---

## 7. Exemple

```text
message_context { id: 400 }
create_game_request {
  game_mode: MODE_1V1
  region: REGION_EU
  matchmaking_game: true
  game_config_parameters {
    game_api_version { major: 32 }
    build_version { build: "37822" }
  }
  game_data { ... }
}
```

```text
message_context { id: 400 }
create_game_response {
  created_game {
    address: "127.0.0.1"
    port: 10148
    game_handle { game_name: "ranked-1v1-0001" }
    game_creation_time_unix_s: 1730000000
  }
  game_mode: MODE_1V1
}
```

---

## 8. Preuves et limites

**Prouvé** : les 3 + 4 cas, les tags, `CreateGameRequest` partagé avec le
front et le jeu, `GameConnectionInfo`.

**Observé** : FrontEmu répond localement à `create_game_request` et à
`get_game_versions` ; il ne contacte pas GameManager.

**Limite (externe)** : le routage front/matchmaking → GameManager n'est pas
observable (backend non livré ; `../../LEDGER/04_points_ouverts.md` §2).

**Limite** : aucun GameManager réel n'a été capturé. La stratégie d'allocation
(port par instance, processus par partie, réutilisation d'instance) n'est pas
prouvée.
