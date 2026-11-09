# 11 — Debug, outils et smoke tests

**Rôle** : documenter les outils embarqués dans le build retail : terminal de
commandes, commandes de debug (front, partie, gameplay), UI de debug, debug
draw, profiling, et les états de smoke test de la FSM.

**Preuves principales** : `CommandTerminal/CommandTerminal/*`,
`TerminalEventHandler.cs`, `FrontServerIntegration.cs`,
`GameServerIntegration.cs`, ``ServiceIntegration`3.cs``,
`DebugInventoryServiceUIController.cs`, `UI/UIDebugController.cs`,
`Systems/DebugDrawSystem.cs`, `Systems/DebugDrawingJob.cs`,
`Systems/PopupTextData.cs`, `RGame.Instrumentation/Uncapped/Instrumentation/ProfilerTimings.cs`,
`RGameInit.cs`, `RGameSingleton.cs`, adresses RVA.

**Renvois** : le terminal et les commandes de configuration sont aussi
évoqués dans [`07_options_variables_et_config.md`](07_options_variables_et_config.md) ;
les smoke tests de replay dans [`09_replay.md`](09_replay.md).

---

## 1. Le terminal

### 1.1 `Terminal` (package `CommandTerminal`)

Le terminal n'est pas dans `RGame` : c'est un composant du package
`CommandTerminal`, référencé par `RGame.dll`.

| Élément | Rôle |
|---|---|
| `Buffer` (`CommandLog`) | journal |
| `Shell` (`CommandShell`) | interpréteur |
| `History` (`CommandHistory`) | historique |
| `Autocomplete` (`CommandAutocomplete`) | autocomplétion |
| `MaxHeight` / `SmallTerminalRatio` | géométrie |
| `ToggleSpeed` | animation |
| `ToggleHotkey` / `ToggleFullHotkey` | raccourcis |
| `BufferSize` | taille du journal |
| `ConsoleFont` / `InputCaret` | rendu |
| `BackgroundColor` / `ForegroundColor` / `ShellColor` / `InputColor` / `WarningColor` / `ErrorColor` | couleurs |
| `state` (`TerminalState`) | état |
| `_toggleInput` / `_toggleFullInput` (`InputActionReference`) | entrées Input System |
| `_processUpdateHandle` | coroutine de traitement |
| `IsClosed` / `IssuedError` | état |

Le terminal est rendu en **IMGUI** (`OnGUI`) : c'est un outil de développement
laissé dans le build, pas une UI de jeu.

### 1.2 `TerminalEventHandler`

`MonoBehaviour` qui relie le terminal au jeu.

| Champ | Rôle |
|---|---|
| `_terminal` | terminal |
| `_playerInput` | entrées joueur |
| `_screenManager` | gestion d'écran |
| `_terminalWasOpen` | état précédent |
| `Init(Terminal, PlayerInputHandler, ScreenManager)` | injection |
| `LateUpdate` | ouvre/ferme et coupe les entrées de jeu quand le terminal est ouvert |

**Prouvé** : les champs et les méthodes. Le raccourci est celui de
`Terminal._toggleActiveKeyCode` (champ `Key` sérialisé du prefab) ; il n'est pas
fixé dans le code.

### 1.3 Enregistrement des commandes — **prouvé**

`CommandShell.RegisterCommands()` (`0x180853DB0`, appelée par `Terminal.Init`
`0x180857260`) parcourt les types et leurs méthodes :

```text
pour chaque methode M :
    attr = GetCustomAttribute(M, typeof(RegisterCommandAttribute))   // 0x1835C8270
    si attr == null :
        # le type est marque "FRONTCOMMAND" (litteral 0x186B51828)
        attr = new RegisterCommandAttribute(...)                    // 0x180856A40
    nom = attr.Name
    si nom est null/vide :
        nom = InferFrontCommandName(M.Name)      # 0x180855E00
        si nom == null : nom = InferCommandName(M.Name)   # 0x180855D80
    si M.ReturnType == void et M a 1 parametre CommandArg[] :
        d = Delegate.CreateDelegate(typeof(Action<CommandArg[]>), cible, M)
        AddCommand(nom, d, MinArgCount, MaxArgCount, Help, Hint, ...)  # 0x180855410
    sinon :
        clef = nom.ToUpper() ; CommandFromParamInfo(...)   # commande non invocable
