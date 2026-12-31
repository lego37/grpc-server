# 02 — Vecteurs et quaternions

**Rôle** : décrire les types vectoriels fixes.

---

## 1. Structures

| Type | Champs (offset) |
|---|---|
| `F32Vec2` | `RawX`@`0x0` (int), `RawY`@`0x4` |
| `F32Vec3` | `RawX`@`0x0`, `RawY`@`0x4`, `RawZ`@`0x8` |
| `F32Vec4` | `RawX`@`0x0`, `RawY`@`0x4`, `RawZ`@`0x8`, `RawW`@`0xC` |
| `F64Vec2` | `RawX`@`0x0` (long), `RawY`@`0x8` |
| `F64Vec3` | `RawX`@`0x0`, `RawY`@`0x8`, `RawZ`@`0x10` |
| `F64Vec4` | `RawX`@`0x0`, `RawY`@`0x8`, `RawZ`@`0x10`, `RawW`@`0x18` |
| `F64Quat` | `RawX`@`0x0`, `RawY`@`0x8`, `RawZ`@`0x10`, `RawW`@`0x18` |

Chaque composante est un `F32.Raw` (int) ou `F64.Raw` (long).

## 2. API des vecteurs

Chaque `F32VecN`/`F64VecN` expose :

| Catégorie | Méthodes |
|---|---|
| constructeurs | `(F32 x, F32 y)`, `(F64 v)`, ... |
| composantes | `X`, `Y`, `Z`, `W` (get/set) |
| constantes | `Zero`, `One`, `AxisX/Y/(Z/W)`, `Right/Left/Up/Down/(Forward/Back)` |
| algèbre | `op_Addition/Subtraction/Multiply/Division`, `Dot`, `Cross` (Vec3) |
| longueur | `Length`, `LengthSqr`, `LengthFast`, `LengthFastest`, `Distance`, `DistanceFast`, `DistanceFastest` |
| normalisation | `Normalize`, `NormalizeFast`, `NormalizeFastest` |
| divers | `Clamp`, `Min`, `Max`, `Lerp`, `Abs`, `Negate`, `Equals` |
| trigonométrie composante | `Cos`, `CosFast`, `Sin`, `Exp`, `Log`, `Pow` |
| conversions | `FromFloat`, `FromDouble`, `FromInt` |

## 3. `F64Quat`

| Méthode | Rôle |
|---|---|
| `FromAxisAngle`, `FromYawPitchRoll`, `FromTwoVectors` | construction |
| `Multiply`, `Concatenate` | composition |
| `Conjugate`, `Inverse`, `InverseUnit` | inversion |
| `Normalize`, `NormalizeFast`, `NormalizeFastest` | normalisation |
| `Lerp`, `Slerp` | interpolation |
| `RotateVector(F64Vec3)` | rotation d'un vecteur |
| `LookRotation`, `LookAtRotation` | orientation |
| `Identity`, `Length`, `LengthSqr`, `Dot` | divers |

## 4. Réimplémentation (extrait)

```csharp
public readonly struct F32Vec3
{
    public readonly int RawX, RawY, RawZ;          // F32.Raw
    public F32 X => new(RawX);
    public F32 Y => new(RawY);
    public F32 Z => new(RawZ);

    public static F32 Dot(F32Vec3 a, F32Vec3 b)
        => new((int)(((long)a.RawX * b.RawX + (long)a.RawY * b.RawY
                    + (long)a.RawZ * b.RawZ) >> 16));

    public static F32Vec3 Cross(F32Vec3 a, F32Vec3 b)
        => new(F32.FromRaw((int)(((long)a.RawY * b.RawZ - (long)a.RawZ * b.RawY) >> 16)),
               F32.FromRaw((int)(((long)a.RawZ * b.RawX - (long)a.RawX * b.RawZ) >> 16)),
               F32.FromRaw((int)(((long)a.RawX * b.RawY - (long)a.RawY * b.RawX) >> 16)));
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fixed_api.u8.txt` |
| liste des méthodes | prouvé | `_fixed_api.u8.txt` |

**État** : complet.

---

## 6. Voir aussi

- [`03_fonctions_math.md`](03_fonctions_math.md)
- [`services/01_fixmath.md`](services/01_fixmath.md)