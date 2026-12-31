# 09 — Échecs, pièges et approches abandonnées

**Rôle** : consigner ce qui n'a **pas** fonctionné, pourquoi, et quelle
approche remplacer. Cette fiche évite de refaire les mêmes essais et de
prendre des artefacts de test pour des preuves du retail.

**Preuves** : `serveur/analysis/STEAM_*`, journaux de test,
`serveur/frontemu/front_emu.py` (commentaires de correctifs),
`demarrage/preuves/`, `relay/docs/`.

**Renvois** : [`02_configuration_et_decouverte.md`](02_configuration_et_decouverte.md),
[`03_transport_grpc.md`](03_transport_grpc.md),
[`06_steam_et_relais.md`](06_steam_et_relais.md),
[`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Steam et identité

### 1.1 SmartSteamEmu comme chemin principal

**Essai** : lancer `SmartSteamLoader_x64.exe -launch` pour éviter d'avoir à
posséder Battle Aces.

**Symptôme** :

```text
Steam Client Name = lego37
Steam Client Id   = 76561200028960933
SteamLoginAsync: Failed to Get Authentication ticket from Steam!
ticket=0 octets
```

**Cause** : SmartSteamEmu simule l'API Steam ; il ne contacte pas Valve et ne
délivre pas de ticket signé.

**Conséquence** : identité factice, aucun ticket valide, impossible de tester
la validation serveur.

**Remplacé par** : Steam réel + shim `steam_api64.dll` forçant l'App ID 480
pendant `SteamAPI_Init`, ticket Valve de 234 octets.

**Quand SSE reste utile** : tests LAN hors ligne, quand on accepte une identité
factice et un ticket nul.

### 1.2 Forcer l'App ID 2820350 avec un vrai Steam

**Essai** : laisser le client appeler `SteamClient.Init(2820350)` sans shim.

**Symptôme** :

```text
SteamApi_Init failed with FailedGeneric - error: ConnectToGlobalUser failed.
```

**Cause** : le compte ne possède pas Battle Aces ; Steam refuse d'initialiser
un App ID non possédé.

**Remplacé par** : forçage de `480` (Spacewar) uniquement pendant
l'initialisation native. Le code managé garde `2820350` pour ses filtres.

**Limite** : un ticket 480 ne prouve pas la possession de Battle Aces.

### 1.3 Lancer `steam_api64_o.dll` directement

**Essai** : charger la DLL Valve renommée pour contourner le shim.

**Symptôme** : identité SSE `76561200028960933` et ticket nul.

**Cause** : `HKCU\Software\Valve\Steam\ActiveProcess` pointe encore vers
SmartSteamEmu après un lancement par le loader.

**Correctif** : restaurer `SteamClientDll`, `SteamClientDll64` et `pid` vers
Steam, puis relancer sans SmartSteamLoader. Voir
[`06_steam_et_relais.md`](06_steam_et_relais.md) §6.

### 1.4 Croire que `bypass_steam_auth` désactive le ticket

**Essai** : ajouter `bypass_steam_auth = true` dans
`frontconfig-client.toml` en espérant un login sans ticket.

**Symptôme** : aucun changement ; le client appelle toujours
`GetAuthSessionTicketAsync(10)` quand Steam est initialisé.

**Cause** : la clé est **absente du fichier livré** (ajout local), et elle
n'est référencée ni dans `GameAssembly.dll` ni dans les chaînes analysées.
C'est une clé inerte.

**Réalité** : le seul « bypass » est le chemin debug déclenché par
`SteamClient.initialized == false`. Il produit un login **sans ticket** et une
identité de repli.

### 1.5 Croire que `skip_version_check` et `dev_mode` changent le login

Même cause : clés non référencées. Le client envoie `steam_login_request` en
premier et attend `version_response` poussé par le serveur. Ces clés ne
remplacent ni l'un ni l'autre.

### 1.6 Deux clients avec le même compte Steam

**Essai** : lancer deux processus pour tester un salon à deux membres.

**Symptôme** : un seul membre distinct ; les invitations et compteurs ne sont
pas représentatifs.

**Cause** : Steam lie une session à un compte ; deux processus du même compte
ne créent pas deux identités.

**Solution** : utiliser un second compte Steam. Non réalisé à ce jour.

### 1.7 Empiler CreamAPI, SmartSteamEmu et le shim

**Symptôme** : identité incohérente, ticket absent, ou impossible de savoir
quelle DLL Steam est réellement chargée.

**Cause** : le dossier de travail contient des artefacts de plusieurs
approches :

- `cream_api.ini`, `cream_api.log` (CreamAPI v5.3.0) et
  `steam_api64.dll.new` (rôle non identifié) ;
- `SmartSteamEmu/`, `SSELauncher.exe`, `config.xml` ;
- le shim actuel `steam_api64.dll` (275 968 o) + `steam_api64_o.dll` ;
- deux `steam_appid.txt` (`480`).

**Règle** : une seule couche Steam à la fois. Pour le shim, vérifier
`steam_api64_relay_installed.json` et la taille de `steam_api64.dll`. Pour un
test CreamAPI, restaurer la DLL Valve et retirer le shim. Ne pas diagnostiquer
un ticket manquant sans avoir identifié la DLL chargée.

Voir [`06_steam_et_relais.md`](06_steam_et_relais.md) §4.5.

---

## 2. Transport et protocole

### 2.1 TLS direct vers le client retail

**Essai** : exposer le front en TLS et pointer `-frontoverride` dessus.

**Symptôme** : échec de connexion, handshake HTTP/2 impossible.

**Cause** : `ConnectToService` appelle `ChannelCredentials.Insecure` et ne
passe aucune `ChannelOption`. Le client n'envoie pas de ClientHello.

**Solutions** :

- proxy local h2c → TLS ;
- patch du client ;
- réseau de confiance.

Voir [`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md) §5.

