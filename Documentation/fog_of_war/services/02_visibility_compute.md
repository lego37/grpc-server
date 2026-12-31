# services/02 — Visibilité et blur

**Namespace** : `Uncapped.FogOfWar`. **État** : **complet**. **Types** : 3.

| Type | Champs (offset) | Rôle |
|---|---|---|
| `VisibilityRendererCompute` | `_map`@`0x10`, `_maskTexture`@`0x30`, `_visibilityShader`@`0x38`, `_unitVisionRanges`@`0x40`, `_unitCount`@`0x48`, `_unitVisionRangeBuffer`@`0x50` | masque GPU |
| `Blur` | `_target`@`0x10`, `_source`@`0x18`, `_blurMaterial`@`0x20` | lissage |
| `BlurType` | enum | `Gaussian3=0`, `Gaussian5=1`, `Antialias=2` |

---

## `VisibilityRendererCompute`

| Méthode | VA |
|---|---|
| `Init(MapInfo)` | `0x183DA37B0` |
| `QueueUnit(Vector3, float)` | `0x183DA3F50` |
| `FireGpuCompute()` | `0x183DA3D10` |
| `Draw()` | `0x183DA3CF0` |
| `ClearUnits()` | `0x18345A6C0` |
| `OnDestroy()` | `0x183DA3B70` |

Constantes : `MaxFoWUnitCount = 2000`, `ThreadGroupDimention = 8`.

## `Blur`

`Apply(tex, resolution, amount, iterations, type)` — `0x183D9E150` :
`_BlurAmount`, `GAUSSIAN3`/`GAUSSIAN5`/`ANTIALIAS`, `Graphics.Blit`.

## Réimplémentation

Voir [`../10_visibility_compute.md`](../10_visibility_compute.md) §5 et
[`../11_overlay_et_blur.md`](../11_overlay_et_blur.md) §5.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `RenderTexture` + `ComputeBuffer` | prouvé | `0x183DA37B0` |
| upload/dispatch | prouvé | `0x183DA3D10` |
| blur par mots-clés | prouvé | `0x183D9E150` |

**État** : complet.

---

## Voir aussi

- [`../10_visibility_compute.md`](../10_visibility_compute.md)
- [`../11_overlay_et_blur.md`](../11_overlay_et_blur.md)