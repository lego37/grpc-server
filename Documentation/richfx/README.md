# RichFX — effets d'image

**But** : documenter la bibliothèque d'**effets d'image** `IE.RichFX`
(`Assembly-CSharp`), utilisée par le jeu (47 références dans les assemblies de
jeu) : **60 types** (55 effets + 5 utilitaires).

**Nature** : ce sont des **post-process HDRP** (`CustomPostProcessVolumeComponent`),
chacun chargé par un shader `Hidden/InanEvin/RichFX/<Effet>`. Ils s'appliquent
via un `Volume` (profils de post-process) et sont donc **pilotables en données**.

**Périmètre** (60 types, namespace `IE.RichFX`) :

- **Bloom et streaks** (3) : `BloomStreak`, `ShaderIDs`, `StreakPyramid` ;
- **Filtres couleur** (17) : `CGAFilter`, `EGAFilter`, `EightColor`, `IDs`,
  `ColorPalette`, `ColorPaletteTypeParam`, `ColorPalettes`, `GrayScale`,
  `HueSaturationInvert`, `Recolor`, `DitherType`, `DitherTypeParameter`,
  `EdgeSource`, `EdgeSourceParameter`, `RainbowFlow`, `Nightvision`,
  `Posterize` ;
- **Blur et déformation** (18) : `DirectionalBlur`, `RadialBlur`,
  `GaussianBlur`, `SimpleGaussianBlur`, `SimpleFrostedGlass`,
  `TextureDistortion`, `DisplaceView`, `Wobble`, `Underwater`, `Zoom`,
  `Pixelate`, `Oil`, `SketchMotion`, `PencilSketch`, `SimpleOutline`,
  `EdgeDetection`, `ColorEdges`, `Distort` ;
- **Glitch, cadrage et overlay** (19) : `Glitch`, `ShaderIDs`, `ScreenGlitch`,
  `ScreenFuzz`, `RGBDistortion`, `RGBSplit`, `Scanlines`, `ChromaLines`,
  `Sharpen`, `Slice`, `ShaderIDs`, `LetterBox`, `AspectRatioParameter`,
  `AspectRatioType`, `Overlay`, `BlendMode`, `BlendModeParameter`, `SourceType`,
  `SourceTypeParameter` (et `LowLightCam`, `RichFXExampleSceneController`) ;
- **Gradient et utilitaires** (3) : `GradientColorKeyExtension`,
  `GradientParameter`, `GradientUtility`.

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. Chaque effet étend `CustomPostProcessVolumeComponent` et expose
   `Setup()`, `Render(cmd, camera, src, dst)`, `IsActive()`, `Cleanup()`,
   `injectionPoint`.
2. `Setup()` charge le shader `Hidden/InanEvin/RichFX/<Effet>` — soit via
   `Shader.Find` (`0x185041F50`) + `new Material`, soit via
   `CoreUtils.CreateEngineMaterial` (`0x1849C8130`) pour `BloomStreak`.
3. Les paramètres sont des `VolumeParameter` (`ClampedFloatParameter`,
   `ColorParameter`, `IntParameter`, `BoolParameter`, `TextureParameter`,
   `Vector2Parameter`, `GradientParameter`) à partir de `+0x48`.
4. `BloomStreak` maintient un `Dictionary<int, StreakPyramid>` de mips
   (`_mips` = paires de `RTHandle`).
5. Les enums (palette CGA, dither, source d'edges, blend, source d'overlay,
   ratio) pilotent le shader.

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_cartographie.md](01_cartographie.md) | 60 types, familles | **complet** |
| [02_bloom_et_streaks.md](02_bloom_et_streaks.md) | bloom, streaks, mips | **complet** |
| [03_filtres_couleur.md](03_filtres_couleur.md) | palettes, recolor, posterize | **complet** |
| [04_blur_et_deformation.md](04_blur_et_deformation.md) | blur, distorsions | **complet** |
| [05_glitch_et_cadrage.md](05_glitch_et_cadrage.md) | glitch, cadrage, overlay | **complet** |
| [06_gradient_et_utilitaires.md](06_gradient_et_utilitaires.md) | gradient, utilitaires | **complet** |
| [07_dependances_et_flux.md](07_dependances_et_flux.md) | dépendances et flux | **complet** |
| [08_recettes.md](08_recettes.md) | recettes reproductibles | **complet** |
| [09_pieges_et_limites.md](09_pieges_et_limites.md) | pièges et limites | **complet** |
| [10_verifications.md](10_verifications.md) | commandes et résultats | **complet** |
| [11_entrees_et_contraintes.md](11_entrees_et_contraintes.md) | points d'entrée, contraintes | **complet** |
| [services/README.md](services/README.md) | index des 5 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 2 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
POST-PROCESS HDRP (un par effet)
  <Effet> : CustomPostProcessVolumeComponent, IPostProcessComponent
    [VolumeComponentMenu("...")] ; shader "Hidden/InanEvin/RichFX/<Effet>"
    paramètres VolumeParameter à partir de +0x48
    Setup()   -> charge le shader (Shader.Find / CreateEngineMaterial)
    Render()  -> SetFloat/SetColor/SetTexture + blit
    IsActive() -> paramètre > 0 (souvent "enabled")
    Cleanup() -> CoreUtils.Destroy(m_Material)
    injectionPoint -> BeforePostProcess / AfterPostProcess

FAMILLES
  bloom/streaks : BloomStreak (+ ShaderIDs, StreakPyramid)
  couleur       : CGAFilter, EGAFilter, EightColor, GrayScale,
                  HueSaturationInvert, Recolor, RainbowFlow, Nightvision, Posterize
  blur/deform   : DirectionalBlur, RadialBlur, GaussianBlur, SimpleGaussianBlur,
                  SimpleFrostedGlass, TextureDistortion, DisplaceView, Wobble,
                  Underwater, Zoom, Pixelate, Oil, SketchMotion, PencilSketch,
                  SimpleOutline, EdgeDetection, ColorEdges, Distort
  glitch/cadre  : Glitch, ScreenGlitch, ScreenFuzz, RGBDistortion, RGBSplit,
                  Scanlines, ChromaLines, Sharpen, Slice, LetterBox, Overlay, LowLightCam
  utilitaires   : GradientParameter, GradientUtility, GradientColorKeyExtension,
                  RichFXExampleSceneController

APPLICATION
  Volume (profil) -> CustomPostProcessVolumeComponent
  via CustomPostProcessVolumeComponent dans le pipeline HDRP
```

---

## 3. Avancement

| Livrable | État |
|---|---|
| Index + 11 fiches transverses | **complet** |
| 5 fiches de service (60 types) | **complet** |
| 2 fiches de fonctions | **complet** |
| Audit de couverture (60 types, 0 absent) | **complet** |

---

## 4. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les offsets (`+0x48`) sont ceux du dump managé (`Field offset`).