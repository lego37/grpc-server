# 09 — Replay

**Rôle** : décrire la partie **managée** du système de replay : la classe
`Uncapped.Replay`, sa machine à états, son API, son intégration au serveur de
partie et son overlay `UIInGameReplayController`.

**Renvoi essentiel** : le **format** `.rep`, la création du fichier, le
stockage, la chaîne de décodage et les observations retail sont documentés
dans [`../HDRP/10_replays.md`](../HDRP/10_replays.md). Cette fiche ne les
répète pas ; elle décrit le code `RGame` qui les met en oeuvre.

**Preuves principales** : `Replay.cs`, `ReplayFrameAllocator.cs`,
`UIInGameReplayController.cs`, `RGameSingleton.cs` (états replay),
`GameServerIntegration.cs`, `GamePb/Replay.cs`, adresses RVA de
`serveur/analysis/names_index.tsv`.

---

## 1. Deux types `Replay`

Ne pas confondre :

| Type | Namespace | Rôle |
|---|---|---|
| `Replay` | `GamePb` | message protobuf : `GameData` + `repeated InputActions` |
| `Replay` | `Uncapped` | lecteur/écrivain managé, FSM de playback |

Le premier est généré, sans logique. Le second est le sujet de cette fiche.

---

## 2. La classe `Uncapped.Replay`

### 2.1 Champs

| Champ | Offset | Rôle |
|---|---:|---|
| `_autoSave` | `0x10` | autosave activé |
| `_simulation` | `0x18` | simulation utilisée pour rejouer |
| `_signalRouter` | `0x20` | bus de signaux |
| `_serviceManager` | `0x28` | services (front/game) |
| `_mapManager` | `0x30` | carte |
| `_spectatorPlaybackSettings` | `0x38` | vitesses et pitch de lecture |
| `_gameData` | `0x40` | `GameData` du replay |
| `_playerHandle` | `0x48` | joueur local |
| `_timeProcessedCurrentFrame` | `0x50` | temps accumulé sur la frame |
| `_replayInputActions` | `0x58` | liste des `InputActions` enregistrées |
| `_hasPrerecordedInputActions` | `0x60` | mode « fichier » vs «live» |
| `_initialSpectatorArmyId` | `0x64` | armée observée au départ |
| `_isCustomGame` | `0x68` | partie custom |
| `_replayLockStepMode` | `0x69` | lecture lockstep |
| `_playbackSpeed` | `0x74` | vitesse courante |
| `_replayRunner` (`FSM<Replay>`) | `0x78` | machine à états de lecture |
| `_playState` | `0x80` | `PlayReplayState` |
| `_seekingLiveState` | `0x88` | `SeekingLiveReplayState` |
| `_readyingState` | `0x90` | `ReadyReplayState` |
| `_seekingState` | `0x98` | `SeekReplayState` |

Constantes :

| Constante | Valeur |
|---|---:|
| `ReplayFolder` | `"AutoSaveReplays"` |
| `MaxAutoSaveReplays` | `100` |
| `ReplayFrameAllocator.ReservedFrameSize` | `32768` |

### 2.2 Propriétés publiques

`IsAvailable`, `IsInActiveFrames`, `IsReadying`, `IsSeeking`,
`IsSeekingLive`, `IsPaused`, `IsSpectating`, `AllowSpectateAll`,
`CurrentFrame`, `LastFrame`, `FrameCount`, `PlaybackSpeed`,
`RecordedSimTickRate`, `ScaledPlaybackTimeStepSeconds`,
`UnscaledPlaybackTimeStepSeconds`.

Ces propriétés sont les seules que l'UI et `GameServerIntegration` consultent :
elles résument l'état de la FSM sans exposer les états internes.

### 2.3 API

