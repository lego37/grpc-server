# services/01 — Bloom et streaks (3)

**Namespace** : `IE.RichFX`. **État** : **complet**. **Types** : 3.

| Type | Genre | Champs (offset) | Rôle |
|---|---|---|---|
| `BloomStreak` | class (`CustomPostProcessVolumeComponent`) | `threshold`@`0x48`, `stretch`@`0x50`, `intensity`@`0x58`, `tint`@`0x60`, `hueShift`@`0x68`, `_material`@`0x70`, `_prop`@`0x78`, `_pyramids`@`0x80` | bloom en étoile |
| `ShaderIDs` | classe imbriquée | `Color`@`0`, `HighTexture`@`4`, `InputTexture`@`8`, `Intensity`@`C`, `SourceTexture`@`10`, `Stretch`@`14`, `Threshold`@`18` | IDs de propriétés shader |
| `StreakPyramid` | class | `_baseWidth`@`0x10`, `_baseHeight`@`0x14`, `_mips`@`0x18` | pyramide de mips (RTHandle) |

## Comportement prouvé

- `BloomStreak.Setup` (`0x1807EA150`) : `CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak")`.
- `StreakPyramid` : `CheckSize`, `Reallocate`, `Release`, `get_Item`.
- `IsActive` (`0x1807EA040`), `Render` (`0x1807EA360`).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| shader + matériau | prouvé | `0x1807EA150` |
| champs/offsets | prouvé | `_richfx_api.u8.txt` |

**État** : complet.

---

## Voir aussi

- [`../02_bloom_et_streaks.md`](../02_bloom_et_streaks.md)