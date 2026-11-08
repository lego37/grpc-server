# services/03 — Blur et déformation (18)

**Namespace** : `IE.RichFX`. **État** : **complet**. **Types** : 18.

| Type | Champs (offset) |
|---|---|
| `DirectionalBlur` | `intensity`@`0x48`, `angle`@`0x50`, `sampleCount`@`0x58`, `m_Material`@`0x60` |
| `RadialBlur` | `intensity`@`0x48`, `centerX`@`0x50`, `centerY`@`0x58`, `radius`@`0x60`, `samples`@`0x68`, `m_Material`@`0x70` |
| `GaussianBlur` | `intensity`@`0x48`, `m_Material`@`0x50` |
| `SimpleGaussianBlur` | `intensity`@`0x48`, `m_Material`@`0x50` |
| `SimpleFrostedGlass` | `intensity`@`0x48`, `m_Material`@`0x50` |
| `TextureDistortion` | `intensity`@`0x48`, `speed`@`0x50`, `distortionTexture`@`0x58`, `m_Material`@`0x60` |
| `DisplaceView` | `amount`@`0x48`, `m_Material`@`0x50` |
| `Wobble` | `amplitude`@`0x48`, `speed`@`0x50`, `frequence`@`0x58`, `m_Material`@`0x60` |
| `Underwater` | `amount`@`0x48`, `speed`@`0x50`, `m_Material`@`0x58` |
| `Distort` | `speed`@`0x48`, `amplitude`@`0x50`, `fractionX`@`0x58`, `fractionY`@`0x60`, `m_Material`@`0x68` |
| `Zoom` | `scale`@`0x48`, `centerX`@`0x50`, `centerY`@`0x58`, `m_Material`@`0x60` |
| `Pixelate` | `intensity`@`0x48`, `m_Material`@`0x50` |
| `Oil` | `intensity`@`0x48`, `m_Material`@`0x50` |
| `SketchMotion` | `sketchiness`@`0x48`, `speed`@`0x50`, `motionAmount`@`0x58`, `baseModifier`@`0x60`, `invert`@`0x68`, `colored`@`0x70`, `m_Material`@`0x78` |
| `PencilSketch` | `steps`@`0x48`, `tolerance`@`0x50`, `m_Material`@`0x58` |
| `SimpleOutline` | `intensity`@`0x48`, `threshold`@`0x50`, `m_Material`@`0x58` |
| `EdgeDetection` | `threshold`@`0x48`, `m_Material`@`0x50` |
| `ColorEdges` | `intensity`@`0x48`, `edgeWidth`@`0x50`, `edgeColor`@`0x58`, `m_Material`@`0x60` |

## Comportement prouvé

- Contrat HDRP commun (`Setup`/`Render`/`IsActive`/`Cleanup`).
- `DirectionalBlur` : `intensity`, `angle` (degrés), `sampleCount`.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_richfx_api.u8.txt` |

**État** : complet.

---

## Voir aussi

- [`../04_blur_et_deformation.md`](../04_blur_et_deformation.md)