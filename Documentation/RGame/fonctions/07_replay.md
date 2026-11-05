# Replay — `Replay`, états, smoke tests

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs`.
**Renvoi** : format `.rep` et procédure dans
[`../../HDRP/10_replays.md`](../../HDRP/10_replays.md).

---

## 1. Rôle et frontière

`Replay` lit/écrit le format `.rep` (`DeflateStream` + protobuf
`GamePb.Replay { GameData, repeated InputActions }`), pilote la **lecture**
(frame par frame) et l'**enregistrement** des inputs pendant une partie live.

`Replay` possède une **FSM interne** : `ReadyReplayState`, `PlayReplayState`,
`SeekReplayState`, `SeekingLiveReplayState`.

---

## 2. Cartographie

| Champ / propriété | Rôle |
|---|---|
| `_gameData` | `GameData` du replay |
| `_replayInputActions` | liste d'`InputActions` (une par frame) |
| `_playerHandle` | identité (`"Replay Spectator"`) |
| `LastFrame` / `FrameCount` | bornes (`FrameCount = inputs.Count`) |
| `CurrentFrame` | `Simulation._currentPresentedFrame` (`+0xAC`) |
| `RecordedSimTickRate` | 20 par défaut (`Reset`) |
| `PlaybackSpeed` | 1 par défaut |
| `IsInActiveFrames` | exclut `-1` et `LastFrame` |

---

## 3. Flux

```text
Fichier .rep
  -> Replay.LoadFromStream(stream)          0x3DDD390
       DeflateStream(stream, Decompress)
       CodedInputStream
       GamePb.Replay  (ReadRawMessage)
       Replay.Load(gameData, profile, handle, false, inputs)
       Replay.Play(speed)

Replay.Load(...)                            0x3DDBF50
  PlayerHandleWithName.Build("Replay Spectator", steamId, false)
  GameServerIntegration.CleanupGameState(...)
  Pause() ; Reset()
  foreach input: AddReplayInputActions(input)

Replay.Play(float)                          0x3DDCB80
  if speed <= 0: warn "... defaulting to {0}..." ; speed = 1
  PlaybackSpeed = speed
  ChangeState(PlayReplayState)

PlayReplayState.Update()                    0x3DDF3C0
  StepTo(CurrentFrame + ...)                0x3DDD1C0
  LockStepAdvanceFrame()                    0x3DDD2E0

StepTo(frame)                               0x3DDD1C0
  Simulation.PresentRecordedFrame(inputs, frame)   0x3E65950

ReadyReplayState.Update()                   0x3DDEF40
  Simulation.CreateGame(gameData, cb, recordFrames: true)   0x3E67540 @ 0x3DDF07D
```

---

## 4. Comportement des méthodes

### 4.1 `Replay.Load(GameData, ProfileData, PlayerHandle, bool, IList<InputActions>)` — `0x3DDBF50`

```text
Load(gameData, profile, handle, spectate, inputs):
  if spectate: handle = BuildPlayerHandleWithName("Replay Spectator", steamId, false)
  GameServerIntegration.CleanupGameState(reason, false)
  Pause()
  Reset()
  Clear(inputs)
  foreach i in inputs: AddReplayInputActions(i)
  _gameData = gameData ; _playerHandle = handle ; LastFrame = inputs.Count - 1
```

### 4.2 `Replay.Play(float speed)` — `0x3DDCB80`

```text
Play(speed):
  if speed <= 0:
      LogWarningFormat("Unable to set a zero/negative playback speed when resuming playback, defaulting to {0}...")
      speed = 1
  PlaybackSpeed = speed
  ChangeState(<PlayReplayState>)
```

### 4.3 `Replay.Play()` — `0x3DDCB70`, `Replay.GoLive()` — `0x3DDCD80`

`GoLive` bascule en lecture **live** (partie réseau) : `ChangeState(<état live>)`.

### 4.4 `Replay.Seek(int)` — `0x3DDCE00`

`ChangeState(<SeekReplayState>{ SeekTo = frame, PauseAfterSeek = ... })`.

### 4.5 `Replay.StepTo(int frame)` — `0x3DDD1C0`

```text
StepTo(frame):
  if frame in [0, FrameCount): Simulation.PresentRecordedFrame(inputs, frame) ; return true
  ThrowArgumentOutOfRange_IndexException()
