# 02 — Cycle de vie et états

**Rôle** : décrire la chaîne de démarrage portée par `RGame`, la composition
du singleton racine et les 14 états de la FSM de haut niveau, du lancement du
client à la sortie de partie.

**Preuves principales** : `RGameInit.cs`, `RGameSingleton.cs`,
`RGameInstance.cs`, dump de `GameAssembly.dll` (RVA dans
`serveur/analysis/names_index.tsv`), [`../HDRP/01_pile_et_boot.md`](../HDRP/01_pile_et_boot.md).

**Renvoi** : la pile moteur (exécutable, `UnityPlayer.dll`, `GameAssembly.dll`,
`Simulation.dll`) et la chronologie détaillée du boot retail sont déjà
documentées dans [`../HDRP/01_pile_et_boot.md`](../HDRP/01_pile_et_boot.md).
Cette fiche se concentre sur le **code managé `RGame`**.

---

## 1. `RGameInit` : le bootstrap de scène

`RGameInit` est un `MonoBehaviour` placé dans la scène `RGameInit`. Il est le
premier objet `RGame` à s'exécuter.

### 1.1 Champs sérialisés

| Champ | Offset | Rôle |
|---|---:|---|
| `Tables` (`RGameRequiredTables`) | `0x20` | les 50 tables Addressables à charger |
| `_managersSceneSO` | `0x28` | scène des managers persistants |
| `_ftueScenePreloading` | `0x30` | préchargement de la scène FTUE |
| `_introFlowController` | `0x38` | flux de la cinématique d'intro |
| `_initCameraAspectRatioLock` | `0x40` | verrou de ratio au démarrage |
| `_camera` | `0x48` | caméra du bootstrap |
| `_introVideoCanvas` | `0x50` | canvas de la vidéo d'intro |
| `_introVideoCanvasParent` | `0x58` | parent du canvas |
| `_smokeTestTimeout` | `0x60` | coroutine de timeout smoke test |
| `_managerSceneHandle` | `0x68` | handle Addressables de la scène managers |
| `_introVideoHandle` | `0x90` | handle de la vidéo |
| `_loadingFinish` | `0x88` | fin de chargement |
| `_isIntroLoaded` | `0xB0` | vidéo chargée |
| `_triggerUIFinished` | `0xB1` | l'UI a signalé la fin |

### 1.2 Cycle

```text
Awake()
  -> prépare la caméra, le verrou de ratio, l'état global
Start()  (async)
  -> charge RGameRequiredTables (50 tables)
  -> charge la scène managers (_managersSceneSO)
  -> précharge la scène FTUE
  -> charge la vidéo d'intro si configurée
  -> attend la fin de la cinématique ou son skip
  -> RGameSingleton.TryRunStartInitialState(...)
       -> crée la FSM et démarre RGameInitialState
```

**Prouvé** : la séquence `Start` → chargement des tables → scène managers →
`TryRunStartInitialState` est décrite dans
[`../HDRP/01_pile_et_boot.md`](../HDRP/01_pile_et_boot.md), à partir du dump de
`GameAssembly.dll`.

**Rôle des méthodes** (noms et signatures dans `RGameInit.cs`) :

| Méthode | Rôle (déduit du nom) |
|---|---|
| `Awake` | initialisation locale, caméra, ratio |
| `Start` | chargement asynchrone des tables et scènes |
| `TryToTransit` | attend que les chargements soient terminés puis transite |
| `TriggerUIFinish` | signale que l'UI de boot est prête |
| `SetupIntroCinematicOnCondition` | décide si la cinématique doit jouer |
| `OnCinematicFinished` / `OnCinematicSkipped` | libèrent la vidéo et poursuivent |
| `SubsystemRegistration` | hook de démarrage Unity |
| `SmokeTestTimeout` | coupe un smoke test bloqué |
| `SmokeTestErrorHandling` | capture les erreurs de smoke test |

**Limite** : les corps de méthodes de `RGame.dll` sont des stubs. Les noms
prouvent l'intention, pas l'ordre exact des `await`.

---

## 2. `RGameSingleton` : le composition root

`RGameSingleton` hérite de `SimpleMonoBehaviourSingleton<RGameSingleton>` et
implémente :

- `IGameDependenciesProvider` (48 propriétés)
- `IMenuDependenciesProvider` (31 propriétés)
- `IGameSettingController`
- `IUIRoot`
- `IMainStateProvider`

