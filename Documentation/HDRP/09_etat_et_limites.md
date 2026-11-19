# 09 — État, preuves et limites

**Rôle** : journal vivant de ce qui est prouvé, inféré, reconstruit ou ouvert.
Cette fiche ne raconte pas l'architecture : elle dit **ce qu'on peut affirmer**
et les **limites de méthode**.

Dernière mise à jour : **30/10/2026**.

---

## 1. État des fiches

| Fiche | État | Preuves principales |
|---|---|---|
| [README.md](README.md) | Complet | index, niveaux de preuve |
| [01_pile_et_boot.md](01_pile_et_boot.md) | Complet | `RGameInit`, FSM, `GameAssembly.dll` |
| [02_simulation_native.md](02_simulation_native.md) | Complet | exports PE, `CreateGame`, protobuf |
| [03_scenes_et_cartes.md](03_scenes_et_cartes.md) | Complet | scènes YAML, `MapMeta`, `MapBaseFund` |
| [04_unites_et_donnees.md](04_unites_et_donnees.md) | Complet | 64 `UnitDefinition`, `EntityConfig` |
| [05_menus_et_ui.md](05_menus_et_ui.md) | Complet | `MenuController`, `ScreenCatalog`, `UIInGameContent` |
| [06_hdrp_et_rendu.md](06_hdrp_et_rendu.md) | Complet | `HDRP Medium`, `SetupHdrp`, custom passes |
| [07_outils.md](07_outils.md) | Complet | scripts, REA, commandes |
| [08_echecs_et_pieges.md](08_echecs_et_pieges.md) | Complet | pannes et faux diagnostics |
| `09_etat_et_limites.md` | Vivant | ce fichier |
| [10_replays.md](10_replays.md) | Complet | `Replay`, `.rep`, smoke test, playback |

---

## 2. Ce qui est prouvé

### 2.1 Pile et démarrage

- `RGame.dll` exporté est une assembly managée .NET avec des corps stubs, pas
  un plugin natif.
- `Simulation.dll`, `aiprogram.dll`, `fuzzylogicai.dll` sont des DLL natives
  C++ qui n'importent que `KERNEL32.dll`.
- Chaîne d'entrée en partie par désassemblage :
  `ProcessJoinedGame → Simulation.CreateGame → MapManager.Load (inliné) →
  MapManager.LoadCoroutine → <CreateGame>b__0 → SimCreateWorld →
  SimGetMapFrame* → StartSimThread`.
- `MapManager.Load` n'a pas d'appelant direct : IL2CPP l'inline dans
  `CreateGame`.
- `RGameInit` charge les tables, les prefabs UI et le `GameSceneSO` de
  `PersistentManagers` avant de démarrer la FSM.
- `ExceptionHandler._failedSimDllLoadConfiguration` prouve la gestion
  explicite de l'échec de chargement de la DLL de simulation.
- La FSM `RGameSingleton` a 14 états, offsets `0x2B8` à `0x318`.
- `RGameLoadingGameUIState.OnLoadedGameUI` fait `mov byte ptr [rcx+0x20], 1`.

### 2.2 Simulation native

- 26 exports dans `Simulation.dll`, dont `SimCreateWorld` `0x13770`,
  `SimInit` `0x13EA0`, `SimStep` `0x14180`, `SimProcessMsg` `0x13FD0`,
  `SimGetMapFrame` `0x13BB0`.
- Sept exports de debug partagent l'adresse `0x136F0` : stub commun.
- 14 exports dans `aiprogram.dll`, 7 dans `fuzzylogicai.dll`.
- Signatures managées des délégués `Sim*` et `AI*`.
- `GameServerIntegration.DefaultSimTickRate = 20`.
- Protobuf `GameData` / `GameConfig` / `MapConfig` / `EntityConfig` et
  `StaticGameData.FromProto`.

### 2.3 Scènes et cartes

