# 14 — Modèle de données

**Rôle** : rassembler les structures, buffers, textures et constantes de la
visibilité.

---

## 1. Structures

| Struct | Champs (offset) | Utilisé par |
|---|---|---|
| `MapInfo` | `Resolution`@`0x0`, `Size`@`0x4`, `Offset`@`0x8`, `PostProcessingVolume`@`0x10`, `ScalingFactor`@`0x18` | `FogOfWarManager`, `VisibilityRendererCompute` |
| `FoWUnitData` | `VisionRange`@`0x0` | `_trackedUnits` |
| `MinimapInfo` | `RenderingResolution`@`0x0`, `GameToMinimapWidth`@`0x8`, `GameToMinimapHeight`@`0xC` | `MinimapComputeLayer`, `MinimapRenderer` |
| `GpuFootprint` | `SquarePayload`@`0x0`, `Color`@`0x10` | `MinimapComputeLayer` |
| `MinimapFootprint` | 12 champs (`0x10`–`0x50`) | `MinimapRenderer` |
| `FriendlyUnitFogData` | `Position`@`0x0`, `Radius`@`0xC` | `VolumetricFogOfWar` |
| `EnemyUnitFogData` | `Position`@`0x0`, `Velocity`@`0xC` | `VolumetricFogOfWar` |
| `RefreshFogOfWarModeSignal` | `Quality`@`0x0` | `FogOfWarManager` |
| `SGParam` | `NameId`@`0x10`, `Name`@`0x18`, `Type`@`0x20`, `T`@`0x28`, `V`@`0x30` | `VolumetricFogOfWarCustomPass` |

---

## 2. Textures

| Texture | Type | Producteur | Consommateur |
|---|---|---|---|
| `VisibilityTexture` | `RenderTexture` | `VisibilityRendererCompute.Draw()` | `Blur.Apply`, overlay |
| `VisibilityTextureBlurred` | `Texture` | `Blur.Apply` | overlay, minimap |
| `MinimapFogOfWarTexture` | `RenderTexture` | `Graphics.Blit` | `MinimapRenderer` |
| `_maskTexture` | `RenderTexture` | `VisibilityRendererCompute` | masque |
| `_minimapTexture` | `RenderTexture` | `MinimapComputeLayer` | `RawImage` |
| `_renderTex` | `RenderTexture` | `VolumetricFogSimData` | ray marching |
| `_denTex[]` | `RenderTexture[]` | `VolumetricFogSimData` | LBM |
| `_forceTex[]` | `RenderTexture[]` | `VolumetricFogSimData` | LBM |
| `_lBMRhoUTex[]` | `RenderTexture[]` | `VolumetricFogSimData` | LBM |
| `_lBMPixyTex[]` | `RenderTexture[]` | `VolumetricFogSimData` | LBM |
| `_lBMFlagTex[]` | `RenderTexture[]` | `VolumetricFogSimData` | LBM |
| `_normalizedSDFTex` | `RenderTexture` | `VolumetricFogSimData` | ray marching |

---

## 3. Buffers GPU

| Buffer | Contenu | Producteur |
|---|---|---|
| `_unitVisionRangeBuffer` | `Vector3[]` (x, z, radius) | `VisibilityRendererCompute` |
| `_unitFootprintBuffer` | `GpuFootprint[]` | `MinimapComputeLayer` |
| `_friendlyUnitsBuffer` | `FriendlyUnitFogData[]` | `VolumetricWarFogSimulation` |
| `_enemyUnitsBuffer` | `EnemyUnitFogData[]` | `VolumetricWarFogSimulation` |
| `_rminBuffer` / `_enemyRminBuffer` | rayons min | `VolumetricFogSimData` |
| `_sdfMinMaxBuffer` | min/max SDF | `VolumetricFogSimData` |

---

## 4. Plafonds