| Méthode | Adresse | Rôle |
|---|---:|---|
| `Init(IGameDependenciesProvider)` | `0x3DDBC80` | récupère simulation, signaux, services, carte, réglages |
| `Load(GameData, ProfileData, PlayerHandle, bool, IList<InputActions>)` | `0x3DDBF50` | charge un replay (live ou fichier) |
| `LoadFromStream(Stream)` | `0x3DDD390` | décode un `.rep` |
| `LoadReplayFromFile(string)` | `0x3DDDAB0` | ouvre un fichier et appelle `LoadFromStream` |
| `WriteToStream(Stream)` | `0x3DDD5B0` | encode en `.rep` |
| `SaveReplayFile(string)` | `0x3DDE500` | écrit un fichier |
| `AutoSaveReplay(string)` | `0x3DDDC10` | écrit dans `AutoSaveReplays`, purge au-delà de 100 |
| `AddReplayInputActions(InputActions)` | `0x3DDC660` | ajoute une frame pendant une partie |
| `Play()` / `Play(float)` | `0x3DDCB70` / `0x3DDCB80` | démarre la lecture |
| `Pause()` | `0x3DDCF50` | met en pause |
| `Seek(int)` | `0x3DDCE00` | saute à une frame |
| `StepForward()` / `StepBackward()` | `0x3DDCED0` / `0x3DDCF10` | avance/recule d'une frame |
| `GoLive()` | `0x3DDCD80` | rejoint le direct |
| `BeginSpectate()` | `0x3DDCCB0` | passe en mode spectateur |
| `CreateReplayGame()` | `0x3DDC960` | crée la simulation de replay |
| `CreateSpectatorGame()` | `0x3DDCA20` | crée la simulation de spectateur |
| `Reset()` | `0x3DDCAD0` | remet le lecteur à zéro |
| `ChangeState(FSMState<Replay>)` | `0x3DDCFF0` | transition explicite |
| `UpdateReplayRunner()` | `0x3DDD190` | pompe la FSM |
| `StepTo(int)` | `0x3DDD1C0` | avance jusqu'à une frame |
| `LockStepAdvanceFrame()` | `0x3DDD2E0` | avance lockstep |
| `GenerateCrashMetadata()` | `0x3DDE6D0` | contexte de crash pour Bugsnag |

**Prouvé** : signatures et adresses. **Corps prouvés** : voir
[`fonctions/07_replay.md`](fonctions/07_replay.md) (désassemblage annoté de
`Load`, `Play`, `Seek`, `StepTo`, `LoadFromStream`, `WriteToStream`,
`AutoSaveReplay`, `SaveReplayFile`, `AddReplayInputActions`, `ChangeState`,
`LockStepAdvanceFrame`, `GenerateCrashMetadata`).

---

## 3. La FSM de lecture

`Replay` possède une `FSM<Replay>` (`_replayRunner`, offset `0x78`) et quatre
états imbriqués.

| État | Rôle | Méthodes (adresse) |
|---|---|---|
| `ReadyReplayState` | prépare la simulation avant lecture | `Update` `0x3DDEF40` |
| `PlayReplayState` | lit les frames à la vitesse courante | `TransitionIn` `0x3DDF310`, `Update` `0x3DDF3C0` |
| `SeekingLiveReplayState` | rattrape le direct | `TransitionIn` `0x3DDF0C0`, `Update` `0x3DDF170`, `TransitionOut` `0x3DDF250` |
| `SeekReplayState` | saut vers une frame | `Update` `0x3DDF5A0`, `SeekTo`, `PauseAfterSeek` |

```text
ReadyReplayState
  ├─> PlayReplayState          (lecture normale)
  │     ├─> SeekReplayState    (Seek / Step)
  │     └─> SeekingLiveReplayState (GoLive)
  ├─> SeekingLiveReplayState   (spectateur en retard)
  └─> SeekReplayState          (saut initial)
```

**Prouvé (corps désassemblés)** :

- `PlayReplayState.Update` (`0x3DDF3C0`) → `StepTo(frame)` (`0x3DDD1C0`) puis
  `LockStepAdvanceFrame()` (`0x3DDD2E0`) → `Simulation.PushSimMessage(inputs)`.
- `SeekReplayState.Update` (`0x3DDF5A0`) → `StepTo(frame)` puis
  `LockStepAdvanceFrame()`.
- `SeekingLiveReplayState.Update` (`0x3DDF170`) → `StepTo(frame)` seulement.
- `Play(speed)` (`0x3DDCB80`), `Seek` (`0x3DDCE00`), `GoLive` (`0x3DDCD80`),
  `BeginSpectate` (`0x3DDCCB0`) → `ChangeState(<état>)`.
- `ChangeState` (`0x3DDCFF0`) bascule la `FSM<Replay>` et vérifie
  `HasActiveGameConnectionInfo()`.