C'est le point unique qui possède les managers, les services, la FSM et les
références d'UI. Les autres objets ne vont pas chercher leurs dépendances
eux-mêmes : ils reçoivent le singleton via `IInjectGameDependencies` ou
`IInjectMenuDependencies`.

### 2.1 Champs structurants

| Champ | Offset | Rôle |
|---|---:|---|
| `_mainFSM` | `0x2B0` | machine à états principale |
| `_rgameInitState` | `0x2B8` | état initial |
| `_rgameMainMenuState` | `0x2C0` | menu principal |
| `_rgamePredictJoiningGameState` | `0x2C8` | rejoindre en prédictif |
| `_rgameJoiningGameState` | `0x2D0` | attente de connexion |
| `_rgameLoadingGameState` | `0x2D8` | chargement de la carte |
| `_rgameLoadingGameUIState` | `0x2E0` | chargement du HUD |
| `_rgameInGameState` | `0x2E8` | partie en cours |
| `_rgamePostGameState` | `0x2F0` | écran de fin |
| `_rgameTutorial01State` | `0x2F8` | didacticiel 1 |
| `_rgameTutorial02State` | `0x300` | didacticiel 2 |
| `_rgameReplayFileState` | `0x308` | lecture d'un fichier replay |
| `_rgameReplaySmokeTestState` | `0x310` | smoke test replay |
| `_rgameAiSmokeTestState` | `0x318` | smoke test IA |
| `_essentialListener` | `0x2A8` | listener set persistant |
| `_signalRouter` | `0x238` | routeur de signaux |

### 2.2 Managers possédés

Le singleton expose notamment, en propriétés ou champs :

- **UI** : `UIMenuController`, `UIGameController`, `UIPostGameController`,
  `UIPopupController`, `UIDialogController`, `UINotificationController`,
  `UIPoolManager`, `NavigationStack`, `ScreenManager`, `CursorManager`.
- **Jeu** : `AIManager`, `AIProgram`, `PlayerGameInstance`, `MapManager`,
  `MatchDataManager`, `MinimapManager`, `FogOfWarManager`, `CameraController`,
  `PlayerInputHandler`, `CommandPanel`, `RangePreviewPool`,
  `PresentationComponentBuffers`.
- **Données et plateforme** : `GlobalConfig`, `ClientGlobalConfig`,
  `GameSettingsSO`, `LocalDeckStorage`, `DeckSelector`, `Cosmetics`,
  `SteamManager`, `TelemetryDataProvider`, `ProfilerTimings`.
- **Audio** : `AudioManager`, `MusicManager`, `AnnouncerManager`,
  `AudioSourceManager`, `AmbienceManager`.
- **Debug** : `Terminal`, `GraphyPrefab`, `MockDataProvider`.

La composition exacte est détaillée dans
[`03_services_et_composition.md`](03_services_et_composition.md).

---

## 3. Les 14 états de la FSM

`RGameLegacyTutorial02State` existe dans le source mais **n'a pas de champ
dédié** : c'est un ancien état conservé pour compatibilité. Les 13 champs
`0x2B8`–`0x318` couvrent donc 14 classes d'état, dont `RGameTutorialState`
(abstraite) et `RGameLegacyTutorial02State` (sans champ).

### 3.1 Tableau des états