### 2.2 Utiliser le relais communautaire comme référence retail

**Essai** : prendre `70.113.101.244:47623` (TLS) pour le comportement du
build retail.

**Erreur** : le relais est un projet parallèle, avec TLS et sa propre
authentification. Le retail parle en clair, sans TLS, et ne connaît pas ce
relais.

**Règle** : le relais est une source de comparaison, pas une preuve
d'exécution du build `37822`.

### 2.3 Attendre `check_client_version`

**Essai** : implémenter un serveur qui attend `check_client_version` avant de
répondre au login.

**Symptôme** : le client envoie `steam_login_request` en premier ; le serveur
ne répond jamais ; le menu reste bloqué.

**Cause** : dans ce build, `CheckClientVersion()` est du code mort. Le client
n'envoie pas `check_client_version`.

**Correctif** : pousser `version_response` immédiatement après
`login_response`, sans attendre de requête.

### 2.4 Croire que `h2_dumps` contient le login Steam réel

**Erreur** : analyser les six fichiers comme des sessions distinctes.

**Réalité** :

- les six fichiers ont le même SHA-256 ;
- `steam_id = 76561198000000000` ;
- `steam_auth_ticket` absent ;
- `dev_login_data` vide.

Ce sont des logins **debug**. Le login réel utilise `76561198090297144` et un
ticket de 234 octets.

### 2.5 Gzipper les trames d'input

**Essai** : envoyer `InputActionsEncoded.input_actions = gzip(InputActions)`
dans le flux de frames.

**Symptôme** :

```text
Protocol message contained a tag with an invalid wire type
```

**Cause** : dans le flux, le client fait `InputActions.Parser.ParseFrom` sur
du protobuf **brut**. Le gzip ne concerne que `JoinedGame.game_data_encoded`.

**Correctif** : `input_actions_encoded.input_actions = ia.SerializeToString()`.

### 2.6 Gzipper `GameData`… ou oublier de le faire

Deux erreurs symétriques :

- `game_data_encoded` non gzippé → parsing impossible ;
- `input_actions_encoded` gzippé → `invalid wire type`.

Règle : `GameData` = gzip ; frames = brut.

### 2.7 Omettre `debug_game_speed`

**Symptôme** : pod d'atterrissage et animations de spawn figés ; time scale à
zéro pendant tout le match.

**Cause** : le client lit `debug_game_speed` à chaque trame. Un champ absent
vaut `0`, et comme toutes les trames valent `0`, aucun changement n'est
détecté.

**Correctif** : envoyer `1.0` dans chaque `InputActions`.

### 2.8 Envoyer `joined_game` avant `connect_request`

**Symptôme** : le client ignore le message ou échoue au join.

