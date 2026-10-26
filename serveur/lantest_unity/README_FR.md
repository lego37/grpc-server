# Client LAN Unity - sources de reference

Ce dossier contient une **copie de reference** des scripts Unity du client
LAN graphique utilise pour tester FrontEmu. Les projets Unity eux-memes ne
sont pas dans le depot `work` (trop volumineux) : la source de verite reste
sur le disque de la machine de QA.

## Source de verite (hors depot)

| role | fichier |
|------|---------|
| client IMGUI editeur/runtime | `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\Scripts\LanTestClient.cs` |
| sonde de scene et lancement de deux clients | `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\Editor\PlayProbe.cs` |
| validation gRPC isolee | `E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets\Editor\GrpcProbe.cs` |
| scene et build du client autonome | `E:\Battle Aces (Beta)\unity\LanTestClient_2022\Assets\Editor\LanTestBuild.cs` |

Les copies de ce dossier servent de sauvegarde versionnee et de documentation.
Si un script est modifie dans Unity, recopier la version finale ici.

## Pourquoi un client dedie

Le demarrage complet du jeu (`RGameInit`, `RGameSingleton.Awake/Init`) reste
invalide : l'IL reconstruite par Cpp2IL contient des methodes malformees. Le
client LAN evite ce chemin et fournit une interface IMGUI minimale, utilisable
dans l'editeur et dans un build Mono :

- connexion au flux duplex `/front_pb.FrontService/FrontConnection` ;
- login Steam/SmartSteamEmu, creation ou jointure d'un salon 1v1/2v2 ;
- pret, depart, sortie du salon, deconnexion ;
- affichage du profil, du membre du salon, de l'endpoint de partie et du
  journal ;
- F2 masque/affiche le panneau.

Les messages protobuf ne viennent **pas** de `RGame.Generated` : ses
accesseurs recuperes levent `InvalidProgramException`. Le client utilise
`LanTestMessages.dll`, genere depuis `serveur/lantest_proto` avec les
namespaces `LanTest.*` (voir `serveur/lantest_cs/README_FR.md`).

## Dependances officielles

Le remplacement des DLL recuperees est obligatoire pour que gRPC fonctionne :

| assembly | version | taille |
|----------|---------|--------|
| `Grpc.Core.dll` | 2.46.6 | 484 632 octets |
| `Grpc.Core.Api.dll` | 2.46.6 | 59 672 octets |
| `Google.Protobuf.dll` | 3.15.8 | 390 248 octets |
| `grpc_csharp_ext.dll` | plugin natif officiel | 12 684 056 octets |
| `grpc_csharp_ext.x64.dll` | plugin natif officiel | 12 684 056 octets |

Dans Unity, les plugins natifs sont dans `Assets/Plugins/x86_64/` et doivent
avoir **Editor** et **Standalone Win64** actives dans leur `.meta`. Le projet
autonome a aussi besoin de `System.Runtime.CompilerServices.Unsafe.dll`
(4.5.x) : sans lui, `Google.Protobuf` echoue avec
`Unable to resolve reference 'System.Runtime.CompilerServices.Unsafe'`.

Le plugin natif retail d'origine est archive dans
`unity\ripped_2026_2_0_0\_archive\grpc_csharp_ext.retail.dll` ; ne pas le
remettre dans `Assets/Plugins` a la place du plugin officiel.

## Test dans l'editeur

Le projet `ripped_2026_2_0_0\ExportedProject` charge la scene `RGameInit` et
le prefab `Assets/MainMenu.prefab`, puis ajoute un ou deux composants
`LanTestClient`. Le client dessine son propre fond sombre : le menu de secours
reste charge, mais il est masque pour garder le panneau lisible.

Exemple PowerShell (deux clients, partie 1v1) :

```powershell
$p = 'E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject'
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Unity.exe'
$env:PLAYPROBE_SCENE = 'Assets/RGame/Scenes/System/RGameInit.unity'
$env:PLAYPROBE_UI = 'Assets/MainMenu.prefab'
$env:PLAYPROBE_SCREENSHOT = 'E:\BattleAces_lan_editor.png'
$env:PLAYPROBE_DURATION = '40'
$env:PLAYPROBE_SHOT_AT = '22'
$env:PLAYPROBE_BUILTIN = '1'
$env:PLAYPROBE_LAN = '1'
$env:PLAYPROBE_LAN_AUTOCONNECT = '1'
$env:PLAYPROBE_LAN_SEQUENCE = '1'
$env:PLAYPROBE_LAN_START = '1'
$env:PLAYPROBE_LAN_SECOND = '1'
$env:PLAYPROBE_NAME = 'EditorOne'
$env:PLAYPROBE_STEAM = '1111'
$env:PLAYPROBE_NAME2 = 'EditorTwo'
$env:PLAYPROBE_STEAM2 = '2222'
$env:PLAYPROBE_MODE = '1v1'
$env:PLAYPROBE_DECK = '74,75'
$env:PLAYPROBE_DECK2 = '76,77'
& $unity -disable-assembly-updater -projectPath $p `
  -executeMethod PlayProbe.Run -logFile 'E:\BattleAces_lan_editor.log'