```

### 1.3.1 Convention de nommage (prouvée)

| Méthode | Transformation | Nom de commande |
|---|---|---|
| `InferCommandName` (`0x180855D80`) | si `name.IndexOf("COMMAND", Ordinal) >= 0` → `name.Remove(index, 7)` | `CommandSetServerPort` → `SetServerPort` |
| `InferFrontCommandName` (`0x180855E00`) | si `name.IndexOf("FRONT", Ordinal) >= 0` → `name.Remove(index, 5)`, **sinon `null`** | `CommandFrontX` → `CommandX` |
| clé du dictionnaire | `nom.ToUpper()` (`0x18338CD20`) | insensible à la casse |

La recherche est **ordinale** (`StringComparison.Ordinal` = `1` passé à
`IndexOf`), et le retrait est **exactement** de 7 caractères (`"COMMAND"`) ou 5
(`"FRONT"`).

### 1.3.2 Commandes du jeu (prouvées par signature)

Toute méthode `void M(CommandArg[] args)` est un handler :

| Classe | Méthodes | Nom de commande (= méthode sans `COMMAND`) |
|---|---|---|
| `BattlerCommand` | `BattlerVsEnemyByRatio`, `SmokeTestBattler` | `BattlerVsEnemyByRatio`, `SmokeTestBattler` |
| `ClientDeckSelector` | `CommandLoadDeck` | `LoadDeck` |
| `FrontServerIntegration` | 26 méthodes `Command*` (`CommandDebugSetFeatureFlag`, `CommandSetPlayerName`, `CommandSetSteamAliased`, `CommandFakeTwitchDrop`, `CommandJudgePayRequest`, `CommandReportPayNotification`, …) + `FakeRandomErrors` | `DebugSetFeatureFlag`, `SetPlayerName`, … |
| `GameServerIntegration` | `CommandSetGameActionDelayWarningEnabled` | `SetGameActionDelayWarningEnabled` |
| `ServiceIntegration<T>` | `CommandSetServerAddress`, `CommandSetServerPort` | `SetServerAddress`, `SetServerPort` |

> **Plus d'inférence** : le nom n'est plus deviné — il est calculé par
> `InferCommandName` à partir du nom de méthode, et la liste des handlers est
> exhaustive (signature `(CommandArg[])`).

### 1.4 `CommandArg`

`CommandArg` est l'argument d'une commande : type (`int`, `float`, `string`,
`bool`), valeur, et helpers de conversion (`CommandArgExtensions`). Les
commandes reçoivent `CommandArg[]`.

---

## 2. Commandes de debug

### 2.1 Front (`FrontServerIntegration`)

| Commande | Effet |
|---|---|
| `CommandSetPlayerName` | change le nom |
| `CommandSetServerAddress` / `CommandSetServerPort` | change la cible |
| `CommandReconnectToService` | reconnecte |
| `CommandCheckVersion` | revérifie la version |
| `CommandGetEnvironments` | liste les environnements |
| `CommandForceMatchmakingBatch` | force un batch |
| `CommandSetSteamAliased` | mode aliasé |
| `CommandDebugSetFeatureFlag` | force un feature flag |
| `CommandDebugClearFeatureFlags` | efface les flags |
| `CommandDebugSetMatchmakingRating` / `CommandDebugClearMatchmakingRating` | rating |
| `CommandDebugSetExternalRating` | rating externe |
| `CommandDebugClearProgression` | progression |
| `CommandDebugCompleteAllQuests` / `CommandDebugForceGrantQuests` | quêtes |
| `CommandDebugForceABQuestGroup` | groupe de quêtes |
| `CommandDebugForceABBattlePassXPMultiplier` | multiplicateur BP |
| `CommandDebugForceABShowIntelBarAtStart` | barre d'intel |
| `CommandDebugForceABShowPractice` | mode practice |
| `CommandDebugForceDailyLoginRewardGrant` / `CommandDebugForceNextDailyLoginRewardGrant` | récompenses |
| `CommandDebugForceServerBasedDisconnect` | simule une déconnexion |
| `CommandDebugSetServerTimeTravel` | voyage temporel serveur |
| `CommandDebugAddJudgeTiming` | timing juge |
| `CommandDebugAddStatSource` / `CommandDebugSetStatSource` | statistiques |
| `CommandDebugClearSurveyStatus` | sondages |
| `CommandDebugResetTwitchDrops` / `CommandFakeTwitchDrop` | Twitch |
| `CommandDebugForceABPGBotDifficultyGroup` / `CommandDebugForceABPGProgressionGroup` | proving grounds |
| `CommandDebugForceABLosingBotInPGProbability` / `CommandDebugForceABLosingBotPostPGGroup` / `CommandDebugSetABTestPostGradLosingBotProb` | bots |
| `CommandDebugAddStatSource` | source de stat |
| `CommandJudgePayRequest` / `CommandReportPayNotification` | paiement |
| `CommandSendBISampleClientTelemetry` | télémétrie |
| `CommandReconcileProgression` | progression |
| `CommandCopyDeck` / `CommandLoadDeck` | decks |

Ces commandes envoient des messages `Debug*Command` au front
(`DebugCommandNotification`, `DebugCommandRequest`, `DebugCommandResponse`).

### 2.2 Partie (`GameServerIntegration`)

| Commande | Effet |
|---|---|
| `CommandReadyToPlay` | signale prêt |
| `CommandLeaveGame` | quitte |
| `CommandEndGame` | termine |
| `CommandDisconnectFromGame` | déconnecte |
| `CommandSetGameActionDelayWarningEnabled` | avertissement de délai |

### 2.3 Réseau (``ServiceIntegration`3``)

