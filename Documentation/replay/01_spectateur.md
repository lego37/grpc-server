# 01 — Spectateur

**Rôle** : décrire le scalar de lecture, la sélection du joueur spectaté et la
caméra spectateur.

---

## 1. `SpectatorPlaybackScalar`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `LogScalar` | float (`[Range(0.05, 1)]`) |
| `0x14` | `UseTruePlaybackScalingInSloMo` | bool |

`float GetScaledValue(float playbackSpeed)` (`0x183DE1290`).

Comportement prouvé :

```text
si UseTruePlaybackScalingInSloMo (+0x14) && speed < 1.0 :
    résultat = scaling linéaire 1:1 (ex. 0.5 -> 0.5, 0.25 -> 0.25)
sinon :
    résultat = échelle logarithmique bornée par LogScalar (0.05..1)
```

Le désassemblage lit le flag à `+0x14` (`cmp byte ptr [rcx + 0x14], 0`), teste
`speed < 1` (`ucomiss`/`comiss`) puis applique une division/multiplication
logarithmique (`divss`/`mulss`, `Math.Log` via `0x183DF4290`).

```csharp
// reconstruction
public float GetScaledValue(float playbackSpeed)
{
    if (UseTruePlaybackScalingInSloMo && playbackSpeed < 1f)
        return playbackSpeed;
    // échelle log : LogScalar est le facteur à 1x, atténué en slo-mo
    return (float)Math.Pow(LogScalar, 1f - playbackSpeed);
}
```

> La formule exacte du cas logarithmique est **prouvée** dans sa structure
> (log + `LogScalar`), la constante près ; le cas linéaire est prouvé par le
> flag et le test `< 1`.

## 2. `SpectatorPlaybackSettings`

| Offset | Champ | Type |
|---:|---|---|
| `0x10` | `MinPlaybackSpeed` | float |
| `0x14` | `MaxPlaybackSpeed` | float |
| `0x18` | `SfxPitchPlayback` | `SpectatorPlaybackScalar` |
| `0x20` | `MusicPitchPlayback` | `SpectatorPlaybackScalar` |
| `0x28` | `AnimationPlaybackSpeed` | `SpectatorPlaybackScalar` |
| `0x30` | `VfxPlaybackSpeed` | `SpectatorPlaybackScalar` |
| `0x38` | `ReplayDistortion` | `SpectatorPlaybackScalar` |

Cinq scalars indépendants : le son (Sfx/Music), l'animation, les VFX et la
distorsion du replay évoluent chacun selon leur propre courbe quand la vitesse
de lecture change.

## 3. `SpectatedPlayerOption`

Classe **imbriquée** de `UIInGameReplayController`
(`private class SpectatedPlayerOption : IEquatable<SpectatedPlayerOption>`).

| Offset | Champ |
|---:|---|
| `0x10` | `Name` (string) |
| `0x18` | `ArmyId` (uint) |

C'est un **record** généré par le compilateur : `SpectatedPlayerOption(string
Name, uint ArmyId)`, `Deconstruct(out string, out uint)`, `Equals`,
`GetHashCode`, `op_Equality`/`op_Inequality`, `<Clone>$`.

Usage : alimente la liste déroulante des joueurs spectatés
(`UIInGameReplayController.UpdateDropdown`, lambda `<>9__65_2`).

## 4. `LiveState` (enum imbriqué)

`Invalid=0`, `Live=1`, `ConsideredLive=2`, `Behind=3` : état de la lecture par
rapport au direct (retard de la caméra/du replay).

## 5. `LockedSpectatorCamera`

| Offset | Champ |
|---:|---|
| `0x10` | `_settings` (`SpectatorCameraSettings`) |
| `0x18` | `_gameServer` (`GameServerIntegration`) |
| `0x20` | `_cameraController` (`CameraController`) |
| `0x28` | `_simPlayers` (`SimPlayersBuffer`) |
| `0x30` | `_replayActions` (`List<InputActions>`) |
| `0x38`/`0x40` | `_screenSizeWorldUnits` / `_invScreenSizeWorldUnits` |
| `0x48` | `_spectatedArmyId` |
| `0x4C`–`0x58` | `_lastTargetFrame` / `_nextTargetFrame` / `_maxFramePeekedAt` / `_nextCameraCutFromLastTargetFrame` |
| `0x5C`/`0x68` | `_targetCameraPos` / `_targetCameraCutPos` |

Méthodes : `get_FramesToPeekAhead` (`0x183DDA660`), `Reset`
(`0x183DDA6E0`), `CachePresentationParameters` (`0x183DDA7D0`),
`UpdatePresentationCamera` (`0x183DDA830`), `UpdatePeekState`
(`0x183DDADF0`), `ResetPeekFrameState`, `IsPeekFrameStateDefault`,
`UpdateCameraExtents`, `GetScreenDisplacementPercentage` (`0x183DDB1D0`),
`PeekFrame` (`0x183DDB200`).

## 6. `SpectatorCameraSettings`

| Offset | Champ |
|---:|---|
| `0x10` | `SecondsToLookAhead` |
| `0x14` | `MinSecondsToTween` |
| `0x18` | `MaxSecondsToTween` |
| `0x1C` | `ScreenDisplacementCutThreshold` |

Paramètre le lissage de la caméra spectateur (anticipation, durée de tween,
seuil de coupe).

---

## 7. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `GetScaledValue` (flag + log) | prouvé | `0x183DE1290` |
| `SpectatorPlaybackSettings` (5 scalars) | prouvé | `_dis_replay` / source |
| `SpectatedPlayerOption` (record) | prouvé | `UIInGameReplayController.cs` |
| `LiveState` | prouvé | source |
| `LockedSpectatorCamera` | prouvé | `0x183DDA830` / `0x183DDB200` |

**État** : complet.

---

## 8. Voir aussi

- [`services/01_spectateur.md`](services/01_spectateur.md)
- [`../RGame/09_replay.md`](../RGame/09_replay.md)