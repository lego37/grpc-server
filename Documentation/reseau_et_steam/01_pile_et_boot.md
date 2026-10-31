# 01 — Pile et boot réseau

**Rôle** : décrire ce qui est chargé et dans quel ordre quand le build retail
démarre, jusqu'à l'ouverture des flux gRPC. Cette fiche donne les points
d'entrée à instrumenter et les invariants dont un serveur doit tenir compte.

**Preuves** : `GameAssembly.dll` (`names_index.tsv`, désassemblages
`disasm_connect_service.txt`, `disasm_front_init.txt`, `disasm_game_setup.txt`,
`il_rgamesingleton_init`, `il_service_init`), journaux retail
`demarrage/preuves/2026-10-29/ba_retail_10151_20261029.log`.

**Renvois** : configuration détaillée dans
[`02_configuration_et_decouverte.md`](02_configuration_et_decouverte.md) ;
transport dans [`03_transport_grpc.md`](03_transport_grpc.md) ; vue par
assemblys dans [`../RGame/03_services_et_composition.md`](../RGame/03_services_et_composition.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Identité du build

| Élément | Valeur | Source |
|---|---|---|
| Copie de référence (build livré) | `E:\Battle Aces (Beta)\default` | copie quasi pure |
| Dossier de travail (montage de test) | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free` | machine de test |
| Exécutable | `Battle Aces.exe` | — |
| Moteur | Unity `2022.3.40f1`, IL2CPP | `Player.log` |
| Build jeu | `37822` | `Player.log`, `ClientConfig.client_build` |
| `GameAssembly.dll` | 121 248 256 octets, 17/04/2025 | fichier |
| `grpc_csharp_ext.dll` | 10 248 192 octets, gRPC core `17.0.0` | chaîne interne de la DLL |
| API front annoncée | `40` | `ClientConfig.front_api_version.major` |
| API jeu annoncée | `32` | `ClientConfig.game_api_version.major` |
| Version unifiée | `1` → `1.0.0` | `ClientConfig.unified_build_version` |
| App ID Steam demandé par le code | `2820350` | `RGameConsts.SteamApplicationId` |
| App ID effectivement forcé pour le test | `480` | `steam_appid.txt`, shim |

Le build est un build retail IL2CPP : `Battle Aces_Data\Managed` est vide, le
code C# est compilé dans `GameAssembly.dll`. Les sources `work/DiffableCs`
donnent les signatures et les offsets, pas les corps exécutables.

Les deux dossiers partagent le **même** `GameAssembly.dll` (SHA-256
`E59D08C0…C4E758`) et le même `grpc_csharp_ext.dll`. Toute l'analyse statique
reste donc valable pour la copie livrée. Les différences sont décrites dans
[`preuves/2026-10-31/copie_origine_default.txt`](preuves/2026-10-31/copie_origine_default.txt) :
DLL Steam, `steam_appid.txt`, configuration et fichiers de test.

---

## 2. Modules réseau chargés

| Module | Taille | Rôle constaté |
|---|---:|---|
| `GameAssembly.dll` | 121 248 256 | code IL2CPP, couche `RGame` et gRPC managé |
| `UnityPlayer.dll` | 30 902 464 | moteur |
| `grpc_csharp_ext.dll` | 10 248 192 | pont natif `Grpc.Core` → gRPC core `17.0.0` |
| `steam_api64.dll` (livrée) | 298 384 | DLL Valve d'origine |
| `steam_api64.dll` (montage) | 275 968 | **proxy relais** (amis + rich presence + forçage App ID) |
| `steam_api64_o.dll` (montage) | 298 384 | DLL Valve livrée, renommée pour le proxy |
| `Simulation.dll` | 4 751 872 | simulation native |
| `aiprogram.dll` | 3 616 256 | moteur d'IA natif |
| `baselib.dll` | 417 984 | runtime IL2CPP |

Dans la copie livrée, `steam_api64.dll` est la DLL Valve (298 384 octets,
SHA-256 `1DB3FD41…66A1AF3`), et il n'y a **ni** `steam_api64_o.dll`, **ni**
`steam_appid.txt`, **ni** SmartSteamEmu.

Dans le montage de test, la DLL Valve a été renommée `steam_api64_o.dll` et
remplacée par le shim du relais. Le shim forwarde les exports, surcharge
l'initialisation et les fonctions d'amis, et force l'App ID `480`. Il ajoute
aussi `steam_appid.txt` (`480`, 3 octets), lu par la DLL Steam.

Sans ce montage, le client charge la DLL Valve et `SteamClient.Init(2820350)`
échoue si le compte ne possède pas Battle Aces. L'App ID `480` est donc une
propriété du **montage de test**, pas du build livré. Voir
[`06_steam_et_relais.md`](06_steam_et_relais.md).

---

## 3. Chaîne de boot

### 3.1 Vue d'ensemble

```text
Battle Aces.exe
  └─ UnityPlayer / IL2CPP
       └─ RGameSingleton.Awake
            └─ RGameSingleton.Init
                 ├─ new ServiceManager
                 ├─ ServiceManager.Init
                 │    ├─ new FrontServerIntegration
                 │    ├─ FrontServerIntegration.Init
                 │    │    ├─ ServiceIntegration<T>.Init
                 │    │    ├─ LoadServiceConfigFromFile
                 │    │    ├─ BuildFrontAddressFromAPI (repli)
                 │    │    └─ abonnement VariableRegister.OnChanged
                 │    └─ GameServerIntegration.Init
                 │         ├─ LoadServiceConfigFromFile
                 │         └─ préparation des dépendances de partie
                 └─ FrontServerIntegration.ConnectToService
                      ├─ ConnectionRequirementsMet
                      ├─ new Channel(address:port, Insecure, null)
                      ├─ NewServiceClient
                      ├─ NewGrpcConnection  (FrontConnection)
                      └─ démarrage des files d'envoi/réception
```

### 3.2 Preuves d'ordre

`RGameSingleton.Init` (IL, `il_rgamesingleton_init`) :

- création du `ServiceManager` vers `IL_0659` ;
- appel de `ServiceManager.Init` vers `IL_0774` ;
- appel de `_frontServerIntegration.ConnectToService()` vers `IL_2049`,
  après l'initialisation des services ;
- puis `FlowController.SetFlowGraph` et `TailoredUXManager.Init`.

`ServiceManager.Init` (`0x183E57470`) :

1. crée `FrontServerIntegration` ;
2. appelle `FrontServerIntegration.Init` (`0x183E36630`) ;
3. appelle `GameServerIntegration.Init` (`0x183E4CDB0`).

L'ordre front puis jeu est confirmé par l'IL et par le journal : le client
journalise `Service: front` avant `Service: game`.

### 3.3 `FrontServerIntegration.Init`

`0x183E36630` :

1. appelle `ServiceIntegration<T>.Init` (`0x18256C430`) ;
2. construit les handles locaux ;
3. lit le nom Steam ;
4. enrichit les métadonnées de crash avec la version SemVer ;
5. s'abonne à `VariableRegister.OnChanged` ;
6. si `_address` est vide, appelle `BuildFrontAddressFromAPI()`.

`ServiceIntegration<T>.Init` construit le `ClientConfig` qui sera envoyé dans
le login :

| Champ | Source |
|---|---|
| `front_api_version` | version d'API front du client |
| `game_api_version` | version d'API jeu du client |
| `client_build` | build `37822` |
| `dll_profile` | profil de DLL (`Release`) |
| `device_profile` | device ID + modèle |
| `locale` | locale du client (`fr-FR` dans la capture) |
| `unified_build_version` | version unifiée (`major: 1`) |

### 3.4 `ConnectToService`

`0x18256DA30` (front) et `0x1825706D0` (jeu) sont les instanciations du même
`ServiceIntegration<T>.ConnectToService`. Le flot est identique :

```text
ConnectionRequirementsMet() ?
  non → log " connection requirements not met, canceling connection." et sortie
  oui →
    target = String.Concat(address, ":", port)
    log "Connecting to: <target> Service: <nom>"
    channel = new Grpc.Core.Channel(target, ChannelCredentials.Insecure, null)
    client  = NewServiceClient(channel)
    call    = NewGrpcConnection(client)
    démarrage de la lecture et de l'écriture
```

Points prouvés :

- `ChannelCredentials.Insecure` est appelé avant le constructeur de `Channel`
  (`0x182583780`, même corps que `ChannelCredentials.get_Insecure` à
  `0x1831C6630`) ;
- le troisième argument du constructeur de `Channel` est `null` : aucune
  `ChannelOption` n'est passée ;
- la cible est une concaténation `address + ":" + port`, sans schéma, sans
  `https://`, sans resolution d'URI ;
- `NewGrpcConnection` crée le `Metadata` et ajoute l'en-tête
  `unified-build-version` avant d'appeler `FrontConnection` / `GameConnection`.

### 3.5 `NewGrpcConnection`

Front `0x183E34550`, jeu `0x183E4CC90` :

```text
metadata = new Metadata()
metadata.Add("unified-build-version", ToSemVerString(clientConfig.UnifiedBuildVersion))
call = client.FrontConnection(metadata)      // ou GameConnection
```

La clé est la constante `RGameConsts.Server.UnifiedBuildVersionHeader`, lue
dans `RGameConsts+Server..cctor` (`0x18379B440`). La valeur est
`ToSemVerString(VersionConfig)` (`0x183DA6410`) : pour `{ major: 1 }`, la
chaîne produite est `1.0.0`.

> **Limite** : la valeur n'a pas été capturée dans les en-têtes HTTP/2 du
> retail. Elle est prouvée par le code, pas par une capture réseau. Voir
> [`10_etat_limites_et_questions.md`](10_etat_limites_et_questions.md).

---

## 4. Ce qui se passe au démarrage

| Étape | Ce qui est initialisé | Conséquence serveur |
|---|---|---|
| `RGameSingleton.Init` | services, config, télémétrie | le serveur doit répondre avant l'affichage du menu |
| `FrontServerIntegration.Init` | adresse, `ClientConfig`, callbacks | le front doit accepter le premier flux |
| `GameServerIntegration.Init` | dépendances de partie, port de repli | le jeu n'ouvre pas encore `GameConnection` |
| `ConnectToService` front | canal + flux `FrontConnection` | le client envoie `steam_login_request` |
| login réussi | profil, deck, environnements | le menu devient utilisable |
| création/rejoindre une partie | `GameConnectionInfo` reçu | le client ouvre un canal `GameConnection` vers l'adresse/port fournis |

Le client ne contacte pas le service de jeu avant d'avoir reçu une information
de connexion de partie. Le menu est atteignable avec le seul service front.

---

## 5. Connexions et threads

### 5.1 Canaux

Chaque `ServiceIntegration<T>` possède son propre `_channel` et son propre
`_grpcConnection`. Front et jeu sont donc deux canaux gRPC distincts, même
s'ils ciblent la même adresse et le même port.

Dans le montage local, FrontEmu expose `FrontService`, `GameService` et
`DiscoveryService` sur le même port. Le client peut donc ouvrir plusieurs
connexions TCP HTTP/2 vers ce port :

- une pour `FrontConnection` ;
- une pour `GameConnection` quand une partie démarre ;
- éventuellement une seconde `GameConnection` pour l'hôte IA.

Le relevé `ports_probe.py` du 20/10/2026 n'a observé qu'une seule connexion TCP
active à l'instant du relevé (`127.0.0.1:23798 → 127.0.0.1:10148`). Cela ne
prouve pas qu'il n'y en a jamais deux : les canaux ne sont pas ouverts au même
moment, et le relevé est un instantané. Les journaux du 29/10 montrent bien
`Service: front` puis `Service: game`.

### 5.2 Files et threads

`ServiceIntegration<T>` maintient plusieurs files :

- `_queuedIncomingLoginMessages` ;
- `_queuedIncomingMessages` ;
- `_delayedProcessingIncomingMessages` ;
- `_queuedOutgoingLoginMessages` ;
- `_queuedOutgoingPriorityMessages`.

Un task d'envoi (`_outgoingMessageDispatchTask`) draine les files sortantes. La
réception est un `ProcessResponseStreamAsync` qui lit le flux et distribue les
messages. Les messages de login sont traités séparément des messages courants
pour ne pas perdre le `login_response` pendant l'initialisation.

Conséquence pour un serveur : le client peut envoyer plusieurs messages avant
que le serveur n'ait répondu au premier. Il ne faut pas supposer un
requête/réponse strictement synchrone ; il faut corréler par `MessageContext.id`
et tolérer les messages hors séquence.

### 5.3 Sockets UDP

Le client ouvre aussi des sockets UDP locaux (découverte / Steam networking),
mais aucun trafic n'a été observé vers le serveur dans le montage local. Ils ne
sont pas nécessaires au fonctionnement front/jeu. Ne pas les confondre avec le
transport gRPC.

---

## 6. Journal de référence

Extrait du 29/10/2026 (`ba_retail_10151_20261029.log`) :

```text
Build Version: 37822
Steam Initialized!
> [Steam Client Name]   = ilego37
> [Steam Client Id]     = 76561198090297144
Command Line Args: ...\Battle Aces.exe -frontoverride 127.0.0.1:10151 -logFile ...
...
Connecting to: 127.0.0.1:10151 Service: front
New front connection status: Connecting
...
[Front] FinalizeLoginResponse Login successful!
[Account] Loading ProfileCache with new payload.
New front connection status: Connected
[Front] requesting game versions from front.
...
CreateGameRequest AI Match, GameMode: ModeFtue
ProcessCreateGameResponse: { "createdGame": { "address": "127.0.0.1", "port": 10151, ... } }
JoinGame Attempt: { "address": "127.0.0.1", "port": 10151, ... }
Connecting to: 127.0.0.1:10151 Service: game
```

Le log `Front API Version match successful. Server API = { "major": 1 } |
Client API = 40` montre que le client se contente du drapeau
`api_version_ok` : il ne compare pas numériquement `40` et `1`. Un serveur qui
renvoie `api_version_ok = true` passe cette étape.

---

## 7. Procédure de reproduction

### 7.1 Retrouver les adresses

```powershell
cd "E:\Battle Aces (Beta)\work\serveur\analysis"
Select-String -Path names_index.tsv -Pattern "RGameSingleton.Init|ServiceManager.Init|FrontServerIntegration.Init|GameServerIntegration.Init"
py -3.11 il2cpp_disasm.py 0x18256DA30 0x1825706D0 > disasm_connect_service.txt
py -3.11 il2cpp_disasm.py 0x183E34550 0x183E4CC90 > disasm_newgrpc.txt
```

### 7.2 Vérifier le canal

Dans `disasm_connect_service.txt`, chercher :

- `get_Insecure` / `0x182583780` ;
- `Channel(String, ChannelCredentials, IEnumerable...)` / `0x1831CBD30` ;
- `String Concat` avec `":"` avant l'appel.

### 7.3 Vérifier l'ordre de boot

Dans `il_rgamesingleton_init` :

- `newobj ServiceManager` ;
- `call ServiceManager.Init` ;
- `call FrontServerIntegration.ConnectToService`.

---

## 8. Limites

- Les corps IL de `RGame.dll` sont des stubs : l'ordre exact des appels est
  prouvé par `GameAssembly.dll` et par les journaux, pas par le C# managé.
- Le relevé de ports est un instantané : il ne permet pas de conclure au nombre
  maximal de connexions simultanées.
- La valeur de l'en-tête `unified-build-version` n'est pas capturée.
- Le build ne contient pas de client TLS : voir
  [`03_transport_grpc.md`](03_transport_grpc.md) et
  [`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md).
