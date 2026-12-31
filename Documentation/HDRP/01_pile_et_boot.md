# 01 — Pile du client et démarrage

**Rôle** : décrire les couches logicielles du build retail et la chaîne exacte
qui va de l'exécutable au menu, puis du menu à une partie.

**Preuves principales** : `GameAssembly.dll` désassemblé (adresses `0x18...`),
`DiffableCs\RGame\Uncapped\RGameInit.cs`, `RGameSingleton.cs`,
`Assets\RGame\Scenes\System\RGameInit.unity`, `RGameManagers.unity`.

---

## 1. Les couches

| Couche | Fichier | Type | Rôle prouvé |
|---|---|---|---|
| Exécutable | `Battle Aces.exe` | PE natif | lance Unity |
| Moteur | `UnityPlayer.dll` | natif | Unity `2022.3.40f1`, IL2CPP |
| Code managé compilé | `GameAssembly.dll` | natif IL2CPP | contient tout le code C# transformé en C++ |
| Domaine jeu | `RGame.dll` | assembly managée .NET (PE32 + en-tête CLR) | logique de jeu, FSM, UI, simulation côté client |
| Simulation | `Simulation.dll` | DLL native C++ | monde de simulation déterministe |
| IA | `aiprogram.dll` | DLL native C++ | IA de combat, lit les frames de simulation |
| IA floue | `fuzzylogicai.dll` | DLL native C++ | utilitaires d'IA floue utilisés par `aiprogram` |
| Données | Addressables / bundles | assets Unity | scènes, prefabs, ScriptableObjects |
| Réseau | gRPC (`grpc_csharp_ext.dll`) | natif + managé | connexion au serveur de partie |

**Point important** : `RGame.dll` exporté par AssetRipper n'est **pas** un
plugin natif. C'est une assembly managée dont les corps de méthodes sont des
stubs (`ret`). Le comportement réel est dans `GameAssembly.dll`. Toute preuve
d'exécution doit venir du désassemblage de `GameAssembly.dll`, pas de l'IL de
`RGame.dll`.

Les trois DLL natives n'importent que `KERNEL32.dll` : pas de dépendance CRT
externe, elles sont chargées par le moteur via `[PluginAttr]` /
`[PluginFunctionAttr]`.

---

## 2. Démarrage : `RGameInit`

### 2.1 Scène et objet

Scène `Assets/RGame/Scenes/System/RGameInit.unity` (7 racines) :

| Racine | Composants | Rôle |
|---|---|---|
| `Init` | `RGameInit` (`fileID 992471840`) + un second script (`798489424`) | point d'entrée du boot |
| `FlowController` | Flow Doozy (`-1221422266`, `Flow` = asset `fedc2d8a...`) | démarre le flux d'intro |
| `Camera` | `Camera` + `HDAdditionalCameraData` (`253357637`) + `_settings` (`1224099081`) | caméra d'intro, HDRP |
| `ExceptionHandler` | script `152044431` | écran d'erreur, dont l'échec de chargement de la DLL de simulation |
| `SceneTransitionDone_SignalListener` | listener de signal | débloque la transition |
| `IntroSkip_SignalListener` | listener de signal | permet de passer l'intro |
| `EventSystem` | `EventSystem` + Input System UI | entrées UI |

### 2.2 Champs de `RGameInit` (prouvés)

| Champ | Type | Offset | Usage |
|---|---|---|---|
| `Tables` | `RGameRequiredTables` | `0x20` | tables de données à charger avant tout |
| `_managersSceneSO` | `AssetReferenceT<GameSceneSO>` | `0x28` | scène `PersistentManagers` |
| `_ftueScenePreloading` | `AssetReference` | `0x30` | préchargement du didacticiel |
| `_introFlowController` | `FlowController` | `0x38` | flux d'intro |
| `_initCameraAspectRatioLock` | `LockAspectRatioBehaviour` | `0x40` | verrou de ratio |
| `_camera` | `Camera` | `0x48` | caméra d'intro |
| `_introVideoCanvas` | `AssetReference` | `0x50` | canvas vidéo d'intro |
| `_introVideoCanvasParent` | `RectTransform` | `0x58` | parent du canvas vidéo |
| `_smokeTestTimeout` | `CoroutineHandle` | `0x60` | timeout de test |

Champs statiques : `SmokeTestLogWriter`, `StopwatchStartContext`,
`InitializationStopwatch`, `LaunchesInDomain`, `GlobalUIInputHandler`.

La machine d'état asynchrone `<Start>d__20` contient trois listes/poignées qui
prouvent l'ordre du boot :