L'ordre `ReadyReplayState → PlayReplayState → (Seek|SeekingLive)` est donc
**prouvé** par les `ChangeState` et les `Update`.

### 3.1 `ReadyReplayState`

C'est l'état qui **crée la simulation de replay**. Le chemin est prouvé par
désassemblage : `ReadyReplayState.Update` (`0x3DDF040`) appelle
`Simulation.CreateGame(_gameData, ..., recordFrames: true)` à
`0x3DDF07D` (voir [`../HDRP/10_replays.md`](../HDRP/10_replays.md) et
[`../HDRP/09_etat_et_limites.md`](../HDRP/09_etat_et_limites.md)).

`Replay` porte aussi `CreateReplayGame` (`0x3DDC960`) et
`CreateSpectatorGame` (`0x3DDCA20`) : leurs corps appellent
`Simulation.CreateGame(_gameData, callback, recordFrames: false)`. Le chemin
spectateur passe en plus par `BeginSpectate` (`0x3DDCCB0`) :
`CreateGame` → `Play(speed)` → `GoLive()`.

### 3.2 `PlayReplayState`

`TransitionIn` (`0x3DDF310`) initialise le pointeur de frame et le timer ;
`Update` (`0x3DDF3C0`) avance de
`1 / RecordedSimTickRate / PlaybackSpeed` par frame et appelle `StepTo`
(`0x3DDD1C0`), qui pousse la frame via `Simulation.PresentRecordedFrame`.
`RecordedSimTickRate = 20` et `PlaybackSpeed = 1` par défaut (`Reset`,
`0x3DDCAD0`).

### 3.3 `SeekingLiveReplayState`

Utilisé quand le lecteur est un spectateur en retard sur le direct :
`TransitionIn` entre en mode rattrapage, `Update` avance plus vite que la
vitesse normale, `TransitionOut` restaure la vitesse. `IsSeekingLive` expose
cet état.

### 3.4 `SeekReplayState`

Porte `SeekTo` (frame cible) et `PauseAfterSeek` (rester en pause après le
saut). `Seek(int)` borne la cible à `1..FrameCount-1` et passe par cet état.
`StepForward` / `StepBackward` font `Pause` puis `Seek(CurrentFrame ± 1)`
(voir [`../HDRP/10_replays.md`](../HDRP/10_replays.md)).

### 3.5 Vitesse de lecture

`SpectatorPlaybackSettings` borne la vitesse :

| Champ | Rôle |
|---|---|
| `MinPlaybackSpeed` / `MaxPlaybackSpeed` | bornes |
| `SfxPitchPlayback` | pitch des SFX |
| `MusicPitchPlayback` | pitch de la musique |
| `AnimationPlaybackSpeed` | vitesse des animations |
| `VfxPlaybackSpeed` | vitesse des VFX |
| `ReplayDistortion` | distorsion visuelle |

`PlaybackSpeed` est appliqué à `ScaledPlaybackTimeStepSeconds` ;
`UnscaledPlaybackTimeStepSeconds` donne le pas de base.

---

## 4. `ReplayFrameAllocator`

Le lecteur ne garde pas les frames dans des tableaux managés : il alloue des
pages natives.

| Champ / méthode | Rôle |
|---|---|
| `NativeByteArrayAllocator _allocator` | allocation native |
| `List<NativeSlice<byte>> _frames` | pages allouées |
| `LinkedList<PagedAllocator> _allocators` | pages de 32 Ko |
| `AllocateNext(int frameSize)` | alloue une frame |
| `Item[int frame]` | accès à une frame |
| `Clear()` / `Dispose()` | libération |
| `FrameCount` | nombre de frames |

Chaque page réserve `ReservedFrameSize = 32768` octets. C'est cohérent avec
un replay lockstep où chaque frame porte un bloc d'inputs et un bloc de
labels.

**Comportement prouvé** :

- `PagedAllocator(int)` (`0x3DE0C30`) → `AllocBuffer(size)`.
- `get_Item(frame)` (`0x3DE0DA0`) vérifie `frame < FrameCount` ; sinon
  `IndexOutOfRangeException("Frame at index {0} has not been recorded yet - use {1} before trying to access a frame. ({2} = {3})")`.
