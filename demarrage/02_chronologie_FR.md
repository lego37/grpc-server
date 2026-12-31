# 02 — Chronologie du démarrage retail

Dernière mise à jour : 28/10/2026.

Cette fiche reconstitue le démarrage du **28/10/2026**, lancement retail direct
avec le vrai Steam. Les heures viennent de quatre sources différentes :

- le lanceur PowerShell, à la seconde ;
- le relais Steam, à la milliseconde ;
- `front_emu.log`, à la seconde (sans date) ;
- `Player.log`, sans heure mais avec des durées internes.

La chronologie est donc exacte à la seconde, et à la milliseconde pour les
événements du relais.

## 1. Tableau principal

| Heure | Source | Événement |
| --- | --- | --- |
| `19:46:18` | observation | processus `Battle Aces.exe` lancé (heure du processus ; PID non conservé dans les preuves) |
| `19:46:21.538` | relais | démarrage du proxy Steam |
| `19:46:21.543` | relais | DLL Valve `steam_api64_o.dll` chargée (1064/1064 exports) |
| `19:46:21.546` | relais | App ID forcé à `480` |
| `19:46:21.686` | relais | `SteamAPI_Init -> true` |
| `19:46:22` → `~19:46:31` | `Player.log` L49–65 | synchronisation Tailored UX avec Steam Cloud, tables d'assets, localisation et UI ; `RGameInit:Start` se termine (`13,119 s` après le début du moteur) |
| `~19:46:31` → `19:46:39` | `Player.log` L66–69 | chargement de `simulation` et `aiprogram`, puis ouverture de la connexion front |
| `19:46:39` | front | `FrontConnection` ouverte, peer `127.0.0.1:35116#7` |
| `19:46:40` | front | `steam_login_request` puis `login_response`, `version_response`, `debug_info_update` |
| `19:46:41` | front | `get_game_versions` puis réponse `game_versions.major = 32` |
| `19:46:41.559` | relais | `SetRichPresence("game_status", "AtMainMenu")` |
| `19:46:59` | preuve | capture `accueil_retail_20261028_1947.png` |
| `19:51:30` | front | fermeture de la `FrontConnection` |
| `19:51:32` | journal client | dernière écriture du journal, après fermeture propre |

Durée totale : **environ 23,5 s** entre `19:46:18` et `19:46:41.559`.

## 2. Détail des phases

### Phase A — Initialisation Unity / IL2CPP

`Player.log` :

```text
L2  Initialize engine version: 2022.3.40f1 (cbdda657d2f0)
L11 Build Version: 37822
L17 RGameInit:SubsystemRegistration time: 0,252s
L44 RGameInit:SubsystemRegistration->Awake time: 0,471s
L48 RGameInit:Awake->Start time: 0,281s
```

Le moteur est déjà initialisé quand le relais démarre (environ 3,7 s après le
processus). Les durées `RGameInit` sont des durées internes, pas des heures
absolues.

### Phase B — Steam réel

`Player.log` L12–16 :

```text
Steam Initialized!
  > [Steam Client Name]   = ilego37
  > [Steam Client Id]     = 76561198090297144
  > [Steam IP Country]    = FR
  > [Steam Game Language] = english
```

Le relais charge la DLL Valve d'origine et force l'App ID. `SteamAPI_Init`
répond `true` à `19:46:21.686`. À ce stade, le client n'a pas encore parlé au
front.

### Phase C — Locale, assets et UI

`Player.log` L46–65 :

```text
L46 Determined game locale to be 'English (United States)(en-US)' ...
L49 [UncappedSteamRemoteStorageSync - Tailored UX Data] ... @ 28/10/2026 19:46:22
L50 Start Load Asset Tables
L51 Start Localization Initialization
L58 Start Load Debug Load All UI
L63 Finished Load Asset Tables
L65 RGameInit:Start time: 13,119s
```

C'est la phase la plus longue : environ **13 s** de chargement d'assets. Elle
explique l'essentiel de l'écart entre le lancement du processus et la connexion
au front.

### Phase D — DLL de simulation et d'IA

`Player.log` L66–69 :

```text
loaded x86_64/simulation
loaded x86_64/aiprogram
Init started... ProfilingEnabled: 0
Initialized successfully
```

Les DLL sont chargées avant le menu, mais aucune partie n'est lancée. Au menu,
la simulation est initialisée et attend.

### Phase E — Connexion au front

`Player.log` L72–94 :

