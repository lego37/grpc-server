# Pont `Simulation` — monde natif, thread et frames

**Niveau** : **prouvé** (désassemblage annoté).
**Sources** : `GameAssembly.dll`, `names_index.tsv`, `DiffableCs/RGame/Uncapped/Simulation.cs`,
[`../../HDRP/12_exports_simulation.md`](../../HDRP/12_exports_simulation.md)
(corps natif des exports).

---

## 1. Rôle et frontière

`Simulation` est le **seul objet managé qui possède un monde natif**
(`Simulation.dll`). Il :

- crée/détruit le monde (`SimCreateWorld` / `SimDestroyWorld`) ;
- fait tourner un **thread** (`SimThread`) qui appelle `SimStep` ;
- sérialise les entrées (`SimProcessMsg`) et lit les sorties
  (`SimGetSimFrameBuffer`, `SimGetMapFrame`) ;
- présente les frames à Unity (`PresentFrame`) ;
- gère le replay (`PresentRecordedFrame`, `LoadRecordedFrame`).

Il ne possède **pas** le gameplay (unités, caméra) : `RGameInstance` et les
managers s'y abonnent via des événements.

---

## 2. Cartographie

| Champ | Offset | Rôle |
|---|---:|---|
| `_world` | `0x1A8` | handle du monde natif |
| `_currentSimFrame` | `0xA8` | frame courante |
| `_currentPresentedFrame` | `0xAC` | frame présentée |
| `_currentSimGameTime` | `0xB0` | temps de jeu |
| `_simThread` | `0x108` | `Thread` |
| `_simThreadStop` | `0x100` | demande d'arrêt |
| `_simInThreadLock` | `0xF0` | verrou d'entrée |
| `_simOutThreadLock` | `0xF8` | verrou de sortie |
| `_inputActions` | `0xE8` | file d'entrées |
| `_presentedFrames` | `0x148` | frames présentées |
| `_framePool` | `0x118` | pool de buffers |

Types associés :

- `SimFrameComponentBuffers` : buffers par composant extraits d'une `SimFrame`.
- `ReplayFrameAllocator` : cache de frames par alliance (playback) ;
  `PagedAllocator.AllocateNext(int)` (`0x3DDFCD0`).
- `CadenceManager` : cadence de pas (20 Hz).
- `SimPlayersBuffer` : miroir des joueurs (`0x3E5EA30`).

---

## 3. Flux d'exécution

```text
Simulation.Init(...)                        0x3E63BF0
  new SimPlayersBuffer(...) ; Reset() ; new MemoryStream() ; new CodedOutputStream()
  GameServerIntegration.Init(Simulation, ...)                0x3E59560

RGameSingleton.Init -> Simulation.CreateGame(gameData, onCreated, recordFrames)   0x3E67540
  log "Loading map"
  vérifie build (SequenceEqual des hash) ; si mismatch -> log + LeaveGame + CleanupGameState
  AddManualBucketLock ; AssetReference(map) ; RunCoroutine(map load)
     └─ Simulation+<CreateGame>b__0                          0x3E69C70
          StaticGameData.FromProto(gameConfig)
          MapFrame __init (flatbuffer) ; Clear buffers
          ReadSimPlayers() ; UpdateSimPlayers()
          DisposeFrames() ; FrameAllocator.Initialize(n)
          GetFrame() ; ReadSimFrame() ; Update() ; UpdateLabelsFromSim()
          StartSimThread(recordFrames)                       0x3E60DD0
          SetSystemNames()                                   0x3E4F5A0
          RemoveManualBucketLock()
          (échec) log "SimCreateWorld Failed! result: {1}" ; throw

StartSimThread(recordFrames):
  thread = new Thread(SimThread) ; Clear() ; SetStartHelper() ; Start()

SimThread(recordFrames):  (boucle)                            0x3E61A90
  Monitor.Wait(inputLock)     -> réveillé par PushSimMessage
  stopwatch.Stop() ; get_Elapsed() ; AddSample()
  GetFrame() ; ReadSimPlayers() ; ReadSimFrame(frame, dt) ; UpdateLabelsFromSim()
  Update(bool)                -> SimStep / présentation
  AllocateNext() ; ReturnFrame()

Unity (par frame) : Simulation.PresentAvailableSimFrame()     0x3E65C70
  -> PresentFrame(SimFrameComponentBuffers)                   0x3E65E60
```

---

## 4. Comportement des méthodes

### 4.1 `Simulation.Init(CadenceManager, SignalRouter, ServiceManager, UnitManager, MapManager, ClientGlobalConfigDefinition, CameraController, IGameSettingController)` — `0x3E63BF0`