- `AllocateNext(size)` (`0x3DE0FF0`) rend une `NativeSlice<byte>` ;
  `CanAllocate` (`0x3DE0FC0`) teste la capacité ; `Clear` (`0x3DE11D0`) /
  `Dispose` (`0x3DE1110`) libèrent.
- `ReplayFrameAllocator.Dispose` (`0x3DE0320`) → `DumpToDebugLog()` puis
  `PagedAllocator.Dispose()`.

Réimplémentation : un allocateur de pages de 32 Ko, une `List<NativeSlice<byte>>`
indexée par frame ; `get_Item` doit refuser une frame non encore allouée.

---

## 5. Intégration côté serveur de partie

`GameServerIntegration` possède le replay et l'alimente.

| Méthode | Adresse | Rôle |
|---|---:|---|
| `ProcessInputActions(InputActions, bool)` | `0x3E52D30` | traite une frame et l'ajoute au replay |
| `AutoSaveReplay()` | `0x3E4FE70` | déclenche l'autosave |
| `IsReplayActive()` | `0x3E4FDD0` | replay en cours |
| `IsReplayAvailable()` | `0x3E4FD70` | replay disponible |
| `IsReplayInActiveFrames()` | `0x3E4FD90` | la frame courante est dans les frames enregistrées |

```text
partie vivante
  GameServerIntegration.ProcessInputActions(frame, ...)
    -> Replay.AddReplayInputActions(frame)
  fin de partie / quit
    -> GameServerIntegration.AutoSaveReplay()
    -> Replay.AutoSaveReplay(nom)
```

**Prouvé** : les méthodes, leurs adresses et les moments d'appel.
`GameServerIntegration.AutoSaveReplay` (`0x3E4FE70`) est appelé par
`ProcessJoinedGame` (`0x3E506B0`), `CleanupGameState` (`0x3E51BA0`) et
`GameServerIntegration.HandleApplicationQuit` (`0x3E4F920`). `Replay.AutoSaveReplay`
(`0x3DDDC10`) construit le nom (`-vs-`, `-build-`), crée `AutoSaveReplays`,
purge au-delà de 100, puis `SaveReplayFile` (`0x3DDE500`). Voir
[`../HDRP/10_replays.md`](../HDRP/10_replays.md).

---

## 6. États de la FSM principale

Deux états de `RGameSingleton` concernent le replay :

| État | Champ | `TransitionIn` | `Update` |
|---|---|---:|---:|
| `RGameReplayFileState` | `0x308` | `0x3DF48B0` | `0x3DF4B10` |
| `RGameReplaySmokeTestState` | `0x310` | `0x3DF4BD0` | `0x3DF4F40` |

Ces deux états ne sont **pas inertes** : leur code est prouvé par
désassemblage, et `RGameInitialState.Update` les sélectionne explicitement.
La correspondance argument → variable est **prouvée** (littéraux
`global-metadata.dat` + `ParseAliases` case-sensitive, voir §6.5).

### 6.1 `RGameReplayFileState`

- champ `_smokeTestHandle` (`CoroutineHandle`, offset `0x20`) ;
- `TransitionIn` (`0x3DF48B0`) lit `ReplayFiles` (`VariableRegister+0x280`)
  comme un `String[]`. Chaque entrée est combinée avec
  `Application.streamingAssetsPath` via `Path.Combine`, puis passée à
  `RunSmokeTestReplayUpdate` ;
- `Update` (`0x3DF4B10`) se réduit à
  `return !IsRunning(_smokeTestHandle)` : l'état reste actif tant que la
  coroutine tourne.

**Prouvé** : la lecture du tableau, le `Path.Combine`, l'appel à la coroutine,
et le nom d'argument (`--ReplayFiles`, littéral metadata 13952, casse exacte).

### 6.2 `RGameReplaySmokeTestState`

- `TransitionIn` (`0x3DF4BD0`) appelle
  `Directory.GetFiles(Path.Combine(Application.streamingAssetsPath, "SmokeTestReplay"), "*.rep")`,
  journalise `Starting replay smoke test number of files: {0}`, puis lance
  `RunCoroutine(RunSmokeTestReplayUpdate(files))` ; le handle est stocké en
  `state+0x20` ;
