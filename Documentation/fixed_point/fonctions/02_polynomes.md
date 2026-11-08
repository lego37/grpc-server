# fonctions/02 — Approximations polynomiales (`FixedUtil`)

**Rôle** : prouver les approximations `*Fast`/`*Fastest`.
**État** : **complet**.

---

## 1. Rôle

`FixedUtil` (static class) fournit les approximations numériques utilisées par
les variantes `*Fast` / `*Fastest` des fonctions `F32`/`F64` et par
`Fixed32`/`Fixed64`.

## 2. Familles

| Fonction de base | Approximation | Type |
|---|---|---|
| `Atan` | `AtanPoly3Lut8`, `AtanPoly4`, `AtanPoly5Lut8` | polynomiale + LUT |
| `Exp2` | `Exp2Poly3`, `Exp2Poly4`, `Exp2Poly5` | polynomiale |
| `Log2` | `Log2Poly3Lut8/16`, `Log2Poly4Lut4/16`, `Log2Poly5`, `Log2Poly5Lut4` | polynomiale + LUT |
| `Log` | `LogPoly3Lut4/8`, `LogPoly5`, `LogPoly5Lut8` | polynomiale + LUT |
| `1/x` | `RcpPoly3Lut4`, ... | polynomiale + LUT |
| `sqrt` | `SqrtPoly3Lut8`, `RSqrtPoly3Lut16` | polynomiale + LUT |

## 3. Primitives

| Méthode | Rôle |
|---|---|
| `Qmul29(int a, int b)` | multiplication de deux valeurs Q29 |
| `Qmul30(int a, int b)` | multiplication de deux valeurs Q30 |
| `LogicalShiftRight(long v, int shift)` | décalage logique (unsigned) sûr |
| `InvalidArgument(...)` (4 surcharges) | log d'argument invalide |

Tables LUT (statiques) : `RcpPoly3Lut4Table`, `RcpPoly4Lut8Table`,
`SqrtPoly3Lut8Table`, `RSqrtPoly3Lut16Table`, `LogPoly3Lut4Table`,
`LogPoly3Lut8Table`, `LogPoly5Lut8Table`, `Log2Poly4Lut4Table`,
`Log2Poly5Lut4Table`, `Log2Poly3Lut8Table`, `Log2Poly3Lut16Table`,
`Log2Poly4Lut16Table`, `AtanPoly5Lut8Table`, `AtanPoly3Lut8Table`.

## 4. Précision

Les variantes se classent : exacte > `*Fast` > `*Fastest`. `*Fastest` utilise
les tables les plus petites (`Lut4`) ; l'exactitude est échangée contre la
vitesse.

## 5. Réimplémentation (schéma)

```csharp
public static class FixedUtil
{
    public static int Qmul29(int a, int b) => (int)(((long)a * b) >> 29);
    public static int Qmul30(int a, int b) => (int)(((long)a * b) >> 30);

    public static long LogicalShiftRight(long v, int shift)
        => (long)((ulong)v >> shift);

    // exemple : atan par polynôme + LUT
    public static int AtanPoly3Lut8(int a)
    {
        int index = (a >> 5) & 0xFF;             // 8 bits de LUT
        int frac  = a & 0x1F;
        int b0 = AtanPoly3Lut8Table[index];
        int b1 = AtanPoly3Lut8Table[index + 1];
        return b0 + ((b1 - b0) * frac >> 5);
    }
}
```

> Les polynômes exacts et les valeurs de LUT sont **des données** ; la structure
> (table + interpolation) et les noms sont **prouvés** par la source.

## 6. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| liste des fonctions | prouvé | `FixedUtil.cs` |
| tables LUT | prouvé | `FixedUtil.cs` |
| `Qmul29`/`Qmul30` | prouvé | `FixedUtil.cs` |

**État** : complet.

---

## 7. Voir aussi

- [`../03_fonctions_math.md`](../03_fonctions_math.md)
- [`../services/02_fixpointcs_et_fts.md`](../services/02_fixpointcs_et_fts.md)