```

### 4.6 `Replay.StepForward()` / `StepBackward()` — `0x3DDCED0` / `0x3DDCF10`

`Pause()` puis `Seek(CurrentFrame ± 1)`.

### 4.7 `Replay.LoadFromStream(Stream)` — `0x3DDD390`

```text
LoadFromStream(stream):
  deflate = new DeflateStream(stream, Decompress)
  cis = new CodedInputStream(deflate)
  replay = new GamePb.Replay()
  replay.MergeFrom(cis)            # ReadRawMessage
  Load(replay.GameData, ..., replay.InputActions)
  Play(defaultSpeed)
```

### 4.8 `Replay.WriteToStream(Stream)` — `0x3DDD5B0`

```text
WriteToStream(stream):
  deflate = new DeflateStream(stream, Compress)
  cos = new CodedOutputStream(deflate)
  replay = new GamePb.Replay { GameData = _gameData, InputActions = _replayInputActions }
  replay.WriteTo(cos)            # WriteRawMessage
```

### 4.9 `Replay.AutoSaveReplay(string)` — `0x3DDDC10`

```text
AutoSaveReplay(baseName):
  if !IsAvailable: LogWarning("Cannot save a replay because there isn't one available") ; return false
  dir = Path.Combine(persistentDataPath, "AutoSaveReplays")
  if !Directory.Exists(dir): Directory.CreateDirectory(dir)
  # purge : seuls les 100 plus récents
  files = Directory.GetFiles(dir, "*.rep")
  tri par date ; supprime les plus anciens au-delà de MaxAutoSaveReplays (100)
  name = sanitize(baseName) + "_" + Format("{0:yyyy.MM.dd-HH.mm.ss}", DateTime.Now)
  path = dir + "/" + name + ".rep"
  return SaveReplayFile(path)
```

Les caractères interdits sont remplacés par `_` (`GetInvalidFileNameChars` +
`Join`).

### 4.10 `Replay.SaveReplayFile(string)` — `0x3DDE500`

```text
SaveReplayFile(path):
  if !IsAvailable: LogWarning("Cannot save...") ; return false
  using fs = new FileStream(path, Create, Write, ...):
      WriteToStream(fs)
  return true
```

### 4.11 `Replay.CreateReplayGame()` — `0x3DDC960` / `CreateSpectatorGame()` — `0x3DDCA20`

```text
CreateReplayGame():
  Simulation.CreateGame(_gameData, callback, recordFrames: false)
CreateSpectatorGame():
  Simulation.CreateGame(_gameData, callback, recordFrames: false)   # + spectate
```

### 4.12 `Replay.Reset()` — `0x3DDCAD0`

Réinitialise `RecordedSimTickRate = 20`, `PlaybackSpeed = 1`, `LastFrame`,
`CurrentFrame`.

### 4.13 `ReadyReplayState.Update()` — `0x3DDEF40`

```text
Update():
  ...
  Simulation.CreateGame(_gameData, callback, recordFrames: true)   # @ 0x3DDF07D
  return Finished
```

C'est **l'appel prouvé** qui crée la simulation d'un `.rep` fichier.

---

### 4.14 `Replay.Init(IGameDependenciesProvider)` — `0x3DDBC80`

```text
Init(deps):
  Simulation.SimulationShutdownEvent += OnSimulationShutdown   # 0x3E60230
  Reset()                                                       # 0x3DDCAD0