| Commande | Effet |
|---|---|
| `CommandSetServerAddress` | adresse |
| `CommandSetServerPort` | port |

Elles sont héritées par le front et le game, donc disponibles sur les deux
connexions.

### 2.4 Gameplay

Les commandes de gameplay sont des `ICommand` sérialisées en `InputAction` et
envoyées à la simulation :

| Commande | Champs |
|---|---|
| `DebugAddResourceCommand` | `_armyId`, `_resourcePrimary`, `_resourceSecondary` |
| `DebugKillUnitsCommand` | `_units` |
| `DebugKillAllCombatUnitCommand` | — |
| `DebugModifyDamageCommand` | `_enableDamage` |
| `DebugModifyFogOfWarCommand` | activation |
| `DebugModifyPlayerControlCommand` | contrôle |
| `DebugTeleportCommand` | `_units`, `_x`, `_y`, `_z` |
| `DebugChangeArmyCommand` | armée |
| `DebugUpdateGameConfigCommand` | config |
| `AIDebugCommand` | IA |

Elles passent par `GameServerIntegration.EnqueueInputCommand` et sont donc
enregistrées dans le replay comme n'importe quelle action.

---

## 3. UI de debug

### 3.1 `UIDebugController`

`MonoBehaviour` **vide** dans le dump : aucun champ, aucune méthode. C'est un
marqueur ou un composant dont le contenu a été vidé avant compilation. Il ne
faut pas en déduire une fonctionnalité.

### 3.2 `DebugInventoryServiceUIController`

Panneau de debug de l'inventaire Steam.

