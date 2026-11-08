# 03 — Fonctions mathématiques

**Rôle** : décrire l'API mathématique des trois couches.

---

## 1. `F32` / `F64` (FixMath)

Chaque opérateur existe en trois variantes : **exacte**, `*Fast` et `*Fastest`
(approximations polynomiales/LUT de `FixedUtil`).

| Catégorie | Méthodes |
|---|---|
| base | `Abs`, `Nabs`, `Sign`, `Min`, `Max`, `Clamp`, `Lerp`, `Fract`, `Floor`, `Ceil`, `Round`, `Sqrt` |
| trigonométrie | `Sin`, `Cos`, `Tan`, `Asin`, `Acos`, `Atan`, `Atan2` (+ `*Fast`, `*Fastest`) |
| exponentielle/log | `Exp`, `Exp2`, `Log`, `Log2`, `Pow` (+ `*Fast`, `*Fastest`) |
| division | `Div`, `Div2`, `DivFast`, `DivFastest` |
| conversions d'angle | `DegToRad`, `RadToDeg` |
| arrondis entiers | `FloorToInt`, `CeilToInt`, `RoundToInt` |
| opérateurs | `+ - * /`, comparaisons, `++ --` (avec `int`) |

Constructeurs : `F32(int)`, `F32(float)`, `F32(double)`, `F32(F64)`.

## 2. `Fixed32` / `Fixed64` (FixPointCS)

Classes statiques, mêmes familles d'opérations, en API statique :

```csharp
public static class Fixed32
{
    public const int Shift = 16, One = 65536, Pi = 205887, E = 178145;
    public static int Abs(int x);
    public static int A cos(int x);      // Acos, AcosFast
    public static int Atan2(int y, int x);
    public static int Div(int a, int b);
    public static int Sqrt(int x);
    // ...
}
```

## 3. `FixedUtil` (approximations)

| Groupe | Fonctions |
|---|---|
| atan | `AtanPoly3Lut8`, `AtanPoly4`, `AtanPoly5Lut8` |
| exp2 | `Exp2Poly3`, `Exp2Poly4`, `Exp2Poly5` |
| log2 | `Log2Poly3Lut8`, `Log2Poly3Lut16`, `Log2Poly4Lut4`, `Log2Poly4Lut16`, `Log2Poly5`, `Log2Poly5Lut4` |
| log | `LogPoly3Lut4`, `LogPoly3Lut8`, `LogPoly5`, `LogPoly5Lut8` |
| reciprocal | `RcpPoly3Lut4`, ... |
| sqrt | `SqrtPoly3Lut8`, `RSqrtPoly3Lut16` |
| multiplication Q | `Qmul29(int,int)`, `Qmul30(int,int)` |
| utilitaire | `LogicalShiftRight(long, int)` |
| erreurs | `InvalidArgument(...)` (+ handlers `InvalidArgumentHandler32/32_32/64/64_64`) |

Tables LUT : `RcpPoly3Lut4Table`, `RcpPoly4Lut8Table`, `SqrtPoly3Lut8Table`,
`RSqrtPoly3Lut16Table`, `LogPoly3Lut4Table`, `LogPoly3Lut8Table`,
`LogPoly5Lut8Table`, `Log2Poly4Lut4Table`, `Log2Poly5Lut4Table`,
`Log2Poly3Lut8Table`, `Log2Poly3Lut16Table`, `Log2Poly4Lut16Table`,
`AtanPoly5Lut8Table`, `AtanPoly3Lut8Table`.

## 4. `Qmul29` / `Qmul30`

`Qmul29(a,b)` multiplie deux valeurs au format Q? (29 bits) ; `Qmul30` idem en
30 bits. Ce sont les primitives des approximations polynomiales.

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| API F32/F64 | prouvé | `_fixed_api.u8.txt` |
| constantes | prouvé | `Fixed32.cs` / `Fixed64.cs` |
| API FixedUtil | prouvé | `FixedUtil.cs` |

**État** : complet.

---

## 6. Voir aussi

- [`01_representation.md`](01_representation.md)
- [`fonctions/02_polynomes.md`](fonctions/02_polynomes.md)