# 10 — État, limites et questions ouvertes

**Rôle** : dresser l'état de la documentation, distinguer ce qui est prouvé de
ce qui reste inféré, lister les contradictions résolues et les mesures à
faire. Cette fiche est le point d'entrée pour savoir ce sur quoi on peut
s'appuyer avant d'écrire du code.

**Renvois** : [`README.md`](README.md),
[`09_echecs_et_pieges.md`](09_echecs_et_pieges.md),
[`preuves/2026-10-31/`](preuves/2026-10-31/).

Dernière mise à jour : 31/10/2026.

---

## 1. Couverture

| Fiche | Sujet | Niveau global | Ce qui manque |
|---|---|---|---|
| `01_pile_et_boot.md` | modules, chaîne de boot, canaux | prouvé | capture des en-têtes HTTP/2 |
| `02_configuration_et_decouverte.md` | TOML, override, environnements | prouvé / observé | mapping exact `RGameEnvironment` → `EnvironmentConfig` |
| `03_transport_grpc.md` | h2c, framing, métadonnées | prouvé | `user-agent`, ordre des en-têtes |
| `04_contrats_front.md` | login, profil, decks, lobby | prouvé / observé | test à deux comptes réels |
| `05_contrats_game_et_discovery.md` | connexion, GameData, lockstep | prouvé / observé | reconnexion, checksums |
| `06_steam_et_relais.md` | App ID, ticket, shim | prouvé en exécution | validation réelle du ticket |
| `07_securite_et_modele_de_confiance.md` | menaces, TLS, autorisation | analyse | test d'un proxy TLS |
| `08_recettes_implementation.md` | code, tests, TLS | recettes | `GameData` minimal autonome |
| `09_echecs_et_pieges.md` | échecs, pièges | retour d'expérience | — |
| `10_etat_limites_et_questions.md` | état et questions | méta | — |

---

## 2. Ce qui est prouvé

### 2.1 Transport

- `ChannelCredentials.Insecure` dans `ConnectToService` ;
- troisième argument `null` (aucune `ChannelOption`) ;
- cible `address + ":" + port`, sans schéma ;
- `grpc_csharp_ext.dll` version `17.0.0` ;
- framing gRPC de 5 octets, trame observée `00 00 00 00 E3` + 227 octets ;
- en-tête `unified-build-version` ajouté par `NewGrpcConnection`, valeur
  `ToSemVerString` = `1.0.0` pour `{ major: 1 }`.

### 2.2 Boot et configuration

- ordre `RGameSingleton.Init` → `ServiceManager.Init` →
  `FrontServerIntegration.Init` → `GameServerIntegration.Init` →
  `FrontServerIntegration.ConnectToService` ;
- précédence `-frontoverride` > TOML > `BuildFrontAddressFromAPI` ;
- `GetConfigFileLocation` relatif au répertoire de travail ;
- `gameconfig-server.toml` ne fournit qu'un port de repli.

### 2.3 Front

- premier message `steam_login_request` ;
- `check_client_version` mort dans ce build ;
- `SteamLoginAsync` vs `BuildDebugLogin` selon `SteamClient.initialized` ;
- ticket réel de 234 octets ;
- `LoginResponse` doit remplir les sous-messages de premier niveau ;
- `version_response` doit être poussé sans requête.

### 2.4 Partie

- `connect_request` → `join_game` → `joined_game` ;
- `game_data_encoded = gzip(GameData)` ;
- frames `input_actions_encoded` en protobuf brut ;
- `debug_game_speed = 1.0` obligatoire ;
- lockstep 20 fps, pas de 50 ms ;
- hôte IA désigné par `ai_assignment_notification` ;
- `end_of_game_request` → `end_of_game_response`.

### 2.5 Steam

- shim `steam_api64.dll` + `steam_api64_o.dll` (montage de test) ;
- forçage 480 pendant `SteamAPI_Init` (montage de test) ;
- identité réelle `ilego37` / `76561198090297144` ;
- ticket 234 octets ;
- SSE : identité `76561200028960933`, ticket 0 ;
- registre `ActiveProcess` : cause des identités factices.

### 2.6 Configuration livrée

Vérifiée dans `E:\Battle Aces (Beta)\default`, copie quasi pure :

- `frontconfig-client.toml` : `port = 31001`, `address` commentée → repli
  `front-live.ext.prod.uncapped.games`, **aucune** section `[client]` ;