| État | Base | Champ | `TransitionIn` | `Update` | `TransitionOut` |
|---|---|---|---:|---:|---:|
| `RGameInitialState` | `FSMState<RGameSingleton>` | `0x2B8` | `0x3DEC3C0` | `0x3DEC5A0` | — |
| `RGameMainMenuState` | `FSMState<RGameSingleton>` | `0x2C0` | `0x3DECF20` | `0x3DED2D0` | `0x3DED3F0` |
| `RGamePredictJoiningGameState` | `FSMState<RGameSingleton>` | `0x2C8` | `0x3DED710` | `0x3DED8B0` | `0x3DED9D0` |
| `RGameJoiningGameState` | `FSMState<RGameSingleton>` | `0x2D0` | `0x3DEDC10` | `0x3DEDC90` | — |
| `RGameLoadingGameState` | `FSMState<RGameSingleton>` | `0x2D8` | `0x3DEDE00` | — | `0x3DEE0C0` |
| `RGameLoadingGameUIState` | `FSMState<RGameSingleton>` | `0x2E0` | `0x3DEE2D0` | `0x3DEE6B0` | `0x3DEE570` |
| `RGameInGameState` | `FSMState<RGameSingleton>` | `0x2E8` | `0x3DEE860` | — | `0x3DEEA70` |
| `RGamePostGameState` | `FSMState<RGameSingleton>` | `0x2F0` | `0x3DEEC00` | `0x3DEEEC0` | `0x3DEEF70` |
| `RGameTutorial01State` | `RGameTutorialState` | `0x2F8` | `0x3DEF240` | `0x3DF0090` | `0x3DF04A0` |
| `RGameTutorial02State` | `RGameTutorialState` | `0x300` | `0x3DF15F0` | `0x3DF23D0` | `0x3DF27D0` |
| `RGameReplayFileState` | `FSMState<RGameSingleton>` | `0x308` | `0x3DF48B0` | `0x3DF4B10` | — |
| `RGameReplaySmokeTestState` | `FSMState<RGameSingleton>` | `0x310` | `0x3DF4BD0` | `0x3DF4F40` | — |
| `RGameAiSmokeTestState` | `FSMState<RGameSingleton>` | `0x318` | `0x3DF5000` | `0x3DF5790` | — |
| `RGameLegacyTutorial02State` | `FSMState<RGameSingleton>` | aucun | `0x3DF3560` | `0x3DF3F50` | `0x3DF4070` |

### 3.2 Rôle de chaque état

#### `RGameInitialState`

- `TransitionIn` (`0x3DEC3C0`) appelle `RGameSingleton.Init` (`0x3DE6B00`).
  Il lit `AISmokeTest` et, si vrai, fixe `state+0x20 = 1` pour court-circuiter
  l'abonnement tutoriel.
- `Update` (`0x3DEC5A0`) applique cet ordre de priorité **prouvé** :
  1. `ReplayFiles` (`0x280`) non vide → `RGameReplayFileState` (`0x308`) ;
  2. sinon `ReplaySmokeTest` (`0x298`) → `RGameReplaySmokeTestState` (`0x310`) ;
  3. sinon `AISmokeTest` (`0x2A0`) → `RGameAiSmokeTestState` (`0x318`) ;
  4. sinon `_buildRelease` (`0x38`) :
     - `!= 0` : si `!HasFeatureFlag(1)` → `RGameTutorial01State` (`0x2F8`) ;
       sinon si `!HasFeatureFlag(2)` → `RGameTutorial02State` (`0x300`) avec
       le log `-- [Account] - Checking to see if completed Tutorial: {0}` ;
       sinon `RGameMainMenuState` (`0x2C0`) ;
     - `== 0` : `_ftueForceStart` (`0xD0`) ? `Tutorial01` (log
       `Forcibly starting FTUE`) : `MainMenu`.
- `LoginResponseSuccess` (`0x3DEC240`) traite la réponse de login.
- `ResetReturningPlayerUserSettings` (`0x3DECC90`) réinitialise les options
  d'un joueur qui revient.

#### `RGameMainMenuState`

- `TransitionIn` (`0x3DECF20`) appelle `UIMenuController.Initialize` et
  raccorde le menu.
- `Update` (`0x3DED2D0`) teste, dans cet ordre :
  1. `[state+0x21]` (FTUE) → `RGameTutorial01State` ;
  2. `Nullable<int>` en `0x24` (rejoindre une partie) → `RGameJoiningGameState`
     (`0x2D0`), avec le mode stocké en `state+0x20` ;
  3. `Nullable<int>` en `0x2C` (rejoindre en prédictif) →
     `RGamePredictJoiningGameState` (`0x2C8`).
- `OnJoiningGame` (`0x3DED680`) écrit le `Nullable<int>` en `0x24` ;
  `OnPredictJoiningGame` (`0x3DED620`) écrit celui en `0x2C`.
- `TransitioningFrom` (`0x3DECE60`) et `TransitionOut` (`0x3DED3F0`) nettoient
  les receivers.
- `Simulation_GamePresentationStartedUIFlow` (`0x3DED260`) gère le retour
  d'une partie.

#### `RGamePredictJoiningGameState`

- `TransitionIn` (`0x3DED710`) affiche l'écran d'attente prédictif.
- `Update` (`0x3DED8B0`) est **prouvé** :
  - `[state+0x28]` (rejoint) → `RGameJoiningGameState` avec le mode lu en
    `[state+0x2C]` ;
  - `[state+0x24]` (échec de prédiction) → `RGameMainMenuState` (`0x2C0`)
    avec `[mainMenu+0x20] = 1`.