- Inventaire des scènes retail et de leurs racines.
- `GameSceneType` : `Map=0`, `Menu=1`, `Initialisation=2`,
  `PersistentManagers=3`.
- `_sceneType` sérialisé faux pour `NewMenu` et `PersistentManagers`.
- Champs et offsets de `MapMeta`, `Map`, `MapBaseFund`, `MapMarkerList`,
  `GameSceneSO`, `GameModeConfig`.
- Marqueurs de spawn 1v1 et positions des HQ/expansions.
- `StartingEntities` vide : les unités viennent de `MapMeta.InitialState`.
- `ArmiesSetup` et `_flippedPerspectiveAlliances` de `RGame1v1`.

### 2.4 Unités et données

- 64 `UnitDefinition` avec ids.
- Champs et offsets de `UnitDefinition`.
- `GlobalConfigDefinition` : `Worker=7`, `HQ=3`, `ExpansionBuilt=18`,
  `ExpansionDormant=19`.
- Conversion `UnitDefinition → EntityConfig`.
- `StaticGameData._entityConfigs` est la source de vérité de la simulation.

### 2.5 Menus et HUD

- `MenuController` : bootstrap, caméra orthographique 540, canvas 0/100,
  `ScreenCatalog` 13 entrées, `PrepareScreen`, `CloseDropdowns`.
- `UIInGameContent` : 3 463 GameObjects, 14 blocs racines.
- `RGameManagers` : deux caméras HDRP, scripts UI/input/caméra.
- `RGameMenuScene` : une racine `Hangar Scene`, non chargée par Unity 6.

### 2.6 HDRP

- HDRP 17.6, `HDRP.asset` version 26, affecté à `GraphicsSettings` et aux
  quatre niveaux de qualité.
- `HDRP Medium` retail : SSR, SSAO, SSS, volumétriques, custom passes, pas de
  ray tracing, MSAA 1.
- Custom passes retail : highlight (DrawRenderers + FullScreen), barres de vie
  (4 `ProgressBarCustomPass`), copie couleur, blur.
- Indices de passes codés en dur dans `CameraController` (0–5).
- **729/729** shaders exportés sont des dumps (corps synthétisé) ; le code
  réel est en DXBC dans les bundles.

### 2.7 Replays

- Format `.rep` : `DeflateStream` (DEFLATE brut) → `CodedInputStream` →
  `GamePb.Replay { GameData game_data = 1; repeated InputActions
  input_actions = 2; }` (`Replay.LoadFromStream` `0x183DDD390`,
  `WriteToStream` `0x183DDD5B0`).
- `Replay.AutoSaveReplay` (`0x183DDDC10`) écrit dans
  `persistentDataPath/AutoSaveReplays`, nomme
  `<alliances>-vs-...-build-<build>_yyyy.MM.dd-HH.mm.ss.rep`, purge les plus
  anciens au-delà de 100 fichiers et ne s'exécute qu'une fois par partie.
- `GameServerIntegration.AutoSaveReplay` (`0x183E4FE70`) est appelé par
  `ProcessJoinedGame`, `CleanupGameState` et `HandleApplicationQuit`.
- `Replay.Load` (`0x183DDBF50`) ne crée pas la simulation : il remplit
  `_gameData`, `_playerHandle`, `_replayInputActions` et `LastFrame`.
- `Replay.Play(float)` (`0x183DDCB80`) passe à `PlayReplayState` ;
  `PlayReplayState.Update` (`0x183DDF3C0`) avance de
  `1/RecordedSimTickRate/PlaybackSpeed` par frame et appelle `StepTo`
  (`0x183DDD1C0`) → `Simulation.PresentRecordedFrame`.
- `RecordedSimTickRate = 20` et `PlaybackSpeed = 1` par défaut (`Reset`,
  `0x183DDCAD0`).
- `Replay.FrameCount = _replayInputActions.Count` ; `CurrentFrame =
  Simulation._currentPresentedFrame` (`+0xAC`) ;
  `IsInActiveFrames` exclut `-1` et `LastFrame`.
