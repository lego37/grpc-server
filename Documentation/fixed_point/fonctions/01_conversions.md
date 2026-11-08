# fonctions/01 — Conversions fixed-point

**Rôle** : prouver les conversions entre formats.
**État** : **complet**.

---

## 1. Entrée (float/double/int → fixe)

| Méthode | Sens |
|---|---|
| `F32.FromFloat(float)` | float → Q16.16 |
| `F32.FromDouble(double)` | double → Q16.16 |
| `F32.FromInt(int)` | int → Q16.16 |
| `F32.FromRaw(int)` | brut → Q16.16 |
| `F64.FromFloat`, `F64.FromDouble`, `F64.FromInt`, `F64.FromRaw` | Q32.32 |
| `Fixed32.FromFloat`/`Fixed64.FromDouble` | via classes statiques |

## 2. Sortie (fixe → float/double)

| Propriété | Calcul |
|---|---|
| `F32.Float` | `Raw / 65536f` |
| `F32.Double` | `Raw / 65536.0` |
| `F64.Double` | `Raw / 4294967296.0` |

## 3. Entre précisions

```csharp
public F32(F64 v);                 // constructeur
public static F32 FromF64(F64 v);  // conversion explicite
```

`F64 → F32` : `Raw >> (32 - 16)`.

## 4. Réimplémentation

```csharp
public readonly struct F32
{
    public const int Shift = 16;
    public const float One = 65536f;
    public readonly int Raw;                       // 0x0
    public F32(int raw) => Raw = raw;
    public static F32 FromRaw(int raw) => new(raw);
    public static F32 FromInt(int v) => new(v << Shift);
    public static F32 FromFloat(float v) => new((int)MathF.Round(v * One));
    public float Float => Raw / One;
    public double Double => Raw / 65536.0;
}

public readonly struct F64
{
    public const int Shift = 32;
    public const double One = 4294967296.0;
    public readonly long Raw;                      // 0x0
    public static F64 FromDouble(double v) => new((long)Math.Round(v * One));
    public double Double => Raw / One;
}
```

## 5. Temps de simulation

`GameTimeConversion.FloatTimeToFixed64Time(float)` (`0x183AFE3F0`) renvoie un
`long` (Q32.32 brut). Voir [`../05_usage_simulation.md`](../05_usage_simulation.md).

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| méthodes de conversion | prouvé | `_fixed_api.u8.txt` |
| `Shift`/`One` | prouvé | `Fixed32.cs` / `Fixed64.cs` |
| `FloatTimeToFixed64Time` | prouvé | `0x183AFE3F0` |

**État** : complet.

---

## 7. Voir aussi

- [`../04_conversions.md`](../04_conversions.md)
- [`../services/01_fixmath.md`](../services/01_fixmath.md)