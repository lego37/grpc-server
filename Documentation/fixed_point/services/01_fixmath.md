# services/01 — FixMath (9)

**Namespace** : `FixMath`. **État** : **complet**. **Types** : 9.

| Type | Genre | Champs (offset) | Précision |
|---|---|---|---|
| `F32` | struct (`IComparable`, `IEquatable`) | `Raw`@`0x0` (int) | Q16.16 |
| `F32Vec2` | struct | `RawX`@`0x0`, `RawY`@`0x4` | Q16.16 |
| `F32Vec3` | struct | `RawX`@`0x0`, `RawY`@`0x4`, `RawZ`@`0x8` | Q16.16 |
| `F32Vec4` | struct | `RawX`@`0x0`, `RawY`@`0x4`, `RawZ`@`0x8`, `RawW`@`0xC` | Q16.16 |
| `F64` | struct | `Raw`@`0x0` (long) | Q32.32 |
| `F64Vec2` | struct | `RawX`@`0x0`, `RawY`@`0x8` | Q32.32 |
| `F64Vec3` | struct | `RawX`@`0x0`, `RawY`@`0x8`, `RawZ`@`0x10` | Q32.32 |
| `F64Vec4` | struct | `RawX`@`0x0`, `RawY`@`0x8`, `RawZ`@`0x10`, `RawW`@`0x18` | Q32.32 |
| `F64Quat` | struct | `RawX`@`0x0`, `RawY`@`0x8`, `RawZ`@`0x10`, `RawW`@`0x18` | Q32.32 |

## Comportement

- `F32` : `Float`/`Double`, constantes `Zero/One/Neg1/Half/Two/Three/Four/Pi/Pi2/PiHalf/E/MaxValue/MinValue`, opérateurs, `Sqrt/Sin/Cos/...` (+ `Fast`/`Fastest`).
- `F64` : idem en Q32.32.
- Vecteurs : `Dot`, `Cross`, `Length`, `Distance`, `Normalize`, `Lerp`, `Clamp`, constantes d'axes.
- `F64Quat` : `FromAxisAngle`, `FromYawPitchRoll`, `Multiply`, `Slerp`, `RotateVector`, `LookRotation`, `Inverse`.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fixed_api.u8.txt` |
| `Shift` 16/32 | prouvé | `Fixed32.cs` / `Fixed64.cs` |

**État** : complet.

---

## Voir aussi

- [`../01_representation.md`](../01_representation.md)
- [`../02_vecteurs_et_quaternions.md`](../02_vecteurs_et_quaternions.md)