namespace UnityEngine.Rendering.HighDefinition;

internal class HDRenderPipelineRuntimeResources : HDRenderPipelineResources, IVersionable<Version>, IMigratableAsset
{
	[ReloadGroup]
	internal sealed class AssetResources
	{
		[Reload("Runtime/RenderPipelineResources/defaultDiffusionProfile.asset", Package::Root (1))]
		public DiffusionProfileSettings defaultDiffusionProfile; //Field offset: 0x10
		[Reload("Runtime/RenderPipelineResources/Mesh/Cylinder.fbx", Package::Root (1))]
		public Mesh emissiveCylinderMesh; //Field offset: 0x18
		[Reload("Runtime/RenderPipelineResources/Mesh/Quad.fbx", Package::Root (1))]
		public Mesh emissiveQuadMesh; //Field offset: 0x20
		[Reload("Runtime/RenderPipelineResources/Mesh/Sphere.fbx", Package::Root (1))]
		public Mesh sphereMesh; //Field offset: 0x28
		[Reload("Runtime/RenderPipelineResources/Mesh/ProbeDebugSphere.fbx", Package::Root (1))]
		public Mesh probeDebugSphere; //Field offset: 0x30
		[Reload("Runtime/RenderPipelineResources/Mesh/ProbeDebugPyramid.fbx", Package::Root (1))]
		public Mesh pyramidMesh; //Field offset: 0x38

		public AssetResources() { }

	}

	[ReloadGroup]
	internal sealed class MaterialResources
	{
		[Reload("Runtime/RenderPipelineResources/Material/AreaLightCookieViewer.mat", Package::Root (1))]
		public Material areaLightCookieMaterial; //Field offset: 0x10

		public MaterialResources() { }

	}

	[ReloadGroup]
	internal sealed class ShaderGraphResources
	{
		[Reload("Runtime/ShaderLibrary/SolidColor.shadergraph", Package::Root (1))]
		public Shader objectIDPS; //Field offset: 0x10
		[Reload("Runtime/RenderPipelineResources/ShaderGraph/DefaultFogVolume.shadergraph", Package::Root (1))]
		public Shader defaultFogVolumeShader; //Field offset: 0x18

		public ShaderGraphResources() { }

	}

