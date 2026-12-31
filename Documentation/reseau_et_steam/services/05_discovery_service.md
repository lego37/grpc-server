# 05 — `DiscoveryService`

**Rôle** : renvoyer la liste des environnements et des fronts disponibles.
C'est le service qui permet à un client ou à un launcher de découvrir une
adresse sans configuration locale.

**Le client retail ne l'utilise pas** dans ce build : aucun
`DiscoveryServiceClient` n'est référencé dans `RGame`. FrontEmu l'expose pour
compatibilité, mais le menu et les parties fonctionnent sans lui.

**Preuves** : `RGame.Generated/DiscoveryPb/*`,
`discovery_server_pb.recovered.proto`, `02_configuration_et_decouverte.md` §5.

---

## 1. Rôle et frontière

`DiscoveryService` possède :

- la liste des environnements (`EnvironmentConfig`) ;
- pour chaque environnement, la configuration du front (`ServerConfig`) et
  des serveurs de partie (`ServerConfig`) ;
- les versions d'API et les builds autorisés.

Il ne possède pas :

- le login : `FrontService` ;
- la session : `AccountService` ;
- la partie : `GameService`.

---

## 2. Qui ouvre le flux

```text
client ou front -- DiscoveryConnection --> discovery
```

Le service est optionnel. Si vous l'exposez, il peut partager le port du front
(FrontEmu le fait) ou avoir son propre port.

---

## 3. Enveloppes

C'est le seul service dont la charge utile est au **champ 4**, pas au bloc
10+.

### 3.1 `DiscoveryServerConsumer`

| # | Champ | Type |
|---:|---|---|
| 1 | `message_context` | `CommonPb.MessageContext` |
| 4 | `get_environments_request` | `GetEnvironmentsRequest` (vide) |

Pas de champ `error`.

### 3.2 `DiscoveryClientConsumer`

| # | Champ | Type |
|---:|---|---|
| 1 | `message_context` | `CommonPb.MessageContext` |
| 4 | `get_environments_response` | `GetEnvironmentsResponse` |

Pas de champ `error`.

---

## 4. Séquence

```text
client/front                       discovery
  |-- 4 GetEnvironmentsRequest ---->|
  |<-- 4 GetEnvironmentsResponse ---|
```

Une seule requête, une seule réponse. Le flux peut rester ouvert, mais le
client retail n'en a pas besoin.

---

## 5. Contrat

`GetEnvironmentsResponse` : repeated `environments` (1), des
`CommonPb.EnvironmentConfig`.

`EnvironmentConfig` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `name` | `string` | nom de l'environnement |
| 2 | `front_config` | `ServerConfig` | front à utiliser |
| 3 | `parties` | repeated `ServerConfig` | serveurs de partie |
| 4 | `character` | `string` | personnage / variante |
| 5 | `vip` | `bool` | environnement VIP |

`ServerConfig` :

| # | Champ | Type | Rôle |
|---:|---|---|---|
| 1 | `name` | `string` | nom |
| 2 | `address` | `string` | adresse |
| 3 | `port` | `int32` | port |
| 4 | `service_api_version` | `VersionConfig` | version d'API |
| 5 | `build_allow_list` | repeated `VersionBuild` | builds autorisés |
| 6 | `min_build_version` | `VersionBuild` | build minimum |
| 7 | `service_handle` | `ServiceHandle` | handle du service |
| 8 | `region` | `Region` | région |

### 5.1 Exemple

```text
message_context { id: 1 }
get_environments_request { }
```

```text
message_context { id: 1 }
get_environments_response {
  environments {
    name: "local"
    front_config {
      name: "local-front"
      address: "127.0.0.1"
      port: 10148
      service_api_version { major: 1 }
      min_build_version { build: "10400" }
      service_handle { handle: "front-1" }
      region: REGION_EU
    }
    parties {
      name: "localhost"
      address: "127.0.0.1"
      port: 10148
      region: REGION_EU
    }
    character: "dev"
    vip: false
  }
}
```

---

## 6. Erreurs

Pas de champ `error`. En cas d'échec :

- renvoyer une liste vide ;
- ou fermer le flux avec un statut gRPC (`UNAVAILABLE`,
  `FAILED_PRECONDITION`).

Le client retail ne l'appelant pas, une liste vide n'a pas d'impact.

---

## 7. Minimum implémentable

1. Accepter `DiscoveryConnection`.
2. Répondre à `get_environments_request` par un `get_environments_response`
   avec au moins un `EnvironmentConfig`.
3. Remplir `front_config.address`, `front_config.port` et
   `front_config.service_handle`.
4. Remplir éventuellement `parties` avec l'adresse du serveur de jeu.
5. Recopier `message_context`.

C'est moins de 30 lignes de Python.

---

## 8. Preuves et limites

**Prouvé** : les 1 + 1 cas, le tag 4, les champs de `EnvironmentConfig` et
`ServerConfig`.

**Observé** : FrontEmu expose le service ; le client retail ne l'appelle pas.

**Limite (externe)** : l'usage par un launcher ou un outil de découverte n'est
pas déterminable dans ce build (aucun client retail ne l'appelle ;
`../../LEDGER/04_points_ouverts.md` §2).

**Limite** : aucun client retail ne consomme ce service dans ce build. Le
service est donc utile pour un outil externe, pas pour le jeu lui-même.