- `Replay.Seek` borne à `1..FrameCount-1`, passe par `SeekReplayState` ;
  `StepForward`/`StepBackward` font `Pause` + `Seek(CurrentFrame ± 1)`.
- `ReplayFrameAllocator` (32 768 octets par frame) est un cache runtime par
  alliance, pas le format `.rep`.
- Le smoke test lit `StreamingAssets/SmokeTestReplay/*.rep`
  (`RGameReplaySmokeTestState.TransitionIn` `0x183DF4BD0`) ;
  `RunSmokeTestReplayUpdate` logue `Load replay:` / `Completed replay:` et
  quitte avec `Application.Quit(2)`.
- Les variables `ReplayFiles`, `ReplaySmokeTest`, `ReplayStartFrame` et
  `ReplayEndFrame` sont **lues** par la FSM (`RGameInitialState.Update`,
  `RGameReplayFileState`, `RunSmokeTestReplayUpdate`) ; le nom exact des
  arguments est **prouvé** : `global-metadata.dat` contient les littéraux
  `ReplayFiles` (13952), `ReplayStartFrame` (13955), `ReplayEndFrame` (13951),
  `ReplaySmokeTest` (13954), et `ParseAliases` compare sans ignorer la casse.
  Forme : `--ReplayFiles <chemin>`.
- Procédure opérationnelle : `serveur/frontemu/lancer_replay.bat` copie le
  `.rep`, lance le client directement et `replay_patch.mjs` force la branche
  smoke test (`0x183DEC8F6`) et la vitesse 1× (`0x183DF92A7`).
- Aucun `ReplayBrowser`, aucun appelant à `LoadReplayFromFile` et aucun RPC
  de replay dans `front_pb` : `ReplayUI` est un overlay in-game.

---

## 3. Points résolus et limites

| Affirmation | Statut | Preuve / raison |
|---|---|---|
| `[singleton+0x30] → [+0x1B0]` = porte de sortie du chargement | **prouvé** | `Context+0x18 → PlayerGameInstance+0x30 → Simulation+0x10 → IsCatchingUp+0x1B0` (`0x3DEE6B0`) |
| `fuzzylogicai.dll` = noyau de logique floue | **prouvé** | exports (7 ⊆ 14), voir `02` §3.1 |
| Les marqueurs `MapMarker` servent l'IA, la caméra et le FTUE | **limite** | aucun consommateur managé prouvé ; lecture native/scénario |
| Le hangar 3D explique les fonds translucides | **limite** | pas de capture retail comparée |
| Les variantes `RGame1v1_A/B/C/D/Evening/Night` sont des variantes de lighting | **limite** | contenu des scènes non comparé |

> **Résolus depuis** : `SimCreateWorld` reçoit bien le `GameData` (parse +
> `FUN_180033120`) — voir [`12_exports_simulation.md`](12_exports_simulation.md) ;
> `ReadyReplayState.Update` crée la simulation (`CreateGame` à
> `0x183DDF07D`, `recordFrames=1`).

---

## 4. Ce qui est reconstruction

| Élément | Fiche | Statut |
|---|---|---|
| `MenuController` | [05](05_menus_et_ui.md) | code applicatif, pas retail |
| `ScreenCatalog` | [05](05_menus_et_ui.md) | 13 écrans choisis, pas exhaustif |
| `SetupHdrp` | [06](06_hdrp_et_rendu.md) | installation, pas rendu retail |
| `ReplayPlayer` / export JSON | [10](10_replays.md), [`../../unity/REPLAY_FR.md`](../../unity/REPLAY_FR.md) | reconstruction visuelle, pas la simulation retail |
| Recettes carte/unité/écran | [03](03_scenes_et_cartes.md), [04](04_unites_et_donnees.md), [05](05_menus_et_ui.md) | procédures proposées, non testées de bout en bout |

---

### 5 Blocages