```

### 4.15 `Replay.OnSimulationShutdown()` — `0x3DDC640`

```text
OnSimulationShutdown(): Pause() ; Reset()
```

### 4.16 `Replay.AddReplayInputActions(InputActions)` — `0x3DDC660`

Enregistrement frame par frame pendant la partie vivante :

```text
AddReplayInputActions(ia):
  si ia.frame < LastFrame:
      throw ArgumentException(
        "Received out-of-sequence input action for frame '{0}' but the last recorded frame was {1}'")
  si ia.frame == LastFrame et contenu différent:
      LogWarning("Replay Crash: Recorded: {0}") ; LogWarning("Replay Crash: Incoming: {0}")
      throw ArgumentException(
        "Received input action for frame '{0}' that differs from the one that is already recorded.")
  _replayInputActions.Add(ia) ; LastFrame = ia.frame
```

### 4.17 `Replay.ChangeState(FSMState<Replay>)` — `0x3DDCFF0`

Bascule la `FSM<Replay>` (`_replayRunner`, `+0x78`) vers l'état donné ; vérifie
`GameServerIntegration.HasActiveGameConnectionInfo()`.

### 4.18 `Replay.LockStepAdvanceFrame()` — `0x3DDD2E0`

```text
LockStepAdvanceFrame():
  Simulation.PushSimMessage(_replayInputActions[CurrentFrame])   # 0x3E61810
```

C'est la **poussée de l'input enregistré** dans la simulation, par frame.

### 4.19 `Replay.BeginSpectate()` — `0x3DDCCB0`

```text
BeginSpectate():
  Simulation.CreateGame(_gameData, callback, recordFrames: false)   # 0x3E67540
  Play(PlaybackSpeed)                                              # 0x3DDCB80
  GoLive()                                                         # 0x3DDCD80
```

### 4.20 `Replay.LoadReplayFromFile(string path)` — `0x3DDDAB0`

```text
LoadReplayFromFile(path):
  using fs = new FileStream(path, Open, Read, ...):
      LoadFromStream(fs)          # 0x3DDD390
  return true
  # sur exception: LogError puis false
```

### 4.21 `Replay.GenerateCrashMetadata()` — `0x3DDE6D0`

```text
GenerateCrashMetadata():
  ms = new MemoryStream()
  crypto = new CryptoStream(ms, transform, Write, true)
  WriteToStream(crypto)                 # 0x3DDD5B0
  b64 = Convert.ToBase64String(ms.ToArray())
  return new CrashMetadata("replay", { "base64": b64 }, ...)   # 0x3CC7510
```

### 4.22 FSM de lecture (corps prouvés)

| Méthode | RVA | Corps |
|---|---:|---|
| `Replay+PlayReplayState.TransitionIn` | `0x3DDF310` | initialise le pointeur de frame / timer. |
| `Replay+PlayReplayState.Update` | `0x3DDF3C0` | `StepTo(frame)` + `LockStepAdvanceFrame()`. |
| `Replay+SeekReplayState.Update` | `0x3DDF5A0` | `StepTo(frame)` + `LockStepAdvanceFrame()`. |
| `Replay+SeekingLiveReplayState.TransitionIn` | `0x3DDF0C0` | bascule « direct ». |
| `Replay+SeekingLiveReplayState.Update` | `0x3DDF170` | `StepTo(frame)` (pas de poussée). |
| `Replay+SeekingLiveReplayState.TransitionOut` | `0x3DDF250` | quitte le direct. |

`StepTo` (`0x3DDD1C0`) → `Simulation.PresentRecordedFrame(inputs, frame)` ;
`LockStepAdvanceFrame` (`0x3DDD2E0`) → `Simulation.PushSimMessage`.

---

## 5. Smoke tests

### 5.1 `RGameSingleton.ShouldCapture(int start, int end)` — `0x3DEA120`

Valide les bornes issues des arguments `-replaystartframe` /
`-replayendframe` et retourne si la frame courante est dans l'intervalle.
Messages d'erreur (prouvés) :

```text
"Invalid command line argument: '-replaystartframe {0}'. Value must be a non-negative integer."
"Invalid command line argument: '-replayendframe {0}'. Value must be a non-negative integer."
"Invalid command line arguments: '-replaystartframe {0} > -replayendframe {1}'."
"Invalid command line argument: '-replayendframe {0}'. Value should be less than {1}"
```

### 5.2 `RGameSingleton.RunSmokeTestReplayUpdate(string[])` — `0x3DEA020` (coroutine `<RunSmokeTestReplayUpdate>d__332.MoveNext` `0x3DF8D30`)

```text
RunSmokeTestReplayUpdate(files):
  foreach file:
      Log("Load replay: " + file)
      fs = new FileStream(file, Open, Read, ...)
      Replay.LoadFromStream(fs)
      Replay.PlaybackSpeed = VariableRegister...PlaybackSpeed
      Replay.Play(Replay.PlaybackSpeed)
      # capture (si VariableRegister.ProfilingOutput / ShouldCapture)
      csv = Path.Combine(Path.GetDirectoryName(Application.consoleLogPath),
                         Format("replay_markers_{0:yyyyMMdd_HHmmss}.csv", DateTime.Now))
      Log("Marker data will be saved to '<csv>'.")
      write header "RenderedFrameCount,FrameCount,SimFrameCount,"
      Log("Start capturing at frame: {0}") ; Log("End capturing at frame: {0}")
      # par frame :
      write "{0},{1},{2},{3}"
      Log("Completed replay: " + file)
  Application.Quit(2)