- `loadTableTasks` : chargement parallèle des tables ;
- `loadAllUIPrefabs` : chargement de **tous** les prefabs UI (catalogue, pas
  instanciation) ;
- `sceneSOHandle` : chargement du `GameSceneSO` de `PersistentManagers`.

### 2.3 Séquence

```
RGameInit.Start (async)
  1. charge RGameRequiredTables (tables de données)
  2. charge tous les prefabs UI (UIPrefabTable)
  3. charge le GameSceneSO _managersSceneSO
  4. charge la scène correspondante en additif (PersistentManagers)
  5. laisse FlowController / l'intro se terminer
  6. RGameSingleton.TryRunStartInitialState(...)
       -> crée la FSM et démarre RGameInitialState
```

`RGameInitialState` :

- `TransitionIn` appelle `RGameSingleton.Init()` ;
- `Update` construit `StaticGameData` via
  `ProtocolUtil.BuildStaticGameConfig(GameDataConverter, GlobalConfigDefinition,
  MapMeta, MapConfig, GameMode)` puis `StaticGameData.FromProto(GameConfig)` ;
- une fois les données prêtes, transition vers `RGameMainMenuState`.

`RGameMainMenuState.TransitionIn` (`0x183DECF20`) appelle
`UIMenuController.Initialize`, ajoute des receivers `UIObjectRequestSignal` et
raccorde le menu. C'est le point où `MainMenu` apparaît.

### 2.4 Échec de chargement de la simulation

`ExceptionHandler` possède un champ `_failedSimDllLoadConfiguration` à côté de
`_defaultConfiguration`. **Prouvé** : le client retail prévoit explicitement
l'échec de chargement de la DLL de simulation et affiche un écran dédié. C'est
le seul endroit du boot où une erreur de plugin natif est traitée comme un cas
nominal.

**Conséquence pour la reconstruction** : si `Simulation.dll` manque, le client
doit afficher une erreur explicite, pas un menu vide ni une exception
silencieuse.

---

## 3. La FSM `RGameSingleton`

`RGameSingleton` est un singleton persistant créé par `RGameInit`. Il porte la
FSM principale (`_mainFSM`, offset `0x2B0`) et une référence par état.

| État | Champ | Offset | Rôle |
|---|---|---|---|
| `RGameInitialState` | `_rgameInitState` | `0x2B8` | charge les données statiques |
| `RGameMainMenuState` | `_rgameMainMenuState` | `0x2C0` | menu principal |
| `RGamePredictJoiningGameState` | `_rgamePredictJoiningGameState` | `0x2C8` | rejoindre en prédictif |
| `RGameJoiningGameState` | `_rgameJoiningGameState` | `0x2D0` | attente de la connexion de partie |
| `RGameLoadingGameState` | `_rgameLoadingGameState` | `0x2D8` | chargement de la carte |
| `RGameLoadingGameUIState` | `_rgameLoadingGameUIState` | `0x2E0` | chargement du HUD |
| `RGameInGameState` | `_rgameInGameState` | `0x2E8` | partie en cours |
| `RGamePostGameState` | `_rgamePostGameState` | `0x2F0` | écran de fin |
| `RGameTutorial01State` | `_rgameTutorial01State` | `0x2F8` | didacticiel 1 |
| `RGameTutorial02State` | `_rgameTutorial02State` | `0x300` | didacticiel 2 |
| `RGameReplayFileState` | `_rgameReplayFileState` | `0x308` | lecture d'un `.rep` |
| `RGameReplaySmokeTestState` | `_rgameReplaySmokeTestState` | `0x310` | test de replay |
| `RGameAiSmokeTestState` | `_rgameAiSmokeTestState` | `0x318` | test IA |

`RGameLegacyTutorial02State` existe aussi dans la source mais n'a pas de champ
dédié : c'est un ancien état, conservé pour compatibilité.

---

## 4. Du menu à la partie

### 4.1 `RGameJoiningGameState`

- `TransitionIn` (`0x183DEDC10`) poste `ShowLoadingScreenSignal(GameMode)`.
- `Update` (`0x183DEDC90`) :
  - si `HasActiveGameConnectionInfo()` et `[GameServerIntegration+0x19c] == 3`,
    reste dans l'état (connexion active) ;
  - sinon, si `_rgameLoadingGameState` est non nul, va vers `Loading` ;
  - sinon, si `_rgameMainMenuState` est non nul, retourne au menu.

