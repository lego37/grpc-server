# Suivi QA / developpement — Battle Aces (Beta)

Journal de progression tenu a jour pour que l'avancement soit visible sur
GitHub sans dependre de la session OpenCode. Le detail des tests reste dans
`README_QA_FR.md` ; ce fichier ne contient que l'etat courant et les prochaines
etapes.

Branche de travail : `dev` (merge sur `main` au retour).
Derniere mise a jour : 26/10/2026 (identite de salon, slots de reinvitation,
replay depuis l'UI).

## Etat

### Termine — identite de salon, slots et reinvitation (26/10)

- **Aliasage protobuf corrige** : `Lobby.claims[peer]`, `FrontSession.claimed`
  et `LobbyState.host_handle` partageaient le meme objet. Le `CopyFrom` de
  `promote_host` reecrivait la claim de l'ancien hote : les notifications
  suivantes partaient avec le mauvais `front_receiver` et l'acceptation d'une
  invitation ajoutait le nouvel arrivant avec l'identite du chef.
  `copy_handle()` copie desormais chaque handle stocke.
- **Slots uniques** : `Lobby.add` utilisait `len(peers)`. Apres une
  reinvitation, l'hote restant pouvait etre en slot 1 et le revenant prenait
  aussi le slot 1 ; le GameData loggait
  `'QAHost' sans slot valide -> armee 0 par defaut`. `Lobby.add` choisit le
  premier slot libre.
- **Un seul hote** : `lobby_member` deduisait `is_host` du slot 0. Avec le
  premier slot libre, l'invite revenait en slot 0 et s'affichait comme hote.
  Le drapeau suit maintenant `host_handle` (`refresh_host_flags`) et
  `new_lobby_state` marque explicitement le createur.
- **Validation UI** (`QAHost/5001` + `QAGuest/5002`, FrontEmu 10148) :
  promotion de QAGuest, expulsion de QAHost, invitation puis acceptation ->
  **QAGuest 5002 hote (slot 1)** et **QAHost 5001 invite (slot 0)**, slots
  uniques et un seul hote. `Ready` + `Start game` ->
  `GAME CREATED lan-game-1 127.0.0.1:10148 mode=Mode1V1` chez les deux
  clients ; GameData : `armee 0 (slot 0) -> QAHost (5001)`,
  `armee 1 (slot 1) -> QAGuest (5002)`, deux decks de 2 unites.
- **Replay depuis l'onglet Replay** : le lanceur reutilise le FrontEmu en
  ecoute, copie le dernier `.rep` dans `SmokeTestReplay`, applique le patch
  Frida (`entree smoke test replay`, `vitesse 1x`) et lance le client retail.
  Lecture confirmee (chrono 09:42, unites animees) ; FrontEmu et les deux
  clients LAN restent connectes. `Stop retail` ferme le jeu et laisse
  FrontEmu actif.
- **Suites** : `smoke_lobby_actions.py` (dont le nouveau scenario 5b),
  `smoke_lan.py`, `smoke_lobby_capacity.py`, `selftest.py` (31 branches) et
  `test_patches.py` passent.
- `unity\ripped_2026_2_0_0\ExportedProject` compile `LanTestClient.cs` en
  batchmode 2022.3.40f1 (aucune erreur CS, code 0).

### Termine — lanceur unifie, vrai Steam, 1v1 solo et replay (26/10)

- **Cause de l'identite Steam factice trouvee** : SmartSteamEmu laissait dans
  `HKCU\Software\Valve\Steam\ActiveProcess` des chemins vers
  `SmartSteamEmu.dll` / `SmartSteamEmu64.dll`. Meme la vraie
  `steam_api64_o.dll` de Valve renvoyait alors `76561200028960933` /
  `lego37`, sans ticket. Remise des DLL Valve : `76561198090297144` /
  `ilego37`, ticket FrontEmu de **234 octets**. Detail et correctif :
  [`serveur/analysis/STEAM_REGISTRE_SMARTSTEAMEMU_FR.md`](serveur/analysis/STEAM_REGISTRE_SMARTSTEAMEMU_FR.md).
- **Lanceur unique** `serveur/frontemu/lancer_battle_aces.bat` (+ `.ps1`) :
  verification/reparation du registre (sauvegarde dans
  `%TEMP%\steam_activeprocess_backup_*.txt`), verification du relais, demarrage
  de FrontEmu sur 10148 si besoin, lancement direct de `Battle Aces.exe` avec
  `-frontoverride` (jamais SmartSteamLoader), et `-Stop` pour fermer
  proprement. Teste a froid : serveur demarre (PID suivi), client connecte,
  arret des deux.
- **Matchmaking 1v1 solo valide** : clic 1v1 -> `matchmaking_game_found` ->
  `join_game` -> carte `RGame1v1` / Platform 17 contre un bot FrontEmu
  (`Robot d'entrainement`, profil 6). Partie jouee et quittee proprement ;
  replay genere :
  `ilego37-vs-Robot d'entrainement-build-37822_2026.10.26-15.06.36.rep`.
- **Replay revalide et corrige** par `lancer_replay.bat` : `Starting replay
  smoke test`, `Load replay`, `Completed replay`, fermeture automatique du
  client. Le lecteur demarrait en ×16 (comportement du smoke test du jeu :
  `ProfilingOutput ? 1.0f : 16.0f`). `replay_patch.mjs` neutralise desormais
  ce saut (`0x183DF92A7`, `74 05` -> `90 90`) : la barre affiche **1x** et
  l'horloge avance en temps reel (100 s de jeu pour 101 s reelles), puis le
  replay de ~3 min 20 se termine normalement. Detail :
  [`serveur/analysis/REPLAY_VITESSE_FR.md`](serveur/analysis/REPLAY_VITESSE_FR.md).
- **Nettoyage relais** : `friends.txt` porte le vrai self
  `76561198090297144` et ne contient plus Bob/Carol ; ces comptes de test sont
  conserves dans `relay\state\friends.relais-exemple.txt` pour les essais
  deux-clients. Le relais reste une solution temporaire.

### Termine — validation LAN et outillage IL (26/10)

- Suites FrontEmu revalidees : `test_patches.py`, `smoke_lan.py`,
  `smoke_lobby_actions.py` et `smoke_lobby_capacity.py` passent (exit 0).
- Client LAN autonome revalide en 1v1 reel : `QA_Host/3111` +
  `QA_Guest/3112` -> `GameReadyToStart` -> `GAME CREATED lan-game-1
  127.0.0.1:10148 mode=Mode1V1` chez les deux clients.
- Projet principal : UGUI/TMP remplaces par les packages officiels
  (`com.unity.ugui` 1.0.0, `com.unity.textmeshpro` 3.0.6) ; build player
  `MainProjectBuild2` genere (7,1 Go, ~1 min 10 s). Les fichiers de donnees
  sont valides et les DLL natives/configs sont copiees depuis build1.
- Outil `serveur/analysis/asm_tool` etendu : `set-local`, `stub`,
  `retarget-ctor`, `fix-singleton`, `nop-range`, `fix-await-resets`,
  `fix-await-blocks`, en plus de `inventory`, `dump`, `refs`, `fix-access`,
  `fix-fields`, `fix-null`, `fix-current`.
- Reparations IL du demarrage retail : `System.UInt32Enum` -> `System.UInt32`,
  singletons de config, constructeurs des loaders TOML, exposition de champs
  et methodes cibles, `RGameConfig.Init` passe, `VariableRegister.LoadInternal`
  et `RGameLocalUserConfigTomlLoader.RegisterReaderWriter` stubs.
- `RGameInit/<Start>d__20.MoveNext` progresse (locals d'await, blocs
  `GetResult`, resets d'awaiter) mais reste bloque par des artefacts de
  decompilation native (`this + offset` utilises comme champs).
- Note Steam : [`serveur/analysis/STEAM_MATCHMAKING_FR.md`](serveur/analysis/STEAM_MATCHMAKING_FR.md)
  (App ID 480, ticket vide, backend et validation manquants).

### Termine — Steam reel, amis et option FTUE (26/10)

- Proxy relais : `BA_RELAY_STEAM_APPID` (defaut 480) force l'App ID uniquement
  pendant `SteamAPI_Init`/`InitSafe`; le code manage garde 2820350 pour le
  filtre « joue a Battle Aces ». DLL reconstruite et installee.
- Lancement direct de `Battle Aces.exe` (sans SmartSteamLoader) :
  `Steam Initialized!`, `ilego37` / `76561198090297144`, pays FR, **ticket
  Valve reel de 234 octets** dans `front_emu.log`, login et profil servis.
- Panneau AMIS : `2 in game / 4 online`; Bob/Carol (relais) + vrais amis Steam
  (Ovan, sherpounette en ligne, ~20 hors ligne). Le badge FRIENDS vaut 2.
- Retour SmartSteamLoader : identite SSE `76561200028960933`, ticket 0,
  login OK; le proxy continue de fusionner les amis du relais. Chemin LAN/SSE
  non regressionne.
- FrontEmu : la reecriture de la vague FTUE redevient une option explicite
  `--ftue-wave-fix` (defaut desactive, comportement retail intact), avec
  `test_ftue_vague_dans_le_cercle` restaure et la doc mise a jour.
- Detail : [`serveur/analysis/STEAM_TEST_REEL_20261026_FR.md`](serveur/analysis/STEAM_TEST_REEL_20261026_FR.md).

### En cours / blocages connus (26/10)

- Demarrage retail complet : `RGameInit.MoveNext` contient encore des
  sequences pointeur/offset non reconstruites ; Doozy UI a aussi de l'IL
  invalide (`ConverterRegistry.AddConverter`, `UIView.Awake`,
  `UIContainer.OnDisable`, `FlowController.Awake`, etc.). Le client IMGUI
  `LanTestClient` reste la voie supportee.
- Les DLL patchees de test sont dans `MainProjectBuild2_Managed` ; la
  sauvegarde propre est `MainProjectBuild2_Managed_backup`.
- Ne pas relancer un `fix-fields` large : il corrompt
  `globalgamemanagers.assets`.
- Unity 6 : la migration reste a faire ; `2022.3.76f1` est toujours bloque par
  la licence (code 198). HDRP n'est pas resolu, le pipeline built-in reste la
  solution de repli.

### Termine — client LAN graphique Unity et build autonome (23/10)

- Pile gRPC remplacee par les assemblies **officielles** : `Grpc.Core.dll`
  2.46.6 (484 632 octets), `Grpc.Core.Api.dll` 2.46.6 (59 672 octets),
  `Google.Protobuf.dll` 3.15.8 (390 248 octets). Les plugins natifs
  `grpc_csharp_ext.dll` / `grpc_csharp_ext.x64.dll` (12 684 056 octets)
  sont actifs Editor + Win64 ; le plugin retail est archive dans
  `unity\ripped_2026_2_0_0\_archive\grpc_csharp_ext.retail.dll`.
- Les accesseurs de `RGame.Generated` levent `InvalidProgramException` :
  messages generes a part dans `serveur/lantest_cs` (namespaces
  `LanTest.*`), construits en `LanTestMessages.dll` (2 302 464 octets) et
  installes dans les deux projets Unity. Procédure :
  `serveur/lantest_cs/README_FR.md`.
- Client `LanTestClient` (IMGUI) : connexion/login, salon 1v1/2v2,
  create/join, ready, start, **leave lobby**, disconnect, statut/profil/
  endpoint/journal, F2. Fichier de reference versionne :
  `serveur/lantest_unity/LanTestClient.cs`.
- Test editeur valide avec `PlayProbe` (`PLAYPROBE_LAN[_SECOND/_SEQUENCE/
  _START]`) : `EditorOne/1111` + `EditorTwo/2222` -> salon 2 membres ->
  `GameReadyToStart` -> `GameStarting` ->
  `GAME CREATED lan-game-1 127.0.0.1:10148 mode=Mode1V1`.
- Build autonome valide depuis le projet propre
  `E:\Battle Aces (Beta)\unity\LanTestClient_2022` (Mono, pas IL2CPP) :
  `E:\Battle Aces (Beta)\unity\LanTestBuild\BattleAcesLanTest.exe`
  (~94 Mo). Deux instances `BuildOne/3333` + `BuildTwo/4444` terminent la
  meme sequence ; le plugin natif gRPC se charge dans le player.
- 2v2 graphique a **4 instances autonomes** valide : `ArenaOne/6001` a
  `ArenaFour/6004`, salon `Mode2V2` complet (slots 0 a 3), pret, depart et
  `GAME CREATED ... mode=Mode2V2`. `Application.runInBackground` permet aux
  quatre fenetres de tourner sans focus ; l'auto-sequence attend
  `GameReadyToStart` (2 joueurs en 1v1, 4 en 2v2) et ignore les
  notifications de lobby tardives apres `GameStart`.
- Le build direct du projet principal reste bloque par les assemblies
  editeur UGUI/TMP (`UnityEngine.UI.dll` et `Unity.TextMeshPro.dll`
  referencent `UnityEditor.CoreModule`). Le projet propre est la voie
  supportee pour le player ; le projet principal reste utilise pour les
  sondes editeur.
- QA Unity apres changements : **8 scenes**, **0 script manquant**,
  **1 635 prefabs**, tables **68 / 63 / 52 / 34**. La scene `LanTest`
  creee par erreur dans le projet principal a ete archivee dans
  `unity\ripped_2026_2_0_0\_archive\mainproject_lantest` pour revenir a
  8 scenes.
- Captures locales (non versionnees) :
  `E:\BattleAces_lan_editor_final3.png`,
  `E:\BattleAces_lan_build_final_pair2.png`,
  `E:\BattleAces_lan_2v2_four_grid_final.png`.
- Documentation detaillee : `README_QA_FR.md` section **5bis**,
  `serveur/lantest_unity/README_FR.md`,
  `serveur/lantest_cs/README_FR.md`.
- Limites : `RGameInit`/`RGameSingleton` toujours invalides ; le menu de
  secours importe reste bruite (elements superposes/TMP noirs) et n'est pas
  utilise dans le build autonome ; pas de PNG dans git.

### Termine — echange de slots 2v2 (GameData)

- Cause : `prepare_lobby_game_data` affectait les joueurs aux armees dans
  l'ordre d'arrivee (`lb.peers`) au lieu de `role_slot`, alors que l'armee `i`
  porte l'alliance `i % 2` et le point de depart de la carte.
- Correctif : affectation par `role_slot`, repli sur le premier slot libre si
  le slot est absent ou en double, journalisation
  `armee i (slot s) : army_id=... alliance_id=...`.
- Validation automatique : `test_patches.py`, `smoke_lan.py`,
  `smoke_lobby_actions.py` (etape 2c, 1v1) et
  `smoke_lobby_capacity.py` (etape 5b, 2v2) passent.
- Validation en UI (21/10 23:07 -> 23:12) : serveur 10148 redemarre avec le
  code corrige, salon 2v2 4/4, drag de `lego37` du slot 0 vers le slot 1,
  puis clic sur LANCER UNE PARTIE.
  - le salon affiche Equipe 1 = Invite1 + Invite2, Equipe 2 = lego37 +
    Invite3 ;
  - le GameData servi (`gamedata_dumps/02_20261021-231238_mode2.json`)
    contient exactement : armee 0 / alliance 0 = Invite1, armee 1 /
    alliance 1 = lego37, armee 2 / alliance 0 = Invite2, armee 3 /
    alliance 1 = Invite3, avec `alliances = [[0, 2], [1, 3]]` ;
  - en jeu, `Invite1 (2)` et `Invite2 (3)` sont affiches en ennemis (rouge),
    ce qui n'etait pas le cas avec l'ancien ordre d'arrivee (l'ennemi aurait
    ete `Invite1` + `Invite3`) ;
  - captures locales : `serveur/analysis/lobby_2v2_swap_before_start.png`,
    `ingame_2v2_swap_01.png`, `ingame_2v2_swap_tab.png` (non versionnees,
    comme toutes les captures).
- Note UI : le premier clic sur LANCER UNE PARTIE n'a pas ete pris ; il faut
  ramener la fenetre au premier plan et deplacer le curseur avant de cliquer.
  Parquer la souris hors des cartes avant une capture (les infobulles masquent
  les en-tetes de joueurs).

### Termine — audit de la pile de demarrage (22/10)

- Chronologie relevee sur deux demarrages reels (a froid 18:30:49 et
  reconnexion 22:57:13) : aucun message client avant `steam_login_request`,
  puis `login_response` + `version_response` + `debug_info_update` dans le
  meme lot, `get_game_versions` et son acquittement dans la seconde, decks et
  cosmetiques a +6 s. Detail et couverture complete du proto dans
  `serveur/analysis/AUDIT_DEMARRAGE_FR.md`.
- `check_client_version` et `get_filtered_environments` ne sont jamais
  envoyes par ce build (code mort / config locale) ; le `version_response`
  pousse par le serveur est bien celui qui debloque le didacticiel.
- Correctif : `debug_info_update.connected_client_count` etait fige a 1 ;
  il reflete maintenant `len(FRONTS)` (2 pour `smoke_lan.py`, log
  `debug_info_update : 2 client(s) connecte(s)`). `test_patches.py` et
  `smoke_lan.py` passent.
- Ticket Steam vide = normal (`bypass_steam_auth = true`, App ID 480 via
  SmartSteamEmu) ; a retester avec un ticket reel.

### Termine — QA des menus (partiel, 22/10)

- Ecrans ouverts dans l'UI reelle et captures : INFOS RANGS, CONTRATS,
  SAISON 0 (Sentier de la guerre), DECK D'UNITES (sauvegarde emplacement
  occupe et vide), OBJETS COSMETIQUES (banniere equipee), OPTIONS (les 5
  onglets), dialogue QUITTER/ANNULER.