- `gameconfig-client.toml` : sept environnements, **un seul**
  `default = true` (`minikube-vip`) ;
- `gameconfig-server.toml` : `[server].port = 10148`, `[http].port = 20148` ;
- `steam_api64.dll` : DLL Valve 298 384 octets, pas de shim ;
- `steam_appid.txt` absent, pas de SmartSteamEmu, pas de captures.

Le dossier `Battle Aces (Beta) - free` contient le montage de test : shim,
`steam_appid.txt = 480`, configs éditées, `h2_dumps`, SSE, artefacts CreamAPI
(`cream_api.ini`, `cream_api.log`), reste non identifié
(`steam_api64.dll.new`) et un
`settings.json` Addressables modifié (`m_ProfileEvents`,
`m_DisableCatalogUpdateOnStart`, `m_IsLocalCatalogInBundle` passés à `false`).
Aucun effet réseau de ce dernier écart n'a été observé. Les deux dossiers
partagent le même `GameAssembly.dll`. Preuve :
[`preuves/2026-10-31/copie_origine_default.txt`](preuves/2026-10-31/copie_origine_default.txt).

---

## 3. Ce qui est observé mais non garanti

| Observation | Pourquoi ce n'est pas une garantie |
|---|---|
| six `h2_dumps` identiques | un seul instantané de login debug |
| une connexion TCP à l'instant du relevé | instantané, pas un maximum |
| `unified-build-version: 1.0.0` | prouvé par le code, pas capturé |
| ordre `login_response`, `version_response`, `debug_info_update` | comportement de FrontEmu, pas du serveur officiel |
| aucune utilisation de `DiscoveryService` | absence de référence dans le code analysé |
| `GameConfiguration` servie depuis un replay | choix de FrontEmu |
| `debug_game_speed = 1.0` | correctif empirique validé en jeu |
| ticket 480 validable | non testé auprès de la Steam Web API |

---

## 4. Contradictions résolues

### 4.1 Ordre du login

**Ancienne hypothèse** : `check_client_version` puis login.

**Réalité** : `steam_login_request` d'abord ; `version_response` poussé par le
serveur. `check_client_version` est du code mort.

**Source** : `h2_dumps`, `demarrage/03_contrats_front_FR.md`, journaux.

### 4.2 Nature des captures `h2_dumps`

**Ancienne hypothèse** : sessions Steam réelles.

**Réalité** : logins debug identiques, sans ticket, identité
`76561198000000000`.

**Source** : SHA-256 identiques, décodage protobuf.

### 4.3 Clés `[client]` du TOML

**Ancienne hypothèse** : `bypass_steam_auth` et `skip_version_check` sont des
interrupteurs.

**Réalité** : ces clés sont **absentes du fichier livré** (ajoutées par le
montage de test) et non référencées dans le binaire ; inertes.

**Source** : `default/frontconfig-client.toml`, recherche de chaînes,
désassemblage.

### 4.4 Relais communautaire

**Ancienne hypothèse** : le relais TLS représente le retail.

**Réalité** : projet parallèle, TLS, authentification propre. Le retail est en
clair.

**Source** : `relay/docs/SECURITE_FR.md`, `ConnectToService`.

### 4.5 App ID

**Ancienne hypothèse** : le client utilise 480.

**Réalité** : le code demande `2820350` ; le shim force `480` uniquement pour
l'initialisation native. Le build livré n'a ni `steam_appid.txt` ni shim : il
utilise la DLL Valve et l'App ID `2820350`.

**Source** : `RGameConsts.SteamApplicationId`, `STEAM_TEST_REEL`,
`default/Battle Aces_Data/Plugins/x86_64/steam_api64.dll`.

### 4.6 Compression

**Ancienne hypothèse** : tout `*_encoded` est gzippé.

**Réalité** : `GameData` oui ; les frames d'input non.

**Source** : test client, erreur `invalid wire type`.

### 4.7 Port du jeu

**Ancienne hypothèse** : `gameconfig-server.toml` dirige la connexion.

**Réalité** : le port vient du `GameConnectionInfo` du front ; le TOML n'est
qu'un repli.

**Source** : `JoinGame`, `SetServerAddress`, journaux.

### 4.8 Deux environnements `default = true`

**Ancienne hypothèse** : le fichier livré contient deux défauts et le premier
de la liste gagne.

**Réalité** : le fichier livré n'en contient qu'un, `minikube-vip`. Le second,
`local-namespace-none`, a été activé dans notre copie de travail pour viser
`127.0.0.1:10148`. Le diff des deux fichiers ne montre que cette ligne.

