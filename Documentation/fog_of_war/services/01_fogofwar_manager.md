# services/01 — Fog of War (cœur)

**Namespace** : `Uncapped.FogOfWar` (+ `Uncapped` pour la qualité).
**État** : **complet**. **Types** : 5.

| Type | Genre | Rôle |
|---|---|---|
| `FogOfWarManager` | `MonoBehaviour` | orchestrateur |
| `FoWUnitData` | struct | unité suivie (`VisionRange`@`0x0`) |
| `MapInfo` | struct | carte (`Resolution`/`Size`/`Offset`/`Volume`/`ScalingFactor`) |
| `RefreshFogOfWarModeSignal` | struct | signal de mode (`Quality`@`0x0`) |
| `FogOfWarQuality` | enum | `Overlay=0`, `VolumetricLow=1`, `VolumetricHigh=2` |

---

## Comportement

- `FogOfWarManager.Init` (`0x183D9E680`) crée le renderer compute et le blur,
  puis s'abonne aux événements et signaux.
- `TrackUnits` (`0x183D9EF80`) lit positions/états/alliances du `SimFrame` et
  remplit `_trackedUnits` (`ComponentBuffer<FoWUnitData>`).
- `RenderVisibilityMask` (`0x183DA0BA0`) pousse les unités au renderer.
- `CompileVisibilityTextures` (`0x183DA1170`) produit `VisibilityTexture` puis
  `VisibilityTextureBlurred`.
- `CompileFogOfWarMinimapTexture` (`0x183DA12A0`) blitte vers
  `MinimapFogOfWarTexture`.
- `RefreshMode` (`0x183D9FE70`) applique `FogOfWarQuality` :
  `ShouldUseOverlay` = `quality == 0`, `ShouldUseVolumetric` = `quality != 0`.

## Réimplémentation

Voir [`../09_fogofwar_manager.md`](../09_fogofwar_manager.md) §9.

## Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| `Init` | prouvé | `0x183D9E680` |
| `TrackUnits` | prouvé | `0x183D9EF80` |
| `ShouldUseOverlay/Volumetric` | prouvé | `0x183D9FE60` / `0x18371D710` |

**État** : complet.

---

## Voir aussi

- [`../09_fogofwar_manager.md`](../09_fogofwar_manager.md)
- [`../02_flux_execution.md`](../02_flux_execution.md)