- Serveur : `save_deck_request` -> `save_deck[0]`/`save_deck[1]` ->
  `save_deck_response { save_ok: true }` ; equiper une banniere ->
  `save_cosmetic_loadout_request { banner { id: 113 } }` + telemetrie.
- Constats : CONTRATS vide (aucun proto contrat), Top quotidien / Top
  saisonnier / AMIS sans effet ni requete, onglet TAG inerte, libelles du
  battle pass qui se superposent en fin de piste (artefact d'affichage).
  Detail dans `README_QA_FR.md` (section 22/10/2026 — QA des menus).
- Le client a ete ferme proprement a 13:27 (fin de session, pas un crash).

### Termine — changement de salon sans leave_lobby (22/10)

- Bug reproduit avec `serveur/analysis/qa_lobby_edges.py` : un membre d'un
  salon 1v1 qui cree un 2v2 sans quitter restait inscrit dans les deux ;
  l'hote du 1v1 pouvait lancer et le serveur envoyait `create_game_response`
  a ce joueur, alors qu'il venait de creer son propre salon.
- Correctif : `detach_from_previous_lobby()` appele au debut de
  `create_lobby_request` ; promotion de l'hote suivant, diffusion de l'etat,
  dissolution si le salon precedent devient vide.
- Validation : nouveau scenario 7 de `smoke_lobby_actions.py` (7/7 OK),
  `smoke_lan.py`, `smoke_lobby_capacity.py` et `test_patches.py` OK.
- FrontEmu 10148 redemarre le 22/10 a 22:10 (PID 24796) avec le correctif ;
  le client etant ferme, aucun test UI n'a ete interrompu.

### En cours — AssetRipper 2.0, correctif DLL et import Unity (23/10)

- Nouvel outil : AssetRipper 2.0.0 Premium (build 2026-08-24, commit
  `962aef74f02f24eb17ffc2874155bded22bb8a63`), pilote en headless par l'API
  HTTP locale (port 10150) :
  - binaire : `E:\Battle Aces (Beta)\Other Tools\AssetRipper_win_x64\AssetRipper.GUI.Premium.exe` ;
  - sortie Level3 : `unity\ripped_2026_2_0_0` (55 678 fichiers, 20,82 Go,
    14 080 `.asset`, 1 635 `.prefab`, 8 `.unity`, 11 424 YAML avec
    `MonoBehaviour`) ;
  - sortie Level2 : `unity\ripped_2026_2_0_0_level2` (55 537 fichiers,
    20,78 Go, memes assets/prefabs/scenes, DLL en stubs) ;
  - reglages : `ScriptContentLevel=Level2`, `ScriptExportMode=Hybrid`,
    export des assets illisibles active, separation des meshes statiques.
- Cause racine du crash de l'ancien export : Unity/Mono ne peut pas construire
  la vtable des classes concretes derivees d'une base generique
  (`Uncapped.AlertEventRequirementElement : IntegerElement<,>`). Reproduit
  isolement dans `unity\test_rgame_2022` :
  `TypeLoadException: VTable setup of type Uncapped.AlertEventRequirementElement failed`.
  L'erreur `The class ... could not be instantiated` puis le SIGSEGV de
  l'import precedent venaient de la deserialisation de `_elements`.
- Correctif Cecil (`unity\ctor_patch\Program.cs`, rebuild Release) :
  - rattache les classes concretes "plain" a base generique directement a
    `System.Object` et copie les champs serialises de la base (`_id`, `_edit`,
    337 champs au total) ;
  - supprime les contraintes generiques devenues invalides (les tables
    `IntTable<,>` restent generiques) ;
  - reconstruit les `.ctor()` manquants, vides, en `ret`, ou qui levent
    `Cpp2IlInjected.AnalysisFailedException`, en appelant le constructeur de
    base ; idem pour les `.cctor` ;
  - resultat sur le Level2 : `RGame.dll` 144 types reparentes, 150 ctors
    remplaces, 429 ajoutes ; `RGame.Generated.dll` 11 types, 44 ctors ;
    `RGame.Collections.dll` 4 types, 7 ctors. References finales `mscorlib`
    (aucun `System.Private.CoreLib`).
- DLL patchees dans le projet Level2 (originales sauvegardees dans
  `AuxiliaryFiles\original_plugins_level2`) : `RGame.dll`,
  `RGame.Generated.dll`, `RGame.Collections.dll`.
- Validation Unity 2022.3.40f1 : dans `test_rgame_2022`, creation de
  `AlertEventRequirementTable` + `AlertEventRequirementElement`, ecriture de
  `_elements` (`_id`, `EventName`) et rechargement de l'asset sans erreur.
- Import batch du projet Level2 **termine avec succes** dans l'editeur exact
  `2022.3.40f1` (`-disable-assembly-updater`, PID 38468, log
  `unity\import_level2_2022.log`, code 0, « Exiting batchmode successfully
  now! »). Aucune erreur `TypeLoadException`, `VTable`, `SIGSEGV`,
  `could not be instantiated` ni script manquant.
- Validation automatique `QAValidate` (`Assets/Editor/QAValidate.cs`,
  resultat `unity\qa_validate_level2.txt`) :
  - 8 scenes chargees : `RGameMenuScene` (1 racine, 82 objets, 11
    MonoBehaviours), `RGameInit` (42 objets, 91 MonoBehaviours),
    `RGame1v1` (1 825 objets, 836 MonoBehaviours, 455 renderers),
    `RGame2v2` (2 243 objets, 1 184 MonoBehaviours, 997 renderers),
    `RGameManagers` (30 objets, 88 MonoBehaviours), `RGamePlane`,
    `RGamePlaneLarge`, `RGameTemplate` ;
  - **0 script manquant** dans les 8 scenes et dans les prefabs testes ;
  - tables lues par reflection : `AlertEventRequirementTable` 68 elements
    (`_id=1`, `TechFoundryStarted`), `AIProfileTable` 63 elements,
    `AlertEventTable` 52, `AbilityTable` 34 ;
  - 1 635 prefabs, 1 259 materiaux, 2 570 textures, 740 meshes, 467
    animations.
  - seul avertissement non bloquant : effet natif d'AudioMixer
    « Effect Demo Equalizer » introuvable (plugin audio natif non exporte) ;
    il ne bloque ni l'import ni l'ouverture des scenes.
- A suivre : copie du projet valide vers Unity `6000.6.7f1` (sans Library),
  ouverture/migration, validation des memes scenes/tables, puis evaluation du
  plugin MCP Unity. Ne pas convertir les prefabs importables tels quels.

### Termine — chaine d'outils Unity (21/10)

- Projet de reference vide cree avec la version exacte du build 37822 :
  `E:\Battle Aces (Beta)\unity\BattleAces_2022_3_40f1` (log
  `create_2022_3_40f1.log`, code 0).
- Migration vers 2022.3.76f1 **impossible sans licence Industry/Enterprise** :
  Unity refuse ce build Extended LTS (log `migrate_2022_3_76f1.log`, code
  198). Ne pas contourner la licence.
- Copie de travail Unity 6.6 (6000.6.7f1) creee depuis la 2022.3.40f1 :
  `E:\Battle Aces (Beta)\unity\BattleAces_6000_6_7f1`, ouverture batch OK
  (code 0, aucune erreur CS/shader/prefab).
- Limite : ces projets sont **vides**. Les assets/prefabs du jeu n'existent
  pas sous forme de projet Unity importable (les dossiers `battle aces
  unload` contiennent des scripts decompiles, sprites et videos, pas de
  prefabs). La chaine d'outils est validee, pas la migration des assets du
  jeu ; il manque la source du projet Unity d'origine.

### En cours / a faire

1. Poursuivre les campagnes graphiques avec le client LAN : leave/rejoin,
   reconnexion, changement de mode et capture de l'endpoint de partie. Le
   2v2 a 4 clients est valide ; le build autonome reste la voie de test
   supportee, l'editeur servant aux sondes de scene et `PlayProbe`.
2. Finir la QA des menus : files de matchmaking 1v1/2v2/2v1A (le serveur sert
   une partie contre IA), QUITTER -> bureau, didacticiel, cinematique.
3. App ID : la configuration 480 est en place (steam_appid.txt, config.xml,
   SmartSteamEmu.ini/launcher.ini, bypass_steam_auth) ; procedure de bascule
   documentee dans `serveur/frontemu/README_FR.md`. En attente du nouvel ID
   Steam pour tester le vrai ticket. Une partie Steam officielle demande aussi
   le backend et la validation du ticket : voir
   `serveur/analysis/STEAM_MATCHMAKING_FR.md`.
4. Migration Unity : projet Level2 AssetRipper 2.0 valide dans
   `unity\ripped_2026_2_0_0_level2\ExportedProject` (2022.3.40f1, 8 scenes,
   0 script manquant) ; copier vers Unity 6000.6.7f1 et revalider. 2022.3.76f1
   reste verrouille par la licence Industry/Enterprise. L'export Level3
   `unity\ripped_2026_2_0_0` est conserve pour les assets et l'etude du code,
   mais ses DLL ne sont pas importables telles quelles (Cecil ne peut pas
   reecrire certaines signatures de tableaux).
5. Ne rien supprimer des outils existants : les documenter et les archiver
   s'ils ne servent plus.
6. Demarrage Mono (`MainProjectBuild2`) : **voie gelee** depuis le 26/10.
   Mesure avec le runtime exact du jeu (`serveur/analysis/ilcheck`) :
   `RGame.dll` >= 823 methodes fautives dans les 70 premiers types (sur 2 767,
   le JIT Mono plante ensuite), `DoozyRuntime.dll` 3 234 methodes fautives.
   La reparation de `RGameInit/<Start>d__20.MoveNext` ne debloque pas le menu
   (Doozy porte l'UI). Detail et recommandation :
   [`serveur/analysis/IL_MONO_LIMITES_FR.md`](serveur/analysis/IL_MONO_LIMITES_FR.md).
   Garder le client retail/`LanTestBuild` comme voie supportee ; ne pas
   confondre les deux.

## Comment reprendre

- Serveur : `serveur/frontemu/front_emu.py` (port 10148 en usage quotidien),
  journal `serveur/frontemu/front_emu.log`.
- Invites pour un salon ouvert dans l'UI :
  `python serveur\frontemu\smoke_custom_guest.py --port 10148 --count 3 --mode 2 --hold 900`.
- Pilotage UI : `serveur/analysis/autotest.py` (`shot`, `click`, `drag`,
  `move`, `key`, `focus`), coordonnees image x2 pour l'ecran 3840x2160.