- `OnPredictJoiningGameFailed` (`0x2AF4420`) revient au menu ou enchaîne.
- `OnJoiningGame` (`0x3DEDB80`) réagit au signal de connexion réelle.

#### `RGameJoiningGameState`

- `TransitionIn` (`0x3DEDC10`) poste `ShowLoadingScreenSignal(GameMode)`.
- `Update` (`0x3DEDC90`) vérifie la connexion de partie :
  - `GameServerIntegration.HasActiveGameConnectionInfo()` vrai **et**
    `GameInstanceState` (`+0x19C`) `== 3` (`Finished`) →
    `RGameLoadingGameState` (`0x2D8`) ;
  - connexion active mais partie non finie → reste dans l'état ;
  - aucune connexion active → poste un signal et retourne à
    `RGameMainMenuState`.

**Prouvé** : le passage en jeu dépend de l'état de `GameServerIntegration`,
pas d'un simple booléen « partie prête ».

#### `RGameLoadingGameState`

- `TransitionIn` (`0x3DEDE00`) empile un `RGameListenerSet` pour
  `GamePresentationStartedEvent` et `SimulationShutdownEvent` dans
  `_essentialListener`.
- `Simulation_GamePresentationStartedUIFlow` (`0x3DEE140`) transite vers
  `RGameLoadingGameUIState` (`0x2E0`).
- `TransitionOut` (`0x3DEE0C0`) dépile le listener set.
- **Pas d'`Update`** : l'état est piloté par événements.

#### `RGameLoadingGameUIState`

- `TransitionIn` (`0x3DEE2D0`) s'abonne à `SimulationShutdownEvent`, ajoute un
  receiver `UIObjectRequestSignal<object>`, puis déclenche la présentation.
- `OnLoadedGameUI` (`0x835950`) marque `_isGameUILoaded`.
- `Update` (`0x3DEE6B0`) teste `[state+0x20]` (UI chargée) **et**
  `UIManager[0x1B0] == 0` ; les deux conditions vraies →
  `RGameInGameState` (`0x2E8`).
- `TransitionOut` (`0x3DEE570`) nettoie le listener set et le receiver.

#### `RGameInGameState`

- `TransitionIn` (`0x3DEE860`) enregistre `SimulationShutdownEvent` et les
  listeners de partie.
- `TransitionOut` (`0x3DEEA70`) poste un signal via `SignalRouter`, puis
  dépile `_essentialListener`.
- `Simulation_SimulationShutdownUIFlow` (`0x3DEEB20`) : si
  `singleton[0x280]` est vrai, retour immédiat ; sinon poste un signal, puis
  teste le flag des `SimulationShutdownEventArgs` :
  - flag `!= 0` → `RGameMainMenuState` (`0x2C0`) ;
  - sinon → `RGamePostGameState` (`0x2F0`).
- **Pas d'`Update`** : l'état est piloté par événements.

#### `RGamePostGameState`

- `TransitionIn` (`0x3DEEC00`), `TransitionOut` (`0x3DEEF70`).
- `Update` (`0x3DEEEC0`) : `[state+0x20]` (fin du débrief) →
  `RGameJoiningGameState` avec le mode lu en `[state+0x24]`.
- `UIPostGameFlow_OnEnd` (`0x3DEF0A0`) termine le flux de débrief.
- `OnJoiningGame` (`0x3DEF110`) permet d'enchaîner une nouvelle partie.
- `Simulation_GamePresentationStartedUIFlow` (`0x3DEF170`) gère la
  présentation.

#### `RGameTutorial01State` / `RGameTutorial02State`

Les deux héritent de `RGameTutorialState`. Elles portent le FTUE :

- chargement de la scène d'objectifs ;
- `ObjectiveController` et `ObjectiveRuntimeData` ;
- dialogues de bot match (`TutorialBotMatchScreenVM`) ;
- `StartFTUEInternal`, `StartTutorialSequence`, `StartTutorial2Match` ;
- nettoyage (`CleanUpFTUE`, `CleanUpObjectiveController`).

`RGameTutorial01State.TransitionIn` est à `0x3DEF240` ;
`RGameTutorial02State.TransitionIn` à `0x3DF15F0`.

#### `RGameReplayFileState`