```

`PLAYPROBE_LAN_SECOND=1` cree le second client avec un delai de 2 s. Le
premier client cree le salon, les deux se declarent prets, puis le premier
lance la partie. Le log applicatif est ecrit par defaut dans
`E:\BattleAces_lan_client.log` (surchargeable avec `-lanLog`).

## Build autonome (Windows, Mono)

Le projet propre `E:\Battle Aces (Beta)\unity\LanTestClient_2022` ne contient
que le client LAN, les DLL gRPC/protobuf et la scene `LanTest`. Il evite le
blocage du build du projet principal :

```
ArgumentException: The Assembly UnityEditor.CoreModule is referenced by
UnityEngine.UI ('Assets/Plugins/UnityEngine.UI.dll'). But the dll is not
allowed to be included or could not be found.
```

Le meme probleme existe pour `Unity.TextMeshPro.dll`. Ces assemblies sont des
versions editeur ; le projet principal reste donc utilise pour les sondes
editeur, pas pour construire un player.

Commande de build :

```powershell
$p = 'E:\Battle Aces (Beta)\unity\LanTestClient_2022'
$unity = 'C:\Program Files\Unity\Hub\Editor\2022.3.40f1\Editor\Unity.exe'
& $unity -batchmode -nographics -quit -disable-assembly-updater `
  -projectPath $p -executeMethod LanTestBuild.Build `
  -logFile 'E:\BattleAces_lantest_clean_build.log'
```

Sortie : `E:\Battle Aces (Beta)\unity\LanTestBuild\BattleAcesLanTest.exe`
(build Mono Windows x64, environ 94 Mo). `LanTestBuild.Build` cree aussi la
scene `Assets/LanTest/LanTest.unity` et n'embarque que celle-ci.

## Deux instances autonomes

Lancer deux exemplaires avec des identites differentes. Le premier cree et
lance la partie ; le second rejoint avec 2 s de retard.

```powershell
$exe = 'E:\Battle Aces (Beta)\unity\LanTestBuild\BattleAcesLanTest.exe'
& $exe -lanName BuildOne -lanSteam 3333 -lanAuto -lanSequence -lanStart `
  -lanPort 10148 -lanLog 'E:\BattleAces_lan_build1.log'
& $exe -lanName BuildTwo -lanSteam 4444 -lanAuto -lanSequence `
  -lanDelay 2 -lanPort 10148 -lanLog 'E:\BattleAces_lan_build2.log'