```text
L72 [front] 127.0.0.1:10148 loaded from 127.0.0.1:10148
L74 default port [10148] loaded from server config.toml
L82 Connecting to: 127.0.0.1:10148 Service: front
L83 New front connection status: Connecting
L86 [Front] FinalizeLoginResponse delayed due to not meeting criteria
L88 [Front] FinalizeLoginResponse Login successful!
L90 New front connection status: Connected
L92 Front API Version match successful. Server API = { "major": 1 } | Client API = 40
L93 Build Version match successful. Server Build Allow List = [ ] | Client Build = 37822
L94 [Front] Game server of major API 32 matched with client.
```

La ligne `L74` parle de `server config.toml` : c'est le fichier de
configuration du serveur, pas `gameconfig-client.toml`. Le front réellement
utilisé est celui de `-frontoverride`.

`L86` (`FinalizeLoginResponse delayed`) apparaît une fois avant le succès :
c'est une attente interne du client, pas une erreur. Voir
[`04_pannes_et_pieges_FR.md`](04_pannes_et_pieges_FR.md).

### Phase F — Menu

Dès que les versions sont validées, le client publie la présence Steam :

```text
19:46:41.559 SetRichPresence("environment", "1:local-namespace-none_37822Release")
19:46:41.559 SetRichPresence("game_status", "AtMainMenu")
19:46:41.559 SetRichPresence("front_handle", "front-1")
```

C'est la preuve la plus fiable de l'arrivée au menu : elle vient du client
lui-même, pas d'une capture d'écran ni d'une supposition.

## 3. Décomposition des durées

| Segment | Début → fin | Durée approximative |
| --- | --- | --- |
| Processus → Steam initialisé | `19:46:18` → `19:46:21.686` | ~3,7 s |
| Steam → connexion front | `19:46:21.686` → `19:46:39` | 17,3 s |
| Connexion → login accepté | `19:46:39` → `19:46:40` | ~1 s |
| Login → menu | `19:46:40` → `19:46:41.559` | ~1,5 s |
| **Total** | `19:46:18` → `19:46:41.559` | **~23,5 s** |

Le chargement des assets (13,1 s) est le poste dominant. Une machine plus
lente, un disque froid ou un premier lancement peuvent allonger cette phase
sans que le serveur soit en cause.

## 4. Deuxième lancement : via la copie FrontEmu

Le même client retail a été lancé sur la copie, port `10151`, avec le statut
HTTP sur `10152` :

| Heure | Événement |
| --- | --- |
| `19:52:48` | copie FrontEmu à l'écoute sur `10151`, statut sur `10152` |
| `19:53:03` | démarrage du client, relais Steam |
| `19:53:21` | `FrontConnection` ouverte sur `10151` |
| `19:53:23` | login `ilego37` / `76561198090297144`, ticket 234 octets |
| `19:53:24` | `get_game_versions` → `major = 32` |
| `19:53:24.521` | `game_status=AtMainMenu` |
| `19:53:41` | capture `accueil_retail_copie_10151_20261028.png` |
| `19:53:58` | fermeture de la connexion front |
| `19:54:55` | capture du statut HTTP ; la copie est arrêtée juste après (arrêt forcé, sans ligne `serveur arrete`) |

Durée : environ **21,5 s**. Le premier lancement de la copie a chargé les
assets un peu plus lentement (`RGameInit:Start time: 13,972s`), mais la
séquence est identique.

Les connexions `19:54:05` et `19:54:20` visibles ensuite dans le journal de la
copie sont celles de `smoke_lan.py`, pas du client retail. Le statut
`expected_humans: 2` vient du même test et ne décrit pas l'état du menu.

## 5. Précautions de lecture

- `front_emu.log` ne contient **pas de date** : seulement `[HH:MM:SS]`. La
  session 270 est identifiée par son peer `ipv4:127.0.0.1:35116#7` et par sa
  position en fin de journal. Ne pas comparer deux lignes `19:46` de jours
  différents.
- Un autre client (Unity 6) peut générer des lignes `GAME` autour de la même
  heure. Elles ne concernent pas le démarrage retail. La session front du
  retail est la connexion `Front` ouverte à `19:46:39`.
- `Player.log` est écrasé à chaque lancement. Les preuves de ce dossier
  utilisent une copie nommée et/ou `-logFile`.
- Les lignes de `Player.log` après `Destroy started...` (L100 et suivantes)
  appartiennent à l'**arrêt** du client, pas au démarrage. Elles contiennent
  des statistiques mémoire et une pile de fermeture.

## 6. Reproduction de la chronologie

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python front_timeline.py --sessions
python front_timeline.py --startup --session 270
```

Pour le journal client, les lignes clés sont citées ci-dessus ; pour le relais,
utiliser l'extrait
[`preuves/2026-10-28/relais_steam_extrait_20261028.log`](preuves/2026-10-28/relais_steam_extrait_20261028.log).
