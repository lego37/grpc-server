# FrontEmu — serveur front maison pour Battle Aces (Beta)

Ce dossier contient un **serveur "front" réimplémenté à partir du protocole réel du jeu**
(schéma protobuf extrait du binaire, pas deviné depuis Wireshark).

> Guides courts : [fonctionnement du serveur](FONCTIONNEMENT_FR.md) /
> [how it works](FONCTIONNEMENT_EN.md) et
> [se connecter au serveur](CONNEXION_FR.md).

## Contenu

| Fichier | Rôle |
|---|---|
| `proto\*.proto` | les `.proto` réels reconstruits depuis le binaire (37 fichiers) |
| `gen\*_pb2.py`, `gen\*_pb2_grpc.py` | code Python généré par `grpc_tools.protoc` |
| `front_emu.py` | le serveur (services `FrontService` + `DiscoveryService`) |
| `lancer_frontemu.bat` | lanceur Windows |
| `selftest.py` | vérifie que chaque type de message reçoit une réponse valide |
| `livetest.py` | démarre le serveur + joue un vrai handshake gRPC bidi (sans le jeu) |
| `front_emu.log` | **journal de toutes les conversations** (ce que le client envoie/reçoit) |
| `frida_hooks.js` + `ba_trace.mjs` | trace client (`frida_trace.log`) : protocole, VIS, IA |
| `frida_asm.js` + `ba_trace_asm.mjs` + `asm_hooks.json` | trace assembleur (`frida_asm.log`) : appels horodatés à la ms |
| `lancer_replay.bat` + `replay_launch.py` | joue un `.rep` en jeu (délégué au lanceur unifié, voir « Replays ») |
| `replay_patch.mjs` | patch Frida du replay : entrée smoke test + vitesse 1× (exécuté **depuis le dépôt**, chemins relatifs) |
| `analysis\ba_exc.js` + `analysis\frida_run.mjs` | trace des **exceptions** (`frida_exc.log`) : type, message, pile managed + pile native. Lancement : `node analysis\frida_run.mjs analysis\ba_exc.js` |
| `analysis\autotest.py` | pilote le jeu sans clavier : `shot`, `click X Y`, `rclick X Y`, `drag X1 Y1 X2 Y2`, `key F1`, `keys F1,F3`, `focus`, `wait` (coordonnées = pixels image ×2) |
| `analysis\resolve.py` | RVA → méthode (symbole le plus proche dans `names_index.tsv`) |
| `analysis\proto_inventory.md` | **inventaire complet du protocole** (généré) : chaque champ des enveloppes, traité ou non, et la réponse émise |
| `analysis\ports_probe.py` | relève les ports réellement ouverts par le jeu (`--watch 300`) |
| `analysis\OUTILS_FR.md` | **mode d'emploi des outils** : pilotage du jeu, tests serveur, journaux, Frida, assets, replays, archivage |

## Lancer

```bat
E:\Battle Aces (Beta)\work\serveur\frontemu\lancer_frontemu.bat
```

### Lanceur unifie (recommande)

```bat
serveur\frontemu\lancer_battle_aces.bat
serveur\frontemu\lancer_battle_aces.bat -Replay dernier
serveur\frontemu\lancer_battle_aces.bat -Stop
```

Le lanceur fait, dans l'ordre :

1. verifie que Steam tourne et **repare**
   `HKCU\Software\Valve\Steam\ActiveProcess` si SmartSteamEmu y a laisse ses
   DLL (sauvegarde dans `%TEMP%\steam_activeprocess_backup_*.txt`) ;
2. verifie le proxy relais et la vraie `steam_api64_o.dll` signee Valve ;
3. demarre FrontEmu sur `10148` s'il n'ecoute pas deja (journal
   `front_emu.log`, options `--feature-flags 15`) ;
4. lance `Battle Aces.exe` en direct avec
   `-frontoverride 127.0.0.1:10148 -logFile %TEMP%\ba_retail.log`
   (jamais SmartSteamLoader) ;
5. `-Stop` ferme le client et FrontEmu **seulement s'il l'a demarre**.

Le detail du piege SmartSteamEmu et la preuve du ticket Valve sont dans
[`../analysis/STEAM_REGISTRE_SMARTSTEAMEMU_FR.md`](../analysis/STEAM_REGISTRE_SMARTSTEAMEMU_FR.md).
`-ServeurSeul` lance uniquement le serveur.

Le serveur écoute sur `0.0.0.0:10148` (l'adresse que le jeu attend déjà d'après
`frontconfig-client.toml`).

> Guide pas à pas (connexion locale, deuxième PC, VPN, dépannage, sans
> secrets) : [`CONNEXION_FR.md`](CONNEXION_FR.md).

Options utiles :

```bat
lancer_frontemu.bat --game-address 192.168.1.42 --game-port 10148
lancer_frontemu.bat --player-name MonPseudo
lancer_frontemu.bat --tls-cert cert.pem --tls-key key.pem   (si le jeu exige TLS)
```

### L'adresse du front n'est PAS dans `gameconfig-client.toml`

`Player.log` ligne 1 le dit :

```
Command Line Args: ...\Battle Aces.exe -frontoverride 127.0.0.1:10148
```

L'adresse vient de `SmartSteamEmu\SmartSteamEmu.ini` :

```ini
Target       = E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe
StartIn      = E:\Battle Aces (Beta)\Battle Aces (Beta) - free\
CommandLine  = -frontoverride 127.0.0.1:10148
```

C'est **le seul endroit à changer** pour viser un autre serveur : pas besoin de
toucher au `.toml` (il ne sert que de repli quand `-frontoverride` est absent).

`gameconfig-client.toml` pour mémoire : une liste de `[[environments]]`
(`local-namespace-none` 127.0.0.1:10148 `default=true`, `local-namespace-none-2`
10149, `minikube` :31001, `minikube-vip` :30000 `default=true`,
`minikube-batman`, `minikube-robin`, `always-invalid`). Deux environnements sont
marqués `default = true` et c'est **le premier** de la liste qui gagne
(10148) — pour en imposer un autre : le mettre en premier avec
`default = true` et passer les autres à `false`.

## Ports réellement utilisés par le jeu (mesuré le 20/10)

Relevé `analysis/ports_probe.py --watch 420` pendant menu → chargement → partie
→ écran de résultat (`analysis/ports_probe.log`) :

| proto | sens | adresse | rôle |
|---|---|---|---|
| TCP | **sortant** | `127.0.0.1:23798 → 127.0.0.1:10148` | **la seule connexion** : front + partie (gRPC bidi) |
| TCP | écoute | `[::]:23798` | socket local de cette même connexion |
| UDP | écoute | `0.0.0.0:10148` | socket UDP du jeu (découverte / Steam networking) — **aucun trafic observé** |
| UDP | écoute | `0.0.0.0:54877` | socket éphémère du jeu — aucun trafic observé |

Conclusions :

- le jeu **n'ouvre aucune autre connexion TCP** : ni télémétrie, ni serveur
  externe, ni port de partie séparé. Tout passe par **10148** ;
- les deux sockets UDP sont ouverts mais silencieux : en solo/LAN ils ne
  servent à rien, et ils ne gênent pas ;
- conséquence pratique : un seul port à autoriser dans le pare-feu
  (`10148/tcp`), et pour deux PC sur le réseau, `--bind 0.0.0.0` +
  `-frontoverride <IP-du-serveur>:10148` suffisent.

> Ne pas confondre avec `gameconfig-client.toml` qui liste aussi 10149, 31001,
> 30000, 30101, 31101 : ce sont les environnements **minikube** (serveurs
> officiels), jamais contactés ici.

## Chemins : tout est relatif au dépôt