**Prouvé** : le passage en jeu dépend d'un champ de
`GameServerIntegration` à l'offset `0x19c` valant `3`, pas d'un simple flag
« partie prête ».

### 4.2 `RGameLoadingGameState`

- `TransitionIn` (`0x183DEDE00`) empile un `RGameListenerSet`
  (`GamePresentationStartedEvent`, `SimulationShutdownEvent`) dans
  `RGameSingleton._essentialListener` (`0x2A8`).
- `TransitionOut` (`0x183DEE0C0`) dépile ce listener set (`0x1804ECF00`).
- `Simulation_GamePresentationStartedUIFlow` (`0x183DEE140`) transitionne vers
  `_rgameLoadingGameUIState` (`0x2E0`).

### 4.3 `RGameLoadingGameUIState`

- `TransitionIn` (`0x183DEE2D0`) s'abonne à `SimulationShutdownEvent`, ajoute
  un receiver `UIObjectRequestSignal<object>`, puis appelle
  `Simulation_GamePresentationStartedUIFlow`.
- `OnLoadedGameUI` (`0x180835950`) est une méthode triviale :
  `mov byte ptr [rcx+0x20], 1` — elle marque `_isGameUILoaded`.
- `Update` (`0x183DEE6B0`) : si `[this+0x20]` (HUD chargé) **et**
  `[singleton+0x30]` → `[+0x1B0] == 0`, transitionne vers
  `_rgameInGameState` (`0x2E8`).
- `TransitionOut` (`0x183DEE570`) dépile le listener set, retire le receiver
  `UIObjectRequestSignal` et poste un signal.

**Prouvé** : la chaîne est `state.Context` (`FSMState<>.Context`, `+0x18`) →
`RGameSingleton.PlayerGameInstance` (`+0x30`) → `RGameInstance.Simulation`
(`+0x10`) → `Simulation.IsCatchingUp` (`+0x1B0`). La transition
(`FSMState.TransitionTo`, `0x1804DD1D0`, retourne `FSMStatus.Transition`) n'a
lieu que si `_isGameUILoaded` (`+0x20`) **et** `!IsCatchingUp`.

### 4.4 `RGameInGameState`

- `TransitionIn` (`0x183DEE860`) enregistre `SimulationShutdownEvent` et
  d'autres listeners.
- `TransitionOut` (`0x183DEEA70`) poste un signal via `SignalRouter`
  (`0x238`) puis dépile `_essentialListener`.

### 4.5 `RGamePostGameState`

- `TransitionIn` `0x183DEEC00`, `Update` `0x183DEEEC0`,
  `TransitionOut` `0x183DEEF70`. L'`Update` se termine par un saut vers
  `0x1804DD1D0` (méthode commune de fin d'état).

---

## 5. Où sont chargées les DLL natives ?

**Prouvé** : `AIProgram` et `Simulation` utilisent des champs statiques
décorés `[PluginAttr("?aiprogramDllPathIdxStandAlone")]` et
`[PluginFunctionAttr("...")]`. Le moteur résout le chemin de la DLL puis lie
chaque fonction exportée au moment du premier accès à la classe.

**Prouvé (retail)** : les DLL natives sont dans
`Battle Aces_Data/Plugins/x86_64/` — `Simulation.dll`, `aiprogram.dll`,
`fuzzylogicai.dll`. `RGame.dll` **n'existe pas** comme DLL au runtime :
l'assembly managée `RGame` est compilée en IL2CPP dans `GameAssembly.dll`. Le
nom logique `?aiprogramDllPathIdxStandAlone` est résolu par le bootstrap, puis
`SetSimDll` peut le surcharger.

**Conséquence** : pour la reconstruction, charger les DLL depuis
`Assets/Plugins/x86_64` (éditeur) et depuis `Battle Aces_Data/Plugins/x86_64`
(player).

---

## 6. Ce qu'il faut retenir pour reconstruire

1. Le boot n'est pas une scène unique : c'est `RGameInit` → tables → prefabs UI
   → `PersistentManagers` → FSM.
2. Le menu n'est pas dans `RGameInit` : il est instancié par
   `UIMenuController` depuis l'état `RGameMainMenuState`.
3. Une partie n'est pas chargée par la scène de menu : `Simulation.CreateGame`
   charge la scène de carte en additif via `MapManager`.
4. Le HUD est un prefab séparé (`UIInGameContent`), chargé après la carte.
5. L'échec du plugin de simulation a un écran dédié : le reproduire évite les
   menus vides inexplicables.

Suite : [02_simulation_native.md](02_simulation_native.md).
