# 06 — Steam et relais

**Rôle** : documenter la couche Steam du client retail : initialisation
Facepunch, App ID, ticket d'authentification, chemins debug et réel, shim
`steam_api64.dll`, amis, rich presence et pièges de registre. C'est la fiche
qui distingue ce qui est **prouvé en exécution** de ce qui n'est qu'un
montage de test.

**Preuves** : `serveur/analysis/STEAM_TEST_REEL_20261026_FR.md`,
`serveur/analysis/STEAM_REGISTRE_SMARTSTEAMEMU_FR.md`,
`serveur/analysis/STEAM_MATCHMAKING_FR.md`,
`serveur/analysis/disasm_steamlogin_movenext.txt`,
`serveur/analysis/disasm_front_ctor_login.txt`,
`relay/shim/README_FR.md`, `relay/docs/AMIS_PHASE2D_FR.md`,
journaux `Player.log` et `front_emu.log` du 26/10/2026.

**Renvois** : [`04_contrats_front.md`](04_contrats_front.md),
[`05_contrats_game_et_discovery.md`](05_contrats_game_et_discovery.md),
[`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md).

Dernière mise à jour : 31/10/2026.

---

## 1. Bibliothèque utilisée

| Élément | Valeur | Preuve |
|---|---|---|
| Binding Steam | Facepunch.Steamworks.Win64 | assembly dans `GameAssembly.dll` |
| DLL native livrée | `steam_api64.dll` Valve, 298 384 o | copie `default` |
| DLL native du montage | shim 275 968 o + `steam_api64_o.dll` Valve | dossier de travail |
| App ID demandé par le code | `2820350` | `RGameConsts.SteamApplicationId` |
| App ID initialisé dans le montage | `480` | `steam_appid.txt`, shim |
| Compte de test | `ilego37` / `76561198090297144` | `Player.log` |
| Ticket réel observé | 234 octets | `front_emu.log` |

Le client n'utilise pas l'API Steamworks C# officielle de Valve : il utilise
Facepunch, qui expose `SteamClient`, `SteamUser`, `SteamFriends`,
`SteamInventory`, `SteamUtils` et `SteamRichPresence` comme types managés.
Ces types sont visibles dans `GameAssembly.dll` et dans
`methods_steam.txt`.

### 1.1 Build livré et montage de test

| Élément | Copie livrée (`default`) | Montage de test |
|---|---|---|
| `steam_api64.dll` | Valve, 298 384 o, SHA-256 `1DB3FD41…66A1AF3` | shim 275 968 o |
| `steam_api64_o.dll` | absent | DLL Valve renommée |
| `steam_appid.txt` | **absent** | présent (racine + `Plugins`), `480` |
| SmartSteamEmu / `SSELauncher.exe` | absents | présents |
| `h2_dumps`, journaux de test, captures | absents | présents |

Conséquence : l'App ID `480` et le ticket de 234 octets sont des artefacts du
**montage de test**. Le build livré appelle `SteamClient.Init(2820350)` avec la
DLL Valve et échoue sur un compte qui ne possède pas Battle Aces. Toute
affirmation sur le comportement Steam « retail » doit être vérifiée dans
`default` ou dans `GameAssembly.dll`, pas dans les fichiers ajoutés au dossier
de travail. Preuve :
[`preuves/2026-10-31/copie_origine_default.txt`](preuves/2026-10-31/copie_origine_default.txt).

---

## 2. Initialisation

### 2.1 Appel

Le client appelle :

```csharp
SteamClient.Init(2820350);          // App ID retail Battle Aces
```

`SteamClient.Init` a pour signature `Void Init(UInt32, Boolean)` ; le second
paramètre (`asyncCallbacks`) vaut `true` par défaut. L'App ID `2820350` est la
constante `RGameConsts.SteamApplicationId`.

Un vrai client Steam refuse cet App ID si le compte connecté ne possède pas
Battle Aces :

```text
SteamApi_Init failed with FailedGeneric - error: ConnectToGlobalUser failed.
```

La copie livrée ne contient **aucun forçage** : ni `steam_appid.txt`, ni shim.
C'est la raison du montage de test : le shim force `480` (Spacewar) **au moment
de l'initialisation native uniquement**, puis le code managé continue de croire
à `2820350`.

### 2.2 Ce que l'initialisation produit

`Player.log` du 26/10/2026 :

```text
SteamInternal_SetMinidumpSteamID:  Caching Steam ID:  76561198090297144
Steam Initialized!
  > [Steam Client Name]   = ilego37
  > [Steam Client Id]     = 76561198090297144
  > [Steam IP Country]    = FR
  > [Steam Game Language] = english
```

Le client journalise aussi le nom et l'identité dans `FrontServerIntegration`
avant le login. Ces valeurs viennent de `SteamClient.Name` et
`SteamClient.SteamId`, pas du ticket.

### 2.3 État `initialized`

`FrontServerIntegration.Login` (`0x183E3CEA0`) teste un booléen statique de
`SteamClient` :

```text
rcx = [SteamClient + 0xb8]      ; objet statique
cmp byte ptr [rcx], 0           ; champ initialized
jne  → SteamLoginAsync
      → sinon : LogWarning("Steam not initialized! ... using debug path...")
                BuildDebugLogin(...)
```

C'est **le seul interrupteur** entre login réel et login debug. Aucune clé
TOML, aucun argument de ligne de commande ne le change.

---

## 3. Ticket d'authentification

### 3.1 Obtention

`FrontServerIntegration.SteamLoginAsync` (`0x183E3CB70`) :

```text
SteamUser.GetAuthSessionTicketAsync(10.0)
  → AuthTicket
  → SteamLoginRequestData.steam_auth_ticket = ticket.Data
  → player_handle.steam_id = SteamClient.SteamId
  → FrontServerConsumer.steam_login_request
```

Le délai de 10 secondes est un timeout d'attente du ticket. En cas d'échec :

```text
SteamLoginAsync: Failed to Get Authentication ticket from Steam!
```

Le code journalise aussi :

```text
Waiting <n> seconds for Steam Login retry backoff...
Connection changed during steam authentication ticket request - cancel request.
```

Il existe donc un backoff de reconnexion autour de la demande de ticket. Sa
valeur exacte n'est pas documentée.

### 3.2 Ce que contient le ticket

Un ticket Valve est un blob binaire opaque, signé par Steam, lié à :

- l'App ID pour lequel il a été émis ;
- l'identité Steam (`steamid`) ;
- une durée de validité ;
- éventuellement une identité de propriétaire (`ownersteamid`) différente en
  cas de partage familial.

Le client ne l'interprète pas : il le transmet tel quel dans
`steam_auth_ticket`.

### 3.3 Trois cas observés

| Cas | Identité | Ticket | Source |
|---|---|---:|---|
| Login Steam réel, App ID 480 forcé | `76561198090297144` (`ilego37`) | 234 octets | 26/10/2026 |
| Login debug (Steam non initialisé) | `76561198000000000` | absent | `h2_dumps` |
| SmartSteamEmu | `76561200028960933` (`lego37`) | 0 octet | SSE |

**Ne pas confondre** : les six captures `h2_dumps` sont des logins debug. Elles
ne prouvent ni la présence ni l'absence d'un ticket dans le chemin réel. Le
seul ticket réel documenté est celui du 26/10/2026.

### 3.4 Validation côté serveur

Le client ne valide rien : il envoie. FrontEmu journalise :

```text
login STEAM : name='ilego37' steam_id=76561198090297144 ticket=234 octets
```

mais ne vérifie pas la signature. Pour valider, un serveur doit appeler la
Steam Web API :

```http
GET https://api.steampowered.com/ISteamUserAuth/AuthenticateUserTicket/v1/
    ?key=<publisher_key>
    &appid=<appid>
    &ticket=<hex_ticket>
```

La réponse contient `steamid`, `ownersteamid`, `vacbanned`,
`publisherbanned` et un code de résultat. Il faut ensuite :

1. vérifier que `appid` correspond à celui du ticket ;
2. vérifier que `steamid` correspond au `player_handle.steam_id` déclaré ;
3. refuser `vacbanned` / `publisherbanned` selon la politique ;
4. lier le ticket à la session serveur et ne pas le revalider à chaque message.

Un ticket émis pour `480` ne peut pas être validé comme ticket Battle Aces
auprès d'un backend officiel : l'App ID fait partie de la preuve.

---

## 4. Le shim `steam_api64.dll`

### 4.1 Architecture

```text
Battle Aces.exe
  └─ charge steam_api64.dll        (shim relais, 275 968 octets)
       ├─ forwarde 1 037 exports vers steam_api64_o.dll (Valve, 298 384 o)
       ├─ surcharge 27 fonctions plates (amis, rich presence)
       ├─ surcharge SteamAPI_Init / SteamAPI_InitSafe
       │    └─ pose SteamAppId=480 / SteamGameId=480
       └─ lit relay/state/friends.txt et l'injecte dans la liste d'amis
```

Le shim ne modifie pas le client et ne touche pas au code managé. Il reste sur
la surface d'export de la DLL Valve : si la DLL change de version, les offsets
d'export peuvent changer.

### 4.2 Ce qui est surchargé

- `SteamAPI_Init`, `SteamAPI_InitSafe` : forçage de l'App ID ;
- fonctions plates de `ISteamFriends` : nombre d'amis, nom, état, relation,
  `HasFriend`, `GetFriendGamePlayed`, avatars ;
- rich presence : lecture/écriture des clés utilisées par le jeu ;
- pas de callbacks Steam, pas d'overlay natif, pas de matchmaking.

L'accesseur `SteamAPI_SteamFriends_v017` reste celui du backend Valve : les
amis du relais sont **fusionnés** avec les amis réels, pas substitués.

### 4.3 Configuration

`steam_api64_relay.ini` (UTF-16) :

| Clé | Rôle |
|---|---|
| `friends_file` | chemin de `friends.txt` |
| `log_file` | journal du shim |
| `log_level` | `info`, `debug` |
| `poll_ms` | période de relecture |

Variables d'environnement prioritaires : `BA_RELAY_FRIENDS`, `BA_RELAY_LOG`,
`BA_RELAY_LOG_LEVEL`, `BA_RELAY_INI`, `BA_RELAY_STEAM_APPID`.

`BA_RELAY_STEAM_APPID` vaut `480` par défaut ; `0` désactive le forçage.

### 4.4 Portée

Le shim sert à deux choses distinctes :

1. **tests Steam réels** : obtenir une identité et un ticket Valve malgré
   l'absence de licence Battle Aces ;
2. **amis du relais** : afficher les joueurs de `friends.txt` dans l'UI native.

Il ne fournit **pas** :

- un matchmaking Steam officiel ;
- une validation de ticket ;
- une simulation de serveur ;
- une licence Battle Aces.

### 4.5 CreamAPI : artefact antérieur au shim

Le montage contient encore des fichiers CreamAPI dans
`Battle Aces_Data\Plugins\x86_64\`, ainsi que d'autres restes :

```text
cream_api.ini                       (CreamAPI v5.3.0)
cream_api.log
steam_api64.dll.new                 (1 958 912 o, rôle non identifié)
steam_api64.dll.bak_20261025_042924 (298 384 o, DLL Valve)
```

`cream_api.ini` : `appid = 480`, `orgapi64 = steam_api64_o.dll`,
`unlockall = false`, `extraprotection = false`.

`cream_api.log` :

```text
CreamAPI v5.3.0 ...
[steam] appid 480
[steam] orgapi64 steam_api64_o.dll
Original Valve API found and loaded D:/Battle Aces (Beta) - free/.../steam_api64_o.dll
```

Le chemin `D:/...` prouve que le log vient d'une copie antérieure. CreamAPI
n'est **pas** le mécanisme actif : `steam_api64.dll` est aujourd'hui le shim du
relais, et `steam_api64_relay_installed.json` confirme les hashes. CreamAPI ne
fournit ni les amis du relais ni le forçage d'App ID du shim ; il est absent de
la copie livrée. Ne pas le réactiver sans raison : il n'apporte rien au
protocole et brouille l'identification de la DLL chargée.

---

## 5. Amis et rich presence

### 5.1 Amis

`UncappedSteamFriends.Initialize` (`0x183E733A0`) et
`UncappedSteamFriends.SteamOverlayAddFriend` (`0x183E74100`) alimentent le
panneau AMIS. `FriendCountModel` lit `UncappedSteamFriends` pour le badge.

Résultat observé le 26/10/2026 :

```text
FRIENDS
2 in game / 4 online

Bob      1500  StatusStandard   (relais)
Carol    1500  StatusStandard   (relais)
Ovan           Away             (Steam réel)
sherpounette   Away             (Steam réel)
... amis Steam hors ligne ...
```

Le badge compte les joueurs du relais « en jeu ». Les entrées Bob/Carol
viennent de `relay/state/friends.txt` ; les autres sont de vrais amis Steam.

### 5.2 Rich presence

Types et méthodes prouvés :

| Élément | Adresse | Rôle |
|---|---|---|
| `SteamRichPresence.Init` | `0x183E8E3D0` | initialise la présence avec joueur, front, mode, cosmétiques, note |
| `FrontServerIntegration.UpdateInvitableSteamRichPresence` | `0x183E36060` | met à jour l'état « invitable » |
| `FrontServerIntegration.UpdateSteamRichPresenceOnLeftGame` | `0x183E3E6C0` | remet l'état hors partie |
| `FrontServerIntegration.OnGameRichPresenceJoinRequested` | `0x183E3EB00` | traite une demande de rejoindre |
| `ProtocolUtil.TryBuildSteamGameRichPresenceJoinRequestedSignal` | `0x183DC7070` | convertit l'invitation en signal interne |

Une invitation rich presence ne crée pas de session : elle doit être traitée
par le front (party/lobby). Le shim expose les clés, pas la logique.

### 5.3 Filtre « joue à Battle Aces »

Le code managé garde `RGameConsts.SteamApplicationId = 2820350` pour le filtre
« ce joueur joue à Battle Aces ». Le shim force `480` uniquement pendant
`SteamAPI_Init` ; il ne change pas cette constante. C'est pourquoi l'overlay
Steam voit le jeu comme Spacewar alors que l'UI du jeu filtre sur `2820350`.

---

## 6. Le piège SmartSteamEmu

### 6.1 Symptôme

Après un lancement par `SmartSteamLoader_x64.exe`, le client affiche :

```text
Steam Client Name = lego37
Steam Client Id   = 76561200028960933
```

et `SteamLoginAsync` échoue :

```text
SteamLoginAsync: Failed to Get Authentication ticket from Steam!
```

### 6.2 Cause

SmartSteamLoader écrit dans le registre, à chaque lancement :

```text
HKCU\Software\Valve\Steam\ActiveProcess
    SteamClientDll   = ...\SmartSteamEmu\SmartSteamEmu.dll
    SteamClientDll64 = ...\SmartSteamEmu\SmartSteamEmu64.dll
```

La vraie `steam_api64.dll` de Valve lit ces valeurs pour choisir son backend.
Tant qu'elles pointent vers SmartSteamEmu, même `steam_api64_o.dll` renvoie
l'identité SSE et aucun ticket Valve.

### 6.3 Correctif

```powershell
$steam = Get-Process steam | Select-Object -First 1
$key = "HKCU:\Software\Valve\Steam\ActiveProcess"
Set-ItemProperty $key SteamClientDll   "C:\Program Files (x86)\Steam\steamclient.dll"
Set-ItemProperty $key SteamClientDll64 "C:\Program Files (x86)\Steam\steamclient64.dll"
New-ItemProperty $key pid $steam.Id -PropertyType DWord -Force
```

Ne pas toucher `ActiveUser` : Steam l'écrit lui-même après connexion.

Le lanceur `serveur/frontemu/lancer_battle_aces.ps1` fait cette vérification
avant chaque lancement et sauvegarde l'état dans
`%TEMP%\steam_activeprocess_backup_<horodatage>.txt`.

### 6.4 Règle

Ne plus lancer `SmartSteamLoader_x64.exe` pour les tests Steam réels. Pour le
chemin LAN/SSE, il reste utilisable, mais il faut alors assumer :

- identité factice ;
- ticket nul ;
- pas de validation possible.

---

## 7. Procédure de test réel

```powershell
# 1. Vérifier/réparer le registre Steam (voir §6.3)

# 2. Construire et installer le shim
cd "E:\Battle Aces (Beta)\relay"
powershell -ExecutionPolicy Bypass -File shim\build.ps1
powershell -ExecutionPolicy Bypass -File shim\install.ps1 `
    -LogLevel debug `
    -LogFile "E:\Battle Aces (Beta)\relay\state\steam_api64_relay.log"

# 3. Démarrer FrontEmu
cd "E:\Battle Aces (Beta)\work\serveur\frontemu"
py -3.11 front_emu.py --port 10148 --bind 0.0.0.0 `
    --game-address 127.0.0.1 --game-port 10148 --feature-flags 15

# 4. Lancer le jeu SANS SmartSteamLoader
$game = "E:\Battle Aces (Beta)\Battle Aces (Beta) - free"
Start-Process (Join-Path $game "Battle Aces.exe") `
    -ArgumentList "-frontoverride 127.0.0.1:10148" -WorkingDirectory $game
```

### 7.1 Vérifications

| Fichier | Attendu |
|---|---|
| `Player.log` | `Steam Initialized!`, `ilego37`, `76561198090297144` |
| `front_emu.log` | `login STEAM`, `ticket=234 octets` |
| `steam_api64_relay.log` | `SteamAPI app id forced to 480`, `SteamAPI_Init -> true` |

### 7.2 Ce qui invalide le test

- `SteamClient Id = 76561200028960933` → SSE ou registre non réparé ;
- `ticket=0 octets` → ticket non obtenu ;
- `SteamApi_Init failed` → App ID non forcé ou Steam non lancé ;
- `Steam not initialized!` → le client a pris le chemin debug.

---

## 8. Limites

- **Un seul compte Steam** dans les tests : impossible de valider un salon à
  deux membres distincts avec le même compte.
- **Pas de matchmaking Steam officiel** : files, salons et invitations passent
  par FrontEmu.
- **Pas de validation du ticket** : FrontEmu le journalise seulement.
- **App ID 480** : le ticket est réel mais lié à Spacewar, pas à Battle Aces.
- **Overlay** : le jeu est vu comme Spacewar par Steam.
- **Shim Windows x64 uniquement** : surface d'export liée à la DLL Valve
  utilisée.
- **Pas de callbacks Steam** : les événements asynchrones (invitations,
  changements d'état) ne sont pas tous relayés.
- **Une seule identité amont par processus relais**.
- La valeur exacte du backoff de login Steam n'est pas mesurée.
- Le comportement du client si le ticket est refusé par le serveur n'est pas
  testé : FrontEmu accepte tout.

Voir [`07_securite_et_modele_de_confiance.md`](07_securite_et_modele_de_confiance.md)
pour les conséquences de sécurité et
[`09_echecs_et_pieges.md`](09_echecs_et_pieges.md) pour les approches
abandonnées.