- `TransitionIn` (`0x3DF48B0`) lit `ReplayFiles` (`0x280`) comme un
  `String[]`, combine chaque entrée avec `Application.streamingAssetsPath`
  via `Path.Combine`, puis lance `RunSmokeTestReplayUpdate`.
- `Update` (`0x3DF4B10`) vaut `return !IsRunning(_smokeTestHandle)`.

Voir [`09_replay.md`](09_replay.md) et
[`../HDRP/10_replays.md`](../HDRP/10_replays.md).

#### `RGameReplaySmokeTestState`

- `TransitionIn` (`0x3DF4BD0`) liste
  `StreamingAssets/SmokeTestReplay/*.rep`, journalise le nombre de fichiers,
  puis lance la même coroutine ; `PerfTest` (`0x2A8`) ajoute un abonnement à
  `GamePresentationStartedEvent`.
- `Update` (`0x3DF4F40`) vaut `return !IsRunning(_smokeTestHandle)`.

#### `RGameAiSmokeTestState`

- `TransitionIn` (`0x3DF5000`) prépare un match IA de test.
- `GetTargetEnvironmentAISmokeTest` (`0x3DF50E0`) choisit l'environnement.
- `GetGameModes` (`0x3DF5610`) énumère les modes à tester.
- `RunAISmokeTestUpdate` (`0x3DF56F0`) exécute la séquence.
- `AISmokeTestTimeout` (`0x3DF5570`) coupe le test bloqué.

#### `RGameLegacyTutorial02State`

Ancien état de didacticiel 2, conservé dans le source mais sans champ dans le
singleton. Il porte encore `ShowBotMatchDialog`, `StartBotMatch` et
`Simulation_SimulationShutdownUIFlow`. **Prouvé (négatif)** : aucun champ
`_rgame*State` ni transition du singleton ne le référence (les 13 champs vont
de `0x2B8` à `0x318`), mais le code reste compilé.

---

## 4. Graphe de transitions

Le graphe suivant est **prouvé par désassemblage** des `Update` et des
handlers de signaux. Les conditions sont celles du code, pas des intentions
déduites des noms.

```text
RGameInitialState
  |-- ReplayFiles non vide ------------> RGameReplayFileState
  |-- sinon ReplaySmokeTest ------------> RGameReplaySmokeTestState
  |-- sinon AISmokeTest ----------------> RGameAiSmokeTestState
  |-- sinon _buildRelease != 0
  |     |-- !HasFeatureFlag(1) ---------> RGameTutorial01State
  |     |-- !HasFeatureFlag(2) ---------> RGameTutorial02State
  |     `-- sinon ----------------------> RGameMainMenuState
  `-- _buildRelease == 0
        |-- _ftueForceStart ------------> RGameTutorial01State
        `-- sinon ----------------------> RGameMainMenuState

RGameMainMenuState
  |-- FTUE [0x21] ----------------------> RGameTutorial01State
  |-- Nullable<int> [0x24] -------------> RGameJoiningGameState
  `-- Nullable<int> [0x2C] -------------> RGamePredictJoiningGameState
        |-- [0x28] rejoint -------------> RGameJoiningGameState
        `-- [0x24] echec ---------------> RGameMainMenuState

RGameJoiningGameState
  |-- connexion active + Finished (3) --> RGameLoadingGameState
  |-- connexion active, non finie ------> reste dans l'etat
  `-- aucune connexion -----------------> RGameMainMenuState

RGameLoadingGameState
  `-- GamePresentationStarted ----------> RGameLoadingGameUIState
        `-- UI chargee + UIManager[0x1B0] == 0
                                          > RGameInGameState
              |-- shutdown, flag != 0 --> RGameMainMenuState
              `-- shutdown, flag == 0 --> RGamePostGameState
                    `-- fin debrief [0x20]
                                          > RGameJoiningGameState
```

Le mode de partie transite dans des `Nullable<int>` : `0x24` (rejoindre) et
`0x2C` (prédictif) côté menu, `0x20` / `0x24` côté états suivants.

`RGameLoadingGameState` et `RGameInGameState` n'ont **pas d'`Update`** : ils
réagissent aux événements de simulation
(`Simulation_GamePresentationStartedUIFlow`,
`Simulation_SimulationShutdownUIFlow`).

Les transitions passent par `FSM<T>` / `FSMState<T>` de `RGame.Util`. Un état
retourne un `FSMStatus` ; la FSM élit le prochain état selon les transitions
déclarées.

