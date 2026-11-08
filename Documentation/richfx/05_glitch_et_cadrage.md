# 05 — Glitch, cadrage et overlay (19)

**Rôle** : décrire les effets de glitch, de cadrage et d'overlay.

---

## 1. Glitch et distorsions chromatiques

| Effet | Paramètres (offset) |
|---|---|
| `Glitch` | `block`@`0x48`, `drift`@`0x50`, `jitter`@`0x58`, `jump`@`0x60`, `shake`@`0x68`, `_material`@`0x70`, `_prevTime`@`0x78`, `_jumpTime`@`0x7C`, `_blockTime`@`0x80`, `_blockSeed1`@`0x84`, `_blockSeed2`@`0x88`, `_blockStride`@`0x8C` |
| `ScreenGlitch` | `intensity`@`0x48`, `speed`@`0x50`, `xDisplacement`@`0x58`, `randomInferencePower`@`0x60`, `linePower`@`0x68`, `colorLerp`@`0x70` |
| `ScreenFuzz` | `intensity`@`0x48` |
| `RGBDistortion` | `intensity`@`0x48`, `speed`@`0x50` |
| `RGBSplit` | `intensity`@`0x48`, `angle`@`0x50` |
| `Scanlines` | `intensity`@`0x48`, `noise`@`0x50`, `count`@`0x58` |
| `ChromaLines` | `intensity`@`0x48`, `scanlinesIntensity`@`0x50`, `speed`@`0x58`, `scanlinesCount`@`0x60` |
| `Sharpen` | `intensity`@`0x48` |
| `Slice` | `rowCount`@`0x48`, `angle`@`0x50`, `displacement`@`0x58`, `randomSeed`@`0x60` |
| `LowLightCam` | `enabled`@`0x48`, `vignetteIntensity`@`0x50`, `noiseIntensity`@`0x58`, `contrast`@`0x60`, `brightness`@`0x68` |

`Glitch` maintient un état temporel (`_prevTime`, `_jumpTime`, `_blockTime`) et
un générateur pseudo-aléatoire (`_blockSeed1/2`, `_blockStride`) : c'est le seul
effet **stateful** aniamé côté managé.

## 2. Cadrage (`LetterBox`)

| Offset | Champ |
|---:|---|
| `0x48` | `enabled` (`BoolParameter`) |
| `0x50` | `color` (`ColorParameter`) |
| `0x58` | `aspectRatioType` (`AspectRatioParameter`) |
| `0x60` | `customAspect` (`FloatParameter`) |
| `0x68` | `m_Material` |
| `0x70` | `aspect` (float) |

### `AspectRatioType`

`OneOne=0`, `FiveFour=1`, `FourThree=2`, `ThreeTwo=3`, `SixteenNine=4`,
`SixteenTen=5`, `TwentyOneNine=6`, `Custom=7`.

`AspectRatioParameter` = `VolumeParameter<AspectRatioType>`.

## 3. Overlay

| Offset | Champ |
|---:|---|
| `0x48` | `sourceType` (`SourceTypeParameter`) |
| `0x50` | `blendMode` (`BlendModeParameter`) |
| `0x58` | `opacity` |
| `0x60` | `color` |
| `0x68` | `gradient` (`GradientParameter`) |
| `0x70` | `angle` |
| `0x78` | `texture` (`TextureParameter`) |
| `0x80` | `sourceAlpha` (`BoolParameter`) |
| `0x88` | `_gradientCache` (`GradientColorKey[]`) |
| `0x90` | `m_Material` |

### `BlendMode`

`Normal=0`, `Screen=1`, `Overlay=2`, `Multiply=3`, `SoftLight=4`,
`HardLight=5`.

### `SourceType`

`Color=0`, `Gradient=1`, `Texture=2`.

`BlendModeParameter` = `VolumeParameter<BlendMode>` ;
`SourceTypeParameter` = `VolumeParameter<SourceType>`.

## 4. Scène de démonstration

`RichFXExampleSceneController` (`MonoBehaviour`) : `effectCategoryDropdown`
(`Dropdown`), `postProcessVolumes`/`combinationVolumes` (`Volume[]`),
`effectNameText`, `next/previous` (`NextButton`/`PreviousButton`), coroutines
`ActivateCombinationVolumeRoutine`/`AutoIncrementEffects`.

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_richfx_api.u8.txt` |
| enums (`AspectRatioType`, `BlendMode`, `SourceType`) | prouvé | `LetterBox.cs` / `Overlay.cs` |

**État** : complet.

---

## 6. Voir aussi

- [`services/04_glitch_et_cadrage.md`](services/04_glitch_et_cadrage.md)