- si `PerfTest` (`0x2A8`) est vrai, l'état s'abonne en plus à
  `GamePresentationStartedEvent` ;
- `Update` (`0x3DF4F40`) se réduit à `return !IsRunning(_smokeTestHandle)`.

Le build retail `37822` livré contient bien un fichier dans
`StreamingAssets/SmokeTestReplay/` (voir
[`../HDRP/10_replays.md`](../HDRP/10_replays.md)), donc ce chemin peut
s'exécuter tel quel.

### 6.3 `RunSmokeTestReplayUpdate` : la coroutine de lecture

`RGameSingleton.RunSmokeTestReplayUpdate(string[])` (`0x3DEA020`) a son corps
dans `<RunSmokeTestReplayUpdate>d__332.MoveNext` (`0x3DF8D30`). Séquence
prouvée :

1. si le tableau de fichiers est vide → `Application.Quit(2)` ;
2. si `_forceCrashGame` (`VariableRegister+0xC8`) est vrai →
   `throw new Exception("Force Crash for testing what happen when crash")` ;
3. pour chaque fichier : log `Load replay: ` + chemin, ouverture d'un
   `FileStream`, `Replay.LoadFromStream`, lecture de `ReplayStartFrame`
   (`0x288`) et `ReplayEndFrame` (`0x290`), mémorisation de `endFrame` en
   `state+0x48`, puis appel de `ShouldCapture(startFrame, endFrame)` ;
4. deux chemins selon le retour de `ShouldCapture`.

**Chemin « capture » (`ShouldCapture == true`)** :

- crée `replay_markers_{0:yyyyMMdd_HHmmss}.csv` dans
  `Path.GetDirectoryName(Application.consoleLogPath)` et journalise
  `Marker data will be saved to '<path>'.` ;
- si `endFrame == -1`, le remplace par `Replay.FrameCount` (`Replay+0x6C`) ;
- force `PlaybackSpeed = 1`, `Pause()`, puis
  `Seek(startFrame == -1 ? 0 : startFrame)` ;
- si `ProfileMarkersInFile` (`0x2B8`) est non vide, recharge les marqueurs
  avec `ReadMarkersFromCsv` puis `SetMarkers` ;
- écrit l'en-tête
  `RenderedFrameCount,FrameCount,SimFrameCount,` + `string.Join(",", GetMarkerStatNames())` ;
- attend que la FSM de replay (`Replay+0x78`) soit inactive, journalise
  `Start capturing at frame: {0}`, puis `Play(Replay.PlaybackSpeed)` et
  `Simulation.SpectatorPlayerViewEnabled = true` ;
- à chaque frame Unity, écrit une ligne `"{0},{1},{2},{3}"` avec
  `Time.frameCount`, `Replay.FrameCount`, `Replay.CurrentFrame`
  (`Replay+0x18` = `Simulation`, puis `Simulation+0xAC`) et le CSV des
  marqueurs (`GetLatestMarkerValuesCsv`) ;
- s'arrête quand `Replay.CurrentFrame == endFrame` **ou** quand la FSM de
  replay devient active (un `Seek` ou une navigation interrompt la capture) ;
  journalise alors `End capturing at frame: {0}`, vide le writer et journalise
  `Completed replay: `.

**Chemin « lecture simple » (`ShouldCapture == false`)** :

- `endFrame = Replay.FrameCount` ;
- `PlaybackSpeed = ProfilingOutput ? 1.0f : 16.0f` (constantes lues dans
  `.rdata`), puis `Play(Replay.PlaybackSpeed)` ;
- `Simulation.SpectatorPlayerViewEnabled = true` ;
- boucle jusqu'à `Replay.CurrentFrame == endFrame`, puis
  `Completed replay: `.

**Prouvé** : toute la séquence ci-dessus, y compris les deux vitesses
(1× en capture, 16× en lecture simple, 1× si `ProfilingOutput`) et le nom
d'argument (`--ReplayFiles` / `--ReplaySmokeTest` / `--ReplayStartFrame` /
`--ReplayEndFrame`, casse exacte).

### 6.4 `ShouldCapture` : validation des bornes

`RGameSingleton.ShouldCapture(int startFrame, int endFrame)` (`0x3DEA120`)
valide les deux bornes avant toute lecture :

