# 01 — Cartographie de la bibliothèque

**Rôle** : inventaire des **60 types** `IE.RichFX` et de leurs familles.

---

## 1. Contrat commun des effets

Chaque effet (sauf les utilitaires) suit le même contrat :

```csharp
[VolumeComponentMenu("...")]  // ouéquivalent
public sealed class <Effet> : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    // paramètres VolumeParameter à partir de +0x48
    private Material m_Material;

    public override void Setup();                    // charge le shader
    public override void Render(CommandBuffer cmd, HDCamera camera,
                                RTHandle source, RTHandle destination);
    public override bool IsActive();                 // souvent paramètre > 0
    public override void Cleanup();                  // CoreUtils.Destroy(m_Material)
    public override CustomPostProcessInjectionPoint injectionPoint { get; }
}
```

## 2. Shader

Chaque effet charge `Hidden/InanEvin/RichFX/<Effet>` :

| Effet | API du chargement | Preuve |
|---|---|---|
| `BloomStreak` | `CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak")` (`0x1849C8130`) | `0x1807EA150` |
| `GrayScale` | `Shader.Find("Hidden/InanEvin/RichFX/GrayScale")` (`0x185041F50`) + `new Material` (`0x185047720`) | `0x1807F3450` |

## 3. Injection

`CustomPostProcessInjectionPoint` (`injectionPoint`) place l'effet dans le
pipeline HDRP (`BeforePostProcess` / `AfterPostProcess`).

---

## 4. Les 60 types

