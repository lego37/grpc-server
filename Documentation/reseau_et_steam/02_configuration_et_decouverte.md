# 02 — Configuration et découverte

**Rôle** : expliquer comment le client choisit l'adresse du front, le port du
service de jeu et les environnements, quelles clés de configuration sont
réellement lues, et comment un serveur doit se présenter.

**Preuves** : `frontconfig-client.toml`, `gameconfig-client.toml`,
`gameconfig-server.toml`, `disasm_front_setup.txt`, `disasm_game_setup.txt`,
`il_front_init.txt`, `disasm_config.txt`, journal retail du 29/10/2026.

**Renvois** : [`01_pile_et_boot.md`](01_pile_et_boot.md),
[`03_transport_grpc.md`](03_transport_grpc.md),
[`04_contrats_front.md`](04_contrats_front.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Les trois fichiers de configuration

| Fichier | Lu par | Rôle |
|---|---|---|
| `frontconfig-client.toml` | `FrontServerIntegration.LoadServiceConfigFromFile` | adresse et port du front |
| `gameconfig-client.toml` | `RGameConfig` / `GameServerIntegration` | liste des environnements, ports de partie |
| `gameconfig-server.toml` | chargement de la configuration serveur | port par défaut du service de jeu |

Le client cherche les fichiers **relativement au répertoire de travail** :

| Service | Candidat 1 | Candidat 2 |
|---|---|---|
| Front | `../server/src/configs/frontconfig-client.toml` | `frontconfig-client.toml` |
| Jeu | `../server/src/configs/gameconfig-client.toml` | `gameconfig-client.toml` |

`GetConfigFileLocation` retourne le premier fichier qui existe. Un lancement
depuis un autre répertoire (raccourci Windows, tâche planifiée, `Start-Process`
sans `-WorkingDirectory`) peut donc lire un autre fichier, ou aucun.

---

## 2. Résolution de l'adresse front

### 2.1 Ordre prouvé

```text
1. VariableRegister.Instance.FrontOverride   (rempli par -frontoverride)
2. frontconfig-client.toml  [server].address + [server].port
3. BuildFrontAddressFromAPI()               (constante codée en dur)
```

La priorité est dans `FrontServerIntegration.LoadServiceConfigFromFile`
(`0x183E34A40`) :

- lecture de `VariableRegister.Instance` (`0x183B0A670`) ;
- champ `FrontOverride` à `+0x140` ;
- si non vide : découpage sur `:` en exactement deux parties ;
- si le découpage réussit : `address` et `port` sont remplacés ;
- sinon : log `[<valeur>] Cannot properly split ...` et conservation des
  valeurs TOML ;
- sinon : lecture TOML de `server.port` puis `server.address`.

`FrontServerIntegration.Init` (`0x183E36630`) applique ensuite le repli :

```text
si _address est vide
   et ClientConfig != null
   et ClientConfig.FrontApiVersion != null
alors _address = BuildFrontAddressFromAPI()
```

`BuildFrontAddressFromAPI` (`0x183E36530`) ne fait aucun appel réseau : elle
log `Using the build front address = ...` et retourne la constante
`front-live.ext.prod.uncapped.games`.

### 2.2 `-frontoverride`

Le parseur de ligne de commande (`RGameConfigCommandLineLoader.ParseAliases`,
`0x1837957A0`) enregistre l'alias `-frontoverride` sans tenir compte de la
casse, prend l'argument suivant et l'assigne à `VariableRegister.FrontOverride`.
Le format attendu est **`adresse:port`**, sans schéma :

```text
-frontoverride 127.0.0.1:10148        ✅
-frontoverride 192.168.1.42:10148     ✅
-frontoverride https://127.0.0.1:10148 ❌ (schéma et découpage)
-frontoverride 127.0.0.1              ❌ (une seule partie)
```

Le parseur ne résout pas les noms de domaine à ce stade : la résolution est
faite par la pile réseau au moment de la connexion.

### 2.3 Pourquoi le front ne dépend pas de `gameconfig-client.toml`

Le client ne demande pas au serveur la liste des environnements pour choisir
son front. Il utilise `-frontoverride` ou `frontconfig-client.toml`. Le message
`get_filtered_environments` existe dans le protocole, mais il n'est **pas
envoyé par le client dans les sessions observées**. C'est cohérent avec
`demarrage/03_contrats_front_FR.md` : le front est choisi localement.

`gameconfig-client.toml` sert à d'autres usages (liste d'environnements,
configuration de partie, outils), pas à l'adresse du canal front.