```text
Init(...):
  new SimPlayersBuffer(armyCount, cadence, staticData, clientCfg, serviceManager)  # 0x3E5EA30
  playersBuffer.Reset()                                                          # 0x3DDA6E0
  new MemoryStream() ; new CodedOutputStream(stream)                             # protobuf de sortie
  GameServerIntegration.Init(simulation, gameServerIntegration)                  # 0x3E59560
```

### 4.2 `Simulation.CreateGame(GameData, Action, bool recordFrames)` — `0x3E67540`

```text
CreateGame(gameData, onCreated, recordFrames):
  Log("Loading map")
  if serverBuild != localBuild:
      LogWarningFormat("CreateGame: Server Build mismatch detected! will not create game: ...")
      LeaveGame() ; CleanupGameState(...) ; return
  else if mismatch replay:
      LogWarningFormat("CreateGame: Server Build mismatch detected! Replay may be inaccurate: ...")
  AddManualBucketLock(bucket)
  new AssetReference(mapAsset)     # carte Addressables
  RunCoroutine(<CreateGame>b__0)   # voir §3
```

`onCreated` est invoqué à la fin de la coroutine. `recordFrames` active
l'enregistrement des frames (replay).

### 4.3 `Simulation.StartSimThread(bool)` — `0x3E60DD0`

```text
StartSimThread(recordFrames):
  thread = new Thread(<=>b__0) ; thread.Name = "SimThread"
  _simThreadStop = false
  inputLock.Clear()
  thread.SetStartHelper(<StartSimThread>b__0) ; thread.Start()
```

`<StartSimThread>b__0` (`0x3E6ABE0`) = tail-call `SimThread(recordFrames)`.

### 4.4 `Simulation.SimThread(bool)` — `0x3E61A90`

Boucle de simulation (pseudo-code) :

```text
SimThread(recordFrames):
  while not _simThreadStop:
      Monitor.Wait(inputLock)              # 0x1836238A0
      stopwatch.Stop() ; elapsed = get_Elapsed() ; AddSample(elapsed)
      frame = framePool.GetFrame()         # 0x18377DAC0
      ReadSimPlayers()                     # 0x3E681E0
      ReadSimFrame(frame, dt)              # 0x3E68090
      UpdateLabelsFromSim()                # 0x3E68560
      Update(bPresent)                     # 0x18378B170  (SimStep + présentation)
      framePool.ReturnFrame(frame)         # 0x18377DCE0
```

`Update(bool)` encapsule l'appel natif `SimStep` et publie la frame dans
l'outbox. `ReadSimFrame` (`0x3E68090`) appelle `EnsureSize` (`0x18377CA20`) puis
copie le buffer natif.

### 4.5 `Simulation.PushSimMessage(InputActions)` — `0x3E61810`

```text
PushSimMessage(inputActions):
  lock (inputLock):
      sérialise inputActions dans le CodedOutputStream
      flush
      Monitor.Pulse(inputLock)             # réveille SimThread
```

C'est le **seul canal client → simulation**.

### 4.6 `Simulation.PresentAvailableSimFrame()` — `0x3E65C70`

```text
PresentAvailableSimFrame():
  while outbox non vide:
      frame = outbox.Dequeue()
      PresentFrame(frame)                  # 0x3E65E60
```

Appelé par Unity à chaque frame (`RGameInstance.ProcessUpdate`).

### 4.7 `Simulation.SimulationShutdown(reason)` — `0x3E68030`

```text
SimulationShutdown(reason):
  StopSimulation(reason)                   # 0x3E67F30
  DestroySimulationWorld()                 # 0x3E64D00
  playersBuffer.Reset()                    # 0x3E5ED80
  DisposeFrames()                          # 0x183789330
```

### 4.8 `Simulation.StopSimulation(reason)` — `0x3E67F30`

```text
StopSimulation(reason):
  StopSimThread()                          # 0x3E61140
  KillCoroutines(catchUp) ; KillCoroutines(countdown)
```

### 4.9 `Simulation.HandleApplicationQuit()` — `0x3E64F20`

```text
HandleApplicationQuit(): StopSimThread() ; DestroySimulationWorld()
```

### 4.10 `Simulation.PresentRecordedFrame(List<InputActions>, int frame)` — `0x3E65950`

```text
PresentRecordedFrame(inputs, frame):
  HandleUICommands(inputs[frame])          # 0x3E668E0
  if HasActiveGameConnectionInfo(): UpdatePresentationCamera(...)
  buffers = framePool.GetFrame()
  buffers = LoadRecordedFrame(buffers, frame)      # 0x3E65B90
  PresentFrame(buffers)                            # 0x3E65E60
```

### 4.11 `Simulation.LoadRecordedFrame(SimFrameComponentBuffers, int)` — `0x3E65B90`

```text
LoadRecordedFrame(buffers, frame):
  slice = PlaybackReplayFrameAllocator[frame]      # 0x3E60510 + 0x3DDF9C0
  buffers.CopyFrom(slice)                          # 0x18377CAC0
  buffers.Update(bool)
  return buffers
```