| Champ | Rôle |
|---|---|
| `_generateItems` / `_craftItem` / `_giveAll` | actions |
| `_consumeItems` / `_consumeAll` | consommation |
| `_forceRefresh` | rafraîchissement |
| `_purchaseItems` | achat |
| `_steamGenerate` / `_steamGenerateContinuation` | génération Steam |
| `_isSubscribed` / `_autoDuplicateProtection` / `_generateAutomatically` | toggles |
| `_generateItemsInputField` / `_consumeItemsInputField` / `_generatorInputField` / `_entitlementConfigFilterInputField` | saisies |
| `_entitlementConfigSelectorDropdown` / `_currentItemsDropdown` / `_generatorDropdown` | sélecteurs |
| `_scrollRect` / `_scrollableTextArea` | log |
| `_entitlementConfigSelectorDropdownValueToItemDefId` / `_currentItemsDropdownValueToItemId` / `_generatorDropdownValueToItemDefId` | correspondances |
| `_disabledWhenInventoryOutOfDate` | contrôles désactivés |
| `_steamGeneratorContext` | contexte de génération |

Méthodes : `LoadEntitlementConfigs`, `LoadGenerators`, `LoadSteamInventory`,
`OnGenerateItemsClicked`, `OnCraftItemClicked`, `OnConsumeItemsClicked`,
`OnConsumeAllClicked`, `OnForceRefreshClicked`, `OnPurchaseItemsClicked`,
`OnSteamGenerateClicked`, `OnCraftItemsResponse`,
`OnDuplicatesToCurrencyResponse`, `OnAutoDuplicateProtectionChanged`,
`OnEntitlementConfigFilterInputChanged`, `GetSelectedEntitlement`.

C'est un outil de test d'inventaire, pas une fonctionnalité joueur.

---

## 4. Debug draw

### 4.1 `DebugDrawSystem`

Système de gameplay (`IGameplaySystem`, `IJobUpdate`) qui dessine des formes et
des textes de debug dans le monde.

| Champ | Rôle |
|---|---|
| `_popupTextData` (`PopupTextData`) | textes flottants |
| `RequestPopupText(DebugDrawPopupTextSignal)` | ajoute un texte |
| `DebugDrawPopupText()` | dessine |
| `UpdateSteps(int, int)` | job |
| `MaxSteps` | limite |
| `Reset(ResetMode)` | remise à zéro |
| `Dispose()` | libération |

Adresses : constructeur `0x3C1A110`, `Dispose` `0x3C1A320`, `Reset`
`0x3C1A3E0`, `DebugDrawPopupText` `0x3C1A430`, `RequestPopupText`
`0x3C1A870`.

### 4.2 `PopupTextData`

| Champ | Rôle |
|---|---|
| `BufferSize` | `2000` |
| `Text` (`NativeArray<FixedString32Bytes>`) | textes |
| `StartPos` (`NativeArray<Vector3>`) | positions |
| `Color` (`NativeArray<Color>`) | couleurs |
| `ExpireTime` (`NativeArray<float>`) | expiration |
| `BufferIndex` / `LastFinishedIndex` | curseurs |

### 4.3 `DebugDrawingJob`

`IJob` Burst qui émet les commandes de dessin :

| Champ | Rôle |
|---|---|
| `Builder` (`CommandBuilder`) | commandes |
| `PayLoad0` / `PayLoad1` (`NativeArray<float3>`) | géométrie |
| `Color` | couleurs |
| `ShapeType` | type de forme |
| `Text` (`FixedString128Bytes`) | texte |
| `ExpireTime` | expiration |
| `TimeNow` / `Label` / `LineWidth` | rendu |
| `ActiveLabels` / `BatchDone` | état |
| `PerspectiveFlipped` | caméra |

`Execute()` émet les commandes, `IsCommandComplete(int)` teste la fin.

### 4.4 `DebugDrawPopupTextSignal`

Signal qui porte un texte, une position de départ et une couleur. Il est posté
par les systèmes et consommé par `DebugDrawSystem`.

---

## 5. Profiling

### 5.1 `ProfilerTimings`

`RGame.Instrumentation` porte `ProfilerTimings`.

| Champ | Rôle |
|---|---|
| `DefaultDataCapacity` | `150` |
| `_refCount` | références |
| `_key` (`PerformanceDataKey`) | catégorie + nom |
| `_currentValue` | valeur courante |
| `_data` (`RingBuffer<float>`) | historique |
| `_globalMinMaxValue` / `_nextMinMaxValue` / `_minMaxFilter` | bornes |
| `_globalFrameCount` / `_globalAccumulatedValue` / `_prevAccumulatedValue` | agrégats |
| `_metricRecorder` (`ProfilerRecorder`) | recorder Unity |
| `_useRecorderCurrentOverLastValue` | mode |
| `_isInDetailedTracking` | détail |
| `_localFrameCount` / `_localAccumulatedValue` | agrégats locaux |
| `_slowestFrames` (`PriorityQueue<float, float>`) | frames lentes |