**Cause** : la session de partie n'est pas encore établie.

**Correctif** : respecter `connect_request` → `connect_response` →
`join_game` → `joined_game`.

### 2.9 Utiliser `DiscoveryService` comme mécanisme de découverte

**Essai** : implémenter la découverte d'environnements et attendre que le
client l'appelle.

**Symptôme** : aucun appel.

**Cause** : le client retail ne référence pas `DiscoveryServiceClient`. Le
front est choisi par `-frontoverride` ou `frontconfig-client.toml`.

**Correctif** : ne pas en dépendre. L'implémenter seulement pour compatibilité.

### 2.10 Croire que `get_filtered_environments` est envoyé au login

Même erreur : le message existe, mais le client ne l'envoie pas dans les
sessions observées. Le login ne doit pas en dépendre.

---

## 3. Partie et simulation

### 3.1 Démarrer avant `ready_to_play`

**Symptôme** : unités sans modèle, objectifs de tutoriel déjà validés, IA qui
plante.

**Cause** : le client n'a pas fini de charger la carte et les prefabs.

**Correctif** : attendre tous les joueurs prêts, avec un délai de
préchargement optionnel.

### 3.2 Attendre indéfiniment l'hôte IA

**Symptôme** : blocage sur l'écran de chargement.

**Cause** : l'hôte IA ne s'est jamais connecté ou s'est déconnecté avant la
frame 0.

**Correctif** : grâce (`ai_grace_ms`), timeout, ou démarrage sans IA avec
rattrapage à la reconnexion.

### 3.3 Rejouer l'historique à une session déjà démarrée

**Symptôme** : désynchronisation, surtout à la deuxième partie de la même
session.

**Cause** : `attach_late_session` renvoie tout l'historique sans vérifier que
la session l'a déjà reçu.

**Correctif** : suivre un état `started` par session et ne rejouer qu'une
fois.

### 3.4 Oublier le rattrapage d'une session tardive

**Symptôme** : l'hôte IA démarre à la frame courante et rate les actions
scriptées du début (par exemple les `create_entity` du tutoriel).

**Correctif** : envoyer `game_started` puis les frames `0..n-1` avant les
frames en direct.

### 3.5 Laisser `profile_id` court

**Symptôme** :

```text
ArgumentOutOfRangeException
```

**Cause** : `WatermarkVM` fait `ID.Substring(ID.Length - 16, 16)` sans vérifier
la longueur.

**Correctif** : au moins 16 caractères ; FrontEmu utilise l'ID Steam sur
17 chiffres.

### 3.6 Laisser un slot cosmétique à `id = 0`

**Symptôme** : crash au chargement du profil dans `CosmeticItemTable`.

**Correctif** : omettre les slots non utilisés ; ne pas envoyer d'ID nul.

### 3.7 Envoyer `lobby_game_data` vide

**Symptôme** :

```text
NullReferenceException dans GlobalConfig.FromProto
```

**Cause** : le champ est présent mais `global` est nul ; le client déréférence
sans test.

**Correctif** : omettre complètement le champ si l'on n'a pas de `GameConfig`
complet.

### 3.8 Laisser `last_game_info` ou `last_session`

**Symptôme** : le client propose de reprendre une partie fantôme, puis échoue.

**Correctif** : effacer explicitement ces champs dans `LoginResponse`.

### 3.9 Envoyer un `LoginResponse` trop minimal

**Symptôme** : crash dans un écran qui lit un sous-message absent.

**Cause** : le code C# déréférence sans test les sous-messages des champs de
premier niveau reçus.

**Correctif** : remplir tous les sous-messages atteignables, puis retirer ceux
qui doivent rester absents. Voir
[`04_contrats_front.md`](04_contrats_front.md) §5.2.

### 3.10 Croire que `JoinedGame.input_actions_encoded` est gzippé

Le champ existe, mais FrontEmu ne l'utilise pas et aucun test récent ne
confirme son encodage. Ne pas s'appuyer dessus pour l'historique initial.

---

## 4. Configuration

### 4.1 Passer un schéma à `-frontoverride`

```text
-frontoverride https://127.0.0.1:10148    ❌
-frontoverride 127.0.0.1:10148            ✅
```

Le parseur découpe sur `:` en exactement deux parties. Un schéma ajoute des
deux-points et fait échouer le découpage ; le serveur journalise
`Cannot properly split ...`.