Le workspace a été déplacé (`work\` → `work\serveur\`) et plusieurs lanceurs
pointaient encore vers l'ancien emplacement. C'est corrigé, et il n'y a plus
**aucun chemin absolu vers le dépôt** dans les scripts :

| Côté | Mécanisme |
|---|---|
| Python | `analysis/paths.py` : `ROOT`, `FRONTEMU`, `ANALYSIS`, `GAME`, `LOCALLOW`… calculés depuis `__file__` |
| Node/Frida | `analysis/frida_common.mjs` : `ICI`, `ROOT`, `FRONTEMU`, chargement de `frida` via `createRequire` |
| Batch | `%~dp0` / `cd /d "%~dp0"` |

Seuls les chemins **extérieurs au dépôt** restent absolus, et tous sont
surchargeables par variable d'environnement :

```bat
set BA_GAME=E:\Battle Aces (Beta)\Battle Aces (Beta) - free
set BA_LOCALLOW=C:\Users\lego37\AppData\LocalLow\Uncapped Games\Battle Aces
set BA_FRIDA_HOME=C:\Users\lego37\AppData\Local\Temp\opencode\frida-install
```

Contrôle après un déplacement :

```bat
python analysis\check_paths.py           rem liste [STALE] (inexistant) et [LOCAL] (absolu dans le dépôt)
python analysis\check_paths.py --strict  rem code de sortie 1 si un chemin est cassé
python analysis\paths.py                 rem affiche l'état de tous les chemins
```

## Ce que fait le serveur

Il répond au vrai dialogue du client :

1. `check_client_version` → `version_response` (api + build OK)
2. `get_filtered_environments` → `filtered_environments_response` (environnement `local-namespace-none`)
3. `steam_login_request` (voie **Steam** ou voie **dev_login_data**) → `login_response` + profil
4. `profile_request`, `save_decks_request`, `get_game_versions`, etc. → acquittements
5. `create_game_request` / `join_matchmaking_queue` → `create_game_response` /
   `matchmaking_game_found_notification` avec l'adresse du serveur de partie
   (`--game-address` / `--game-port`) ← **c'est le levier LAN**

Tout ce qui n'est pas reconnu est **journalisé** (et acquitté), donc le log
montre exactement ce qui manque pour aller plus loin.

## Protocole pour tester avec le jeu

1. Lance le FrontEmu (fenêtre 1).
2. Vérifie que `frontconfig-client.toml` pointe bien sur `127.0.0.1:10148`
   (ou lance le jeu avec `-frontoverride <IP>`).
3. Lance le jeu.
4. Regarde **`front_emu.log`** : on doit voir la connexion, la version, les
   environnements, le login.
5. Regarde aussi `Player.log` du jeu (dossier `LocalLow\Uncapped Games\Battle Aces`).

## Mode LAN (2 joueurs)

FrontEmu apparie **deux clients** sans passer par Steam :

```bat
E:\Battle Aces (Beta)\work\serveur\frontemu\lancer_frontemu_lan.bat
```

Le lanceur écoute sur `0.0.0.0:10148` et annonce l'IPv4 locale comme adresse
de partie. Dans le jeu, **les deux clients** ouvrent « Partie personnalisée »
(mode 1v1) :

1. le 1er crée le salon (`create_lobby_request`) ;
2. le 2e, au même mode, **rejoint** ce salon (aucune invitation) ;
   l'hôte le voit arriver via un `lobby_state_notification` **poussé** ;
3. chacun se déclare prêt (`ready_to_start` + son deck) ;
4. l'hôte lance (`start_game`) → les deux reçoivent le **même**
   `create_game_response` (`lan-game-1`) et se retrouvent dans la même partie.

Détails importants :

- **identités distinctes** : deux instances qui annoncent le même `steam_id`
  (même émulateur Steam) reçoivent du serveur `id+1` / `« nom (2) »`, sinon
  les deux clients se croiraient joueur 1 (un seul camp joue) ;
- **GameData** : le témoin (replay) sert de gabarit ; l'armée `i` reçoit le
  joueur de `role_slot == i` (armées 0/2 = alliance 0, 1/3 = alliance 1) avec
  le deck envoyé dans `ready_to_start`. Un échange de slots dans le salon se
  retrouve donc dans la partie : même équipe **et** même point de départ ;
- **démarrage** : `GameRoom.expected_humans` empêche la simulation de partir
  tant que le 2e joueur n'est pas connecté au service de partie.

Tests hors jeu :

```bat
python test_patches.py     :: tests unitaires (dont l'appariement LAN)
python smoke_lobby.py      :: salon, bout en bout gRPC (1 client)
python smoke_lan.py        :: appariement 2 clients, bout en bout gRPC
```

### Garde `change_mode` et salon 2v2 (21/10)

`LOBBY_SIZE` fixe 1v1 = 2 joueurs et 2v2 = 4. `change_mode` refuse un mode
dont la capacité est inférieure au nombre de joueurs déjà présents
(`change_mode refuse : N joueur(s) pour un mode a M place(s)`) et renvoie
l'état inchangé ; le passage 2v2 -> 1v1 n'est donc autorisé qu'à 2 joueurs.
Test UI : salon 2v2 4/4 (hôte + 3 invités `smoke_custom_guest.py --count 3
--mode 2`), clic sur 1v1 -> refus, l'écran reste en 2v2 avec 4 membres.

**Redémarrer FrontEmu après toute modification de `front_emu.py`.** Un
processus démarré avant l'ajout du garde accepte le mode invalide ; le client
reçoit alors un `LobbyState` 1v1 avec 4 membres et lève
`ArgumentOutOfRangeException: Lobby player Invite2 has role slot 2 with only 2
available slots` -> « ERREUR INATTENDUE ». C'est arrivé le 21/10 avec le
serveur 10148 démarré à 16:22:51 (garde ajouté à 17:10:12) ; après redémarrage,
le même clic est refusé proprement.

Tests : `smoke_lobby_capacity.py` (capacités, promotion, dissolution, garde)
et `smoke_custom_guest.py --count 3 --mode 2` (invités gRPC ; pas de canal
partie, donc armées inactives).

### Échange de slots 2v2 : équipes dans la partie (21/10)

Le glisser-déposer de l'UI envoie
`update_member { player_to_change, role_slot, swap_with_player }`. Le serveur
échange les deux `role_slot` **sans** affecter le slot cible avant l'échange
(sinon les deux membres se retrouvent sur le même slot et l'hôte disparaît de
l'UI), puis `prepare_lobby_game_data` place chaque joueur sur l'armée de son
slot — pas dans l'ordre d'arrivée. C'est indispensable : l'armée `i` du témoin
porte l'alliance `i % 2` et le point de départ de la carte. Avant le
correctif, le salon affichait la nouvelle équipe mais la partie démarrait avec
les camps de l'ordre d'arrivée (GameData identique avant/après le swap).

Vérifié hors jeu par `smoke_lobby_capacity.py` étape 5b (4 clients gRPC 2v2 :
échange hôte<->B -> armées `[B, A, C, D]`, alliances `[0, 1, 0, 1]`, puis
échange inverse) et `smoke_lobby_actions.py` étape 2c (1v1 : armées
`[invité (slot 0), hôte (slot 1)]`).

## Matchmaking / IA (1vAI)

Le client peut aussi lancer une partie par le **matchmaking** (« Proving
Grounds » / 1vAI) : il envoie `join_matchmaking_queue { game_mode }` puis attend
du serveur la partie. Deux choses sont indispensables :

- la `MatchmakingQueueUpdate` renvoyée **doit porter `game_mode`**. Le client
  mémorise ce mode (`ProcessMatchmakingQueueUpdate`, VA `0x183E38A50` :
  `[this+0x150] <- game_mode`, `[this+0x148]` si `[this+0x140] == 0`) ;
  `ProcessMatchmakingGameFound` (VA `0x183E38F70`) commence par relire ce mode
  et **sort sans rien faire** s'il vaut 0 → la notification est bien reçue
  (trace Frida `case16`), mais aucune partie ne démarre ;
- en matchmaking le client **n'envoie aucun `create_game_request`** : c'est au
  serveur de composer les armées (`fill_matchmaking_armies`). Pour
  `MODE_1VAI` (4) : armée 0 = le joueur (deck du login), armée 1 = IA
  (`ai_profile_id`) ; `MODE_2VAI` (5) : 2 IA ; **1v1 (1)** : 1 IA et
  **2v2 (2)** : 3 IA.

### 1v1 / 2v2 : « ERREUR INATTENDUE » puis fermeture — CAUSE TROUVEE (20/10)

Symptôme : clic sur « 1v1 » → « partie trouvée » → écran de chargement →
`ERREUR INATTENDUE / Le client a rencontré une erreur inattendue`, et selon les
cas fermeture sèche (crash natif `0xe06d7363` dans `KERNELBASE.dll`, aucun
détail dans `Player.log`, WER sans pile).

**Cause exacte** (trace d'exception Frida, `analysis/ba_exc.js`) :

```
FrontServerIntegration.JoinedGame            (VA 0x183E3E050, +0x11A)
  -> SteamRichPresence.SetCurrentGame        (VA 0x183E8EE40)
       mov rax,[rsi+0x30]   ; GameConnectionInfo.spectate_target_handle
       test rax,rax
       je  0x183E8F1E7      ; -> throw null (NullReferenceException)
```

`SetCurrentGame` construit la rich presence
`"{game_handle.id}:{address}:{port}:{spectate_target_handle.steam_id}:{is_aliased}"`
et **déréférence `spectate_target_handle` sans test**.

Pourquoi seuls 1v1/2v2/2vAI étaient touchés : dans `JoinedGame`, le client
remplace l'info de connexion par `ProtocolUtil.CreateInvalidGameConnectionInfo()`
(complète) pour **tous les modes sauf 1, 2 et 5** :

```
0x183E3E11F: test dil,dil          ; 5e argument (bool)
0x183E3E124: lea eax,[rbx-1]
0x183E3E127: cmp eax,1
0x183E3E12A: jbe 0x183E3E150       ; mode 1 ou 2 -> garde l'info RECUE
0x183E3E12C: cmp ebx,5
0x183E3E12F: je  0x183E3E150       ; mode 5      -> garde l'info RECUE
```

Donc pour les modes 1 (1v1), 2 (2v2) et 5 (2vAI), c'est au **serveur** de
remplir `joined_game.game_connection_info.spectate_target_handle`.

**Correctif** (`game_connection_info()` dans `front_emu.py`) : on renseigne
`spectate_target_handle.steam_id` (identité de la session). Validé en jeu :
1v1 chargé, deux joueurs affichés, IA active et agressive, aucune exception
Frida (captures `s6/s7/s8.png`).

Test de non-régression : `test_matchmaking_1v1_solo` (armées) ; le champ
`spectate_target_handle` est vérifié par `test_patches.py`.

### 2v2 : grille de placement, puis « armées manquantes » — CORRIGÉ (21/10)

Deux problèmes distincts se cachaient derrière le 2v2.

**1. `map.cell_data` vide → `ERREUR INATTENDUE`.** `GameData.game_config.map.
cell_data` — la **grille de placement** de la carte (~292 Ko) — est présente dans
les replays du build 37822 mais **vide dans les replays 30807/31240**. Grille
vide = ligne nulle lue au premier `SimStep` (`simulation.dll+0x9a203`).

Correctif (`prepare_game_data`) : quand `map.cell_data` est vide, le serveur
emprunte la grille au replay le plus récent du build client qui en a une
(surcharge : `--map-cell-from <replay.rep>`) :

```
!! carte du temoin sans grille de placement (replay d'un ancien build)
   grille empruntee a : ilego37-vs-Boosh-build-37822_2025.04.25-01.09.57.rep
   292696 octets
```

Mesure : les grilles `RGame1v1.cells` et `RGame2v2.cells` du client sont
identiques à **99,99 %** (25 cellules sur 292 140) — l'emprunt est donc sans
risque. Format : l'asset Unity `RGame2v2.cells` (TextAsset de
`Battle Aces_Data/resources.assets`) est un conteneur `UCLL` (magic + version +
largeur + hauteur + flags, puis 1 octet par cellule) ; `cell_data` est la même
matrice sur 16 octets d'en-tête (`largeur+2`, `hauteur`, flags, 0).

**2. Un témoin 1v1 ne décrit que 2 armées.** Le GameData servi *est* celui du
replay témoin : ses `initial_actions` créent une base et ses extensions **par
armée**. Avec un témoin 1v1 (2 armées) en mode 2v2, `fill_matchmaking_armies`
plafonnait à 2 armées et les slots 2/3 n'avaient **ni base ni unités** — d'où
l'écran « 4 joueurs mais rien sur la carte », et non un problème d'ids d'un
autre build (vérifié : les types d'entités utilisés par la 2v2 31240 — 3, 19, 88,
89 — existent tous en 37822).

Correctif : sélection du témoin **par mode**, via
`replay_dec.newest_replay(min_armies=N)` et `ai_count(mode)` (1v1 → 2 armées,
2v2 → 4, 2vAI → 3, 1vAI → 2). Le serveur journalise :

```
GameData temoin (4 armee(s) demandee(s)) : ...-build-37822_...rep
GameData servi : mode=2 armees=4 entites=64 capacites=34 carte='RGame2v2.unity'
```

Résultat mesuré (21/10, 00:12) : 2v2 complet — carte `RGame2v2`, 4 armées,
4 joueurs dans le HUD (`lego37` + 3 `Robot d'entraînement`), base posée, unités
et bâtiments visibles, revenus qui montent, IA qui joue.

**Reste : la toute première partie après un lancement.** Le QG ne se pose
**jamais** sur la 1ʳᵉ partie d'une session : les pods restent figés en l'air
pendant toute la partie, alors que le sim, lui, a déjà créé la base (revenus qui
montent, IA qui attaque et qui gagne). Mesures du 21/10 :

| Essai | Réglage | Résultat |
| --- | --- | --- |
| 1v1 à froid | `--start-delay-ms 2500` | pods figés à 09:42, 08:45… QG jamais posé, partie perdue |
| 1v1 à froid | `--start-delay-ms 45000` | pods **encore figés 48 s après `game_started`** |
| 1v1 à froid | `--ftue` (IA passive) | pods figés à 2 min 37, toujours pas posés |
| 2v2 à froid | `--start-delay-ms 2500` | posés seulement à ~2 min 53 (après le bandeau « EN ATTENTE D'UN COÉQUIPIER ») |
| **2ᵉ partie** de la session | identique | **posés immédiatement** (vérifié en 1v1 et en 2v2) |

Donc ni `--start-delay-ms` ni le préchargement des prefabs n'expliquent le
phénomène : c'est l'initialisation de la scène de jeu qui n'a lieu qu'à la
**première** entrée (la 2ᵉ charge la scène déjà chaude). Contournement
pragmatique : jouer une partie courte (ou abandonner la 1ʳᵉ immédiatement) puis
lancer la vraie partie.

### 2v2 : le coéquipier IA restait inactif — CORRIGÉ (21/10)

Symptôme signalé en jeu : en 2v2 le coéquipier IA ne fait rien (et l'abandon
semble bloqué, l'accord du coéquipier n'arrivant jamais).

Mesure : les statistiques par armée du débrief (`resultats/*_partie.json`,
`gameStats.armyStatTrackers`) étaient sans ambiguïté sur une 2v2 à chaud :

| Armée | Alliance | Ressources récoltées | Unités construites | Kills d'ouvriers |
| --- | --- | --- | --- | --- |
| 0 (joueur) | 0 | 5445 | 5 | — |
| 1 (IA) | 1 | 7766 | **69** | 64 |
| 2 (IA, coéquipier) | 0 | 5487 | **0** | — |
| 3 (IA) | 1 | 5796 | **0** | — |

Une seule IA jouait — et trois fois trop (une seule armée encaissait les inputs
des trois cerveaux).

**Cause** : les trois armées IA recevaient le **même** `PlayerGameHandle`
(`steam_id` 0, nom « Robot d'entrainement », même `ai_profile_id` 48). Le client
résout un joueur par `SimPlayerHandle.Equals` (steam_id + nom + profil) : les
trois sessions IA se résolvaient donc sur la **première** armée correspondante
(l'armée 1), les armées 2 et 3 restant sans pilote. Le nom du replay le montrait
déjà : `lego37 & Robot d'entrainement-vs-Robot d'entrainement & Robot
d'entrainement`.

**Correctif** (`fill_matchmaking_armies`, constante `IA_STEAM_BASE`) : chaque IA
reçoit une identité **unique** — `steam_id` `76561198000000001/2/3` (plage « bot »
vue dans un replay retail) et nom `Robot d'entrainement 1/2/3` (suffixe seulement
s'il y a plusieurs IA, pour ne pas changer l'affichage en 1vAI).

**Preuve après correctif** (2v2 du 21/10 01:22, replay client
`...-build-37822_2026.10.21-01.22.04.rep`, 2740 frames) — actions par joueur :

```
(76561198000000002, "Robot d'entrainement 2")   300 actions, 1re a la frame 51
(76561198000000003, "Robot d'entrainement 3")   282 actions, 1re a la frame 51
(76561198000000001, "Robot d'entrainement 1")   257 actions, 1re a la frame 51
(76561200028960933, 'lego37')                     2 actions
```

Les trois IA jouent, chacune sur son armée. Test de non-régression :
`test_template_par_mode` vérifie que les 3 identités IA sont distinctes et
porteuses d'un `steam_id`.

Reste à vérifier : le **vote d'abandon** en 2v2. Il n'existe aucun message de
protocole pour l'abandon (le client termine en local et n'envoie qu'un
`end_of_game_request`) ; l'accord du coéquipier est purement côté client. Avec
l'IA alliée de nouveau active, l'abandon a été accepté en ~14 s lors du test.



### Fin de partie 1v1 : « ERREUR INATTENDUE » sur l'écran de débrief — CORRIGÉ (20/10)

Reproduction en 20 s (sans jouer) : lancer un 1v1, appuyer sur **F1** puis
cliquer l'icône « ☰ F1 » à droite (ou **F3** = Concede) → écran « RÉSULTAT DE LA
PARTIE » → **CONTINUER** → plantage. Le traceur d'exceptions donne la pile :

```
ProvingGroundsMatchResultVM.RefreshViewModel  (0x183C72550)
  -> ProvingGroundsMatchResultVM.UpdateDisplay (0x183C72260)
       mov rcx,[rdi+0x118]     ; ProgressionRewardItemRuntime du niveau atteint
       mov rax,[rcx+0x20]      ; son Reward (common_pb.Reward)
       mov rax,[rax+0x18]      ; Reward.Items  (RewardItemEntitlement[])
       cmp dword [rax+0x18],0  ; longueur (Il2CppArray::max_length)
       jbe 0x183C72547         ; -> IndexOutOfRangeException
```

**Cause exacte (deux conditions, il faut les deux) :**

1. `Reward.get_Items` (`0x18070F380`) renvoie le tableau des
   **`RewardItemEntitlement`**. Ce tableau est **vide** pour une récompense
   `FEATURE_UNLOCK` (le `oneof` est rempli côté `feature_unlock.list`).
2. `GetRewardItemForLevel(niveau)` (`0x183D302C0`) renvoie un runtime **sans
   récompense** quand le niveau atteint dépasse la piste servie — et on servait
   `--pg-wins 99` avec seulement `--pg-items 5`.

**Correctif, 100 % côté serveur (aucun patch du client) :**

- les récompenses de la piste Proving Grounds sont désormais de type
  **ENTITLEMENT** avec **exactement un** item (`reward_entitlement()`), donc
  `Reward.Items.Length == 1` ;
- la piste est **étendue automatiquement** à `pg_wins + 1` niveaux quand elle
  est plus courte (`--pg-items 5 --pg-wins 99` → 100 niveaux) ;
- l'id d'entitlement n'a pas besoin d'exister chez le client : s'il est
  introuvable, `UpdateDisplay` part sur sa branche de repli
  (`0x183C7237F` → `0x183C724F0`) sans planter. Seule conséquence : la vignette
  de la récompense reste vide (pas d'icône). Réglable avec
  `--pg-ent-reward ID` ; `0` remet les `FEATURE_UNLOCK` (et le plantage, pour
  reproduire).

**Validé en jeu** : enchaînement complet sans aucun plantage ni exception
`0x3C7254C` dans `frida_exc.log` :
`résultat → BAPTÊME DU FEU → CONTRATS → SENTIER DE LA GUERRE → menu`.

Tests : `test_pg_items` (100 niveaux, 100 états GRANTED, `reward_type=0`,
`len(items)==1`) et `test_reward_entitlement`.

### Écran de résultat : d'où vient « Aucun(e) » (enquête du 20/10)

Le trophée est correct (il est du côté du vainqueur), seul le gros titre sous
« RÉSULTAT DE LA PARTIE » affiche « Aucun(e) ».

Sonde : `analysis/ba_result2.js` / `ba_result3.js` (+ runners
`ba_result2.mjs` / `ba_result3.mjs`), hook de
`UIPostGameController+MatchResultState.BuildMatchResultModel`
(VA `0x183B7A630`), log `frontemu\frida_result*.log`.

Mesures :

- la fonction renvoie **un pointeur vers une structure** (pas d'objet managé :
  pas de `klass` à `+0`), champs utiles :
  `+0x18` = **alliance gagnante** (1 = l'IA, 0 = nous), `+0x30` = 1500 (notre
  note), `+0x80` = 4, `+0x88` = 2, `+0xd0` = 4, `+0xd8` = 1 ;
- **preuve** : forcer `+0x18` à 0 (`ba_result3.js`) déplace le trophée de notre
  côté → le `winning_alliance_id` envoyé par le serveur est bien pris en compte,
  le client sait qui a gagné ;
- le texte « Aucun(e) » ne suit pas `+0x18` : il reste « Aucun(e) » même quand on
  est déclaré vainqueur ;
- piste « c'est la ligue du vainqueur » testée et **écartée** : `--ai-rating`
  ajoute une `MatchmakingRating` (ligue IRON) pour l'armée IA dans
  `end_of_game_response.player_ratings` → l'entête ne change pas. Le drapeau
  reste disponible (off par défaut) mais n'apporte rien.

**CAUSE TROUVÉE ET CORRIGÉE (20/10, 23 h 05)** : c'est `EndOfGameResponse.game_mode`.

Le client **n'envoie pas** `game_mode` dans `end_of_game_request` (vérifié dans
`frontemu/resultats/*.json` : le dump ne contient que `winningAllianceId`,
`frameGameEnded`, `finalChecksum`, `gameStats`, `clientStats`). Le serveur
laissait donc le champ à sa valeur par défaut, `MODE_NONE = 0`
(`enum GameMode { MODE_NONE = 0; MODE_1V1 = 1; ... }` dans
`proto/common_game_pb.proto`), et l'écran de résultat affiche le **libellé
localisé de l'énumération** : `MODE_NONE` → « Aucun(e) ».

Correctif (2 lignes dans le handler `end_of_game_request`) : si la requête ne
porte pas `game_mode`, on reprend `CFG.game_data.game_config.game_mode` (le mode
réellement servi dans le `GameData`). Vérifié en jeu : l'entête affiche
maintenant **« 1v1 »**.

> Leçon : l'entête n'était pas un nom de carte, ni une ligue, ni un nom de
> joueur — c'était une **énumération** dont la valeur 0 est rendue par le
> placeholder de localisation « Aucun(e) ». Toute valeur d'enum laissée à 0
> dans une réponse s'affiche comme « Aucun(e) » ; c'est un piège générique à
> garder en tête pour les autres écrans.

Sondes conservées : `analysis/ba_result2.js` / `ba_result3.js` (+ runners
`ba_result2.mjs` / `ba_result3.mjs`), hook de
`UIPostGameController+MatchResultState.BuildMatchResultModel`
(VA `0x183B7A630`), log `frontemu\frida_result*.log`.
`analysis/ba_uiscan.js` (énumération des `TextMeshProUGUI` via `FindObjectsOfType`)
a été écrit pour l'enquête mais **n'a pas servi** : `il2cpp_runtime_invoke` sur
`Object.FindObjectsOfType` déclenche une violation d'accès (0x135) même depuis
le thread principal. Ne pas perdre de temps avec cette voie.

### Profils d'IA : les ids valides du build

`ai_profile_id` n'est pas un numéro libre : il indexe l'asset **AIProfileTable**
du client. Table complète extraite dans `analysis/ai_profiles.json`
(63 profils, `AIProfileTable.raw` + `parse_aipt.py`). Les ids utiles :

| Id | Nom | Mode | AIConfig / tuning |
| --- | --- | --- | --- |
| 1 | `Reserved ID for other native non data driven AI` | – | **nuls** |
| 8 | `Unused Slot (deleted alpha ai)` | – | **nuls** |
| 2 / 6 | `Easy Bot I` / `Normal Bot I` | 1v1 | oui |
| 17 / 18 / 19 | `Easy` / `Normal` / `Hard 1vAI bot` | **4 = MODE_1VAI** | oui |
| 14 / 15 / 16 | `Easy` / `Medium` / `Hard Co-op Bot` | **5 = MODE_2VAI** | oui |
| 7 / 10 / 11 / 57 / 61 | `Proving Ground(s) One..Five` | 1v1 | oui |
| 62 / 63 / 64 | `Recall` / `Rush` / `Timing Attack Specialist` | 1v1 | oui |

**Piège majeur** : l'id **1** est le profil « réservé » (aucun `AIConfig`, aucun
`AIFuzzyTuning`). C'est pourtant ce que demande le client pour le tutoriel, et
c'était notre défaut. Symptômes dans `Player.log` :

```
AI profile 1 does not have ai tuning assigned      (AIManager.SetDefaultAIOverride)
AI profile for army 1 does not exist               (AIManager.UpdateAIRuleData)
```

… et l'IA reste **inerte** (aucune règle de comportement). Depuis le 20/10 le
serveur remplace automatiquement un profil muet (1 ou 8) par le profil de la
**difficulté** demandée (`--ai-difficulty easy|normal|hard`, défaut `normal`) :

| Mode | easy | normal | hard |
| --- | --- | --- | --- |
| 1v1 (1) | 2 `Easy Bot I` | 6 `Normal Bot I` | 64 `Timing Attack Specialist` |
| 2v2 (2) | 46 `2v2 Level 1` | 48 `2v2 Level 3` | 50 `2v2 Level 5` |
| 1vAI (4) | 17 | **18** | 19 |
| 2vAI (5) | 14 | 15 | 16 |

`--ai-profile N` force une valeur et reste prioritaire. Le défaut 1vAI est passé
de 17 (`Easy`, effectivement très passive : elle construit puis ne défend pas)
à 18 (`Normal`).

### Didacticiel 2 (mode 100) : plantage `aiprogram.dll` — résolu (24/10/2026)

**Symptôme.** Le didacticiel 2 (`MODE_TEMP_FTUE_TUTORIAL2`, mode 100) plantait
le client quelques secondes après le début de la mission, à chaque essai :

```
SimException: =>(aiprogram.dll) GetAIInputAction
  -> AIUpdateSimFrame
  -> GameAssembly...
Unhandled exception ... aiprogram.dll (+0xe383):
  0xC0000005: Access violation reading location 0x0000000000003FF8
```

Le plantage se produit après `-- [Objectives] - Start Mission - Tutorial 2` et
`Enter Objective: 1_1_ShowIntelligenceBar`, pas au chargement de la carte.

**Preuves (trois journaux + désassemblage).**

| Source | Ce qu'on y lit |
| --- | --- |
| `front_emu.log` (ancien essai, 00:14:42-00:14:52) | partie mode 100, 2 armées ; le joueur publie **12 puis 101 `create_entity`** aux frames **41 et 42** (113 entités pour `army_id: 1`) ; l'hôte IA ne se connecte qu'à **00:14:46**, rejoint à la frame **99**, reçoit `game_started` puis les frames **100+** ; l'IA envoie `join_army` à la frame 100 puis ses premières commandes aux frames 101/133/143, et le client meurt à 00:14:48 |
| `frida_trace.log:59728` | `CRASH access-violation`, `instr aiprogram.dll+0xe383`, `mem_addr 0x3ff8`, `r8=0x3ff8`, `rdi=0x3ff0` |
| `frida_trace.log:59729` | `CRASHBT ["aiprogram.dll+0x56756","0x2"]` (pile native tronquée sur cet essai) |
| `frida_trace.log:18496-18497` | même crash lors d'un autre essai (09:51:31), avec la pile complète : `aiprogram.dll+0x56756` -> `+0xd599` -> `+0x1b5a48` -> `+0xe1a2` -> `GameAssembly.dll+0x37bafd2` (`AIUpdateSimFrame`) |
| `frida_asm.log` | même faute à 00:14:48.196 |
| `Player.log` | `Start Mission - Tutorial 2`, `Enter Objective: 1_1_ShowIntelligenceBar`, puis `SimException: =>(aiprogram.dll) GetAIInputAction` |

Désassemblage de `aiprogram.dll` (sha256 `14b504d4…ff19ca`, base
`0x180000000`) :

- la fonction fautive est `FUN_18000e380` :
  `MOV RAX,[RCX]` / `SUB RAX,[R8]` / `MOV [RDX],RAX` / `MOV RAX,RDX` / `RET` ;
  elle soustrait deux champs d'un même objet et écrit le résultat. Ici `R8`
  vaut `0x3ff8`, d'où la lecture invalide ;
- l'appel vient de `CALL 0x18000e380` à `0x180056751`, dans `FUN_180053530`
  (adresse de retour `0x180056756` = `aiprogram.dll+0x56756`) ;
- `FUN_180030590` est le résolveur de cellule d'une grille spatiale pour le
  composant `0xc05d7aa5`. Avec `RDI = 0x3ff0`, il renvoie l'entrée nulle du
  chunk et l'index de cellule **0x3ff** : la simulation IA interroge une case
  qui n'a jamais été allouée.

**Cause racine.** Le serveur lançait la partie pour le joueur humain à la frame
0, mais l'hôte IA ouvre sa `GameConnection` **2 à 5 s plus tard** (le temps que
le client démarre le processus IA). Avant le correctif, `ready_to_play`
renvoyait seulement `game_started` au nouveau venu : l'IA commençait sa
simulation à la frame courante (99/100) et ne recevait **jamais** les trames
0-98. Dans le didacticiel 2, ces trames contiennent les 113 `create_entity`
scriptés des frames 41-42 (les unités ennemies du tutoriel). L'IA et le joueur
n'avaient donc pas le même monde ; la requête spatiale de l'IA est partie sur
une cellule inexistante et `aiprogram.dll` a déréférencé `0x3ff8`.

Pourquoi les autres modes fonctionnaient : en 1v1/2v2 classiques, l'IA se
connecte elle aussi vers la frame 50-100, mais les actions publiées avant son
arrivée (`join_army`, quelques commandes) ne créaient pas d'entités : la
simulation IA retrouvait les unités dans les `initial_actions` du GameData et
la dérive restait tolérable. Dans le didacticiel 2, les 113 `create_entity`
des frames 41-42 modifient la population même du monde ; l'IA qui ne les a pas
vues interroge une grille spatiale qui n'a pas ces entités. Le didacticiel 1
n'a pas d'armée IA ennemie : son hôte IA se déclare prêt **avant** le joueur
et attend `game_started` à la frame 0, donc il ne rate rien.

**Premier correctif (24/10/2026) : attendre l'hôte IA avant la frame 0
(nécessaire, mais insuffisant).** Le rattrapage d'historique corrigeait le
premier lancement, mais restait un pansement : à la **deuxième partie d'un même
processus client**, l'IA native garde l'état de la partie précédente et le rejeu
la faisait déraper de nouveau (`SimException: =>(aiprogram.dll)
GetAIInputAction` vers la frame 240). Le vrai serveur, lui, n'envoie
`game_started` que lorsque **tous** les participants sont prêts. `GameRoom`
expose donc :

- `human_state()` : `ready` / `waiting` / `none` selon les joueurs humains
  attendus (`expected_humans`, renseigné par les salons LAN) ;
- `ai_state()` : compte les armées IA (`ai_profile_id` non nul) du GameData
  servi et vérifie qu'autant d'hôtes IA sont connectés **et** prêts ;
- le handler `ready_to_play` : tant que `human_state()` ou `ai_state()` vaut
  `waiting`, il ne lance rien et journalise l'attente. Dès que les deux sont
  prêts, il envoie `game_started` à tout le monde et démarre la boucle à la
  frame 0.

L'hôte IA se connecte même sans `game_started` : l'attente ne crée donc aucun
interblocage (observé : joueur prêt à 15 s, hôte IA à 20 s, partie lancée à 20 s).

**Reste le profil data-driven.** Ce correctif ne suffit pas : le 24/10 à 15:28
puis 16:47, le tuto 2 plante encore avec le profil 5, vers la frame 2191
(`2_2_UpgradeFoundry`). Le `SimException` n'est pas fatal — le jeu continue et
les objectifs peuvent avancer — mais l'IA cesse ensuite d'émettre des inputs et
la manche n'est plus jouable normalement. Le correctif définitif est le forçage
du profil natif 1, documenté plus bas.

Extraits du journal (24/10) :

```
[02:04:15]     ready_to_play (joueur) : en ATTENTE de l'hote IA (le sim ne doit pas demarrer sans lui)
[02:04:20]     ready_to_play (IA, humains=ready, IA=ready) -> game_started
[02:04:20] === partie : boucle lockstep demarree (20 fps, pas de 50 ms)
```

**Rattrapage d'historique : conservé pour les vraies connexions tardives.**
`GameRoom.history` (une entrée par trame publiée) et
`attach_late_session(s)` restent utiles au 2e joueur LAN, au client qui se
reconnecte ou à un hôte IA qui arriverait après un `game_started` déjà envoyé
(cas anormal). Ils ne sont plus le mécanisme principal :

- `history` est construit une seule fois par frame dans `GameRoom._run` ;
- seules les sessions **`ready` et `started`** reçoivent les trames live (sans
  ce filtre, l'hôte IA pouvait recevoir les trames 100+ avant son
  `game_started`) ;
- `start()` et `reset_if_empty()` vident `history` à chaque nouvelle partie ;
- un garde (`if s.started: return 0`) empêche un second `ready_to_play` de
  rejouer l'historique une deuxième fois.

**Vérifications.**

| Test | Résultat |
| --- | --- |
| Didacticiel 2, `--feature-flags 2` (tuto 1 terminé), 24/10 01:00 | IA rejoint à la frame 100 ; **99 trames rejouées** (dont 0, 1, 41, 42 et 99) ; actions IA aux frames 100, 135, 145, 265, 400, 541, 955, 1095, 1236, 1360, 1375, 1455, 1545… ; **aucun `SimException`**, partie toujours vivante après plus de 4 min et 3 900 trames ; capture : unités et objectifs normaux |
| 1v1 vs IA, mode 1, 24/10 01:08 | IA rejoint à la frame 99 ; `game_started + 99 trame(s) de rattrapage` ; actions IA dès la frame 100 ; aucun plantage, capture de partie normale |
| Didacticiel 1, mode 3, 24/10 01:18 | l'hôte IA se déclare prêt avant le joueur et attend ; `game_started` à la frame 0 pour les deux ; objectif `2_Expand_2_Built` atteint, frames 1 199+ sans exception |
| **4 parties consécutives, même processus client, 24/10 02:04-02:35** | 02:04:15 joueur prêt → 02:04:20 IA prête → frame 0 ; 02:19:35 → 02:19:40 ; 02:29:28 → 02:29:33 ; 02:35:23 → 02:35:28 (« entraînement contre IA »). Aucun `SimException`, parties jusqu'à la frame ~11 104 ; l'ancien crash survenait vers la frame 240 de la 2e partie |

**Écarts avec les données retail — corrigés le 24/10/2026.** Les
ScriptableObjects FTUE ont été décodés avec UnityPy
(`analysis/dump_ftue_assets.py`, sorties dans `analysis/ftue_assets/`) :

- `GameModeConfig_TEMP_FTUE_TUTORIAL2.asset` -> `GameMode=100`,
  `GameDataProvider=FTUEGame_II`, `PrimaryGameScene=RGameFTUE` ;
- `FTUEGame_II.asset` : `GameLengthOverride=3600`, ressources de départ 400,
  supply 200, `WorkerBuildTime=60`, `AiAutoJoin=0`,
  `TotalFundTimeInMin=60`, deck joueur `75,74,76,0,77,0,80,0`, deck ennemi
  `75,74,76,0,0,0,58,0`, `EnemyAIProfile._id=5` ;
- `RGameFTUE.asset` a pour `DisplayName` **`RGame1v1`** et pointe sur la scène
  `RGame1v1` (GUID `e5faefad…`), dont les `InitialUnits` de
  `RGame1v1_MetaData.asset` correspondent exactement aux 10 actions initiales
  servies par le gabarit.

Le GameData servi par FrontEmu (gabarit replay) utilisait `aiAutoJoin=True`,
`gameLength=540`, 400/400 au départ dans les deux tutos, 60 s de construction
d'ouvrier et 480 s de financement. Ces écarts n'étaient pas responsables du
plantage, mais ils rendaient les manches injouables (tuto 1 sans ressource de
départ, partie coupée à 9 min).

**Correctif définitif (24/10/2026, 18:02) : forcer le profil NATIF 1 en FTUE.**
Le profil 5 déclaré par `FTUEGame_II.asset` est un bot **data-driven** : il garde
un handle périmé dans une liste de groupe tactique et lit `SimPositionComponent`
sur une entité morte, d'où la lecture de `0x3ff8`. L'IA native du didacticiel
(profil 1, `aiprogram.dll`, pilotée par le script de mission) ne fait pas cette
lecture. `prepare_game_data` remplace donc tout profil d'IA en mode FTUE par
`AI_PROFILE_FTUE = 1`, sauf `--ai-profile N` qui reste prioritaire :

```
IA : mode FTUE -> profil 5 remplace par le profil natif 1
ai_assignment_notification -> armee 1, joueur "Robot d'entrainement", profil IA 1
```

Le profil reste **présent** (sinon `ai_armies()` est vide, aucun hôte IA n'est
demandé et le cercle jaune reste vide). Hors modes 3 et 100, rien ne change :
les profils du client sont conservés, hors profils muets 1/8.

| Test | Résultat |
| --- | --- |
| Tuto 1, profil 1, 17:52-18:01 | manche jouée jusqu'au bout ; `tutorial_01_complete` à 18:01:56 ; `feature_flags` 0x0 → 0x2 |
| Tuto 2, profil 1, 18:02-18:11 (10 783 frames) | manche jouée jusqu'au bout ; `tutorial_02_complete` à 18:11:21 ; `feature_flags` 0x2 → 0xf |
| Rejeu tuto 1, 22:34-22:37 | `tutorial_01_complete` renvoyé de nouveau ; aucun blocage serveur |

### Surcharges retail des didacticiels (`--ftue-data`)

`front_emu.py` applique désormais `FTUE_GLOBAL_RETAIL` au `GlobalConfig` du
GameData servi pour les modes 3 et 100, et porte le `fund_source` de chaque
unité initiale à 3600 s (`TotalFundTimeInMin=60`). Les entiers de config sont
en virgule fixe 32 bits (`secondes << 32`).

| Valeur | Tuto 1 (mode 3) | Tuto 2 (mode 100) |
| --- | --- | --- |
| `GameLengthOverride` | 3600 s | 3600 s |
| ressources de départ | 0 / 0 | 400 / 400 |
| `SupplyCapacity` | 300 | 200 |
| `WorkerBuildTime` | 5 s | 60 s |
| `AiAutoJoin` | false | false |
| `HqHealthIncreasePerSupply` | 0 | 0 |
| `CallForHelpDistance` | 20 | 20 |
| `MaxEntityFollowDistance` | 100 | 100 |
| financement initial | 3600 s | 3600 s |

Défaut : `--ftue-data playable` (manche retail jouable : 400/400 et 600 s,
soit 10:00). `--ftue-data asset` sert les valeurs **littérales** des assets
(3600 s, et 0/0 au didacticiel 1) ; `--ftue-data template` conserve l'ancien
comportement (GameData du replay témoin) pour comparer. Les trois modes sont
journalisés :

```
FTUE : GlobalConfig retail du mode 3 applique (...)
FTUE : fund_source de 10 unite(s) initiale(s) porte a 3600 s
```

Vérifications réelles du 24/10 :

| Test | Résultat |
| --- | --- |
| Tuto 1, données retail, 03:39-03:43 | `game_started` frame 0 pour joueur et IA ; chrono 3600 s ; 0/0 puis progression ; objectifs `2_Expand_*` ; aucun `SimException` |
| Tuto 2, données retail, 03:54-04:13 | `game_started` frame 0 ; 400/400 ; chrono 3600 s ; objectifs progressant ; barre de renseignements après `key SPACE post` ; aucun `SimException` |

Captures : `analysis/ftue1_retail.png`, `analysis/ftue1_placed.png`,
`analysis/ftue2_ingame.png`, `analysis/ftue2_space.png`.

### Profil d'IA des didacticiels : forcer le profil NATIF 1

Le client demande `ai_profile_id: 1` pour le tuto 1 et `5` pour le tuto 2. Le
profil 1 s'appelle « Reserved ID for other native non data driven AI »
(`enable: 0`, `config/tuning 0:0`) : dans une partie **normale**, FrontEmu le
remplaçait par le profil 6 (« Normal Bot I ») pour éviter une IA inerte. C'était
une erreur en didacticiel : le profil 1 est l'**IA native du tuto**, pilotée par
`aiprogram.dll` et le script de mission.

Le profil 5 du tuto 2, lui, est un bot data-driven : il plantait
(`SimException` `0x3ff8`) et cessait ensuite d'émettre des inputs. Les deux
tutos sont donc servis en profil 1, quel que soit le profil envoyé par le
client :

```
IA : mode FTUE -> profil 5 remplace par le profil natif 1
IA : mode FTUE -> profil natif 1
```

`--ai-profile N` reste prioritaire (tests et instrumentation). Le remplacement
automatique des profils muets 1/8 reste actif **hors FTUE** uniquement.

**Didacticiel 1 : entrer dans le rayon d'aggro.** Avec l'IA native, la vague de
15 Wasps apparaît à `(74.55, 54.66)` et reste immobile tant que le joueur ne
l'approche pas. `minEntityAgroRange` vaut **10 unités** ; le marqueur jaune de
`3b_AttackEnemy_Stage_1_Step_3_Target_Choke` est à environ **10.9 unités** du
centre de la vague. Un attack-move pile sur le marqueur (relevé du 24/10
05:16 : `(69.8, 44.8)`) s'arrête donc juste hors de portée, la vague n'engage
pas et `Step_4_KillAny` finit en `DependencyFailed` en boucle. Mesure de la
manche réussie du 24/10 17:52 : un attack-move à `(74.1, 46.1)`, soit **8.5
unités**, déclenche l'aggro ; la vague vient au contact et les 15 kills sont
possibles. C'est un défaut du scénario retail (le marqueur est mal placé pour
une IA native passive), pas du serveur : rien n'est forcé côté FrontEmu.

**Correctif optionnel `--ftue-wave-fix`.** Pour les tests automatisés (pas de
souris pour viser `(74.1, 46.1)`), FrontEmu sait replacer la vague dans le
cercle : les `create_entity` de l'armée 1 dont la position est
`Team_0_Choke` sont déplacés à **5 unités** du centre au tuto 1 et **9.5** au
tuto 2 (l'armée du joueur occupe le centre), en direction du choke. Le drapeau
est **désactivé par défaut** : le comportement retail (vague à
`(74.55, 54.66)`, joueur libre de son attaque) reste intact.
`test_ftue_vague_dans_le_cercle` verrouille les deux modes, l'armée 1
uniquement, et l'intégrité de la base ennemie du tuto 2 (`-92.4, -72.1` et
`-87.09, -65.56`). Utilisation :

```
python front_emu.py --ftue --ftue-wave-fix
```

**Régression du 24/10 05:56.** Le commit `8040886` a retiré le profil en FTUE en
s'appuyant sur une lecture erronée de `FTUEGame.asset` (mode 3 ne déclare aucun
`EnemyAIProfile`). Conséquence : plus d'`ai_armies()`, plus
d'`ai_assignment_notification`, armée 1 sans joueur connecté et **cercle jaune
vide** dans les deux didacticiels (essais de 05:10 et 05:17). Le profil doit
donc rester présent, mais forcé à 1. `test_ftue_profile_natif` verrouille les
modes 3 et 100 → `[1]` avec `ai_armies() == 1`, et vérifie qu'un mode hors FTUE
(mode 1, profil 5) n'est pas altéré.

### Assignation de l'IA : état par partie, pas un cache de session (24/10/2026)

`ai_assign` (faut-il envoyer `ai_assignment_notification` au client pour qu'il
ouvre l'hôte IA ?) était calculé **une seule fois** puis conservé pour toute la
vie du serveur. C'était un cache de session alors que la valeur dépend du
GameData de la partie courante :

| Heure | Partie | GameData | `ai_assign` réel | Effet |
| --- | --- | --- | --- | --- |
| 05:10 / 05:17 | tuto 1, profil 1 retiré | 0 armée IA | `False` (mémorisé) | attendu, mais le cache reste |
| 05:41 | tuto 2, profil 5 conservé | 1 armée IA | `False` (cache) | pas de notification ; grâce de 20 s ; `game_started` à 05:42:02 sans IA |
| 06:07 | 1v1, profil 6 servi | 1 armée IA | `False` (cache) | `ready_to_play` 06:07:20 → grâce expirée 06:07:40 → partie sans IA |
| 06:09 | 1v1, profil 6 servi | 1 armée IA | `False` (cache) | `ready_to_play` 06:09:29 → grâce expirée 06:09:49 → partie sans IA |

Les journaux ne montrent ni `IA : assignation ...` ni
`ai_assignment_notification` à 05:41:34, 06:07:12 et 06:09:20, alors que les
dumps `03_20261024-054129_mode100.json`, `04_20261024-060707_mode1.json` et
`05_20261024-060915_mode1.json` contiennent bien une armée avec
`ai_profile_id` (5 puis 6). Le serveur attendait donc 20 s un hôte IA qu'il
n'avait jamais demandé, puis démarrait sans IA — d'où l'impression que « l'IA
met un temps considérable à se déclarer prête » hors didacticiel.

**Correctif.** `refresh_ai_assign(cfg)` recalcule la valeur à **chaque
`join_game`** :

- `--ai` / `--no-ai` sont mémorisés dans `cfg.ai_assign_force` et restent
  prioritaires à chaque partie ;
- sans option, `ai_assign = bool(ai_armies(cfg))` pour le GameData courant ;
- le journal indique désormais explicitement le calcul :

```
IA : assignation ACTIVE (GameData = 1 armee(s) avec ai_profile_id)
ai_assignment_notification -> armee 1, joueur "Robot d'entrainement", profil IA 1
```

Tests de non-régression : `test_ai_assign_par_partie` (recalcul avec puis sans
armée IA, priorité `--no-ai`) et `test_ftue_profile_natif` (modes 3 et 100
forcés au profil natif 1, mode 1 inchangé).

**Constat à surveiller : défaite puis notification de fin.** Le 24/10 à
03:43:34, avec le profil 6, le bot a gagné (`winning_alliance_id: 1`, frame
4162) et le client a quand même envoyé `tutorial_01_complete` neuf secondes
plus tard (03:43:43). Le script du tutoriel valide ses **objectifs**, pas le
résultat du match : le serveur a donc avancé le flag. Avec le profil 1 restauré,
cette configuration ne devrait plus se produire (l'IA native ne gagne pas la
manche). On ne conditionne pas le flag à une victoire : le client est
l'autorité sur la complétion du tutoriel, et un garde serveur risquerait de
bloquer un tuto terminé autrement. À rouvrir si le cas réapparaît.

> Note : `history` n'est pas borné (une entrée par frame pendant toute la
> partie). Aux durées actuelles (540 s, ~10 800 trames) la mémoire reste
> négligeable ; à borner si un mode à parties très longues est ajouté.

## Feature flags : trois ensembles distincts (24/10/2026)

Le mot « feature flag » recouvre **trois** mécanismes différents. Les confondre
fait perdre des heures : le serveur peut très bien annoncer `2v2 = true` dans
`ServerFlags` et le menu rester verrouillé à cause d'un bit de compte.

### 1. Déblocages du compte : `AccountData.feature_flags` (uint64)

C'est le masque que le client lit au login (`[Account] - Checking to see if
completed Tutorial: ...`) et à chaque `reconcile_progression_response`. Il est
servi depuis `--feature-flags` et, depuis le correctif du 24/10, avancé par le
serveur quand un didacticiel se termine.

| Bit | Valeur | `common_pb.FeatureUnlockBit` | Rôle |
| --- | --- | --- | --- |
| 0 | `0x01` | `ProvingGroundsComplete` | **seul bit testé par `IsFeatureUnlocked` dans ce build** |
| 1 | `0x02` | `Tutorial01Complete` | didacticiel 1 terminé |
| 2 | `0x04` | `Tutorial02Complete` | didacticiel 2 terminé |
| 3 | `0x08` | `OnboardingExperienceComplete` | FTUE terminé |
| 4 | `0x10` | `VipAccount` | compte VIP |
| 5 | `0x20` | `RbpAccount` | battle pass payant |

`AccountService.HasFeatureFlag(FeatureUnlockBit)` est **correct** : il fait un
décalage variable (`1 << bit`) et teste le bon bit. C'est la fonction à utiliser
pour interpréter un masque. En revanche `AccountService.IsFeatureUnlocked(...)`
est un **stub** dans ce build :

```
AccountService.IsFeatureUnlocked(UInt64, GameFeatureFlags)   0x183E2E610
  and  dl, 1                     ; rdx = featureFlags
  movzx eax, dl
  ret

AccountService.IsFeatureUnlocked(GameFeatureFlags)           0x183E2E5D0
  mov  rax, [rcx+0x10]           ; AccountService -> ProfileCache
  mov  rax, [rax+0x80]           ; -> AccountData
  mov  rax, [rax+0x18]           ; -> feature_flags
  and  al, 1                     ; ignore le GameFeatureFlags demandé
  ret
```

`GameFeatureUnlockVM.RefreshViewModel` (`0x183CD61F0`) est compilé avec cette
version inline : il parcourt `_requiredFeatureFlags` mais ne lit jamais la
valeur de l'enum, il teste `[AccountData+0x18] & 1` à chaque tour (le `xor dil,
dil` sur échec est le seul état qui change). **Conséquence : dans ce build, le
déverrouillage de toutes les tuiles du menu (2v2, parties personnalisées, …)
dépend uniquement du bit 0**, quel que soit `GameFeatureFlags` demandé.

### 2. Fonctionnalités serveur : `ServerFlags`

`LoginResponse.server_flags` est un message distinct (`front_pb.ServerFlags`) :
`two_vs_two_enabled` (1), `custom_games_enabled` (2), `spectating_enabled` (3),
`eu_region_enabled` (4). FrontEmu les sert **tous à `true`** depuis le login.
Ils pilotent la *disponibilité* (boutons de file, région), pas le cadenas de
déblocage : `FeatureToggles.get_Is2v2Enabled` lit directement
`ServerFlags+0x18`, sans passer par le compte.

### 3. Fonctionnalités de partie : `GameFeatureFlags`

Enum séparé (`RGame/Uncapped/GameFeatureFlags.cs`) : `Custom1v1 = 1`,
`Pvp2v2 = 2`, `Custom2v2 = 4`, `FreeUnitRotation = 8`. C'est ce que les prefabs
passent à `GameFeatureUnlockVM._requiredFeatureFlags`… et c'est justement
l'argument que le stub ignore. Ne pas le confondre avec `FeatureUnlockBit`.

### Pourquoi le menu est resté « ancien » après le didacticiel 2

Chaîne observée le 24/10 à 02:33:45 (`front_emu.log` 222548-222552) :

```
<<< tutorial_part_complete_notification { tutorial_02_complete { } }
    tutorial part complete : part=(?)                 <-- bug du handler
<<< reconcile_progression_request { }
    reconcile_progression -> ... feature_flags=0x2    <-- masque figé au lancement
>>> reconcile_progression_response { ... feature_flags: 2 ... }
```

Le client avait bien envoyé `tutorial_02_complete`, mais :

1. le `.proto` réel déclare `oneof tutorial_part { tutorial_01_complete = 10;
   tutorial_02_complete = 11; }`. Le `.proto` extrait a perdu le `oneof` (les
   deux champs sont `optional`) : `WhichOneof("tutorial_part")` lève
   `ValueError`, le handler retombait sur `part=(?)` et **ne touchait pas aux
   flags** ;
2. le serveur avait été lancé avec `--feature-flags 2`, donc le masque restait
   `0x2` pour toute la session. Or `0x2` n'allume pas le bit 0 : le client
   logue `Checking to see if completed Tutorial: False` et `GameFeatureUnlockVM`
   garde les tuiles 2v2 / personnalisées verrouillées. Le message serveur
   « tutoriel terminé : True » était trompeur (il testait `0x2`), il affiche
   maintenant séparément le bit 0 et les bits des didacticiels.

Le menu complet a déjà été observé avec `--feature-flags 15` (`0x0F`) : le
client logue alors `account_data.feature_flags = 0xf` et les tuiles 2v2 /
parties personnalisées sont présentes et déverrouillées.

**Preuve visuelle (24/10/2026, 03:28).** Serveur relancé avec
`--feature-flags 15`, puis **client relancé à froid** (`launch_test.ps1 -Keep
-Wait 50`, PID 9616 — ancien lanceur, déprécié depuis le 28/10/2026). Menu
observé :

- trois tuiles : **2vIA / 2v2 / 1v1**, toutes cliquables, avec le badge de rang
  `1500` ;

> **Note (06/11/2026)** : la ligue servie n'est plus une constante. Elle est
> déduite de la note par `served_league()` / `LEAGUE_RATING_MIN` (voir
> [`FONCTIONNEMENT_FR.md`](FONCTIONNEMENT_FR.md), « Rang et insigne »).
> L'insigne de rang du client est dessiné depuis `MatchmakingRating.league` :
> une ligue fixe face à une note qui évolue fait afficher un badge faux.
> Les captures antérieures de cette section montrent donc le badge par défaut
> du serveur, pas le rang réel de la note.

- panneau de droite complet : **ACENET**, **INFOS RANGS**, **CONTRATS**,
  **TOP QUOTIDIEN**, **TOP SAISONNIER**, **PARTIE PERSONNALISÉE** ;
- colonne de gauche : **SAISON 0**, **DECK D'UNITÉS**, **OBJETS COSMÉTIQUES**,
  **AMIS**.

Capture : `C:\Users\lego37\AppData\Local\Temp\opencode\cold_flags15.png`
(copie à archiver dans `analysis/` si besoin).

**Une simple reconnexion ne suffit pas.** Après redémarrage du serveur avec
`--feature-flags 15`, le client déjà lancé s'est reconnecté (log
`account_data.feature_flags = 0xf`) mais le menu est resté **simplifié**
(2 tuiles) : l'état de flux FTUE est mémorisé côté client pour la session. Il
faut **quitter puis relancer le client** pour que le login reconstruise le
menu. Autrement dit : changer les flags serveur = redémarrer serveur **et**
client.

### Correctif du handler (24/10/2026)

`process_front` détecte désormais la partie avec `HasField` (fiable même sans
`oneof`), puis :

| Notification | Bits ajoutés | Effet |
| --- | --- | --- |
| `tutorial_01_complete` | `0x02` | didacticiel 1 terminé |
| `tutorial_02_complete` | `0x04` **+ `0x01` + `0x08`** | sortie du FTUE, masque `0xF` si le compte était à `0x2` |

Le bit 0 est ajouté à la fin du didacticiel 2 **à cause du stub ci-dessus** :
sans lui, le menu resterait verrouillé même avec `0x0E`. Ce n'est pas la
sémantique retail (le vrai serveur pose `ProvingGroundsComplete` à la fin des
Proving Grounds) mais c'est la seule façon de rendre le menu complet à ce build.
`set_feature_flags()` met à jour **les deux copies** : `cfg.feature_flags` et
`cfg.profile.account_data.feature_flags` (sinon un `profile_request` ultérieur
re-servirait l'ancien masque). La réponse `reconcile_progression_response`
part immédiatement avec le nouveau masque, et le login suivant le reprend.

Limite : le masque reste **en mémoire**. Un redémarrage du serveur repart de la
valeur de `--feature-flags`. Pour ouvrir directement le menu complet :

```bat
python front_emu.py --feature-flags 15
```

puis relancer le client (le login est le seul moment où `AccountData` est lu).
Pour un compte neuf/FTUE : `--feature-flags 0`.

## Profil, rang, battle pass

`profile_request` arrive à chaque retour au menu / ouverture de l'éditeur de
deck. Répondre un `ProfileData` minimal (ce que faisait le serveur) **remet le
client en état « compte neuf »** : deck minimal, pas de rang, `feature_flags`
à 0. Le serveur renvoie donc désormais le profil complet construit au login
(`refresh_profile`), et mémorise les decks enregistrés
(`save_decks_request` / `save_deck_request` / `save_selected_deck_request`).

Contenu servi au login :

| Élément | Champ | Option |
| --- | --- | --- |
| deck joueur | `profile_data.selected_deck` + `decks` | deck annoncé par le client au login |
| rang 1v1/2v2/2vAI | `profile_data.account_data.ratings` | `--rating` (défaut 1500), `--league` (défaut 1 = IRON) |
| paliers battle pass | `current_season.battle_pass.battle_pass_{free,paid}` | `--bp-items` (20), `--bp-level`, `--bp-step` (1000 XP) |

**Piège** : `ProgressionItemConfig.reward` est déréférencé sans test par
`Uncapped.Reward.FromProto` (via `ProgressionRewardItemRuntime.FromProto` →
`BattlePassRuntime.FromProto`). Un palier sans `reward` présent = 
`NullReferenceException` au login, puis fermeture du client
(« CRASHED! GAME CLIENT RESTART REQUIRED »). Les paliers sont donc créés avec
`deep_fill(item, 2)`.

**Piège n° 2 (écran de progression)** : `reward` présent mais **vide** ne suffit
pas. À l'ouverture de l'écran, `ProgressionRewardItemVM.RefreshViewModel`
(VA `0x183D2E490`) aiguille sur `Uncapped.Reward.RewardType` :

- `ENTITLEMENT` (0) → `EntitlementModel(RewardItemEntitlement[])`, dont le
  constructeur (VA `0x183B6CE60`) fait `rewards[0]` **sans tester la longueur**
  → `IndexOutOfRangeException` si la liste est vide. Et si l'id ne correspond à
  aucun entitlement, `EntitlementVM.RefreshViewModel` (VA `0x183B6DA70`) lève
  une `NullReferenceException` ;
- `FEATURE_UNLOCK` (1) → `UIGameFeatureUnlockModel(...)`, qui ne dépend que de
  l'enum `FeatureUnlockBit` : **aucune donnée Steam**.

En hors-Steam l'inventaire est vide (`SteamLoginAsync: Failed to Get
Authentication ticket from Steam!`), donc **aucun id d'entitlement n'existe** :
les paliers sont servis en `FEATURE_UNLOCK`
(`reward_feature()` ; `--bp-feature` = bit 5 `RBP_ACCOUNT` pour le battle pass,
bit 0 `PROVING_GROUNDS_COMPLETE` pour Proving Grounds). `hist.granted_reward`
est **prioritaire** sur `progression_config.items[i].reward`
(`ProgressionRewardItemRuntime.FromProto`, VA `0x183D2D470`) : il reçoit une
copie de la même récompense, sinon l'écran lit un `Reward` vide.

**Piège n° 3 (seuils)** : le client entrelace les pistes gratuite et payante
(`BattlePassRuntime.InterleaveFreeAndPaidRewardItems`, VA `0x183E25630`) puis
appelle `ProgressionRuntime.AssignProgressionRequiredLevel` (VA `0x183D317C0`)
qui exige des seuils **strictement croissants**. Avec les mêmes seuils sur les
deux pistes il logue 20 fois `Required progress for level N is the same as the
previous level in progression 0.` (bénin mais bruyant) : la piste payante est
donc décalée d'un demi-palier (`--bp-step / 2`).

`profile_data.last_game_info` est **volontairement omis** : présent (même vide),
le client le recopie dans `FrontServerIntegration.CrossSessionGameConnectionInfo`
et propose de « reprendre la partie » à chaque retour au menu.

Les commandes de debug du client (`FrontServerIntegration.CommandDebug*`) sont
envoyées au serveur sous forme de `debug_command_notification`. Elles sont
maintenant appliquées (`apply_debug_command`) puis un profil complet est
repoussé : XP de saison (stat 2), stats du didacticiel (18/19/20), feature
flags, note externe / MMR.

## Crédits et coût de déblocage des unités (réponse mesurée)

Question posée : « où sont les crédits du jeu et combien coûte une unité du
deck ? » Réponse, tirée du code du client :

- **La monnaie EST un objet d'inventaire Steam.** `SteamDigitalCurrencyType`
  vaut `2` (monnaie dure) et `3` (monnaie souple) ; le solde affiché est
  `SteamInventory.GetTotalItemCount(clé_de_devise)`. Il n'existe aucune variable
  locale « crédits » : sans inventaire Steam, le solde est **0**, point.
- **Le prix d'une unité est porté par l'itemdef Steam.** `EntitlementConfig`
  n'a **qu'un seul constructeur**, `EntitlementConfig(InventoryDef)`, et
  remplit `SoftCurrencyCost` (offset `0x30`), `HardCurrencyCost` (`0x34`),
  `SteamPrice` (`0x40`), `Rarity`, `EntitlementType`, `EntityKey`
  (`IntKey<UnitType>` — c'est le lien entité ↔ unité) à partir de l'itemdef
  renvoyé par le backend Steam. Ces prix ne sont **pas** dans les fichiers du
  jeu : `MockShopData.asset` est un stub de 96 octets, et il n'existe aucun
  asset « Entitlement… » (seuls les `UnitDefinition_*.asset`).
- L'UI lit simplement `EntitlementVM.SoftCurrencyPrice` / `HardCurrencyPrice`.

Conséquence pratique : en mode SmartSteamEmu (AppId 480, **aucun support
d'inventaire** — SSE ne sait faire que `RandomItemAwards`, réservé à CS:GO),
on ne peut ni afficher un prix, ni créditer le joueur. Le seul levier
« propre » est le **`free_unit_rotation`** (bit 8 `InRotation` ci-dessous),
qui ne demande aucune donnée Steam.

### App ID Steam : etat et procedure de bascule (22/10/2026)

Configuration actuelle, verifiee dans le dossier du jeu :

| Fichier | Valeur |
| --- | --- |
| `steam_appid.txt` (racine) | `480` |
| `SmartSteamEmu/steam_appid.txt` | `480` |
| `SmartSteamEmu/config.xml` | `AppId 480`, `ManualSteamId 76561198000...` |
| `SmartSteamEmu/SmartSteamEmu.ini` | `AppId = 480` |
| `SmartSteamEmu/launcher.ini` | `AppId = 480` |
| `frontconfig-client.toml` | `bypass_steam_auth = true` |

L'App ID 480 (Spacewar) est le seul utilisable tant que la licence beta est en
pause : Steam refuse de delivrer un ticket pour l'App ID du jeu, et le client
le journalise (`SteamLoginAsync: Failed to Get Authentication ticket from
Steam!`) sans bloquer le login, car le FrontEmu accepte un ticket vide.

Procedure de bascule vers le nouvel App ID (des qu'il sera fourni par Steam) :

1. remplacer `480` par le nouvel ID dans `steam_appid.txt` (racine du jeu et
   dossier `SmartSteamEmu`) ;
2. `SmartSteamEmu/config.xml` : `<AppId>...</AppId>` ;
3. `SmartSteamEmu/SmartSteamEmu.ini` et `launcher.ini` : `AppId = ...` ;
4. relancer SmartSteamLoader (la config est relue au demarrage) ;
5. garder `bypass_steam_auth = true` tant que la licence n'est pas active,
   puis passer a `false` pour tester le vrai ticket Steam ;
6. verifier dans `Player.log` : `Steam Initialized!`, l'App ID, puis l'absence
   de `SteamLoginAsync: Failed...` ; cote serveur, `login STEAM ... ticket=N
   octets` doit avoir N > 0.

> **Verifie le 2026-11-08** : avec `bypass_steam_auth = false` et Steam reel
> (AppID 480 force par le proxy), le client obtient un **ticket Valve reel de
> 234 octets** et le login reussit :
> `login STEAM : name='ilego37' steam_id=76561198090297144 ticket=234 octets`
> (voir `Documentation/steam/16_pont_inventaire_steam.md`).

Limites SSE inchangees : pas d'inventaire/devise Steam, pas de matchmaking
Steam ; l'App ID ne change que l'identite presentee a Steam.

Pour la rotation, la liste des cles du build est extraite :
`analysis/UnitTable.asset.raw` + `analysis/hexdump_unit.py` donnent
`UnitTable { count = 64 }` et les noms dans l'ordre
(`1 Gunbot, 2 Wasp, 3 HQ, 4 MissileBot, 5 Worker, 6 Bomber, 7 Mortar, …`).
Attention : les `deck.units` échangés dans le protocole (`75, 74, 76, 73` dans
le deck du client) ne sont **pas** ces clés — c'est un autre espace d'ids
(ids du `UnitDefinition`/sim). Il faut donc, pour la rotation, servir l'union
des clés `UnitTable` et des ids vus dans `steam_login_request_data.deck`.

> **Implémenté (20/10)** : `common_pb.FreeUnitRotationConfig` porte maintenant
> `repeated uint32 unit_list = 1; int64 unix_time_start_seconds = 2;`
> (`proto/_stub_common_pb.proto`, régénéré dans `gen/`). Le login sert
> `LoginResponse.free_unit_rotation` = clés `UnitTable` **1..64** ∪ ids vus dans
> les decks (68 ids dans le cas du deck du client). Option : `--free-units`
> (`all` par défaut, `off`, ou `1,2,3`). Effet vérifié côté tests : liste servie,
> `IsUnitInFreeRotation` → bit 8.

## Déblocage des unités (mécanique)

`AccountService.GetUnitUnlockedFlags` (VA `0x183E2E320`) construit un masque :

| Bit | Nom | Source |
| --- | --- | --- |
| 1 | `Cheat` | variable de debug interne |
| 2 | `Free` | l'unité n'a **pas** de clé d'entitlement |
| 4 | `Owned` | `SteamInventory.IsOwned(entitlement)` |
| 8 | `InRotation` | `LoginResponse.free_unit_rotation.unit_list` |
| 16 | `Vip` | drapeau VIP |

`IsUnitUnlocked` = masque ≠ 0. Le déblocage « propre » passe donc par
`free_unit_rotation` (implémenté, voir ci-dessus) et/ou l'inventaire Steam.

### Cosmétiques : même verrou, aucune clé serveur

`SelectCosmeticItemModel.CacheEntitlementData` (VA `0x183B69790`) fait
exactement la même chose que pour les unités :

```
cosmetic = StaticTables.CosmeticItemTable.Get(key)
cle      = cosmetic.Definition[+0x54]              (IntKey<Entitlement>)
Owned    = SteamInventory.IsOwned(cle)             [this+0x14]
Prix     = cosmetic.Definition[+0x38]              [this+0x18]
```

et `SteamInventory.IsOwned` (VA `0x183E86920`) renvoie **vrai** si la clé
d'entitlement est invalide **ou** si Steam n'est pas initialisé, mais **faux**
dès qu'une clé valide existe sans item dans l'inventaire. Il n'y a **aucune
liste de cosmétiques possédés dans le profil** (`ProfileData.cosmetic_loadout`
ne contient que les 12 slots équipés) : impossible de débloquer les cosmétiques
payants depuis le serveur.

Deux leviers restent, tous deux côté client :

- `VariableRegister.UnlockAllUnits` (`get_UnlockAllUnits` `0x180708550`,
  consommée par `DebugInventoryServiceUIController.OnUnlockAllUnitsChanged`) :
  variable de debug prévue par les devs, mais **aucun** `DebugCommandNotification`
  du protocole ne permet de la basculer ;
- hook Frida `BA_UNLOCK=1` (voir `frida_hooks.js` section 14) qui force
  `GetUnitUnlockedFlags` → `0xF` et `SteamInventory.IsOwned` → `1`
  (unités **et** cosmétiques, y compris les prix affichés comme « possédés »).
- à essayer avant tout patch : l'argument de ligne de commande
  `-unlockallunits` (le `VariableRegister` est alimenté par la ligne de
  commande, cf. `-frontoverride` ; **non vérifié**).

### Cosmétiques : état mesuré le 20/10 (trois voies, une seule utile)

**1. `LoginResponse.cosmetic_loadout` (`--cosmetic SLOT=ID`) — marche pour les
cosmétiques connus du client seulement.**
Servi dans `LoginResponse.cosmetic_loadout` (champ 16) et
`ProfileData.cosmetic_loadout` (champ 18), chargé par
`CosmeticsUtils.LoadFromProto` → `Cosmetics.EquipCosmeticAsset` — **sans test de
possession Steam**. Deux pièges :

- `deep_fill()` rend **tous** les slots présents avec `id = 0` → le client
  équipe l'id 0 → plantage immédiat à
  `[Account] Loading ProfileCache with new payload.` Il faut **`ClearField`**
  chaque slot avant d'écrire (fait dans `build_login_response`) ;
- un id **absent de la table locale** du client plante aussi (testé :
  `--cosmetic hq_skin=12` → mort au chargement du profil ; `army_color=1`
  passe sans problème). La table du client n'est donc pas les 107 entrées de
  `CosmeticItemTable`, mais les cosmétiques **possédés + les défauts**.

**2. `ArmyConfig.deck.entitlements[].cosmetic_asset_keys` (`--cosmetic-key ID`)
— la voie « données de jeu », sans effet sur sa propre base.**
Un `.rep` **est** un GameData complet : `analysis/dump_armies.py` y montre, par
armée, `banner_id`, `portrait_id` et la liste `cosmetic_asset_keys`
(ex. joueur : `[158, 197, 106, 12, 31, 101, 178, 54, 6, 7, 8, 9, 76, 77]` —
l'id **12** y est, c'est donc bien un cosmétique légitime du build). Le serveur
peut donc réécrire cette liste (l'option retire d'abord les cosmétiques de
**même type** — table `id → type` lue dans `analysis/cosmetic_ids.tsv`).
**Résultat mesuré : aucun changement visuel sur sa propre base** (diff de
`t2.png`/`t9.png` : 0,55 % de pixels, uniquement l'horloge). Les cosmétiques
d'une armée **étrangère** (l'IA) viennent, elles, de
`AIAllowedCosmeticCollectionFor1v1Random.asset` + `AICosmeticCollection`.

**3. L'écran « OBJETS COSMÉTIQUES » est vide → il affiche son contenu de
maquette.** Sans inventaire Steam, la liste est vide et l'UI laisse les textes
de design du prefab : `// DÉCORATION DE MATRICE`, `// APPARENCE DE BASE`,
« Croiseur Corona Mk2 », « Matrice Impériale Mk2 », etc. Ce ne sont **pas** des
cosmétiques du jeu. Même phénomène pour les paliers du battle pass
(`FEATURE_UNLOCK` → vignettes barrées). **Conclusion inchangée : les
cosmétiques payants exigent un `EntitlementCache` alimenté (itemdefs Steam).**

Rappel du mapping de types (`analysis/cosmetic_ids.tsv`) :
`42` = couleur d'armée, `74` = **skin de QG** (11 = défaut, **12 = QG Ultra
78**), `77` = bannière, `78` = emotes, `83` = portrait, `75/76/79/80/81/82` =
autres slots (annonceurs, fatalité, spray…).

