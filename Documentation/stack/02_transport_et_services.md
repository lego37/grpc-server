# 02 — Transport et services

**Rôle** : décrire comment le client construit ses canaux, quels fichiers de
configuration il lit, et comment les messages sont enveloppés.

## 1. Configuration

### `frontconfig-client.toml`

```toml
title = "RGame Front Configuration"
[server]
port = 10148
address = "127.0.0.1"
[client]
skip_version_check = true
bypass_steam_auth = false
dev_mode = true
```

| Clé | Effet |
|---|---|
| `[server] address/port` | adresse du service **front** |
| `skip_version_check` | ignore la version d'API annoncée |
| `bypass_steam_auth` | `true` = ticket factice ; `false` = vrai ticket Valve |
| `dev_mode` | active les commandes de debug |

### `gameconfig-client.toml`

```toml
[[environments]]
name = "local-namespace-none"
isValid = true
default = true
  [[environments.parties]]
  name = "localhost"
  address = "127.0.0.1"
  port = 10148
  [[environments.games]]
  name = "localhost"
  address = "127.0.0.1"
  port = 10148
[environments.frontConfig]
name = "local-front"
address = "127.0.0.1"
port = 10148
minBuildVersion = { build = "10400" }
[environments.frontConfig.serviceApiVersion]
major = 1
minor = 0
patch = 0
```

| Clé | Effet |
|---|---|
| `[[environments]]` | environnements proposés par Discovery |
| `isValid` / `default` | sélection de l'environnement |
| `parties` / `games` | adresses des services de groupe et de partie |
| `frontConfig` | adresse + version d'API du front |

### `gameconfig-server.toml`

```toml
[server]
port = 10148
[http]
port = 20148
```

### `steam_appid.txt`

```text
480
```

> L'AppID 480 est nécessaire pour que Steam accepte `SteamAPI_Init` sans
> posséder Battle Aces. Le proxy force cet AppID.

## 2. Construction du canal

```text
FrontServerIntegration.Init (0x183E36630)
  -> LoadServiceConfigFromFile
  -> NewServiceClient(ChannelBase)       0x183E344B0
       -> new FrontService.FrontServiceClient(channel)
  -> NewGrpcConnection(client)           0x183E34550
       -> client/FrontConnection(callOptions)  (flux duplex)
GameServerIntegration.Init (0x183E4CDB0)
  -> NewServiceClient(ChannelBase)       0x183E4CBF0
  -> NewGrpcConnection(client)           0x183E4CC90
       -> client/GameConnection(...)
```

Le transport est **gRPC sur HTTP/2 en clair** (pas de TLS sur ce port).

## 3. Enveloppes (duplex)

| Service | Requête (client → serveur) | Réponse (serveur → client) |
|---|---|---|
| Front | `FrontPb.FrontServerConsumer` | `FrontPb.FrontClientConsumer` |
| Game | `GamePb.GameServerConsumer` | `GamePb.GameClientConsumer` |
| Discovery | `DiscoveryPb.DiscoveryServerConsumer` | `DiscoveryPb.DiscoveryClientConsumer` |

Chaque enveloppe porte un `message_context` et **un** champ `oneof` (le message
utile). Exemples :

```text
FrontServerConsumer { message_context {} steam_login_request { ... } }
FrontClientConsumer { message_context {} login_response { ... } }
DiscoveryServerConsumer { message_context {} get_environments_request {} }
```

## 4. Les 11 services du contrat

`reseau_et_steam/services/` documente : front, game, account, data, discovery,
external, game manager (×2), matchmaking, party, reward. Le client n'en ouvre
que **3** en pratique (front, game, discovery) ; les autres passent par le front
ou par des messages internes.

## 5. Points d'entrée

| Objectif | Où |
|---|---|
| Ajouter un service émulé | `serveur/frontemu/front_emu.py` (`*Servicer`) |
| Changer l'adresse | `frontconfig-client.toml` / `gameconfig-client.toml` |
| Intercepter un message | `serveur/frontemu/tap.py` (`tap_rules.json`) |
| Décoder un message | annexes `reseau_et_steam/rgame_generated/annexes/` |

## 6. Contraintes

- HTTP/2 **clair** : pas de TLS, pas de proxy HTTP/2 intermédiaire.
- Les flux sont **duplex** et restent ouverts toute la session.
- Le `message_context` doit être présent (certains handlers le lisent).
- `minBuildVersion.build = 10400` : le client compare sa version.

## 7. Vérifier

```powershell
Get-Content 'E:\Battle Aces (Beta)\work\serveur\frontemu\front_emu.log' -Tail 30
Select-String -Path "$env:TEMP\ba_retail.log" -Pattern 'Connecting to'
```

Voir [`services/01_front.md`](services/01_front.md),
[`services/02_game.md`](services/02_game.md),
[`services/03_discovery.md`](services/03_discovery.md).