```

---

## 6. Dépendances

| Méthode | Dépend de |
|---|---|
| `Load` | `GameServerIntegration`, `PlayerHandleWithName`, FSM interne |
| `LoadFromStream` / `WriteToStream` | `DeflateStream`, `CodedInputStream/OutputStream`, `GamePb.Replay` |
| `AutoSaveReplay` / `SaveReplayFile` | `File`/`Directory`/`Path`, `WriteToStream` |
| `StepTo` | `Simulation.PresentRecordedFrame` |
| `ReadyReplayState.Update` | `Simulation.CreateGame(recordFrames: true)` |

---

## 7. Points d'entrée

- **Lire un replay** : `Replay.LoadFromStream(fileStream)`.
- **Écrire** : `Replay.AddReplayInputActions` pendant la partie +
  `Replay.AutoSaveReplay`/`SaveReplayFile` à la fin.
- **Naviguer** : `Seek`, `StepForward`, `StepBackward`, `Pause`, `GoLive`.
- **Forcer un replay** : `--ReplayFiles` / `--ReplaySmokeTest` (args prouvés).

---

## 8. Contraintes

1. **Format `.rep` = DEFLATE brut** + protobuf `GamePb.Replay` (pas de gzip).
2. **Le replay ne contient pas l'état** : seulement `GameData` + inputs ; l'état
   est recalculé par la simulation.
3. **`PlaybackSpeed` par défaut = 1** ; `ShouldCapture` et
   `VariableRegister.ProfilingOutput` modulent la capture.
4. **Un `.rep` par fichier** ; `RunSmokeTestReplayUpdate` itère le dossier.

---

## 9. Exemples techniques

```csharp
void LoadReplay(string path) {
    using var fs = File.OpenRead(path);
    using var deflate = new DeflateStream(fs, CompressionMode.Decompress);
    var replay = GamePb.Replay.Parser.ParseFrom(deflate);
    replaySystem.Load(replay.GameData, profile, handle, spectate: false, replay.InputActions);
    replaySystem.Play(speed: 1f);
}
```

**Réimplémentation** : conserver `DeflateStream` + `GamePb.Replay` ; recalculer
l'état via `Simulation.CreateGame(..., recordFrames: true)`.

---

## 10. Preuves

| Affirmation | Preuve |
|---|---|
| DEFLATE + protobuf | `il2cpp_disasm.py 0x3ddd390` / `0x3ddd5b0` (`DeflateStream`, `CodedInputStream`) |
| `CreateGame(recordFrames=true)` | `0x3ddef40` @ `0x3ddf07d` |
| Auto-save + purge | `0x3dddc10` (chaînes `AutoSaveReplays`, `*.rep`, `Delete`) |
| Smoke test + CSV | `0x3df8d30` (`replay_markers_...csv`, `Application.Quit(2)`) |
| Bornes `-replaystartframe` | `0x3dea120` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3ddbf50 0x3ddd390 0x3dddc10 0x3ddef40 0x3df8d30
```