	[ReloadGroup]
	internal sealed class ShaderResources
	{
		[Reload("Runtime/Material/Lit/Lit.shader", Package::Root (1))]
		public Shader defaultPS; //Field offset: 0x10
		[Reload("Runtime/Debug/DebugDisplayLatlong.Shader", Package::Root (1))]
		public Shader debugDisplayLatlongPS; //Field offset: 0x18
		[Reload("Runtime/Debug/DebugViewMaterialGBuffer.Shader", Package::Root (1))]
		public Shader debugViewMaterialGBufferPS; //Field offset: 0x20
		[Reload("Runtime/Debug/DebugViewTiles.Shader", Package::Root (1))]
		public Shader debugViewTilesPS; //Field offset: 0x28
		[Reload("Runtime/Debug/DebugFullScreen.Shader", Package::Root (1))]
		public Shader debugFullScreenPS; //Field offset: 0x30
		[Reload("Runtime/Debug/DebugColorPicker.Shader", Package::Root (1))]
		public Shader debugColorPickerPS; //Field offset: 0x38
		[Reload("Runtime/Debug/DebugExposure.Shader", Package::Root (1))]
		public Shader debugExposurePS; //Field offset: 0x40
		[Reload("Runtime/Debug/DebugHDR.Shader", Package::Root (1))]
		public Shader debugHDRPS; //Field offset: 0x48
		[Reload("Runtime/Debug/DebugLightVolumes.Shader", Package::Root (1))]
		public Shader debugLightVolumePS; //Field offset: 0x50
		[Reload("Runtime/Debug/DebugLightVolumes.compute", Package::Root (1))]
		public ComputeShader debugLightVolumeCS; //Field offset: 0x58
		[Reload("Runtime/Debug/DebugBlitQuad.Shader", Package::Root (1))]
		public Shader debugBlitQuad; //Field offset: 0x60
		[Reload("Runtime/Debug/DebugVTBlit.Shader", Package::Root (1))]
		public Shader debugViewVirtualTexturingBlit; //Field offset: 0x68
		[Reload("Runtime/Debug/MaterialError.Shader", Package::Root (1))]
		public Shader materialError; //Field offset: 0x70
		[Reload("Runtime/Debug/MaterialLoading.shader", Package::Root (1))]
		public Shader materialLoading; //Field offset: 0x78
		[Reload("Runtime/Debug/ClearDebugBuffer.compute", Package::Root (1))]
		public ComputeShader clearDebugBufferCS; //Field offset: 0x80
		[Reload("Runtime/Debug/ProbeVolumeDebug.shader", Package::Root (1))]
		public Shader probeVolumeDebugShader; //Field offset: 0x88
		[Reload("Runtime/Debug/ProbeVolumeOffsetDebug.shader", Package::Root (1))]
		public Shader probeVolumeOffsetDebugShader; //Field offset: 0x90
		[Reload("Runtime/Lighting/ProbeVolume/ProbeVolumeBlendStates.compute", Package::Root (1))]
		public ComputeShader probeVolumeBlendStatesCS; //Field offset: 0x98
		[Reload("Runtime/Debug/DebugWaveform.shader", Package::Root (1))]
		public Shader debugWaveformPS; //Field offset: 0xA0
		[Reload("Runtime/Debug/DebugWaveform.compute", Package::Root (1))]
		public ComputeShader debugWaveformCS; //Field offset: 0xA8
		[Reload("Runtime/Debug/DebugVectorscope.shader", Package::Root (1))]
		public Shader debugVectorscopePS; //Field offset: 0xB0
		[Reload("Runtime/Debug/DebugVectorscope.compute", Package::Root (1))]
		public ComputeShader debugVectorscopeCS; //Field offset: 0xB8
		[Reload("Runtime/Lighting/Deferred.Shader", Package::Root (1))]
		public Shader deferredPS; //Field offset: 0xC0
		[Reload("Runtime/RenderPipeline/RenderPass/ColorPyramidPS.Shader", Package::Root (1))]
		public Shader colorPyramidPS; //Field offset: 0xC8
		[Reload("Runtime/RenderPipeline/RenderPass/DepthPyramid.compute", Package::Root (1))]
		public ComputeShader depthPyramidCS; //Field offset: 0xD0
		[Reload("Runtime/RenderPipeline/RenderPass/GenerateMaxZ.compute", Package::Root (1))]
		public ComputeShader maxZCS; //Field offset: 0xD8
		[Reload("Runtime/Core/CoreResources/GPUCopy.compute", Package::Root (1))]
		public ComputeShader copyChannelCS; //Field offset: 0xE0
		[Reload("Runtime/Lighting/ScreenSpaceLighting/ScreenSpaceReflections.compute", Package::Root (1))]
		public ComputeShader screenSpaceReflectionsCS; //Field offset: 0xE8
		[Reload("Runtime/RenderPipeline/RenderPass/Distortion/ApplyDistortion.shader", Package::Root (1))]
		public Shader applyDistortionPS; //Field offset: 0xF0
		[Reload("Runtime/Lighting/LightLoop/cleardispatchindirect.compute", Package::Root (1))]
		public ComputeShader clearDispatchIndirectCS; //Field offset: 0xF8
		[Reload("Runtime/Lighting/LightLoop/ClearLightLists.compute", Package::Root (1))]
		public ComputeShader clearLightListsCS; //Field offset: 0x100
		[Reload("Runtime/Lighting/LightLoop/builddispatchindirect.compute", Package::Root (1))]
		public ComputeShader buildDispatchIndirectCS; //Field offset: 0x108
		[Reload("Runtime/Lighting/LightLoop/scrbound.compute", Package::Root (1))]
		public ComputeShader buildScreenAABBCS; //Field offset: 0x110
		[Reload("Runtime/Lighting/LightLoop/lightlistbuild.compute", Package::Root (1))]
		public ComputeShader buildPerTileLightListCS; //Field offset: 0x118
		[Reload("Runtime/Lighting/LightLoop/lightlistbuild-bigtile.compute", Package::Root (1))]
		public ComputeShader buildPerBigTileLightListCS; //Field offset: 0x120
		[Reload("Runtime/Lighting/LightLoop/lightlistbuild-clustered.compute", Package::Root (1))]
		public ComputeShader buildPerVoxelLightListCS; //Field offset: 0x128
		[Reload("Runtime/Lighting/LightLoop/lightlistbuild-clearatomic.compute", Package::Root (1))]
		public ComputeShader lightListClusterClearAtomicIndexCS; //Field offset: 0x130
		[Reload("Runtime/Lighting/LightLoop/materialflags.compute", Package::Root (1))]
		public ComputeShader buildMaterialFlagsCS; //Field offset: 0x138
		[Reload("Runtime/Lighting/LightLoop/Deferred.compute", Package::Root (1))]
		public ComputeShader deferredCS; //Field offset: 0x140
		[Reload("Runtime/Lighting/Shadow/ContactShadows.compute", Package::Root (1))]
		public ComputeShader contactShadowCS; //Field offset: 0x148
		[Reload("Runtime/Lighting/VolumetricLighting/VolumeVoxelization.compute", Package::Root (1))]
		public ComputeShader volumeVoxelizationCS; //Field offset: 0x150
		[Reload("Runtime/Lighting/VolumetricLighting/VolumetricLighting.compute", Package::Root (1))]
		public ComputeShader volumetricLightingCS; //Field offset: 0x158
		[Reload("Runtime/Lighting/VolumetricLighting/VolumetricLightingFiltering.compute", Package::Root (1))]
		public ComputeShader volumetricLightingFilteringCS; //Field offset: 0x160
		[Reload("Runtime/Lighting/LightLoop/DeferredTile.shader", Package::Root (1))]
		public Shader deferredTilePS; //Field offset: 0x168
		[Reload("Runtime/Lighting/Shadow/ScreenSpaceShadows.shader", Package::Root (1))]
		public Shader screenSpaceShadowPS; //Field offset: 0x170
		[Reload("Runtime/Material/SubsurfaceScattering/SubsurfaceScattering.compute", Package::Root (1))]
		public ComputeShader subsurfaceScatteringCS; //Field offset: 0x178
		[Reload("Runtime/Material/SubsurfaceScattering/CombineLighting.shader", Package::Root (1))]
		public Shader combineLightingPS; //Field offset: 0x180
		[Reload("Runtime/Lighting/VolumetricLighting/DebugLocalVolumetricFogAtlas.shader", Package::Root (1))]
		public Shader debugLocalVolumetricFogAtlasPS; //Field offset: 0x188
		[Reload("Runtime/RenderPipeline/RenderPass/MotionVectors/CameraMotionVectors.shader", Package::Root (1))]
		public Shader cameraMotionVectorsPS; //Field offset: 0x190
		[Reload("Runtime/ShaderLibrary/ClearStencilBuffer.shader", Package::Root (1))]
		public Shader clearStencilBufferPS; //Field offset: 0x198
		[Reload("Runtime/ShaderLibrary/CopyStencilBuffer.shader", Package::Root (1))]
		public Shader copyStencilBufferPS; //Field offset: 0x1A0
		[Reload("Runtime/ShaderLibrary/CopyDepthBuffer.shader", Package::Root (1))]
		public Shader copyDepthBufferPS; //Field offset: 0x1A8
		[Reload("Runtime/ShaderLibrary/Blit.shader", Package::Root (1))]
		public Shader blitPS; //Field offset: 0x1B0
		[Reload("Runtime/ShaderLibrary/BlitColorAndDepth.shader", Package::Root (1))]
		public Shader blitColorAndDepthPS; //Field offset: 0x1B8
		[Reload("Runtime/Core/CoreResources/ClearBuffer2D.compute", Package::Root (1))]
		public ComputeShader clearBuffer2D; //Field offset: 0x1C0
		[Reload("Runtime/ShaderLibrary/DownsampleDepth.shader", Package::Root (1))]
		public Shader downsampleDepthPS; //Field offset: 0x1C8
		[Reload("Runtime/ShaderLibrary/UpsampleTransparent.shader", Package::Root (1))]
		public Shader upsampleTransparentPS; //Field offset: 0x1D0
		[Reload("Runtime/ShaderLibrary/ResolveStencilBuffer.compute", Package::Root (1))]
		public ComputeShader resolveStencilCS; //Field offset: 0x1D8
		[Reload("Runtime/Sky/BlitCubemap.shader", Package::Root (1))]
		public Shader blitCubemapPS; //Field offset: 0x1E0
		[Reload("Runtime/Material/GGXConvolution/BuildProbabilityTables.compute", Package::Root (1))]
		public ComputeShader buildProbabilityTablesCS; //Field offset: 0x1E8
		[Reload("Runtime/Material/GGXConvolution/ComputeGgxIblSampleData.compute", Package::Root (1))]
		public ComputeShader computeGgxIblSampleDataCS; //Field offset: 0x1F0
		[Reload("Runtime/Material/GGXConvolution/GGXConvolve.shader", Package::Root (1))]
		public Shader GGXConvolvePS; //Field offset: 0x1F8
		[Reload("Runtime/Material/Fabric/CharlieConvolve.shader", Package::Root (1))]
		public Shader charlieConvolvePS; //Field offset: 0x200
		[Reload("Runtime/Lighting/AtmosphericScattering/OpaqueAtmosphericScattering.shader", Package::Root (1))]
		public Shader opaqueAtmosphericScatteringPS; //Field offset: 0x208
		[Reload("Runtime/Sky/HDRISky/HDRISky.shader", Package::Root (1))]
		public Shader hdriSkyPS; //Field offset: 0x210
		[Reload("Runtime/Sky/HDRISky/IntegrateHDRISky.shader", Package::Root (1))]
		public Shader integrateHdriSkyPS; //Field offset: 0x218
		[Reload("Skybox/Cubemap", Package::Builtin (0))]
		public Shader skyboxCubemapPS; //Field offset: 0x220
		[Reload("Runtime/Sky/GradientSky/GradientSky.shader", Package::Root (1))]
		public Shader gradientSkyPS; //Field offset: 0x228
		[Reload("Runtime/Sky/AmbientProbeConvolution.compute", Package::Root (1))]
		public ComputeShader ambientProbeConvolutionCS; //Field offset: 0x230
		[Reload("Runtime/Sky/PhysicallyBasedSky/SkyLUTGenerator.compute", Package::Root (1))]
		public ComputeShader skyLUTGenerator; //Field offset: 0x238
		[Reload("Runtime/Sky/PhysicallyBasedSky/GroundIrradiancePrecomputation.compute", Package::Root (1))]
		public ComputeShader groundIrradiancePrecomputationCS; //Field offset: 0x240
		[Reload("Runtime/Sky/PhysicallyBasedSky/InScatteredRadiancePrecomputation.compute", Package::Root (1))]
		public ComputeShader inScatteredRadiancePrecomputationCS; //Field offset: 0x248
		[Reload("Runtime/Sky/PhysicallyBasedSky/PhysicallyBasedSky.shader", Package::Root (1))]
		public Shader physicallyBasedSkyPS; //Field offset: 0x250
		[Reload("Runtime/Lighting/PlanarReflectionFiltering.compute", Package::Root (1))]
		public ComputeShader planarReflectionFilteringCS; //Field offset: 0x258
		[Reload("Runtime/Sky/CloudSystem/CloudLayer/CloudLayer.shader", Package::Root (1))]
		public Shader cloudLayerPS; //Field offset: 0x260
		[Reload("Runtime/Sky/CloudSystem/CloudLayer/BakeCloudTexture.compute", Package::Root (1))]
		public ComputeShader bakeCloudTextureCS; //Field offset: 0x268
		[Reload("Runtime/Sky/CloudSystem/CloudLayer/BakeCloudShadows.compute", Package::Root (1))]
		public ComputeShader bakeCloudShadowsCS; //Field offset: 0x270
		[Reload("Runtime/Lighting/VolumetricLighting/VolumetricClouds.compute", Package::Root (1))]
		public ComputeShader volumetricCloudsCS; //Field offset: 0x278
		[Reload("Editor/Lighting/VolumetricClouds/CloudMapGenerator.compute", Package::Root (1))]
		public ComputeShader volumetricCloudMapGeneratorCS; //Field offset: 0x280
		[Reload("Runtime/Lighting/VolumetricLighting/VolumetricCloudsCombine.shader", Package::Root (1))]
		public Shader volumetricCloudsCombinePS; //Field offset: 0x288
		[Reload("Runtime/Water/WaterSimulation.compute", Package::Root (1))]
		public ComputeShader waterSimulationCS; //Field offset: 0x290
		[Reload("Runtime/Water/FourierTransform.compute", Package::Root (1))]
		public ComputeShader fourierTransformCS; //Field offset: 0x298
		[Reload("Runtime/RenderPipelineResources/ShaderGraph/Water.shadergraph", Package::Root (1))]
		public Shader waterPS; //Field offset: 0x2A0
		[Reload("Runtime/Water/WaterLighting.compute", Package::Root (1))]
		public ComputeShader waterLightingCS; //Field offset: 0x2A8
		[Reload("Runtime/Water/WaterCaustics.shader", Package::Root (1))]
		public Shader waterCausticsPS; //Field offset: 0x2B0
		[Reload("Runtime/Material/PreIntegratedFGD/PreIntegratedFGD_GGXDisneyDiffuse.shader", Package::Root (1))]
		public Shader preIntegratedFGD_GGXDisneyDiffusePS; //Field offset: 0x2B8
		[Reload("Runtime/Material/PreIntegratedFGD/PreIntegratedFGD_CharlieFabricLambert.shader", Package::Root (1))]
		public Shader preIntegratedFGD_CharlieFabricLambertPS; //Field offset: 0x2C0
		[Reload("Runtime/Material/AxF/PreIntegratedFGD_Ward.shader", Package::Root (1))]
		public Shader preIntegratedFGD_WardPS; //Field offset: 0x2C8
		[Reload("Runtime/Material/AxF/PreIntegratedFGD_CookTorrance.shader", Package::Root (1))]
		public Shader preIntegratedFGD_CookTorrancePS; //Field offset: 0x2D0
		[Reload("Runtime/Material/PreIntegratedFGD/PreIntegratedFGD_Marschner.shader", Package::Root (1))]
		public Shader preIntegratedFGD_MarschnerPS; //Field offset: 0x2D8
		[Reload("Runtime/Material/Hair/MultipleScattering/HairMultipleScatteringPreIntegration.compute", Package::Root (1))]
		public ComputeShader preIntegratedFiberScatteringCS; //Field offset: 0x2E0
		[Reload("Runtime/Material/VolumetricMaterial/VolumetricMaterial.compute", Package::Root (1))]
		public ComputeShader volumetricMaterialCS; //Field offset: 0x2E8
		[Reload("Runtime/Core/CoreResources/EncodeBC6H.compute", Package::Root (1))]
		public ComputeShader encodeBC6HCS; //Field offset: 0x2F0
		[Reload("Runtime/Core/CoreResources/CubeToPano.shader", Package::Root (1))]
		public Shader cubeToPanoPS; //Field offset: 0x2F8
		[Reload("Runtime/Core/CoreResources/BlitCubeTextureFace.shader", Package::Root (1))]
		public Shader blitCubeTextureFacePS; //Field offset: 0x300
		[Reload("Runtime/Material/LTCAreaLight/FilterAreaLightCookies.shader", Package::Root (1))]
		public Shader filterAreaLightCookiesPS; //Field offset: 0x308
		[Reload("Runtime/Core/CoreResources/ClearUIntTextureArray.compute", Package::Root (1))]
		public ComputeShader clearUIntTextureCS; //Field offset: 0x310
		[Reload("Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassUtils.shader", Package::Root (1))]
		public Shader customPassUtils; //Field offset: 0x318
		[Reload("Runtime/RenderPipeline/RenderPass/CustomPass/CustomPassRenderersUtils.shader", Package::Root (1))]
		public Shader customPassRenderersUtils; //Field offset: 0x320
		[Reload("Runtime/RenderPipeline/Utility/Texture3DAtlas.compute", Package::Root (1))]
		public ComputeShader texture3DAtlasCS; //Field offset: 0x328
		[Reload("Runtime/ShaderLibrary/XRMirrorView.shader", Package::Root (1))]
		public Shader xrMirrorViewPS; //Field offset: 0x330
		[Reload("Runtime/ShaderLibrary/XROcclusionMesh.shader", Package::Root (1))]
		public Shader xrOcclusionMeshPS; //Field offset: 0x338
		[Reload("Runtime/Lighting/Shadow/ShadowClear.shader", Package::Root (1))]
		public Shader shadowClearPS; //Field offset: 0x340
		[Reload("Runtime/Lighting/Shadow/EVSMBlur.compute", Package::Root (1))]
		public ComputeShader evsmBlurCS; //Field offset: 0x348
		[Reload("Runtime/Lighting/Shadow/DebugDisplayHDShadowMap.shader", Package::Root (1))]
		public Shader debugHDShadowMapPS; //Field offset: 0x350
		[Reload("Runtime/Lighting/Shadow/MomentShadows.compute", Package::Root (1))]
		public ComputeShader momentShadowsCS; //Field offset: 0x358
		[Reload("Runtime/Lighting/Shadow/ShadowBlit.shader", Package::Root (1))]
		public Shader shadowBlitPS; //Field offset: 0x360
		[Reload("Runtime/Material/Decal/DecalNormalBuffer.shader", Package::Root (1))]
		public Shader decalNormalBufferPS; //Field offset: 0x368
		[Reload("Runtime/Lighting/ScreenSpaceLighting/GTAO.compute", Package::Root (1))]
		public ComputeShader GTAOCS; //Field offset: 0x370
		[Reload("Runtime/Lighting/ScreenSpaceLighting/GTAOSpatialDenoise.compute", Package::Root (1))]
		public ComputeShader GTAOSpatialDenoiseCS; //Field offset: 0x378
		[Reload("Runtime/Lighting/ScreenSpaceLighting/GTAOTemporalDenoise.compute", Package::Root (1))]
		public ComputeShader GTAOTemporalDenoiseCS; //Field offset: 0x380
		[Reload("Runtime/Lighting/ScreenSpaceLighting/GTAOCopyHistory.compute", Package::Root (1))]
		public ComputeShader GTAOCopyHistoryCS; //Field offset: 0x388
		[Reload("Runtime/Lighting/ScreenSpaceLighting/GTAOBlurAndUpsample.compute", Package::Root (1))]
		public ComputeShader GTAOBlurAndUpsample; //Field offset: 0x390
		[Reload("Runtime/Lighting/ScreenSpaceLighting/ScreenSpaceGlobalIllumination.compute", Package::Root (1))]
		public ComputeShader screenSpaceGlobalIlluminationCS; //Field offset: 0x398
		[Reload("Runtime/RenderPipeline/RenderPass/MSAA/DepthValues.shader", Package::Root (1))]
		public Shader depthValuesPS; //Field offset: 0x3A0
		[Reload("Runtime/RenderPipeline/RenderPass/MSAA/ColorResolve.shader", Package::Root (1))]
		public Shader colorResolvePS; //Field offset: 0x3A8
		[Reload("Runtime/RenderPipeline/RenderPass/MSAA/MotionVecResolve.shader", Package::Root (1))]
		public Shader resolveMotionVecPS; //Field offset: 0x3B0
		[Reload("Runtime/PostProcessing/Shaders/AlphaCopy.compute", Package::Root (1))]
		public ComputeShader copyAlphaCS; //Field offset: 0x3B8
		[Reload("Runtime/PostProcessing/Shaders/NaNKiller.compute", Package::Root (1))]
		public ComputeShader nanKillerCS; //Field offset: 0x3C0
		[Reload("Runtime/PostProcessing/Shaders/Exposure.compute", Package::Root (1))]
		public ComputeShader exposureCS; //Field offset: 0x3C8
		[Reload("Runtime/PostProcessing/Shaders/HistogramExposure.compute", Package::Root (1))]
		public ComputeShader histogramExposureCS; //Field offset: 0x3D0
		[Reload("Runtime/PostProcessing/Shaders/ApplyExposure.compute", Package::Root (1))]
		public ComputeShader applyExposureCS; //Field offset: 0x3D8
		[Reload("Runtime/PostProcessing/Shaders/DebugHistogramImage.compute", Package::Root (1))]
		public ComputeShader debugImageHistogramCS; //Field offset: 0x3E0
		[Reload("Runtime/PostProcessing/Shaders/DebugHDRxyMapping.compute", Package::Root (1))]
		public ComputeShader debugHDRxyMappingCS; //Field offset: 0x3E8
		[Reload("Runtime/PostProcessing/Shaders/UberPost.compute", Package::Root (1))]
		public ComputeShader uberPostCS; //Field offset: 0x3F0
		[Reload("Runtime/PostProcessing/Shaders/LutBuilder3D.compute", Package::Root (1))]
		public ComputeShader lutBuilder3DCS; //Field offset: 0x3F8
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldKernel.compute", Package::Root (1))]
		public ComputeShader depthOfFieldKernelCS; //Field offset: 0x400
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldCoC.compute", Package::Root (1))]
		public ComputeShader depthOfFieldCoCCS; //Field offset: 0x408
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldCoCReproject.compute", Package::Root (1))]
		public ComputeShader depthOfFieldCoCReprojectCS; //Field offset: 0x410
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldCoCDilate.compute", Package::Root (1))]
		public ComputeShader depthOfFieldDilateCS; //Field offset: 0x418
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldMip.compute", Package::Root (1))]
		public ComputeShader depthOfFieldMipCS; //Field offset: 0x420
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldMipSafe.compute", Package::Root (1))]
		public ComputeShader depthOfFieldMipSafeCS; //Field offset: 0x428
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldPrefilter.compute", Package::Root (1))]
		public ComputeShader depthOfFieldPrefilterCS; //Field offset: 0x430
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldTileMax.compute", Package::Root (1))]
		public ComputeShader depthOfFieldTileMaxCS; //Field offset: 0x438
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldGather.compute", Package::Root (1))]
		public ComputeShader depthOfFieldGatherCS; //Field offset: 0x440
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldCombine.compute", Package::Root (1))]
		public ComputeShader depthOfFieldCombineCS; //Field offset: 0x448
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldPreCombineFar.compute", Package::Root (1))]
		public ComputeShader depthOfFieldPreCombineFarCS; //Field offset: 0x450
		[Reload("Runtime/PostProcessing/Shaders/DepthOfFieldClearIndirectArgs.compute", Package::Root (1))]
		public ComputeShader depthOfFieldClearIndirectArgsCS; //Field offset: 0x458
		[Reload("Runtime/PostProcessing/Shaders/PaniniProjection.compute", Package::Root (1))]
		public ComputeShader paniniProjectionCS; //Field offset: 0x460
		[Reload("Runtime/PostProcessing/Shaders/MotionBlurMotionVecPrep.compute", Package::Root (1))]
		public ComputeShader motionBlurMotionVecPrepCS; //Field offset: 0x468
		[Reload("Runtime/PostProcessing/Shaders/MotionBlurGenTilePass.compute", Package::Root (1))]
		public ComputeShader motionBlurGenTileCS; //Field offset: 0x470
		[Reload("Runtime/PostProcessing/Shaders/MotionBlurMergeTilePass.compute", Package::Root (1))]
		public ComputeShader motionBlurMergeTileCS; //Field offset: 0x478
		[Reload("Runtime/PostProcessing/Shaders/MotionBlurNeighborhoodTilePass.compute", Package::Root (1))]
		public ComputeShader motionBlurNeighborhoodTileCS; //Field offset: 0x480
		[Reload("Runtime/PostProcessing/Shaders/MotionBlur.compute", Package::Root (1))]
		public ComputeShader motionBlurCS; //Field offset: 0x488
		[Reload("Runtime/PostProcessing/Shaders/BloomPrefilter.compute", Package::Root (1))]
		public ComputeShader bloomPrefilterCS; //Field offset: 0x490
		[Reload("Runtime/PostProcessing/Shaders/BloomBlur.compute", Package::Root (1))]
		public ComputeShader bloomBlurCS; //Field offset: 0x498
		[Reload("Runtime/PostProcessing/Shaders/BloomUpsample.compute", Package::Root (1))]
		public ComputeShader bloomUpsampleCS; //Field offset: 0x4A0
		[Reload("Runtime/PostProcessing/Shaders/FXAA.compute", Package::Root (1))]
		public ComputeShader FXAACS; //Field offset: 0x4A8
		[Reload("Runtime/PostProcessing/Shaders/FinalPass.shader", Package::Root (1))]
		public Shader finalPassPS; //Field offset: 0x4B0
		[Reload("Runtime/PostProcessing/Shaders/ClearBlack.shader", Package::Root (1))]
		public Shader clearBlackPS; //Field offset: 0x4B8
		[Reload("Runtime/PostProcessing/Shaders/SubpixelMorphologicalAntialiasing.shader", Package::Root (1))]
		public Shader SMAAPS; //Field offset: 0x4C0
		[Reload("Runtime/PostProcessing/Shaders/TemporalAntialiasing.shader", Package::Root (1))]
		public Shader temporalAntialiasingPS; //Field offset: 0x4C8
		[Reload("Runtime/PostProcessing/Shaders/LensFlareDataDriven.shader", Package::Root (1))]
		public Shader lensFlareDataDrivenPS; //Field offset: 0x4D0
		[Reload("Runtime/PostProcessing/Shaders/LensFlareMergeOcclusionDataDriven.compute", Package::Root (1))]
		public ComputeShader lensFlareMergeOcclusionCS; //Field offset: 0x4D8
		[Reload("Runtime/PostProcessing/Shaders/DLSSBiasColorMask.shader", Package::Root (1))]
		public Shader DLSSBiasColorMaskPS; //Field offset: 0x4E0
		[Reload("Runtime/PostProcessing/Shaders/CompositeWithUIAndOETF.shader", Package::Root (1))]
		public Shader compositeUIAndOETFApplyPS; //Field offset: 0x4E8
		[Reload("Runtime/PostProcessing/Shaders/DoFCircleOfConfusion.compute", Package::Root (1))]
		public ComputeShader dofCircleOfConfusion; //Field offset: 0x4F0
		[Reload("Runtime/PostProcessing/Shaders/DoFGather.compute", Package::Root (1))]
		public ComputeShader dofGatherCS; //Field offset: 0x4F8
		[Reload("Runtime/PostProcessing/Shaders/DoFCoCMinMax.compute", Package::Root (1))]
		public ComputeShader dofCoCMinMaxCS; //Field offset: 0x500
		[Reload("Runtime/PostProcessing/Shaders/DoFMinMaxDilate.compute", Package::Root (1))]
		public ComputeShader dofMinMaxDilateCS; //Field offset: 0x508
		[Reload("Runtime/PostProcessing/Shaders/DoFCombine.compute", Package::Root (1))]
		public ComputeShader dofCombineCS; //Field offset: 0x510
		[Reload("Runtime/PostProcessing/Shaders/ContrastAdaptiveSharpen.compute", Package::Root (1))]
		public ComputeShader contrastAdaptiveSharpenCS; //Field offset: 0x518
		[Reload("Runtime/PostProcessing/Shaders/EdgeAdaptiveSpatialUpsampling.compute", Package::Root (1))]
		public ComputeShader edgeAdaptiveSpatialUpsamplingCS; //Field offset: 0x520
		[Reload("Runtime/VirtualTexturing/Shaders/DownsampleVTFeedback.compute", Package::Root (1))]
		public ComputeShader VTFeedbackDownsample; //Field offset: 0x528
		[Reload("Runtime/RenderPipeline/Accumulation/Shaders/Accumulation.compute", Package::Root (1))]
		public ComputeShader accumulationCS; //Field offset: 0x530
		[Reload("Runtime/RenderPipeline/Accumulation/Shaders/BlitAndExpose.compute", Package::Root (1))]
		public ComputeShader blitAndExposeCS; //Field offset: 0x538
		[Reload("Runtime/Compositor/Shaders/AlphaInjection.shader", Package::Root (1))]
		public Shader alphaInjectionPS; //Field offset: 0x540
		[Reload("Runtime/Compositor/Shaders/ChromaKeying.shader", Package::Root (1))]
		public Shader chromaKeyingPS; //Field offset: 0x548
		[Reload("Runtime/Compositor/Shaders/CustomClear.shader", Package::Root (1))]
		public Shader customClearPS; //Field offset: 0x550
		[Reload("Runtime/Lighting/ScreenSpaceLighting/BilateralUpsample.compute", Package::Root (1))]
		public ComputeShader bilateralUpsampleCS; //Field offset: 0x558
		[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Denoising/TemporalFilter.compute", Package::Root (1))]
		public ComputeShader temporalFilterCS; //Field offset: 0x560
		[Reload("Runtime/RenderPipeline/Raytracing/Shaders/Denoising/DiffuseDenoiser.compute", Package::Root (1))]
		public ComputeShader diffuseDenoiserCS; //Field offset: 0x568

		public ShaderResources() { }

	}