## Résumé de carrière : `18446744073709551615/0 victoire(e)`

Symptôme observé après une victoire. Ce n'est pas un bug d'affichage : la piste
**Proving Grounds** de `PlayerProgression` était servie avec ses **clés** mais
sans ses **items** (`proving_grounds.items` vide). L'écran de fin de partie
calcule `N = nombre d'items - 1` (→ `-1`, affiché en `uint64` =
`18446744073709551615`) et `M = nombre d'items` (→ `0`).

Correctif : `fill_player_progression` recopie désormais les items des pistes
construites au login (`CFG.pg_track`, `CFG.bp_track` : `granted_reward` inclus,
`FEATURE_UNLOCK`), et `fill_battle_pass` est idempotent (`del items[:]` avant
recopie, sinon `refresh_profile` doublait les paliers).

## Rendu des unités : ce que disent les traces (20/10)

Symptômes rapportés : la base ne « pose » pas (pas d'animation d'atterrissage),
les unités se déplacent sans animation de marche, les tirs restent figés, les
unités à animation d'apparition sont invisibles.

Toutes les unités ainsi que le QG ont des points de vie représenté par un
barregraphe situé au dessus de l'unité de la couleur du joueur concerné 
| Moi | allié | ennemie 1 | ennemie 2 |
| Vert | Turquoise | Rouge | orange |
note: un bug gelant l'animation fait que les unité alliés peuvent être invisibles
et le QG au dessus du barregraphe