**Source** : `default/gameconfig-client.toml`,
[`preuves/2026-10-31/copie_origine_default.txt`](preuves/2026-10-31/copie_origine_default.txt).

---

## 5. Limites (registre : ../../LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../LEDGER/04_points_ouverts.md).



### 5.1 Steam

| Question | Impact | Mesure |
|---|---|---|
| Un ticket 480 est-il accepté par `AuthenticateUserTicket` ? | validation réelle | appel API avec clé éditeur |
| Que fait le client si le serveur refuse le ticket ? | UX, boucle de retry | test avec serveur strict |
| Combien de temps un ticket reste-t-il valide ? | politique de session | documentation Valve + test |
| Peut-on utiliser `ownersteamid` pour le partage familial ? | politique d'accès | décision produit |
| Le client appelle-t-il `CancelAuthTicket` ? | fuite de ressource | désassemblage |

### 5.2 Transport

| Question | Impact | Mesure |
|---|---|---|
| Quels en-têtes HTTP/2 exacts le client envoie-t-il ? | proxy, debug | capture `nghttp2` / Frida |
| Le client accepte-t-il un `grpc-status` non OK sans crash ? | robustesse | test |
| Quelle est la taille maximale de message acceptée ? | `GameData` | test de grosses trames |
| Le keepalive par défaut ferme-t-il les flux inactifs ? | sessions longues | test de veille |

### 5.3 Partie

| Question | Impact | Mesure |
|---|---|---|
| Le client accepte-t-il `game_ended` ? | fin autoritaire | test |
| Comment se comporte-t-il sur `disconnect_notification` ? | reconnexion | test |
| La reconnexion avec `current_game_frame` fonctionne-t-elle ? | robustesse | test de coupure |
| Les checksums sont-ils réellement comparés ? | anti-triche | test de mismatch |
| Un `GameData` minimal peut-il suffire ? | autonomie | construction et test |
| Combien d'hôtes IA simultanés ? | 2v2 | test à quatre clients |

### 5.4 Configuration

| Question | Impact | Mesure |
|---|---|---|
| Comment `isValid` et `default` sont-ils mappés ? | déterminisme | désassemblage de `RGameConfig` |
| Le build livré vise-t-il réellement `front-live.ext.prod.uncapped.games:31001` ? | déploiement | lancement sans override sur un réseau autorisé |
| `frontconfig-client.toml` est-il lu depuis le dossier du jeu ou le CWD ? | déploiement | test avec `-WorkingDirectory` |
| Le client peut-il utiliser un nom DNS ? | déploiement | test `localhost` / DNS |

---

## 6. Limites de la documentation

- Les adresses sont valables pour le build `37822` uniquement.
- Les corps IL de `RGame.dll` sont des stubs ; l'ordre est prouvé par
  `GameAssembly.dll` et les journaux.
- Les contrats protobuf viennent de `.proto` reconstruits, pas de fichiers
  officiels.
- Les tests multi-clients utilisent des identités imposées ; pas de validation
  à deux comptes Steam réels.
- La validation du ticket n'est pas implémentée dans FrontEmu.
- Les observations d'exécution (ticket Steam, captures `h2_dumps`,
  SmartSteamEmu) proviennent du **montage de test** ; la copie livrée
  `default` n'a pas été relancée dans cette campagne. Les affirmations de
  configuration sont vérifiées fichier par fichier dans cette copie.
- Le comportement du client sur les erreurs serveur est peu testé.
- La documentation ne couvre pas la simulation native (`Simulation.dll`,
  `aiprogram.dll`) : voir [`../HDRP/`](../HDRP/README.md) et
  [`../RGame/05_partie_simulation_et_gameplay.md`](../RGame/05_partie_simulation_et_gameplay.md).
- La documentation ne couvre pas l'UI : voir [`../ui_menus/`](../ui_menus/README.md).

---

## 7. Prochaines mesures recommandées

### 7.1 Priorité haute

1. **Capture HTTP/2** avec `nghttp2` ou un proxy local pour vérifier
   `unified-build-version`, `user-agent` et l'ordre des en-têtes.
2. **Validation d'un ticket 480** via `AuthenticateUserTicket` avec une clé
   éditeur, et test du refus côté client.
3. **Proxy TLS local** (stunnel/Envoy) avec le client retail, pour valider
   l'option de sécurisation.
4. **Deux comptes Steam** dans un salon, pour valider les identités et les
   invitations.

