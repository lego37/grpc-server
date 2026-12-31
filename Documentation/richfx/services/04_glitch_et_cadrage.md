# services/04 — Glitch, cadrage et overlay (19)

**Namespace** : `IE.RichFX`. **État** : **complet**. **Types** : 19.

| Type | Genre | Champs (offset) |
|---|---|---|
| `Glitch` | effet | `block`@`0x48`, `drift`@`0x50`, `jitter`@`0x58`, `jump`@`0x60`, `shake`@`0x68`, `_material`@`0x70`, `_prevTime`@`0x78`, `_jumpTime`@`0x7C`, `_blockTime`@`0x80`, `_blockSeed1`@`0x84`, `_blockSeed2`@`0x88`, `_blockStride`@`0x8C` |
| `ShaderIDs` | classe imbriquée (`Glitch`) | IDs shader |
| `ScreenGlitch` | effet | `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLerp`@`0x70`, `m_Material`@`0x78` |
| `ScreenFuzz` | effet | `intensity`@`0x48`, `m_Material`@`0x50` |
| `RGBDistortion` | effet | `intensity`@`0x48`, `speed`@`0x50`, `m_Material`@`0x58` |
| `RGBSplit` | effet | `intensity`@`0x48`, `angle`@`0x50`, `m_Material`@`0x58` |
| `Scanlines` | effet | `intensity`@`0x48`, `noise`@`0x50`, `count`@`0x58`, `m_Material`@`0x60` |
| `ChromaLines` | effet | `intensity`@`0x48`, `scanlinesIntensity`@`0x50`, `speed`@`0x58`, `scanlinesCount`@`0x60`, `m_Material`@`0x68` |
| `Sharpen` | effet | `intensity`@`0x48`, `m_Material`@`0x50` |
| `Slice` | effet | `rowCount`@`0x48`, `angle`@`0x50`, `displacement`@`0x58`, `randomSeed`@`0x60`, `_material`@`0x68` |
| `LetterBox` | effet | `enabled`@`0x48`, `color`@`0x50`, `aspectRatioType`@`0x58`, `customAspect`@`0x60`, `m_Material`@`0x68`, `aspect`@`0x70` |
| `AspectRatioParameter` | param | `VolumeParameter<AspectRatioType>` |
| `AspectRatioType` | enum | `OneOne=0`, `FiveFour=1`, `FourThree=2`, `ThreeTwo=3`, `SixteenNine=4`, `SixteenTen=5`, `TwentyOneNine=6`, `Custom=7` |
| `Overlay` | effet | `sourceType`@`0x48`, `blendMode`@`0x50`, `opacity`@`0x58`, `color`@`0x60`, `gradient`@`0x68`, `angle`@`0x70`, `texture`@`0x78`, `sourceAlpha`@`0x80`, `_gradientCache`@`0x88`, `m_Material`@`0x90` |
| `BlendMode` | enum | `Normal=0`, `Screen=1`, `Overlay=2`, `Multiply=3`, `SoftLight=4`, `HardLight=5` |
| `BlendModeParameter` | param | `VolumeParameter<BlendMode>` |
| `SourceType` | enum | `Color=0`, `Gradient=1`, `Texture=2` |
| `SourceTypeParameter` | param | `VolumeParameter<SourceType>` |
| `LowLightCam` | effet | `enabled`@`0x48`, `vignetteIntensity`@`0x50`, `noiseIntensity`@`0x58`, `contrast`@`0x60`, `brightness`@`0x68`, `m_Material`@`0x70` |
| `RichFXExampleSceneController` | MonoBehaviour | `effectCategoryDropdown`@`0x20`, `postProcessVolumes`@`0x28`, `combinationVolumes`@`0x30`, ... |

## Comportement prouvé

- `Glitch` est **stateful** (état temporel + graine pseudo-aléatoire).
- `Overlay` combine `SourceType` × `BlendMode` (couleur/dégradé/texture).

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_richfx_api.u8.txt` |
| enums | prouvé | `LetterBox.cs` / `Overlay.cs` |

**État** : complet.

---

## Voir aussi

- [`../05_glitch_et_cadrage.md`](../05_glitch_et_cadrage.md)