| Sujet | État | Prochaine action |
|---|---|---|
| GUID Addressables des prefabs d'unités | **RÉSOLU 64/64** (les `UnitDefinition_*.asset` → `_catalog_guid_addr.tsv` ; les 64 sont résolus (`Hunter` inclus : `1983287f…` → `Hunter_Prefab.prefab`)) | — |
| GUID Addressables VFX / cockpit | **RÉSOLU** (`_Hologram_Noise` = `scanline_distorted.png`, bundle `c072a1a9…` ; cockpit = repli `UIMenuCanvas`) | voir `deck_unite/09` §5.9 et `ui_menus/shaders/03` §3.1 |
| 729 shaders exportés (dumps) | code réel en DXBC dans les bundles | [`../shaders_globaux/06_recettes.md`](../shaders_globaux/06_recettes.md) |
| Custom passes retail (`ProgressBarCustomPass`, `BlurCustomPass`, `SceneCameraCopy`, `FogOfWarOverlayPass`) | types `RGame` absents de HDRP 17.6 | réimplémenter (recettes dans `06`) |
| `aiprogram.dll` hors partie | crash `GetAIInputAction` `+0xE383` | isolation processus / mode IA désactivé |
| Sélecteur retail de replay | aucun `ReplayBrowser` | rester sur le smoke test patché |

> **Résolus** : chargement des DLL (`Battle Aces_Data/Plugins/x86_64/`),
> corps réel des exports (`12`), création de simulation pour un `.rep`
> (`ReadyReplayState.Update` → `CreateGame`). Voir
> [`../LEDGER/04_points_ouverts.md`](../LEDGER/04_points_ouverts.md).

### 5.1 Questions à trancher

1. ~~Quel est le contrat exact de `GameData` pour `SimCreateWorld` ?~~
   **Résolu** : le corps de l'export parse un `GamePb.GameData`
   (`FUN_1802A5180`) puis appelle `FUN_180033120(world, gameData, mapData)`.
   Les `InputActions` **ne passent pas** par `SimCreateWorld` : elles entrent
   par `SimProcessMsg`. Voir [`12_exports_simulation.md`](12_exports_simulation.md).
2. **Quelles unités sont réellement dans le deck par défaut ?**
   `GlobalConfigDefinition._deckConfiguration` donne 8 entrées, mais le deck
   retail peut être serveur.
3. **Comment le serveur choisit-il `PrimaryGameScene` vs `AlternateScenes` ?**
   `GameModeConfig` liste 6 variantes ; le critère (heure, playlist, serveur)
   n'est pas prouvé.
4. **Le FOW retail est-il un post-process, un volume ou les deux ?**
   `HDRenderPipelineGlobalSettings` référence `FogOfWarOverlayPass`, et la
   carte contient `Volumetric Fog of War` + `FogOfWarVolume`. Le partage des
   rôles n'est pas établi.
5. **Les `MapMarker` sont-ils obligatoires en sandbox ?**
   Aucun consommateur prouvé ; à tester avec une carte sans `MapMarkerList`.
6. **Le HUD peut-il fonctionner sans `CountdownTimer` ?**
   Le prefab l'assemble, mais le contrôleur peut le masquer.
7. ~~Comment la simulation est-elle créée pour un replay fichier ?~~
   **Résolu** : `ReadyReplayState.Update` (`0x183DDF040`) appelle
   `Simulation.CreateGame(_gameData, ..., recordFrames: true)` à
   `0x183DDF07D` ; `Replay.LoadFromStream` enchaîne `Load` puis `Play`.

### 5.2 Prochaines vérifications utiles

| # | Vérification | Méthode |
|---:|---|---|
| 1 | `SimCreateWorld` accepte un `GameData` minimal | appel natif instrumenté, log de retour |
| 2 | une carte sans `MapMarker` démarre | scène de test + `Player.log` |
| 3 | une unité ajoutée apparaît | `EntityConfig` + `StaticGameData` + frame |
| 4 | le HUD s'instancie sans `UIInGameContent` complet | prefab réduit |
| 5 | le FOW vient du post-process | désactiver `FogOfWarOverlayPass` |
| 6 | les variantes de scène changent le lighting | comparer `Game Light *` |

