# 04 — Conversions

**Rôle** : décrire les conversions float/double/int ↔ fixed-point.

---

## 1. Depuis le float/double

| Source | `F32` | `F64` |
|---|---|---|
| `int` | `FromInt(int)` | `FromInt(int)` |
| `float` | `FromFloat(float)` | `FromFloat(float)` |
| `double` | `FromDouble(double)` | `FromDouble(double)` |
| brut | `FromRaw(int)` | `FromRaw(long)` |

```csharp
public static F32 FromFloat(float v)  => new F32((int)(v * 65536f));
public static F64 FromDouble(double v) => new F64((long)(v * 4294967296.0));
```

> L'arrondi exact (troncature vs arrondi au plus proche) est porté par le corps
> de `FromFloat`/`FromDouble` (stub) ; la structure Q16.16/Q32.32 est **prouvée**
> par `Shift`/`One`.

## 2. Vers le float/double

| Propriété | Sens |
|---|---|
| `F32.Float` | `Raw / 65536f` |
| `F32.Double` | `Raw / 65536.0` |
| `F64.Float` / `F64.Double` | `Raw / 4294967296.0` |

## 3. Entre précisions

```csharp
public F32(F64 v);              // F64 -> F32
public static F32 FromF64(F64 v);
// F64 dispose de FromF32(F32) symétrique
```

`F32(F64)` décale le `Raw` de 16 bits (Q32.32 → Q16.16).

## 4. Temps de simulation

Le temps de jeu est un **fixed64** : `GameTimeConversion.FloatTimeToFixed64Time`
(`0x183AFE3F0`) convertit un `float` (secondes) en fixed64. Voir
[`../entity_config/12_conversion_config.md`](../entity_config/12_conversion_config.md).

## 5. Réimplémentation

```csharp
public readonly struct F64
{
    public const int Shift = 32;
    public const double One = 4294967296.0;
    public readonly long Raw;
    public static F64 FromDouble(double v) => new((long)(v * One));
    public double Double => Raw / One;
    public static explicit operator F32(F64 v)
        => F32.FromRaw((int)(v.Raw >> (F64.Shift - F32.Shift)));
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| conversions | prouvé | `_fixed_api.u8.txt` |
| `GameTimeConversion` | prouvé | `0x183AFE3F0` |
| `Shift` 16/32 | prouvé | `Fixed32.cs` / `Fixed64.cs` |

**État** : complet.

---

## 7. Voir aussi

- [`services/01_fixmath.md`](services/01_fixmath.md)
- [`fonctions/01_conversions.md`](fonctions/01_conversions.md)