### 7.2 Priorité moyenne

5. Test de reconnexion après coupure réseau.
6. Test de checksum mismatch entre deux clients.
7. Test `game_ended` et `disconnect_notification`.
8. Construction d'un `GameData` minimal autonome.
9. Test 2v2 avec plusieurs hôtes IA.

### 7.3 Priorité basse

10. Restauration d'un seul `default = true` dans la copie de travail (le
    fichier livré n'en a qu'un).
11. Vérification du mapping `RGameEnvironment` → `EnvironmentConfig`.
12. Mesure du backoff de login Steam.

---

## 8. Maintenance

### 8.1 Fichiers à revérifier si le build change

| Fichier | Pourquoi |
|---|---|
| `GameAssembly.dll` | adresses, constantes, contrats |
| `grpc_csharp_ext.dll` | version gRPC |
| `steam_api64.dll` / `steam_api64_o.dll` | shim, exports |
| `frontconfig-client.toml` | adresse/port |
| `gameconfig-client.toml` | environnements |
| `.proto` | tags et types |

### 8.2 Empreintes de référence

**Build livré** (`E:\Battle Aces (Beta)\default`) :

| Fichier | SHA-256 |
|---|---|
| `GameAssembly.dll` | `E59D08C01479B27404778048D7E13546DBF3771F6B3912744C7C2BDF80C4E758` |
| `grpc_csharp_ext.dll` | `DDC0E268E9AB7288197FE7841D8ABC5D4B9831E737D9CF4628270312300B1A41` |
| `Battle Aces_Data\Plugins\x86_64\steam_api64.dll` (Valve) | `1DB3FD414039D3E5815A5721925DD2E0A3A9F2549603C6CAB7C49B84966A1AF3` |
| `frontconfig-client.toml` | `E4A6FDE87952F90D3F85E198EE600426FA86380A8F93178B2FE223D47392F916` |
| `gameconfig-client.toml` | `490EA9EA0554B94F58C723C7A22D1B3D93347A2EF99152760A9C8D42319C0656` |
| `gameconfig-server.toml` | `0AA616C55DC03EC429F09DC5CB7946AF08B58A96F19431337509D543B3790CD4` |

**Montage de test** (`E:\Battle Aces (Beta)\Battle Aces (Beta) - free`) :

| Fichier | SHA-256 |
|---|---|
| `steam_api64.dll` (shim) | `EEDD2ED8872391DE9CF66FBB73C121F66839B08839514BF8638005B2467268B6` |
| `steam_api64_o.dll` (Valve renommée) | `1DB3FD414039D3E5815A5721925DD2E0A3A9F2549603C6CAB7C49B84966A1AF3` |
| `frontconfig-client.toml` | `3B3F7A11275274C465C35F1CABA235227568FE0815807C4FDCAF249F4C02D72B` |
| `gameconfig-client.toml` | `5AD1C4E03CD8FDBD86E1F7217F0EF0A3BF552CD66DA195E45D412A9D89CFF938` |
| `message_stream1_1762139430672.bin` | `62A455ECD8897DC7F6ECCC7DD235D2542E61B20EFF6FCE2ABAD82D1F92E9AF5D` |

### 8.3 Règle de mise à jour

Toute affirmation nouvelle doit être ajoutée avec :

- son niveau de preuve ;
- sa source (fichier, adresse, journal) ;
- la commande ou la procédure de reproduction ;
- la date.

Ne pas remplacer une preuve par une supposition. Si une mesure contredit une
fiche, corriger la fiche et signaler la contradiction dans
[`09_echecs_et_pieges.md`](09_echecs_et_pieges.md).

---

## 9. État final

La documentation couvre :

- le boot et la configuration ;
- le transport gRPC ;
- les contrats front et jeu ;
- Steam et le relais ;
- la sécurité et les recettes ;
- les échecs et les limites.

Elle permet d'écrire :

- un serveur front minimal ;
- un serveur de partie lockstep ;
- un parseur de trames ;
- un proxy TLS local ;
- un validateur de ticket.

Elle ne permet pas encore :

- de garantir une partie compétitive sans triche ;
- de valider un ticket Battle Aces officiel sans licence ;
- de remplacer le backend officiel pour le matchmaking Steam ;
- de certifier le comportement du client sur toutes les erreurs.

Ces limites sont explicites et ne sont pas des stubs : elles correspondent à
des mesures non réalisées, listées en §5 et §7.
