# 03 — Dépendances

**Rôle** : qui dépend de quoi dans la visibilité.

---

## 1. Sens des dépendances

```text
UnityEngine (RenderTexture, ComputeShader, ComputeBuffer, Material, Graphics)
      ▲
Unity HDRP (CustomPostProcessVolumeComponent, CustomPass, RTHandle, HDUtils,
      RenderPipelineManager, HDCamera, VolumeComponent)
Unity UI (RawImage, RectTransform, Image, EventSystems)
      ▲
LQT (VolumetricWarFogRuntime)   plugin volumétrique
Uncapped.FogOfWar              FogOfWarManager, VisibilityRendererCompute, Blur
Uncapped                       MinimapManager, MinimapRenderer, MinimapComputeLayer
      ▲
Services : Simulation, UnitManager, MapManager, SignalRouter,
      PresentationComponentBuffers, StaticGameData, VariableRegister,
      IGameDependenciesProvider, RGameSingleton, CameraController
```

---

## 2. Dépendances par groupe

| Groupe | Dépend de | Utilisé par |
|---|---|---|
| `FogOfWarManager` | `Simulation`, `UnitManager`, `MapManager`, `SignalRouter`, `PresentationComponentBuffers`, `StaticGameData`, `VariableRegister`, `VisibilityRendererCompute`, `Blur`, `FogOfWarOverlayPass`, `VolumetricFogOfWar` | `RGameSingleton`, `IGameDependenciesProvider`, `MinimapRenderer` |
| `VisibilityRendererCompute` | `ComputeShader`, `ComputeBuffer`, `RenderTexture`, `MapInfo` | `FogOfWarManager` |
| `Blur` | `Material`, `RenderTexture`, `Graphics` | `FogOfWarManager` |
| `FogOfWarOverlayPass` | HDRP (`CustomPostProcessVolumeComponent`), `FogOfWarManager`, `OverlayFogPreview` | pipeline HDRP |
| `MinimapManager` | `MinimapRenderer`, `CameraFrustumRenderer`, `CameraController`, `UnitManager`, `Simulation`, `UnitSelector`, `MapManager`, `SignalRouter`, `PlayerInputHandler` | UI in-game |
| `MinimapRenderer` | `EntitySpriteTable`, `AlertPrefabsConfig`, `ArmyColorsManager`, `FogOfWarManager`, `RawImage`, `MinimapElementPool`, `MinimapComputeLayer` | `MinimapManager` |
| `MinimapComputeLayer` | `ComputeShader`, `ComputeBuffer`, `RenderTexture`, `RawImage`, `MinimapInfo` | `MinimapRenderer` |
| `VolumetricFogOfWar` | HDRP (`CustomPassVolume`, `RenderPipelineManager`), `VolumetricWarFogSimulation`, `VolumetricWarFogRenderer`, `VolumetricFogOfWarCustomPass` | `FogOfWarManager` |
| `VolumetricWarFogSimulation` | `ComputeShader`, `ComputeBuffer`, `VolumetricFogSimData`, `FriendlyUnitFogData`/`EnemyUnitFogData` | `VolumetricFogOfWar` |
| `VolumetricFogOfWarCustomPass` | HDRP (`CustomPass`), `VolumetricWarFogRenderer`, `VolumetricFogSimData`, `RTHandle` | pipeline HDRP |

---

## 3. Points de couplage

