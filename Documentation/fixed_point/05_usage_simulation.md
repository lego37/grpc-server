# 05 — Usage dans la simulation

**Rôle** : dire où le fixed-point est réellement utilisé (et où il ne l'est pas).

---

## 1. Ce qui est prouvé

| Fait | Preuve |
|---|---|
| Les `F32`/`F64` ne sont référencés que dans `RGame.FMath` (9 fichiers) | scan de tous les `RGame*` : seul `RGame.FMath` contient `F32`/`F64` |
| Le temps de simulation est un **`long` fixed64** | `GameTimeConversion.FloatTimeToFixed64Time` (`0x183AFE3F0`) renvoie `long` |
| `GameTimeConversion.RawTickDelta` | `long` (pas de `F64`) |

Donc :

- **le contrat de simulation** utilise des **entiers fixes bruts** (`long` Q32.32)
  via `GameTimeConversion`, documenté dans
  [`../entity_config/12_conversion_config.md`](../entity_config/12_conversion_config.md) ;
- **`F32`/`F64`/vecteurs/quaternion** forment une **bibliothèque mathématique
  autonome** (convertibles en float/double), non référencée par le code
  `Uncapped` du build retail. Elle est disponible pour du code déterministe
  (outils, extensions) mais n'est pas le chemin actuel de la simulation.

## 2. `GameTimeConversion`

```csharp
public static class GameTimeConversion
{
    public static readonly long RawTickDelta;               // 0x0
    public static long FloatTimeToFixed64Time(float t);     // 0x183AFE3F0
}
```

`RawTickDelta` est le pas de tick en fixed64 (Q32.32). Le temps est stocké
comme `long` (fixe) pour être **déterministe** entre machines.

## 3. Déterminisme

L'intérêt du fixed-point : les opérations sont **entières**, donc reproductibles
bit-à-bit (pas de variation de `float` selon CPU/compilateur). La simulation
rejoue donc à l'identique (replay, lockstep).

## 4. Quand utiliser quoi

| Besoin | Utiliser |
|---|---|
| temps de simulation | `long` fixed64 (`GameTimeConversion`) |
| maths déterministes générales | `F32`/`F64` (+ vecteurs/quaternion) |
| rendu / interpolation visuelle | `float`/`double` natifs (convertir via `.Float`/`.Double`) |
| API bas niveau | `Fixed32`/`Fixed64` + `FixedUtil` |

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `F32`/`F64` seulement dans `RGame.FMath` | prouvé | scan des `RGame*` |
| temps = fixed64 | prouvé | `0x183AFE3F0` / `GameTimeConversion.cs` |
| `RawTickDelta` long | prouvé | `GameTimeConversion.cs` |

**État** : complet.

---

## 6. Voir aussi

- [`04_conversions.md`](04_conversions.md)
- [`../entity_config/12_conversion_config.md`](../entity_config/12_conversion_config.md)
- [`../RGame/09_replay.md`](../RGame/09_replay.md)