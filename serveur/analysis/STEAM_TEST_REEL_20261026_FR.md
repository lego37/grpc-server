# Steam reel dans le client : test du 26/10/2026

Test de bout en bout du vrai client Steam (pas SmartSteamEmu) avec l'App ID
**480** force uniquement a l'initialisation native, le proxy relais AMIS et
FrontEmu. Objectif : verifier que le client obtient une identite et un ticket
Steam reels, et que la liste d'amis native affiche a la fois les amis Steam
reels et les joueurs du relais.

Voir aussi :

- [`STEAM_MATCHMAKING_FR.md`](STEAM_MATCHMAKING_FR.md) : faisabilite d'une
  partie Steam officielle ;
- [`../../../relay/docs/AMIS_PHASE2D_FR.md`](../../../relay/docs/AMIS_PHASE2D_FR.md) :
  architecture du proxy d'amis ;
- [`../../../relay/shim/README_FR.md`](../../../relay/shim/README_FR.md) : build et
  installation du proxy.

## 1. Montage

| Element | Valeur |
| --- | --- |
| Client | `E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe` |
| Lancement | direct, **sans** `SmartSteamLoader_x64.exe` |
| Argument | `-frontoverride 127.0.0.1:10148` |
| FrontEmu | `front_emu.py --port 10148 --feature-flags 15` |
| DLL Steam | proxy relais (`steam_api64.dll`) + Valve renomme `steam_api64_o.dll` |
| App ID force | 480 via `BA_RELAY_STEAM_APPID` (defaut) |
| Compte Steam | `ilego37` (`76561198090297144`) |

Le client appelle `SteamClient.Init(2820350)` (App ID retail Battle Aces). Un
vrai client Steam refuse cet App ID quand le compte ne le possede pas :
`SteamApi_Init failed with FailedGeneric - error: ConnectToGlobalUser failed.`
Le proxy surcharge `SteamAPI_Init` / `SteamAPI_InitSafe` et pose
`SteamAppId=480` / `SteamGameId=480` dans l'environnement juste avant l'appel a
la DLL Valve. Le code manage garde `RGameConsts.SteamApplicationId = 2820350`
pour le filtre « joue a Battle Aces ».

Le client Facepunch du jeu appelle bien `SteamAPI_Init` (verifie dans les
chaines de `GameAssembly.dll`), pas `SteamInternal_SteamAPI_Init` : la
surcharge du proxy est donc effective.

## 2. Resultats

### 2.1 Initialisation et ticket reels

`Player.log` :

```text
SteamInternal_SetMinidumpSteamID:  Caching Steam ID:  76561198090297144
Steam Initialized!
  > [Steam Client Name]   = ilego37
  > [Steam Client Id]     = 76561198090297144
  > [Steam IP Country]    = FR
  > [Steam Game Language] = english
```

`front_emu.log` :

```text
[05:00:17] <<< steam_login_request { ... steam_id: 76561198090297144
            steam_auth_ticket: "..." ... }
[05:00:17]     login STEAM : name='ilego37' steam_id=76561198090297144
               ticket=234 octets
[05:00:17] >>> ... login_response { ... }
```

Le login n'a plus besoin du ticket vide ni du fallback de 5 s : le ticket
reel fait **234 octets** et le profil est servi immediatement.

`steam_api64_relay.log` :

```text
[info] friends=E:\Battle Aces (Beta)\relay\state\friends.txt
[info] SteamAPI app id forced to 480
[info] SteamAPI_Init -> true
```

### 2.2 Liste d'amis native

Panneau AMIS du menu principal :

```text
FRIENDS
2 in game / 4 online

Bob      1500  StatusStandard   (relais)
Carol    1500  StatusStandard   (relais)
Ovan           Away             (Steam reel)
sherpounette   Away             (Steam reel)
... 20+ amis Steam hors ligne ...
```

Le proxy fusionne :

- les amis reels servis par le backend Valve (`GetFriendPersonaName(...) ->
  backend "BiBiplay"`, etc.) ;
- les joueurs du relais (`GetFriendPersonaName(79169681269556799) -> "Bob"`,
  `GetFriendGamePlayed(...) -> app 2820350`).