| Méthode | Rôle |
|---|---|
| `AddMarker(ProfilerCategory, string)` | déclare un marqueur |
| `ClearMarkers()` | efface |
| `EnumerateProfilerStats()` | énumère |
| `GetLatestMarkerValue(PerformanceDataKey)` | valeur |
| `GetLatestMarkerValuesCsv()` | export CSV |
| `GetMarkerStatNames()` | noms |

Groupes requis : `RuntimeRequiredGroups`, `RequiredDynamicResolutionStats`,
`RequiredKnownStatGroupKeys`, `ExpectedStatsAtOnce = 20`,
`MinMaxAllowedGpuTiming_ms`.

### 5.2 `DebugInfoUpdate`

`DebugInfoUpdate` reçoit un `DebugInfoUpdateNotification` du front :

| Champ | Rôle |
|---|---|
| `GameInstanceList` | parties |
| `OnlinePlayers` | joueurs |
| `QueueStates` | files |
| `NumberConnectedClients` | clients |
| `ServerTimeTravel` | temps serveur |

C'est un outil d'observation, pas un système de jeu.

### 5.3 `DebugClientStatTracker`

Moyenneur utilisé par `TelemetryDataProvider` pour les FPS et le RTT (voir
[`10_plateforme_audio_et_telemetrie.md`](10_plateforme_audio_et_telemetrie.md)).

### 5.4 `FuzzyLogicAI.Debug`

`Uncapped/FuzzyLogicAI/Debug` (14 fichiers) expose des structures de debug
pour l'IA floue : `AIArmyDebug`, `FuzzyDebug<T1,T2>`, `RuleInfoDebug`,
`OutputInfoDebug`, `RuleSetDebug`, `RuleNameCollection*`. Ces types ne sont
pas des outils UI : ils servent à inspecter les règles de `fuzzylogicai.dll`.

---

## 6. Smoke tests

### 6.1 Variables

| Variable | Offset dans `VariableRegister` | Rôle |
|---|---:|---|
| `SmokeTimeoutSec` | `0x278` | timeout global |
| `ReplayFiles` | `0x280` | fichiers de replay |
| `ReplayStartFrame` | `0x288` | frame de début |
| `ReplayEndFrame` | `0x290` | frame de fin |
| `ReplaySmokeTest` | `0x298` | mode replay |
| `AISmokeTest` | `0x2A0` | mode IA |
| `PerfTest` | `0x2A8` | test de performance |
| `ProfilingOutput` | `0x2B0` | sortie de profiling |
| `ProfileMarkersInFile` | `0x2B8` | marqueurs |
| `PlayModeTest` | `0x2C0` | play mode |
| `DPSTest` | `0x2C8` | test de DPS |

**Prouvé** : ces variables sont lues par les états de smoke test et par la
coroutine `RunSmokeTestReplayUpdate` (voir [`09_replay.md`](09_replay.md) §6).

**Arguments CLI (prouvés)** : les littéraux exacts sont dans
`Battle Aces_Data/il2cpp_data/Metadata/global-metadata.dat` (offsets
717 700–718 000) :

```text
"Invalid command line argument: '-replaystartframe {0}'. Value must be a non-negative integer."
"Invalid command line argument: '-replayendframe {0}'. Value must be a non-negative integer."
"Invalid command line argument: '-replayendframe {0}'. Value should be less than {1}"
"Invalid command line arguments: '-replaystartframe {0} > -replayendframe {1}'."
```

⇒ les deux seuls arguments sont `-replaystartframe <n>` et
`-replayendframe <n>` (entiers >= 0, cohérents entre eux).