**Mesure du 21/10 (1v1 et 2v2, 00:10-00:50)** : « la base ne pose pas » se
produit sur la **première partie après un lancement**, et le QG ne se pose
**jamais** de toute la partie (pods figés à 09:42, 08:45, 07:20… jusqu'à la fin).
Ce n'est pas un délai : `--start-delay-ms 45000` ne change rien (pods encore
figés 48 s après `game_started`), et avec `--ftue` (IA passive) ils sont encore
en l'air à 2 min 37. La **2ᵉ partie de la même session** est normale (base posée
dès le début) — c'est l'initialisation de la scène de jeu qui n'a lieu qu'à la
première entrée, pas la réplication ni les prefabs. Détail et tableau de mesures
dans la section 2v2 ci-dessus.

Mesures sur `frida_trace.log` (partie Proving Grounds complète) :

| Compteur | Valeur | Lecture |
| --- | --- | --- |
| `VIS.getModel` | 707 appels, **41 151 non nuls** / 49 nuls | les modèles 3D existent, ce n'est pas un problème d'asset |
| `VIS.submesh` | 140 | les sous-meshes sont ajoutés |
| `VIS.cosmetic` | 187 | les couleurs cosmétiques sont résolues |
| `VIS.procSim` | 45 / fenêtre | la synchro sim → vue tourne |
| `VIS.transitions` | **0** | `Unit.HandleStateTransition` (`0x183BFEF50`) **n'est jamais appelée** |
| `VIS.viewT/F` | **0 / 0** | `Unit.IsViewableFrom` (`0x183BFD960`) n'est jamais appelée non plus |