Le badge `FRIENDS` affiche **2**, le nombre de joueurs du relais « en jeu ».
Les deux entrees Bob/Carol viennent de `relay/state/friends.txt` ; les autres
sont de vrais amis Steam.

### 2.3 Retour a SmartSteamEmu

Meme proxy installe, lancement par `SmartSteamLoader_x64.exe -launch` :

```text
Player.log : Steam Client Name = lego37
             Steam Client Id   = 76561200028960933   (identite SSE)
front_emu.log : login STEAM : steam_id=76561200028960933 ticket=0 octets
relay log : GetFriendPersonaName(...) -> "Bob" / "Carol" (relais)
```

Le chemin LAN/SSE reste donc intact : SSE intercepte l'initialisation Steam,
le proxy continue de fusionner les amis du relais, et FrontEmu sert le profil.
Le forçage 480 ne fuit pas vers SSE (aucune tentative de connexion au vrai
Steam).

## 3. Limites

- **Un seul compte Steam** : impossible de valider un salon a deux membres
  distincts avec le meme compte. Deux processus du meme compte ne produisent
  qu'un membre ; il faut un second compte pour tester l'invitation et le
  compteur de membres.
- **Pas de matchmaking Steam officiel** : le panneau AMIS et le ticket sont
  valides, mais les files, salons et invitations passent toujours par FrontEmu.
  L'App ID 480 (Spacewar) ne peut pas servir de preuve de possession de Battle
  Aces a un backend officiel.
- **Validation serveur du ticket** : `bypass_steam_auth = true` ; FrontEmu
  journalise le ticket mais ne le valide pas aupres de Steam.
- **Overlay** : le client est vu comme Spacewar par Steam (App ID 480). C'est
  attendu pour un test avec un App ID public.

## 4. Procedure de reproduction

```powershell
# 1. Construire et installer le proxy (depuis le depot relay)
powershell -ExecutionPolicy Bypass -File shim\build.ps1
powershell -ExecutionPolicy Bypass -File shim\install.ps1 `
    -LogLevel debug `
    -LogFile "E:\Battle Aces (Beta)\relay\state\steam_api64_relay.log"

# 2. Demarrer FrontEmu
cd "E:\Battle Aces (Beta)\work\serveur\frontemu"
py -3.11 front_emu.py --port 10148 --bind 0.0.0.0 `
    --game-address 127.0.0.1 --game-port 10148 --feature-flags 15

# 3. Lancer le jeu SANS SmartSteamLoader
$game = "E:\Battle Aces (Beta)\Battle Aces (Beta) - free"
Start-Process (Join-Path $game "Battle Aces.exe") `
    -ArgumentList "-frontoverride 127.0.0.1:10148" -WorkingDirectory $game
```

Verifier `Player.log`, `front_emu.log` (`ticket=234 octets`) et
`steam_api64_relay.log` (`SteamAPI app id forced to 480`,
`SteamAPI_Init -> true`).

## 5. Note d'automatisation UI

La fenetre du jeu est en **DPI 120 (125 %)**. Un processus PowerShell non
DPI-aware voit une fenetre logique de `1038x614` et clique a des coordonnees
decalees ; les clics rates ont fait perdre du temps pendant ce test. Pour
automatiser les clics :

```powershell
[DllImport("user32.dll")]
SetProcessDpiAwarenessContext(-4)   # PER_MONITOR_AWARE_V2
```

puis utiliser la geometrie **physique** (`1298x767` ici) et les coordonnees
relevees sur une capture physique. Le panneau AMIS s'ouvre avec le bouton
`FRIENDS` a `(134, 414)` et se ferme avec `BACK` a `(1210, 711)` dans cette
configuration.

## 6. Etat

| Point | Etat |
| --- | --- |
| Initialisation Steam reelle avec App ID 480 | **OK** |
| Ticket d'authentification reel | **OK**, 234 octets |
| Login FrontEmu avec identite Steam reelle | **OK** |
| Liste d'amis native (Steam + relais) | **OK**, `2 in game / 4 online` |
| Chemin SmartSteamEmu inchange | **OK**, identite SSE + ticket 0 |
| Salon a deux comptes Steam distincts | **a faire** (2e compte requis) |
| Matchmaking Steam officiel | **non**, FrontEmu uniquement |
| Validation serveur du ticket | **non**, `bypass_steam_auth = true` |