### 4.2 Passer seulement une adresse

```text
-frontoverride 127.0.0.1    ❌ (une seule partie)
```

Le port reste celui du TOML ou la valeur par défaut.

### 4.3 Lancer depuis un autre répertoire

**Symptôme** : le client lit un autre TOML, ou aucun, et vise
`front-live.ext.prod.uncapped.games`.

**Cause** : `GetConfigFileLocation` cherche des chemins relatifs au répertoire
de travail.

**Correctif** : lancer avec `-WorkingDirectory` correct ou un raccourci dont
« Démarrer dans » pointe vers le dossier du jeu.

### 4.4 Deux environnements `default = true` après édition locale

**Symptôme** : `gameconfig-client.toml` contient `local-namespace-none` et
`minikube-vip` tous deux marqués par défaut ; le premier de la liste gagne.

**Cause** : le fichier **livré** n'a qu'un seul défaut (`minikube-vip`). C'est
notre montage de test qui a passé `local-namespace-none` à `default = true`
pour viser `127.0.0.1:10148`. L'ambiguïté est donc un artefact local, pas un
défaut du build.

**Correctif** : comparer avec `E:\Battle Aces (Beta)\default`, restaurer un
seul `default = true`, ou utiliser `-frontoverride`.

### 4.5 Croire que `gameconfig-server.toml` dirige la partie

Le port `10148` chargé depuis `server config.toml` est un **repli**. Le port
réel vient du `GameConnectionInfo` renvoyé par le front.

**Correctif** : renvoyer une adresse/port joignables dans
`create_game_response` et `joined_game`.

### 4.6 Confondre port front et port jeu

Dans le montage local, FrontEmu expose les deux sur `10148`. Ce n'est pas une
obligation : un serveur peut utiliser deux ports ou deux hôtes. Le client
ouvre une nouvelle connexion vers l'adresse du `GameConnectionInfo`.

### 4.7 Prendre la copie de travail pour le build livré

**Erreur** : analyser les configs, la DLL Steam ou les captures du dossier
`Battle Aces (Beta) - free` comme si c'étaient les fichiers livrés.

**Réalité** : ce dossier contient le montage de test — shim
`steam_api64.dll`, `steam_api64_o.dll`, `steam_appid.txt = 480`,
SmartSteamEmu, configs éditées, `h2_dumps`, journaux. La copie quasi pure est
`E:\Battle Aces (Beta)\default`.

**Règle** : toute affirmation « retail » se vérifie dans `default` ou dans
`GameAssembly.dll` (hash identique dans les deux dossiers). Les écarts du
montage sont listés dans
[`preuves/2026-10-31/copie_origine_default.txt`](preuves/2026-10-31/copie_origine_default.txt).

**Exemples concrets** :

- `[client]` de `frontconfig-client.toml` : ajouté par nous, absent du livré ;
- port front `10148` : édition locale ; le livré utilise `31001` (prod) ;
- deux `default = true` : édition locale ; le livré n'en a qu'un ;
- App ID `480` : injecté par `steam_appid.txt` + shim ; le livré demande
  `2820350` avec la DLL Valve ;
- `StreamingAssets\aa\settings.json` : trois drapeaux Addressables modifiés
  dans le montage (`m_ProfileEvents`, `m_DisableCatalogUpdateOnStart`,
  `m_IsLocalCatalogInBundle`) ; aucun effet réseau observé ;
- `cream_api.*`, `SmartSteamEmu`, `steam_api64.dll.new` : artefacts d'essais
  antérieurs, absents du livré.

---

## 5. Outils et analyse

### 5.1 Chercher du code C# dans `Battle Aces_Data\Managed`

**Symptôme** : dossier vide.

**Cause** : build IL2CPP ; le code est compilé dans `GameAssembly.dll`.

**Correctif** : utiliser `GameAssembly.dll`, `work/DiffableCs` pour les
signatures, et REA pour le désassemblage.

### 5.2 Prendre un instantané de ports pour une vérité

**Essai** : conclure qu'il n'y a qu'une connexion TCP parce qu'un relevé n'en
montre qu'une.

**Erreur** : le relevé est un instantané ; les canaux front et jeu ne sont pas
ouverts au même moment.