Conclusion : ce n'est **pas** un manque de prefab. Le désassemblage de
`UnitManager.ProcessSimulationUpdate` (`0x183C08010`) montre que le fan-out des
changements d'état passe par **`EventRunner.TriggerStateEvents`**
(`0x183BD60F0`), puis par `Unit.TriggerStateEvents(EntityState)`
(`0x183C020C0`) et `Unit.TriggerAnimationsForState(EntityState)`
(`0x183C01A00`) — pas par `HandleStateTransition`. Ces trois fonctions sont
maintenant tracées (`VIS.evtState`, `VIS.unitStateEvt`, `VIS.animState`,
`VIS.timeline`) : si elles restent à 0 alors que `procSim` tourne, l'état de
simulation ne change jamais côté présentation ; si elles comptent, le problème
est en aval (Animator / timeline), pas dans la réplication.

## Trois journaux, trois usages

| Journal | Contenu | Granularité |
| --- | --- | --- |
| `front_emu.log` | ce que le serveur **reçoit** et **décide** | message |
| `frida_trace.log` | ce que le client **fait** (protocole, VIS, IA, prédicats) | événement, **ms** |
| `frida_asm.log` | ce que le processeur **exécute** | appel, **ms** |

Toutes les lignes portent `t = Date.now()` (ms epoch) **et** un horodatage
`[HH:MM:SS.mmm +%06dms]` : les trois journaux se recollent à la milliseconde.

### Traceur ASM v2 (20/10) : le Stalker faisait planter le jeu

Mesuré sur deux essais (06:15 et 06:23) : dès que le Stalker suivait des
threads, le jeu mourait en **0,1 à 0,9 s**, sans aucune exception dans
`Player.log` (seul le rapport de crash Unity contient la pile). Les journaux
d'initialisation ont donné la cause exacte :

- `frida_asm.log` : `ASMREADY {"stalker"...}` puis
  `ASMCRASH {"type":"single-step","address":"ntdll.dll+0xa0fd4"}`.
- `frida_trace.log` (l'autre traceur, attaché en même temps) a vu la **même**
  exception : `type":"single-step","instr":"ntdll.dll+0xa0fd4","r11":"0x244"` —
  `r11` porte RFLAGS à cet endroit, et le flag TF y est déjà retombé : c'est un
  piège « single-step » **du Stalker**, pas du jeu.
- Le rapport de crash Unity (`%TEMP%\Uncapped Games\Battle Aces\Crashes\
  Crash_2026-10-20_*`) donne la pile du thread fautif :

  ```
  ntdll  NtWaitForAlertByThreadId   <- instruction fautive
  ntdll  RtlAcquireSRWLockExclusive
  frida-agent  +0x9c302, +0x9f946
  ntdll  RtlRaiseException / KiUserExceptionDispatcher
  ntdll  RtlWaitOnAddress x3 / KERNELBASE WaitOnAddress
  ```

  Traduction : un thread de travail Unity était **bloqué dans
  `WaitOnAddress`** avec le flag TF du Stalker encore posé ; au réveil, le
  piège est livré comme une vraie exception, notre handler la journalise et
  renvoie `false` (on ne masque pas un crash), donc le processus meurt.

- Au moment de l'attache (~1 s après le lancement, juste après
  `GfxDevice: creating device client`), **`GameAssembly.dll` n'est pas encore
  chargée** : c'est pour ça que les 3 hooks `AccountService.*` échouaient avec
  `access violation accessing 0x183e2e320` (adresse d'analyse, pas encore
  relogée par le loader).

Corrigé dans `frida_asm.js` v2 :

