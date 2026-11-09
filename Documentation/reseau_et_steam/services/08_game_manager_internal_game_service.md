# 08 — `GameManagerInternalGameService`

**Rôle** : flux entre un **serveur de jeu** et le gestionnaire de parties. Le
serveur de jeu s'enregistre, demande sa configuration publique, annonce ses
versions et reçoit l'ordre de s'arrêter.

**C'est le flux dont les directions sont inversées** par rapport au flux
public : le serveur de jeu est le client gRPC, le gestionnaire est le serveur.
Mais dans les enveloppes, « client » et « serveur » désignent le point de vue
du gestionnaire, pas le sens réseau.

**Preuves** : `RGame.Generated/GameManagerPb/GameManagerInternalGame*.cs`,
`game_manager_server_pb.recovered.proto`, `05_services_serveur_et_bi.md` §8.2.

---

## 1. Rôle et frontière

Le service interne possède :

- la configuration que le gestionnaire donne au serveur de jeu
  (`GetGameServiceConfig`) ;
- la version de jeu attendue (`GetGameVersion`) ;
- l'ordre d'arrêt (`GameShutdownNotification`) ;
- l'acquittement de création (`CreateGameResponse`) ;
- le ping (`ProbeConnectionNotification`).

Il ne possède pas :

- la création publique de partie : `GameManagerService` ;
- l'exécution de la partie : `GameService`.

---

## 2. Qui ouvre le flux

```text
serveur de jeu -- GameManagerInternalGameConnection --> gestionnaire
```

Le serveur de jeu ouvre le flux au démarrage, avant d'accepter des clients. Il
le garde ouvert pendant toute sa durée de vie.

---

## 3. Enveloppes et directions

### 3.1 `GameManagerInternalGameServerConsumer`

Ce que le **gestionnaire reçoit** (donc ce que le serveur de jeu envoie) :
5 cas, tags 10 à 14. Champs 1 (`message_context`) et 2 (`error`).

| # | Cas | Type | Sens |
|---:|---|---|---|
| 10 | `create_game_response` | `GamePb.CreateGameResponse` | réponse du serveur de jeu |
| 11 | `game_shutdown` | `GameShutdownNotification` | ordre ou acquittement |
| 12 | `get_game_version_response` | `GamePb.GetGameVersionResponse` | réponse |
| 13 | `get_game_service_config_response` | `GetGameServiceConfigResponse` | réponse |
| 14 | `probe_connection_notification` | `CommonPb.ProbeConnectionNotification` | ping |

### 3.2 `GameManagerInternalGameClientConsumer`

Ce que le **serveur de jeu reçoit** (donc ce que le gestionnaire envoie) :
5 cas, tags 10 à 14.

| # | Cas | Type | Sens |
|---:|---|---|---|
| 10 | `create_game_request` | `GamePb.CreateGameRequest` | demande |
| 11 | `game_shutdown` | `GameShutdownNotification` | ordre d'arrêt |
| 12 | `get_game_version` | `GamePb.GetGameVersion` | demande |
| 13 | `get_game_service_config_request` | `GetGameServiceConfigRequest` | demande |
| 14 | `probe_connection_notification` | `CommonPb.ProbeConnectionNotification` | ping |

**Résumé** :

- le serveur de jeu **demande** `GetGameServiceConfig` (13) et
  `GetGameVersion` (12) ;
- le gestionnaire **répond** `GetGameServiceConfigResponse` (13) et
  `GetGameVersionResponse` (12) ;
- le gestionnaire **envoie** `GameShutdownNotification` (11) ;
- le serveur de jeu peut **acquitter** par le même type (11).

---

## 4. Séquence de référence

### 4.1 Démarrage du serveur de jeu

```text
serveur de jeu                     gestionnaire
  |-- InternalGameConnection ------>|
  |-- 13 GetGameServiceConfigReq -->|
  |<-- 13 GetGameServiceConfigResp -|
  |-- 12 GetGameVersion ----------->|
  |<-- 12 GetGameVersionResponse ---|
  |-- 14 ProbeConnectionNotification ->|
  |<-- 14 ProbeConnectionNotification -|
```