**Négatif prouvé** : aucune forme `-replayfiles`, `-replaysmoketest`,
`-aismoketest`, `-perftest`, `-playmodetest`, `-dpstest`, `-screenflags`,
`-profilemarkers` n'existe dans `GameAssembly.dll` ni dans `global-metadata.dat`
(0 occurrence). Ces variables sont alimentées par le système ReaderWriter de
configuration (champs `SmokeTestReaderWriterType` / `ScreenReaderWriterType`
de la classe `RGameInit`), pas par la ligne de commande.

### 6.2 `RGameInit.SmokeTestTimeout`

`RGameInit` porte :

| Élément | Rôle |
|---|---|
| `_smokeTestTimeout` (`CoroutineHandle`, offset `0x60`) | coroutine de timeout |
| `SmokeTestTimeout()` (`0x3DFD390`) | coupe un smoke test bloqué |
| `SmokeTestErrorHandling(string, string, LogType)` (`0x3DFD3D0`) | capture les erreurs |
| `SmokeTestLogWriter` (statique) | journal |
| `InitializationStopwatch` / `StopwatchStartContext` / `LaunchesInDomain` | mesure |

Le journal de smoke test est écrit dans un `StreamWriter` statique. C'est le
seul mécanisme de sortie exploitable sans UI.

### 6.3 `RGameReplaySmokeTestState`

| Élément | Valeur |
|---|---|
| Champ | `_rgameReplaySmokeTestState` (`0x310`) |
| `TransitionIn` | `0x3DF4BD0` |
| `Update` | `0x3DF4F40` |
| Champ d'état | `_smokeTestHandle` (`CoroutineHandle`, `0x20`) |

`TransitionIn` appelle
`Directory.GetFiles(Path.Combine(Application.streamingAssetsPath, "SmokeTestReplay"), "*.rep")`,
journalise `Starting replay smoke test number of files: {0}`, puis lance
`RunCoroutine(RunSmokeTestReplayUpdate(files))`. Si `PerfTest` (`0x2A8`) est
vrai, il s'abonne en plus à `GamePresentationStartedEvent`. `Update` se
réduit à `return !IsRunning(_smokeTestHandle)`.

Le build retail `37822` contient un `.rep` dans
`StreamingAssets/SmokeTestReplay/`, donc ce chemin est exécutable sans
préparer de fichier.

### 6.4 `RGameReplayFileState`

| Élément | Valeur |
|---|---|
| Champ | `_rgameReplayFileState` (`0x308`) |
| `TransitionIn` | `0x3DF48B0` |
| `Update` | `0x3DF4B10` |
| Champ d'état | `_smokeTestHandle` (`0x20`) |

`TransitionIn` lit `ReplayFiles` (`VariableRegister+0x280`) comme un
`String[]`, combine chaque entrée avec `Application.streamingAssetsPath` via
`Path.Combine`, puis lance la même coroutine. `Update` se réduit à
`return !IsRunning(_smokeTestHandle)`.

### 6.5 `RGameSingleton.RunSmokeTestReplayUpdate`

`RGameSingleton` porte une coroutine
`RunSmokeTestReplayUpdate(string[] replayFiles)` (`0x3DEA020`), dont le corps
est dans `<RunSmokeTestReplayUpdate>d__332.MoveNext` (`0x3DF8D30`). Elle a
**deux appelants prouvés** : `RGameReplayFileState.TransitionIn` et
`RGameReplaySmokeTestState.TransitionIn`.

Séquence :

- tableau vide → `Application.Quit(2)` ;
- `_forceCrashGame` (`0xC8`) → `throw new Exception("Force Crash for testing what happen when crash")` ;
- par fichier : log `Load replay: `, `FileStream`, `Replay.LoadFromStream`,
  lecture de `ReplayStartFrame` / `ReplayEndFrame`, `ShouldCapture` ;
- si capture : CSV `replay_markers_{0:yyyyMMdd_HHmmss}.csv`, vitesse 1×,
  `Pause`, `Seek`, marqueurs optionnels, une ligne par frame Unity, fin à
  `CurrentFrame == endFrame` ou si la FSM de replay quitte l'inactivité ;