---

## 3. `frontconfig-client.toml`

### 3.1 Fichier livré

Copie de référence `E:\Battle Aces (Beta)\default\frontconfig-client.toml`
(SHA-256 `E4A6FDE8…2F916`) :

```toml
title = "RGame Front Configuration"

[server]
#port = 10148                #Local
port = 31001                 #Prod
#port = 30000                #Minikube VIP

#address = "127.0.0.1"       #Local
#address = "10.0.0.108"      #Minikube
```

Aucune section `[client]`. `address` est commentée : `LoadServiceConfigFromFile`
renvoie une adresse vide, puis `FrontServerIntegration.Init` la remplace par
`front-live.ext.prod.uncapped.games` via `BuildFrontAddressFromAPI`. Le port
`31001` est celui du front prod annoncé par le commentaire.

Le commentaire sur `front-<front_api_major_version>-dev.uncappedtech.com` est
obsolète : la constante réellement utilisée est `front-live.ext.prod.uncapped.games`.

### 3.2 Modifications du montage de test

| Élément | Fichier livré | Montage de test | Effet |
|---|---|---|---|
| `[server].port` | `31001` | `10148` | vise FrontEmu local |
| `[server].address` | commentée (vide) | `"127.0.0.1"` | évite le front prod |
| `[client]` | absent | ajouté | **inerte** |
| commentaires | prod/VIP | ajout de `47623` (relais) | aucun |

SHA-256 du montage : `3B3F7A11…02D72B`. Ces écarts sont volontaires et
documentés dans
[`preuves/2026-10-31/copie_origine_default.txt`](preuves/2026-10-31/copie_origine_default.txt).

### 3.3 Clés lues

| Clé | Type | Effet |
|---|---|---|
| `[server].address` | string | adresse du front |
| `[server].port` | int | port du front |

### 3.4 Clés `[client]` inertes

`skip_version_check`, `bypass_steam_auth` et `dev_mode` sont **absentes du
fichier livré** ; elles ont été ajoutées par le montage de test. Elles ne sont
référencées ni dans `GameAssembly.dll` ni dans les chaînes analysées et n'ont
**aucun effet client prouvé**. En particulier :

- `bypass_steam_auth = true` ne désactive pas le ticket côté client : le client
  appelle `GetAuthSessionTicketAsync(10)` dès que Steam est initialisé ;
- `skip_version_check = true` ne dispense pas le front de pousser
  `version_response` : `IsVersionAcceptable()` lit un champ écrit par le
  traitement de ce message ;
- `dev_mode = true` ne change pas le chemin de login : c'est
  `SteamClient.initialized` qui décide entre `SteamLoginAsync` et
  `BuildDebugLogin`.

Ne pas construire de sécurité sur ces clés. Voir
[`09_echecs_et_pieges.md`](09_echecs_et_pieges.md).

---

## 4. `gameconfig-client.toml`

### 4.1 Structure

Extrait du fichier livré :

```toml
[[environments]]
name = "local-namespace-none"
isValid = true
default = false

  [[environments.parties]]
  name = "localhost"
  address = "127.0.0.1"
  port = 10148

[environments.frontConfig]
name = "local-front"
address = "127.0.0.1"
port = 10148
minBuildVersion = { build = "10400" }
buildAllowList = []

[environments.frontConfig.serviceApiVersion]
major = 1
minor = 0
patch = 0
```

### 4.2 Environnements présents

