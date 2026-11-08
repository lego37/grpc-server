# 01 — Cartographie de la stack

**Rôle** : inventaire des **33 types** et de leurs dépendances HDRP/Unity.

---

## 1. Enums et structures de référence

### 1.1 `FogOfWarQuality` (`RGame.VariableRegister/Uncapped/FogOfWarQuality.cs`)

| Valeur | Nom | Sens |
|---:|---|---|
| 0 | `Overlay` | overlay 2D post-process (post-process HDRP) |
| 1 | `VolumetricLow` | volumétrique, preset bas |
| 2 | `VolumetricHigh` | volumétrique, preset haut |

`FogOfWarManager.ShouldUseOverlay(quality)` = `quality == 0` (`sete al`) ;
`ShouldUseVolumetric(quality)` = `quality != 0` (`setne al`).

### 1.2 `BlurType` (`FogOfWar/BlurType.cs`)

`Gaussian3=0`, `Gaussian5=1`, `Antialias=2`.

### 1.3 `VolumetricFogOfWarCustomPass.SGParamType`

`Texture=0`, `Float=1`, `Vector2=2`, `Vector3=3`, `Color=4`, `Max=5`.

### 1.4 `VolumetricWarFogSimulation.SimProfileId`

| Valeur | Nom |
|---:|---|
| 0 | `Init` |
| 1 | `UpdateForceAndConfine` |
| 2 | `SimLBMD3Q19` |
| 3 | `SimLBMD3Q27` |
| 4 | `UpdateRmin` |
| 5 | `UpdateEnemyRmin` |
| 6 | `UpdateFog` |
| 7 | `AdvectDen` |
| 8 | `MipGenDen` |
| 9 | `MaxId` |

### 1.5 Structures

| Struct | Champs | Rôle |
|---|---|---|
| `MapInfo` | `Resolution`@`0x0`, `Size`@`0x4`, `Offset`@`0x8`, `PostProcessingVolume`@`0x10`, `ScalingFactor`@`0x18` | carte du Fog of War |
| `FoWUnitData` | `VisionRange`@`0x0` | unité suivie (vision) |
| `MinimapInfo` | `RenderingResolution`@`0x0`, `GameToMinimapWidth`@`0x8`, `GameToMinimapHeight`@`0xC` | mapping monde → minimap |
| `MinimapComputeLayer.GpuFootprint` | `SquarePayload`@`0x0`, `Color`@`0x10` | footprint GPU |
| `FriendlyUnitFogData` | `Position`@`0x0`, `Radius`@`0xC` | unité amie (volumétrique) |
| `EnemyUnitFogData` | `Position`@`0x0`, `Velocity`@`0xC` | unité ennemie (volumétrique) |
| `RefreshFogOfWarModeSignal` | `Quality`@`0x0` | signal de changement de qualité |
| `VolumetricFogOfWarCustomPass.SGParam` | `NameId`@`0x10`, `Name`@`0x18`, `Type`@`0x20`, `T`@`0x28`, `V`@`0x30` | paramètre Shader Graph |

---

## 2. Pile technique

```text
UnityEngine (MonoBehaviour, RenderTexture, ComputeShader, ComputeBuffer,
      Material, Graphics, Shader, Texture, CommandBuffer, RawImage)
      ▲
Unity HDRP (CustomPostProcessVolumeComponent, IPostProcessComponent,
      CustomPass, CustomPassVolume, RTHandle, HDUtils, HDCamera,
      RenderPipelineManager, VolumeComponent)
      ▲
Unity UI (RawImage, RectTransform, Image, EventSystems IPointer*)
      ▲
Uncapped.FogOfWar (FogOfWarManager, VisibilityRendererCompute, Blur,
      FogOfWarOverlayPass, MapInfo, OverlayFogPreview, RefreshFogOfWarModeSignal)
Uncapped (Minimap*, ArmyMinimapColors)
LQT (VolumetricFogOfWar*)
      ▲
Services : Simulation, UnitManager, MapManager, SignalRouter,
      PresentationComponentBuffers, StaticGameData, VariableRegister,
      IGameDependenciesProvider, RGameSingleton, CameraController
```

