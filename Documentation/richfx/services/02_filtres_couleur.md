# services/02 — Filtres couleur (17)

**Namespace** : `IE.RichFX`. **État** : **complet**. **Types** : 17.

| Type | Genre | Champs (offset) |
|---|---|---|
| `CGAFilter` | effet | `enabled`@`0x48`, `gamma`@`0x50`, `colorPalette`@`0x58`, `m_Material`@`0x60` |
| `EGAFilter` | effet | `colorDetail`@`0x48`, `m_Material`@`0x50` |
| `EightColor` | effet | `_palette`@`0`, `color1..color8`@`0x48`–`0x80`, `dithering`@`0x88`, `downsampling`@`0x90`, `opacity`@`0x98`, `_material`@`0xA0` |
| `GrayScale` | effet | `intensity`@`0x48`, `m_Material`@`0x50` |
| `HueSaturationInvert` | effet | `hueShift`@`0x48`, `saturation`@`0x50`, `invert`@`0x58`, `m_Material`@`0x60` |
| `Recolor` | effet | `edgeColor`@`0x48`, `edgeSource`@`0x50`, `edgeThreshold`@`0x58`, `edgeContrast`@`0x60`, `fillGradient`@`0x68`, `fillOpacity`@`0x70`, `ditherType`@`0x78`, `ditherStrength`@`0x80`, `_material`@`0x88`, `_cachedGradient`@`0x90`, `_cachedColorKeys`@`0x98`, `_ditherType`@`0xA0`, `_ditherTexture`@`0xA8` |
| `RainbowFlow` | effet | `steps`@`0x48`, `speed`@`0x50`, `multiplier`@`0x58`, `blackAndWhite`@`0x60`, `m_Material`@`0x68` |
| `Nightvision` | effet | `enabled`@`0x48`, `darkness`@`0x50`, `greenPower`@`0x58`, `m_Material`@`0x60` |
| `Posterize` | effet | `_Gamma`@`0x48`, `_ColorCount`@`0x50`, `m_Material`@`0x58` |
| `ColorPalette` | enum | `Palette1=0` … `Palette8=7` |
| `ColorPaletteTypeParam` | param | `VolumeParameter<ColorPalette>` |
| `DitherType` | enum | `Bayer2x2=0`, `Bayer3x3=1`, `Bayer4x4=2`, `Bayer8x8=3` |
| `DitherTypeParameter` | param | `VolumeParameter<DitherType>` |
| `EdgeSource` | enum | `Color=0`, `Depth=1`, `Normal=2` |
| `EdgeSourceParameter` | param | `VolumeParameter<EdgeSource>` |
| `ColorPalettes` | données | `colorPalettes`@`0` (`List<Vector4[]>`), `colorPalettes2`@`0x8` (`List<Vector4>`) |
| `IDs` | IDs (imbriqué `EightColor`) | `Dithering`@`0`, `Downsampling`@`4`, `InputTexture`@`8`, `Opacity`@`C`, `Palette`@`10` |

## Comportement prouvé

- `CGAFilter.Setup` (`0x1807EBC80`), `IsActive` (`0x1807EBB80`).
- Toutes les valeurs d'enums lues dans les sources.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_richfx_api.u8.txt` |
| enums | prouvé | `CGAFilter.cs` / `Recolor.cs` |

**État** : complet.

---

## Voir aussi

- [`../03_filtres_couleur.md`](../03_filtres_couleur.md)