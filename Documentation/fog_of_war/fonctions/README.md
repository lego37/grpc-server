# fonctions/ — fiches de fonctions

**Rôle** : documentation **par fonction** des mécanismes de visibilité.

| Fiche | Sujet | Méthodes / VA | État |
|---|---|---|---|
| [01_fogofwar_init.md](01_fogofwar_init.md) | initialisation | `FogOfWarManager.Init` `0x183D9E680` | **complet** |
| [02_track_and_render.md](02_track_and_render.md) | tracking + textures | `TrackUnits` `0x183D9EF80`, `RenderVisibilityMask` `0x183DA0BA0`, `CompileVisibilityTextures` `0x183DA1170` | **complet** |
| [03_visibility_and_overlay.md](03_visibility_and_overlay.md) | compute + overlay | `VisibilityRendererCompute` `0x183DA37B0`…, `FogOfWarOverlayPass.Render` `0x183DA2050`, `Blur.Apply` `0x183D9E150` | **complet** |
| [04_minimap.md](04_minimap.md) | minimap | `MinimapManager.Initialize` `0x183B4CB80`, `ProcessUpdate` `0x183B4EFC0`, `RegisterNewUnits` `0x183B52080` | **complet** |
| [05_volumetrique.md](05_volumetrique.md) | plugin LQT | `VolumetricFogOfWar.OnEnable` `0x1854A0430`, `RunSimulation` `0x1854A0200`, `DoSimulation` `0x18549BD40` | **complet** |

---

## Ordre de lecture

1. `01` (init) ; 2. `02` (tracking) ; 3. `03` (masque/overlay) ;
4. `04` (minimap) ; 5. `05` (volumétrique).

---

## Voir aussi

- [`../services/README.md`](../services/README.md)
- [`../README.md`](../README.md)