### 4.12 Autres

| Méthode | RVA | Comportement |
|---|---:|---|
| `RegisterSimView` | `0x3E605A0` | enregistre une vue (composants suivis). |
| `TryReadSimView` | `0x3E60840` | lit une vue sans allocation. |
| `TryViewRecordedFrame` | `0x3E60D20` | idem pour le replay. |
| `ReadSimFrame` | `0x3E68090` | `EnsureSize` + copie du buffer natif. |
| `ReadSimPlayers` | `0x3E681E0` | `EnsureSize` + copie des joueurs. |
| `UpdateLabelsFromSim` | `0x3E68560` | met à jour les labels (unités). |
| `UpdateFrame` | `0x3E68180` | `frameParent.Update(bool)`. |
| `CheckForCatchUp` | `0x3E67D70` | coroutine : `WaitUntilTrue` jusqu'à rattrapage. |
| `ConcedeGame` | `0x3E67EB0` | envoie la reddition (retourne bool). |
| `DenyConcedeRequest` | `0x3E67EF0` | refuse. |
| `WriteMessageToDatastream(IMessage)` | `0x3E64F40` | écrit un message protobuf dans le flux. |

---

## 5. Dépendances

| Méthode | Appelle |
|---|---|
| `Init` | `SimPlayersBuffer`, `MemoryStream`/`CodedOutputStream`, `GameServerIntegration.Init` |
| `CreateGame` | `AssetReference`, `RunCoroutine`, `LeaveGame`, `CleanupGameState` |
| `<CreateGame>b__0` | `StaticGameData.FromProto`, `ReadSimPlayers`, `ReadSimFrame`, `StartSimThread`, `SetSystemNames` |
| `SimThread` | `Monitor.Wait`, `ReadSimFrame`, `Update`, `framePool` |
| `PushSimMessage` | `CodedOutputStream`, `Monitor.Pulse` |

---

## 6. Points d'entrée

- **Injecter une entrée** : `PushSimMessage(inputActions)`.
- **Avancer la simulation** : c'est le thread ; ne pas appeler `SimStep`
  directement.
- **Changer la présentation** : `PresentAvailableSimFrame` / `PresentFrame`.
- **Rejouer** : `PresentRecordedFrame(inputs, frame)` +
  `PlaybackReplayFrameAllocator`.

---

## 7. Contraintes

1. **Un seul monde par `Simulation`** : `_world` est unique ; le thread est
   unique.
2. **Thread** : `SimThread` est un `System.Threading.Thread` séparé ; les
   échanges passent par des `Monitor` (`_simInThreadLock`, `_simOutThreadLock`).
3. **Natif** : `SimStep` prend un **nombre de ticks**, pas un `dt` (voir
   [`../../HDRP/12_exports_simulation.md`](../../HDRP/12_exports_simulation.md)).
4. **`GameData` gzippé** côté réseau, mais `SimCreateWorld` reçoit le protobuf
   brut parsé.

---

## 8. Exemples techniques

```csharp
public interface ISimulation {
    void CreateGame(GameData gameData, Action onCreated, bool recordFrames);
    void PushSimMessage(InputActions inputActions);
    void PresentAvailableSimFrame();
    void PresentRecordedFrame(List<InputActions> inputs, int frame);
    void SimulationShutdown(RGameConsts.SimulationShutdownReason reason);
}
```

**Réimplémentation (thread lockstep minimal)** :

```csharp
void SimThread(bool record) {
    while (!stop) {
        lock (inLock) { while (!hasInput) Monitor.Wait(inLock); }
        long t0 = sw.ElapsedTicks;
        var frame = pool.GetFrame();
        ReadSimPlayers();
        ReadSimFrame(frame, dt);
        UpdateLabelsFromSim();
        SimStep(world, 1, out int simFrame);   // natif
        pool.ReturnFrame(frame);
        stats.AddSample(sw.ElapsedTicks - t0);
    }
}

void PushSimMessage(InputActions actions) {
    lock (inLock) {
        actions.WriteTo(outputStream);
        outputStream.Flush();
        hasInput = true;
        Monitor.Pulse(inLock);
    }
}
```

---

## 9. Preuves

| Affirmation | Preuve |
|---|---|
| Boucle, verrous, frame pool | `il2cpp_disasm.py 0x3e61a90` |
| Création de monde | `0x3e69c70` (`<CreateGame>b__0`) |
| Thread nommé "SimThread" | chaîne `"SimThread"` dans `0x3e60dd0` |
| Shutdown | `0x3e68030`, `0x3e67f30` |

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python il2cpp_disasm.py 0x3e67540 0x3e69c70 0x3e61a90 0x3e61810
```