- sinon : `PlaybackSpeed = ProfilingOutput ? 1.0f : 16.0f`, `Play`, boucle
  jusqu'à `CurrentFrame == endFrame`, puis `Completed replay: `.

**Prouvé** : la coroutine, ses deux appelants et toute la séquence ci-dessus.
Le détail des bornes est dans [`09_replay.md`](09_replay.md) §6.3–6.4.

### 6.6 `RGameAiSmokeTestState`

| Élément | Valeur |
|---|---|
| Champ | `_rgameAiSmokeTestState` (`0x318`) |
| `TransitionIn` | `0x3DF5000` |
| `Update` | `0x3DF5790` |
| `_smokeTestHandle` | `0x20` |
| `_aISmokeTestStepTimeout` | `0x24` |
| `GetTargetEnvironmentAISmokeTest` | `0x3DF50E0` |
| `GetGameModes` | `0x3DF5610` |
| `RunAISmokeTestUpdate` | `0x3DF56F0` |
| `AISmokeTestTimeout` | `0x3DF5570` |

Le déroulé (d'après la state machine `RunAISmokeTestUpdate`) :

```text
GetGameModes()                 -> GameModeConfig[]
GetTargetEnvironmentAISmokeTest()
pour chaque mode :
  créer une partie IA hôte (hostAI)
  charger la carte (currentMapMeta)
  lancer une IA joignante (joiningAI)
  centrer la caméra
  attendre la fin ou le timeout
```

Champs de la state machine : `gameModes`, `gameModeCount`,
`smokeTestModeIndex`, `gameModeConfig`, `centerCamera`, `playerIndex`,
`hostAI`, `currentMapMeta`, `joiningAI`.

**Prouvé** : les méthodes, les champs et l'ordre des étapes tel qu'il ressort
des display classes. **Limite (méthode)** : les conditions exactes de succès
(assertions natives) ne sont pas toutes lisibles.

---

## 7. Ce qui reste inutilisable ou incertain en retail

| Outil | État | Raison |
|---|---|---|
| `ReplayFiles` / `ReplaySmokeTest` | **prouvé** | lus par la FSM ; **aucun** argument CLI `-replayfiles`/`-replaysmoketest` (0 littéral dans `GameAssembly.dll` **et** `global-metadata.dat`) : ils viennent du ReaderWriter de configuration |
| `RunSmokeTestReplayUpdate` | **prouvé** | deux appelants : états replay fichier et smoke test |
| `UIDebugController` | vide | aucun contenu compilé |
| terminal | présent | accessible seulement si le hotkey est connu |
| `DebugInventoryServiceUIController` | présent | nécessite un prefab de debug |
| smoke tests | présents et déclenchables | dépendent des variables de lancement |
| `ProfilerTimings` | présent | sortie CSV seulement |

---

## 8. Limites

- L'enregistrement des commandes est **prouvé** (§1.3) : `CommandShell.RegisterCommands`
  `0x180853DB0`, `InferCommandName` `0x180855D80`.
- Les hotkeys du terminal sont des `Key` sérialisés (`m_toggleActiveKeyCode`,
  `m_toggleModeKeyCode`) : ils se lisent dans le prefab, pas dans le code.
- Le panneau `DebugInventoryServiceUIController` n'a de sens qu'avec un prefab
  qui l'instancie ; il n'est pas dans le flux normal.
- `UIDebugController` est vide : ne pas lui prêter de fonctionnalité.
- Les smoke tests sont des états de FSM, pas des scripts autonomes ; ils
  dépendent du lanceur (options, environnement, front).
- Arguments CLI de replay (**prouvés** dans `global-metadata.dat`, offsets
  717 700 – 718 000) : `-replaystartframe <n>` et `-replayendframe <n>`
  (entiers >= 0 ; `-replayendframe` < une borne ; `-replaystartframe >
  -replayendframe` est refusé). Voir §6.1.
- Aucun résultat de smoke test n'est archivé dans le dépôt.

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