`GetGameServiceConfigRequest` est vide.
`GetGameServiceConfigResponse` : `service_config` (1), un `GameServiceConfig`.

`GameServiceConfig` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `service_handle` | `ServiceHandle` | handle du serveur de jeu |
| 2 | `external_address` | `string` | adresse annoncée au front |
| 3 | `external_port` | `int32` | port annoncé au front |
| 4 | `game_version` | `VersionConfig` | version de jeu |
| 5 | `region` | `Region` | région |

C'est cette configuration que le gestionnaire doit annoncer au front pour que
le client se connecte.

`GetGameVersion` est vide.
`GetGameVersionResponse` : `game_version` (1), un `VersionConfig`.

### 4.2 Création de partie

```text
gestionnaire                      serveur de jeu
  |-- 10 CreateGameRequest -------->|
  |<-- 10 CreateGameResponse -------|
```

Le gestionnaire envoie la configuration de la partie au serveur de jeu, qui
répond avec son `GameConnectionInfo`. C'est cohérent avec le flux public :
le gestionnaire crée l'instance, puis le serveur de jeu confirme son adresse.

### 4.3 Arrêt

```text
gestionnaire                      serveur de jeu
  |-- 11 GameShutdownNotification ->|
  |<-- 11 GameShutdownNotification -|  (acquittement)
```

`GameShutdownNotification` : `shutdown_game` (1), un `GameConnectionInfo`.
Le serveur de jeu doit fermer la partie, libérer le port et répondre avec le
même message (ou fermer le flux). Sans cela, l'instance reste « zombie ».

### 4.4 Ping

`ProbeConnectionNotification` est vide. Le renvoyer tel quel.

---

## 5. Erreurs

Les deux enveloppes ont un champ `error`. En pratique :

| Situation | Réponse |
|---|---|
| configuration indisponible | `error = Backoff` |
| version incompatible | `error = GeneralFailure` |
| arrêt déjà en cours | `error = ServiceDraining` |
| instance inconnue | `error = GeneralFailure` |

Le gestionnaire ne doit pas fermer le flux pour une erreur ponctuelle : le
serveur de jeu doit pouvoir réessayer.

---

## 6. Minimum implémentable

1. Accepter `GameManagerInternalGameConnection`.
2. Répondre à `GetGameServiceConfigRequest` par un `GameServiceConfig` avec
   `service_handle`, `external_address`, `external_port`, `game_version`,
   `region`.
3. Répondre à `GetGameVersion` par une `VersionConfig`.
4. Envoyer `GameShutdownNotification` quand l'instance doit s'arrêter.
5. Renvoyer `ProbeConnectionNotification`.

Un serveur de jeu qui ne s'enregistre pas peut quand même fonctionner si le
front connaît déjà son adresse. Mais il ne recevra pas d'ordre d'arrêt propre.

---

## 7. Exemple

```text
message_context { id: 500 }
get_game_service_config_request { }
```

```text
message_context { id: 500 }
get_game_service_config_response {
  service_config {
    service_handle { handle: "game-1" }
    external_address: "127.0.0.1"
    external_port: 10148
    game_version { major: 32 minor: 0 patch: 0 }
    region: REGION_EU
  }
}
```

```text
message_context { id: 501 }
game_shutdown {
  shutdown_game {
    address: "127.0.0.1"
    port: 10148
    game_handle { game_name: "ranked-1v1-0001" }
  }
}
```

---

## 8. Preuves et limites

**Prouvé** : les 5 + 5 cas, les tags, l'inversion des directions,
`GameServiceConfig`, `GameShutdownNotification`.

**Observé** : aucun flux interne réel ; FrontEmu ne l'implémente pas.

**Limite (externe)** : la séquence de démarrage et l'usage de `GameServiceConfig`
pour annoncer l'adresse au front ne sont pas observables (backend non livré ;
`../../LEDGER/04_points_ouverts.md` §2).

**Limite** : la politique d'arrêt (qui décide, quand, avec quel délai) n'est
pas prouvée. Le contrat permet l'ordre et l'acquittement ; il ne dit pas qui
doit fermer le premier.