| Cas | Résultat |
|---|---|
| `startFrame` ou `endFrame < -1` | erreur `Invalid command line argument: '-replaystartframe {0}'. Value must be a non-negative integer.` (respectivement `-replayendframe`) |
| `startFrame > endFrame` | erreur `Invalid command line argument: '-replaystartframe {0} > -replayendframe {1}'` |
| `endFrame > Replay.FrameCount` | erreur `Invalid command line argument: '-replayendframe {0}'. Value should be less than {1}` |
| `startFrame == -1 && endFrame == -1` | **pas de capture** (lecture simple) |
| `endFrame == -1` seul | capture jusqu'à la fin du replay |
| sinon | capture de `startFrame` à `endFrame` |

Les valeurs par défaut sont donc `-1` / `-1` : sans option explicite, le
replay est lu à 16× et **aucun CSV n'est écrit**. Les messages d'erreur
utilisent la forme historique `-replaystartframe` / `-replayendframe`, alors
que le parseur de variables lit des arguments `--nom valeur` ; c'est un
**piège de lecture**, pas une preuve que les variables sont inutilisées.

### 6.5 Options de lancement

| Variable | Offset | Consommateur prouvé |
|---|---:|---|
| `ReplayFiles` | `0x280` | `RGameReplayFileState.TransitionIn` |
| `ReplayStartFrame` | `0x288` | `RunSmokeTestReplayUpdate` → `ShouldCapture` |
| `ReplayEndFrame` | `0x290` | `RunSmokeTestReplayUpdate` → `ShouldCapture` |
| `ReplaySmokeTest` | `0x298` | `RGameInitialState.Update` |
| `PerfTest` | `0x2A8` | `RGameReplaySmokeTestState.TransitionIn` |
| `ProfilingOutput` | `0x2B0` | vitesse de lecture (1× au lieu de 16×) |
| `ProfileMarkersInFile` | `0x2B8` | `ReadMarkersFromCsv` / `SetMarkers` |

**Prouvé** : ces variables sont lues par le code retail, **et** la
correspondance argument → variable est désormais établie. `ReadVariables`
(`0x6AF170`) est un stub partagé `ret 0` ; la preuve vient de
`global-metadata.dat`, qui contient les littéraux exacts `ReplayFiles`
(index 13952), `ReplayStartFrame` (13955), `ReplayEndFrame` (13951),
`ReplaySmokeTest` (13954), et de `ParseAliases` (`0x37957A0`) qui compare les
arguments **octet par octet, sans ignorer la casse**. La forme est donc
`--ReplayFiles <chemin>` (casse exacte). Voir
[`07_options_variables_et_config.md`](07_options_variables_et_config.md).

L'ordre de priorité dans `RGameInitialState.Update` est prouvé :
`ReplayFiles` d'abord, puis `ReplaySmokeTest`, puis `AISmokeTest`. Un
`ReplayFiles` non vide court-circuite donc le smoke test replay.

---

## 7. `UIInGameReplayController`

C'est l'overlay de lecture, affiché **pendant** une partie ou un replay. Ce
n'est pas un navigateur de replays.

### 7.1 Nature

`UIObject`, `IInjectGameDependencies`, `ICreateHandler`. Il est instancié par
le pool d'UI et injecté par `UIGameController`, pas par un écran de menu.

### 7.2 Contrôles

| Champ | Rôle |
|---|---|
| `_playbackSpeeds` (`float[]`) | vitesses proposées |
| `_liveLagThreshold` / `_liveLagUITolerance` | seuils du direct |
| `_playbackButtonContainer` | conteneur des boutons |
| `_startOverButton` | recommencer |
| `_playButton` / `_pauseButton` | lecture/pause |
| `_decreaseSpeedButton` / `_increaseSpeedButton` | vitesse |
| `_playbackSpeedText` | affichage de la vitesse |
| `_lockCameraToggle` | verrouiller la caméra |
| `_bufferedFramesFill` | frames bufferisées |
| `_currentFrameFill` | frame courante |
| `_minimizeButton` / `_maximizeButton` | replier/déplier |
| `_spectatedPlayerContainer` | joueur observé |
| `_spectatedPlayerName` | nom |
| `_liveButtonContainer` / `_liveButton` / `_liveButtonText` | bouton direct |
| `_showFoWContainer` / `_showFoWToggle` | brouillard |
| `_playerDropdownContainer` / `_playerDropdown` | sélection du joueur |
| `_replay` | `Replay` |
| `_simulation` | `Simulation` |
| `_cachedLiveState` | état direct |
| `_isMinimized` | replié |