---

## 5. `RGameInstance` : la vie d'une partie

`RGameInstance` est créé par `RGameSingleton` (`PlayerGameInstance`) et
représente **une** partie. Il implémente `IGameInstance`, `IDisposable` et
`ISystemAccessor`.

### 5.1 Systèmes exposés

| Propriété | Rôle |
|---|---|
| `Simulation` | pont vers la simulation native |
| `ServerManager` | `ServiceManager` (front/game/account) |
| `UnitManager` | unités et entités |
| `MapSystem` | carte et terrain |
| `TechSystem` | technologies et progression en partie |
| `HealthSystem` | points de vie |
| `FundSystem` | ressources |
| `CapacitySystem` | supply |
| `ActivationSystem` | activation des bâtiments |
| `BalanceOfPowerSystem` | équilibre des forces |
| `KillStreakSystem` | séries de kills |
| `PresentationLabelsSystem` | labels de présentation |
| `SelectionCircleSystem` | cercles de sélection |
| `RangePreviewSystem` | prévisualisation de portée |
| `UnitFadeSystem` | fondu des unités |
| `UnitInterpolationSystem` | interpolation |
| `DirectionalSectorSystem` | secteurs directionnels |
| `DynamicResolutionSystem` | résolution dynamique |
| `LightSystem` / `LightLimiterSystem` | lumières |
| `InstancedVFXSystem` | VFX instanciés |
| `TracerSystem` | traçants |
| `TimelineSystem` | timelines |
| `TimeSystem` | temps de simulation |
| `EmoteSystem` / `SpraySystem` | emotes et sprays |
| `LargeGroupAudioSystem` | audio de groupes |
| `DebugDrawSystem` | debug draw |

`InitSystems` et `GetSystem<T>` sont les points d'entrée. `RGameInstance`
dispose les systèmes dans `Dispose`.

### 5.2 Cycle

```text
RGameSingleton.PlayerGameInstance = new RGameInstance(...)
  -> InitSystems()
  -> Simulation.CreateGame(...)
  -> boucle de partie (Update / LateUpdate / présentation)
  -> Dispose() à la fin ou au shutdown
```

**Prouvé** : les champs et méthodes existent et sont référencés par
`RGameSingleton`. L'ordre exact de `InitSystems` est **prouvé** par
désassemblage (`0x183DE1510`) : voir
[`../systems/fonctions/01_initsystems.md`](../systems/fonctions/01_initsystems.md).

---

## 6. Arrêt et nettoyage

| Chemin | Déclencheur | Effet |
|---|---|---|
| `SimulationShutdownEvent` | fin de partie, erreur, déconnexion | nettoyage de l'état courant et retour au menu |
| `GameServerIntegration.CleanupGameState` | fin de partie ou leave | libère la connexion et l'instance |
| `UIPostGameFlowEndSignal` | fin du débrief | quitte `RGamePostGameState` |
| `RestartFTUESignal` | redémarrage FTUE | relance le didacticiel |
| `DisconnectQuitGameSignal` | déconnexion volontaire | quitte la partie |
| `ApplicationQuit` | fermeture du client | `HandleApplicationQuit` sur les managers |

`RGameSingleton` conserve un `_essentialListener` pour que les événements de
simulation soient traités même pendant les transitions d'état.

---

## 7. Ce qui reste incertain

- Les **écrivains** de `[RGamePredictJoiningGameState+0x28]` (rejoint) et
  `+0x24` (échec) sont **prouvés** : les handlers `OnJoiningGame` /
  `OnPredictJoiningGame` de `RGameMainMenuState` (voir §3). Le **signal** qui
  les déclenche est émis par l'UI (menu) ; sa source exacte n'est pas tracée
  dans le dump IL2CPP — c'est une mesure d'exécution, pas une fonction non
  décrite.
- `RGameLegacyTutorial02State` n'a pas de champ : sa présence est un reliquat,
  son point d'entrée n'est pas atteint par la FSM actuelle (prouvé négatif :
  aucun champ dédié dans `RGameSingleton`).
- Les transitions des états de tutoriel dépendent de `ObjectiveController` et
  de `TutorialConfig`, documentés dans
  [`../ui_menus/`](../ui_menus/README.md) et
  [`../../demarrage/README_FR.md`](../../demarrage/README_FR.md).

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