	[ReloadGroup]
	internal sealed class TextureResources
	{
		[Reload("Runtime/RenderPipelineResources/Texture/DebugFont.tga", Package::Root (1))]
		public Texture2D debugFontTex; //Field offset: 0x10
		[Reload("Runtime/Debug/ColorGradient.png", Package::Root (1))]
		public Texture2D colorGradient; //Field offset: 0x18
		[Reload("Runtime/RenderPipelineResources/Texture/Matcap/DefaultMatcap.png", Package::Root (1))]
		public Texture2D matcapTex; //Field offset: 0x20
		[Reload("Runtime/RenderPipelineResources/Texture/BlueNoise16/L/LDR_LLL1_{0}.png", 0, 32, Package::Root (1))]
		public Texture2D[] blueNoise16LTex; //Field offset: 0x28
		[Reload("Runtime/RenderPipelineResources/Texture/BlueNoise16/RGB/LDR_RGB1_{0}.png", 0, 32, Package::Root (1))]
		public Texture2D[] blueNoise16RGBTex; //Field offset: 0x30
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/OwenScrambledNoise4.png", Package::Root (1))]
		public Texture2D owenScrambledRGBATex; //Field offset: 0x38
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/OwenScrambledNoise256.png", Package::Root (1))]
		public Texture2D owenScrambled256Tex; //Field offset: 0x40
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/ScrambleNoise.png", Package::Root (1))]
		public Texture2D scramblingTex; //Field offset: 0x48
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/RankingTile1SPP.png", Package::Root (1))]
		public Texture2D rankingTile1SPP; //Field offset: 0x50
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/ScramblingTile1SPP.png", Package::Root (1))]
		public Texture2D scramblingTile1SPP; //Field offset: 0x58
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/RankingTile8SPP.png", Package::Root (1))]
		public Texture2D rankingTile8SPP; //Field offset: 0x60
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/ScramblingTile8SPP.png", Package::Root (1))]
		public Texture2D scramblingTile8SPP; //Field offset: 0x68
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/RankingTile256SPP.png", Package::Root (1))]
		public Texture2D rankingTile256SPP; //Field offset: 0x70
		[Reload("Runtime/RenderPipelineResources/Texture/CoherentNoise/ScramblingTile256SPP.png", Package::Root (1))]
		public Texture2D scramblingTile256SPP; //Field offset: 0x78
		[Reload("Runtime/RenderPipelineResources/Texture/EyeCausticLUT16R.exr", Package::Root (1))]
		public Texture3D eyeCausticLUT; //Field offset: 0x80
		[Reload("Runtime/RenderPipelineResources/Texture/VolumetricClouds/CloudLutRainAO.png", Package::Root (1))]
		public Texture2D cloudLutRainAO; //Field offset: 0x88
		[Reload("Runtime/RenderPipelineResources/Texture/VolumetricClouds/WorleyNoise128RGBA.png", Package::Root (1))]
		public Texture3D worleyNoise128RGBA; //Field offset: 0x90
		[Reload("Runtime/RenderPipelineResources/Texture/VolumetricClouds/WorleyNoise32RGB.png", Package::Root (1))]
		public Texture3D worleyNoise32RGB; //Field offset: 0x98
		[Reload("Runtime/RenderPipelineResources/Texture/VolumetricClouds/PerlinNoise32RGB.png", Package::Root (1))]
		public Texture3D perlinNoise32RGB; //Field offset: 0xA0
		[Reload("Runtime/RenderPipelineResources/Texture/Water/FoamSurface.png", Package::Root (1))]
		public Texture2D foamSurface; //Field offset: 0xA8
		[Reload(new IL2CPP_TYPE_STRING[] {"Runtime/RenderPipelineResources/Texture/FilmGrain/Thin01.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Thin02.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Medium01.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Medium02.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Medium03.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Medium04.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Medium05.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Medium06.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Large01.png", "Runtime/RenderPipelineResources/Texture/FilmGrain/Large02.png"}], Package::Root (1))]
		public Texture2D[] filmGrainTex; //Field offset: 0xB0
		[Reload("Runtime/RenderPipelineResources/Texture/SMAA/SearchTex.tga", Package::Root (1))]
		public Texture2D SMAASearchTex; //Field offset: 0xB8
		[Reload("Runtime/RenderPipelineResources/Texture/SMAA/AreaTex.tga", Package::Root (1))]
		public Texture2D SMAAAreaTex; //Field offset: 0xC0
		[Reload("Runtime/RenderPipelineResources/Texture/DefaultHDRISky.exr", Package::Root (1))]
		public Cubemap defaultHDRISky; //Field offset: 0xC8
		[Reload("Runtime/RenderPipelineResources/Texture/DefaultCloudMap.png", Package::Root (1))]
		public Texture2D defaultCloudMap; //Field offset: 0xD0

		public TextureResources() { }

	}

	private enum Version
	{
		None = 0,
		First = 1,
		RemovedEditorOnlyResources = 4,
	}

	public ShaderResources shaders; //Field offset: 0x18
	public MaterialResources materials; //Field offset: 0x20
	public TextureResources textures; //Field offset: 0x28
	public ShaderGraphResources shaderGraphs; //Field offset: 0x30
	public AssetResources assets; //Field offset: 0x38
	[FormerlySerializedAs("version")]
	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x40

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineRuntimeResources.Version>.version
	{
		private get { } //Length: 4
		private set { } //Length: 4
	}

	public HDRenderPipelineRuntimeResources() { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineRuntimeResources.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineRuntimeResources.Version>.set_version(Version value) { }

}