1. **Stalker désactivé par défaut.** Le mode par défaut est « hooks ciblés »,
   le même mécanisme que `frida_hooks.js` (72 hooks, jamais un crash).
   `stalker: true` (ou `ASM_STALKER=1`) reste possible, avec un `ASMWARN`.
2. **Installation différée** : les VA sont converties en `base + (va -
   0x180000000)` **quand** `GameAssembly.dll` apparaît (essai toutes les
   250 ms), plus jamais d'`access violation` au démarrage. Les entrées non
   résolues apparaissent en `ASMHOOKWAIT` puis finissent en `ASMHOOK`.
3. **Noms lisibles** : `analysis/names_index.tsv` (414 143 méthodes →
   201 847 adresses distinctes, généré par `analysis/build_names_index.py`)
   remplace `GameAssembly.dll+0x1a2b3c` par `Unit.HandleStateTransition`
   dans `fn` **et** `caller`.
4. **Vue large sans Stalker** : `analysis/make_asm_hooks.py --type Unit
   --max 150` génère une liste de hooks (donc des lignes horodatées) pour un
   ou plusieurs types, au lieu du ratissage Stalker.

### Ce que le traceur écrit maintenant

- `ASM` : un appel par ligne — `t` (entrée, ms), `tid`, `dt` (durée),
  `fn`, `caller` (qui l'a appelée), `a` (2 premiers arguments), `ret`.
- `ASMENTER` : seulement si le hook a `"enter": true`. Indispensable pour les
  fonctions qui **ne rendent jamais la main** : `ASMENTER` sans `ASM` en face
  = appel bloqué (c'est la signature du blocage de simulation du 1v1).
- `ASMDIS` : si le hook a `"disasm": n`, les `n` premières instructions
  **réellement exécutées** (`0: sub rsp, 0x28`, `12: syscall`, …).
- `ASMQUIET` : le hook a atteint son `max` de lignes ; `ASMSTAT` (toutes les
  60 s) : nombre d'appels par fonction sur la fenêtre.
- `ASMCRASH` : exception non traitée — `type`, `code`, `tid`, `instr`
  (instruction fautive), `address`, `bt`, et `hint` (« trap Stalker … »).
- `ASMFOLLOW`, `ASMSUM`, `ASMMODULES`, `ASMHOOK`, `ASMHOOKWAIT`,
  `ASMHOOKERR` : instrumentation.

### Configurer un hook (`frontemu/asm_hooks.json`)

```json
{ "va": "0x183C01A00", "name": "Unit.TriggerAnimationsForState",
  "ret": null, "args": 2, "max": 800, "enter": true }
{ "module": "USER32.dll", "export": "DispatchMessageW", "ret": null }
{ "module": "KERNEL32.DLL", "off": "0x1a2b", "ret": "int" }
```

`va` = adresse d'analyse (build 37822, base `0x180000000`) ; `ret` = `int`,
`bool`, `u64` ou `null` (void) ; `max` par défaut 5000.

Options du pilote : `ASM_LOG`, `ASM_RUN_MS`, `ASM_WAIT_MS`, `ASM_CONFIG`,
`ASM_TARGETS` (nom du process), `ASM_PID` (force un pid), `ASM_STAT_MS`,
`ASM_NAMES`, `ASM_NO_NAMES=1`, `ASM_STALKER=1`.

Vérification du câblage (`node ba_trace_asm.mjs`) : lancer un PowerShell qui
fait `Start-Sleep` en boucle, puis `ASM_PID=<pid>` + un hook
`{ "module": "ntdll.dll", "export": "NtDelayExecution", "ret": "int" }` :
on doit voir `ASM` avec `caller: KERNELBASE.dll+0x462ce` (= `SleepEx`) et
`ret: 1073741860` (`STATUS_ALERTED`). Testé OK le 20/10.

### Ordre d'initialisation observé (pour savoir *quand* instrumenter)

| Δ depuis le lancement | Événement |
| --- | --- |
| ~1 s | `GfxDevice: creating device client` — **GameAssembly.dll pas encore chargée** |
| ~2 s | `GameAssembly.dll` mappée → les hooks VA deviennent installables |
| +14 s | `VIS.getModel` ×20, réception de la config client (`CFGDUMP`) |
| +14 s | `GameServerIntegration.Init` |
| +16 s | `AI.initForGame` (1 sim), `NewGrpcConnection`, `FrontServer.Login` |
| +21 s | `login_response`, `FinalizeLoginResponse`, `version_response`, `get_game_versions_response` |

Conséquence pratique : inutile d'attacher avant le chargement de
`GameAssembly.dll` (les hooks échouent), et inutile d'attendre la fin du login
pour instrumenter la couche Unity/VIS.

À noter aussi dans cette séquence : `SKIP simulation.dll+0x99fc0 — simulation.dll
absent`. Ce module **n'existe pas** dans ce build (la simulation est liée
statiquement dans `GameAssembly.dll`) : tout hook écrit pour `simulation.dll`
est silencieusement ignoré. Les VA de `Simulation`/`UnitManager`/`Unit` vivent
toutes dans `GameAssembly.dll` et se vérifient avec `analysis/find_addr.py`.

## Replays : ça marche (validé le 20/10 au soir)

Aucun RPC de replay dans les protos (`front_pb` n'a ni liste ni « lancer un
replay ») : le replay est **local**. Le client contient une machine à états
complète (`RGameSingleton+RGameReplayFileState`, `+RGameReplaySmokeTestState`,
`Replay.LoadFromStream/Play/Seek`, `AutoSaveReplays`).

### 1. Les options de replay : variables prouvées, noms d'arguments à retrouver

**Correction du 30/10/2026** : l'ancienne conclusion « les options sont
INERTES » était trop forte. Le désassemblage de `GameAssembly.dll` prouve que
`ReplayFiles` (`VariableRegister+0x280`), `ReplaySmokeTest` (`+0x298`),
`ReplayStartFrame` (`+0x288`) et `ReplayEndFrame` (`+0x290`) sont **lues** par
la FSM (`RGameInitialState.Update`, `RGameReplayFileState`,
`RunSmokeTestReplayUpdate`).

Ce qui est réellement établi :

- l'essai du 20/10 utilisait la forme `-replayfiles ...` (un seul tiret) ;
- `ParseVariableArguments` (`0x183795520`) ne retient que les arguments
  commençant par `--`, retire les deux caractères, et prend l'argument suivant
  s'il ne commence pas par `-` ;
- ces invocations n'ont donc jamais rempli le dictionnaire construit par
  `ParseVariableArguments` ;
- `ParseAliases` (`0x1837957A0`) ne reconnaît en plus que `-frontoverride` →
  `Variable.set_Value` ;
- `ReadVariables` pointe vers `0x6af170`, une adresse **partagée non
  désassemblable** : on ne peut pas conclure qu'elle est vide, ni prouver le
  mapping clé → variable.

Conséquence pratique : `-frontoverride` fonctionne ; pour les replays, il
faut essayer la forme à double tiret, par exemple
`--ReplayFiles C:\BAReplays\test.rep`, `--ReplaySmokeTest true`,
`--ReplayStartFrame 0`, `--ReplayEndFrame 1000`. La casse et le nom exact des
clés restent **non prouvés** ; un essai négatif ne suffira pas à conclure
tant que `ReadVariables` n'est pas résolu.

### 2. Comment le jeu choisit (preuve assembleur)

`RGameSingleton+RGameInitialState.Update` (`0x183DEC5A0`), après le login :

```
0x183DEC894  rcx = VariableRegister.Instance + 0x280      ; ReplayFiles (string[])
0x183DEC8B5  je  0x183decc7f                              ; valeur nulle -> sortie
0x183DEC8BB  cmp qword ptr [rax + 0x18], 0                ; longueur du tableau
0x183DEC8C0  jne 0x183decc3a                              ; -> [FSM+0x308] RGameReplayFileState
0x183DEC8D6  rcx = VariableRegister.Instance + 0x298      ; ReplaySmokeTest (bool)
0x183DEC8F6  jne 0x183decc20                              ; -> [FSM+0x310] RGameReplaySmokeTestState
0x183DEC90C  rcx = VariableRegister.Instance + 0x2a0      ; 3e bool
                                                          ; -> [FSM+0x318]
0x183DECBF5  par défaut                                   ; -> [FSM+0x2f8] menu
```

Attention : ce bloc n'est atteint **qu'après `login_response`**. Sans front
qui répond, `Update` sort avant (`[this+0x20] == 0`) et rien ne se passe —
c'est pour ça qu'un premier essai de patch « sans serveur » semblait sans
effet.

`RGameReplaySmokeTestState.TransitionIn` (`0x183DF4BD0`) lance la coroutine
`RGameSingleton.RunSmokeTestReplayUpdate`, qui fait :

```
Path.Combine(Application.streamingAssetsPath, "SmokeTestReplay") + "*.rep"
-> "Starting replay smoke test number of files: {0}"
-> Replay.LoadFromStream(FileStream)
-> vitesse = ProfilingOutput ? 1.0f : 16.0f
-> set_PlaybackSpeed(vitesse) ; Play(vitesse) ; Seek
-> "Load replay: ..." puis "Completed replay: ..." puis Application.Quit(2)
```

Le smoke test est **conçu pour aller vite** : la variable
`VariableRegister.ProfilingOutput` (offset `0x2B0`) vaut `false` par défaut,
donc le jeu choisit la constante `16.0f` (`RVA 0x64E4A90`, `00 00 80 41`).
La constante `1.0f` est à `RVA 0x64E44C8` (`00 00 80 3F`). Le saut qui
choisit entre les deux est à `0x183DF92A7` (`74 05`). C'est la cause du
lecteur à ×16 observé le 26/10.

`replay_patch.mjs` neutralise ce saut (`90 90`) : le replay démarre donc à
**1×**, tout en laissant les boutons de vitesse de l'interface
(`UIInGameReplayController`) utilisables ensuite. Détail et preuves :
[`../analysis/REPLAY_VITESSE_FR.md`](../analysis/REPLAY_VITESSE_FR.md).

### 3. Procédure qui marche (patch Frida + dossier)

```bat
rem FrontEmu doit tourner (login obligatoire)
work\frontemu\lancer_replay.bat
work\frontemu\lancer_replay.bat "C:\...\AutoSaveReplays\mon.rep"
```

Ce que fait le lanceur (`lancer_replay.bat` -> `lancer_battle_aces.ps1 -Replay`) :

1. copie le `.rep` (argument, sinon le plus récent de `AutoSaveReplays`) dans
   `Battle Aces_Data\StreamingAssets\SmokeTestReplay\` (le dossier est vidé de
   ses `.rep` avant) ;
2. repare le registre Steam et demarre FrontEmu si besoin (voir « Lanceur
   unifie ») ;
3. lance `Battle Aces.exe` en direct, sans SmartSteamLoader ;
4. lance `replay_patch.mjs` (Frida, attache le processus ~2 s après le départ)
   qui applique deux patchs, avec vérification des octets d'origine :

```
0x183DEC8F6   0F 85 24 03 00 00   jne 0x183DECC20
      devient E9 25 03 00 00 90   jmp 0x183DECC20 ; nop

0x183DF92A7   74 05               je 0x183DF92AE (choix de 16.0f)
      devient 90 90               nop nop -> chemin 1.0f
```

Le premier patch force la branche « ReplaySmokeTest » : le jeu charge tous les
`.rep` du dossier, les joue avec la caméra spectateur, puis se ferme à la fin
(`Application.Quit`). Le second force la vitesse de départ à 1×.

Revalidation du 26/10/2026 avec le vrai Steam : le replay de la partie 1v1
solo (`ilego37-vs-Robot...15.06.36.rep`) est relu par ce chemin. Journal
`%TEMP%\ba_retail_replay.log` : `Starting replay smoke test number of files:
1`, `Load replay: ...`, `Completed replay: ...`, puis fermeture automatique
du client. La barre de replay affiche **1x** ; l'horloge de partie passe de
`09:56` à `08:16` en 100 secondes réelles, et le replay de 12 289 frames
(≈ 3 min 20 à 60 Hz) se termine après ~3 min 20 de lecture. Il n'y a donc
plus d'accélération ×16.

`replay_launch.py` ne fait plus que déléguer au lanceur unifié ; l'ancien
chemin SmartSteamLoader est supprimé (il detournait le registre Steam).

Remarques :

- les adresses sont propres au build **37822** ; à re-vérifier après mise à
  jour. `replay_patch.mjs` vérifie les octets avant d'écrire et échoue
  proprement si le build a changé ;
- le patch est en mémoire seulement (rien n'est écrit dans le jeu) ;
- plusieurs `.rep` dans `SmokeTestReplay\` = lus à la suite ;
- le mode `RGameReplayFileState` (`ReplayFiles`) n'est pas utilisé : impossible
  de remplir un `string[]` sans passer par Frida, alors que le dossier suffit.

## Limites (registre : ../../Documentation/LEDGER/04_points_ouverts.md)

> **Statut** : limites de méthode, pas des TODO. Registre : [LEDGER/04](../../Documentation/LEDGER/04_points_ouverts.md).



- **Animations / atterrissage** : ⚠️ mesuré le 21/10 — le QG **ne se pose
  jamais** sur la 1ʳᵉ partie d'une session, quel que soit `--start-delay-ms`
  (testé jusqu'à 45 s) ni le mode (1v1/2v2) ; la 2ᵉ partie est normale. Ce n'est
  donc pas le préchargement : c'est l'initialisation de la scène de jeu à la
  première entrée. Contournement : jouer/abandonner une partie courte d'abord
  (voir le tableau de mesures dans la section 2v2). Piste de fond : tracer
  `EventRunner.TriggerStateEvents` sur une 1ʳᵉ partie (voir « Rendu des unités »).
- **Replays jouables** : ✅ validé le 20/10 (`lancer_replay.bat`, voir la
  section « Replays »).
- **Débrief / écran de résultat** : ✅ corrigé le 20/10 (voir « Fin de partie
  1v1 »), enchaînement `résultat → baptême du feu → contrats → sentier de la
  guerre → menu` sans plantage. Entête « Aucun(e) » : ✅ résolu le 20/10 au soir
  (`EndOfGameResponse.game_mode` jamais rempli → `MODE_NONE`).
- **Cosmétiques** : toujours bloqués par l'absence d'`EntitlementCache`
  (itemdefs Steam). L'équipement hors-Steam n'est possible que pour les
  cosmétiques déjà connus du client (voir « Cosmétiques : état mesuré »).
- **Écrans vides = textes de maquette.** Dès qu'une liste servie est vide
  (cosmétiques, contrats, paliers), l'UI Unity laisse apparents les textes du
  prefab, préfixés `//` (`// IDENTIFIANT D'ACCÈS`, `// DÉCORATION DE MATRICE`,
  `Croiseur Corona Mk2`…). Ce n'est **pas** un bug de localisation ni un jeu de
  données caché : c'est le contenu de démonstration des prefabs. Pour le faire
  disparaître il faut servir des données, pas patcher l'UI.
- **Mode hors-ligne** : non commencé.
- **Client headless** : illusoire à court terme (le client est un jeu Unity
  complet) ; en revanche un **harnais de tests gRPC** (`test_patches.py`,
  `smoke_*.py`) couvre déjà la logique serveur.

## Handles de joueur : `fix_handle` (correctif NRE en partie)

Le client identifie un joueur par `SimPlayerHandle` (struct : `steam_id`,
`is_aliased`, `ai_profile_id`, `player_name`). À la réception d'une action
relayée il fait `SimPlayersBuffer.GetSimPlayerByPlayerHandle`
(VA `0x183E5F010`) → `SimPlayerHandle.Equals(PlayerGameHandle)`
(VA `0x183E5BED0`), qui **déréférence sans test** :

```
other.player_handle_with_name   -> puis .player_handle
```

Un `player_handle_with_name` sans `player_handle` interne (cas de l'IA hébergée
par le client, qui n'a qu'un `player_name` + `ai_profile_id`) provoque donc une
`NullReferenceException` sur la **première action relayée de l'IA**, et le
client se ferme (« CRASHED! GAME CLIENT RESTART REQUIRED »).

Le serveur matérialise donc ces sous-messages avant de renvoyer un handle
(`fix_handle()` dans `front_emu.py`, appliqué aux armées IA, dans la boucle
lockstep et à `connect_request`) : `player_handle_with_name.player_handle { }`
doit être **présent**, même vide.

## Notes d'outillage (à ne pas réapprendre)

Ces pièges ont coûté du temps ; ils sont ici pour ne pas les rechercher.

- **PowerShell** : pas de *heredoc* (`& $PY - <<'PY'` échoue). Écrire un
  fichier `.py` puis l'exécuter. Les `python -c "…"` avec guillemets imbriqués
  sont également mal mangés par le parseur PowerShell : même solution.
- `Get-ChildItem -Include` combiné à `-File,Directory` ne renvoie rien :
  utiliser `-Recurse -Filter "*.xxx"`.
- `Select-String` sur un fichier de 298 Mo (`il2cpp.json`) est très lent :
  préférer les scripts `analysis/find_group.py`, `find_str_ref.py`,
  `json_keys.py` (lecture ligne à ligne, filtre sur `"group"`).
- **Encodage** : `Get-Content` affiche le README en mojibake (UTF-8 lu comme
  ANSI). Ne jamais réécrire ces fichiers via PowerShell : utiliser l'éditeur
  (les accents seraient détruits).
