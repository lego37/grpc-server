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

**Prouvé** : signatures et adresses. **Inféré** : le corps de chaque méthode
(stub dans `RGame.dll`), notamment la politique exacte de purge des autosaves.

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

**Prouvé** : les états, leurs méthodes et les getters `SeekTo` /
`PauseAfterSeek`. **Inféré** : l'ordre exact des transitions, les corps IL
n'étant pas disponibles.

### 3.1 `ReadyReplayState`

C'est l'état qui **crée la simulation de replay**. Le chemin est prouvé par
désassemblage : `ReadyReplayState.Update` (`0x3DDF040`) appelle
`Simulation.CreateGame(_gameData, ..., recordFrames: true)` à
`0x3DDF07D` (voir [`../HDRP/10_replays.md`](../HDRP/10_replays.md) et
[`../HDRP/09_etat_et_limites.md`](../HDRP/09_etat_et_limites.md)).

`Replay` porte aussi une méthode dédiée `CreateReplayGame` (`0x3DDC960`) et
`CreateSpectatorGame` (`0x3DDCA20`). Elles servent aux chemins « replay » et
« spectateur » ; leur point d'appel exact n'est pas tous lisible dans les
stubs.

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

**Prouvé** : les méthodes et leurs adresses. **Inféré** : le moment exact de
l'appel à `AutoSaveReplay` (fin de partie, changement de partie, quit) — voir
[`../HDRP/10_replays.md`](../HDRP/10_replays.md).

---

## 6. États de la FSM principale

Deux états de `RGameSingleton` concernent le replay :

| État | Champ | `TransitionIn` | `Update` |
|---|---|---:|---:|
| `RGameReplayFileState` | `0x308` | `0x3DF48B0` | `0x3DF4B10` |
| `RGameReplaySmokeTestState` | `0x310` | `0x3DF4BD0` | `0x3DF4F40` |

### 6.1 `RGameReplayFileState`

- champ `_smokeTestHandle` (`CoroutineHandle`, offset `0x20`) ;
- `TransitionIn` (`0x3DF48B0`) prépare la lecture d'un fichier replay ;
- `Update` (`0x3DF4B10`) avance la lecture ou attend la fin.

Le chemin « fichier passé en option » n'est pas déclenché en retail : les
options de replay sont inertes.

### 6.2 `RGameReplaySmokeTestState`

Même structure, mais piloté par le mode smoke test : `TransitionIn`
(`0x3DF4BD0`) lit `StreamingAssets/SmokeTestReplay/*.rep`, journalise
`Load replay:` / `Completed replay:` et quitte avec `Application.Quit(2)`.
Voir [`../HDRP/10_replays.md`](../HDRP/10_replays.md) et
[`11_debug_outils_et_smoke_tests.md`](11_debug_outils_et_smoke_tests.md).

### 6.3 Options de lancement

`VariableRegister` déclare `ReplayFiles`, `ReplayStartFrame`, `ReplayEndFrame`,
`ReplaySmokeTest`. **Piège** : dans le build `37822`, ces options sont
**inertes** — déclarées mais sans effet observable. Voir
[`../HDRP/10_replays.md`](../HDRP/10_replays.md) et
[`07_options_variables_et_config.md`](07_options_variables_et_config.md).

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
`0x3B56AF0`, `ProcessLateUpdate` `0x3B56CE0`). **Inféré** : le rendu exact
des barres de progression.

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
| `-replayfiles` | **inerte** | déclaré, sans effet observé dans `37822` |
| `-replaysmoketest` | **inerte** | idem |
| `-replaystartframe` / `-replayendframe` | **inerte** | idem |
| `ReplayBrowser` | **absent** | aucun écran de navigation de replays |
| corps IL de `Replay` | **stub** | comportement lu dans `GameAssembly.dll` |
| purge des autosaves | **prouvé ailleurs** | `MaxAutoSaveReplays = 100`, purge des plus anciens documentée dans [`../HDRP/10_replays.md`](../HDRP/10_replays.md) |
| `CreateReplayGame` / `CreateSpectatorGame` | **inféré** | méthodes prouvées, points d'appel non tous lisibles |

Voir [`12_echecs_limites_et_questions.md`](12_echecs_limites_et_questions.md).
