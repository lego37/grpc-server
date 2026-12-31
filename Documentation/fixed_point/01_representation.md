# 01 — Représentation fixed-point

**Rôle** : décrire le format binaire des nombres fixes.

---

## 1. Deux précisions

| Type | Backing | Shift | One | Pi | E |
|---|---|---|---|---|---|
| `F32` / `Fixed32` | `int` | **16** | `65536` | `205887` | `178145` |
| `F64` / `Fixed64` | `long` | **32** | `4294967296` | `13493037705` | `11674931555` |

- **Q16.16** : 16 bits entiers + 16 bits fractionnaires (plage ~±32768,
  résolution 1/65536 ≈ 0.0000153).
- **Q32.32** : 32 bits entiers + 32 bits fractionnaires (plage ~±2.1 milliards,
  résolution 1/2³² ≈ 2.3×10⁻¹⁰).

La valeur réelle est `Raw / 2^Shift`.

## 2. `F32` (FixMath)

```csharp
public struct F32 : IComparable<F32>, IEquatable<F32>
{
    public int Raw;                 // 0x0
    public float  Float  { get; }   // Raw / 65536f
    public double Double { get; }   // Raw / 65536.0
    // constantes statiques : Zero, One, Neg1, Half, Two, Three, Four,
    // Pi, Pi2, PiHalf, E, MaxValue, MinValue
}
```

## 3. `F64` (FixMath)

```csharp
public struct F64 : IComparable<F64>, IEquatable<F64>
{
    public long Raw;                // 0x0
    // Float / Double ; constantes statiques (Shift 32)
}
```

## 4. `Fixed32` / `Fixed64` (FixPointCS)

Classes **statiques** de constantes et de fonctions :

| Constante | `Fixed32` | `Fixed64` |
|---|---:|---:|
| `Shift` | 16 | 32 |
| `One` | 65536 | 4294967296 |
| `Half` | 32768 | 2147483648 |
| `Two` | 131072 | 8589934592 |
| `Three` | 196608 | 12884901888 |
| `Four` | 262144 | 17179869184 |
| `Neg1` | -65536 | -4294967296 |
| `Pi` | 205887 | 13493037705 |
| `PiHalf` | 102943 | 6746518852 |
| `Pi2` | 411774 | 26986075409 |
| `E` | 178145 | 11674931555 |
| `IntegerMask` | -65536 | -4294967296 |
| `FractionMask` | 65535 | 4294967295 |
| `MaxValue` | 2147483647 | 9223372036854775807 |
| `MinValue` | -2147483648 | -9223372036854775808 |

Constantes internes : `RCP_LN2`, `RCP_LOG2_E`, `RCP_TWO_PI` (`Fixed32`) /
`RCP_HALF_PI` (`Fixed64`).

## 5. Réimplémentation

```csharp
public readonly struct F32
{
    public const int Shift = 16;
    public const int One = 1 << Shift;          // 65536
    public const float OneF = 65536f;
    public readonly int Raw;
    public F32(int raw) => Raw = raw;
    public static F32 FromFloat(float v) => new((int)(v * OneF + (v >= 0 ? 0.5f : -0.5f)));
    public float Float => Raw / OneF;
    public static F32 operator +(F32 a, F32 b) => new(a.Raw + b.Raw);
    public static F32 operator *(F32 a, F32 b) => new((int)(((long)a.Raw * b.Raw) >> Shift));
    public static F32 operator /(F32 a, F32 b) => new((int)(((long)a.Raw << Shift) / b.Raw));
}
```

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Shift=16` / `Shift=32` | prouvé | `Fixed32.cs` / `Fixed64.cs` |
| constantes | prouvé | sources |
| `F32.Raw` int / `F64.Raw` long | prouvé | `_fixed_api.u8.txt` |

**État** : complet.

---

## 7. Voir aussi

- [`services/01_fixmath.md`](services/01_fixmath.md)
- [`03_fonctions_math.md`](03_fonctions_math.md)