| Plafond | Valeur | Où |
|---|---:|---|
| unités de visibilité | 2000 | `VisibilityRendererCompute.MaxFoWUnitCount` |
| unités minimap GPU | 2000 | `MinimapComputeLayer.MaxMinimapLayerUnitCount` |
| unités amies volumétriques | 1204 | `VolumetricFogOfWar.MaxFriendlyFoWUnitCount` |
| unités ennemies volumétriques | 602 | `VolumetricFogOfWar.MaxEnemyFoWUnitCount` |
| mips de densité | 7 | `VolumetricFogSimData.MaxRenderDenMipCount` |
| thread group | 8 | visibilité + minimap |

---

## 5. États / modes

```text
FogOfWarQuality
  Overlay (0)          -> UseOverlayFog = true,  UseVolumetricFog = false
  VolumetricLow (1)    -> UseOverlayFog = false, UseVolumetricFog = true
  VolumetricHigh (2)   -> UseOverlayFog = false, UseVolumetricFog = true
```

```text
BlurType : Gaussian3 (0) | Gaussian5 (1) | Antialias (2)
```

```text
SimProfileId : Init | UpdateForceAndConfine | SimLBMD3Q19 | SimLBMD3Q27
             | UpdateRmin | UpdateEnemyRmin | UpdateFog | AdvectDen
             | MipGenDen
```

---

## 6. Constantes shader (visibilité)

| Constante | Rôle |
|---|---|
| `MaskTextureId` | texture de masque |
| `UnitCountId` | nombre d'unités |
| `UnitVisionRangeBufferId` | buffer des (position, radius) |
| `TextureSizeId` | taille de la texture |

## 7. Constantes shader (overlay)

| Constante | Rôle |
|---|---|
| `MainTex` / `SkyboxTex` / `ClearFogTex` | textures d'entrée |
| `FogColorTex` / `FogColorTexScale` | couleur de brouillard |
| `MainFogColor` | couleur principale |
| `MapOffset` / `MapSize` | mapping monde |
| `FogTextureSize` | taille |
| `VisibilityTex` | masque de visibilité |
| `FlowMap` / `FlowStrength` | animation |
| `MapEdgeThickness` / `WorldSpaceYThreshold` | bords/seuil |

## 8. Constantes shader (volumétrique)

`ScatteringIntensity`, `RenderSizes`, `SimSizes`, `SimSizesInv`,
`UVWToWorldMatrix`, `SkySH`, `VolumeTexture`, `AlignedSimSizes`,
`StepSizeMultiplier`, `WorldToVolume`, `StepCountLimit`, `VolumeToWorld`,
`PushStrength`, `TwistStrength`, `RepelStrength`, `SurroundingStrength`,
`SurroundingDirectionDegree`, `ConfineStrength`, `SmokeGradStrength`,
`EnemyStrength`, `ExtendScale`, `SmoothScale`, `Dt`, `DomainShrink*`,
`NumUnits`, `EnemyNumUnits`, `Radius`, `EnemyRadius`, buffers `SRV*/UAV*`.

---

## 9. Réimplémentation (MapInfo)

```csharp
[Serializable]
public struct MapInfo
{
    public int Resolution;              // 0x0
    public float Size;                  // 0x4
    public Vector2 Offset;              // 0x8
    public Volume PostProcessingVolume; // 0x10
    public float ScalingFactor;         // 0x18
}
```

## 10. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| champs/offsets | prouvé | `_fog_api.txt` |
| textures/buffers | prouvé | `0x183DA37B0`, `0x183B4BF60`, `0x18549BD40` |
| plafonds | prouvé | constantes de classe |
| modes | prouvé | `FogOfWarQuality.cs`, `ShouldUse*` |

**État** : complet.

---

## 11. Voir aussi

- [`09_fogofwar_manager.md`](09_fogofwar_manager.md)
- [`13_minimap.md`](13_minimap.md)
- [`12_volumetrique.md`](12_volumetrique.md)