```

Options reconnues : `-lanHost`, `-lanPort`, `-lanName`, `-lanSteam`,
`-lanDeck`, `-lanLog`, `-lanDelay`, `-lanAuto`, `-lanSequence`, `-lanStart`,
`-lan2v2`, `-lanNoPanel`, `-lanBackground`.

Le client active `Application.runInBackground` pour que plusieurs instances
continuent a tourner sans focus. En mode `-lanSequence -lanStart`, l'hote
attend que le salon soit complet et pret (`GameReadyToStart`) : 2 joueurs en
1v1, 4 en 2v2. Les notifications de salon tardives apres `GameStart` sont
ignorees.

Pour un 2v2, ajouter `-lan2v2` aux quatre instances et `-lanStart` a une
seule (celle qui doit lancer) ; les autres attendent dans le salon.

## Validation du 23/10/2026

- Editeur : `EditorOne/1111` + `EditorTwo/2222`, salon 1v1 a 2 membres,
  `GameReadyToStart`, puis `GameStarting` et
  `GAME CREATED lan-game-1 127.0.0.1:10148 mode=Mode1V1`.
- Deux instances du build autonome : meme sequence avec
  `BuildOne/3333` + `BuildTwo/4444`; le plugin natif gRPC se charge dans le
  player, aucune `DllNotFoundException`.
- Quatre instances du build autonome en 2v2 : `ArenaOne/6001` a
  `ArenaFour/6004`, salon `Mode2V2` complet (slots 0 a 3), pret, depart et
  `GAME CREATED ... mode=Mode2V2`; les quatre fenetres tournent en arriere-plan.
- Le client traite aussi `LobbyClosedNotification` (`GameStart`, `Disbanded`,
  `Kicked`) et propose **Leave lobby**.
- Captures locales (non versionnees, conformement a la consigne) :
  `E:\BattleAces_lan_editor_final3.png`,
  `E:\BattleAces_lan_build_final_pair2.png`,
  `E:\BattleAces_lan_2v2_four_grid_final.png`.

## Correctifs identite et slots (26/10/2026)

Trois defauts decouverts en reproduisant le parcours UI
promotion -> expulsion -> reinvitation :

- **Aliasage protobuf** : `Lobby.claims[peer]`, `FrontSession.claimed` et
  `LobbyState.host_handle` partageaient le meme objet. Le `CopyFrom` de
  `promote_host` reecrivait donc la claim de l'ancien hote et les notifications
  partaient vers le mauvais client (`front_receiver`). `copy_handle()` fait
  desormais une copie independante a chaque stockage.
- **Slot en double** : `Lobby.add` utilisait `len(peers)`. Apres une
  reinvitation, l'hote restant pouvait occuper le slot 1 et le nouveau venu
  prenait lui aussi le slot 1 ; le GameData servait alors
  `'QAHost' sans slot valide -> armee 0 par defaut`. `Lobby.add` choisit
  maintenant le premier slot libre.
- **is_host lie au slot 0** : `lobby_member` marquait le slot 0 comme hote,
  ce qui affichait deux hotes quand l'invite revenait en slot 0. Le drapeau
  est desormais aligne sur `host_handle` (`refresh_host_flags`), et
  `new_lobby_state` marque explicitement le createur.

Couverture de regression dans `serveur/frontemu/smoke_lobby_actions.py` :
apres promotion, l'ancien hote reprend le slot libre 0, l'hote reste en slot 1,
un seul `is_host`, les `front_receiver` de promotion/kick/invitation sont
verifies, et le GameData associe l'armee 0 au slot 0 et l'armee 1 au slot 1.

## Validation du 26/10/2026 (UI)

- Deux instances autonomes `QAHost/5001` (gauche) et `QAGuest/5002` (droite)
  connectees au FrontEmu 10148 : promotion de QAGuest, expulsion de QAHost,
  invitation de 5001 puis acceptation. Le salon affiche **QAGuest 5002 hote
  (slot 1)** et **QAHost 5001 invite (slot 0)**, sans doublon de slot ni
  second hote.
- Apres `Ready` puis `Start game` : `GAME CREATED lan-game-1
  127.0.0.1:10148 mode=Mode1V1` chez les deux clients ; le GameData contient
  `armee 0 (slot 0) -> QAHost (5001)` et `armee 1 (slot 1) -> QAGuest (5002)`,
  avec deux decks de 2 unites.
- **Launch replay** depuis l'onglet Replay : le lanceur reutilise le FrontEmu
  deja en ecoute, copie le dernier `.rep` dans `SmokeTestReplay`, applique le
  patch Frida (`entree smoke test replay`, `vitesse 1x`) et lance le client
  retail. Le replay se charge (`Load replay`, `Done Init map`), l'horloge
  avance en 1x (9:42 affiche) et les unites s'animent. Pendant toute la
  lecture, FrontEmu et les deux clients LAN restent connectes. Le bouton
  **Stop retail (+FrontEmu)** ferme le jeu et laisse FrontEmu actif
  (`frontStarted=false`).
- Les suites FrontEmu passent apres ces correctifs : `smoke_lobby_actions.py`,
  `smoke_lan.py`, `smoke_lobby_capacity.py`, `selftest.py` (31 branches),
  `test_patches.py`.
- `unity\ripped_2026_2_0_0\ExportedProject` compile la version a jour de
  `LanTestClient.cs` en batchmode 2022.3.40f1 (aucune erreur CS, code 0).

## Limites connues

- Le vrai demarrage du jeu reste bloque par `RGameInit`/`RGameSingleton` et
  par l'IL invalide ; le client LAN est un outil de test reseau, pas le jeu
  complet.
- Le menu de secours importe depuis `MainMenu.prefab` contient des elements
  superposes et des blocs TMP noirs ; le build autonome ne l'utilise pas.
- Le projet principal ne peut pas etre exporte en player tant que les
  assemblies UGUI/TMP editeur sont presentes.
- Aucun PNG n'est ajoute au depot.