- **UnityPy** est installé (`pip install UnityPy`, 1.25.4) et c'est l'outil qui a débloqué les tables du jeu : `analysis/index_assets.py` construit
  `assets_map.json` (18 159 assets → bundle, 28 s) en lisant seulement
  `env.container` (pas de décompression des objets), puis
  `analysis/dump_assets.py <nom.asset>` extrait les octets bruts d'un asset du
  gros bundle `22afcd27…bundle` (1,6 Go) et liste ses chaînes.
- Les assets `ScriptableObject` sont **sans type tree** (build IL2CPP) :
  `read_typetree()` ne marche pas. On lit les octets bruts et on décode à la
  main. Les « tables » du jeu (`*Table.asset`) suivent toutes le même format :
  `int32 count` puis, par élément, `int32 key`, puis les champs
  (`IntegerElement.key` en tête). C'est ce qui a donné `analysis/parse_aipt.py`
  (`AIProfileTable` → `analysis/ai_profiles.json`) et `analysis/hexdump_unit.py`
  (`UnitTable` : 64 entités nommées).
- `analysis/find_addr.py <VA>` : VA → nom / signature / groupe, sans charger les
  298 Mo (scan ligne à ligne, ~10 s). `find_group.py <motif>` fait l'inverse.
- **Les pilotes Frida n'existent pas dans le dépôt** : ils sont dans
  `C:\Users\lego37\AppData\Local\Temp\opencode\frida-install`
  (`ba_trace.mjs`, `ba_trace_asm.mjs`, `node_modules`). Les *agents* JS, eux,
  sont dans `frontemu/` (`frida_hooks.js`, `frida_asm.js`, `asm_hooks.json`) et
  sont copiés par les `.bat` (y compris `ba_trace_asm.mjs`, qui a une copie de
  référence dans `frontemu/`). Si `npm` doit être réinstallé, refaire
  `npm i frida` dans ce dossier.
- Frida 17 (bindings Node) : `script.message.connect(cb)` (style GObject),
  `script.exports.<nom>()` pour les `rpc.exports`, `script.post({type:…})` +
  `recv()` pour parler à l'agent. `Stalker.follow(tid, { events: { call: true },
  onCallSummary })` **exige** `events.call` pour que `onCallSummary` soit appelé ;
  `Stalker.exclude(module)` accepte un `NativeModule` (base/size).
- Frida 17 a **déplacé les API d'exports** : `Module.getExportByName` /
  `findExportByName` ne sont plus les mêmes qu'en 16 (`getGlobalExportByName`,
  méthodes d'instance sur `NativeModule`). `frida_asm.js` essaie les 5 formes
  connues (`adresseExport()`), donc pas de dépendance à la version.
- **Un export de `KERNEL32.dll` / `USER32.dll` est souvent un *forwarder*** :
  le binaire appelant est redirigé vers `KERNELBASE.dll` à l'import, donc
  hooker l'export de `KERNEL32` ne voit rien. Pour un test de câblage, viser
  `ntdll!NtDelayExecution` (appelé directement) plutôt que `Sleep`.
- `analysis/names_index.tsv` (48 Mo) : `rva <TAB> Type.Methode <TAB> signature`,
  généré par `analysis/build_names_index.py` (~1 min, lecture en flux des
  298 Mo) ; 414 143 méthodes mais **201 847 adresses distinctes** (le linker
  fusionne le code identique : plusieurs méthodes partagent un VA, on garde la
  première). `analysis/make_asm_hooks.py` s'en sert pour générer des hooks.
- **BOM** : `Set-Content -Encoding utf8` (PowerShell 5) écrit un BOM UTF-8. Frida
  tolère, mais mieux vaut le retirer (`[IO.File]::WriteAllBytes` avec
  `bytes[3..]`) pour les scripts JS. Pour le README et les fichiers accentués,
  utiliser l'éditeur, pas PowerShell.
- **Coordonnées de clic** : `analysis/autotest.py shot` réduit l'image de moitié
  (1920×1080 pour un client 3840×2160), donc **1 pixel de capture = 2 pixels
  écran**. `wclick` attend des fractions du client (`x/1920`, `y/1080`) et évite
  la conversion. Pour mesurer un bouton, `wcrop` recadre et agrandit une zone ;
  on lit le centre sur l'image zoomée, puis on clique avec les mêmes fractions.
  **Ne jamais réutiliser les coordonnées d'un autre écran** : le bouton
  « COMMENCER L'ENTRAÎNEMENT » est à `y≈962` sur l'intro du tuto 1 et `y≈889`
  sur celle du tuto 2 (70 px d'écart). La carte « W » du tuto 1 est à
  `(105, 990)` sur la capture, soit `wclick 0.0547 0.9167` ; le clic
  `0.039 0.930` tombait à gauche de la carte. Détails : `analysis/OUTILS_FR.md`.

## Menu de debug / console (touches livrées dans ce build)

Extraites de `PlayerActions.inputactions` (bundle
`03ea80691548bd9ae4025f0c566acb1b.bundle`, copie brute :
`analysis/PlayerActions.raw`) :

| Action | Touche |
|---|---|
| `TerminalDebug/ToggleTerminal` | `Maj + \`` (accent grave) |
| `TerminalDebug/ToggleTerminalFull` | `Maj + Alt + \`` |
| `GameplayDebug/ToggleDebugUI` | `U` |
| `GameplayDebug/ToggleDebugInventoryUI` | `I` |
| `GameplayDebug/ToggleDebugControlManagerUI` | `F4` |
| `GameplayDebug/ToggleDebugMenuInformationUI` | `Maj + M` |
| `GameplayDebug/PauseSelectDebugMenuInformationUI` | `Maj + M` |
| `GameplayDebug/ToggleUnitDebugMenu` | ≈ `Maj + K` |

Les prefabs correspondants existent (`DebugControlManagerUI.prefab`,
`DebugMenuInformation.prefab`, `MMDebugScreen.prefab`, bundle
`2fa2b6e70fed51f3d26c422052c7443a.bundle`). Si rien ne s'affiche en jeu, c'est
que l'instance n'est pas créée dans ce mode : dans ce cas, le seul moyen de
piloter un replay reste `lancer_replay.bat` (section « Replays »).

### Toutes les touches du jeu (extraction du 20/10)

`analysis/parse_inputactions.py` relit l'asset `InputActionAsset` du bundle et
écrit **toutes** les liaisons dans `analysis/keybindings.tsv` (55 actions,
63 liaisons) et une version lisible `analysis/keybindings.txt`. Les plus utiles
en jeu (les touches de commandement sont celles qui manquaient) :

| Touche | Action | Effet |
|---|---|---|
| `F1` | `ShowOptions` | menu en jeu (OPTIONS / **ABANDON**) |
| `F2` | `ShowOptionsMenu` | options |
| `F3` | `Concede` / `RestartCurrentGame` | **abandonner** (test rapide du débrief) |
| `F4` | `QuitFTUE` / `ToggleDebugControlManagerUI` | quitter le tutoriel / UI de debug |
| `F5`/`F6`/`F7` | emotes 1/2/3 | emotes |
| `F9` | spray | tag au sol |
| `I` | `ShowCosmeticsAbilities` | panneau cosmétiques/capacités |
| `L` | `ToggleReplayUI` | barre de replay |
| `U` | `ToggleDebugUI` | UI de debug |
| `M` | `PauseSelectDebugMenuInformationUI` | menu d'info debug |
| `Home` | `TeleportUnits` | téléporte les unités (debug) |
| `Q W E R` | cores / foundry | production |
| `A S D F` | 2e core / starforge | production |
| `Z` | expansion | |
| `C` / `V` | upgrade foundry / starforge | |
| `Tab` | `FocusOnHQ` | caméra sur le QG |
| `1 2 3` + `` ` `` | groupes de contrôle | |
| `K` | sélecteur de ping | |
| `Échap` | `CancelButton` | |
| `Espace` | `Continue` | valider |

Mettre la souris dans un bord de l'écran fera bouger la caméra, sa position peu être
observé dans la minicarte en bas à droite de l'écran.
À retenir pour nos tests automatiques : **F3 = abandon immédiat**, c'est le
chemin le plus court pour atteindre l'écran de résultat (utilisé pour valider le
correctif du débrief).

### Les menus sont CONTEXTUELS : F1 **puis** F3 (relâcher entre les deux)

Précision importante du 20/10 (elle explique plusieurs « la touche ne fait rien »
de nos essais) :

- `F1` (`ShowOptions`) **ouvre** le menu en jeu, dans lequel se trouve l'entrée
  **ABANDON** ;
- `F3` (`Concede`) n'agit **que lorsque ce menu est ouvert** : pressé en jeu,
  seul, il ne fait rien (aucune erreur, aucun message) ;
- il faut donc **relâcher** la touche entre les deux (un `keydown` maintenu ne
  déclenche pas la seconde action), d'où la séquence `F1` → pause → `F3`.

Côté automatisation, `analysis/autotest.py` fournit exactement ça :

```bat
python analysis\autotest.py keys F1,F3          rem 0,12 s d'appui, 0,6 s entre les deux
python analysis\autotest.py keys F1,F3 0.2 1.5  rem appui 0,2 s / pause 1,5 s
python analysis\autotest.py rclick X Y          rem clic droit
python analysis\autotest.py drag X1 Y1 X2 Y2    rem glisser-deposer (0,6 s)
```

`drag` envoie 24 mouvements intermédiaires : Unity ne reconnaît pas un
`down`/`up` sans mouvement entre les deux.

Les touches sont envoyées en **scan code** (`MapVirtualKeyW` + `KEYEVENTF_SCANCODE`)
et non en code virtuel seul. Limite mesurée le 20/10 : **le jeu ignore les
touches injectées par `SendInput`**, même en scan code et même fenêtre au premier
plan. Les **clics souris fonctionnent** parfaitement (`click X Y`), et l'icône de
menu en bas à droite (`≈ 3704,1446`) ouvre le même menu que `F1`. En pratique :

- automatisation fiable = **souris** : `click` sur l'icône de menu, puis sur
  ABANDON / CONTINUER ;
- les touches `F1`/`F3` sont à réserver aux essais **manuels**.

## Animations absentes à la première partie — RÉSOLU (21/10)

> **Cause trouvée et corrigée côté serveur** : le client lit
> `InputActions.debug_game_speed` (champ 4) dans **chaque** trame et, quand la
> valeur change, poste `GameSpeedChangedSignal` → `TimeSystem.SetTimeScale`.
> FrontEmu ne remplissait jamais ce champ (= 0) : sur la première partie, la
> première trame faisait passer l'horloge de présentation de 1 à **0**, puis
> toutes les trames valant 0, plus aucun signal n'était posté → horloge gelée
> pour tout le match. Correctif : `ia.debug_game_speed = 1.0` à chaque trame
> (voir « La cause réelle » plus bas).

Symptôme signalé : les animations (atterrissage de la base, intro) ne se jouent
pas lors de la **première** partie après le lancement du jeu, alors qu'elles
fonctionnent dès la seconde.

`Player.log` montre que le client précharge les prefabs d'unités **après** avoir
annoncé `ready_to_play` :

```
Connecting to: 127.0.0.1:10148 Service: game
Loading map
...
Unit prefab finished loading. prewarming events Worker
Unit prefab finished loading. prewarming events Crab
...
```

L'hypothèse initiale (20/10) était que le préchargement n'était pas fini quand
la simulation démarre, et que retarder `game_started` suffirait
(`--start-delay-ms`, journal : `ready_to_play (joueur, humains=ready) ->
game_started dans 2500 ms (prechargement des prefabs cote client)`).

**Mesure du 21/10 : l'hypothèse est fausse.** Avec `--start-delay-ms 45000`, les
pods sont **encore figés 48 s après `game_started`** ; avec `--ftue` (IA passive)
ils sont toujours en l'air à 2 min 37 ; en 1v1 comme en 2v2 le QG ne se pose
jamais de toute la partie. Ce qui compte n'est pas le délai mais le **nombre de
chargements de scène** : la 2ᵉ partie de la session est immédiatement correcte.

`--start-delay-ms` reste utile pour d'autres réglages (laisser le client finir de
charger avant de lancer le sim), mais **ne corrige pas** l'atterrissage. Voir le
tableau de mesures et le contournement dans la section « 2v2 ».

### Hypothèse « le serveur initialise quelque chose trop tard » : TESTÉE, ÉCARTÉE (21/10)

L'hypothèse naturelle (et proposée en jeu) était : un réglage côté serveur est
initialisé trop tard et ne prend effet qu'à la partie suivante. Test direct :

1. le serveur écrit désormais **chaque GameData servi** dans
   `frontemu/gamedata_dumps/<n>_<horodatage>_mode<mode>.json` + `.pb`
   (`dump_game_data()`, dossier ignoré par git) ;
2. deux 1v1 de la même session : la **1ʳᵉ** (à froid) puis la **2ᵉ** (à chaud) ;
3. comparaison des deux dumps :

```bat
python analysis\diff_gamedata.py frontemu\gamedata_dumps\01_..._mode1.json ^
                                 frontemu\gamedata_dumps\02_..._mode1.json