| Couplage | Détail | Fiche |
|---|---|---|
| visibilité ↔ unités | `TrackUnits` lit `IReadOnlyUnitSet` + `SimFrameComponentBuffers` | [`09`](09_fogofwar_manager.md) |
| visibilité ↔ carte | `MapLoadedSignal` → `SetupGraphicsResources(MapInfo)` | [`09`](09_fogofwar_manager.md) |
| visibilité ↔ minimap | `MinimapFogOfWarTexture` (`+0xC0`) + `_minimapFogOfWarRenderer` | [`13`](13_minimap.md) |
| visibilité ↔ overlay | `FogOfWarManager` → `FogOfWarOverlayPass._fowManager` | [`11`](11_overlay_et_blur.md) |
| visibilité ↔ volumétrique | `_useVolumetricFog` + `VolumetricFogOfWar` | [`12`](12_volumetrique.md) |
| qualité ↔ signaux | `RefreshFogOfWarModeSignal` | [`09`](09_fogofwar_manager.md) |
| armées ↔ minimap | `ArmyColorsManager`, `ArmyMinimapColors` | [`13`](13_minimap.md) |
| minimap ↔ caméra | `CameraFrustumRenderer`, `CameraController` | [`13`](13_minimap.md) |

---

## 4. Ce que LOT-09 ne duplique pas

| Domaine | Où |
|---|---|
| signaux (`MapLoadedSignal`, `LocalArmyChangedSignal`, `PerspectiveArmyColorsChangedSignal`, `InGameUICreatedSignal`) | LOT-03 (`signals/`) — **documentés** |
| `AlertPingSignal`, `PlayerPingSignal`, `PingType` (namespace `Uncapped`) | LOT-14 (`quests_social/`) — **à faire** (enregistré dans la feuille de route) |
| unités et `SimFrame` | LOT-01/LOT-04 |
| caméra et entrées (`CameraController`, `PlayerInputHandler`, `CameraFrustumRenderer`, `MinimapInputHandler`) | LOT-13 (`world_input/`) — **à faire** (enregistré dans la feuille de route) |
| UI des réglages (`FogOfWarSettingModel`) | LOT-12 (`ui_vm/`) — **à faire** (enregistré) |
| `ApplyBlurRT` (pont de flou) | LOT-12 (`ui_vm/`) — **à faire** (enregistré) ; `BlurCustomPass` déjà décrit dans `../ui_menus/shaders/02_sg_ui_blur.md` |
| brouillard HDRP `Fog`/`VolumetricFog` (Unity) | moteur |
| Volumetric War Fog (package `com.tencent.lqt.volumetric-war-fog`) | LOT-21 (`integrations/`) — **à faire** (enregistré) ; interface extraite dans [`annexes/shaders_et_kernels.md`](annexes/shaders_et_kernels.md) |

---

## 5. Dépendances de shader

| Shader | Propriétés | Utilisé par |
|---|---|---|
| visibilité (compute) | `MaskTextureId`, `UnitCountId`, `UnitVisionRangeBufferId`, `TextureSizeId` | `VisibilityRendererCompute` |
| blur | `_BlurAmount`, `GAUSSIAN3`, `GAUSSIAN5`, `ANTIALIAS` | `Blur` |
| overlay | `MainTex`, `SkyboxTex`, `ClearFogTex`, `FogColorTex`, `MapOffset`, `MapSize`, `FogTextureSize`, `VisibilityTex`, `FlowMap`, `FlowStrength`, `MapEdgeThickness`, `WorldSpaceYThreshold` | `FogOfWarOverlayPass` |
| minimap (compute) | `MinimapLayerResultTextureId`, `UnitCountId`, `UnitFootprintBufferId` | `MinimapComputeLayer` |
| volumétrique (sim) | `ScatteringIntensity`, `RenderSizes`, `SimSizes`, `PushStrength`, `TwistStrength`, `RepelStrength`, `ConfineStrength`, `EnemyStrength`, `NumUnits`, `EnemyNumUnits`, ... | `VolumetricFogOfWar` |
| volumétrique (raymarch) | `ViewportSize`, `DepthBufferSize`, `PixelCount`, `CheckerBoardIdx`, `InputTex`, ... | `VolumetricFogOfWarCustomPass` |

---

## 6. Voir aussi

- [`02_flux_execution.md`](02_flux_execution.md)
- [`services/README.md`](services/README.md)