| # | Nom | Valide | Défaut | Front | Port |
|---:|---|---|---|---|---:|
| 1 | `local-namespace-none` | oui | non | `127.0.0.1` | 10148 |
| 2 | `local-namespace-none-2` | oui | non | `127.0.0.1` | 10149 |
| 3 | `minikube` | oui | non | `front.dev.local.uncapped.games` | 31001 |
| 4 | `minikube-vip` | oui | **oui** | `vip.stage.local.uncapped.games` | 30000 |
| 5 | `minikube-batman` | oui | non | `front-batman.stage.local.uncapped.games` | 30101 |
| 6 | `minikube-robin` | oui | non | `front-robin.stage.local.uncapped.games` | 31101 |
| 7 | `always-invalid` | non | non | `localhost` | 13337 |

**Piège** : dans le fichier livré, un seul environnement est par défaut
(`minikube-vip`). Notre montage de test a passé `local-namespace-none` à
`default = true` pour viser `127.0.0.1:10148`. Les deux `default = true`
observés dans le dossier de travail viennent de cette édition locale, pas d'une
ambiguïté du build. Pour un test déterministe : laisser un seul défaut, ou
utiliser `-frontoverride`.

### 4.3 Champs d'un environnement

| Champ TOML | Champ protobuf | Usage |
|---|---|---|
| `name` | `EnvironmentConfig.name` | nom affiché / journalisé |
| `frontConfig.name` | `ServerConfig.name` | nom du serveur front |
| `frontConfig.address` | `ServerConfig.address` | adresse du front |
| `frontConfig.port` | `ServerConfig.port` | port du front |
| `frontConfig.serviceApiVersion` | `ServerConfig.service_api_version` | version d'API |
| `frontConfig.minBuildVersion` | `ServerConfig.min_build_version` | build minimum |
| `frontConfig.buildAllowList` | `ServerConfig.build_allow_list` | builds autorisés |
| `parties[]` | `EnvironmentConfig.parties` | serveurs de partie |
| `isValid`, `default` | pas de champ direct dans `EnvironmentConfig` | utilisés localement pour filtrer l'environnement |

`RGameEnvironment` contient `IsValid` et `Default`, tandis que
`EnvironmentConfig` contient `character` et `vip`. Le mapping TOML → protobuf
n'est donc pas champ pour champ. Ce qui est prouvé, c'est le rôle de
`frontConfig.address/port` et des `parties` ; le reste doit être vérifié avant
d'être exploité par un serveur.

### 4.4 Port du service de jeu

`GameServerIntegration.LoadServiceConfigFromFile` (`0x183E4D7E0`) lit
`[server].port` et le stocke :

- `_gameServerPortFromServerTOML` à `+0xD0` ;
- la chaîne de port à `+0x18`.

Le journal affiche :

```text
default port [10148] loaded from server config.toml
```

Ce port est un **repli**. Le port réellement utilisé pour `GameConnection` est
celui du `GameConnectionInfo` renvoyé par le front :

- `create_game_response.created_game` ;
- `matchmaking_game_found_notification` ;
- `joined_game.game_connection_info`.

`JoinGame` appelle `SetServerAddress(info.Address, info.Port, true)`, puis
`ConnectToService` construit `address:port` avec ces valeurs. `OnConnectionEstablished`
réécrit le `GameConnectionInfo` avec `_address` / `_port`.

Conséquence : un serveur de partie peut être sur un autre hôte ou un autre port
que le front ; il suffit de le déclarer dans la réponse de création de partie.
Inversement, changer `gameconfig-server.toml` ne suffit pas à rediriger une
partie si le front renvoie une autre adresse.

---

## 5. Découverte

### 5.1 Service `DiscoveryService`

Le proto `discovery_server_pb.proto` déclare :

```proto
service DiscoveryService {
  rpc DiscoveryConnection(stream discovery_pb.DiscoveryServerConsumer)
      returns (stream discovery_pb.DiscoveryClientConsumer);
}
```

Enveloppes :

| Message | Champ | Sous-message |
|---|---|---|
| `DiscoveryServerConsumer` | 1 | `common_pb.MessageContext` |
| `DiscoveryServerConsumer` | 4 | `GetEnvironmentsRequest` |
| `DiscoveryClientConsumer` | 1 | `common_pb.MessageContext` |
| `DiscoveryClientConsumer` | 4 | `GetEnvironmentsResponse` |

`GetEnvironmentsResponse` contient `repeated common_pb.EnvironmentConfig
environments = 1`.