```

Résultat :

```
A : 01_20261021-012912_mode1.json (5164 feuilles)
B : 02_20261021-013135_mode1.json (5164 feuilles)
ajoutes dans B : 0
retires (dans A seulement) : 0
valeurs differentes : 0
GAMEDATA IDENTIQUE (hors champs ignores)
```

Et les deux `.pb` ont le **même SHA-256** (`7ACBE553ED866D4B…`, 323 828 octets).
Le serveur envoie donc **exactement les mêmes octets** dans les deux cas : la
différence n'est pas dans les données de partie (ni armees, ni entites, ni
`initial_actions`, ni grille, ni carte, ni seed). Elle est **côté client**, dans
l'initialisation de la scène/des prefabs au premier chargement — ce qui colle
avec `Player.log` (« Unit prefab finished loading. prewarming events … ») et
avec le fait que l'atterrissage finit par se produire très tard (pod encore en
descente à 09:32 sur la 1ʳᵉ partie).

Conséquence pratique : aucun réglage serveur (`--start-delay-ms`, `--ftue`,
sélection de témoin) ne peut corriger ce point ; le contournement reste
« jouer/abandonner une partie courte d'abord ». Pour aller plus loin, il faut
instrumenter le **client** (événement d'atterrissage : `EventRunner.
TriggerStateEvents`, `VIS.evtState` / `VIS.animState`) et comparer 1ʳᵉ vs 2ᵉ
partie.

Outil de comparaison : `analysis/diff_gamedata.py` accepte `.json` ou `.pb` et
affiche les chemins ajoutés / retirés / modifiés (listes indexées, valeurs
tronquées) ; `--max=N` et `--ignore=rng_seed_value,...` au besoin.

### Ce que le client exécute au chargement (trace Frida du 21/10)

Traceur : `analysis/ba_load.js` (hooks posés par adresse depuis
`names_index.tsv`, aucune interaction avec il2cpp), piloté par
`node analysis/frida_run.mjs analysis/ba_load.js frontemu/frida_load.log`,
puis résumé par `python analysis\trace_summary.py frontemu\frida_load.log`.

Chaîne reconstruite : `Simulation.CheckForCountdownFinish()` (coroutine) →
`CountdownFinishedSignal` → `CameraController`, `UIIntelligenceBar` et
`UIInGameContent.OnCountdownFinished` → `PlayGameIntroUIAnimation`
(TimelineAsset) → `GameIntroCompleted`.

Mesures (1ʳᵉ puis 2ᵉ partie de la même session, 1v1, mêmes réglages serveur) :

| Étape | 1ʳᵉ partie (à froid) | 2ᵉ partie (à chaud) |
| --- | --- | --- |
| `AssetMemory.LoadSceneAsset` | **appelé** à 0 s | **jamais appelé** |
| début du compte à rebours | +8,40 s après le chargement | immédiat |
| `UnitManager.PrewarmUnitPool` | +8,42 s | +0,03 s |
| préchauffage des prefabs (18 appels) | **53 ms** | **11 ms** |
| `PlayableDirector.Play(asset)` ×2 | +11,24 s | +2,73 s |
| `PlayGameIntroUIAnimation` | +11,81 s | +2,99 s |
| `CountdownFinishedSignal` | +17,21 s | +8,72 s |
| `GameIntroCompleted` | +18,45 s | +9,95 s |

À savoir : le « compte à rebours de 5 s » dure en fait **8,7 à 8,8 s** entre le
début de la coroutine et le signal de fin, et l'animation d'intro démarre
**≈ 5,5 s avant la fin** du compte à rebours (`PlayGameIntroUIAnimation` est
appelée à +3 s, le signal Tombe à +8,7 s).

Conclusion de la comparaison : **la séquence d'appels est identique** dans les
deux cas (mêmes fonctions, même ordre, mêmes écarts relatifs). Ce qui change :

1. la 2ᵉ partie ne recharge pas la scène (`LoadSceneAsset` n'est appelé qu'une
   fois par session) ;
2. le préchauffage des prefabs d'unités est **5 fois plus rapide** à chaud.

Autrement dit, le client *joue bien* l'intro et le compte à rebours la première
fois ; ce sont les objets animés (pods/QG) qui ne sont pas dans le bon état. Le
prochain point à instrumenter est la **création/présentation de l'unité QG**
(`UnitPresentationFactory`, `UnitManager`, états d'entité
`EventRunner.TriggerStateEvents`), pas le serveur.

Note d'outillage : `Simulation.get_IsInPregameCountdown` est appelée ~40 fois
par seconde par le HUD ; le traceur ne journalise que les changements de valeur
(masquée sur 1 octet, le reste de `rax` étant du bruit pour un `bool`).

### Symptôme annexe observé : menu flou (cosmétique, 21/10)

Après plusieurs parties enchaînées (et une seule fois sur un relancement à
froid), le menu est resté **flou** alors qu'aucune fenêtre n'était affichée :
c'est l'effet de flou que le client applique au menu quand un panneau est
ouvert. Les panneaux ouverts depuis ce menu ( `OBJETS COSMÉTIQUES`, etc.) sont
nets, et le menu reste **cliquable** (un clic sur `1V1` lance bien une partie,
l'arène est nette). Retour au menu → de nouveau flou. Un redémarrage du client
ne l'a pas forcément levé.

Piste : l'état « panneau ouvert » n'est jamais refermé (probablement une
fenêtre de récompense de progression dont le contenu n'est pas rendu, cf.
`progression_state` / `daily_login_rewards_track` envoyés par FrontEmu).
Aucun impact sur le jeu lui-même ; à creuser avec le chantier « progression
normale ».

### La cause réelle : `InputActions.debug_game_speed` (21/10)

Le blocage n'était ni la scène froide, ni le préchauffage, ni les timelines :
c'est **l'horloge de présentation** du client qui restait à `TimeScale = 0`
pendant toute la première partie.

Mesure directe (traceur `analysis/ba_tlnow.js`, lecture des champs de
l'`IPresentationTime` porté par `TimelineSystem` en `+0x20`) :

```
ts = 0                  TimeScale
now = 73.0606…          Now (figé)
nowu = 180 → +1/s       NowUnmodified (avance !)
de = 0                  Delta
```

`PresentationTime` (RVA `0x3AEBD00`, champs `+0x10` TimeScale, `+0x14` Now,
`+0x18` NowUnmodified, `+0x1C` Delta, `+0x20` DeltaUnmodified) fait
`Now += dt * TimeScale` et `Delta = dt * TimeScale`. À `TimeScale = 0`, **tous**
les présentation-presenters sont figés : `CommonAnimationComponent`,
`AudioSourceManager`, `VisualEffectManager`, `TimelineSystem`… D'où le pod qui
ne se pose jamais (timeline d'atterrissage bloquée) et les unités invisibles
(animations de spawn à l'échelle 0).

Qui met ce 0 ? Pile d'appel au moment du `GameSpeedChangedSignal` :

```
SignalRouter.PostSignal[GameSpeedChangedSignal]
GameServerIntegration.ProcessInputActions(InputActions, Boolean)   +0x1f1
GameServerIntegration.ProcessUpdate
RGameInstance.ProcessUpdate
```

Désassemblage de `GameServerIntegration.ProcessInputActions`
(RVA `0x3E52D30`, VA `0x183E52D30`, dans la section PE `il2cpp`) :

```asm
movss xmm1, [r13 + 0x24]        ; InputActions.debug_game_speed (champ 4)
ucomiss xmm1, [rdi + 0xfc]      ; comparé à la vitesse mémorisée
je 0x183e52f21                  ; identique -> rien à faire
movss [rdi + 0xfc], xmm1
mov rcx, [rdi + 0x138]
mov r8, TypeInfo:GameSpeedChangedSignal
movd edx, xmm1
call 0x1811f3e50                ; SignalRouter.PostSignal<GameSpeedChangedSignal>
```

Autrement dit : **la vitesse de jeu est pilotée par le serveur, trame par
trame**, via ce champ (nom préfixé `debug_`, mais bien lu par le client
Release). FrontEmu ne le remplissait pas → 0.

Enchaînement exact de la première partie :

| Heure | Événement | Effet |
| --- | --- | --- |
| +5,6 s après le clic | `Replay.Load` → `Replay.Pause` (actions du témoin) | `SetTimeScale(0)` puis `(1)` ; la vitesse mémorisée `[GameServerIntegration+0xFC]` passe à **1** |
| `game_started` + 0,75 s | 1ʳᵉ trame `InputActions` sans `debug_game_speed` → **0** ≠ 1 | `GameSpeedChangedSignal(0)` → `SetTimeScale(0)` |
| ensuite | toutes les trames valent 0 → comparaison égale | **plus aucun signal** : `TimeScale` reste 0 jusqu'à la fin du match |
| fin de partie | `GameSpeedChangedSignal(0)` puis `(1)` | l'horloge repart (c'est ce qu'on voyait « tout s'anime au débrief ») |

Pourquoi la 2ᵉ partie fonctionne : la vitesse mémorisée vaut déjà **0** (laissée
par les trames de la partie précédente), donc la première trame à 0 ne produit
aucun changement → aucun signal → `TimeScale` reste à 1 (valeur posée par le
chargement). Le bug est donc bien un **problème de première trame**, pas de
scène froide.

Correctif (dans `front_emu.py`, boucle lockstep) :

```python
ia.debug_game_speed = 1.0     # vitesse normale, à chaque trame
```

Vérification (`analysis/ba_tscall.js` : valeur + adresse de retour de
`TimeSystem.SetTimeScale`, échantillon de l'`IPresentationTime`) :

| | avant | après |
| --- | --- | --- |
| `SetTimeScale` | `0` (chargement), `1`, puis **`0` isolé** à `game_started` | `0` puis `1` au chargement, **plus rien** |
| `TimeScale` en partie | **0** en permanence | **1** en permanence |
| `Now` / `Delta` | figés (73,06 / 0) | avancent (+1/s / 0,0166) |
| QG | pod en l'air, modules fermés | **posé sur le pad**, modules ouverts avec les ouvriers |
| tutoriel | figé | progresse (« Le Papillon (ANTI-GROSSE)… ») |

Séquence d'intro observée sur captures (1v1, 21/10 04:17, ~0,4 s entre images) :

```
t+17,0 s  le pod descend au-dessus du pad, jet de lumière + poussière
t+19,5 s  pod posé, anneau bleu allumé
t+20,7 s  compte à rebours « 3 » avec les deux portraits (CONTRE)
t+23,6 s  09:59 : les modules s'ouvrent, arcs électriques, ouvriers visibles
```

C'est exactement la séquence qui était figée avant le correctif (pod en vol,
modules fermés, aucune animation de spawn).

À noter : `debug_game_speed` sert aussi au lecteur de replays (pause/×2), donc
l'envoyer à 1.0 en partie est le comportement attendu. Le champ
`InputActions.debug_game_time_step_ms` (champ 3) est lui aussi lu par le client
(`/1000` → pas de temps), déjà rempli correctement par FrontEmu.

## Inventaire protobuf complet (`analysis/proto_inventory.md`)

Question récurrente : « pourquoi ne pas lister **tous** les appels protobuf, pour
savoir à chaque fois ce qu'il faut envoyer ? » — c'est fait, et c'est
**régénéré depuis le code** (donc jamais périmé) :

```bat
python analysis\proto_inventory.py
```

Le script relit `frontemu/proto/*.proto` **et** `frontemu/front_emu.py` et écrit :

- `analysis/proto_inventory.md` — tableaux lisibles ;
- `analysis/proto_inventory.tsv` — une ligne par champ (filtrable).

Contenu :

1. **les 11 services déclarés** (Account, Data, Discovery, External, Front,
   GameManager, Matchmaking, Party, Reward, Game, Debug) avec la mention
   « utilisé par le client » — seuls **FrontService** et **GameService** le sont ;
2. **les 4 enveloppes du client** (`FrontServerConsumer`,
   `FrontClientConsumer`, `GameServerConsumer`, `GameClientConsumer`) : numéro de
   champ, type, **statut dans FrontEmu** (`traite`, `en-tete`, `non reference`,
   `emis`, `jamais emis`) et surtout **la ou les réponses émises** (`emit("...")`,
   y compris les envois différés : `broadcast_started`, boucle lockstep) ;
3. **le détail des champs de chaque réponse** (tags protobuf à remplir) ;
4. **les champs jamais utilisés**.

État au 20/10 : **un seul champ client n'est pas référencé** —
`force_matchmaking_batch` (message de debug, jamais envoyé par ce build), plus
`message_context` qui est un simple en-tête présent sur tous les messages.

> C'est ce document qui évite les erreurs « il manque un champ » : pour chaque
> requête on lit la ligne correspondante et on sait exactement quoi renvoyer
> (et quel champ laisser à 0 est dangereux — cf. `game_mode` → « Aucun(e) »).

## « QG Ultra 78 » = cosmétique de QG, pas une unité

Trouvé dans `CosmeticItems_fr-FR.asset.raw` (offset `0xed8`) : enregistrement
`clé 0x009ae88cc514b000` + longueur `0x0c` + `QG Ultra\u00a078`. C'est un skin
de QG (« HQ Power Command 78 », image `UI_Promo_HQ_Power Command 78.png`).

L'id **78 n'existe pas** dans `UnitTable` (les clés vont jusqu'à 105, 77 → 80
saute 78) : les lignes « Army 078 » du battle pass sont des placeholders
`[PH] Army 0xx`. Seul le cosmétique est réel.

**Précision du 20/10** : le nom « 78 » est le numéro du *modèle*, pas la clé de
la table. Le skin de QG du build est de type **74** (`CoreSkin`) et ne compte
que **deux** entrées dans `CosmeticItemTable` (**11** = défaut, **12** =
premium). Preuve indépendante : les decks enregistrés dans les replays de la
bêta portent `cosmetic_asset_keys = [158, 197, 106, 12, 31, 101, 178, 54, 6, 7,
8, 9, 76, 77]` — l'id 12 y est, c'est donc bien un cosmétique légitime.
Attention : côté serveur, l'id 12 **n'est pas connu de la table locale du
client** → `--cosmetic hq_skin=12` plante au login (voir « Cosmétiques : état
mesuré »). Aucun chemin serveur ne l'accorde (même verrou que les unités).

## Matchmaking : deux correctifs serveur (20/10)

Le client ne quitte l'état « recherche » que sur
`matchmaking_queue_update { in_queue: false, game_found: false }` ou
`lobby_closed_notification`. Deux trous corrigés dans `front_emu.py` :

1. **Fin de partie** — `update_in_game_status_notification { in_game: false }`
   renvoie maintenant le `matchmaking_queue_update` de sortie ; sinon le
   panneau « recherche » restait affiché et une nouvelle partie était
   impossible.
2. **Annulation de partie personnalisée** — `leave_lobby` envoie aussi
   `lobby_closed_notification { closure_type: DISBANDED (1) }`, et
   `start_lobby_game` envoie à chaque pair `create_game_response` puis
   `lobby_closed_notification { closure_type: GAME_START (3) }`.

Preuve assembleur : `ProcessMatchmakingQueueUpdate` (`0x183E38A50`) avec
`in_queue=0, game_found=0` → `UpdateMatchmakingStatus(NULL)`
(`0x183E35CD0`) ; `ProcessLobbyClosedNotification` (`0x183E48AD0`) vide la
Party (+0x178), passe le lobby à CLOSED (+0x190), puis appelle
`UpdateActiveLobbyStatus(NULL)` **et** `UpdateMatchmakingStatus(NULL)` ; il ne
filtre pas sur `front_receiver`. Dumps : `analysis/d_lobby.txt`,
`d_queueupdate.txt`, `d_mmstatus.txt`.

## Lancer le jeu nous-mêmes (utile pour tester sans embêter)

> **Mise à jour du 28/10/2026 — méthode actuelle.** Cette section décrit
> l'ancienne méthode SmartSteamEmu, conservée pour l'historique. Le build
> retail `Battle Aces (Beta) - free` démarre maintenant **directement** avec le
> vrai Steam, le relais `steam_api64.dll` et `-frontoverride` ;
> `SmartSteamLoader` n'est plus utilisé. Voir
> `demarrage/05_lancement_et_diagnostic_FR.md` et
> `demarrage/04_pannes_et_pieges_FR.md` (chemins relatifs à la racine `work/`).

À l'époque de cette méthode, le jeu ne démarrait pas via `Battle Aces.exe`
seul (Steam non initialisé). Le lanceur était
`SmartSteamEmu\SmartSteamLoader_x64.exe`, qui lit
`SmartSteamEmu\SmartSteamEmu.ini` (section `[Launcher]` : `Target`, `StartIn`,
`CommandLine`) et injecte l'émulateur Steam. `SSELauncher.exe` (racine du jeu)
écrit, lui, `SmartSteamEmu\launcher.ini` — les deux fichiers peuvent diverger
(celui livré pointait vers `D:\Battle Aces (Beta) - free\`, inexistant).

`analysis/launch_test.ps1 -Cmd "<arguments>" [-Wait 35] [-Keep]` encapsule
tout : il remet `Target`/`StartIn` sur le dossier courant, écrit la
`CommandLine`, lance le loader, attend, puis affiche les lignes intéressantes
de `Player.log`. Sauvegarde de l'ini d'origine :
`SmartSteamEmu.ini.bak_opencode`.

## Piège d'analyse : le code du jeu n'est pas dans `.text`

`GameAssembly.dll` a une section `.text` de **7 Mo** (runtime IL2CPP) et une
section `il2cpp` de **82 Mo** qui contient tout le code du jeu (les VAs
`0x183xxxxxx`). `analysis/scan_callers_fast.py` ne scannait que `.text` : il
répondait « aucun appelant » pour toutes les méthodes du jeu. Corrigé (les deux
sections sont scannées, recherche par `bytes.find` pour la vitesse, et
`owner()` reçoit bien une RVA). Toujours vérifier qu'un « 0 appelant » n'est
pas un artefact de section.

## Les différentes insatllation du jeu

Le jeu est installé à trois emplacements distinct et ne réagissent pas de la même
manière.

1. E:\Battle Aces (Beta)\Battle Aces (Beta) - free\
   Installation la plus fiable. Depuis le 28/10/2026, elle démarre en direct
   avec le vrai Steam et le relais, sans émulateur (voir
   `demarrage/05_lancement_et_diagnostic_FR.md`, à la racine `work/`).
2. E:\Battle Aces (Beta)\default
   Installation qui semble être la moins modifiée, car le jeu demande la licence
   à steam à son ouverture, mais se ferme si elle ne trouve pas de licence active
3. E:\Battle Aces (Beta)\Battle Aces (Beta)\
   Installation qui ne nécessite pas d'émulateur pour démarrer, mais pose un
   problème à la connexion, peut-être causé par le fait que l'installation
   possède deux fichiers de plus que le précèdent

L'éditeur de jeu ce trouve là "C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor"
mais il ne dois servir que pour créer un nouveau build
D'autre éditeurs ont été trouvé sur D: et il a été confirmé via unity hub que les 
dépendances ont été installé "D:\Program Files\Unity\Hub\Editor"

### Les replay, une autre source d’analyse ###
Il a été noté que l’utilisation de replay archivé pour comparer une situation c’est avéré fructueux à chaque reprise maintenant que le jeu peu jouer les replay
Les replay archivé ne doivent pas être déplacé ou modifier, il sera préférable d’en faire une copie dans l’espace de travail
Les replay archivé du build 37822 sont stocké

## Interception des messages (mode « Burp ») et trace ASM

### 1. Tap applicatif (`tap.py`)

Tout message entrant/sortant passe par `tap.py` (active avec `BA_TAP=1`) :

- journal **JSONL** `tap_messages.jsonl` : horodatage, sens (`in`/`out`),
  pair, type protobuf complet, texte ;
- **regles de reecriture a chaud** (`tap_rules.json`, recharge si mtime change) :

```json
[
  {"dir": "out", "type": "front_pb.FrontClientConsumer",
   "match": "connected_client_count: 1",
   "merge": "debug_info_update { connected_client_count: 42 }"},
  {"dir": "in", "type": "front_pb.FrontServerConsumer",
   "match": "get_game_versions { }", "action": "drop"}
]
```

`merge` fusionne un texte protobuf dans le message (reecriture), `drop`
supprime le message (`apply` renvoie `None`). Test hors-ligne :
`python tap_selftest.py` -> `merge -> 42`, `drop -> None`,
`passthrough -> True`.

Activation :

```powershell
$env:BA_TAP="1"
python front_emu.py --port 10148 --bind 0.0.0.0 --game-address 127.0.0.1 --game-port 10148
Get-Content tap_messages.jsonl -Tail 5
```

### 2. Trace ASM (Frida/Stalker) — `analysis/ba_asm_trace.js`

Trace **les appels executes** dans une fonction et ses callees :

```powershell
$env:BA_ASM_RVA="3e86920"      # RVA (IsOwned)
node analysis/frida_run.mjs analysis/ba_asm_trace.js frontemu/frida_asm.log
python analysis/_asm_summary.py frontemu/frida_asm.log
```

`_asm_summary.py` convertit chaque cible en nom via `names_index.tsv`.
Application a `SteamInventory.IsOwned` : appels a `Dictionary.FindEntry` (les
deux caches) et `IsValid` -> confirme le corps documente. Les appels ont lieu
**au demarrage** (login, ~91 appels) et pas seulement a l'ouverture du menu
cosmetiques.