---

## 6. Index des preuves

### 6.1 Adresses `GameAssembly.dll` (base `0x180000000`)

| Adresse | Élément |
|---|---|
| `0x183DEDC10` | `RGameJoiningGameState.TransitionIn` |
| `0x183DEDC90` | `RGameJoiningGameState.Update` |
| `0x183DEDE00` | `RGameLoadingGameState.TransitionIn` |
| `0x183DEE0C0` | `RGameLoadingGameState.TransitionOut` |
| `0x183DEE140` | `Simulation_GamePresentationStartedUIFlow` |
| `0x183DEE2D0` | `RGameLoadingGameUIState.TransitionIn` |
| `0x183DEE6B0` | `RGameLoadingGameUIState.Update` |
| `0x183DEE570` | `RGameLoadingGameUIState.TransitionOut` |
| `0x183DEE860` | `RGameInGameState.TransitionIn` |
| `0x183DEEA70` | `RGameInGameState.TransitionOut` |
| `0x183DEEC00` | `RGamePostGameState.TransitionIn` |
| `0x183DEEEC0` | `RGamePostGameState.Update` |
| `0x183DEEF70` | `RGamePostGameState.TransitionOut` |
| `0x180835950` | `OnLoadedGameUI` |
| `0x183E67540` | `Simulation.CreateGame` |
| `0x183E64D00` | `Simulation.DestroySimulationWorld` |
| `0x183E61140` | `Simulation.StopSimThread` |
| `0x183DBCF80` | `MapManager.LoadCoroutine.MoveNext` |
| `0x183DBBFE0` | `MapManager.InitMap.MoveNext` |
| `0x183DB9540` | `Map.Init` |
| `0x183DDBF50` | `Replay.Load` |
| `0x183DDC660` | `Replay.AddReplayInputActions` |
| `0x183DDCAD0` | `Replay.Reset` |
| `0x183DDCB80` | `Replay.Play(float)` |
| `0x183DDCE00` | `Replay.Seek` |
| `0x183DDD1C0` | `Replay.StepTo` |
| `0x183DDD390` | `Replay.LoadFromStream` |
| `0x183DDD5B0` | `Replay.WriteToStream` |
| `0x183DDDC10` | `Replay.AutoSaveReplay` |
| `0x183DDE500` | `Replay.SaveReplayFile` |
| `0x183DDF040` | `Replay+ReadyReplayState.Update` |
| `0x183DDF3C0` | `Replay+PlayReplayState.Update` |
| `0x183E4FE70` | `GameServerIntegration.AutoSaveReplay` |
| `0x183E65950` | `Simulation.PresentRecordedFrame` |
| `0x183DF48B0` | `RGameReplayFileState.TransitionIn` |
| `0x183DF4BD0` | `RGameReplaySmokeTestState.TransitionIn` |
| `0x183DF8D30` | `RunSmokeTestReplayUpdate.MoveNext` |

### 6.2 Exports natifs

| DLL | Export | Adresse |
|---|---|---:|
| `Simulation.dll` | `SimInit` | `0x13EA0` |
| `Simulation.dll` | `SimCreateWorld` | `0x13770` |
| `Simulation.dll` | `SimDestroyWorld` | `0x13890` |
| `Simulation.dll` | `SimStep` | `0x14180` |
| `Simulation.dll` | `SimProcessMsg` | `0x13FD0` |
| `Simulation.dll` | `SimGetMapFrame` | `0x13BB0` |
| `Simulation.dll` | `SimGetMapFrameSize` | `0x13C40` |
| `Simulation.dll` | `SimGetSimFrameBuffer` | `0x13CD0` |
| `aiprogram.dll` | `AIInit` | `0xDBE0` |
| `aiprogram.dll` | `AICreateWorld` | `0xD9F0` |
| `aiprogram.dll` | `AIStep` | `0xDEE0` |
| `aiprogram.dll` | `GetAIInputAction` | `0xE200` |

