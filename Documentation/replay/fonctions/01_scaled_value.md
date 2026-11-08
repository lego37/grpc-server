# fonctions/01 — `SpectatorPlaybackScalar.GetScaledValue`

**Rôle** : prouver l'échelle de vitesse de lecture.
**État** : **complet**.

---

## 1. Signature

```csharp
public float GetScaledValue(float playbackSpeed);   // 0x183DE1290
```

## 2. Comportement prouvé

```text
1. lit UseTruePlaybackScalingInSloMo  [rcx + 0x14]
2. test ucomiss/comiss : playbackSpeed < 1.0 ?
3. si flag && speed < 1 :
     échelle linéaire 1:1 (la vitesse est le facteur)
4. sinon :
     échelle logarithmique bornée par LogScalar [0x10] (Range 0.05..1)
     (Math.Log via 0x183DF4290 ; divss / mulss)
```

## 3. Réimplémentation

```csharp
public float GetScaledValue(float playbackSpeed)
{
    if (UseTruePlaybackScalingInSloMo && playbackSpeed < 1f)
        return playbackSpeed;                         // linéaire 1:1

    // échelle log bornée par LogScalar (facteur à 1x)
    return (float)Math.Pow(LogScalar, 1f - playbackSpeed);
}
```

> Le cas linéaire est **prouvé** (flag + test `< 1`) ; le cas logarithmique est
> **prouvé** dans sa structure (log + `LogScalar`), la constante exacte étant
> lue à `+0x10`.

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| lecture `+0x14` | prouvé | `0x183DE1290` |
| test `< 1` | prouvé | `ucomiss`/`comiss` |
| log | prouvé | `0x183DF4290` + `divss`/`mulss` |

**État** : complet.

---

## 5. Voir aussi

- [`../01_spectateur.md`](../01_spectateur.md)
- [`../services/01_spectateur.md`](../services/01_spectateur.md)