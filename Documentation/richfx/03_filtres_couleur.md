# 03 — Filtres couleur (17)

**Rôle** : décrire les effets de recoloration et de filtres couleur.

---

## 1. Palettes et filtres

| Effet | Paramètres (offset) | Shader |
|---|---|---|
| `CGAFilter` | `enabled`@`0x48`, `gamma`@`0x50`, `colorPalette`@`0x58` | `Hidden/InanEvin/RichFX/CGAFilter` |
| `EGAFilter` | `colorDetail`@`0x48` | EGA (16 couleurs) |
| `EightColor` | `color1..color8`@`0x48`–`0x80`, `dithering`@`0x88`, `downsampling`@`0x90`, `opacity`@`0x98` | 8 couleurs + dithering |
| `GrayScale` | `intensity`@`0x48` | niveaux de gris |
| `HueSaturationInvert` | `hueShift`@`0x48`, `saturation`@`0x50`, `invert`@`0x58` | teinte/saturation/inversion |
| `Recolor` | `edgeColor`@`0x48`, `edgeSource`@`0x50`, `edgeThreshold`@`0x58`, `edgeContrast`@`0x60`, `fillGradient`@`0x68`, `fillOpacity`@`0x70`, `ditherType`@`0x78`, `ditherStrength`@`0x80` | recolor par bords + dégradé |
| `RainbowFlow` | `steps`@`0x48`, `speed`@`0x50`, `multiplier`@`0x58`, `blackAndWhite`@`0x60` | arc-en-ciel animé |
| `Nightvision` | `enabled`@`0x48`, `darkness`@`0x50`, `greenPower`@`0x58` | vision nocturne |
| `Posterize` | `_Gamma`@`0x48`, `_ColorCount`@`0x50` | postérisation |

## 2. Enums

### `ColorPalette` (`CGAFilter`)

`Palette1=0` … `Palette8=7`.

### `DitherType` (`Recolor`)

`Bayer2x2=0`, `Bayer3x3=1`, `Bayer4x4=2`, `Bayer8x8=3`.

### `EdgeSource` (`Recolor`)

`Color=0`, `Depth=1`, `Normal=2`.

## 3. Types de paramètres / données

| Type | Rôle |
|---|---|
| `ColorPaletteTypeParam` | `VolumeParameter<ColorPalette>` |
| `DitherTypeParameter` | `VolumeParameter<DitherType>` |
| `EdgeSourceParameter` | `VolumeParameter<EdgeSource>` |
| `ColorPalettes` | `List<Vector4[]>` / `List<Vector4>` de palettes statiques |
| `IDs` (`EightColor`) | constantes shader : `Dithering`, `Downsampling`, `InputTexture`, `Opacity`, `Palette` |

## 4. `Recolor` (détail)

`Recolor` combine : détection de bords (`EdgeSource`), seuil/contraste des
bords (`edgeThreshold`/`edgeContrast`), remplissage par dégradé
(`fillGradient`) + opacité, puis dithering (`DitherType` + `ditherStrength`).
Cache : `_cachedGradient`, `_cachedColorKeys`, `_ditherType`, `_ditherTexture`.

```csharp
public sealed class Recolor : CustomPostProcessVolumeComponent
{
    public ColorParameter edgeColor = new(Color.black);
    public EdgeSourceParameter edgeSource;
    public ClampedFloatParameter edgeThreshold = new(0.1f, 0f, 1f);
    public ClampedFloatParameter edgeContrast = new(1f, 0f, 4f);
    public GradientParameter fillGradient;
    public ClampedFloatParameter fillOpacity = new(1f, 0f, 1f);
    public DitherTypeParameter ditherType;
    public ClampedFloatParameter ditherStrength = new(0f, 0f, 1f);
    Material _material;
}
```

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_richfx_api.u8.txt` |
| enums | prouvé | `CGAFilter.cs` / `Recolor.cs` |
| shader | prouvé | motif `Hidden/InanEvin/RichFX/<Effet>` |

**État** : complet.

---

## 6. Voir aussi

- [`services/02_filtres_couleur.md`](services/02_filtres_couleur.md)
- [`06_gradient_et_utilitaires.md`](06_gradient_et_utilitaires.md)