### 6.3 Assets de référence

| Asset | Chemin |
|---|---|
| `RGame1v1_MetaData.asset` | `Assets/RGame1v1_MetaData.asset` |
| `RGame2v2_MetaData.asset` | `Assets/RGame2v2_MetaData.asset` |
| `GameModeConfig_1v1.asset` | `Assets/...` (GUID `dd7cc8f993e4b2d4a98d59ea4f4de1d7` pour `RGame1v1`) |
| `GlobalConfigDefinition.asset` | `Assets/...` |
| `UnitDefinition_*.asset` | `Assets/RGame/ScriptableObject/UnitDefinitions/` |
| `UIInGameContent.prefab` | `Assets/UIInGameContent.prefab` |
| `ScreenCatalog.asset` | `Assets/App/Resources/ScreenCatalog.asset` |
| `HDRP.asset` | `Assets/Settings/HDRP.asset` |
| `ReplayUI.prefab` | `Assets/ReplayUI.prefab` |
| `GameplayDebug_ToggleReplayUI.asset` | `Assets/GameplayDebug_ToggleReplayUI.asset` |

### 6.4 Documentation liée

| Sujet | Fiche |
|---|---|
| Menus retail | [`../ui_menus/README.md`](../ui_menus/README.md) |
| Assembly `RGame` (cartographie managée) | [`../RGame/README.md`](../RGame/README.md) |
| Démarrage / front | [`../../demarrage/README_FR.md`](../../demarrage/README_FR.md) |
| Projet Unity 6 | [`../../unity/README_FR.md`](../../unity/README_FR.md) |
| Outils généraux | [`../../serveur/analysis/OUTILS_FR.md`](../../serveur/analysis/OUTILS_FR.md) |
| QA | [`../../README_QA_FR.md`](../../README_QA_FR.md) |
| Replays retail | [10_replays.md](10_replays.md) |
| Replay visuel Unity 6 | [`../../unity/REPLAY_FR.md`](../../unity/REPLAY_FR.md) |

---

## 7. Journal

| Date | Événement |
|---|---|
| 29/10/2026 | mesures shaders (728/710/18), installation HDRP 17.6, `SetupHdrp` |
| 29/10/2026 | export des DLL natives, table d'exports |
| 30/10/2026 | désassemblage de la chaîne `CreateGame` / `MapManager` / FSM |
| 30/10/2026 | inventaire scènes, marqueurs, `MapMeta`, `MapBaseFund` |
| 30/10/2026 | inventaire 64 `UnitDefinition`, `GlobalConfigDefinition` |
| 30/10/2026 | analyse `UIInGameContent`, `RGameManagers`, custom passes |
| 30/10/2026 | rédaction des fiches HDRP 01–09 |
| 30/10/2026 | analyse replay : format DEFLATE/protobuf, auto-save, smoke test, FSM de lecture |
| 30/10/2026 | rédaction de la fiche 10 et mise à jour de l'index |
| 30/10/2026 | cartographie de l'assembly `RGame` en 12 fiches (`Documentation/RGame/`) |

---

## 8. Règles de mise à jour

1. Toute nouvelle affirmation ajoute une ligne dans la section « prouvé » avec
   sa preuve.
2. Une hypothèse qui ne tient plus passe en « échec » dans
   [08](08_echecs_et_pieges.md), pas à la corbeille.
3. Une adresse qui ne résout plus est remplacée, pas supprimée : garder
   l'ancienne en note si elle explique un dump.
4. Ne pas dater une preuve d'aujourd'hui si elle vient d'un dump antérieur.
5. Mettre à jour le tableau d'état des fiches en tête de ce document.

Retour à l'index : [README.md](README.md).
