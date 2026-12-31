# services/01 — Spectateur (2)

**Namespace** : `Uncapped`. **État** : **complet**. **Types** : 2.

| Type | Genre | Champs (offset) | Méthode |
|---|---|---|---|
| `SpectatorPlaybackScalar` | class | `LogScalar`@`0x10`, `UseTruePlaybackScalingInSloMo`@`0x14` | `GetScaledValue(float)` `0x183DE1290` |
| `SpectatedPlayerOption` | class imbriquée privée (`UIInGameReplayController`) | `Name`@`0x10`, `ArmyId`@`0x18` | record : `Equals`, `op_Equality`, `Deconstruct` |

## `SpectatorPlaybackScalar`

```csharp
[Range(0.05, 1)] public float LogScalar;              // 0x10
public bool UseTruePlaybackScalingInSloMo;            // 0x14
public float GetScaledValue(float playbackSpeed);     // 0x183DE1290
```

- flag vrai **et** `speed < 1` → échelle **linéaire 1:1** ;
- sinon → échelle **logarithmique** bornée par `LogScalar`.

## `SpectatedPlayerOption`

```csharp
private class SpectatedPlayerOption : IEquatable<SpectatedPlayerOption>
{
    public string Name { get; set; }    // 0x10
    public uint ArmyId { get; set; }    // 0x18
    public SpectatedPlayerOption(string Name, uint ArmyId);
    public void Deconstruct(out string Name, out uint ArmyId);
    // Equals / GetHashCode / op_Equality / op_Inequality (record)
}
```

Types liés (déjà documentés ailleurs) : `SpectatorPlaybackSettings` (5
scalars), `LockedSpectatorCamera`, `SpectatorCameraSettings`, `LiveState`.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `GetScaledValue` | prouvé | `0x183DE1290` |
| champs scalar | prouvé | `_dis_replay` / source |
| record `SpectatedPlayerOption` | prouvé | `UIInGameReplayController.cs` |

**État** : complet.

---

## Voir aussi

- [`../01_spectateur.md`](../01_spectateur.md)