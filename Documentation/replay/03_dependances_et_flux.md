# 03 — Dépendances et flux

**Rôle** : dépendances de la pile replay/spectateur et ordre d'exécution.

---

## 1. Dépendances

```text
UnityEngine (MonoBehaviour, TMP_Text, GameObject, Vector3, Camera)
      ▲
Uncapped (Replay, ReplayFrameAllocator, GamePb.Replay, UIInGameReplayController,
      LockedSpectatorCamera, SpectatorCameraSettings, SpectatorPlaybackSettings,
      GameServerIntegration, SimPlayersBuffer, CameraController)
      ▲
3 types replay/spectateur (SpectatorPlaybackScalar, SpectatedPlayerOption,
      UIObserverContent)
      ▲
Services : GameServerIntegration, Simulation, AudioManager (Sfx/Music pitch)
```

| Type | Dépend de | Utilisé par |
|---|---|---|
| `SpectatorPlaybackScalar` | — (pur calcul) | `SpectatorPlaybackSettings` |
| `SpectatorPlaybackSettings` | 5 × `SpectatorPlaybackScalar` | caméra/audio/animation du replay |
| `SpectatedPlayerOption` | `SimPlayer` | `UIInGameReplayController.UpdateDropdown` |
| `UIObserverContent` | `GameServerIntegration`, `TMP_Text` | HUD spectateur |
| `LockedSpectatorCamera` | `GameServerIntegration`, `SpectatorCameraSettings`, `CameraController`, `SimPlayersBuffer` | caméra spectateur |
| `Replay` | `IGameDependenciesProvider`, `GameData`, `GamePb.InputActions` | `GameServerIntegration` |

## 2. Flux d'exécution

```text
[lecture d'un replay / mode spectateur]
  Replay.Load(...) / Replay.BeginSpectate()        (voir RGame/09)
    -> Replay.Play(playbackSpeed)
    -> SpectatorPlaybackSettings :
         pour chaque canal (Sfx, Music, Animation, Vfx, Distortion) :
           SpectatorPlaybackScalar.GetScaledValue(playbackSpeed)  0x183DE1290
    -> LockedSpectatorCamera.UpdatePresentationCamera(armyId, perspective)
         CachePresentationParameters(List<InputActions>, targetFrame)

[sélection du joueur spectaté]
  UIInGameReplayController.UpdateDropdown
    -> SpectatedPlayerOption(Name, ArmyId)  (record)
    -> LiveState (Live/ConsideredLive/Behind)

[HUD spectateur]
  UIObserverContent.UpdateSpectatorCount()   0x183B76E60
    -> TMP_Text.SetText("{0}", count)
```

## 3. Ordre d'initialisation (prouvé)

```text
1. Replay.Init(IGameDependenciesProvider)          (RGame/09)
2. Replay.Load / CreateSpectatorGame               (RGame/09)
3. injection des composants UI (IInjectGameDependencies)
4. boucle : avancer la frame, mettre à jour la caméra et l'UI
5. Replay.OnSimulationShutdown / Reset
```

## 4. Voir aussi

- [`01_spectateur.md`](01_spectateur.md)
- [`02_replay_ui.md`](02_replay_ui.md)
- [`../RGame/09_replay.md`](../RGame/09_replay.md)
- [`../HDRP/10_replays.md`](../HDRP/10_replays.md)