---

## 3. Les 33 types

| Type | Genre | Famille | Fichier | Champs (offset) |
|---|---|---|---|---|
| `DebugModifyFogOfWarCommand` | class | Debug | `RGame.Generated/GamePb/DebugModifyFogOfWarCommand.cs` | _parser:MessageParser<DebugModifyFogOfWarCommand>@0x0 ; _unknownFields:UnknownFieldSet@0x10 ; enableFogOfWar_:bool@0x18 |
| `DebugModifyFogOfWarCommand` | class | Debug | `RGame/Uncapped/DebugModifyFogOfWarCommand.cs` | _enableFogOfWar:bool@0x10 |
| `FoWUnitData` | struct | Fog of War (cœur) | `RGame/Uncapped/FogOfWar/FogOfWarManager.cs` | VisionRange:float@0x0 |
| `FogOfWarManager` | class | Fog of War (cœur) | `RGame/Uncapped/FogOfWar/FogOfWarManager.cs` | MinimapFogColorId:int@0x0 ; _presentationComponentBuffers:PresentationComponentBuffers@0x20 ; _simulation:Simulation@0x28 ; _unitManager:UnitManager@0x30 ; _staticGameData:StaticGameData@0x38 ; _mapManager:MapManager@0x40 ; _mapInfo:MapInfo@0x48 ; _visibilityComputeShader:ComputeShader@0x68 ; _renderer:VisibilityRendererCompute@0x70 ; _blurAmount:int@0x78 ; _blurIterations:int@0x7C ; _blurType:BlurType@0x80 ; _blur:Blur@0x88 ; _updateDrawingHandle:CoroutineHandle@0x90 ; _overlayFog:FogOfWarOverlayPass@0x98 ; _volumetricFog:VolumetricFogOfWar@0xA0 ; _useOverlayFog:bool@0xA8 ; _useVolumetricFog:bool@0xA9 ; <VisibilityTexture>k__BackingField:RenderTexture@0xB0 ; <VisibilityTextureBlurred>k__BackingField:Texture@0xB8 ; MinimapFogOfWarTexture:RenderTexture@0xC0 ; _minimapFogOfWarRenderer:Material@0xC8 ; MinimapFogColor:Color32@0xD0 ; VisualPassMaterial:Material@0xD8 ; _blurMaterial:Material@0xE0 ; _persistEnemyCount:bool@0xE8 ; _clearEnemyCountNextFrame:bool@0xE9 ; _trackedUnits:ComponentBuffer<FoWUnitData>@0xF0 |
| `FogOfWarQuality` | enum | Fog of War (cœur) | `RGame.VariableRegister/Uncapped/FogOfWarQuality.cs` | — |
| `MapInfo` | struct | Fog of War (cœur) | `RGame/Uncapped/FogOfWar/MapInfo.cs` | Resolution:int@0x0 ; Size:float@0x4 ; Offset:Vector2@0x8 ; PostProcessingVolume:Volume@0x10 ; ScalingFactor:float@0x18 |
| `RefreshFogOfWarModeSignal` | struct | Fog of War (cœur) | `RGame/Uncapped/FogOfWar/RefreshFogOfWarModeSignal.cs` | Quality:FogOfWarQuality@0x0 |
| `ArmyMinimapColors` | class | Minimap | `RGame/Uncapped/ArmyMinimapColors.cs` | Color:Color@0x10 ; InactiveColor:Color@0x20 |
| `GpuFootprint` | struct | Minimap | `RGame/Uncapped/MinimapComputeLayer.cs` | SquarePayload:Vector4@0x0 ; Color:Vector4@0x10 |
| `MinimapComputeLayer` | class | Minimap | `RGame/Uncapped/MinimapComputeLayer.cs` | MinimapLayerResultTextureId:int@0x0 ; UnitCountId:int@0x4 ; UnitFootprintBufferId:int@0x8 ; _minimapTexture:RenderTexture@0x10 ; _minimapShader:ComputeShader@0x18 ; _clearColor:Color@0x20 ; _unitFootprintBuffer:ComputeBuffer@0x30 ; _unitCount:int@0x38 ; _unitMinimapGpuFootprints:GpuFootprint[]@0x40 ; _outputImage:RawImage@0x48 ; _minimapInfo:MinimapInfo@0x50 |
| `MinimapElementComponent` | class | Minimap | `RGame/Uncapped/MinimapElementComponent.cs` | Transform:RectTransform@0x20 ; Image:Image@0x28 ; SpriteIndex:int@0x30 ; ZPriority:uint@0x34 ; UseOnHitAnimation:bool@0x38 ; UseEnemyOnDeathColor:bool@0x39 |
| `MinimapElementPool` | class | Minimap | `RGame/Uncapped/MinimapElementPool.cs` | — |
| `MinimapFootprint` | class | Minimap | `RGame/Uncapped/MinimapFootprint.cs` | LocationOnMinimap:Vector2@0x10 ; IconSize:float@0x18 ; OriginalColor:Color@0x1C ; SelectedColor:Color@0x2C ; IsSelected:bool@0x3C ; IsHit:bool@0x3D ; IsBlinking:bool@0x3E ; CurrentBlink:int@0x40 ; MaxBlink:int@0x44 ; BlinkDuration:float@0x48 ; NextBlinkTime:float@0x4C ; UIElement:MinimapElementComponent@0x50 |
| `MinimapInfo` | struct | Minimap | `RGame/Uncapped/MinimapInfo.cs` | RenderingResolution:Vector2Int@0x0 ; GameToMinimapWidth:float@0x8 ; GameToMinimapHeight:float@0xC |
| `MinimapInputHandler` | class | Minimap | `RGame/Uncapped/MinimapInputHandler.cs` | — |
| `MinimapManager` | class | Minimap | `RGame/Uncapped/MinimapManager.cs` | _minimapRenderer:MinimapRenderer@0x20 ; _cameraFrustumRenderer:CameraFrustumRenderer@0x28 ; _cameraController:CameraController@0x30 ; _unitManager:UnitManager@0x38 ; _simulation:Simulation@0x40 ; _unitSelector:UnitSelector@0x48 ; _mapManager:MapManager@0x50 ; _signalRouter:SignalRouter@0x58 ; _playerInputHandler:PlayerInputHandler@0x60 ; _updateDrawingHandle:CoroutineHandle@0x68 ; _frustumCorners:Vector2[]@0x70 ; _playerInputEnabled:bool@0x78 ; _onHitBlinks:int@0x7C ; _onHitBlinkDuration:float@0x80 |
| `MinimapRenderer` | class | Minimap | `RGame/Uncapped/MinimapRenderer.cs` | FOWImageId:int@0x0 ; _entitySpriteTable:EntitySpriteTable@0x20 ; _loadedEntityMinimapSprites:EntitySprite[]@0x28 ; _missingEntitySpriteIndex:int@0x30 ; _unitArmyToEntitySpriteIndexMap:Dictionary<UInt32, Int32>@0x38 ; _inUseFootprints:SparseDataSet<MinimapFootprint>@0x40 ; _onHitFootprints:List<UInt32>@0x48 ; _alertPerfabsConfig:AlertPrefabsConfig@0x50 ; _minimapManager:MinimapManager@0x58 ; _currentMap:Map@0x60 ; _simulation:Simulation@0x68 ; _gameObjectPool:IGameObjectPool@0x70 ; _miniMapPool:MinimapElementPool@0x78 ; _fogOfWarManager:FogOfWarManager@0x80 ; _armyColorsManager:ArmyColorsManager@0x88 ; _backgroundImage:RawImage@0x90 ; _mapImage:RawImage@0x98 ; _fogOfWarImage:RawImage@0xA0 ; _hoverOverlay:RawImage@0xA8 ; _rectTransform:RectTransform@0xB0 ; _elementsToRemove:List<UInt32>@0xB8 ; _updatedElements:List<MinimapElementComponent>@0xC0 ; _zLayerDrawBuffer:SortedList<UInt32, List`1<MinimapElementComponent>>@0xC8 ; _minimapShader:ComputeShader@0xD0 ; _selectedUnitPlane:RawImage@0xD8 ; _selectedUnitLayer:MinimapComputeLayer@0xE0 ; _unselectedUnitPlane:RawImage@0xE8 ; _unselectedUnitLayer:MinimapComputeLayer@0xF0 ; <GameToMinimapWidth>k__BackingField:float@0xF8 ; <GameToMinimapHeight>k__BackingField:float@0xFC ; <MinimapToGameWidth>k__BackingField:float@0x100 ; <MinimapToGameHeight>k__BackingField:float@0x104 ; _noDragUntilNextLeftClick:bool@0x108 |
| `FogOfWarOverlayPass` | class | Overlay HDRP | `RGame/Uncapped/FogOfWar/FogOfWarOverlayPass.cs` | MainTex:int@0x0 ; SkyboxTex:int@0x4 ; ClearFogTex:int@0x8 ; FogColorTex:int@0xC ; FogColorTexScale:int@0x10 ; MainFogColor:int@0x14 ; MapOffset:int@0x18 ; MapSize:int@0x1C ; FogTextureSize:int@0x20 ; VisibilityTex:int@0x24 ; FlowMap:int@0x28 ; FlowStrength:int@0x2C ; MapEdgeThickness:int@0x30 ; WorldSpaceYThreshold:int@0x34 ; FogColor:ColorParameter@0x48 ; FogColorTexture:TextureParameter@0x50 ; FogColorTextureScale:FloatParameter@0x58 ; FogColorTextureHeight:FloatParameter@0x60 ; FogFlowMap:TextureParameter@0x68 ; FogFlowStrength:FloatParameter@0x70 ; MapEdgeBlendingThickness:FloatParameter@0x78 ; HeightThreshold:FloatParameter@0x80 ; _fowManager:FogOfWarManager@0x88 ; _preview:OverlayFogPreview@0x90 ; _material:Material@0x98 |
| `OverlayFogPreview` | class | Overlay HDRP | `RGame/Uncapped/FogOfWar/OverlayFogPreview.cs` | — |
| `Blur` | class | Visibilité / blur | `RGame/Uncapped/FogOfWar/Blur.cs` | _target:RenderTexture@0x10 ; _source:RenderTexture@0x18 ; _blurMaterial:Material@0x20 |
| `BlurType` | enum | Visibilité / blur | `RGame/Uncapped/FogOfWar/BlurType.cs` | — |
| `VisibilityRendererCompute` | class | Visibilité / blur | `RGame/Uncapped/FogOfWar/VisibilityRendererCompute.cs` | MaskTextureId:int@0x0 ; UnitCountId:int@0x4 ; UnitVisionRangeBufferId:int@0x8 ; TextureSizeId:int@0xC ; _map:MapInfo@0x10 ; _maskTexture:RenderTexture@0x30 ; _visibilityShader:ComputeShader@0x38 ; _unitVisionRanges:Vector3[]@0x40 ; _unitCount:int@0x48 ; _unitVisionRangeBuffer:ComputeBuffer@0x50 ; _clearValue:byte@0x58 ; _clearColor:Color@0x5C ; _textureSize:Vector4@0x6C ; _mapSizeNormalizer:float@0x7C ; _resolutionNormalizer:float@0x80 |
| `EnemyUnitFogData` | struct | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/EnemyUnitFogData.cs` | Position:Vector3@0x0 ; Velocity:Vector3@0xC |
| `FriendlyUnitFogData` | struct | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/FriendlyUnitFogData.cs` | Position:Vector3@0x0 ; Radius:float@0xC |
| `SGParam` | class | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricFogOfWarCustomPass.cs` | NameId:int@0x10 ; Name:string@0x18 ; Type:SGParamType@0x20 ; T:Texture@0x28 ; V:Vector4@0x30 |
| `SGParamType` | enum | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricFogOfWarCustomPass.cs` | Texture=0 ; Float=1 ; Vector2=2 ; Vector3=3 ; Color=4 ; Max=5 |
| `SimProfileId` | enum | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricWarFogSimulation.cs` | Init=0 ; UpdateForceAndConfine=1 ; SimLBMD3Q19=2 ; SimLBMD3Q27=3 ; UpdateRmin=4 ; UpdateEnemyRmin=5 ; UpdateFog=6 ; AdvectDen=7 ; MipGenDen=8 ; MaxId=9 |
| `VolumetricFogOfWar` | class | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricFogOfWar.cs` | Parameters:VolumetricFogOfWarParameters@0x20 ; ParametersPresetHigh:VolumetricFogOfWarParameters@0x28 ; ParametersPresetLow:VolumetricFogOfWarParameters@0x30 ; _renderer:VolumetricWarFogRenderer@0x38 ; _simulation:VolumetricWarFogSimulation@0x40 ; _raymCustomVolume:CustomPassVolume@0x48 ; _raymCustomPass:VolumetricFogOfWarCustomPass@0x50 ; _enableDebugMaterial:bool@0x58 ; FriendlyUnitCount:int@0x5C ; FriendlyUnitData:FriendlyUnitFogData[]@0x60 ; EnemyUnitCount:int@0x68 ; EnemyUnitData:EnemyUnitFogData[]@0x70 |
| `VolumetricFogOfWarCustomPass` | class | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricFogOfWarCustomPass.cs` | RayMarchingProfiler:ProfilingSampler@0x0 ; _renderer:VolumetricWarFogRenderer@0x90 ; _simData:VolumetricFogSimData@0x98 ; _fogTransmitLo:RTHandle@0xA0 ; _rayMarchingLoTmp:RTHandle@0xA8 ; _fogTransmitHi:RTHandle@0xB0 ; _rayMarchingOutput:RTHandle@0xB8 ; _checkerBoardUpSampleOutput:RTHandle@0xC0 ; _halfResBlurInput:RTHandle@0xC8 ; _halfResBlurOutput:RTHandle@0xD0 ; _halfResUpSampleInput:RTHandle@0xD8 ; _fullSceenPassInput:RTHandle@0xE0 ; _checkerBoardIdx:int@0xE8 ; _canUseCheckerBoard:bool@0xEC ; _checkerBoardCount:int@0xF0 ; _lastFrameCount:int@0xF4 ; _halfResBufferSize:Vector2Int@0xF8 ; _stateChanged:bool@0x100 ; _rayMarchingShader:ComputeShader@0x108 ; _upSampleShader:ComputeShader@0x110 ; _fullScreenMat:Material@0x118 ; _isActive:bool@0x120 ; _useComputeShader:bool@0x121 ; _halfResRayMarching:bool@0x122 ; _checkerBoardRender:bool@0x123 ; _gaussianBlur:bool@0x124 ; _debugQuarterRes:bool@0x125 ; _prevCameraPos:Vector3@0x128 ; _fullSceenMPB:MaterialPropertyBlock@0x138 ; _sgParams:List<SGParam>@0x140 ; _getActions:Action<Material, SGParam>[]@0x148 ; _setActions:Action<CommandBuffer, ComputeShader, Int32, SGParam>[]@0x150 ; _krnlRayMarching:int@0x158 ; _krnlRayMarchingHalfRes:int@0x15C ; _krnlRayMarchingCheckerBoardFull:int@0x160 ; _krnlRayMarchingCheckerBoardHalf:int@0x164 ; _krnlRayMarchingCheckerBoardFullUpSample:int@0x168 ; _krnlRayMarchingCheckerBoardHalfUpSample:int@0x16C ; _krnlRayMarchingCheckerBoardHalfResUpSample:int@0x170 ; _krnlRayMarchingCheckerBoardFullResUpSample:int@0x174 ; _krnlRayMarchingCheckerBoardBlur4:int@0x178 ; _krnlRayMarchingCheckerBoardBlur8:int@0x17C ; _krnlUpSample:int@0x180 |
| `VolumetricFogOfWarParameters` | class | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricFogOfWarParameters.cs` | RayMarchingShader:ComputeShader@0x18 ; UpSampleShader:ComputeShader@0x20 ; RayMarchingFullScreenPassMat:Material@0x28 ; RenderSizes:Vector3@0x30 ; Mat:Material@0x40 ; ScatteringIntensity:float@0x48 ; StepSizeMultiplier:float@0x4C ; StepCountLimit:uint@0x50 ; UseComputeForVolumetricRendering:bool@0x54 ; UseGaussianBlur:bool@0x55 ; UseHalfResRayMarching:bool@0x56 ; UseCheckerBoardRender:bool@0x57 ; DebugQuarterRes:bool@0x58 ; DebugMaterial:Material@0x60 ; EnableDebugMaterial:bool@0x68 ; FogSimShader:ComputeShader@0x70 ; SimulationSizes:Vector3Int@0x78 ; InitDenTex3D:Texture3D@0x88 ; SDFData3D:Texture3D@0x90 ; NumInterator:int@0x98 ; PushStrength:float@0x9C ; TwistStrength:float@0xA0 ; RepelStrength:float@0xA4 ; ConfineStrength:float@0xA8 ; SurroundingStrength:float@0xAC ; SurroundingDirectionDegree:float@0xB0 ; SmokeGradStrength:float@0xB4 ; SmoothScale:float@0xB8 ; CommonUnitRadius:float@0xBC ; UnitExtendScale:float@0xC0 ; EnemyUnitRadius:float@0xC4 ; EnemyStrength:float@0xC8 ; DomainShrinkOuterX:int@0xCC ; DomainShrinkOuterZ:int@0xD0 ; DomainShrinkInnerXHi:int@0xD4 ; DomainShrinkInnerXLo:int@0xD8 ; UseD3Q19:bool@0xDC ; EnableEnemyForce:bool@0xDD ; _historySimSizes:Vector3Int@0xE0 ; _historyRenderSizes:Vector3@0xEC ; _simSizeChanged:bool@0xF8 |
| `VolumetricFogSimData` | class | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricFogSimData.cs` | _denTex:RenderTexture[]@0x10 ; _forceTex:RenderTexture[]@0x18 ; _lBMRhoUTex:RenderTexture[]@0x20 ; _lBMPixyTex:RenderTexture[]@0x28 ; _lBMFlagTex:RenderTexture[]@0x30 ; _renderTex:RenderTexture@0x38 ; _rminBuffer:ComputeBuffer@0x40 ; _enemyRminBuffer:ComputeBuffer@0x48 ; _sdfMinMaxBuffer:ComputeBuffer@0x50 ; _normalizedSDFTex:RenderTexture@0x58 ; _currenIndex:int@0x60 ; <SimSizes>k__BackingField:Vector3Int@0x64 ; <AlignedSimSizes>k__BackingField:Vector3Int@0x70 |
| `VolumetricWarFogRenderer` | class | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricWarFogRenderer.cs` | FlipNormalMesh:Mesh@0x0 ; _fogOfWar:VolumetricFogOfWar@0x10 ; _skySH:Vector4[]@0x18 ; _volumetricFogRenderer:MeshRenderer@0x20 ; _root:Transform@0x28 |
| `VolumetricWarFogSimulation` | class | Volumétrique (LQT) | `VolumetricWarFogRuntime/LQT/VolumetricWarFogSimulation.cs` | SimulationSampler:ProfilingSampler[]@0x0 ; _fogOfWar:VolumetricFogOfWar@0x10 ; _simShader:ComputeShader@0x18 ; _krnlInitDen:int@0x20 ; _krnlAdvectDen:int@0x24 ; _krnlMipGenDen:int@0x28 ; _krnlInitLBM:int@0x2C ; _krnlInitRminBuffer:int@0x30 ; _krnlSimLBMD3Q19:int@0x34 ; _krnlSimLBMD3Q27:int@0x38 ; _krnlUpdateForceAndConfine:int@0x3C ; _krnlUpdateRminS:int@0x40 ; _krnlUpdateEnemyRminS:int@0x44 ; _krnlUpdateFog:int@0x48 ; _krnlFindSDFMinMax:int@0x4C ; _krnlNormalizeSDF:int@0x50 ; _simData:VolumetricFogSimData@0x58 ; _firstRun:bool@0x60 ; _friendlyUnitsBuffer:ComputeBuffer@0x68 ; _enemyUnitsBuffer:ComputeBuffer@0x70 ; _iter:int@0x78 |

---

## 4. Groupes de service

| Groupe | Types | Fiche |
|---|---:|---|
| Fog of War (cœur) | 5 | [services/01_fogofwar_manager.md](services/01_fogofwar_manager.md) |
| Visibilité / blur | 3 | [services/02_visibility_compute.md](services/02_visibility_compute.md) |
| Overlay HDRP | 2 | [services/03_overlay_pass.md](services/03_overlay_pass.md) |
| Volumétrique (LQT) | 11 | [services/04_volumetrique.md](services/04_volumetrique.md) |
| Minimap | 10 | [services/05_minimap.md](services/05_minimap.md) |
| Debug | 2 | [services/06_debug.md](services/06_debug.md) |
| **Total** | **33** | |

---

## 5. Points de repère (champs)

| Type | Champs clés | Offsets |
|---|---|---|
| `FogOfWarManager` | `_presentationComponentBuffers` / `_simulation` / `_unitManager` / `_staticGameData` / `_mapManager` / `_mapInfo` / `_visibilityComputeShader` / `_renderer` / `_blur` / `_overlayFog` / `_volumetricFog` / `_useOverlayFog` / `_useVolumetricFog` / `VisibilityTexture` / `VisibilityTextureBlurred` / `MinimapFogOfWarTexture` / `_trackedUnits` | `0x20` / `0x28` / `0x30` / `0x38` / `0x40` / `0x48` / `0x68` / `0x70` / `0x88` / `0x98` / `0xA0` / `0xA8` / `0xA9` / `0xB0` / `0xB8` / `0xC0` / `0xF0` |
| `VisibilityRendererCompute` | `_map` / `_maskTexture` / `_visibilityShader` / `_unitVisionRanges` / `_unitCount` / `_unitVisionRangeBuffer` | `0x10` / `0x30` / `0x38` / `0x40` / `0x48` / `0x50` |
| `FogOfWarOverlayPass` | `FogColor` / `FogColorTexture` / `FogFlowMap` / `_fowManager` / `_preview` / `_material` | `0x48` / `0x50` / `0x68` / `0x88` / `0x90` / `0x98` |
| `MinimapManager` | `_minimapRenderer` / `_cameraFrustumRenderer` / `_cameraController` / `_unitManager` / `_simulation` / `_unitSelector` / `_mapManager` / `_signalRouter` / `_playerInputHandler` | `0x20` / `0x28` / `0x30` / `0x38` / `0x40` / `0x48` / `0x50` / `0x58` / `0x60` |
| `MinimapRenderer` | `_entitySpriteTable` / `_inUseFootprints` / `_miniMapPool` / `_fogOfWarManager` / `_minimapShader` / `_selectedUnitLayer` / `_unselectedUnitLayer` | `0x20` / `0x40` / `0x78` / `0x80` / `0xD0` / `0xE0` / `0xF0` |
| `MinimapComputeLayer` | `_minimapTexture` / `_minimapShader` / `_unitFootprintBuffer` / `_unitCount` / `_unitMinimapGpuFootprints` / `_outputImage` / `_minimapInfo` | `0x10` / `0x18` / `0x30` / `0x38` / `0x40` / `0x48` / `0x50` |
| `VolumetricFogOfWar` | `Parameters` / `ParametersPresetHigh` / `ParametersPresetLow` / `_renderer` / `_simulation` / `FriendlyUnitCount` / `FriendlyUnitData` / `EnemyUnitCount` / `EnemyUnitData` | `0x20` / `0x28` / `0x30` / `0x38` / `0x40` / `0x5C` / `0x60` / `0x68` / `0x70` |

---

## 6. Voir aussi

- [`09_fogofwar_manager.md`](09_fogofwar_manager.md)
- [`13_minimap.md`](13_minimap.md)
- [`services/README.md`](services/README.md)