### 5.2 Utilisation réelle

Aucun client gRPC `DiscoveryServiceClient` n'est référencé par le code managé
de `RGame`. Le service est généré et FrontEmu l'expose pour compatibilité, mais
le client retail ne l'ouvre pas dans les sessions observées. La découverte des
environnements passe par la configuration locale et, pour le front, par
`-frontoverride` / `frontconfig-client.toml`.

Un serveur peut donc ignorer `DiscoveryService` sans bloquer le menu ni une
partie. S'il l'implémente, il doit répondre sur le même port et renvoyer une
liste d'`EnvironmentConfig` cohérente ; cela ne remplace pas la configuration
locale du client.

### 5.3 `get_filtered_environments`

Le message front `get_filtered_environments` (champ 11) et sa réponse
`filtered_environments_response` (champ 11) existent. Le client ne l'envoie pas
dans les sessions observées. Si un serveur le reçoit malgré tout, il peut
répondre avec les environnements accessibles/inaccessibles ; ce n'est pas un
prérequis au login.

---

## 6. Recette : choisir et vérifier une cible

### 6.1 Cible locale

```powershell
# Serveur
cd "E:\Battle Aces (Beta)\work\serveur\frontemu"
py -3.11 front_emu.py --port 10148 --bind 127.0.0.1

# Client
& "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe" `
  -frontoverride 127.0.0.1:10148
```

### 6.2 Cible distante sur le LAN

```powershell
# Serveur
py -3.11 front_emu.py --port 10148 --bind 0.0.0.0 `
  --game-address 192.168.1.42 --game-port 10148

# Client
& "E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe" `
  -frontoverride 192.168.1.42:10148
```

Le serveur doit renvoyer la même adresse dans `GameConnectionInfo`, sinon le
client ouvrira `GameConnection` vers une adresse injoignable.

### 6.3 Vérifier la configuration lue

```powershell
Select-String -Path "$env:LOCALAPPDATA\..\LocalLow\Uncapped Games\Battle Aces\Player.log" `
  -Pattern "Command Line Args|Connecting to|default port"
```

### 6.4 Vérifier les environnements

```powershell
py -3.11 -c "import tomllib; d=tomllib.load(open(r'E:\Battle Aces (Beta)\Battle Aces (Beta) - free\gameconfig-client.toml','rb')); [print(e['name'], e.get('default'), e.get('frontConfig',{}).get('port')) for e in d['environments']]"
```

---

## 7. Pièges de configuration

| Symptôme | Cause probable | Correctif |
|---|---|---|
| Le client ignore `-frontoverride` | argument mal formé, plus ou moins de deux parties | utiliser `adresse:port` |
| Le client vise `front-live.ext.prod.uncapped.games` | `server.address` absent/vide et pas d'override | renseigner `address` ou passer `-frontoverride` |
| Le client lit un autre TOML | répertoire de travail différent | lancer avec `-WorkingDirectory` ou un raccourci dont « Démarrer dans » est correct |
| Le client vise 10148 alors que le TOML dit 10149 | deux `default = true` après édition locale, le premier gagne | restaurer un seul défaut, ou utiliser `-frontoverride` |
| Le client ouvre le jeu vers une mauvaise adresse | `GameConnectionInfo` incohérent | renvoyer la même adresse/port que le front, ou une adresse joignable |
| Le client ne demande jamais `get_filtered_environments` | comportement normal de ce build | ne pas en dépendre pour le login |

---

## 8. Limites

- Le mapping exact `RGameEnvironment` → `common_pb.EnvironmentConfig` n'est pas
  prouvé pour `isValid`, `default`, `character` et `vip`.
- La provenance exacte du `default port [10148] loaded from server config.toml`
  (fichier `gameconfig-server.toml` seul ou fusion avec
  `gameconfig-client.toml`) n'est pas tracée instruction par instruction.
- Le client ne fait pas de découverte réseau du front : aucune requête DNS
  applicative, aucun broadcast. La cible est statique.
- `DiscoveryService` n'est pas utilisé par le client retail ; son contrat est
  documenté pour un serveur compatible, pas pour le build.