**Correctif** : corréler avec les journaux (`Service: front` puis
`Service: game`).

### 5.3 Utiliser `find_str_ref.py` avec l'ancien chemin de DLL

**Symptôme** : aucune référence trouvée.

**Cause** : le script contient encore un chemin de DLL erroné.

**Correctif** : mettre à jour le chemin avant réutilisation, ou utiliser
`il2cpp_disasm.py` / `names_index.tsv`.

### 5.4 Prendre les commentaires de FrontEmu pour des preuves

Certains commentaires sont historiques ou décrivent une intention, pas l'état
actuel. Exemple : `JoinedGame.input_actions_encoded` gzippé.

**Règle** : vérifier dans le code actif et, si possible, par un test client.

### 5.5 Confondre les builds

Le client Unity 6 (`E:\BattleAcesPlayer\BattleAces.exe`, PID observé `51360`)
n'est pas le build retail. Les adresses, les contrats et les comportements
peuvent différer.

**Règle** : toujours noter le build (`37822`) et le chemin utilisé.

---

## 6. Sécurité

### 6.1 Croire que le shim Steam sécurise le login

Le shim force un App ID et fusionne des amis. Il ne valide aucun ticket et ne
chiffre rien.

### 6.2 Journaliser le ticket

Le ticket est un secret réutilisable au moins pendant sa durée de vie. Le
journaliser en clair dans `front_emu.log` est une fuite.

**Correctif** : journaliser la taille et l'identité, jamais les octets.

### 6.3 Accepter un login sans ticket en production

C'est le comportement par défaut de FrontEmu. Un serveur exposé doit refuser.

### 6.4 Croire que la validation des entrées empêche la triche

La simulation tourne chez le client. Un client modifié peut lire des
informations cachées ou modifier son résultat local. Seule une simulation
autoritaire corrige cela.

### 6.5 Exposer le front en clair sur Internet

Le ticket et tout le profil transitent en clair. À proscrire.

---

## 7. Tableau récapitulatif

| Approche | Résultat | Remplacée par |
|---|---|---|
| SmartSteamEmu comme chemin réel | identité factice, ticket 0 | Steam réel + shim 480 |
| forcer 2820350 sans licence | `ConnectToGlobalUser failed` | forçage 480 pendant `SteamAPI_Init` |
| TLS direct | handshake échoué | proxy local h2c → TLS |
| attendre `check_client_version` | menu bloqué | pousser `version_response` |
| `h2_dumps` = login réel | faux | login debug identifié |
| gzip sur les frames | `invalid wire type` | protobuf brut |
| `debug_game_speed` absent | animations figées | `1.0` |
| démarrer avant `ready_to_play` | unités sans modèle | attendre les prêts |
| attendre l'IA sans timeout | blocage | grâce + rattrapage |
| rejouer l'historique deux fois | désync | état `started` |
| `profile_id` court | `ArgumentOutOfRangeException` | ≥ 16 caractères |
| cosmétique `id = 0` | crash `CosmeticItemTable` | omettre |
| `lobby_game_data` vide | `NullReferenceException` | omettre |
| `last_game_info` vide | reprise fantôme | effacer |
| `-frontoverride` avec schéma | découpage échoué | `adresse:port` |
| mauvais répertoire de travail | mauvais TOML | `-WorkingDirectory` |
| deux `default = true` après édition locale | choix ambigu | un seul défaut, ou `-frontoverride` |
| `DiscoveryService` attendu | aucun appel | configuration locale |
| `bypass_steam_auth` | inerte | validation serveur |
| ticket dans les logs | fuite | taille seulement |
| front en clair sur Internet | interception | TLS/proxy/VPN |
| validation d'inputs = anti-triche | insuffisant | simulation autoritaire |

---

## 8. Limites (registre : ../../LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../LEDGER/04_points_ouverts.md).



- deux comptes Steam réels dans un même salon ;
- validation d'un ticket 480 par la Steam Web API ;
- comportement du client quand le serveur refuse le ticket ;
- capture des en-têtes HTTP/2 réels ;
- proxy TLS local avec le client retail ;
- reconnexion après coupure réseau ;
- checksums mismatch entre deux clients ;
- partie 2v2 avec hôtes IA multiples.

Voir [`10_etat_limites_et_questions.md`](10_etat_limites_et_questions.md).