### 7.3 États du direct

`LiveState` :

| Valeur | Nom | Signification |
|---:|---|---|
| 0 | `Invalid` | inconnu |
| 1 | `Live` | en direct |
| 2 | `ConsideredLive` | toléré comme direct |
| 3 | `Behind` | en retard |

`EvaluateLiveState()` compare `CurrentFrame` à `FrameCount` et aux seuils
`_liveLagThreshold` / `_liveLagUITolerance`. `UpdateLiveButtonText()` choisit
le libellé (`_goLiveText`, `_seekingLiveText`, `_currentlyLiveText`,
`_currentlyPausedText`).

### 7.4 Actions

`OnPlayClicked`, `OnPauseClicked`, `OnStartOverClicked`,
`OnDecreasePlaybackSpeedClicked`, `OnIncreasePlaybackSpeedClicked`,
`OnGoLiveClicked`, `OnToggleLockCamera`, `OnFoWToggle`, `OnMinimized`,
`OnMaximized`, `OnPlayerPerspectiveChanged`, `OnPlayerJoined`,
`UpdateDropdown`, `ChangePlaybackSpeed`, `GetPlaybackSpeedIndex`.

`ProcessLateUpdate` est une coroutine qui rafraîchit l'overlay chaque frame.
`Release` nettoie les abonnements.

**Prouvé** : tous les champs et toutes les méthodes, avec adresses
(`Initialize` `0x3B56970`, `Release` `0x3B56A80`, `EvaluateLiveState`
`0x3B56AF0`, `ProcessLateUpdate` `0x3B56CE0`). La **barre de progression** est
`fillAmount = CurrentFrame / FrameCount` (coroutine
`<ProcessLateUpdate>d__48.MoveNext`, `divss` à `0x183B58D66`) et le **libellé de
vitesse** est `"{0} x"` (`SetText`, `0x183B58C45`).

### 7.5 Ce que l'overlay ne fait pas

- Il ne liste pas les fichiers `.rep`.
- Il ne choisit pas un replay à charger.
- Il ne crée pas la simulation.
- Il ne dialogue pas avec le front.

Aucun `ReplayBrowser` n'a été trouvé dans le build retail. Le seul point
d'entrée est la FSM (`RGameReplayFileState`) ou le mode spectateur d'une
partie vivante.

---

## 8. Ce qui est cassé ou incertain

| Point | État | Détail |
|---|---|---|
| `ReplayFiles` / `ReplaySmokeTest` | **prouvé** | lus par la FSM ; argument `--ReplayFiles` / `--ReplaySmokeTest` (littéraux metadata 13952/13954, casse exacte) |
| `ReplayStartFrame` / `ReplayEndFrame` | **prouvé** | validés par `ShouldCapture`, utilisés par la coroutine |
| `RunSmokeTestReplayUpdate` | **prouvé** | deux appelants : `RGameReplayFileState` et `RGameReplaySmokeTestState` |
| `Application.Quit(2)` sur tableau vide | **prouvé** | chemin de sortie du smoke test |
| `Force Crash for testing what happen when crash` | **prouvé** | déclenché par `_forceCrashGame` |
| `ReplayBrowser` | **absent** | aucun écran de navigation de replays |
| corps IL de `Replay` | **stub** | comportement lu dans `GameAssembly.dll` |
| purge des autosaves | **prouvé ailleurs** | `MaxAutoSaveReplays = 100`, purge des plus anciens documentée dans [`../HDRP/10_replays.md`](../HDRP/10_replays.md) |
| `CreateReplayGame` / `CreateSpectatorGame` | **prouvé (corps)** | `Simulation.CreateGame(_gameData, cb, recordFrames: false)` ; `BeginSpectate` → `CreateGame` + `Play` + `GoLive` |
| `ReadVariables` | **stub partagé** | `0x6AF170` (`ret 0`) ; mapping prouvé par `global-metadata.dat` + `ParseAliases` |

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