| Type | Genre | Famille | Champs (offset) |
|---|---|---|---|
| `BloomStreak` | class | Bloom et streaks | threshold:ClampedFloatParameter@0x48 ; stretch:ClampedFloatParameter@0x50 ; intensity:ClampedFloatParameter@0x58 ; tint:ColorParameter@0x60 ; hueShift:ClampedFloatParameter@0x68 ; _material:Material@0x70 ; _prop:MaterialPropertyBlock@0x78 ; _pyramids:Dictionary<Int32, StreakPyramid>@0x80 |
| `ShaderIDs` | class | Bloom et streaks | Color:int@0x0 ; HighTexture:int@0x4 ; InputTexture:int@0x8 ; Intensity:int@0xC ; SourceTexture:int@0x10 ; Stretch:int@0x14 ; Threshold:int@0x18 |
| `StreakPyramid` | class | Bloom et streaks | _baseWidth:int@0x10 ; _baseHeight:int@0x14 ; _mips:ValueTuple<RTHandle, RTHandle>[]@0x18 |
| `ColorEdges` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; edgeWidth:ClampedFloatParameter@0x50 ; edgeColor:ColorParameter@0x58 ; m_Material:Material@0x60 |
| `DirectionalBlur` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; angle:ClampedFloatParameter@0x50 ; sampleCount:ClampedIntParameter@0x58 ; m_Material:Material@0x60 |
| `DisplaceView` | class | Blur et deformation | amount:Vector2Parameter@0x48 ; m_Material:Material@0x50 |
| `Distort` | class | Blur et deformation | speed:FloatParameter@0x48 ; amplitude:ClampedFloatParameter@0x50 ; fractionX:FloatParameter@0x58 ; fractionY:FloatParameter@0x60 ; m_Material:Material@0x68 |
| `EdgeDetection` | class | Blur et deformation | threshold:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `GaussianBlur` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `Oil` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `PencilSketch` | class | Blur et deformation | steps:IntParameter@0x48 ; tolerance:ClampedFloatParameter@0x50 ; m_Material:Material@0x58 |
| `Pixelate` | class | Blur et deformation | intensity:IntParameter@0x48 ; m_Material:Material@0x50 |
| `RadialBlur` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; centerX:ClampedFloatParameter@0x50 ; centerY:ClampedFloatParameter@0x58 ; radius:ClampedFloatParameter@0x60 ; samples:ClampedIntParameter@0x68 ; m_Material:Material@0x70 |
| `SimpleFrostedGlass` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `SimpleGaussianBlur` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `SimpleOutline` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; threshold:ClampedFloatParameter@0x50 ; m_Material:Material@0x58 |
| `SketchMotion` | class | Blur et deformation | sketchiness:ClampedFloatParameter@0x48 ; speed:ClampedFloatParameter@0x50 ; motionAmount:ClampedFloatParameter@0x58 ; baseModifier:ClampedFloatParameter@0x60 ; invert:BoolParameter@0x68 ; colored:BoolParameter@0x70 ; m_Material:Material@0x78 |
| `TextureDistortion` | class | Blur et deformation | intensity:ClampedFloatParameter@0x48 ; speed:ClampedFloatParameter@0x50 ; distortionTexture:TextureParameter@0x58 ; m_Material:Material@0x60 |
| `Underwater` | class | Blur et deformation | amount:ClampedFloatParameter@0x48 ; speed:FloatParameter@0x50 ; m_Material:Material@0x58 |
| `Wobble` | class | Blur et deformation | amplitude:ClampedFloatParameter@0x48 ; speed:FloatParameter@0x50 ; frequence:FloatParameter@0x58 ; m_Material:Material@0x60 |
| `Zoom` | class | Blur et deformation | scale:ClampedFloatParameter@0x48 ; centerX:ClampedFloatParameter@0x50 ; centerY:ClampedFloatParameter@0x58 ; m_Material:Material@0x60 |
| `CGAFilter` | class | Filtres couleur | enabled:BoolParameter@0x48 ; gamma:ClampedFloatParameter@0x50 ; colorPalette:ColorPaletteTypeParam@0x58 ; m_Material:Material@0x60 |
| `ColorPalette` | enum | Filtres couleur | — |
| `ColorPaletteTypeParam` | class | Filtres couleur | — |
| `ColorPalettes` | class | Filtres couleur | colorPalettes:List<Vector4[]>@0x0 ; colorPalettes2:List<Vector4>@0x8 |
| `DitherType` | enum | Filtres couleur | — |
| `DitherTypeParameter` | class | Filtres couleur | — |
| `EGAFilter` | class | Filtres couleur | colorDetail:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `EdgeSource` | enum | Filtres couleur | — |
| `EdgeSourceParameter` | class | Filtres couleur | — |
| `EightColor` | class | Filtres couleur | _palette:Vector4[]@0x0 ; color1:ColorParameter@0x48 ; color2:ColorParameter@0x50 ; color3:ColorParameter@0x58 ; color4:ColorParameter@0x60 ; color5:ColorParameter@0x68 ; color6:ColorParameter@0x70 ; color7:ColorParameter@0x78 ; color8:ColorParameter@0x80 ; dithering:ClampedFloatParameter@0x88 ; downsampling:ClampedIntParameter@0x90 ; opacity:ClampedFloatParameter@0x98 ; _material:Material@0xA0 |
| `GrayScale` | class | Filtres couleur | intensity:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `HueSaturationInvert` | class | Filtres couleur | hueShift:ClampedFloatParameter@0x48 ; saturation:ClampedFloatParameter@0x50 ; invert:ClampedFloatParameter@0x58 ; m_Material:Material@0x60 |
| `IDs` | class | Filtres couleur | Dithering:int@0x0 ; Downsampling:int@0x4 ; InputTexture:int@0x8 ; Opacity:int@0xC ; Palette:int@0x10 |
| `Nightvision` | class | Filtres couleur | enabled:BoolParameter@0x48 ; darkness:ClampedFloatParameter@0x50 ; greenPower:ClampedFloatParameter@0x58 ; m_Material:Material@0x60 |
| `Posterize` | class | Filtres couleur | _Gamma:FloatParameter@0x48 ; _ColorCount:ClampedIntParameter@0x50 ; m_Material:Material@0x58 |
| `RainbowFlow` | class | Filtres couleur | steps:IntParameter@0x48 ; speed:ClampedFloatParameter@0x50 ; multiplier:FloatParameter@0x58 ; blackAndWhite:BoolParameter@0x60 ; m_Material:Material@0x68 |
| `Recolor` | class | Filtres couleur | edgeColor:ColorParameter@0x48 ; edgeSource:EdgeSourceParameter@0x50 ; edgeThreshold:ClampedFloatParameter@0x58 ; edgeContrast:ClampedFloatParameter@0x60 ; fillGradient:GradientParameter@0x68 ; fillOpacity:ClampedFloatParameter@0x70 ; ditherType:DitherTypeParameter@0x78 ; ditherStrength:ClampedFloatParameter@0x80 ; _material:Material@0x88 ; _cachedGradient:Gradient@0x90 ; _cachedColorKeys:GradientColorKey[]@0x98 ; _ditherType:DitherType@0xA0 ; _ditherTexture:Texture2D@0xA8 |
| `AspectRatioParameter` | class | Glitch, cadrage et overlay | — |
| `AspectRatioType` | enum | Glitch, cadrage et overlay | — |
| `BlendMode` | enum | Glitch, cadrage et overlay | — |
| `BlendModeParameter` | class | Glitch, cadrage et overlay | — |
| `ChromaLines` | class | Glitch, cadrage et overlay | intensity:ClampedFloatParameter@0x48 ; scanlinesIntensity:ClampedFloatParameter@0x50 ; speed:FloatParameter@0x58 ; scanlinesCount:IntParameter@0x60 ; m_Material:Material@0x68 |
| `Glitch` | class | Glitch, cadrage et overlay | block:ClampedFloatParameter@0x48 ; drift:ClampedFloatParameter@0x50 ; jitter:ClampedFloatParameter@0x58 ; jump:ClampedFloatParameter@0x60 ; shake:ClampedFloatParameter@0x68 ; _material:Material@0x70 ; _prevTime:float@0x78 ; _jumpTime:float@0x7C ; _blockTime:float@0x80 ; _blockSeed1:int@0x84 ; _blockSeed2:int@0x88 ; _blockStride:int@0x8C |
| `LetterBox` | class | Glitch, cadrage et overlay | enabled:BoolParameter@0x48 ; color:ColorParameter@0x50 ; aspectRatioType:AspectRatioParameter@0x58 ; customAspect:FloatParameter@0x60 ; m_Material:Material@0x68 ; aspect:float@0x70 |
| `LowLightCam` | class | Glitch, cadrage et overlay | enabled:BoolParameter@0x48 ; vignetteIntensity:ClampedFloatParameter@0x50 ; noiseIntensity:ClampedFloatParameter@0x58 ; contrast:ClampedFloatParameter@0x60 ; brightness:ClampedFloatParameter@0x68 ; m_Material:Material@0x70 |
| `Overlay` | class | Glitch, cadrage et overlay | sourceType:SourceTypeParameter@0x48 ; blendMode:BlendModeParameter@0x50 ; opacity:ClampedFloatParameter@0x58 ; color:ColorParameter@0x60 ; gradient:GradientParameter@0x68 ; angle:ClampedFloatParameter@0x70 ; texture:TextureParameter@0x78 ; sourceAlpha:BoolParameter@0x80 ; _gradientCache:GradientColorKey[]@0x88 ; m_Material:Material@0x90 |
| `RGBDistortion` | class | Glitch, cadrage et overlay | intensity:FloatParameter@0x48 ; speed:FloatParameter@0x50 ; m_Material:Material@0x58 |
| `RGBSplit` | class | Glitch, cadrage et overlay | intensity:ClampedFloatParameter@0x48 ; angle:FloatParameter@0x50 ; m_Material:Material@0x58 |
| `RichFXExampleSceneController` | class | Glitch, cadrage et overlay | effectCategoryDropdown:Dropdown@0x20 ; postProcessVolumes:Volume[]@0x28 ; combinationVolumes:Volume[]@0x30 ; effectNameText:Text@0x38 ; incrementCategory:bool@0x40 ; releaseMode:bool@0x41 ; volumeSelectedIndices:List<Int32>@0x48 ; currentSelectedVolume:int@0x50 ; categoryVolumesActive:bool@0x54 ; activeCombinationVolume:int@0x58 ; activateCombVolume:Coroutine@0x60 |
| `Scanlines` | class | Glitch, cadrage et overlay | intensity:ClampedFloatParameter@0x48 ; noise:ClampedFloatParameter@0x50 ; count:ClampedIntParameter@0x58 ; m_Material:Material@0x60 |
| `ScreenFuzz` | class | Glitch, cadrage et overlay | intensity:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `ScreenGlitch` | class | Glitch, cadrage et overlay | intensity:ClampedFloatParameter@0x48 ; speed:FloatParameter@0x50 ; xDisplacement:ClampedFloatParameter@0x58 ; randomInferencePower:FloatParameter@0x60 ; linePower:FloatParameter@0x68 ; colorLerp:ClampedFloatParameter@0x70 ; m_Material:Material@0x78 |
| `Sharpen` | class | Glitch, cadrage et overlay | intensity:ClampedFloatParameter@0x48 ; m_Material:Material@0x50 |
| `Slice` | class | Glitch, cadrage et overlay | rowCount:FloatParameter@0x48 ; angle:ClampedFloatParameter@0x50 ; displacement:ClampedFloatParameter@0x58 ; randomSeed:IntParameter@0x60 ; _material:Material@0x68 |
| `SourceType` | enum | Glitch, cadrage et overlay | — |
| `SourceTypeParameter` | class | Glitch, cadrage et overlay | — |
| `GradientColorKeyExtension` | class | Gradient et utilitaires | — |
| `GradientParameter` | class | Gradient et utilitaires | — |
| `GradientUtility` | class | Gradient et utilitaires | _defaultColorKeys:GradientColorKey[]@0x0 ; _defaultAlphaKeys:GradientAlphaKey[]@0x8 ; _colorKeyPropertyIDs:Int32[]@0x10 |

---

## 5. Familles

| Famille | Types | Fiche |
|---|---:|---|
| Bloom et streaks | 3 | [services/01_bloom_et_streaks.md](services/01_bloom_et_streaks.md) |
| Filtres couleur | 17 | [services/02_filtres_couleur.md](services/02_filtres_couleur.md) |
| Blur et déformation | 18 | [services/03_blur_et_deformation.md](services/03_blur_et_deformation.md) |
| Glitch, cadrage et overlay | 19 | [services/04_glitch_et_cadrage.md](services/04_glitch_et_cadrage.md) |
| Gradient et utilitaires | 3 | [services/05_gradient_et_utilitaires.md](services/05_gradient_et_utilitaires.md) |
| **Total** | **60** | |

---

## 6. Voir aussi

- [`02_bloom_et_streaks.md`](02_bloom_et_streaks.md)
- [`services/README.md`](services/README.md)