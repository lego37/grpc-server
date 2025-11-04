namespace UnityEngine.Rendering.HighDefinition;

public class HDRenderPipeline : RenderPipeline, ICloudBackground, IDataProvider, IVolumetricCloud
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static RenderFunc<RenderAOPassData> <>9__195_0; //Field offset: 0x8
		public static RenderFunc<SpatialDenoiseAOPassData> <>9__197_0; //Field offset: 0x10
		public static RenderFunc<TemporalDenoiseAOPassData> <>9__199_0; //Field offset: 0x18
		public static RenderFunc<UpsampleAOPassData> <>9__201_0; //Field offset: 0x20
		public static RenderFunc<TraceSSGIPassData> <>9__220_0; //Field offset: 0x28
		public static RenderFunc<UpscaleSSGIPassData> <>9__222_0; //Field offset: 0x30
		public static RenderFunc<ScreenSpaceShadowDebugPassData> <>9__267_0; //Field offset: 0x38
		public static RenderFunc<WriteScreenSpaceShadowPassData> <>9__269_0; //Field offset: 0x40
		public static RenderFunc<RTShadowAreaPassData> <>9__275_0; //Field offset: 0x48
		public static RenderFunc<RTSDirectionalTracePassData> <>9__279_0; //Field offset: 0x50
		public static RenderFunc<SSSDirectionalTracePassData> <>9__281_0; //Field offset: 0x58
		public static RenderFunc<RTSPunctualTracePassData> <>9__285_0; //Field offset: 0x60
		public static RenderFunc<VolumetricCloudsAccumulationData> <>9__346_0; //Field offset: 0x68
		public static RenderFunc<VolumetricCloudsFullResolutionData> <>9__351_0; //Field offset: 0x70
		public static RenderFunc<VolumetricCloudsLowResolutionData> <>9__362_0; //Field offset: 0x78
		public static RenderFunc<VolumetricCloudsMapData> <>9__375_0; //Field offset: 0x80
		public static RenderFunc<VolumetricCloudsSkyHighPassData> <>9__404_0; //Field offset: 0x88
		public static RenderFunc<VolumetricCloudsSkyLowPassData> <>9__404_1; //Field offset: 0x90
		public static RenderFunc<VolumetricCloudsPreUpscalePassData> <>9__404_2; //Field offset: 0x98
		public static RenderFunc<VolumetricCloudsUpscalePassData> <>9__404_3; //Field offset: 0xA0
		public static RenderFunc<GenerateMaxZMaskPassData> <>9__438_0; //Field offset: 0xA8
		public static RenderFunc<HeightFogVoxelizationPassData> <>9__455_0; //Field offset: 0xB0
		public static RenderFunc<LocalVolumetricFogMaterialVoxelizationPassData> <>9__456_0; //Field offset: 0xB8
		public static RenderFunc<VolumetricLightingPassData> <>9__459_0; //Field offset: 0xC0
		public static Func<RTHandle> <>9__607_2; //Field offset: 0xC8
		public static UnityAction<HDCullingResults> <>9__607_3; //Field offset: 0xD0
		public static Action<RenderPipelineMaterial> <>9__618_0; //Field offset: 0xD8
		public static RenderFunc<MonitorsPassData> <>9__701_0; //Field offset: 0xE0
		public static RenderFunc<TransparencyOverdrawPassData> <>9__707_0; //Field offset: 0xE8
		public static RenderFunc<FullScreenDebugPassData> <>9__709_0; //Field offset: 0xF0
		public static RenderFunc<ResolveFullScreenDebugPassData> <>9__711_0; //Field offset: 0xF8
		public static RenderFunc<ResolveColorPickerDebugPassData> <>9__713_0; //Field offset: 0x100
		public static RenderFunc<SkyReflectionOverlayPassData> <>9__716_0; //Field offset: 0x108
		public static RenderFunc<RenderTileClusterDebugOverlayPassData> <>9__721_0; //Field offset: 0x110
		public static RenderFunc<RenderShadowsDebugOverlayPassData> <>9__723_0; //Field offset: 0x118
		public static RenderFunc<RenderDecalOverlayPassData> <>9__725_0; //Field offset: 0x120
		public static RenderFunc<DebugImageHistogramData> <>9__729_0; //Field offset: 0x128
		public static RenderFunc<GenerateHDRDebugData> <>9__731_0; //Field offset: 0x130
		public static RenderFunc<DebugHDRData> <>9__733_0; //Field offset: 0x138
		public static RenderFunc<DebugExposureData> <>9__735_0; //Field offset: 0x140
		public static RenderFunc<DebugViewMaterialData> <>9__738_0; //Field offset: 0x148
		public static RenderFunc<DebugViewMaterialData> <>9__738_1; //Field offset: 0x150
		public static RenderFunc<PushFullScreenDebugPassData> <>9__745_0; //Field offset: 0x158
		public static RenderFunc<PushFullScreenDebugPassData> <>9__748_0; //Field offset: 0x160
		public static RenderFunc<BuildGPULightListPassData> <>9__764_0; //Field offset: 0x168
		public static RenderFunc<PushGlobalCameraParamPassData> <>9__766_0; //Field offset: 0x170
		public static RenderFunc<DeferredLightingPassData> <>9__775_0; //Field offset: 0x178
		public static RenderFunc<RenderSSRPassData> <>9__779_0; //Field offset: 0x180
		public static RenderFunc<RenderContactShadowPassData> <>9__781_0; //Field offset: 0x188
		public static RenderFunc<RestoreNonJitteredPassData> <>9__905_0; //Field offset: 0x190
		public static RenderFunc<DLSSColorMaskPassData> <>9__907_0; //Field offset: 0x198
		public static RenderFunc<DLSSData> <>9__910_0; //Field offset: 0x1A0
		public static RenderFunc<AlphaCopyPassData> <>9__912_0; //Field offset: 0x1A8
		public static RenderFunc<StopNaNPassData> <>9__914_0; //Field offset: 0x1B0
		public static RenderFunc<DynamicExposureData> <>9__935_0; //Field offset: 0x1B8
		public static RenderFunc<DynamicExposureData> <>9__935_1; //Field offset: 0x1C0
		public static RenderFunc<ApplyExposureData> <>9__935_2; //Field offset: 0x1C8
		public static RenderFunc<CustomPostProcessData> <>9__938_0; //Field offset: 0x1D0
		public static RenderFunc<TemporalAntiAliasingData> <>9__948_0; //Field offset: 0x1D8
		public static RenderFunc<SMAAData> <>9__950_0; //Field offset: 0x1E0
		public static RenderFunc<DepthofFieldData> <>9__963_0; //Field offset: 0x1E8
		public static ScaleFunc <>9__963_1; //Field offset: 0x1F0
		public static RenderFunc<DepthofFieldData> <>9__963_2; //Field offset: 0x1F8
		public static RenderFunc<LensFlareData> <>9__965_0; //Field offset: 0x200
		public static RenderFunc<LensFlareData> <>9__966_0; //Field offset: 0x208
		public static Func<Light, Camera, Vector3, Single> <>9__967_1; //Field offset: 0x210
		public static RenderFunc<LensFlareData> <>9__967_0; //Field offset: 0x218
		public static RenderFunc<MotionBlurData> <>9__974_0; //Field offset: 0x220
		public static RenderFunc<PaniniProjectionData> <>9__979_0; //Field offset: 0x228
		public static RenderFunc<BloomData> <>9__982_0; //Field offset: 0x230
		public static RenderFunc<ColorGradingPassData> <>9__991_0; //Field offset: 0x238
		public static RenderFunc<UberPostPassData> <>9__1000_0; //Field offset: 0x240
		public static RenderFunc<FXAAData> <>9__1002_0; //Field offset: 0x248
		public static RenderFunc<CASData> <>9__1004_0; //Field offset: 0x250
		public static RenderFunc<EASUData> <>9__1006_0; //Field offset: 0x258
		public static RenderFunc<FinalPassData> <>9__1008_0; //Field offset: 0x260
		public static RenderFunc<RayTracingDepthPrepassData> <>9__1029_0; //Field offset: 0x268
		public static RenderFunc<DrawRendererListPassData> <>9__1031_0; //Field offset: 0x270
		public static RenderFunc<DrawRendererListPassData> <>9__1031_1; //Field offset: 0x278
		public static RenderFunc<DrawRendererListPassData> <>9__1032_0; //Field offset: 0x280
		public static RenderFunc<GBufferPassData> <>9__1038_0; //Field offset: 0x288
		public static RenderFunc<ResolvePrepassData> <>9__1040_0; //Field offset: 0x290
		public static RenderFunc<CopyDepthPassData> <>9__1042_0; //Field offset: 0x298
		public static RenderFunc<ResolveStencilPassData> <>9__1044_0; //Field offset: 0x2A0
		public static RenderFunc<RenderDBufferPassData> <>9__1057_0; //Field offset: 0x2A8
		public static RenderFunc<DBufferNormalPatchData> <>9__1059_0; //Field offset: 0x2B0
		public static RenderFunc<DownsampleDepthForLowResPassData> <>9__1061_0; //Field offset: 0x2B8
		public static RenderFunc<GenerateDepthPyramidPassData> <>9__1063_0; //Field offset: 0x2C0
		public static RenderFunc<CameraMotionVectorsPassData> <>9__1065_0; //Field offset: 0x2C8
		public static RenderFunc<FinalBlitPassData> <>9__1080_0; //Field offset: 0x2D0
		public static RenderFunc<UpdateParentExposureData> <>9__1082_0; //Field offset: 0x2D8
		public static RenderFunc<PushCameraGlobalMipBiasData> <>9__1086_0; //Field offset: 0x2E0
		public static RenderFunc<SetFinalTargetPassData> <>9__1088_0; //Field offset: 0x2E8
		public static RenderFunc<CopyXRDepthPassData> <>9__1090_0; //Field offset: 0x2F0
		public static RenderFunc<ForwardOpaquePassData> <>9__1099_0; //Field offset: 0x2F8
		public static RenderFunc<ForwardPassData> <>9__1100_0; //Field offset: 0x300
		public static RenderFunc<AfterPostProcessPassData> <>9__1105_0; //Field offset: 0x308
		public static RenderFunc<ForwardTransparentPassData> <>9__1106_0; //Field offset: 0x310
		public static RenderFunc<ForwardPassData> <>9__1107_0; //Field offset: 0x318
		public static RenderFunc<ForwardPassData> <>9__1108_0; //Field offset: 0x320
		public static RenderFunc<RenderLowResTransparentPassData> <>9__1110_0; //Field offset: 0x328
		public static RenderFunc<UpsampleTransparentPassData> <>9__1112_0; //Field offset: 0x330
		public static RenderFunc<SetGlobalColorPassData> <>9__1114_0; //Field offset: 0x338
		public static RenderFunc<RayTracingFlagMaskPassData> <>9__1116_0; //Field offset: 0x340
		public static RenderFunc<SendGeometryBuffersPassData> <>9__1121_0; //Field offset: 0x348
		public static RenderFunc<SendColorGraphicsBufferPassData> <>9__1123_0; //Field offset: 0x350
		public static RenderFunc<ClearStencilPassData> <>9__1125_0; //Field offset: 0x358
		public static RenderFunc<GenerateColorPyramidData> <>9__1129_0; //Field offset: 0x360
		public static RenderFunc<AccumulateDistortionPassData> <>9__1131_0; //Field offset: 0x368
		public static RenderFunc<RenderDistortionPassData> <>9__1133_0; //Field offset: 0x370
		public static RenderFunc<ResolveColorData> <>9__1137_0; //Field offset: 0x378
		public static RenderFunc<ResolveMotionVectorData> <>9__1139_0; //Field offset: 0x380
		public static RenderFunc<UpdatePostProcessScreenSizePassData> <>9__1143_0; //Field offset: 0x388
		public static RenderFunc<ResetCameraSizeForAfterPostProcessPassData> <>9__1145_0; //Field offset: 0x390
		public static RenderFunc<GenerateMipmapsPassData> <>9__1151_0; //Field offset: 0x398
		public static RenderFunc<SetGlobalTexturePassData> <>9__1153_0; //Field offset: 0x3A0
		public static RenderFunc<SetGlobalBufferPassData> <>9__1155_0; //Field offset: 0x3A8
		public static RenderFunc<XRRenderingPassData> <>9__1162_0; //Field offset: 0x3B0
		public static RenderFunc<XRRenderingPassData> <>9__1163_0; //Field offset: 0x3B8
		public static RenderFunc<RenderOcclusionMeshesPassData> <>9__1165_0; //Field offset: 0x3C0
		public static RenderFunc<BlitCameraTextureData> <>9__1167_0; //Field offset: 0x3C8
		public static RenderFunc<SubsurfaceScaterringPassData> <>9__1194_0; //Field offset: 0x3D0
		public static RenderFunc<RenderPathTracingData> <>9__1219_0; //Field offset: 0x3D8
		public static RenderFunc<RenderSkySamplingPassData> <>9__1222_0; //Field offset: 0x3E0
		public static RenderFunc<RTASDebugPassData> <>9__1259_0; //Field offset: 0x3E8
		public static RenderFunc<TraceRTAOPassData> <>9__1296_0; //Field offset: 0x3F0
		public static RenderFunc<ComposeRTAOPassData> <>9__1299_0; //Field offset: 0x3F8
		public static RenderFunc<ClearRTAOHistoryData> <>9__1301_0; //Field offset: 0x400
		public static RenderFunc<DeferredLightingRTRPassData> <>9__1317_0; //Field offset: 0x408
		public static RenderFunc<DirGenRTGIPassData> <>9__1328_0; //Field offset: 0x410
		public static RenderFunc<UpscaleRTGIPassData> <>9__1330_0; //Field offset: 0x418
		public static RenderFunc<TraceQualityRTGIPassData> <>9__1334_0; //Field offset: 0x420
		public static RenderFunc<RecursiveRenderingPassData> <>9__1346_0; //Field offset: 0x428
		public static RenderFunc<DirGenRTRPassData> <>9__1364_0; //Field offset: 0x430
		public static RenderFunc<AdjustWeightRTRPassData> <>9__1366_0; //Field offset: 0x438
		public static RenderFunc<UpscaleRTRPassData> <>9__1368_0; //Field offset: 0x440
		public static RenderFunc<TraceQualityRTRPassData> <>9__1373_0; //Field offset: 0x448
		public static RenderFunc<TraceRTSSSPassData> <>9__1388_0; //Field offset: 0x450
		public static RenderFunc<ComposeRTSSSPassData> <>9__1391_0; //Field offset: 0x458
		public static RenderFunc<WaterRenderingGBufferData> <>9__1451_0; //Field offset: 0x460
		public static RenderFunc<WaterRenderingSSRData> <>9__1454_0; //Field offset: 0x468
		public static RenderFunc<WaterRenderingDeferredData> <>9__1457_0; //Field offset: 0x470
		public static RenderFunc<UnderWaterRenderingData> <>9__1480_0; //Field offset: 0x478

		private static <>c() { }

		public <>c() { }

		internal RTHandle <.ctor>b__607_2() { }

		internal void <.ctor>b__607_3(HDCullingResults cullResult) { }

		internal void <AccumulateDistortion>b__1131_0(AccumulateDistortionPassData data, RenderGraphContext context) { }

		internal void <AdjustWeightRTR>b__1366_0(AdjustWeightRTRPassData data, RenderGraphContext ctx) { }

		internal void <BlitCameraTexture>b__1167_0(BlitCameraTextureData data, RenderGraphContext ctx) { }

		internal void <BlitFinalCameraTexture>b__1080_0(FinalBlitPassData data, RenderGraphContext context) { }

		internal void <BloomPass>b__982_0(BloomData data, RenderGraphContext ctx) { }

		internal void <BuildCoarseStencilAndResolveIfNeeded>b__1044_0(ResolveStencilPassData data, RenderGraphContext context) { }

		internal void <BuildGPULightList>b__764_0(BuildGPULightListPassData data, RenderGraphContext context) { }

		internal void <ClearAndHeightFogVoxelizationPass>b__455_0(HeightFogVoxelizationPassData data, RenderGraphContext ctx) { }

		internal void <ClearStencilBuffer>b__1125_0(ClearStencilPassData data, RenderGraphContext ctx) { }

		internal void <ColorGradingPass>b__991_0(ColorGradingPassData data, RenderGraphContext ctx) { }

		internal void <CombineRTSSS>b__1391_0(ComposeRTSSSPassData data, RenderGraphContext ctx) { }

		internal void <ComposeAO>b__1299_0(ComposeRTAOPassData data, RenderGraphContext ctx) { }

		internal void <ContrastAdaptiveSharpeningPass>b__1004_0(CASData data, RenderGraphContext ctx) { }

		internal void <CopyDepthBufferIfNeeded>b__1042_0(CopyDepthPassData data, RenderGraphContext context) { }

		internal void <CopyXRDepth>b__1090_0(CopyXRDepthPassData data, RenderGraphContext ctx) { }

		internal void <DecalNormalPatch>b__1059_0(DBufferNormalPatchData data, RenderGraphContext ctx) { }

		internal void <DeferredLightingRT>b__1317_0(DeferredLightingRTRPassData data, RenderGraphContext ctx) { }

		internal void <DepthOfFieldPass>b__963_0(DepthofFieldData data, RenderGraphContext ctx) { }

		internal Vector2Int <DepthOfFieldPass>b__963_1(Vector2Int size) { }

		internal void <DepthOfFieldPass>b__963_2(DepthofFieldData data, RenderGraphContext ctx) { }

		internal void <DirGenRTGI>b__1328_0(DirGenRTGIPassData data, RenderGraphContext ctx) { }

		internal void <DirGenRTR>b__1364_0(DirGenRTRPassData data, RenderGraphContext ctx) { }

		internal void <Dispose>b__618_0(RenderPipelineMaterial material) { }

		internal void <DoCopyAlpha>b__912_0(AlphaCopyPassData data, RenderGraphContext ctx) { }

		internal void <DoCustomPostProcess>b__938_0(CustomPostProcessData data, RenderGraphContext ctx) { }

		internal void <DoDLSSColorMaskPass>b__907_0(DLSSColorMaskPassData data, RenderGraphContext ctx) { }

		internal void <DoDLSSPass>b__910_0(DLSSData data, RenderGraphContext ctx) { }

		internal void <DoTemporalAntialiasing>b__948_0(TemporalAntiAliasingData data, RenderGraphContext ctx) { }

		internal void <DownsampleDepthForLowResTransparency>b__1061_0(DownsampleDepthForLowResPassData data, RenderGraphContext context) { }

		internal void <DynamicExposurePass>b__935_0(DynamicExposureData data, RenderGraphContext ctx) { }

		internal void <DynamicExposurePass>b__935_1(DynamicExposureData data, RenderGraphContext ctx) { }

		internal void <DynamicExposurePass>b__935_2(ApplyExposureData data, RenderGraphContext ctx) { }

		internal void <EdgeAdaptiveSpatialUpsampling>b__1006_0(EASUData data, RenderGraphContext ctx) { }

		internal void <EvaluateRTASDebugView>b__1259_0(RTASDebugPassData data, RenderGraphContext ctx) { }

		internal void <EvaluateShadowDebugView>b__267_0(ScreenSpaceShadowDebugPassData data, RenderGraphContext ctx) { }

		internal void <FinalPass>b__1008_0(FinalPassData data, RenderGraphContext ctx) { }

		internal void <FogVolumeVoxelizationPass>b__456_0(LocalVolumetricFogMaterialVoxelizationPassData data, RenderGraphContext ctx) { }

		internal void <FXAAPass>b__1002_0(FXAAData data, RenderGraphContext ctx) { }

		internal void <GenerateColorPyramid>b__1129_0(GenerateColorPyramidData data, RenderGraphContext context) { }

		internal void <GenerateDebugHDRxyMapping>b__731_0(GenerateHDRDebugData data, RenderGraphContext ctx) { }

		internal void <GenerateDebugImageHistogram>b__729_0(DebugImageHistogramData data, RenderGraphContext ctx) { }

		internal void <GenerateDepthPyramid>b__1063_0(GenerateDepthPyramidPassData data, RenderGraphContext context) { }

		internal void <GenerateMaxZPass>b__438_0(GenerateMaxZMaskPassData data, RenderGraphContext ctx) { }

		internal void <GenerateMipmaps>b__1151_0(GenerateMipmapsPassData data, RenderGraphContext context) { }

		internal void <LensFlareComputeOcclusionDataDrivenPass>b__965_0(LensFlareData data, RenderGraphContext ctx) { }

		internal void <LensFlareDataDrivenPass>b__967_0(LensFlareData data, RenderGraphContext ctx) { }

		internal float <LensFlareDataDrivenPass>b__967_1(Light a, Camera b, Vector3 c) { }

		internal void <LensFlareMergeOcclusionDataDrivenPass>b__966_0(LensFlareData data, RenderGraphContext ctx) { }

		internal void <MotionBlurPass>b__974_0(MotionBlurData data, RenderGraphContext ctx) { }

		internal void <PaniniProjectionPass>b__979_0(PaniniProjectionData data, RenderGraphContext ctx) { }

		internal void <PreRenderVolumetricCloudMap>b__375_0(VolumetricCloudsMapData data, RenderGraphContext ctx) { }

		internal void <PushCameraGlobalMipBiasPass>b__1086_0(PushCameraGlobalMipBiasData data, RenderGraphContext context) { }

		internal void <PushColorPickerDebugTexture>b__748_0(PushFullScreenDebugPassData data, RenderGraphContext ctx) { }

		internal void <PushFullScreenDebugTexture>b__745_0(PushFullScreenDebugPassData data, RenderGraphContext ctx) { }

		internal void <PushGlobalCameraParams>b__766_0(PushGlobalCameraParamPassData data, RenderGraphContext context) { }

		internal void <QualityRTGI>b__1334_0(TraceQualityRTGIPassData data, RenderGraphContext ctx) { }

		internal void <QualityRTR>b__1373_0(TraceQualityRTRPassData data, RenderGraphContext ctx) { }

		internal void <RaytracingRecursiveRender>b__1346_0(RecursiveRenderingPassData data, RenderGraphContext ctx) { }

		internal void <RenderAfterPostProcessObjects>b__1105_0(AfterPostProcessPassData data, RenderGraphContext ctx) { }

		internal void <RenderAO>b__195_0(RenderAOPassData data, RenderGraphContext ctx) { }

		internal void <RenderAreaScreenSpaceShadow>b__275_0(RTShadowAreaPassData data, RenderGraphContext context) { }

		internal void <RenderCameraMotionVectors>b__1065_0(CameraMotionVectorsPassData data, RenderGraphContext context) { }

		internal void <RenderContactShadows>b__781_0(RenderContactShadowPassData data, RenderGraphContext ctx) { }

		internal void <RenderDBuffer>b__1057_0(RenderDBufferPassData data, RenderGraphContext context) { }

		internal void <RenderDebugViewMaterial>b__738_0(DebugViewMaterialData data, RenderGraphContext context) { }

		internal void <RenderDebugViewMaterial>b__738_1(DebugViewMaterialData data, RenderGraphContext context) { }

		internal void <RenderDecalOverlay>b__725_0(RenderDecalOverlayPassData data, RenderGraphContext ctx) { }

		internal void <RenderDeferredLighting>b__775_0(DeferredLightingPassData data, RenderGraphContext context) { }

		internal void <RenderDepthPrepass>b__1031_0(DrawRendererListPassData data, RenderGraphContext context) { }

		internal void <RenderDepthPrepass>b__1031_1(DrawRendererListPassData data, RenderGraphContext context) { }

		internal void <RenderDirectionalLightScreenSpaceShadow>b__281_0(SSSDirectionalTracePassData data, RenderGraphContext ctx) { }

		internal void <RenderDistortion>b__1133_0(RenderDistortionPassData data, RenderGraphContext context) { }

		internal void <RenderExposureDebug>b__735_0(DebugExposureData data, RenderGraphContext ctx) { }

		internal void <RenderForwardError>b__1100_0(ForwardPassData data, RenderGraphContext context) { }

		internal void <RenderForwardOpaque>b__1099_0(ForwardOpaquePassData data, RenderGraphContext context) { }

		internal void <RenderForwardTransparent>b__1106_0(ForwardTransparentPassData data, RenderGraphContext context) { }

		internal void <RenderFullScreenDebug>b__709_0(FullScreenDebugPassData data, RenderGraphContext ctx) { }

		internal void <RenderGBuffer>b__1038_0(GBufferPassData data, RenderGraphContext context) { }

		internal void <RenderHDRDebug>b__733_0(DebugHDRData data, RenderGraphContext ctx) { }

		internal void <RenderLowResTransparent>b__1110_0(RenderLowResTransparentPassData data, RenderGraphContext context) { }

		internal void <RenderMonitorsOverlay>b__701_0(MonitorsPassData passData, RenderGraphContext ctx) { }

		internal void <RenderObjectsMotionVectors>b__1032_0(DrawRendererListPassData data, RenderGraphContext context) { }

		internal void <RenderPathTracingFrame>b__1219_0(RenderPathTracingData data, RenderGraphContext ctx) { }

		internal void <RenderPunctualScreenSpaceShadow>b__285_0(RTSPunctualTracePassData data, RenderGraphContext ctx) { }

		internal void <RenderRayTracedDirectionalScreenSpaceShadow>b__279_0(RTSDirectionalTracePassData data, RenderGraphContext ctx) { }

		internal void <RenderRayTracingDepthPrepass>b__1029_0(RayTracingDepthPrepassData data, RenderGraphContext context) { }

		internal void <RenderRayTracingFlagMask>b__1116_0(RayTracingFlagMaskPassData data, RenderGraphContext context) { }

		internal void <RenderShadowsDebugOverlay>b__723_0(RenderShadowsDebugOverlayPassData data, RenderGraphContext ctx) { }

		internal void <RenderSkyReflectionOverlay>b__716_0(SkyReflectionOverlayPassData data, RenderGraphContext ctx) { }

		internal void <RenderSkySamplingData>b__1222_0(RenderSkySamplingPassData data, RenderGraphContext ctx) { }

		internal void <RenderSSR>b__779_0(RenderSSRPassData data, RenderGraphContext ctx) { }

		internal void <RenderSubsurfaceScatteringScreenSpace>b__1194_0(SubsurfaceScaterringPassData data, RenderGraphContext ctx) { }

		internal void <RenderTileClusterDebugOverlay>b__721_0(RenderTileClusterDebugOverlayPassData data, RenderGraphContext ctx) { }

		internal void <RenderTransparencyOverdraw>b__707_0(TransparencyOverdrawPassData data, RenderGraphContext ctx) { }

		internal void <RenderTransparentDepthPostpass>b__1108_0(ForwardPassData data, RenderGraphContext context) { }

		internal void <RenderTransparentDepthPrepass>b__1107_0(ForwardPassData data, RenderGraphContext context) { }

		internal void <RenderUnderWaterVolume>b__1480_0(UnderWaterRenderingData data, RenderGraphContext ctx) { }

		internal void <RenderVolumetricClouds_Accumulation>b__346_0(VolumetricCloudsAccumulationData data, RenderGraphContext ctx) { }

		internal void <RenderVolumetricClouds_FullResolution>b__351_0(VolumetricCloudsFullResolutionData data, RenderGraphContext ctx) { }

		internal void <RenderVolumetricClouds_LowResolution>b__362_0(VolumetricCloudsLowResolutionData data, RenderGraphContext ctx) { }

		internal void <RenderVolumetricClouds_Sky>b__404_0(VolumetricCloudsSkyHighPassData data, RenderGraphContext ctx) { }

		internal void <RenderVolumetricClouds_Sky>b__404_1(VolumetricCloudsSkyLowPassData data, RenderGraphContext ctx) { }

		internal void <RenderVolumetricClouds_Sky>b__404_2(VolumetricCloudsPreUpscalePassData data, RenderGraphContext ctx) { }

		internal void <RenderVolumetricClouds_Sky>b__404_3(VolumetricCloudsUpscalePassData data, RenderGraphContext ctx) { }

		internal void <RenderWaterGBuffer>b__1454_0(WaterRenderingSSRData data, RenderGraphContext ctx) { }

		internal void <RenderWaterLighting>b__1457_0(WaterRenderingDeferredData data, RenderGraphContext ctx) { }

		internal void <RenderWaterSurfaceGBuffer>b__1451_0(WaterRenderingGBufferData data, RenderGraphContext ctx) { }

		internal void <RenderXROcclusionMeshes>b__1165_0(RenderOcclusionMeshesPassData data, RenderGraphContext ctx) { }

		internal void <RequestAmbientOcclusionHistoryTexture>b__1301_0(ClearRTAOHistoryData data, RenderGraphContext ctx) { }

		internal void <ResetCameraSizeForAfterPostProcess>b__1145_0(ResetCameraSizeForAfterPostProcessPassData data, RenderGraphContext ctx) { }

		internal void <ResolveColorPickerDebug>b__713_0(ResolveColorPickerDebugPassData data, RenderGraphContext ctx) { }

		internal void <ResolveFullScreenDebug>b__711_0(ResolveFullScreenDebugPassData data, RenderGraphContext ctx) { }

		internal void <ResolveMotionVector>b__1139_0(ResolveMotionVectorData data, RenderGraphContext context) { }

		internal void <ResolveMSAAColor>b__1137_0(ResolveColorData data, RenderGraphContext context) { }

		internal void <ResolvePrepassBuffers>b__1040_0(ResolvePrepassData data, RenderGraphContext context) { }

		internal void <RestoreNonjitteredMatrices>b__905_0(RestoreNonJitteredPassData data, RenderGraphContext ctx) { }

		internal void <SendColorGraphicsBuffer>b__1123_0(SendColorGraphicsBufferPassData data, RenderGraphContext ctx) { }

		internal void <SendGeometryGraphicsBuffers>b__1121_0(SendGeometryBuffersPassData data, RenderGraphContext ctx) { }

		internal void <SetFinalTarget>b__1088_0(SetFinalTargetPassData data, RenderGraphContext ctx) { }

		internal void <SetGlobalBuffer>b__1155_0(SetGlobalBufferPassData data, RenderGraphContext context) { }

		internal void <SetGlobalColorForCustomPass>b__1114_0(SetGlobalColorPassData data, RenderGraphContext context) { }

		internal void <SetGlobalTexture>b__1153_0(SetGlobalTexturePassData data, RenderGraphContext context) { }

		internal void <SMAAPass>b__950_0(SMAAData data, RenderGraphContext ctx) { }

		internal void <SpatialDenoiseAO>b__197_0(SpatialDenoiseAOPassData data, RenderGraphContext ctx) { }

		internal void <StartXRSinglePass>b__1162_0(XRRenderingPassData data, RenderGraphContext context) { }

		internal void <StopNaNsPass>b__914_0(StopNaNPassData data, RenderGraphContext ctx) { }

		internal void <StopXRSinglePass>b__1163_0(XRRenderingPassData data, RenderGraphContext context) { }

		internal void <TemporalDenoiseAO>b__199_0(TemporalDenoiseAOPassData data, RenderGraphContext ctx) { }

		internal void <TraceAO>b__1296_0(TraceRTAOPassData data, RenderGraphContext ctx) { }

		internal void <TraceRTSSS>b__1388_0(TraceRTSSSPassData data, RenderGraphContext ctx) { }

		internal void <TraceSSGI>b__220_0(TraceSSGIPassData data, RenderGraphContext ctx) { }

		internal void <UberPass>b__1000_0(UberPostPassData data, RenderGraphContext ctx) { }

		internal void <UpdateParentExposure>b__1082_0(UpdateParentExposureData data, RenderGraphContext context) { }

		internal void <UpdatePostProcessScreenSize>b__1143_0(UpdatePostProcessScreenSizePassData data, RenderGraphContext ctx) { }

		internal void <UpsampleAO>b__201_0(UpsampleAOPassData data, RenderGraphContext ctx) { }

		internal void <UpsampleTransparent>b__1112_0(UpsampleTransparentPassData data, RenderGraphContext context) { }

		internal void <UpscaleRTGI>b__1330_0(UpscaleRTGIPassData data, RenderGraphContext ctx) { }

		internal void <UpscaleRTR>b__1368_0(UpscaleRTRPassData data, RenderGraphContext ctx) { }

		internal void <UpscaleSSGI>b__222_0(UpscaleSSGIPassData data, RenderGraphContext ctx) { }

		internal void <VolumetricLightingPass>b__459_0(VolumetricLightingPassData data, RenderGraphContext ctx) { }

		internal void <WriteScreenSpaceShadow>b__269_0(WriteScreenSpaceShadowPassData data, RenderGraphContext ctx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1056_0
	{
		public TextureHandle dbuffer0; //Field offset: 0x10

		public <>c__DisplayClass1056_0() { }

		internal void <SetupDBuffer>b__0(SetupDBufferPassData data, RenderGraphContext context) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1103_0
	{
		public HDCamera hdCamera; //Field offset: 0x10

		public <>c__DisplayClass1103_0() { }

		internal void <RenderTransparentUI>b__0(RenderOffscreenUIData data, RenderGraphContext context) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1121_0
	{
		public RTHandle localNormalBuffer; //Field offset: 0x10

		public <>c__DisplayClass1121_0() { }

		internal RTHandle <SendGeometryGraphicsBuffers>g__Allocator|1(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1121_1
	{
		public RTHandle localDepthBuffer; //Field offset: 0x10

		public <>c__DisplayClass1121_1() { }

		internal RTHandle <SendGeometryGraphicsBuffers>g__Allocator|2(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

		internal RTHandle <SendGeometryGraphicsBuffers>g__Allocator1|3(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1148_0
	{
		public HDCamera hdCamera; //Field offset: 0x10

		public <>c__DisplayClass1148_0() { }

		internal void <RenderScreenSpaceOverlayUI>b__0(RenderScreenSpaceOverlayData data, RenderGraphContext ctx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass470_0
	{
		public RenderAccumulationPassData passData; //Field offset: 0x10

		public <>c__DisplayClass470_0() { }

		internal void <RenderAccumulation>b__0(RenderAccumulationPassData data, RenderGraphContext ctx) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass607_0
	{
		public HDRenderPipelineAsset asset; //Field offset: 0x10
		public HDRenderPipeline <>4__this; //Field offset: 0x18

		public <>c__DisplayClass607_0() { }

		internal void <.ctor>b__0(RenderPipelineMaterial material) { }

		internal RTHandle <.ctor>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass719_0
	{
		public bool applyExposure; //Field offset: 0x10
		public int slice; //Field offset: 0x14

		public <>c__DisplayClass719_0() { }

		internal void <RenderAtlasDebugOverlay>b__0(RenderAtlasDebugOverlayPassData data, RenderGraphContext ctx) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass982_0
	{
		public RTHandle sourceRT; //Field offset: 0x0

	}

	private class AccumulateDistortionPassData
	{
		public TextureHandle distortionBuffer; //Field offset: 0x10
		public TextureHandle depthStencilBuffer; //Field offset: 0x18
		public RendererListHandle distortionRendererList; //Field offset: 0x20
		public FrameSettings frameSettings; //Field offset: 0x28

		public AccumulateDistortionPassData() { }

	}

	private class AdjustWeightRTRPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float minSmoothness; //Field offset: 0x1C
		public float smoothnessFadeStart; //Field offset: 0x20
		public ComputeShader reflectionFilterCS; //Field offset: 0x28
		public int adjustWeightKernel; //Field offset: 0x30
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x34
		public TextureHandle depthStencilBuffer; //Field offset: 0x94
		public TextureHandle normalBuffer; //Field offset: 0x9C
		public TextureHandle clearCoatMaskTexture; //Field offset: 0xA4
		public TextureHandle lightingTexture; //Field offset: 0xAC
		public TextureHandle directionTexture; //Field offset: 0xB4
		public TextureHandle outputTexture; //Field offset: 0xBC

		public AdjustWeightRTRPassData() { }

	}

	private class AfterPostProcessPassData
	{
		public ShaderVariablesGlobal globalCB; //Field offset: 0x10
		public HDCamera hdCamera; //Field offset: 0xB80
		public RendererListHandle opaqueAfterPostprocessRL; //Field offset: 0xB88
		public RendererListHandle transparentAfterPostprocessRL; //Field offset: 0xB90

		public AfterPostProcessPassData() { }

	}

	private class AlphaCopyPassData
	{
		public ComputeShader copyAlphaCS; //Field offset: 0x10
		public int copyAlphaKernel; //Field offset: 0x18
		public HDCamera hdCamera; //Field offset: 0x20
		public TextureHandle source; //Field offset: 0x28
		public TextureHandle outputAlpha; //Field offset: 0x30

		public AlphaCopyPassData() { }

	}

	private class ApplyExposureData
	{
		public ComputeShader applyExposureCS; //Field offset: 0x10
		public int applyExposureKernel; //Field offset: 0x18
		public int width; //Field offset: 0x1C
		public int height; //Field offset: 0x20
		public int viewCount; //Field offset: 0x24
		public TextureHandle source; //Field offset: 0x28
		public TextureHandle destination; //Field offset: 0x30
		public TextureHandle prevExposure; //Field offset: 0x38

		public ApplyExposureData() { }

	}

	private class BlitCameraTextureData
	{
		public TextureHandle source; //Field offset: 0x10
		public TextureHandle destination; //Field offset: 0x18
		public float mipLevel; //Field offset: 0x20
		public bool bilinear; //Field offset: 0x24

		public BlitCameraTextureData() { }

	}

	private class BloomData
	{
		public ComputeShader bloomPrefilterCS; //Field offset: 0x10
		public ComputeShader bloomBlurCS; //Field offset: 0x18
		public ComputeShader bloomUpsampleCS; //Field offset: 0x20
		public int bloomPrefilterKernel; //Field offset: 0x28
		public int bloomBlurKernel; //Field offset: 0x2C
		public int bloomDownsampleKernel; //Field offset: 0x30
		public int bloomUpsampleKernel; //Field offset: 0x34
		public int viewCount; //Field offset: 0x38
		public int bloomMipCount; //Field offset: 0x3C
		public Vector4[] bloomMipInfo; //Field offset: 0x40
		public float bloomScatterParam; //Field offset: 0x48
		public Vector4 thresholdParams; //Field offset: 0x4C
		public TextureHandle source; //Field offset: 0x5C
		public TextureHandle[] mipsDown; //Field offset: 0x68
		public TextureHandle[] mipsUp; //Field offset: 0x70

		public BloomData() { }

	}

	private struct BuildGPULightListOutput
	{
		public ComputeBufferHandle lightList; //Field offset: 0x0
		public ComputeBufferHandle tileList; //Field offset: 0x8
		public ComputeBufferHandle tileFeatureFlags; //Field offset: 0x10
		public ComputeBufferHandle dispatchIndirectBuffer; //Field offset: 0x18
		public ComputeBufferHandle bigTileLightList; //Field offset: 0x20
		public ComputeBufferHandle perVoxelOffset; //Field offset: 0x28
		public ComputeBufferHandle perVoxelLightLists; //Field offset: 0x30
		public ComputeBufferHandle perTileLogBaseTweak; //Field offset: 0x38

	}

	private class BuildGPULightListPassData
	{
		public int totalLightCount; //Field offset: 0x10
		public int viewCount; //Field offset: 0x14
		public bool runLightList; //Field offset: 0x18
		public bool clearLightLists; //Field offset: 0x19
		public bool enableFeatureVariants; //Field offset: 0x1A
		public bool computeMaterialVariants; //Field offset: 0x1B
		public bool computeLightVariants; //Field offset: 0x1C
		public bool skyEnabled; //Field offset: 0x1D
		public LightList lightList; //Field offset: 0x20
		public bool canClearLightList; //Field offset: 0x28
		public int directionalLightCount; //Field offset: 0x2C
		public ComputeShader clearLightListCS; //Field offset: 0x30
		public int clearLightListKernel; //Field offset: 0x38
		public ComputeShader screenSpaceAABBShader; //Field offset: 0x40
		public int screenSpaceAABBKernel; //Field offset: 0x48
		public ComputeShader bigTilePrepassShader; //Field offset: 0x50
		public int bigTilePrepassKernel; //Field offset: 0x58
		public bool runBigTilePrepass; //Field offset: 0x5C
		public int numBigTilesX; //Field offset: 0x60
		public int numBigTilesY; //Field offset: 0x64
		public ComputeShader buildPerTileLightListShader; //Field offset: 0x68
		public int buildPerTileLightListKernel; //Field offset: 0x70
		public bool runFPTL; //Field offset: 0x74
		public int numTilesFPTLX; //Field offset: 0x78
		public int numTilesFPTLY; //Field offset: 0x7C
		public int numTilesFPTL; //Field offset: 0x80
		public ComputeShader buildPerVoxelLightListShader; //Field offset: 0x88
		public ComputeShader clearClusterAtomicIndexShader; //Field offset: 0x90
		public int buildPerVoxelLightListKernel; //Field offset: 0x98
		public int numTilesClusterX; //Field offset: 0x9C
		public int numTilesClusterY; //Field offset: 0xA0
		public bool clusterNeedsDepth; //Field offset: 0xA4
		public ComputeShader buildMaterialFlagsShader; //Field offset: 0xA8
		public ComputeShader clearDispatchIndirectShader; //Field offset: 0xB0
		public ComputeShader buildDispatchIndirectShader; //Field offset: 0xB8
		public bool useComputeAsPixel; //Field offset: 0xC0
		public ShaderVariablesLightList lightListCB; //Field offset: 0xC4
		public TextureHandle depthBuffer; //Field offset: 0x2F4
		public TextureHandle stencilTexture; //Field offset: 0x2FC
		public TextureHandle[] gBuffer; //Field offset: 0x308
		public int gBufferCount; //Field offset: 0x310
		public ComputeBufferHandle convexBoundsBuffer; //Field offset: 0x314
		public ComputeBufferHandle AABBBoundsBuffer; //Field offset: 0x31C
		public ComputeBufferHandle globalLightListAtomic; //Field offset: 0x324
		public ComputeBufferHandle lightVolumeDataBuffer; //Field offset: 0x32C
		public BuildGPULightListOutput output; //Field offset: 0x334

		public BuildGPULightListPassData() { }

	}

	private class CameraMotionVectorsPassData
	{
		public Material cameraMotionVectorsMaterial; //Field offset: 0x10
		public TextureHandle motionVectorsBuffer; //Field offset: 0x18
		public TextureHandle depthBuffer; //Field offset: 0x20

		public CameraMotionVectorsPassData() { }

	}

	private class CASData
	{
		public ComputeShader casCS; //Field offset: 0x10
		public int initKernel; //Field offset: 0x18
		public int mainKernel; //Field offset: 0x1C
		public int viewCount; //Field offset: 0x20
		public int inputWidth; //Field offset: 0x24
		public int inputHeight; //Field offset: 0x28
		public int outputWidth; //Field offset: 0x2C
		public int outputHeight; //Field offset: 0x30
		public Vector4 hdroutParams; //Field offset: 0x34
		public TextureHandle source; //Field offset: 0x44
		public TextureHandle destination; //Field offset: 0x4C
		public ComputeBufferHandle casParametersBuffer; //Field offset: 0x54

		public CASData() { }

	}

	private class ClearRTAOHistoryData
	{
		public TextureHandle aoTexture; //Field offset: 0x10

		public ClearRTAOHistoryData() { }

	}

	private class ClearStencilPassData
	{
		public Material clearStencilMaterial; //Field offset: 0x10
		public TextureHandle colorBuffer; //Field offset: 0x18
		public TextureHandle depthBuffer; //Field offset: 0x20

		public ClearStencilPassData() { }

	}

	private struct CloudMapGenerationParameters
	{
		public int cloudMapResolution; //Field offset: 0x0
		public ComputeShader generationCS; //Field offset: 0x8
		public int generationKernel; //Field offset: 0x10
		public Texture cumulusMap; //Field offset: 0x18
		public float cumulusMapMultiplier; //Field offset: 0x20
		public Texture altostratusMap; //Field offset: 0x28
		public float altoStratusMapMultiplier; //Field offset: 0x30
		public Texture cumulonimbusMap; //Field offset: 0x38
		public float cumulonimbusMapMultiplier; //Field offset: 0x40
		public Texture rainMap; //Field offset: 0x48

	}

	public struct CloudModelData
	{
		public float densityMultiplier; //Field offset: 0x0
		public float shapeFactor; //Field offset: 0x4
		public float shapeScale; //Field offset: 0x8
		public float erosionFactor; //Field offset: 0xC
		public float erosionScale; //Field offset: 0x10
		public CloudErosionNoise erosionNoise; //Field offset: 0x14

	}

	private enum ClusterDepthSource
	{
		NoDepth = 0,
		Depth = 1,
		MSAA_Depth = 2,
		Count = 3,
	}

	private enum ClusterPrepassSource
	{
		None = 0,
		BigTile = 1,
		Count = 2,
	}

	public class ColorGradingPassData
	{
		public ComputeShader builderCS; //Field offset: 0x10
		public int builderKernel; //Field offset: 0x18
		public int lutSize; //Field offset: 0x1C
		public Vector4 colorFilter; //Field offset: 0x20
		public Vector3 lmsColorBalance; //Field offset: 0x30
		public Vector4 hueSatCon; //Field offset: 0x3C
		public Vector4 channelMixerR; //Field offset: 0x4C
		public Vector4 channelMixerG; //Field offset: 0x5C
		public Vector4 channelMixerB; //Field offset: 0x6C
		public Vector4 shadows; //Field offset: 0x7C
		public Vector4 midtones; //Field offset: 0x8C
		public Vector4 highlights; //Field offset: 0x9C
		public Vector4 shadowsHighlightsLimits; //Field offset: 0xAC
		public Vector4 lift; //Field offset: 0xBC
		public Vector4 gamma; //Field offset: 0xCC
		public Vector4 gain; //Field offset: 0xDC
		public Vector4 splitShadows; //Field offset: 0xEC
		public Vector4 splitHighlights; //Field offset: 0xFC
		public Vector4 hdroutParameters; //Field offset: 0x10C
		public Vector4 hdroutParameters2; //Field offset: 0x11C
		public ColorCurves curves; //Field offset: 0x130
		public HableCurve hableCurve; //Field offset: 0x138
		public Vector4 miscParams; //Field offset: 0x140
		public Texture externalLuT; //Field offset: 0x150
		public float lutContribution; //Field offset: 0x158
		public TonemappingMode tonemappingMode; //Field offset: 0x15C
		public TextureHandle logLut; //Field offset: 0x160

		public ColorGradingPassData() { }

	}

	private class ComposeRTAOPassData
	{
		public float intensity; //Field offset: 0x10
		public int actualWidth; //Field offset: 0x14
		public int actualHeight; //Field offset: 0x18
		public int viewCount; //Field offset: 0x1C
		public int intensityKernel; //Field offset: 0x20
		public ComputeShader aoShaderCS; //Field offset: 0x28
		public TextureHandle outputTexture; //Field offset: 0x30

		public ComposeRTAOPassData() { }

	}

	private class ComposeRTSSSPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool validSSGI; //Field offset: 0x1C
		public int combineSSSKernel; //Field offset: 0x20
		public ComputeShader rayTracingSubSurfaceCS; //Field offset: 0x28
		public Material combineLightingMat; //Field offset: 0x30
		public TextureHandle depthStencilBuffer; //Field offset: 0x38
		public TextureHandle sssColor; //Field offset: 0x40
		public TextureHandle ssgiBuffer; //Field offset: 0x48
		public TextureHandle diffuseLightingBuffer; //Field offset: 0x50
		public TextureHandle subsurfaceBuffer; //Field offset: 0x58
		public TextureHandle colorBuffer; //Field offset: 0x60

		public ComposeRTSSSPassData() { }

	}

	private class CopyDepthPassData
	{
		public TextureHandle inputDepth; //Field offset: 0x10
		public TextureHandle outputDepth; //Field offset: 0x18
		public GPUCopy GPUCopy; //Field offset: 0x20
		public int width; //Field offset: 0x28
		public int height; //Field offset: 0x2C

		public CopyDepthPassData() { }

	}

	private class CopyXRDepthPassData
	{
		public Material copyDepth; //Field offset: 0x10
		public Rect viewport; //Field offset: 0x18
		public TextureHandle depthBuffer; //Field offset: 0x28
		public TextureHandle output; //Field offset: 0x30
		public float dynamicResolutionScale; //Field offset: 0x38

		public CopyXRDepthPassData() { }

	}

	private class CustomPostProcessData
	{
		public TextureHandle source; //Field offset: 0x10
		public TextureHandle destination; //Field offset: 0x18
		public TextureHandle depthBuffer; //Field offset: 0x20
		public TextureHandle normalBuffer; //Field offset: 0x28
		public TextureHandle motionVecTexture; //Field offset: 0x30
		public HDCamera hdCamera; //Field offset: 0x38
		public CustomPostProcessVolumeComponent customPostProcess; //Field offset: 0x40
		public Vector4 postProcessScales; //Field offset: 0x48
		public Vector2Int postProcessViewportSize; //Field offset: 0x58

		public CustomPostProcessData() { }

	}

	private class DBufferNormalPatchData
	{
		public Material decalNormalBufferMaterial; //Field offset: 0x10
		public int dBufferCount; //Field offset: 0x18
		public int stencilRef; //Field offset: 0x1C
		public int stencilMask; //Field offset: 0x20
		public DBufferOutput dBuffer; //Field offset: 0x28
		public TextureHandle depthStencilBuffer; //Field offset: 0x38
		public TextureHandle normalBuffer; //Field offset: 0x40

		public DBufferNormalPatchData() { }

	}

	private struct DBufferOutput
	{
		public TextureHandle[] mrt; //Field offset: 0x0
		public int dBufferCount; //Field offset: 0x8

	}

	private class DebugExposureData
	{
		public LightingDebugSettings lightingDebugSettings; //Field offset: 0x10
		public HDCamera hdCamera; //Field offset: 0x18
		public Material debugExposureMaterial; //Field offset: 0x20
		public Vector4 proceduralMeteringParams1; //Field offset: 0x28
		public Vector4 proceduralMeteringParams2; //Field offset: 0x38
		public TextureHandle colorBuffer; //Field offset: 0x48
		public TextureHandle debugFullScreenTexture; //Field offset: 0x50
		public TextureHandle output; //Field offset: 0x58
		public TextureHandle currentExposure; //Field offset: 0x60
		public TextureHandle previousExposure; //Field offset: 0x68
		public TextureHandle debugExposureData; //Field offset: 0x70
		public HableCurve customToneMapCurve; //Field offset: 0x78
		public int lutSize; //Field offset: 0x80
		public ComputeBuffer histogramBuffer; //Field offset: 0x88

		public DebugExposureData() { }

	}

	private class DebugHDRData
	{
		public LightingDebugSettings lightingDebugSettings; //Field offset: 0x10
		public Material debugHDRMaterial; //Field offset: 0x18
		public Vector4 hdrOutputParams; //Field offset: 0x20
		public Vector4 hdrOutputParams2; //Field offset: 0x30
		public Vector4 hdrDebugParams; //Field offset: 0x40
		public int debugPass; //Field offset: 0x50
		public ComputeBufferHandle xyMappingBuffer; //Field offset: 0x54
		public TextureHandle colorBuffer; //Field offset: 0x5C
		public TextureHandle xyTexture; //Field offset: 0x64
		public TextureHandle debugFullScreenTexture; //Field offset: 0x6C
		public TextureHandle output; //Field offset: 0x74

		public DebugHDRData() { }

	}

	private class DebugImageHistogramData
	{
		public ComputeShader debugImageHistogramCS; //Field offset: 0x10
		public ComputeBuffer imageHistogram; //Field offset: 0x18
		public int debugImageHistogramKernel; //Field offset: 0x20
		public int cameraWidth; //Field offset: 0x24
		public int cameraHeight; //Field offset: 0x28
		public TextureHandle source; //Field offset: 0x2C

		public DebugImageHistogramData() { }

	}

	private class DebugOverlayPassData
	{
		public DebugOverlay debugOverlay; //Field offset: 0x10
		public TextureHandle colorBuffer; //Field offset: 0x18
		public TextureHandle depthBuffer; //Field offset: 0x20

		public DebugOverlayPassData() { }

	}

	private class DebugViewMaterialData
	{
		public TextureHandle outputColor; //Field offset: 0x10
		public TextureHandle outputDepth; //Field offset: 0x18
		public RendererListHandle opaqueRendererList; //Field offset: 0x20
		public RendererListHandle transparentRendererList; //Field offset: 0x28
		public Material debugGBufferMaterial; //Field offset: 0x30
		public FrameSettings frameSettings; //Field offset: 0x38
		public bool decalsEnabled; //Field offset: 0x78
		public ComputeBufferHandle perVoxelOffset; //Field offset: 0x7C
		public DBufferOutput dbuffer; //Field offset: 0x88
		public GBufferOutput gbuffer; //Field offset: 0x98
		public TextureHandle depthBuffer; //Field offset: 0xB0
		public Texture clearColorTexture; //Field offset: 0xB8
		public RenderTexture clearDepthTexture; //Field offset: 0xC0
		public bool clearDepth; //Field offset: 0xC8

		public DebugViewMaterialData() { }

	}

	private class DeferredLightingPassData
	{
		public int numTilesX; //Field offset: 0x10
		public int numTilesY; //Field offset: 0x14
		public int numTiles; //Field offset: 0x18
		public bool enableTile; //Field offset: 0x1C
		public bool outputSplitLighting; //Field offset: 0x1D
		public bool useComputeLightingEvaluation; //Field offset: 0x1E
		public bool enableFeatureVariants; //Field offset: 0x1F
		public bool enableShadowMasks; //Field offset: 0x20
		public int numVariants; //Field offset: 0x24
		public DebugDisplaySettings debugDisplaySettings; //Field offset: 0x28
		public ComputeShader deferredComputeShader; //Field offset: 0x30
		public int viewCount; //Field offset: 0x38
		public Material splitLightingMat; //Field offset: 0x40
		public Material regularLightingMat; //Field offset: 0x48
		public TextureHandle colorBuffer; //Field offset: 0x50
		public TextureHandle sssDiffuseLightingBuffer; //Field offset: 0x58
		public TextureHandle depthBuffer; //Field offset: 0x60
		public TextureHandle depthTexture; //Field offset: 0x68
		public int gbufferCount; //Field offset: 0x70
		public int lightLayersTextureIndex; //Field offset: 0x74
		public int shadowMaskTextureIndex; //Field offset: 0x78
		public TextureHandle[] gbuffer; //Field offset: 0x80
		public ComputeBufferHandle lightListBuffer; //Field offset: 0x88
		public ComputeBufferHandle tileFeatureFlagsBuffer; //Field offset: 0x90
		public ComputeBufferHandle tileListBuffer; //Field offset: 0x98
		public ComputeBufferHandle dispatchIndirectBuffer; //Field offset: 0xA0
		public LightingBuffers lightingBuffers; //Field offset: 0xA8

		public DeferredLightingPassData() { }

	}

	private struct DeferredLightingRTParameters
	{
		public bool rayBinning; //Field offset: 0x0
		public LayerMask layerMask; //Field offset: 0x4
		public bool diffuseLightingOnly; //Field offset: 0x8
		public bool halfResolution; //Field offset: 0x9
		public int rayCountType; //Field offset: 0xC
		public float lodBias; //Field offset: 0x10
		public int rayMiss; //Field offset: 0x14
		public int lastBounceFallbackHierarchy; //Field offset: 0x18
		public bool mixedTracing; //Field offset: 0x1C
		public int raySteps; //Field offset: 0x20
		public float nearClipPlane; //Field offset: 0x24
		public float farClipPlane; //Field offset: 0x28
		public bool transparent; //Field offset: 0x2C
		public int width; //Field offset: 0x30
		public int height; //Field offset: 0x34
		public int viewCount; //Field offset: 0x38
		public ComputeBuffer rayBinResult; //Field offset: 0x40
		public ComputeBuffer rayBinSizeResult; //Field offset: 0x48
		public ComputeBuffer mipChainBuffer; //Field offset: 0x50
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x58
		public HDRaytracingLightCluster lightCluster; //Field offset: 0x60
		public ComputeShader rayMarchingCS; //Field offset: 0x68
		public RayTracingShader gBufferRaytracingRT; //Field offset: 0x70
		public ComputeShader deferredRaytracingCS; //Field offset: 0x78
		public ComputeShader rayBinningCS; //Field offset: 0x80
		public ShaderVariablesRaytracing raytracingCB; //Field offset: 0x88

	}

	private class DeferredLightingRTRPassData
	{
		public DeferredLightingRTParameters parameters; //Field offset: 0x10
		public TextureHandle depthPyramid; //Field offset: 0xF8
		public TextureHandle depthStencilBuffer; //Field offset: 0x100
		public TextureHandle normalBuffer; //Field offset: 0x108
		public TextureHandle ssgbuffer0; //Field offset: 0x110
		public TextureHandle ssgbuffer1; //Field offset: 0x118
		public TextureHandle ssgbuffer2; //Field offset: 0x120
		public TextureHandle ssgbuffer3; //Field offset: 0x128
		public TextureHandle directionBuffer; //Field offset: 0x130
		public TextureHandle gbuffer0; //Field offset: 0x138
		public TextureHandle gbuffer1; //Field offset: 0x140
		public TextureHandle gbuffer2; //Field offset: 0x148
		public TextureHandle gbuffer3; //Field offset: 0x150
		public TextureHandle distanceBuffer; //Field offset: 0x158
		public TextureHandle litBuffer; //Field offset: 0x160
		public TextureHandle rayCountTexture; //Field offset: 0x168
		public Texture skyTexture; //Field offset: 0x170

		public DeferredLightingRTRPassData() { }

	}

	private class DepthofFieldData
	{
		public DepthOfFieldParameters parameters; //Field offset: 0x10
		public TextureHandle source; //Field offset: 0x1B0
		public TextureHandle destination; //Field offset: 0x1B8
		public TextureHandle depthBuffer; //Field offset: 0x1C0
		public TextureHandle motionVecTexture; //Field offset: 0x1C8
		public TextureHandle pingNearRGB; //Field offset: 0x1D0
		public TextureHandle pongNearRGB; //Field offset: 0x1D8
		public TextureHandle nearCoC; //Field offset: 0x1E0
		public TextureHandle nearAlpha; //Field offset: 0x1E8
		public TextureHandle dilatedNearCoC; //Field offset: 0x1F0
		public TextureHandle pingFarRGB; //Field offset: 0x1F8
		public TextureHandle pongFarRGB; //Field offset: 0x200
		public TextureHandle farCoC; //Field offset: 0x208
		public TextureHandle fullresCoC; //Field offset: 0x210
		public TextureHandle[] mips; //Field offset: 0x218
		public TextureHandle dilationPingPongRT; //Field offset: 0x220
		public TextureHandle prevCoC; //Field offset: 0x228
		public TextureHandle nextCoC; //Field offset: 0x230
		public TextureHandle depthMinMaxAvgMSAA; //Field offset: 0x238
		public ComputeBufferHandle bokehNearKernel; //Field offset: 0x240
		public ComputeBufferHandle bokehFarKernel; //Field offset: 0x248
		public ComputeBufferHandle bokehIndirectCmd; //Field offset: 0x250
		public ComputeBufferHandle nearBokehTileList; //Field offset: 0x258
		public ComputeBufferHandle farBokehTileList; //Field offset: 0x260
		public bool taaEnabled; //Field offset: 0x268

		public DepthofFieldData() { }

	}

	private struct DepthOfFieldParameters
	{
		public ComputeShader dofKernelCS; //Field offset: 0x0
		public int dofKernelKernel; //Field offset: 0x8
		public ComputeShader dofCoCCS; //Field offset: 0x10
		public int dofCoCKernel; //Field offset: 0x18
		public ComputeShader dofCoCReprojectCS; //Field offset: 0x20
		public int dofCoCReprojectKernel; //Field offset: 0x28
		public ComputeShader dofDilateCS; //Field offset: 0x30
		public int dofDilateKernel; //Field offset: 0x38
		public ComputeShader dofMipCS; //Field offset: 0x40
		public int dofMipColorKernel; //Field offset: 0x48
		public int dofMipCoCKernel; //Field offset: 0x4C
		public ComputeShader dofMipSafeCS; //Field offset: 0x50
		public int dofMipSafeKernel; //Field offset: 0x58
		public ComputeShader dofPrefilterCS; //Field offset: 0x60
		public int dofPrefilterKernel; //Field offset: 0x68
		public ComputeShader dofTileMaxCS; //Field offset: 0x70
		public int dofTileMaxKernel; //Field offset: 0x78
		public ComputeShader dofGatherCS; //Field offset: 0x80
		public int dofGatherNearKernel; //Field offset: 0x88
		public int dofGatherFarKernel; //Field offset: 0x8C
		public ComputeShader dofCombineCS; //Field offset: 0x90
		public int dofCombineKernel; //Field offset: 0x98
		public ComputeShader dofPrecombineFarCS; //Field offset: 0xA0
		public int dofPrecombineFarKernel; //Field offset: 0xA8
		public ComputeShader dofClearIndirectArgsCS; //Field offset: 0xB0
		public int dofClearIndirectArgsKernel; //Field offset: 0xB8
		public ComputeShader dofCircleOfConfusionCS; //Field offset: 0xC0
		public int dofCircleOfConfusionKernel; //Field offset: 0xC8
		public ComputeShader pbDoFCoCMinMaxCS; //Field offset: 0xD0
		public int pbDoFMinMaxKernel; //Field offset: 0xD8
		public ComputeShader pbDoFGatherCS; //Field offset: 0xE0
		public int pbDoFGatherKernel; //Field offset: 0xE8
		public ComputeShader pbDoFDilateCS; //Field offset: 0xF0
		public int pbDoFDilateKernel; //Field offset: 0xF8
		public ComputeShader pbDoFCombineCS; //Field offset: 0x100
		public int pbDoFCombineKernel; //Field offset: 0x108
		public int minMaxCoCTileSize; //Field offset: 0x10C
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x110
		public HDCamera camera; //Field offset: 0x130
		public Vector2Int viewportSize; //Field offset: 0x138
		public bool nearLayerActive; //Field offset: 0x140
		public bool farLayerActive; //Field offset: 0x141
		public bool highQualityFiltering; //Field offset: 0x142
		public bool useTiles; //Field offset: 0x143
		public bool resetPostProcessingHistory; //Field offset: 0x144
		public DepthOfFieldResolution resolution; //Field offset: 0x148
		public DepthOfFieldMode focusMode; //Field offset: 0x14C
		public Vector2 adaptiveSamplingWeights; //Field offset: 0x150
		public Vector2 physicalCameraCurvature; //Field offset: 0x158
		public float physicalCameraAperture; //Field offset: 0x160
		public float physicalCameraAnamorphism; //Field offset: 0x164
		public float physicalCameraBarrelClipping; //Field offset: 0x168
		public int physicalCameraBladeCount; //Field offset: 0x16C
		public int farSampleCount; //Field offset: 0x170
		public int nearSampleCount; //Field offset: 0x174
		public float farMaxBlur; //Field offset: 0x178
		public float nearMaxBlur; //Field offset: 0x17C
		public float nearFocusStart; //Field offset: 0x180
		public float nearFocusEnd; //Field offset: 0x184
		public float farFocusStart; //Field offset: 0x188
		public float farFocusEnd; //Field offset: 0x18C
		public float focusDistance; //Field offset: 0x190
		public Vector2Int threadGroup8; //Field offset: 0x194
		public bool useMipSafePath; //Field offset: 0x19C

	}

	private class DirGenRTGIPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool fullResolution; //Field offset: 0x1C
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x20
		public int dirGenKernel; //Field offset: 0x40
		public ComputeShader directionGenCS; //Field offset: 0x48
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x50
		public TextureHandle depthStencilBuffer; //Field offset: 0xB0
		public TextureHandle normalBuffer; //Field offset: 0xB8
		public TextureHandle outputBuffer; //Field offset: 0xC0

		public DirGenRTGIPassData() { }

	}

	private class DirGenRTRPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float minSmoothness; //Field offset: 0x1C
		public ComputeShader directionGenCS; //Field offset: 0x20
		public int dirGenKernel; //Field offset: 0x28
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x30
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x50
		public TextureHandle depthBuffer; //Field offset: 0xB0
		public TextureHandle stencilBuffer; //Field offset: 0xB8
		public TextureHandle normalBuffer; //Field offset: 0xC0
		public TextureHandle clearCoatMaskTexture; //Field offset: 0xC8
		public TextureHandle outputBuffer; //Field offset: 0xD0

		public DirGenRTRPassData() { }

	}

	private class DLSSColorMaskPassData
	{
		public Material colorMaskMaterial; //Field offset: 0x10
		public int destWidth; //Field offset: 0x18
		public int destHeight; //Field offset: 0x1C

		public DLSSColorMaskPassData() { }

	}

	private class DLSSData
	{
		public Parameters parameters; //Field offset: 0x10
		public CameraResourcesHandles resourceHandles; //Field offset: 0x60
		public DLSSPass pass; //Field offset: 0xE0

		public DLSSData() { }

	}

	private class DownsampleDepthForLowResPassData
	{
		public bool useGatherDownsample; //Field offset: 0x10
		public float downsampleScale; //Field offset: 0x14
		public Material downsampleDepthMaterial; //Field offset: 0x18
		public TextureHandle depthTexture; //Field offset: 0x20
		public TextureHandle downsampledDepthBuffer; //Field offset: 0x28
		public Rect viewport; //Field offset: 0x30
		public Vector2Int mip0Offset; //Field offset: 0x40
		public bool computesMip1OfAtlas; //Field offset: 0x48

		public DownsampleDepthForLowResPassData() { }

	}

	private class DrawRendererListPassData
	{
		public FrameSettings frameSettings; //Field offset: 0x10
		public RendererListHandle rendererList; //Field offset: 0x50

		public DrawRendererListPassData() { }

	}

	private class DynamicExposureData
	{
		public ComputeShader exposureCS; //Field offset: 0x10
		public ComputeShader histogramExposureCS; //Field offset: 0x18
		public int exposurePreparationKernel; //Field offset: 0x20
		public int exposureReductionKernel; //Field offset: 0x24
		public Texture textureMeteringMask; //Field offset: 0x28
		public Texture exposureCurve; //Field offset: 0x30
		public HDCamera camera; //Field offset: 0x38
		public Vector2Int viewportSize; //Field offset: 0x40
		public ComputeBuffer histogramBuffer; //Field offset: 0x48
		public ExposureMode exposureMode; //Field offset: 0x50
		public bool histogramUsesCurve; //Field offset: 0x54
		public bool histogramOutputDebugData; //Field offset: 0x55
		public Int32[] exposureVariants; //Field offset: 0x58
		public Vector4 exposureParams; //Field offset: 0x60
		public Vector4 exposureParams2; //Field offset: 0x70
		public Vector4 proceduralMaskParams; //Field offset: 0x80
		public Vector4 proceduralMaskParams2; //Field offset: 0x90
		public Vector4 histogramExposureParams; //Field offset: 0xA0
		public Vector4 adaptationParams; //Field offset: 0xB0
		public TextureHandle source; //Field offset: 0xC0
		public TextureHandle prevExposure; //Field offset: 0xC8
		public TextureHandle nextExposure; //Field offset: 0xD0
		public TextureHandle exposureDebugData; //Field offset: 0xD8
		public TextureHandle tmpTarget1024; //Field offset: 0xE0
		public TextureHandle tmpTarget32; //Field offset: 0xE8

		public DynamicExposureData() { }

	}

	private class EASUData
	{
		public ComputeShader easuCS; //Field offset: 0x10
		public int mainKernel; //Field offset: 0x18
		public int viewCount; //Field offset: 0x1C
		public int inputWidth; //Field offset: 0x20
		public int inputHeight; //Field offset: 0x24
		public int outputWidth; //Field offset: 0x28
		public int outputHeight; //Field offset: 0x2C
		public Vector4 hdroutParams; //Field offset: 0x30
		public TextureHandle source; //Field offset: 0x40
		public TextureHandle destination; //Field offset: 0x48

		public EASUData() { }

	}

	private class FinalBlitPassData
	{
		public bool flip; //Field offset: 0x10
		public int srcTexArraySlice; //Field offset: 0x14
		public int dstTexArraySlice; //Field offset: 0x18
		public Rect viewport; //Field offset: 0x1C
		public Material blitMaterial; //Field offset: 0x30
		public Vector4 hdrOutputParmeters; //Field offset: 0x38
		public bool applyAfterPP; //Field offset: 0x48
		public CubemapFace cubemapFace; //Field offset: 0x4C
		public TextureHandle uiTexture; //Field offset: 0x50
		public TextureHandle afterPostProcessTexture; //Field offset: 0x58
		public TextureHandle source; //Field offset: 0x60
		public TextureHandle destination; //Field offset: 0x68
		public ColorGamut colorGamut; //Field offset: 0x70

		public FinalBlitPassData() { }

	}

	private class FinalPassData
	{
		public bool postProcessEnabled; //Field offset: 0x10
		public bool performUpsampling; //Field offset: 0x11
		public Material finalPassMaterial; //Field offset: 0x18
		public HDCamera hdCamera; //Field offset: 0x20
		public BlueNoise blueNoise; //Field offset: 0x28
		public bool flipY; //Field offset: 0x30
		public Random random; //Field offset: 0x38
		public bool useFXAA; //Field offset: 0x40
		public bool enableAlpha; //Field offset: 0x41
		public bool keepAlpha; //Field offset: 0x42
		public bool dynamicResIsOn; //Field offset: 0x43
		public DynamicResUpscaleFilter dynamicResFilter; //Field offset: 0x44
		public GlobalDynamicResolutionSettings drsSettings; //Field offset: 0x48
		public bool filmGrainEnabled; //Field offset: 0x84
		public Texture filmGrainTexture; //Field offset: 0x88
		public float filmGrainIntensity; //Field offset: 0x90
		public float filmGrainResponse; //Field offset: 0x94
		public bool ditheringEnabled; //Field offset: 0x98
		public bool hdrOutputIsActive; //Field offset: 0x99
		public Vector4 hdroutParameters; //Field offset: 0x9C
		public Vector4 hdroutParameters2; //Field offset: 0xAC
		public TextureHandle inputTest; //Field offset: 0xBC
		public TextureHandle source; //Field offset: 0xC4
		public TextureHandle afterPostProcessTexture; //Field offset: 0xCC
		public TextureHandle alphaTexture; //Field offset: 0xD4
		public TextureHandle uiBuffer; //Field offset: 0xDC
		public TextureHandle destination; //Field offset: 0xE4
		public CubemapFace cubemapFace; //Field offset: 0xEC
		public bool postProcessIsFinalPass; //Field offset: 0xF0

		public FinalPassData() { }

	}

	private class ForwardOpaquePassData : ForwardPassData
	{
		public DBufferOutput dbuffer; //Field offset: 0x78
		public LightingBuffers lightingBuffers; //Field offset: 0x88
		public bool enableDecals; //Field offset: 0xC0

		public ForwardOpaquePassData() { }

	}

	private class ForwardPassData
	{
		public RendererListHandle rendererList; //Field offset: 0x10
		public ComputeBufferHandle lightListTile; //Field offset: 0x18
		public ComputeBufferHandle lightListCluster; //Field offset: 0x20
		public ComputeBufferHandle perVoxelOffset; //Field offset: 0x28
		public ComputeBufferHandle perTileLogBaseTweak; //Field offset: 0x30
		public FrameSettings frameSettings; //Field offset: 0x38

		public ForwardPassData() { }

	}

	private class ForwardTransparentPassData : ForwardPassData
	{
		public bool decalsEnabled; //Field offset: 0x78
		public bool renderMotionVecForTransparent; //Field offset: 0x79
		public int colorMaskTransparentVel; //Field offset: 0x7C
		public TextureHandle colorPyramid; //Field offset: 0x80
		public TextureHandle transparentSSRLighting; //Field offset: 0x88
		public TextureHandle volumetricLighting; //Field offset: 0x90
		public TextureHandle depthPyramidTexture; //Field offset: 0x98
		public TextureHandle normalBuffer; //Field offset: 0xA0

		public ForwardTransparentPassData() { }

	}

	private class FullScreenDebugPassData
	{
		public FrameSettings frameSettings; //Field offset: 0x10
		public ComputeBufferHandle debugBuffer; //Field offset: 0x50
		public RendererListHandle rendererList; //Field offset: 0x58
		public ComputeShader clearBufferCS; //Field offset: 0x60
		public int clearBufferCSKernel; //Field offset: 0x68
		public int width; //Field offset: 0x6C
		public int height; //Field offset: 0x70
		public int viewCount; //Field offset: 0x74

		public FullScreenDebugPassData() { }

	}

	private class FXAAData
	{
		public ComputeShader fxaaCS; //Field offset: 0x10
		public int fxaaKernel; //Field offset: 0x18
		public int width; //Field offset: 0x1C
		public int height; //Field offset: 0x20
		public int viewCount; //Field offset: 0x24
		public Vector4 hdroutParameters; //Field offset: 0x28
		public TextureHandle source; //Field offset: 0x38
		public TextureHandle destination; //Field offset: 0x40

		public FXAAData() { }

	}

	private struct GBufferOutput
	{
		public TextureHandle[] mrt; //Field offset: 0x0
		public int gBufferCount; //Field offset: 0x8
		public int lightLayersTextureIndex; //Field offset: 0xC
		public int shadowMaskTextureIndex; //Field offset: 0x10

	}

	private class GBufferPassData
	{
		public FrameSettings frameSettings; //Field offset: 0x10
		public RendererListHandle rendererList; //Field offset: 0x50
		public DBufferOutput dBuffer; //Field offset: 0x58

		public GBufferPassData() { }

	}

	private class GenerateColorPyramidData
	{
		public TextureHandle colorPyramid; //Field offset: 0x10
		public TextureHandle inputColor; //Field offset: 0x18
		public MipGenerator mipGenerator; //Field offset: 0x20
		public HDCamera hdCamera; //Field offset: 0x28

		public GenerateColorPyramidData() { }

	}

	private class GenerateDepthPyramidPassData
	{
		public TextureHandle depthTexture; //Field offset: 0x10
		public PackedMipChainInfo mipInfo; //Field offset: 0x18
		public MipGenerator mipGenerator; //Field offset: 0x50
		public bool mip0AlreadyComputed; //Field offset: 0x58

		public GenerateDepthPyramidPassData() { }

	}

	private class GenerateHDRDebugData
	{
		public ComputeShader generateXYMappingCS; //Field offset: 0x10
		public TextureHandle xyBuffer; //Field offset: 0x18
		public int debugXYGenKernel; //Field offset: 0x20
		public int cameraWidth; //Field offset: 0x24
		public int cameraHeight; //Field offset: 0x28
		public Vector4 debugParameters; //Field offset: 0x2C
		public TextureHandle source; //Field offset: 0x3C

		public GenerateHDRDebugData() { }

	}

	private class GenerateMaxZMaskPassData
	{
		public ComputeShader generateMaxZCS; //Field offset: 0x10
		public int maxZKernel; //Field offset: 0x18
		public int maxZDownsampleKernel; //Field offset: 0x1C
		public int dilateMaxZKernel; //Field offset: 0x20
		public Vector2Int intermediateMaskSize; //Field offset: 0x24
		public Vector2Int finalMaskSize; //Field offset: 0x2C
		public Vector2Int minDepthMipOffset; //Field offset: 0x34
		public float dilationWidth; //Field offset: 0x3C
		public int viewCount; //Field offset: 0x40
		public TextureHandle depthTexture; //Field offset: 0x44
		public TextureHandle maxZ8xBuffer; //Field offset: 0x4C
		public TextureHandle maxZBuffer; //Field offset: 0x54
		public TextureHandle dilatedMaxZBuffer; //Field offset: 0x5C

		public GenerateMaxZMaskPassData() { }

	}

	private class GenerateMipmapsPassData
	{
		public TextureHandle texture; //Field offset: 0x10

		public GenerateMipmapsPassData() { }

	}

	private class HDCullingResults
	{
		public CullingResults cullingResults; //Field offset: 0x10
		public CullingResults uiCullingResults; //Field offset: 0x20
		public Nullable<CullingResults> customPassCullingResults; //Field offset: 0x30
		public HDProbeCullingResults hdProbeCullingResults; //Field offset: 0x48
		public CullResult decalCullResults; //Field offset: 0x50

		public HDCullingResults() { }

		internal void Reset() { }

	}

	private class HeightFogVoxelizationPassData
	{
		public ComputeShader voxelizationCS; //Field offset: 0x10
		public int voxelizationKernel; //Field offset: 0x18
		public Vector4 resolution; //Field offset: 0x1C
		public int viewCount; //Field offset: 0x2C
		public ShaderVariablesVolumetric volumetricCB; //Field offset: 0x30
		public ShaderVariablesLightList lightListCB; //Field offset: 0x140
		public TextureHandle densityBuffer; //Field offset: 0x370
		public ComputeBuffer volumetricAmbientProbeBuffer; //Field offset: 0x378

		public HeightFogVoxelizationPassData() { }

	}

	private class LensFlareData
	{
		public LensFlareParameters parameters; //Field offset: 0x10
		public TextureHandle source; //Field offset: 0x40
		public TextureHandle depthBuffer; //Field offset: 0x48
		public TextureHandle occlusion; //Field offset: 0x50
		public TextureHandle cloudOpacityTexture; //Field offset: 0x58
		public TextureHandle sunOcclusion; //Field offset: 0x60
		public HDCamera hdCamera; //Field offset: 0x68
		public Vector2Int viewport; //Field offset: 0x70
		public bool taaEnabled; //Field offset: 0x78
		public bool hasCloudLayer; //Field offset: 0x79

		public LensFlareData() { }

	}

	private struct LensFlareParameters
	{
		public Material lensFlareShader; //Field offset: 0x0
		public ComputeShader lensFlareMergeOcclusion; //Field offset: 0x8
		public int mergeOcclusionKernel; //Field offset: 0x10
		public LensFlareCommonSRP lensFlares; //Field offset: 0x18
		public float paniniDistance; //Field offset: 0x20
		public float paniniCropToFit; //Field offset: 0x24
		public bool skipCopy; //Field offset: 0x28
		public bool usePanini; //Field offset: 0x29

	}

	private struct LightingBuffers
	{
		public TextureHandle sssBuffer; //Field offset: 0x0
		public TextureHandle diffuseLightingBuffer; //Field offset: 0x8
		public TextureHandle ambientOcclusionBuffer; //Field offset: 0x10
		public TextureHandle ssrLightingBuffer; //Field offset: 0x18
		public TextureHandle ssgiLightingBuffer; //Field offset: 0x20
		public TextureHandle contactShadowsBuffer; //Field offset: 0x28
		public TextureHandle screenspaceShadowBuffer; //Field offset: 0x30

	}

	private struct LightingOutput
	{
		public TextureHandle colorBuffer; //Field offset: 0x0

	}

	public class LightList
	{
		public List<EnvLightData> envLights; //Field offset: 0x10

		public LightList() { }

		public void Allocate() { }

		public void Clear() { }

	}

	private struct LightLoopGlobalParameters
	{
		public HDCamera hdCamera; //Field offset: 0x0
		public TileAndClusterData tileAndClusterData; //Field offset: 0x8

	}

	public class LightLoopLightData
	{
		[CompilerGenerated]
		private ComputeBuffer <directionalLightData>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private ComputeBuffer <lightData>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private ComputeBuffer <envLightData>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private ComputeBuffer <decalData>k__BackingField; //Field offset: 0x28

		public private ComputeBuffer decalData
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private ComputeBuffer directionalLightData
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private ComputeBuffer envLightData
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private ComputeBuffer lightData
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public LightLoopLightData() { }

		public void Cleanup() { }

		[CompilerGenerated]
		public ComputeBuffer get_decalData() { }

		[CompilerGenerated]
		public ComputeBuffer get_directionalLightData() { }

		[CompilerGenerated]
		public ComputeBuffer get_envLightData() { }

		[CompilerGenerated]
		public ComputeBuffer get_lightData() { }

		public void Initialize(int directionalCount, int punctualCount, int areaLightCount, int envLightCount, int decalCount) { }

		[CompilerGenerated]
		private void set_decalData(ComputeBuffer value) { }

		[CompilerGenerated]
		private void set_directionalLightData(ComputeBuffer value) { }

		[CompilerGenerated]
		private void set_envLightData(ComputeBuffer value) { }

		[CompilerGenerated]
		private void set_lightData(ComputeBuffer value) { }

	}

	public class LightLoopTextureCaches
	{
		[CompilerGenerated]
		private LightCookieManager <lightCookieManager>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private ReflectionProbeTextureCache <reflectionProbeTextureCache>k__BackingField; //Field offset: 0x18

		public private LightCookieManager lightCookieManager
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private ReflectionProbeTextureCache reflectionProbeTextureCache
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public LightLoopTextureCaches() { }

		public void Cleanup() { }

		[CompilerGenerated]
		public LightCookieManager get_lightCookieManager() { }

		[CompilerGenerated]
		public ReflectionProbeTextureCache get_reflectionProbeTextureCache() { }

		public void Initialize(HDRenderPipelineAsset hdrpAsset, HDRenderPipelineRuntimeResources defaultResources, IBLFilterBSDF[] iBLFilterBSDFArray) { }

		public void NewFrame() { }

		public void NewRender() { }

		[CompilerGenerated]
		private void set_lightCookieManager(LightCookieManager value) { }

		[CompilerGenerated]
		private void set_reflectionProbeTextureCache(ReflectionProbeTextureCache value) { }

	}

	private class LocalVolumetricFogMaterialVoxelizationPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public Fog fog; //Field offset: 0x18
		public int maxSliceCount; //Field offset: 0x20
		public Vector3Int viewportSize; //Field offset: 0x24
		public List<LocalVolumetricFog> volumetricFogs; //Field offset: 0x30
		public TextureHandle densityBuffer; //Field offset: 0x38
		public Material defaultVolumetricMaterial; //Field offset: 0x40
		public List<LocalVolumetricFogEngineData> visibleVolumeData; //Field offset: 0x48
		public List<OrientedBBox> visibleVolumeBounds; //Field offset: 0x50
		public int computeRenderingParametersKernel; //Field offset: 0x58
		public ComputeShader volumetricMaterialCS; //Field offset: 0x60
		public ComputeBufferHandle indirectArgumentBuffer; //Field offset: 0x68
		public ComputeBuffer visibleVolumeBoundsBuffer; //Field offset: 0x70
		public GraphicsBuffer materialDataBuffer; //Field offset: 0x78
		public GraphicsBuffer triangleFanIndexBuffer; //Field offset: 0x80
		public NativeArray<UInt32> fogVolumeSortKeys; //Field offset: 0x88
		public bool fogOverdrawDebugEnabled; //Field offset: 0x98
		public TextureHandle fogOverdrawOutput; //Field offset: 0x9C

		public LocalVolumetricFogMaterialVoxelizationPassData() { }

	}

	private struct LookDevDataForHDRP
	{
		public HDAdditionalCameraData additionalCameraData; //Field offset: 0x0
		public HDAdditionalLightData additionalLightData; //Field offset: 0x8
		public VisualEnvironment visualEnvironment; //Field offset: 0x10
		public HDRISky sky; //Field offset: 0x18
		public Volume volume; //Field offset: 0x20

	}

	private class MonitorsPassData
	{
		public float sizeRatio; //Field offset: 0x10
		public Material blitMaterial; //Field offset: 0x18
		public TextureHandle colorTexture; //Field offset: 0x20
		public TextureHandle downsampledInput; //Field offset: 0x28
		public Vector2Int downsampledSize; //Field offset: 0x30
		public Vector2Int inputSize; //Field offset: 0x38
		public MonitorsDebugSettings settings; //Field offset: 0x40
		public int runtimeDebugPannelWidth; //Field offset: 0x48
		public ComputeShader waveformCS; //Field offset: 0x50
		public ComputeBufferHandle waveformBuffer; //Field offset: 0x58
		public TextureHandle waveformTexture; //Field offset: 0x60
		public Material waveformMaterial; //Field offset: 0x68
		public int waveformClearKernel; //Field offset: 0x70
		public int waveformGatherKernel; //Field offset: 0x74
		public ComputeShader vectorscopeCS; //Field offset: 0x78
		public ComputeBufferHandle vectorscopeBuffer; //Field offset: 0x80
		public TextureHandle vectorscopeTexture; //Field offset: 0x88
		public Material vectorscopeMaterial; //Field offset: 0x90
		public Vector2Int vectorscopeSize; //Field offset: 0x98
		public int vectorscopeBufferSize; //Field offset: 0xA0
		public int vectorscopeGatherKernel; //Field offset: 0xA4
		public int vectorscopeClearKernel; //Field offset: 0xA8

		public MonitorsPassData() { }

	}

	private class MotionBlurData
	{
		public ComputeShader motionVecPrepCS; //Field offset: 0x10
		public ComputeShader tileGenCS; //Field offset: 0x18
		public ComputeShader tileNeighbourhoodCS; //Field offset: 0x20
		public ComputeShader tileMergeCS; //Field offset: 0x28
		public ComputeShader motionBlurCS; //Field offset: 0x30
		public int motionVecPrepKernel; //Field offset: 0x38
		public int tileGenKernel; //Field offset: 0x3C
		public int tileNeighbourhoodKernel; //Field offset: 0x40
		public int tileMergeKernel; //Field offset: 0x44
		public int motionBlurKernel; //Field offset: 0x48
		public HDCamera camera; //Field offset: 0x50
		public Vector2Int viewportSize; //Field offset: 0x58
		public Vector4 tileTargetSize; //Field offset: 0x60
		public Vector4 motionBlurParams0; //Field offset: 0x70
		public Vector4 motionBlurParams1; //Field offset: 0x80
		public Vector4 motionBlurParams2; //Field offset: 0x90
		public Vector4 motionBlurParams3; //Field offset: 0xA0
		public bool motionblurSupportScattering; //Field offset: 0xB0
		public TextureHandle source; //Field offset: 0xB4
		public TextureHandle destination; //Field offset: 0xBC
		public TextureHandle depthBuffer; //Field offset: 0xC4
		public TextureHandle motionVecTexture; //Field offset: 0xCC
		public TextureHandle preppedMotionVec; //Field offset: 0xD4
		public TextureHandle minMaxTileVel; //Field offset: 0xDC
		public TextureHandle maxTileNeigbourhood; //Field offset: 0xE4
		public TextureHandle tileToScatterMax; //Field offset: 0xEC
		public TextureHandle tileToScatterMin; //Field offset: 0xF4

		public MotionBlurData() { }

	}

	private class PaniniProjectionData
	{
		public ComputeShader paniniProjectionCS; //Field offset: 0x10
		public int paniniProjectionKernel; //Field offset: 0x18
		public Vector4 paniniParams; //Field offset: 0x1C
		public int width; //Field offset: 0x2C
		public int height; //Field offset: 0x30
		public int viewCount; //Field offset: 0x34
		public TextureHandle source; //Field offset: 0x38
		public TextureHandle destination; //Field offset: 0x40

		public PaniniProjectionData() { }

	}

	private struct PostProcessHistoryTextureAllocator
	{
		private string m_Name; //Field offset: 0x0
		private Vector2Int m_Size; //Field offset: 0x8
		private bool m_EnableMips; //Field offset: 0x10
		private bool m_UseDynamicScale; //Field offset: 0x11
		private GraphicsFormat m_Format; //Field offset: 0x14

		public PostProcessHistoryTextureAllocator(string newName, Vector2Int newSize, GraphicsFormat format = 45, bool enableMips = false, bool useDynamicScale = false) { }

		public RTHandle Allocator(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

	}

	private struct PrepassOutput
	{
		public TextureHandle depthBuffer; //Field offset: 0x0
		public TextureHandle depthAsColor; //Field offset: 0x8
		public TextureHandle normalBuffer; //Field offset: 0x10
		public TextureHandle motionVectorsBuffer; //Field offset: 0x18
		public TextureHandle renderingLayersBuffer; //Field offset: 0x20
		public GBufferOutput gbuffer; //Field offset: 0x28
		public DBufferOutput dbuffer; //Field offset: 0x40
		public TextureHandle depthValuesMSAA; //Field offset: 0x50
		public TextureHandle resolvedDepthBuffer; //Field offset: 0x58
		public TextureHandle resolvedNormalBuffer; //Field offset: 0x60
		public TextureHandle resolvedMotionVectorsBuffer; //Field offset: 0x68
		public TextureHandle depthPyramidTexture; //Field offset: 0x70
		public TextureHandle downsampledDepthBuffer; //Field offset: 0x78
		public TextureHandle stencilBuffer; //Field offset: 0x80
		public ComputeBufferHandle coarseStencilBuffer; //Field offset: 0x88

	}

	private class PushCameraGlobalMipBiasData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public float mipBias; //Field offset: 0x18
		public ShaderVariablesGlobal globalCB; //Field offset: 0x1C
		public ShaderVariablesXR xrCB; //Field offset: 0xB8C

		public PushCameraGlobalMipBiasData() { }

	}

	private class PushFullScreenDebugPassData
	{
		public TextureHandle input; //Field offset: 0x10
		public TextureHandle output; //Field offset: 0x18
		public int mipIndex; //Field offset: 0x20
		public bool xrTexture; //Field offset: 0x24
		public bool useCustomScaleBias; //Field offset: 0x25
		public Vector4 customScaleBias; //Field offset: 0x28

		public PushFullScreenDebugPassData() { }

	}

	private class PushGlobalCameraParamPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public ShaderVariablesGlobal globalCB; //Field offset: 0x18
		public ShaderVariablesXR xrCB; //Field offset: 0xB88

		public PushGlobalCameraParamPassData() { }

	}

	private class RayTracingDepthPrepassData
	{
		public FrameSettings frameSettings; //Field offset: 0x10
		public TextureHandle depthBuffer; //Field offset: 0x50
		public RendererListHandle opaqueRenderList; //Field offset: 0x58
		public RendererListHandle transparentRenderList; //Field offset: 0x60

		public RayTracingDepthPrepassData() { }

	}

	private class RayTracingFlagMaskPassData
	{
		public FrameSettings frameSettings; //Field offset: 0x10
		public TextureHandle depthBuffer; //Field offset: 0x50
		public TextureHandle flagMask; //Field offset: 0x58
		public RendererListHandle opaqueRenderList; //Field offset: 0x60
		public RendererListHandle transparentRenderList; //Field offset: 0x68
		public bool clear; //Field offset: 0x70

		public RayTracingFlagMaskPassData() { }

	}

	private class RecursiveRenderingPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float rayLength; //Field offset: 0x1C
		public int maxDepth; //Field offset: 0x20
		public float minSmoothness; //Field offset: 0x24
		public int rayMissFallbackHiearchy; //Field offset: 0x28
		public int lastBounceFallbackHiearchy; //Field offset: 0x2C
		public float ambientProbeDimmer; //Field offset: 0x30
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x38
		public HDRaytracingLightCluster lightCluster; //Field offset: 0x40
		public RayTracingShader recursiveRenderingRT; //Field offset: 0x48
		public Texture skyTexture; //Field offset: 0x50
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x58
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0xB8
		public TextureHandle depthStencilBuffer; //Field offset: 0xD8
		public TextureHandle flagMask; //Field offset: 0xE0
		public TextureHandle debugBuffer; //Field offset: 0xE8
		public TextureHandle rayCountTexture; //Field offset: 0xF0
		public TextureHandle outputBuffer; //Field offset: 0xF8

		public RecursiveRenderingPassData() { }

	}

	private class RenderAccumulationPassData
	{
		public ComputeShader accumulationCS; //Field offset: 0x10
		public int accumulationKernel; //Field offset: 0x18
		public SubFrameManager subFrameManager; //Field offset: 0x20
		public bool needExposure; //Field offset: 0x28
		public HDCamera hdCamera; //Field offset: 0x30
		public Vector4 frameWeights; //Field offset: 0x38
		public TextureHandle input; //Field offset: 0x48
		public TextureHandle output; //Field offset: 0x50
		public TextureHandle history; //Field offset: 0x58
		public bool useInputTexture; //Field offset: 0x60
		public bool useOutputTexture; //Field offset: 0x61
		public LocalKeyword inputKeyword; //Field offset: 0x68
		public LocalKeyword outputKeyword; //Field offset: 0x80

		public RenderAccumulationPassData() { }

	}

	private struct RenderAOParameters
	{
		public Vector2 runningRes; //Field offset: 0x0
		public int viewCount; //Field offset: 0x8
		public bool fullResolution; //Field offset: 0xC
		public bool runAsync; //Field offset: 0xD
		public bool temporalAccumulation; //Field offset: 0xE
		public bool bilateralUpsample; //Field offset: 0xF
		public ShaderVariablesAmbientOcclusion cb; //Field offset: 0x10

	}

	private class RenderAOPassData
	{
		public RenderAOParameters parameters; //Field offset: 0x10
		public ComputeShader gtaoCS; //Field offset: 0xA0
		public int gtaoKernel; //Field offset: 0xA8
		public TextureHandle packedData; //Field offset: 0xAC
		public TextureHandle depthPyramid; //Field offset: 0xB4
		public TextureHandle normalBuffer; //Field offset: 0xBC

		public RenderAOPassData() { }

	}

	private class RenderAtlasDebugOverlayPassData : DebugOverlayPassData
	{
		public Texture atlasTexture; //Field offset: 0x28
		public int mipLevel; //Field offset: 0x30
		public Material debugBlitMaterial; //Field offset: 0x38

		public RenderAtlasDebugOverlayPassData() { }

	}

	private class RenderContactShadowPassData
	{
		public ComputeShader contactShadowsCS; //Field offset: 0x10
		public int kernel; //Field offset: 0x18
		public Vector4 params1; //Field offset: 0x1C
		public Vector4 params2; //Field offset: 0x2C
		public Vector4 params3; //Field offset: 0x3C
		public int numTilesX; //Field offset: 0x4C
		public int numTilesY; //Field offset: 0x50
		public int viewCount; //Field offset: 0x54
		public bool rayTracingEnabled; //Field offset: 0x58
		public RayTracingShader contactShadowsRTS; //Field offset: 0x60
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x68
		public int actualWidth; //Field offset: 0x70
		public int actualHeight; //Field offset: 0x74
		public int depthTextureParameterName; //Field offset: 0x78
		public LightLoopLightData lightLoopLightData; //Field offset: 0x80
		public TextureHandle depthTexture; //Field offset: 0x88
		public TextureHandle contactShadowsTexture; //Field offset: 0x90
		public ComputeBufferHandle lightList; //Field offset: 0x98

		public RenderContactShadowPassData() { }

	}

	private class RenderDBufferPassData
	{
		public RendererListHandle meshDecalsRendererList; //Field offset: 0x10
		public RendererListHandle vfxDecalsRendererList; //Field offset: 0x18
		public TextureHandle depthTexture; //Field offset: 0x20
		public TextureHandle decalBuffer; //Field offset: 0x28

		public RenderDBufferPassData() { }

	}

	private class RenderDecalOverlayPassData : DebugOverlayPassData
	{
		public int mipLevel; //Field offset: 0x28
		public HDCamera hdCamera; //Field offset: 0x30

		public RenderDecalOverlayPassData() { }

	}

	private class RenderDenoisePassData
	{
		public ComputeShader blitAndExposeCS; //Field offset: 0x10
		public int blitAndExposeKernel; //Field offset: 0x18
		public TextureHandle color; //Field offset: 0x1C
		public TextureHandle normalAOV; //Field offset: 0x24
		public TextureHandle albedoAOV; //Field offset: 0x2C
		public TextureHandle motionVectorAOV; //Field offset: 0x34
		public TextureHandle outputTexture; //Field offset: 0x3C
		public TextureHandle denoiseHistory; //Field offset: 0x44
		public SubFrameManager subFrameManager; //Field offset: 0x50
		public int camID; //Field offset: 0x58
		public bool useAOV; //Field offset: 0x5C
		public bool temporal; //Field offset: 0x5D
		public bool async; //Field offset: 0x5E
		public int width; //Field offset: 0x60
		public int height; //Field offset: 0x64
		public int slices; //Field offset: 0x68

		public RenderDenoisePassData() { }

	}

	private class RenderDistortionPassData
	{
		public Material applyDistortionMaterial; //Field offset: 0x10
		public TextureHandle sourceColorBuffer; //Field offset: 0x18
		public TextureHandle distortionBuffer; //Field offset: 0x20
		public TextureHandle colorBuffer; //Field offset: 0x28
		public TextureHandle depthStencilBuffer; //Field offset: 0x30
		public Vector4 size; //Field offset: 0x38
		public bool roughDistortion; //Field offset: 0x48

		public RenderDistortionPassData() { }

	}

	private class RenderLowResTransparentPassData
	{
		public float lowResScale; //Field offset: 0x10
		public ShaderVariablesGlobal globalCB; //Field offset: 0x14
		public FrameSettings frameSettings; //Field offset: 0xB88
		public RendererListHandle rendererList; //Field offset: 0xBC8
		public Rect viewport; //Field offset: 0xBD0

		public RenderLowResTransparentPassData() { }

	}

	private class RenderOcclusionMeshesPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public TextureHandle colorBuffer; //Field offset: 0x18
		public TextureHandle depthBuffer; //Field offset: 0x20
		public Color clearColor; //Field offset: 0x28

		public RenderOcclusionMeshesPassData() { }

	}

	private class RenderOffscreenUIData
	{
		public Camera camera; //Field offset: 0x10
		public FrameSettings frameSettings; //Field offset: 0x18
		public Rect viewport; //Field offset: 0x58

		public RenderOffscreenUIData() { }

	}

	private class RenderPathTracingData
	{
		public RayTracingShader shader; //Field offset: 0x10
		public CameraData cameraData; //Field offset: 0x18
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x40
		public ShaderVariablesRaytracing shaderVariablesRaytracingCB; //Field offset: 0x60
		public Color backgroundColor; //Field offset: 0xC0
		public Matrix4x4 pixelCoordToViewDirWS; //Field offset: 0xD0
		public Vector4 dofParameters; //Field offset: 0x110
		public Vector4 tilingParameters; //Field offset: 0x120
		public int width; //Field offset: 0x130
		public int height; //Field offset: 0x134
		public int skySize; //Field offset: 0x138
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x140
		public HDRaytracingLightCluster lightCluster; //Field offset: 0x148
		public Texture skyReflection; //Field offset: 0x150
		public TextureHandle skyBG; //Field offset: 0x158
		public TextureHandle skyCDF; //Field offset: 0x160
		public TextureHandle skyMarginal; //Field offset: 0x168
		public TextureHandle output; //Field offset: 0x170
		public bool enableAOVs; //Field offset: 0x178
		public TextureHandle albedoAOV; //Field offset: 0x17C
		public TextureHandle normalAOV; //Field offset: 0x184
		public TextureHandle motionVectorAOV; //Field offset: 0x18C

		public RenderPathTracingData() { }

	}

	private struct RenderRequest
	{
		internal struct Target
		{
			public RenderTargetIdentifier id; //Field offset: 0x0
			public CubemapFace face; //Field offset: 0x28
			public RTHandle targetDepth; //Field offset: 0x30

		}

		public HDCamera hdCamera; //Field offset: 0x0
		public bool clearCameraSettings; //Field offset: 0x8
		public Target target; //Field offset: 0x10
		public HDCullingResults cullingResults; //Field offset: 0x48
		public int index; //Field offset: 0x50
		public List<Int32> dependsOnRenderRequestIndices; //Field offset: 0x58
		public CameraSettings cameraSettings; //Field offset: 0x60
		public List<ValueTuple`2<RenderData, HDProbe>> viewDependentProbesData; //Field offset: 0x168
		public bool cullingResultIsShared; //Field offset: 0x170

	}

	private class RenderScreenSpaceOverlayData
	{
		public Camera camera; //Field offset: 0x10

		public RenderScreenSpaceOverlayData() { }

	}

	private class RenderShadowsDebugOverlayPassData : DebugOverlayPassData
	{
		public LightingDebugSettings lightingDebugSettings; //Field offset: 0x28
		public ShadowResult shadowTextures; //Field offset: 0x30
		public HDShadowManager shadowManager; //Field offset: 0x58
		public int debugSelectedLightShadowIndex; //Field offset: 0x60
		public int debugSelectedLightShadowCount; //Field offset: 0x64
		public Material debugShadowMapMaterial; //Field offset: 0x68

		public RenderShadowsDebugOverlayPassData() { }

	}

	private class RenderSkySamplingPassData
	{
		public ComputeShader shader; //Field offset: 0x10
		public int k0; //Field offset: 0x18
		public int k1; //Field offset: 0x1C
		public int size; //Field offset: 0x20
		public TextureHandle outputCDF; //Field offset: 0x24
		public TextureHandle outputMarginal; //Field offset: 0x2C

		public RenderSkySamplingPassData() { }

	}

	private class RenderSSRPassData
	{
		public ComputeShader ssrCS; //Field offset: 0x10
		public int tracingKernel; //Field offset: 0x18
		public int reprojectionKernel; //Field offset: 0x1C
		public int accumulateNoWorldSpeedRejectionBothKernel; //Field offset: 0x20
		public int accumulateNoWorldSpeedRejectionSurfaceKernel; //Field offset: 0x24
		public int accumulateNoWorldSpeedRejectionHitKernel; //Field offset: 0x28
		public int accumulateHardThresholdSpeedRejectionBothKernel; //Field offset: 0x2C
		public int accumulateHardThresholdSpeedRejectionSurfaceKernel; //Field offset: 0x30
		public int accumulateHardThresholdSpeedRejectionHitKernel; //Field offset: 0x34
		public int accumulateSmoothSpeedRejectionBothKernel; //Field offset: 0x38
		public int accumulateSmoothSpeedRejectionSurfaceKernel; //Field offset: 0x3C
		public int accumulateSmoothSpeedRejectionHitKernel; //Field offset: 0x40
		public int accumulateNoWorldSpeedRejectionBothDebugKernel; //Field offset: 0x44
		public int accumulateNoWorldSpeedRejectionSurfaceDebugKernel; //Field offset: 0x48
		public int accumulateNoWorldSpeedRejectionHitDebugKernel; //Field offset: 0x4C
		public int accumulateHardThresholdSpeedRejectionBothDebugKernel; //Field offset: 0x50
		public int accumulateHardThresholdSpeedRejectionSurfaceDebugKernel; //Field offset: 0x54
		public int accumulateHardThresholdSpeedRejectionHitDebugKernel; //Field offset: 0x58
		public int accumulateSmoothSpeedRejectionBothDebugKernel; //Field offset: 0x5C
		public int accumulateSmoothSpeedRejectionSurfaceDebugKernel; //Field offset: 0x60
		public int accumulateSmoothSpeedRejectionHitDebugKernel; //Field offset: 0x64
		public bool transparentSSR; //Field offset: 0x68
		public bool usePBRAlgo; //Field offset: 0x69
		public bool previousAccumNeedClear; //Field offset: 0x6A
		public bool validColorPyramid; //Field offset: 0x6B
		public int width; //Field offset: 0x6C
		public int height; //Field offset: 0x70
		public int viewCount; //Field offset: 0x74
		public ComputeBuffer offsetBufferData; //Field offset: 0x78
		public ShaderVariablesScreenSpaceReflection cb; //Field offset: 0x80
		public TextureHandle depthBuffer; //Field offset: 0xC0
		public TextureHandle depthPyramid; //Field offset: 0xC8
		public TextureHandle normalBuffer; //Field offset: 0xD0
		public TextureHandle motionVectorsBuffer; //Field offset: 0xD8
		public TextureHandle colorPyramid; //Field offset: 0xE0
		public TextureHandle stencilBuffer; //Field offset: 0xE8
		public TextureHandle hitPointsTexture; //Field offset: 0xF0
		public TextureHandle ssrAccum; //Field offset: 0xF8
		public TextureHandle ssrAccumPrev; //Field offset: 0x100
		public TextureHandle clearCoatMask; //Field offset: 0x108
		public ComputeBufferHandle coarseStencilBuffer; //Field offset: 0x110
		public BlueNoise blueNoise; //Field offset: 0x118
		public HDCamera hdCamera; //Field offset: 0x120
		public ComputeShader clearBuffer2DCS; //Field offset: 0x128
		public int clearBuffer2DKernel; //Field offset: 0x130
		public bool useAsync; //Field offset: 0x134
		public float frameIndex; //Field offset: 0x138
		public float roughnessBiasFactor; //Field offset: 0x13C
		public float speedRejection; //Field offset: 0x140
		public float speedRejectionFactor; //Field offset: 0x144
		public bool debugDisplaySpeed; //Field offset: 0x148
		public bool enableWorldSmoothRejection; //Field offset: 0x149
		public bool smoothSpeedRejection; //Field offset: 0x14A
		public bool motionVectorFromSurface; //Field offset: 0x14B
		public bool motionVectorFromHit; //Field offset: 0x14C

		public RenderSSRPassData() { }

	}

	private class RenderTileClusterDebugOverlayPassData : DebugOverlayPassData
	{
		public HDCamera hdCamera; //Field offset: 0x28
		public TextureHandle depthPyramidTexture; //Field offset: 0x30
		public ComputeBufferHandle tileList; //Field offset: 0x38
		public ComputeBufferHandle lightList; //Field offset: 0x40
		public ComputeBufferHandle perVoxelLightList; //Field offset: 0x48
		public ComputeBufferHandle dispatchIndirect; //Field offset: 0x50
		public Material debugViewTilesMaterial; //Field offset: 0x58
		public LightingDebugSettings lightingDebugSettings; //Field offset: 0x60
		public Vector4 lightingViewportSize; //Field offset: 0x68

		public RenderTileClusterDebugOverlayPassData() { }

	}

	private class ResetCameraSizeForAfterPostProcessPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public ShaderVariablesGlobal shaderVariablesGlobal; //Field offset: 0x18

		public ResetCameraSizeForAfterPostProcessPassData() { }

	}

	private enum ResolutionGroup
	{
		BeforeDynamicResUpscale = 0,
		AfterDynamicResUpscale = 1,
	}

	private class ResolveColorData
	{
		public TextureHandle input; //Field offset: 0x10
		public TextureHandle output; //Field offset: 0x18
		public Material resolveMaterial; //Field offset: 0x20
		public int passIndex; //Field offset: 0x28

		public ResolveColorData() { }

	}

	private class ResolveColorPickerDebugPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public DebugDisplaySettings debugDisplaySettings; //Field offset: 0x18
		public Material colorPickerMaterial; //Field offset: 0x20
		public TextureHandle output; //Field offset: 0x28
		public TextureHandle input; //Field offset: 0x30

		public ResolveColorPickerDebugPassData() { }

	}

	private class ResolveFullScreenDebugPassData
	{
		public DebugDisplaySettings debugDisplaySettings; //Field offset: 0x10
		public Material debugFullScreenMaterial; //Field offset: 0x18
		public HDCamera hdCamera; //Field offset: 0x20
		public int depthPyramidMip; //Field offset: 0x28
		public ComputeBuffer depthPyramidOffsets; //Field offset: 0x30
		public TextureHandle output; //Field offset: 0x38
		public TextureHandle input; //Field offset: 0x40
		public TextureHandle depthPyramid; //Field offset: 0x48
		public ComputeBufferHandle fullscreenBuffer; //Field offset: 0x50

		public ResolveFullScreenDebugPassData() { }

	}

	private class ResolveMotionVectorData
	{
		public TextureHandle input; //Field offset: 0x10
		public TextureHandle output; //Field offset: 0x18
		public Material resolveMaterial; //Field offset: 0x20
		public int passIndex; //Field offset: 0x28

		public ResolveMotionVectorData() { }

	}

	private class ResolvePrepassData
	{
		public TextureHandle depthAsColorBufferMSAA; //Field offset: 0x10
		public TextureHandle normalBufferMSAA; //Field offset: 0x18
		public TextureHandle motionVectorBufferMSAA; //Field offset: 0x20
		public Material depthResolveMaterial; //Field offset: 0x28
		public int depthResolvePassIndex; //Field offset: 0x30
		public bool needMotionVectors; //Field offset: 0x34

		public ResolvePrepassData() { }

	}

	private class ResolveStencilPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10
		public ComputeShader resolveStencilCS; //Field offset: 0x18
		public int resolveKernel; //Field offset: 0x20
		public bool resolveIsNecessary; //Field offset: 0x24
		public bool resolveOnly; //Field offset: 0x25
		public TextureHandle inputDepth; //Field offset: 0x28
		public TextureHandle resolvedStencil; //Field offset: 0x30
		public ComputeBufferHandle coarseStencilBuffer; //Field offset: 0x38

		public ResolveStencilPassData() { }

	}

	private class RestoreNonJitteredPassData
	{
		public ShaderVariablesGlobal globalCB; //Field offset: 0x10
		public HDCamera hdCamera; //Field offset: 0xB80

		public RestoreNonJitteredPassData() { }

	}

	private class RTASDebugPassData
	{
		public int actualWidth; //Field offset: 0x10
		public int actualHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public int debugMode; //Field offset: 0x1C
		public uint layerMask; //Field offset: 0x20
		public Matrix4x4 pixelCoordToViewDirWS; //Field offset: 0x24
		public RayTracingShader debugRTASRT; //Field offset: 0x68
		public RayTracingAccelerationStructure rayTracingAccelerationStructure; //Field offset: 0x70
		public TextureHandle outputTexture; //Field offset: 0x78

		public RTASDebugPassData() { }

	}

	private class RTSDirectionalTracePassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool softShadow; //Field offset: 0x1C
		public int numShadowSamples; //Field offset: 0x20
		public bool colorShadow; //Field offset: 0x24
		public float maxShadowLength; //Field offset: 0x28
		public int clearShadowKernel; //Field offset: 0x2C
		public int directionalShadowSample; //Field offset: 0x30
		public RayTracingShader screenSpaceShadowRT; //Field offset: 0x38
		public ComputeShader screenSpaceShadowCS; //Field offset: 0x40
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x48
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x50
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0xB0
		public TextureHandle depthStencilBuffer; //Field offset: 0xD0
		public TextureHandle normalBuffer; //Field offset: 0xD8
		public TextureHandle directionBuffer; //Field offset: 0xE0
		public TextureHandle rayCountTexture; //Field offset: 0xE8
		public TextureHandle velocityBuffer; //Field offset: 0xF0
		public TextureHandle distanceBuffer; //Field offset: 0xF8
		public TextureHandle outputShadowBuffer; //Field offset: 0x100

		public RTSDirectionalTracePassData() { }

	}

	private class RTShadowAreaPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public int numSamples; //Field offset: 0x1C
		public int lightIndex; //Field offset: 0x20
		public Matrix4x4 worldToLocalMatrix; //Field offset: 0x24
		public float historyValidity; //Field offset: 0x64
		public bool filterTracedShadow; //Field offset: 0x68
		public int areaShadowSlot; //Field offset: 0x6C
		public int filterSize; //Field offset: 0x70
		public int areaRaytracingShadowPrepassKernel; //Field offset: 0x74
		public int areaRaytracingShadowNewSampleKernel; //Field offset: 0x78
		public int areaShadowApplyTAAKernel; //Field offset: 0x7C
		public int areaUpdateAnalyticHistoryKernel; //Field offset: 0x80
		public int areaUpdateShadowHistoryKernel; //Field offset: 0x84
		public int areaEstimateNoiseKernel; //Field offset: 0x88
		public int areaFirstDenoiseKernel; //Field offset: 0x8C
		public int areaSecondDenoiseKernel; //Field offset: 0x90
		public int areaShadowNoDenoiseKernel; //Field offset: 0x94
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x98
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0xA0
		public ComputeShader screenSpaceShadowsCS; //Field offset: 0x100
		public ComputeShader screenSpaceShadowsFilterCS; //Field offset: 0x108
		public RayTracingShader screenSpaceShadowsRT; //Field offset: 0x110
		public Texture2D scramblingTex; //Field offset: 0x118
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x120
		public TextureHandle depthStencilBuffer; //Field offset: 0x140
		public TextureHandle normalBuffer; //Field offset: 0x148
		public TextureHandle motionVectorsBuffer; //Field offset: 0x150
		public TextureHandle gbuffer0; //Field offset: 0x158
		public TextureHandle gbuffer1; //Field offset: 0x160
		public TextureHandle gbuffer2; //Field offset: 0x168
		public TextureHandle gbuffer3; //Field offset: 0x170
		public TextureHandle shadowHistoryArray; //Field offset: 0x178
		public TextureHandle analyticHistoryArray; //Field offset: 0x180
		public TextureHandle directionBuffer; //Field offset: 0x188
		public TextureHandle rayLengthBuffer; //Field offset: 0x190
		public TextureHandle intermediateBufferRGBA1; //Field offset: 0x198
		public TextureHandle intermediateBufferRG0; //Field offset: 0x1A0
		public TextureHandle rayCountTexture; //Field offset: 0x1A8
		public TextureHandle outputShadowTexture; //Field offset: 0x1B0

		public RTShadowAreaPassData() { }

	}

	private class RTSPunctualTracePassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool distanceBasedFiltering; //Field offset: 0x1C
		public int numShadowSamples; //Field offset: 0x20
		public bool semiTransparentShadow; //Field offset: 0x24
		public GPULightType lightType; //Field offset: 0x28
		public PunctualShadowProperties properties; //Field offset: 0x2C
		public int clearShadowKernel; //Field offset: 0x50
		public int shadowKernel; //Field offset: 0x54
		public RayTracingShader screenSpaceShadowRT; //Field offset: 0x58
		public ComputeShader screenSpaceShadowCS; //Field offset: 0x60
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x68
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x70
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0xD0
		public TextureHandle depthStencilBuffer; //Field offset: 0xF0
		public TextureHandle normalBuffer; //Field offset: 0xF8
		public TextureHandle directionBuffer; //Field offset: 0x100
		public TextureHandle rayLengthBuffer; //Field offset: 0x108
		public TextureHandle rayCountTexture; //Field offset: 0x110
		public TextureHandle velocityBuffer; //Field offset: 0x118
		public TextureHandle distanceBuffer; //Field offset: 0x120
		public TextureHandle outputShadowBuffer; //Field offset: 0x128

		public RTSPunctualTracePassData() { }

	}

	public struct ScreenSpaceShadowData
	{
		public HDAdditionalLightData additionalLightData; //Field offset: 0x0
		public int lightDataIndex; //Field offset: 0x8
		public bool valid; //Field offset: 0xC

	}

	private class ScreenSpaceShadowDebugPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public int targetShadow; //Field offset: 0x1C
		public int debugKernel; //Field offset: 0x20
		public ComputeShader shadowFilter; //Field offset: 0x28
		public TextureHandle screenSpaceShadowArray; //Field offset: 0x30
		public TextureHandle outputBuffer; //Field offset: 0x38

		public ScreenSpaceShadowDebugPassData() { }

	}

	private enum ScreenSpaceShadowType
	{
		GrayScale = 0,
		Area = 1,
		Color = 2,
	}

	private class SendColorGraphicsBufferPassData
	{
		public HDCamera hdCamera; //Field offset: 0x10

		public SendColorGraphicsBufferPassData() { }

	}

	private class SendGeometryBuffersPassData
	{
		public SendGeometryGraphcisBuffersParameters parameters; //Field offset: 0x10
		public TextureHandle normalBuffer; //Field offset: 0x58
		public TextureHandle depthBuffer; //Field offset: 0x60

		public SendGeometryBuffersPassData() { }

	}

	private struct SendGeometryGraphcisBuffersParameters
	{
		public HDCamera hdCamera; //Field offset: 0x0
		public bool needNormalBuffer; //Field offset: 0x8
		public bool needDepthBuffer; //Field offset: 0x9
		public VFXCameraBufferTypes neededVFXBuffers; //Field offset: 0xC
		public PackedMipChainInfo packedMipChainInfo; //Field offset: 0x10

		public bool NeedSendBuffers() { }

	}

	private class SetFinalTargetPassData
	{
		public bool copyDepth; //Field offset: 0x10
		public Material copyDepthMaterial; //Field offset: 0x18
		public TextureHandle finalTarget; //Field offset: 0x20
		public CubemapFace finalTargetFace; //Field offset: 0x28
		public Rect finalViewport; //Field offset: 0x2C
		public TextureHandle depthBuffer; //Field offset: 0x3C
		public bool flipY; //Field offset: 0x44

		public SetFinalTargetPassData() { }

	}

	private class SetGlobalBufferPassData
	{
		public int shaderID; //Field offset: 0x10
		public ComputeBuffer buffer; //Field offset: 0x18

		public SetGlobalBufferPassData() { }

	}

	private class SetGlobalColorPassData
	{
		public TextureHandle colorBuffer; //Field offset: 0x10

		public SetGlobalColorPassData() { }

	}

	private class SetGlobalTexturePassData
	{
		public int shaderID; //Field offset: 0x10
		public Texture texture; //Field offset: 0x18

		public SetGlobalTexturePassData() { }

	}

	private class SetupDBufferPassData
	{
		public TextureHandle depthTexture; //Field offset: 0x10
		public TextureHandle decalBuffer; //Field offset: 0x18

		public SetupDBufferPassData() { }

	}

	private class SkyReflectionOverlayPassData : DebugOverlayPassData
	{
		public LightingDebugSettings lightingDebugSettings; //Field offset: 0x28
		public Material debugLatlongMaterial; //Field offset: 0x30
		public Texture skyReflectionTexture; //Field offset: 0x38

		public SkyReflectionOverlayPassData() { }

	}

	private class SMAAData
	{
		public Material smaaMaterial; //Field offset: 0x10
		public Texture smaaAreaTex; //Field offset: 0x18
		public Texture smaaSearchTex; //Field offset: 0x20
		public Vector4 smaaRTMetrics; //Field offset: 0x28
		public TextureHandle source; //Field offset: 0x38
		public TextureHandle destination; //Field offset: 0x40
		public TextureHandle depthBuffer; //Field offset: 0x48
		public TextureHandle smaaEdgeTex; //Field offset: 0x50
		public TextureHandle smaaBlendTex; //Field offset: 0x58

		public SMAAData() { }

	}

	private enum SMAAStage
	{
		EdgeDetection = 0,
		BlendWeights = 1,
		NeighborhoodBlending = 2,
	}

	private class SpatialDenoiseAOPassData
	{
		public RenderAOParameters parameters; //Field offset: 0x10
		public ComputeShader spatialDenoiseAOCS; //Field offset: 0xA0
		public int denoiseKernelSpatial; //Field offset: 0xA8
		public TextureHandle packedData; //Field offset: 0xAC
		public TextureHandle denoiseOutput; //Field offset: 0xB4

		public SpatialDenoiseAOPassData() { }

	}

	private class SSSDirectionalTracePassData
	{
		public int depthSlice; //Field offset: 0x10
		public TextureHandle normalBuffer; //Field offset: 0x14
		public TextureHandle screenSpaceShadowArray; //Field offset: 0x1C

		public SSSDirectionalTracePassData() { }

	}

	private class StopNaNPassData
	{
		public ComputeShader nanKillerCS; //Field offset: 0x10
		public int nanKillerKernel; //Field offset: 0x18
		public int width; //Field offset: 0x1C
		public int height; //Field offset: 0x20
		public int viewCount; //Field offset: 0x24
		public TextureHandle source; //Field offset: 0x28
		public TextureHandle destination; //Field offset: 0x30

		public StopNaNPassData() { }

	}

	private class SubsurfaceScaterringPassData
	{
		public ComputeShader subsurfaceScatteringCS; //Field offset: 0x10
		public int subsurfaceScatteringCSKernel; //Field offset: 0x18
		public int sampleBudget; //Field offset: 0x1C
		public bool needTemporaryBuffer; //Field offset: 0x20
		public Material copyStencilForSplitLighting; //Field offset: 0x28
		public Material combineLighting; //Field offset: 0x30
		public int numTilesX; //Field offset: 0x38
		public int numTilesY; //Field offset: 0x3C
		public int numTilesZ; //Field offset: 0x40
		public TextureHandle colorBuffer; //Field offset: 0x44
		public TextureHandle diffuseBuffer; //Field offset: 0x4C
		public TextureHandle depthStencilBuffer; //Field offset: 0x54
		public TextureHandle depthTexture; //Field offset: 0x5C
		public TextureHandle cameraFilteringBuffer; //Field offset: 0x64
		public TextureHandle sssBuffer; //Field offset: 0x6C
		public ComputeBufferHandle coarseStencilBuffer; //Field offset: 0x74

		public SubsurfaceScaterringPassData() { }

	}

	private class TemporalAntiAliasingData
	{
		public Material temporalAAMaterial; //Field offset: 0x10
		public bool resetPostProcessingHistory; //Field offset: 0x18
		public Vector4 previousScreenSize; //Field offset: 0x1C
		public Vector4 taaParameters; //Field offset: 0x2C
		public Vector4 taaParameters1; //Field offset: 0x3C
		public Vector4[] taaFilterWeights; //Field offset: 0x50
		public Vector4[] neighbourOffsets; //Field offset: 0x58
		public bool motionVectorRejection; //Field offset: 0x60
		public Vector4 taauParams; //Field offset: 0x64
		public Rect finalViewport; //Field offset: 0x74
		public Rect prevFinalViewport; //Field offset: 0x84
		public Vector4 taaScales; //Field offset: 0x94
		public bool runsTAAU; //Field offset: 0xA4
		public bool runsAfterUpscale; //Field offset: 0xA5
		public bool msaaIsEnabled; //Field offset: 0xA6
		public TextureHandle source; //Field offset: 0xA8
		public TextureHandle destination; //Field offset: 0xB0
		public TextureHandle motionVecTexture; //Field offset: 0xB8
		public TextureHandle depthBuffer; //Field offset: 0xC0
		public TextureHandle stencilBuffer; //Field offset: 0xC8
		public TextureHandle depthMipChain; //Field offset: 0xD0
		public TextureHandle prevHistory; //Field offset: 0xD8
		public TextureHandle nextHistory; //Field offset: 0xE0
		public TextureHandle prevMVLen; //Field offset: 0xE8
		public TextureHandle nextMVLen; //Field offset: 0xF0

		public TemporalAntiAliasingData() { }

	}

	private class TemporalDenoiseAOPassData
	{
		public RenderAOParameters parameters; //Field offset: 0x10
		public ComputeShader temporalDenoiseAOCS; //Field offset: 0xA0
		public int denoiseKernelTemporal; //Field offset: 0xA8
		public ComputeShader copyHistoryAOCS; //Field offset: 0xB0
		public int denoiseKernelCopyHistory; //Field offset: 0xB8
		public bool historyReady; //Field offset: 0xBC
		public TextureHandle packedDataBlurred; //Field offset: 0xC0
		public TextureHandle currentHistory; //Field offset: 0xC8
		public TextureHandle outputHistory; //Field offset: 0xD0
		public TextureHandle denoiseOutput; //Field offset: 0xD8
		public TextureHandle motionVectors; //Field offset: 0xE0

		public TemporalDenoiseAOPassData() { }

	}

	private class TileAndClusterData
	{
		[CompilerGenerated]
		private ComputeBuffer <lightVolumeDataBuffer>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private ComputeBuffer <convexBoundsBuffer>k__BackingField; //Field offset: 0x18
		public bool listsAreClear; //Field offset: 0x20
		[CompilerGenerated]
		private bool <clusterNeedsDepth>k__BackingField; //Field offset: 0x21
		[CompilerGenerated]
		private bool <hasTileBuffers>k__BackingField; //Field offset: 0x22
		[CompilerGenerated]
		private int <maxLightCount>k__BackingField; //Field offset: 0x24

		public private bool clusterNeedsDepth
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private ComputeBuffer convexBoundsBuffer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private bool hasTileBuffers
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private ComputeBuffer lightVolumeDataBuffer
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 82
		}

		public private int maxLightCount
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public TileAndClusterData() { }

		public void AllocateResolutionDependentBuffers(HDCamera hdCamera, int width, int height, int viewCount, int maxLightOnScreen) { }

		public void Cleanup() { }

		[CompilerGenerated]
		public bool get_clusterNeedsDepth() { }

		[CompilerGenerated]
		public ComputeBuffer get_convexBoundsBuffer() { }

		[CompilerGenerated]
		public bool get_hasTileBuffers() { }

		[CompilerGenerated]
		public ComputeBuffer get_lightVolumeDataBuffer() { }

		[CompilerGenerated]
		public int get_maxLightCount() { }

		public void Initialize(bool allocateTileBuffers, bool clusterNeedsDepth, int maxLightCount) { }

		public void ReleaseResolutionDependentBuffers() { }

		[CompilerGenerated]
		private void set_clusterNeedsDepth(bool value) { }

		[CompilerGenerated]
		private void set_convexBoundsBuffer(ComputeBuffer value) { }

		[CompilerGenerated]
		private void set_hasTileBuffers(bool value) { }

		[CompilerGenerated]
		private void set_lightVolumeDataBuffer(ComputeBuffer value) { }

		[CompilerGenerated]
		private void set_maxLightCount(int value) { }

	}

	private struct TraceAmbientOcclusionResult
	{
		public TextureHandle signalBuffer; //Field offset: 0x0
		public TextureHandle velocityBuffer; //Field offset: 0x8

	}

	private class TraceQualityRTGIPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float rayLength; //Field offset: 0x1C
		public int sampleCount; //Field offset: 0x20
		public float clampValue; //Field offset: 0x24
		public int bounceCount; //Field offset: 0x28
		public int lodBias; //Field offset: 0x2C
		public int rayMiss; //Field offset: 0x30
		public int lastBounceFallbackHierarchy; //Field offset: 0x34
		public float ambientProbeDimmer; //Field offset: 0x38
		public RayTracingShader indirectDiffuseRT; //Field offset: 0x40
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x48
		public HDRaytracingLightCluster lightCluster; //Field offset: 0x50
		public Texture skyTexture; //Field offset: 0x58
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x60
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0xC0
		public TextureHandle depthStencilBuffer; //Field offset: 0xE0
		public TextureHandle normalBuffer; //Field offset: 0xE8
		public TextureHandle rayCountTexture; //Field offset: 0xF0
		public TextureHandle outputBuffer; //Field offset: 0xF8

		public TraceQualityRTGIPassData() { }

	}

	private class TraceQualityRTRPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float clampValue; //Field offset: 0x1C
		public int reflectSky; //Field offset: 0x20
		public float rayLength; //Field offset: 0x24
		public int sampleCount; //Field offset: 0x28
		public int bounceCount; //Field offset: 0x2C
		public bool transparent; //Field offset: 0x30
		public float minSmoothness; //Field offset: 0x34
		public float smoothnessFadeStart; //Field offset: 0x38
		public float lodBias; //Field offset: 0x3C
		public int rayMissfallbackHierarchy; //Field offset: 0x40
		public int lastBouncefallbackHierarchy; //Field offset: 0x44
		public float ambientProbeDimmer; //Field offset: 0x48
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x50
		public HDRaytracingLightCluster lightCluster; //Field offset: 0x58
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x60
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x80
		public Texture skyTexture; //Field offset: 0xE0
		public RayTracingShader reflectionShader; //Field offset: 0xE8
		public TextureHandle depthBuffer; //Field offset: 0xF0
		public TextureHandle stencilBuffer; //Field offset: 0xF8
		public TextureHandle normalBuffer; //Field offset: 0x100
		public TextureHandle clearCoatMaskTexture; //Field offset: 0x108
		public TextureHandle rayCountTexture; //Field offset: 0x110
		public TextureHandle outputTexture; //Field offset: 0x118

		public TraceQualityRTRPassData() { }

	}

	private class TraceRTAOPassData
	{
		public int actualWidth; //Field offset: 0x10
		public int actualHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public float rayLength; //Field offset: 0x1C
		public int sampleCount; //Field offset: 0x20
		public bool denoise; //Field offset: 0x24
		public bool occluderMotionRejection; //Field offset: 0x25
		public bool receiverMotionRejection; //Field offset: 0x26
		public RayTracingShader aoShaderRT; //Field offset: 0x28
		public ShaderVariablesRaytracing raytracingCB; //Field offset: 0x30
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x90
		public RayTracingAccelerationStructure rayTracingAccelerationStructure; //Field offset: 0xB0
		public TextureHandle depthBuffer; //Field offset: 0xB8
		public TextureHandle normalBuffer; //Field offset: 0xC0
		public TextureHandle rayCountTexture; //Field offset: 0xC8
		public TextureHandle outputTexture; //Field offset: 0xD0
		public TextureHandle velocityBuffer; //Field offset: 0xD8

		public TraceRTAOPassData() { }

	}

	private class TraceRTSSSPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public int sampleCount; //Field offset: 0x1C
		public int clearTextureKernel; //Field offset: 0x20
		public int rtDeferredLightingKernel; //Field offset: 0x24
		public RayTracingShader rayTracingSubSurfaceRT; //Field offset: 0x28
		public ComputeShader rayTracingSubSurfaceCS; //Field offset: 0x30
		public ComputeShader deferredRayTracingCS; //Field offset: 0x38
		public RayTracingAccelerationStructure accelerationStructure; //Field offset: 0x40
		public HDRaytracingLightCluster lightCluster; //Field offset: 0x48
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x50
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0xB0
		public TextureHandle depthStencilBuffer; //Field offset: 0xD0
		public TextureHandle normalBuffer; //Field offset: 0xD8
		public TextureHandle sssColor; //Field offset: 0xE0
		public TextureHandle intermediateBuffer0; //Field offset: 0xE8
		public TextureHandle intermediateBuffer1; //Field offset: 0xF0
		public TextureHandle intermediateBuffer2; //Field offset: 0xF8
		public TextureHandle intermediateBuffer3; //Field offset: 0x100
		public TextureHandle directionBuffer; //Field offset: 0x108
		public TextureHandle outputBuffer; //Field offset: 0x110

		public TraceRTSSSPassData() { }

	}

	private class TraceSSGIPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public Vector4 halfScreenSize; //Field offset: 0x1C
		public float nearClipPlane; //Field offset: 0x2C
		public float farClipPlane; //Field offset: 0x30
		public bool fullResolutionSS; //Field offset: 0x34
		public float thickness; //Field offset: 0x38
		public int raySteps; //Field offset: 0x3C
		public int frameIndex; //Field offset: 0x40
		public int rayMiss; //Field offset: 0x44
		public float lowResPercentage; //Field offset: 0x48
		public ComputeShader ssGICS; //Field offset: 0x50
		public int traceKernel; //Field offset: 0x58
		public int projectKernel; //Field offset: 0x5C
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x60
		public ShaderVariablesRaytracing shaderVariablesRayTracingCB; //Field offset: 0x80
		public ComputeBuffer offsetBuffer; //Field offset: 0xE0
		public ComputeBufferHandle lightList; //Field offset: 0xE8
		public TextureHandle depthTexture; //Field offset: 0xF0
		public TextureHandle stencilBuffer; //Field offset: 0xF8
		public TextureHandle normalBuffer; //Field offset: 0x100
		public TextureHandle motionVectorsBuffer; //Field offset: 0x108
		public TextureHandle colorPyramid; //Field offset: 0x110
		public TextureHandle historyDepth; //Field offset: 0x118
		public TextureHandle hitPointBuffer; //Field offset: 0x120
		public TextureHandle outputBuffer; //Field offset: 0x128

		public TraceSSGIPassData() { }

	}

	private class TransparencyOverdrawPassData
	{
		public FrameSettings frameSettings; //Field offset: 0x10
		public ShaderVariablesDebugDisplay constantBuffer; //Field offset: 0x50
		public RendererListHandle transparencyRL; //Field offset: 0x470
		public RendererListHandle transparencyAfterPostRL; //Field offset: 0x478
		public RendererListHandle transparencyLowResRL; //Field offset: 0x480

		public TransparencyOverdrawPassData() { }

	}

	public enum TVolumetricCloudsCameraType
	{
		Default = 0,
		RealtimeReflection = 1,
		BakedReflection = 2,
		PlanarReflection = 3,
		Sky = 4,
	}

	private class UberPostPassData
	{
		public ComputeShader uberPostCS; //Field offset: 0x10
		public int uberPostKernel; //Field offset: 0x18
		public bool outputColorLog; //Field offset: 0x1C
		public bool isSearchingInHierarchy; //Field offset: 0x1D
		public int width; //Field offset: 0x20
		public int height; //Field offset: 0x24
		public int viewCount; //Field offset: 0x28
		public Vector4 logLutSettings; //Field offset: 0x2C
		public Vector4 lensDistortionParams1; //Field offset: 0x3C
		public Vector4 lensDistortionParams2; //Field offset: 0x4C
		public Texture spectralLut; //Field offset: 0x60
		public Vector4 chromaticAberrationParameters; //Field offset: 0x68
		public Vector4 vignetteParams1; //Field offset: 0x78
		public Vector4 vignetteParams2; //Field offset: 0x88
		public Vector4 vignetteColor; //Field offset: 0x98
		public Texture vignetteMask; //Field offset: 0xA8
		public Texture bloomDirtTexture; //Field offset: 0xB0
		public Vector4 bloomParams; //Field offset: 0xB8
		public Vector4 bloomTint; //Field offset: 0xC8
		public Vector4 bloomBicubicParams; //Field offset: 0xD8
		public Vector4 bloomDirtTileOffset; //Field offset: 0xE8
		public Vector4 bloomThreshold; //Field offset: 0xF8
		public Vector4 alphaScaleBias; //Field offset: 0x108
		public TextureHandle source; //Field offset: 0x118
		public TextureHandle destination; //Field offset: 0x120
		public TextureHandle logLut; //Field offset: 0x128
		public TextureHandle bloomTexture; //Field offset: 0x130

		public UberPostPassData() { }

	}

	private class UnderWaterRenderingData
	{
		public int width; //Field offset: 0x10
		public int height; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public ComputeShader simulationCS; //Field offset: 0x20
		public int findVerticalDisplKernel; //Field offset: 0x28
		public ComputeShader waterLightingCS; //Field offset: 0x30
		public int underWaterKernel; //Field offset: 0x38
		public ShaderVariablesWaterRendering waterRenderingCB; //Field offset: 0x3C
		public ShaderVariablesUnderWater underWaterCB; //Field offset: 0xAC
		public ShaderVariablesWater waterCB; //Field offset: 0xDC
		public TextureHandle colorBuffer; //Field offset: 0x24C
		public TextureHandle normalBuffer; //Field offset: 0x254
		public TextureHandle depthBuffer; //Field offset: 0x25C
		public TextureHandle causticsData; //Field offset: 0x264
		public ComputeBufferHandle cameraHeightBuffer; //Field offset: 0x26C
		public TextureHandle outputColorBuffer; //Field offset: 0x274

		public UnderWaterRenderingData() { }

	}

	private class UpdateParentExposureData
	{
		public ExposureTextures textures; //Field offset: 0x10

		public UpdateParentExposureData() { }

	}

	private class UpdatePostProcessScreenSizePassData
	{
		public int postProcessWidth; //Field offset: 0x10
		public int postProcessHeight; //Field offset: 0x14
		public HDCamera hdCamera; //Field offset: 0x18
		public ShaderVariablesGlobal shaderVariablesGlobal; //Field offset: 0x20

		public UpdatePostProcessScreenSizePassData() { }

	}

	private class UpsampleAOPassData
	{
		public RenderAOParameters parameters; //Field offset: 0x10
		public ComputeShader upsampleAndBlurAOCS; //Field offset: 0xA0
		public int upsampleAOKernel; //Field offset: 0xA8
		public TextureHandle depthTexture; //Field offset: 0xAC
		public TextureHandle input; //Field offset: 0xB4
		public TextureHandle output; //Field offset: 0xBC

		public UpsampleAOPassData() { }

	}

	private class UpsampleTransparentPassData
	{
		public Vector4 shaderParams; //Field offset: 0x10
		public Material upsampleMaterial; //Field offset: 0x20
		public TextureHandle lowResTransparentBuffer; //Field offset: 0x28
		public TextureHandle downsampledDepthBuffer; //Field offset: 0x30

		public UpsampleTransparentPassData() { }

	}

	private class UpscaleRTGIPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public Texture2DArray blueNoiseTexture; //Field offset: 0x20
		public Texture2D scramblingTexture; //Field offset: 0x28
		public int upscaleKernel; //Field offset: 0x30
		public ComputeShader upscaleCS; //Field offset: 0x38
		public TextureHandle depthBuffer; //Field offset: 0x40
		public TextureHandle normalBuffer; //Field offset: 0x48
		public TextureHandle indirectDiffuseBuffer; //Field offset: 0x50
		public TextureHandle directionBuffer; //Field offset: 0x58
		public TextureHandle outputBuffer; //Field offset: 0x60

		public UpscaleRTGIPassData() { }

	}

	private class UpscaleRTRPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public ComputeShader reflectionFilterCS; //Field offset: 0x20
		public int upscaleKernel; //Field offset: 0x28
		public TextureHandle depthStencilBuffer; //Field offset: 0x2C
		public TextureHandle lightingTexture; //Field offset: 0x34
		public TextureHandle outputTexture; //Field offset: 0x3C

		public UpscaleRTRPassData() { }

	}

	private class UpscaleSSGIPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public Vector4 halfScreenSize; //Field offset: 0x1C
		public float lowResPercentage; //Field offset: 0x2C
		public ShaderVariablesBilateralUpsample shaderVariablesBilateralUpsampleCB; //Field offset: 0x30
		public ComputeShader bilateralUpsampleCS; //Field offset: 0x180
		public int upscaleKernel; //Field offset: 0x188
		public TextureHandle depthTexture; //Field offset: 0x18C
		public TextureHandle inputBuffer; //Field offset: 0x194
		public TextureHandle outputBuffer; //Field offset: 0x19C

		public UpscaleSSGIPassData() { }

	}

	private struct VolumetricCloudCommonData
	{
		public TVolumetricCloudsCameraType cameraType; //Field offset: 0x0
		public bool enableExposureControl; //Field offset: 0x4
		public bool localClouds; //Field offset: 0x5
		public Texture3D worley128RGBA; //Field offset: 0x8
		public Texture3D erosionNoise; //Field offset: 0x10
		public Texture cloudMapTexture; //Field offset: 0x18
		public Texture cloudLutTexture; //Field offset: 0x20
		public DitheredTextureSet ditheredTextureSet; //Field offset: 0x28
		public Light sunLight; //Field offset: 0x48
		public ComputeShader volumetricCloudsCS; //Field offset: 0x50
		public ShaderVariablesClouds cloudsCB; //Field offset: 0x58

	}

	private class VolumetricCloudsAccumulationData
	{
		public VolumetricCloudsParameters_Accumulation parameters; //Field offset: 0x10
		public TextureHandle colorBuffer; //Field offset: 0x408
		public TextureHandle depthPyramid; //Field offset: 0x410
		public TextureHandle motionVectors; //Field offset: 0x418
		public TextureHandle maxZMask; //Field offset: 0x420
		public ComputeBufferHandle ambientProbeBuffer; //Field offset: 0x428
		public TextureHandle volumetricLighting; //Field offset: 0x430
		public TextureHandle scatteringFallbackTexture; //Field offset: 0x438
		public TextureHandle previousHistoryBuffer0; //Field offset: 0x440
		public TextureHandle currentHistoryBuffer0; //Field offset: 0x448
		public TextureHandle previousHistoryBuffer1; //Field offset: 0x450
		public TextureHandle currentHistoryBuffer1; //Field offset: 0x458
		public TextureHandle intermediateBuffer0; //Field offset: 0x460
		public TextureHandle intermediateBuffer1; //Field offset: 0x468
		public TextureHandle intermediateBufferDepth0; //Field offset: 0x470
		public TextureHandle intermediateBufferDepth1; //Field offset: 0x478
		public TextureHandle intermediateBufferDepth2; //Field offset: 0x480
		public TextureHandle intermediateBufferUpscale; //Field offset: 0x488
		public TextureHandle intermediateColorBufferCopy; //Field offset: 0x490

		public VolumetricCloudsAccumulationData() { }

	}

	public struct VolumetricCloudsAnimationData
	{
		public float lastTime; //Field offset: 0x0
		public Vector2 cloudOffset; //Field offset: 0x4
		public float verticalShapeOffset; //Field offset: 0xC
		public float verticalErosionOffset; //Field offset: 0x10

	}

	private struct VolumetricCloudsCameraData
	{
		public TVolumetricCloudsCameraType cameraType; //Field offset: 0x0
		public int traceWidth; //Field offset: 0x4
		public int traceHeight; //Field offset: 0x8
		public int intermediateWidth; //Field offset: 0xC
		public int intermediateHeight; //Field offset: 0x10
		public int finalWidth; //Field offset: 0x14
		public int finalHeight; //Field offset: 0x18
		public int viewCount; //Field offset: 0x1C
		public bool enableExposureControl; //Field offset: 0x20
		public bool lowResolution; //Field offset: 0x21
		public bool enableIntegration; //Field offset: 0x22

	}

	private class VolumetricCloudsFullResolutionData
	{
		public VolumetricCloudsParameters_FullResolution parameters; //Field offset: 0x10
		public TextureHandle colorBuffer; //Field offset: 0x420
		public TextureHandle depthPyramid; //Field offset: 0x428
		public TextureHandle maxZMask; //Field offset: 0x430
		public ComputeBufferHandle ambientProbeBuffer; //Field offset: 0x438
		public TextureHandle volumetricLighting; //Field offset: 0x440
		public TextureHandle scatteringFallbackTexture; //Field offset: 0x448
		public TextureHandle intermediateLightingBuffer; //Field offset: 0x450
		public TextureHandle intermediateBufferDepth; //Field offset: 0x458
		public TextureHandle intermediateBufferUpscale; //Field offset: 0x460
		public TextureHandle intermediateColorBufferCopy; //Field offset: 0x468

		public VolumetricCloudsFullResolutionData() { }

	}

	private class VolumetricCloudsLowResolutionData
	{
		public VolumetricCloudsParameters_LowResolution parameters; //Field offset: 0x10
		public TextureHandle colorBuffer; //Field offset: 0x3F8
		public TextureHandle depthPyramid; //Field offset: 0x400
		public TextureHandle maxZMask; //Field offset: 0x408
		public ComputeBufferHandle ambientProbeBuffer; //Field offset: 0x410
		public TextureHandle volumetricLighting; //Field offset: 0x418
		public TextureHandle scatteringFallbackTexture; //Field offset: 0x420
		public TextureHandle intermediateLightingBuffer0; //Field offset: 0x428
		public TextureHandle intermediateLightingBuffer1; //Field offset: 0x430
		public TextureHandle intermediateLightingBuffer2; //Field offset: 0x438
		public TextureHandle intermediateBufferDepth0; //Field offset: 0x440
		public TextureHandle intermediateBufferDepth1; //Field offset: 0x448
		public TextureHandle intermediateBufferUpscale; //Field offset: 0x450
		public TextureHandle intermediateColorBufferCopy; //Field offset: 0x458

		public VolumetricCloudsLowResolutionData() { }

	}

	private class VolumetricCloudsMapData
	{
		public CloudMapGenerationParameters parameters; //Field offset: 0x10
		public TextureHandle cloudMapTexture; //Field offset: 0x60

		public VolumetricCloudsMapData() { }

	}

	private struct VolumetricCloudsParameters_Accumulation
	{
		public int traceWidth; //Field offset: 0x0
		public int traceHeight; //Field offset: 0x4
		public int intermediateWidth; //Field offset: 0x8
		public int intermediateHeight; //Field offset: 0xC
		public int finalWidth; //Field offset: 0x10
		public int finalHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool downscaleDepth; //Field offset: 0x1C
		public bool historyValidity; //Field offset: 0x1D
		public bool needExtraColorBufferCopy; //Field offset: 0x1E
		public Vector2Int previousViewportSize; //Field offset: 0x20
		public int convertObliqueDepthKernel; //Field offset: 0x28
		public int depthDownscaleKernel; //Field offset: 0x2C
		public int renderKernel; //Field offset: 0x30
		public int reprojectKernel; //Field offset: 0x34
		public int upscaleAndCombineKernel; //Field offset: 0x38
		public VolumetricCloudCommonData commonData; //Field offset: 0x40
		public bool needsTemporaryBuffer; //Field offset: 0x3E8
		public Material cloudCombinePass; //Field offset: 0x3F0

	}

	private struct VolumetricCloudsParameters_FullResolution
	{
		public int finalWidth; //Field offset: 0x0
		public int finalHeight; //Field offset: 0x4
		public int viewCount; //Field offset: 0x8
		public int renderKernel; //Field offset: 0xC
		public int combineKernel; //Field offset: 0x10
		public VolumetricCloudCommonData commonData; //Field offset: 0x18
		public bool needsTemporaryBuffer; //Field offset: 0x3C0
		public bool needExtraColorBufferCopy; //Field offset: 0x3C1
		public Matrix4x4 pixelCoordToViewDirMatrix; //Field offset: 0x3C4
		public Material cloudCombinePass; //Field offset: 0x408

	}

	private struct VolumetricCloudsParameters_LowResolution
	{
		public int traceWidth; //Field offset: 0x0
		public int traceHeight; //Field offset: 0x4
		public int intermediateWidth; //Field offset: 0x8
		public int intermediateHeight; //Field offset: 0xC
		public int finalWidth; //Field offset: 0x10
		public int finalHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public bool needExtraColorBufferCopy; //Field offset: 0x1C
		public int depthDownscaleKernel; //Field offset: 0x20
		public int renderKernel; //Field offset: 0x24
		public int preUpscaleKernel; //Field offset: 0x28
		public int upscaleAndCombineKernel; //Field offset: 0x2C
		public VolumetricCloudCommonData commonData; //Field offset: 0x30
		public bool needsTemporaryBuffer; //Field offset: 0x3D8
		public Material cloudCombinePass; //Field offset: 0x3E0

	}

	private class VolumetricCloudsPreUpscalePassData
	{
		public Material cloudCombinePass; //Field offset: 0x10
		public TextureHandle input; //Field offset: 0x18
		public TextureHandle output; //Field offset: 0x20
		public Matrix4x4[] pixelCoordToViewDir; //Field offset: 0x28

		public VolumetricCloudsPreUpscalePassData() { }

	}

	private class VolumetricCloudsShadowData
	{
		public VolumetricCloudsShadowsParameters parameters; //Field offset: 0x10
		public TextureHandle shadowTexture; //Field offset: 0x3C0

		public VolumetricCloudsShadowData() { }

	}

	private struct VolumetricCloudsShadowsParameters
	{
		public VolumetricCloudCommonData commonData; //Field offset: 0x0
		public int shadowsKernel; //Field offset: 0x3A8
		public int filterShadowsKernel; //Field offset: 0x3AC

	}

	private class VolumetricCloudsSkyHighPassData
	{
		public int finalWidth; //Field offset: 0x10
		public int finalHeight; //Field offset: 0x14
		public int renderKernel; //Field offset: 0x18
		public int combineKernel; //Field offset: 0x1C
		public VolumetricCloudCommonData commonData; //Field offset: 0x20
		public bool renderForCubeMap; //Field offset: 0x3C8
		public CubemapFace cubemapFace; //Field offset: 0x3CC
		public Material cloudCombinePass; //Field offset: 0x3D0
		public Matrix4x4[] pixelCoordToViewDir; //Field offset: 0x3D8
		public TextureHandle intermediateLightingBuffer0; //Field offset: 0x3E0
		public TextureHandle intermediateLightingBuffer1; //Field offset: 0x3E8
		public TextureHandle intermediateDepthBuffer; //Field offset: 0x3F0
		public TextureHandle output; //Field offset: 0x3F8
		public TextureHandle maxZMask; //Field offset: 0x400
		public ComputeBufferHandle ambientProbeBuffer; //Field offset: 0x408

		public VolumetricCloudsSkyHighPassData() { }

	}

	private class VolumetricCloudsSkyLowPassData
	{
		public int traceWidth; //Field offset: 0x10
		public int traceHeight; //Field offset: 0x14
		public int intermediateWidth; //Field offset: 0x18
		public int intermediateHeight; //Field offset: 0x1C
		public int finalWidth; //Field offset: 0x20
		public int finalHeight; //Field offset: 0x24
		public int renderKernel; //Field offset: 0x28
		public int preUpscaleKernel; //Field offset: 0x2C
		public int finalUpscaleKernel; //Field offset: 0x30
		public VolumetricCloudCommonData commonData; //Field offset: 0x38
		public Material cloudCombinePass; //Field offset: 0x3E0
		public CubemapFace cubemapFace; //Field offset: 0x3E8
		public Matrix4x4[] pixelCoordToViewDir; //Field offset: 0x3F0
		public TextureHandle intermediateLightingBuffer; //Field offset: 0x3F8
		public TextureHandle intermediateDepthBuffer; //Field offset: 0x400
		public TextureHandle output; //Field offset: 0x408
		public TextureHandle maxZMask; //Field offset: 0x410
		public ComputeBufferHandle ambientProbeBuffer; //Field offset: 0x418

		public VolumetricCloudsSkyLowPassData() { }

	}

	private class VolumetricCloudsUpscalePassData
	{
		public Material cloudCombinePass; //Field offset: 0x10
		public TextureHandle input; //Field offset: 0x18
		public TextureHandle intermediateBuffer; //Field offset: 0x20
		public TextureHandle output; //Field offset: 0x28
		public Matrix4x4[] pixelCoordToViewDir; //Field offset: 0x30

		public VolumetricCloudsUpscalePassData() { }

	}

	private class VolumetricLightingPassData
	{
		public ComputeShader volumetricLightingCS; //Field offset: 0x10
		public ComputeShader volumetricLightingFilteringCS; //Field offset: 0x18
		public int volumetricLightingKernel; //Field offset: 0x20
		public int volumetricFilteringKernel; //Field offset: 0x24
		public bool tiledLighting; //Field offset: 0x28
		public Vector4 resolution; //Field offset: 0x2C
		public bool enableReprojection; //Field offset: 0x3C
		public int viewCount; //Field offset: 0x40
		public int sliceCount; //Field offset: 0x44
		public bool filterVolume; //Field offset: 0x48
		public bool filteringNeedsExtraBuffer; //Field offset: 0x49
		public ShaderVariablesVolumetric volumetricCB; //Field offset: 0x4C
		public ShaderVariablesLightList lightListCB; //Field offset: 0x15C
		public TextureHandle densityBuffer; //Field offset: 0x38C
		public TextureHandle depthTexture; //Field offset: 0x394
		public TextureHandle lightingBuffer; //Field offset: 0x39C
		public TextureHandle filteringOutputBuffer; //Field offset: 0x3A4
		public TextureHandle maxZBuffer; //Field offset: 0x3AC
		public TextureHandle historyBuffer; //Field offset: 0x3B4
		public TextureHandle feedbackBuffer; //Field offset: 0x3BC
		public ComputeBufferHandle bigTileLightListBuffer; //Field offset: 0x3C4
		public ComputeBuffer volumetricAmbientProbeBuffer; //Field offset: 0x3D0

		public VolumetricLightingPassData() { }

	}

	private struct WaterGBuffer
	{
		public bool valid; //Field offset: 0x0
		public TextureHandle waterGBuffer0; //Field offset: 0x4
		public TextureHandle waterGBuffer1; //Field offset: 0xC
		public TextureHandle waterGBuffer2; //Field offset: 0x14
		public TextureHandle waterGBuffer3; //Field offset: 0x1C

	}

	private class WaterRenderingDeferredData
	{
		public WaterRenderingDeferredParameters parameters; //Field offset: 0x10
		public TextureHandle gbuffer0; //Field offset: 0x30
		public TextureHandle gbuffer1; //Field offset: 0x38
		public TextureHandle gbuffer2; //Field offset: 0x40
		public TextureHandle gbuffer3; //Field offset: 0x48
		public TextureHandle depthBuffer; //Field offset: 0x50
		public TextureHandle depthPyramid; //Field offset: 0x58
		public ComputeBufferHandle waterSurfaceProfiles; //Field offset: 0x60
		public TextureHandle scatteringFallbackTexture; //Field offset: 0x68
		public TextureHandle volumetricLightingTexture; //Field offset: 0x70
		public ComputeBufferHandle heightBuffer; //Field offset: 0x78
		public TextureHandle transparentSSRLighting; //Field offset: 0x80
		public ComputeBufferHandle perVoxelOffset; //Field offset: 0x88
		public ComputeBufferHandle perTileLogBaseTweak; //Field offset: 0x90
		public TextureHandle colorBuffer; //Field offset: 0x98

		public WaterRenderingDeferredData() { }

	}

	private struct WaterRenderingDeferredParameters
	{
		public int width; //Field offset: 0x0
		public int height; //Field offset: 0x4
		public int viewCount; //Field offset: 0x8
		public bool pbsActive; //Field offset: 0xC
		public ComputeShader waterLighting; //Field offset: 0x10
		public int waterLightingKernel; //Field offset: 0x18

	}

	private class WaterRenderingGBufferData
	{
		public WaterRenderingParameters parameters; //Field offset: 0x10
		public TextureHandle displacementTexture; //Field offset: 0x2A0
		public TextureHandle additionalData; //Field offset: 0x2A8
		public TextureHandle causticsData; //Field offset: 0x2B0
		public ComputeBufferHandle indirectBuffer; //Field offset: 0x2B8
		public ComputeBufferHandle patchDataBuffer; //Field offset: 0x2C0
		public ComputeBufferHandle frustumBuffer; //Field offset: 0x2C8
		public TextureHandle normalBuffer; //Field offset: 0x2D0
		public TextureHandle depthPyramid; //Field offset: 0x2D8
		public TextureHandle colorPyramid; //Field offset: 0x2E0
		public ComputeBufferHandle layeredOffsetsBuffer; //Field offset: 0x2E8
		public ComputeBufferHandle logBaseBuffer; //Field offset: 0x2F0
		public bool decalsEnabled; //Field offset: 0x2F8
		public ComputeBufferHandle heightBuffer; //Field offset: 0x2FC

		public WaterRenderingGBufferData() { }

	}

	private struct WaterRenderingParameters
	{
		public Vector3 cameraPosition; //Field offset: 0x0
		public Frustum cameraFrustum; //Field offset: 0x10
		public float cameraFarPlane; //Field offset: 0x20
		public uint numLODs; //Field offset: 0x24
		public int numActiveBands; //Field offset: 0x28
		public Vector3 center; //Field offset: 0x2C
		public Vector2 extent; //Field offset: 0x38
		public float rotation; //Field offset: 0x40
		public Vector2 foamMaskOffset; //Field offset: 0x44
		public Vector2 waterMaskOffset; //Field offset: 0x4C
		public bool infinite; //Field offset: 0x54
		public bool customMesh; //Field offset: 0x55
		public Mesh targetMesh; //Field offset: 0x58
		public bool evaluateCameraPosition; //Field offset: 0x60
		public bool simulationCaustics; //Field offset: 0x61
		public ComputeShader waterSimulation; //Field offset: 0x68
		public int patchEvaluation; //Field offset: 0x70
		public Texture2D waterMask; //Field offset: 0x78
		public Texture2D foamMask; //Field offset: 0x80
		public Texture2D surfaceFoam; //Field offset: 0x88
		public Material waterMaterial; //Field offset: 0x90
		public MaterialPropertyBlock mbp; //Field offset: 0x98
		public ShaderVariablesWater waterCB; //Field offset: 0xA0
		public ShaderVariablesWaterRendering waterRenderingCB; //Field offset: 0x210
		public ComputeShader simulationCS; //Field offset: 0x280
		public int findVerticalDisplKernel; //Field offset: 0x288

	}

	private class WaterRenderingSSRData
	{
		public int width; //Field offset: 0x10
		public int height; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public ComputeShader waterLighting; //Field offset: 0x20
		public int prepareSSRKernel; //Field offset: 0x28
		public TextureHandle depthBuffer; //Field offset: 0x2C
		public TextureHandle gbuffer1; //Field offset: 0x34
		public TextureHandle gbuffer3; //Field offset: 0x3C
		public ComputeBufferHandle heightBuffer; //Field offset: 0x44
		public ComputeBufferHandle waterSurfaceProfiles; //Field offset: 0x4C
		public TextureHandle normalBuffer; //Field offset: 0x54

		public WaterRenderingSSRData() { }

	}

	public struct WaterSimulationTapData
	{
		public float3 currentDisplacement; //Field offset: 0x0
		public float3 displacedPoint; //Field offset: 0xC
		public float2 offset; //Field offset: 0x18
		public float distance; //Field offset: 0x20
		public float height; //Field offset: 0x24

	}

	private class WriteScreenSpaceShadowPassData
	{
		public int texWidth; //Field offset: 0x10
		public int texHeight; //Field offset: 0x14
		public int viewCount; //Field offset: 0x18
		public Vector4 shadowChannelMask; //Field offset: 0x1C
		public Vector4 shadowChannelMask0; //Field offset: 0x2C
		public Vector4 shadowChannelMask1; //Field offset: 0x3C
		public int shadowSlot; //Field offset: 0x4C
		public int shadowKernel; //Field offset: 0x50
		public ComputeShader screenSpaceShadowCS; //Field offset: 0x58
		public TextureHandle inputShadowBuffer; //Field offset: 0x60
		public TextureHandle outputShadowArrayBuffer; //Field offset: 0x68

		public WriteScreenSpaceShadowPassData() { }

	}

	private class XRRenderingPassData
	{
		public XRPass xr; //Field offset: 0x10

		public XRRenderingPassData() { }

	}

	private const GraphicsFormat k_CoCFormat = 45; //Field offset: 0x0
	private const string m_AORayGenShaderName = "RayGenAmbientOcclusion"; //Field offset: 0x0
	private const string m_RayGenSemiTransparentShadowSegmentSingleName = "RayGenSemiTransparentShadowSegmentSingle"; //Field offset: 0x0
	private const string m_RayGenShadowSegmentSingleName = "RayGenShadowSegmentSingle"; //Field offset: 0x0
	private const string m_RayGenDirectionalColorShadowSingleName = "RayGenDirectionalColorShadowSingle"; //Field offset: 0x0
	private const int maxNumSubMeshes = 32; //Field offset: 0x0
	private const string m_RayGenDirectionalShadowSingleName = "RayGenDirectionalShadowSingle"; //Field offset: 0x0
	private const string m_RayGenAreaShadowSingleName = "RayGenAreaShadowSingle"; //Field offset: 0x0
	internal const GraphicsFormat k_ExposureFormat = 50; //Field offset: 0x0
	private const int k_ExposureCurvePrecision = 128; //Field offset: 0x0
	private const int k_HistogramBins = 128; //Field offset: 0x0
	private const int k_DebugImageHistogramBins = 256; //Field offset: 0x0
	private const int k_SizeOfHDRXYMapping = 512; //Field offset: 0x0
	private const int k_MaxBloomMipCount = 16; //Field offset: 0x0
	internal const float TAABaseBlendFactorMin = 0,6; //Field offset: 0x0
	internal const float TAABaseBlendFactorMax = 0,95; //Field offset: 0x0
	private const int k_RTGuardBandSize = 4; //Field offset: 0x0
	public const string k_ShaderTagName = "HDRenderPipeline"; //Field offset: 0x0
	private const int k_CustomLutMapResolution = 32; //Field offset: 0x0
	private const int k_VolumetricFogPriorityMaxValue = 1048576; //Field offset: 0x0
	private const int k_VolumetricMaterialIndirectArgumentByteSize = 20; //Field offset: 0x0
	private const int k_VolumetricMaterialIndirectArgumentCount = 5; //Field offset: 0x0
	internal const int k_MaxVisibleLocalVolumetricFogCount = 1024; //Field offset: 0x0
	private const float m_VolumetricCloudsAnisotropy = 0,7; //Field offset: 0x0
	private const bool k_UseDepthBuffer = True; //Field offset: 0x0
	private const int k_Log2NumClusters = 6; //Field offset: 0x0
	private const float k_ClustLogBase = 1,02; //Field offset: 0x0
	private const string m_RayGenGBuffer = "RayGenGBuffer"; //Field offset: 0x0
	private const float k_EarthRadius = 6378100; //Field offset: 0x0
	private const string m_RayGenGBufferBinned = "RayGenGBufferBinned"; //Field offset: 0x0
	internal const int k_MaxCacheSize = 2000000000; //Field offset: 0x0
	internal const int k_MaxDirectionalLightsOnScreen = 512; //Field offset: 0x0
	internal const int k_MaxPunctualLightsOnScreen = 2048; //Field offset: 0x0
	internal const int k_MaxAreaLightsOnScreen = 1024; //Field offset: 0x0
	internal const int k_MaxDecalsOnScreen = 2048; //Field offset: 0x0
	internal const int k_MaxPlanarReflectionsOnScreen = 16; //Field offset: 0x0
	internal const int k_MaxCubeReflectionsOnScreen = 128; //Field offset: 0x0
	internal const int k_MaxLightsPerClusterCell = 24; //Field offset: 0x0
	internal static readonly Vector3 k_BoxCullingExtentThreshold; //Field offset: 0x0
	private const bool k_HasNativeQuadSupport = False; //Field offset: 0x0
	private const int k_ThreadGroupOptimalSize = 64; //Field offset: 0x0
	private const int k_MaxNumWaterSurfaceProfiles = 16; //Field offset: 0x0
	private const string m_RayGenGBufferHalfRes = "RayGenGBufferHalfRes"; //Field offset: 0x0
	private const int k_WaterGBuffer = 0; //Field offset: 0x0
	private const int s_sssTileSize = 8; //Field offset: 0x0
	private const string m_RayGenIntegrationTransparentName = "RayGenIntegrationTransparent"; //Field offset: 0x0
	private const string m_RayGenIntegrationName = "RayGenIntegration"; //Field offset: 0x0
	private const int rtReflectionsComputeTileSize = 8; //Field offset: 0x0
	private const string m_RayGenShaderName = "RayGenRenderer"; //Field offset: 0x0
	private const string m_RayGenIndirectDiffuseIntegrationName = "RayGenIntegration"; //Field offset: 0x0
	private const int binningTileSize = 16; //Field offset: 0x0
	private const string m_MissShaderNameGBuffer = "MissShaderGBuffer"; //Field offset: 0x0
	private const string m_RayGenGBufferHalfResBinned = "RayGenGBufferHalfResBinned"; //Field offset: 0x0
	private const string m_RayGenSubSurfaceShaderName = "RayGenSubSurface"; //Field offset: 0x0
	private static bool k_PreferFragment; //Field offset: 0xC
	internal static readonly bool s_UseCascadeBorders; //Field offset: 0xD
	private static readonly Matrix4x4 s_FlipMatrixLHSRHS; //Field offset: 0x10
	private static String[2] s_ClusterKernelNames; //Field offset: 0x50
	private static String[2] s_ClusterObliqueKernelNames; //Field offset: 0x58
	private static int s_GenListPerTileKernel; //Field offset: 0x60
	private static Int32[2] s_ClusterKernels; //Field offset: 0x68
	private static Int32[2] s_ClusterObliqueKernels; //Field offset: 0x70
	private static int s_ClearVoxelAtomicKernel; //Field offset: 0x78
	private static int s_ClearDispatchIndirectKernel; //Field offset: 0x7C
	private static int s_BuildIndirectKernel; //Field offset: 0x80
	private static int s_ClearDrawProceduralIndirectKernel; //Field offset: 0x84
	private static int s_BuildMaterialFlagsWriteKernel; //Field offset: 0x88
	private static int s_BuildMaterialFlagsOrKernel; //Field offset: 0x8C
	private static int s_shadeOpaqueDirectFptlKernel; //Field offset: 0x90
	private static int s_shadeOpaqueDirectFptlDebugDisplayKernel; //Field offset: 0x94
	private static int s_shadeOpaqueDirectShadowMaskFptlKernel; //Field offset: 0x98
	private static int s_shadeOpaqueDirectShadowMaskFptlDebugDisplayKernel; //Field offset: 0x9C
	private static Int32[] s_shadeOpaqueIndirectFptlKernels; //Field offset: 0xA0
	private static int s_deferredContactShadowKernel; //Field offset: 0xA8
	private static int s_GenListPerBigTileKernel; //Field offset: 0xAC
	private static DebugLightVolumes s_lightVolumes; //Field offset: 0xB0
	private static Material s_DeferredTileRegularLightingMat; //Field offset: 0xB8
	private static Material s_DeferredTileSplitLightingMat; //Field offset: 0xC0
	private static Material s_DeferredTileMat; //Field offset: 0xC8
	private static String[] s_variantNames; //Field offset: 0xD0
	private static Material s_ScreenSpaceShadowsMat; //Field offset: 0xD8
	private static Vector3Int s_CurrentVolumetricBufferSize; //Field offset: 0xE0
	private static readonly String[] volumetricHistoryBufferNames; //Field offset: 0xF0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"index", "weight"}])]
	private static List<ValueTuple`2<Int32, Single>> s_TempGenerateProbeRenderRequestsList; //Field offset: 0xF8
	private static DebugDisplaySettings s_NeutralDebugDisplaySettings; //Field offset: 0x100
	private static readonly Vector2[] TAASampleOffsets; //Field offset: 0x108
	private static String[] s_DBufferNames; //Field offset: 0x110
	private static Color s_DBufferClearColor; //Field offset: 0x118
	private static Color s_DBufferClearColorNormal; //Field offset: 0x128
	private static Color s_DBufferClearColorAOSBlend; //Field offset: 0x138
	private static Color[] s_DBufferClearColors; //Field offset: 0x148
	[CompilerGenerated]
	private static Action<RenderGraphContext, Camera> PreUIOverlay; //Field offset: 0x150
	[CompilerGenerated]
	private static Action<RenderGraphContext, TextureHandle> PreRenderDecal; //Field offset: 0x158
	private static readonly string m_RTASDebugRTKernel; //Field offset: 0x160
	private static RayTracingSubMeshFlags[] subMeshFlagArray; //Field offset: 0x168
	private static List<Material> materialArray; //Field offset: 0x170
	private static Dictionary<Int32, Int32> m_MaterialCRCs; //Field offset: 0x178
	internal static readonly Single[] sizeMultiplier; //Field offset: 0x180
	internal static readonly Single[] offsets; //Field offset: 0x188
	private Vector4[] m_PackedCoeffsProbe; //Field offset: 0x18
	private int m_MaxDirectionalLightsOnScreen; //Field offset: 0x20
	private int m_MaxPunctualLightsOnScreen; //Field offset: 0x24
	private int m_MaxAreaLightsOnScreen; //Field offset: 0x28
	private int m_MaxDecalsOnScreen; //Field offset: 0x2C
	private int m_MaxLightsOnScreen; //Field offset: 0x30
	private int m_MaxPlanarReflectionsOnScreen; //Field offset: 0x34
	private int m_MaxCubeReflectionsOnScreen; //Field offset: 0x38
	private int m_MaxEnvLightsOnScreen; //Field offset: 0x3C
	internal LightLoopTextureCaches m_TextureCaches; //Field offset: 0x40
	internal LightLoopLightData m_LightLoopLightData; //Field offset: 0x48
	private TileAndClusterData m_TileAndClusterData; //Field offset: 0x50
	private EnvLightReflectionData m_EnvLightReflectionData; //Field offset: 0x58
	private UInt32[] m_SortKeys; //Field offset: 0xD58
	private DynamicArray<ProcessedProbeData> m_ProcessedReflectionProbeData; //Field offset: 0xD60
	private DynamicArray<ProcessedProbeData> m_ProcessedPlanarProbeData; //Field offset: 0xD68
	private Matrix4x4[] m_LightListProjMatrices; //Field offset: 0xD70
	internal LightList m_lightList; //Field offset: 0xD78
	internal HDProcessedVisibleLightsBuilder m_ProcessedLightsBuilder; //Field offset: 0xD80
	internal HDGpuLightsBuilder m_GpuLightsBuilder; //Field offset: 0xD88
	private int m_TotalLightCount; //Field offset: 0xD90
	private bool m_EnableBakeShadowMask; //Field offset: 0xD94
	private ShaderVariablesLightList m_ShaderVariablesLightListCB; //Field offset: 0xD98
	private float m_ClusterScale; //Field offset: 0xFC8
	private ContactShadows m_ContactShadows; //Field offset: 0xFD0
	private bool m_EnableContactShadow; //Field offset: 0xFD8
	private IndirectLightingController m_indirectLightingController; //Field offset: 0xFE0
	private Material[] m_deferredLightingMaterial; //Field offset: 0xFE8
	private HashSet<HDAdditionalLightData> m_ScreenSpaceShadowsUnion; //Field offset: 0xFF0
	private Light m_CurrentSunLight; //Field offset: 0xFF8
	private int m_CurrentSunLightDataIndex; //Field offset: 0x1000
	private int m_CurrentShadowSortedSunLightIndex; //Field offset: 0x1004
	private HDAdditionalLightData m_CurrentSunLightAdditionalLightData; //Field offset: 0x1008
	private ShadowMapFlags m_CurrentSunShadowMapFlags; //Field offset: 0x1010
	private DirectionalLightData m_CurrentSunLightDirectionalLightData; //Field offset: 0x1014
	private int m_ScreenSpaceShadowIndex; //Field offset: 0x1100
	private int m_ScreenSpaceShadowChannelSlot; //Field offset: 0x1104
	private ScreenSpaceShadowData[] m_CurrentScreenSpaceShadowData; //Field offset: 0x1108
	private int m_ContactShadowIndex; //Field offset: 0x1110
	private HDShadowManager m_ShadowManager; //Field offset: 0x1118
	private HDShadowInitParameters m_ShadowInitParameters; //Field offset: 0x1120
	private int m_DebugSelectedLightShadowIndex; //Field offset: 0x1188
	private int m_DebugSelectedLightShadowCount; //Field offset: 0x118C
	private List<Matrix4x4> m_WorldToViewMatrices; //Field offset: 0x1190
	private ComputeBuffer m_EmptyIndexBuffer; //Field offset: 0x1198
	private bool m_AOHistoryReady; //Field offset: 0x11A0
	private int m_TraceGlobalIlluminationKernel; //Field offset: 0x11A4
	private int m_TraceGlobalIlluminationHalfKernel; //Field offset: 0x11A8
	private int m_ReprojectGlobalIlluminationKernel; //Field offset: 0x11AC
	private int m_ReprojectGlobalIlluminationHalfKernel; //Field offset: 0x11B0
	private int m_BilateralUpSampleColorKernelHalf; //Field offset: 0x11B4
	private int m_BilateralUpSampleColorKernel; //Field offset: 0x11B8
	private RayTracingShader m_ScreenSpaceShadowsRT; //Field offset: 0x11C0
	private ComputeShader m_ScreenSpaceShadowsCS; //Field offset: 0x11C8
	private ComputeShader m_ScreenSpaceShadowsFilterCS; //Field offset: 0x11D0
	private int m_ClearShadowTexture; //Field offset: 0x11D8
	private int m_OutputShadowTextureKernel; //Field offset: 0x11DC
	private int m_OutputColorShadowTextureKernel; //Field offset: 0x11E0
	private int m_OutputSpecularShadowTextureKernel; //Field offset: 0x11E4
	private int m_RaytracingDirectionalShadowSample; //Field offset: 0x11E8
	private int m_RaytracingPointShadowSample; //Field offset: 0x11EC
	private int m_RaytracingSpotShadowSample; //Field offset: 0x11F0
	private int m_AreaRaytracingShadowPrepassKernel; //Field offset: 0x11F4
	private int m_AreaRaytracingShadowNewSampleKernel; //Field offset: 0x11F8
	private int m_AreaShadowApplyTAAKernel; //Field offset: 0x11FC
	private int m_AreaUpdateAnalyticHistoryKernel; //Field offset: 0x1200
	private int m_AreaUpdateShadowHistoryKernel; //Field offset: 0x1204
	private int m_AreaEstimateNoiseKernel; //Field offset: 0x1208
	private int m_AreaFirstDenoiseKernel; //Field offset: 0x120C
	private int m_AreaSecondDenoiseKernel; //Field offset: 0x1210
	private int m_AreaShadowNoDenoiseKernel; //Field offset: 0x1214
	private int m_WriteShadowTextureDebugKernel; //Field offset: 0x1218
	private Vector4 m_ShadowChannelMask0; //Field offset: 0x121C
	private Vector4 m_ShadowChannelMask1; //Field offset: 0x122C
	private Vector4 m_ShadowChannelMask2; //Field offset: 0x123C
	private ZonalHarmonicsL2 m_PhaseZHClouds; //Field offset: 0x1250
	private Texture2D m_CustomPresetMap; //Field offset: 0x1258
	private Texture2D m_CustomLutPresetMap; //Field offset: 0x1260
	private readonly Color[] m_CustomLutColorArray; //Field offset: 0x1268
	private int m_ConvertObliqueDepthKernel; //Field offset: 0x1270
	private int m_CloudDownscaleDepthKernel; //Field offset: 0x1274
	private int m_CloudRenderKernel; //Field offset: 0x1278
	private int m_ReprojectCloudsKernel; //Field offset: 0x127C
	private int m_ReprojectCloudsRejectionKernel; //Field offset: 0x1280
	private int m_PreUpscaleCloudsKernel; //Field offset: 0x1284
	private int m_PreUpscaleCloudsSkyKernel; //Field offset: 0x1288
	private int m_UpscaleAndCombineCloudsKernelColorCopy; //Field offset: 0x128C
	private int m_UpscaleAndCombineCloudsKernelColorRW; //Field offset: 0x1290
	private int m_UpscaleAndCombineCloudsSkyKernel; //Field offset: 0x1294
	private int m_CombineCloudsKernelColorCopy; //Field offset: 0x1298
	private int m_CombineCloudsKernelColorRW; //Field offset: 0x129C
	private int m_CombineCloudsSkyKernel; //Field offset: 0x12A0
	private bool m_ActiveVolumetricClouds; //Field offset: 0x12A4
	private Material m_CloudCombinePass; //Field offset: 0x12A8
	internal VolumetricCloudsAnimationData volumetricCloudsAnimationData; //Field offset: 0x12B0
	internal ComputeBuffer m_CloudsDynamicProbeBuffer; //Field offset: 0x12C8
	internal ComputeBuffer m_CloudsStaticProbeBuffer; //Field offset: 0x12D0
	private RTHandle m_AdvancedCloudMap; //Field offset: 0x12D8
	private int m_CloudMapHash; //Field offset: 0x12E0
	private int m_EvaluateCloudMapKernel; //Field offset: 0x12E4
	private RTHandle[] m_VolumetricCloudsShadowTexture; //Field offset: 0x12E8
	private RTHandle m_VolumetricCloudsIntermediateShadowTexture; //Field offset: 0x12F0
	private int m_ComputeShadowCloudsKernel; //Field offset: 0x12F8
	private int m_FilterShadowCloudsKernel; //Field offset: 0x12FC
	private ComputeShader m_VolumeVoxelizationCS; //Field offset: 0x1300
	private ComputeShader m_VolumetricLightingCS; //Field offset: 0x1308
	private ComputeShader m_VolumetricLightingFilteringCS; //Field offset: 0x1310
	private List<OrientedBBox> m_VisibleVolumeBounds; //Field offset: 0x1318
	private List<LocalVolumetricFogEngineData> m_VisibleVolumeData; //Field offset: 0x1320
	private List<LocalVolumetricFog> m_VisibleLocalVolumetricFogVolumes; //Field offset: 0x1328
	private NativeArray<UInt32> m_VolumetricFogSortKeys; //Field offset: 0x1330
	private NativeArray<UInt32> m_VolumetricFogSortKeysTemp; //Field offset: 0x1340
	private ComputeBuffer m_VisibleVolumeBoundsBuffer; //Field offset: 0x1350
	private GraphicsBuffer m_VolumetricMaterialDataBuffer; //Field offset: 0x1358
	private GraphicsBuffer m_VolumetricMaterialIndexBuffer; //Field offset: 0x1360
	private Material m_DefaultVolumetricFogMaterial; //Field offset: 0x1368
	private ShaderVariablesVolumetric m_ShaderVariablesVolumetricCB; //Field offset: 0x1370
	private bool m_SupportVolumetrics; //Field offset: 0x1480
	private Vector4[] m_PackedCoeffs; //Field offset: 0x1488
	private ZonalHarmonicsL2 m_PhaseZH; //Field offset: 0x1490
	private Vector2[] m_xySeq; //Field offset: 0x1498
	private Single[] m_zSeq; //Field offset: 0x14A0
	private Matrix4x4[] m_PixelCoordToViewDirWS; //Field offset: 0x14A8
	private SubFrameManager m_SubFrameManager; //Field offset: 0x14B0
	private HDRenderPipelineGlobalSettings m_GlobalSettings; //Field offset: 0x14B8
	private readonly HDRenderPipelineAsset m_Asset; //Field offset: 0x14C0
	private readonly List<RenderPipelineMaterial> m_MaterialList; //Field offset: 0x14C8
	private bool m_PreviousLightsUseLinearIntensity; //Field offset: 0x14D0
	private bool m_PreviousLightsUseColorTemperature; //Field offset: 0x14D1
	private bool m_PreviousSRPBatcher; //Field offset: 0x14D2
	private uint m_PreviousDefaultRenderingLayerMask; //Field offset: 0x14D4
	private ShadowmaskMode m_PreviousShadowMaskMode; //Field offset: 0x14D8
	private bool m_FrameSettingsHistoryEnabled; //Field offset: 0x14DC
	private PerObjectData m_CurrentRendererConfigurationBakedLighting; //Field offset: 0x14E0
	private MaterialPropertyBlock m_CopyDepthPropertyBlock; //Field offset: 0x14E8
	private Material m_CopyDepth; //Field offset: 0x14F0
	private Material m_UpsampleTransparency; //Field offset: 0x14F8
	private MipGenerator m_MipGenerator; //Field offset: 0x1500
	private BlueNoise m_BlueNoise; //Field offset: 0x1508
	private IBLFilterBSDF[] m_IBLFilterArray; //Field offset: 0x1510
	private int m_SsrTracingKernel; //Field offset: 0x1518
	private int m_SsrReprojectionKernel; //Field offset: 0x151C
	private int m_SsrAccumulateNoWorldSpeedRejectionBothKernel; //Field offset: 0x1520
	private int m_SsrAccumulateNoWorldSpeedRejectionSurfaceKernel; //Field offset: 0x1524
	private int m_SsrAccumulateNoWorldSpeedRejectionHitKernel; //Field offset: 0x1528
	private int m_SsrAccumulateHardThresholdSpeedRejectionBothKernel; //Field offset: 0x152C
	private int m_SsrAccumulateHardThresholdSpeedRejectionSurfaceKernel; //Field offset: 0x1530
	private int m_SsrAccumulateHardThresholdSpeedRejectionHitKernel; //Field offset: 0x1534
	private int m_SsrAccumulateSmoothSpeedRejectionBothKernel; //Field offset: 0x1538
	private int m_SsrAccumulateSmoothSpeedRejectionSurfaceKernel; //Field offset: 0x153C
	private int m_SsrAccumulateSmoothSpeedRejectionHitKernel; //Field offset: 0x1540
	private int m_SsrAccumulateNoWorldSpeedRejectionBothDebugKernel; //Field offset: 0x1544
	private int m_SsrAccumulateNoWorldSpeedRejectionSurfaceDebugKernel; //Field offset: 0x1548
	private int m_SsrAccumulateNoWorldSpeedRejectionHitDebugKernel; //Field offset: 0x154C
	private int m_SsrAccumulateHardThresholdSpeedRejectionBothDebugKernel; //Field offset: 0x1550
	private int m_SsrAccumulateHardThresholdSpeedRejectionSurfaceDebugKernel; //Field offset: 0x1554
	private int m_SsrAccumulateHardThresholdSpeedRejectionHitDebugKernel; //Field offset: 0x1558
	private int m_SsrAccumulateSmoothSpeedRejectionBothDebugKernel; //Field offset: 0x155C
	private int m_SsrAccumulateSmoothSpeedRejectionSurfaceDebugKernel; //Field offset: 0x1560
	private int m_SsrAccumulateSmoothSpeedRejectionHitDebugKernel; //Field offset: 0x1564
	private int m_ClearBuffer2DKernel; //Field offset: 0x1568
	private Material m_ApplyDistortionMaterial; //Field offset: 0x1570
	private Material m_FinalBlitWithOETF; //Field offset: 0x1578
	private Material m_FinalBlitWithOETFTexArraySingleSlice; //Field offset: 0x1580
	private Material m_ClearStencilBufferMaterial; //Field offset: 0x1588
	private Material m_ErrorMaterial; //Field offset: 0x1590
	private Lazy<RTHandle> m_CustomPassColorBuffer; //Field offset: 0x1598
	private Lazy<RTHandle> m_CustomPassDepthBuffer; //Field offset: 0x15A0
	private ShaderVariablesGlobal m_ShaderVariablesGlobalCB; //Field offset: 0x15A8
	private ShaderVariablesXR m_ShaderVariablesXRCB; //Field offset: 0x2118
	private ShaderVariablesRaytracing m_ShaderVariablesRayTracingCB; //Field offset: 0x2778
	private ShaderTagId[] m_ForwardAndForwardOnlyPassNames; //Field offset: 0x27D8
	private ShaderTagId[] m_ForwardOnlyPassNames; //Field offset: 0x27E0
	private ShaderTagId[] m_AllTransparentPassNames; //Field offset: 0x27E8
	private ShaderTagId[] m_TransparentNoBackfaceNames; //Field offset: 0x27F0
	private ShaderTagId[] m_AllForwardOpaquePassNames; //Field offset: 0x27F8
	private ShaderTagId[] m_DepthOnlyAndDepthForwardOnlyPassNames; //Field offset: 0x2800
	private ShaderTagId[] m_DepthForwardOnlyPassNames; //Field offset: 0x2808
	private ShaderTagId[] m_DepthOnlyPassNames; //Field offset: 0x2810
	private ShaderTagId[] m_TransparentDepthPrepassNames; //Field offset: 0x2818
	private ShaderTagId[] m_TransparentDepthPostpassNames; //Field offset: 0x2820
	private ShaderTagId[] m_RayTracingPrepassNames; //Field offset: 0x2828
	private ShaderTagId[] m_FullScreenDebugPassNames; //Field offset: 0x2830
	private ShaderTagId[] m_ForwardErrorPassNames; //Field offset: 0x2838
	private ShaderTagId[] m_SinglePassName; //Field offset: 0x2840
	private ShaderTagId[] m_MeshDecalsPassNames; //Field offset: 0x2848
	private ShaderTagId[] m_VfxDecalsPassNames; //Field offset: 0x2850
	private RenderStateBlock m_DepthStateOpaque; //Field offset: 0x2858
	private RenderStateBlock m_DepthStateNoWrite; //Field offset: 0x28C4
	private RenderStateBlock m_AlphaToMaskBlock; //Field offset: 0x2930
	private readonly List<CustomPassVolume> m_ActivePassVolumes; //Field offset: 0x29A0
	private readonly List<Terrain> m_ActiveTerrains; //Field offset: 0x29A8
	private int m_MaxCameraWidth; //Field offset: 0x29B0
	private int m_MaxCameraHeight; //Field offset: 0x29B4
	private int m_MaxViewCount; //Field offset: 0x29B8
	private int m_FrameCount; //Field offset: 0x29BC
	internal bool m_enableHdrOnce; //Field offset: 0x29C0
	private readonly SkyManager m_SkyManager; //Field offset: 0x29C8
	private bool m_ValidAPI; //Field offset: 0x29D0
	private bool m_IsDepthBufferCopyValid; //Field offset: 0x29D1
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"viewer", "probe", "face"}])]
	private ProbeCameraCache<ValueTuple`3<Transform, HDProbe, CubemapFace>> m_ProbeCameraCache; //Field offset: 0x29D8
	private ComputeBuffer m_DepthPyramidMipLevelOffsetsBuffer; //Field offset: 0x29E0
	private ScriptableCullingParameters frozenCullingParams; //Field offset: 0x29E8
	private bool frozenCullingParamAvailable; //Field offset: 0x3018
	private ObjectPool<HDCullingResults> m_CullingResultsPool; //Field offset: 0x3020
	private RenderGraph m_RenderGraph; //Field offset: 0x3028
	private Material m_ColorResolveMaterial; //Field offset: 0x3030
	private Material m_MotionVectorResolve; //Field offset: 0x3038
	private bool m_AssetSupportsRayTracing; //Field offset: 0x3040
	private bool m_RayTracingSupported; //Field offset: 0x3041
	[CompilerGenerated]
	private bool <reflectionProbeBaking>k__BackingField; //Field offset: 0x3042
	private bool m_FullScreenDebugPushed; //Field offset: 0x3043
	private DebugOverlay m_DebugOverlay; //Field offset: 0x3048
	private TextureHandle m_DebugFullScreenTexture; //Field offset: 0x3050
	private ComputeBufferHandle m_DebugFullScreenComputeBuffer; //Field offset: 0x3058
	private ShaderVariablesDebugDisplay m_ShaderVariablesDebugDisplayCB; //Field offset: 0x3060
	private ComputeShader m_ClearFullScreenBufferCS; //Field offset: 0x3480
	private int m_ClearFullScreenBufferKernel; //Field offset: 0x3488
	private Material m_DebugViewMaterialGBuffer; //Field offset: 0x3490
	private Material m_DebugViewMaterialGBufferShadowMask; //Field offset: 0x3498
	private Material m_currentDebugViewMaterialGBuffer; //Field offset: 0x34A0
	private Material m_DebugDisplayLatlong; //Field offset: 0x34A8
	private Material m_DebugFullScreen; //Field offset: 0x34B0
	private Material m_DebugColorPicker; //Field offset: 0x34B8
	private Material m_DebugExposure; //Field offset: 0x34C0
	private Material m_DebugHDROutput; //Field offset: 0x34C8
	private Material m_DebugViewTilesMaterial; //Field offset: 0x34D0
	private Material m_DebugHDShadowMapMaterial; //Field offset: 0x34D8
	private Material m_DebugLocalVolumetricFogMaterial; //Field offset: 0x34E0
	private Material m_DebugBlitMaterial; //Field offset: 0x34E8
	private Material m_DebugVectorscope; //Field offset: 0x34F0
	private Material m_DebugWaveform; //Field offset: 0x34F8
	private readonly DebugDisplaySettingsUI m_DebugDisplaySettingsUI; //Field offset: 0x3500
	private DebugDisplaySettings m_DebugDisplaySettings; //Field offset: 0x3508
	internal DebugDisplaySettings m_CurrentDebugDisplaySettings; //Field offset: 0x3510
	private GraphicsFormat m_PostProcessColorFormat; //Field offset: 0x3518
	private Material m_FinalPassMaterial; //Field offset: 0x3520
	private Material m_ClearBlackMaterial; //Field offset: 0x3528
	private Material m_SMAAMaterial; //Field offset: 0x3530
	private Material m_TemporalAAMaterial; //Field offset: 0x3538
	private Material m_LensFlareDataDrivenShader; //Field offset: 0x3540
	private readonly Color[] m_ExposureCurveColorArray; //Field offset: 0x3548
	private readonly Int32[] m_ExposureVariants; //Field offset: 0x3550
	private Texture2D m_ExposureCurveTexture; //Field offset: 0x3558
	private RTHandle m_EmptyExposureTexture; //Field offset: 0x3560
	private RTHandle m_DebugExposureData; //Field offset: 0x3568
	private ComputeBuffer m_HistogramBuffer; //Field offset: 0x3570
	private ComputeBuffer m_DebugImageHistogramBuffer; //Field offset: 0x3578
	private readonly Int32[] m_EmptyHistogram; //Field offset: 0x3580
	private readonly Int32[] m_EmptyDebugImageHistogram; //Field offset: 0x3588
	private ComputeBuffer m_BokehNearKernel; //Field offset: 0x3590
	private ComputeBuffer m_BokehFarKernel; //Field offset: 0x3598
	private ComputeBuffer m_BokehIndirectCmd; //Field offset: 0x35A0
	private ComputeBuffer m_NearBokehTileList; //Field offset: 0x35A8
	private ComputeBuffer m_FarBokehTileList; //Field offset: 0x35B0
	private ComputeBuffer m_ContrastAdaptiveSharpen; //Field offset: 0x35B8
	private Vector4 m_BloomBicubicParams; //Field offset: 0x35C0
	private Texture2D m_InternalSpectralLut; //Field offset: 0x35D0
	private int m_LutSize; //Field offset: 0x35D8
	private GraphicsFormat m_LutFormat; //Field offset: 0x35DC
	private HableCurve m_HableCurve; //Field offset: 0x35E0
	private RTHandle m_GradingAndTonemappingLUT; //Field offset: 0x35E8
	private int m_LutHash; //Field offset: 0x35F0
	private Vector2Int m_AfterDynamicResUpscaleRes; //Field offset: 0x35F4
	private Vector2Int m_BeforeDynamicResUpscaleRes; //Field offset: 0x35FC
	private Single[] taaSampleWeights; //Field offset: 0x3608
	[CompilerGenerated]
	private ResolutionGroup <resGroup>k__BackingField; //Field offset: 0x3610
	private Exposure m_Exposure; //Field offset: 0x3618
	private DepthOfField m_DepthOfField; //Field offset: 0x3620
	private MotionBlur m_MotionBlur; //Field offset: 0x3628
	private PaniniProjection m_PaniniProjection; //Field offset: 0x3630
	private Bloom m_Bloom; //Field offset: 0x3638
	private ChromaticAberration m_ChromaticAberration; //Field offset: 0x3640
	private LensDistortion m_LensDistortion; //Field offset: 0x3648
	private Vignette m_Vignette; //Field offset: 0x3650
	private Tonemapping m_Tonemapping; //Field offset: 0x3658
	private WhiteBalance m_WhiteBalance; //Field offset: 0x3660
	internal ColorAdjustments m_ColorAdjustments; //Field offset: 0x3668
	private ChannelMixer m_ChannelMixer; //Field offset: 0x3670
	private SplitToning m_SplitToning; //Field offset: 0x3678
	private LiftGammaGain m_LiftGammaGain; //Field offset: 0x3680
	private ShadowsMidtonesHighlights m_ShadowsMidtonesHighlights; //Field offset: 0x3688
	private ColorCurves m_Curves; //Field offset: 0x3690
	private FilmGrain m_FilmGrain; //Field offset: 0x3698
	private bool m_StopNaNFS; //Field offset: 0x36A0
	private bool m_DepthOfFieldFS; //Field offset: 0x36A1
	private bool m_MotionBlurFS; //Field offset: 0x36A2
	private bool m_PaniniProjectionFS; //Field offset: 0x36A3
	private bool m_BloomFS; //Field offset: 0x36A4
	private bool m_LensFlareDataDataDrivenFS; //Field offset: 0x36A5
	private bool m_ChromaticAberrationFS; //Field offset: 0x36A6
	private bool m_LensDistortionFS; //Field offset: 0x36A7
	private bool m_VignetteFS; //Field offset: 0x36A8
	private bool m_ColorGradingFS; //Field offset: 0x36A9
	private bool m_TonemappingFS; //Field offset: 0x36AA
	private bool m_FilmGrainFS; //Field offset: 0x36AB
	private bool m_DitheringFS; //Field offset: 0x36AC
	private bool m_AntialiasingFS; //Field offset: 0x36AD
	private bool m_ScreenCoordOverride; //Field offset: 0x36AE
	private float m_DebugExposureCompensation; //Field offset: 0x36B0
	private bool m_EnableAlpha; //Field offset: 0x36B4
	private bool m_KeepAlpha; //Field offset: 0x36B5
	private bool m_UseSafePath; //Field offset: 0x36B6
	private bool m_PostProcessEnabled; //Field offset: 0x36B7
	private bool m_AnimatedMaterialsEnabled; //Field offset: 0x36B8
	private bool m_MotionBlurSupportsScattering; //Field offset: 0x36B9
	private bool m_NonRenderGraphResourcesAvailable; //Field offset: 0x36BA
	private CameraType m_CurrCameraType; //Field offset: 0x36BC
	private Random m_Random; //Field offset: 0x36C0
	private bool m_DLSSPassEnabled; //Field offset: 0x36C8
	private Material m_DLSSBiasColorMaskMaterial; //Field offset: 0x36D0
	private DLSSPass m_DLSSPass; //Field offset: 0x36D8
	private Material m_DepthResolveMaterial; //Field offset: 0x36E0
	private Material m_CameraMotionVectorsMaterial; //Field offset: 0x36E8
	private Material m_DecalNormalBufferMaterial; //Field offset: 0x36F0
	private Material m_DownsampleDepthMaterialHalfresCheckerboard; //Field offset: 0x36F8
	private Material m_DownsampleDepthMaterialGather; //Field offset: 0x3700
	private GBufferOutput m_GBufferOutput; //Field offset: 0x3708
	private DBufferOutput m_DBufferOutput; //Field offset: 0x3720
	private GPUCopy m_GPUCopy; //Field offset: 0x3730
	private ProfilingSampler setupDBufferSampler; //Field offset: 0x3738
	private TextureHandle m_NonMSAAColorBuffer; //Field offset: 0x3740
	internal bool m_ShouldOverrideColorBufferFormat; //Field offset: 0x3748
	private GraphicsFormat m_AOVGraphicsFormat; //Field offset: 0x374C
	private int colorMaskTransparentVel; //Field offset: 0x3750
	private int colorMaskAdditionalTarget; //Field offset: 0x3754
	private ComputeShader m_SubsurfaceScatteringCS; //Field offset: 0x3758
	private int m_SubsurfaceScatteringKernel; //Field offset: 0x3760
	private int m_SubsurfaceScatteringKernelMSAA; //Field offset: 0x3764
	private Material m_CombineLightingPass; //Field offset: 0x3768
	private Material m_SSSCopyStencilForSplitLighting; //Field offset: 0x3770
	private Vector4[] m_SSSShapeParamsAndMaxScatterDists; //Field offset: 0x3778
	private Vector4[] m_SSSTransmissionTintsAndFresnel0; //Field offset: 0x3780
	private Vector4[] m_SSSDisabledTransmissionTintsAndFresnel0; //Field offset: 0x3788
	private Vector4[] m_SSSWorldScalesAndFilterRadiiAndThicknessRemaps; //Field offset: 0x3790
	private UInt32[] m_SSSDiffusionProfileHashes; //Field offset: 0x3798
	private Int32[] m_SSSDiffusionProfileUpdate; //Field offset: 0x37A0
	private DiffusionProfileSettings[] m_SSSSetDiffusionProfiles; //Field offset: 0x37A8
	private DiffusionProfileSettings m_SSSDefaultDiffusionProfile; //Field offset: 0x37B0
	private int m_SSSActiveDiffusionProfileCount; //Field offset: 0x37B8
	private uint m_SSSTexturingModeFlags; //Field offset: 0x37BC
	private uint m_SSSTransmissionFlags; //Field offset: 0x37C0
	private PathTracing m_PathTracingSettings; //Field offset: 0x37C8
	private uint m_CacheLightCount; //Field offset: 0x37D0
	private int m_CameraID; //Field offset: 0x37D4
	private int m_SkyHash; //Field offset: 0x37D8
	private bool m_RenderSky; //Field offset: 0x37DC
	private TextureHandle m_FrameTexture; //Field offset: 0x37E0
	private TextureHandle m_SkyBGTexture; //Field offset: 0x37E8
	private TextureHandle m_SkyCDFTexture; //Field offset: 0x37F0
	private TextureHandle m_SkyMarginalTexture; //Field offset: 0x37F8
	private int m_skySamplingSize; //Field offset: 0x3800
	private List<Tuple`2<TextureHandle, HDCameraFrameHistoryType>> pathTracedAOVs; //Field offset: 0x3808
	private HDRTASManager m_RTASManager; //Field offset: 0x3810
	private HDRaytracingLightCluster m_RayTracingLightCluster; //Field offset: 0x3818
	private HDRayTracingLights m_RayTracingLights; //Field offset: 0x3820
	private bool m_ValidRayTracingState; //Field offset: 0x3828
	private bool m_ValidRayTracingCluster; //Field offset: 0x3829
	private bool m_ValidRayTracingClusterCulling; //Field offset: 0x382A
	private bool m_RayTracedShadowsRequired; //Field offset: 0x382B
	private bool m_RayTracedContactShadowsRequired; //Field offset: 0x382C
	private HDTemporalFilter m_TemporalFilter; //Field offset: 0x3830
	private HDDiffuseDenoiser m_DiffuseDenoiser; //Field offset: 0x3838
	private HDReflectionDenoiser m_ReflectionDenoiser; //Field offset: 0x3840
	private HDDiffuseShadowDenoiser m_DiffuseShadowDenoiser; //Field offset: 0x3848
	private RayCountManager m_RayCountManager; //Field offset: 0x3850
	private ShaderVariablesRaytracingLightLoop m_ShaderVariablesRaytracingLightLoopCB; //Field offset: 0x3858
	private int m_RTAOApplyIntensityKernel; //Field offset: 0x3880
	private ComputeBuffer m_RayBinResult; //Field offset: 0x3888
	private ComputeBuffer m_RayBinSizeResult; //Field offset: 0x3890
	private int m_RaytracingIndirectDiffuseFullResKernel; //Field offset: 0x3898
	private int m_RaytracingIndirectDiffuseHalfResKernel; //Field offset: 0x389C
	private int m_IndirectDiffuseUpscaleFullResKernel; //Field offset: 0x38A0
	private int m_IndirectDiffuseUpscaleHalfResKernel; //Field offset: 0x38A4
	private ShaderTagId raytracingPassID; //Field offset: 0x38A8
	private RenderStateBlock m_RaytracingFlagStateBlock; //Field offset: 0x38AC
	private int m_RaytracingReflectionsFullResKernel; //Field offset: 0x3918
	private int m_RaytracingReflectionsHalfResKernel; //Field offset: 0x391C
	private int m_RaytracingReflectionsTransparentFullResKernel; //Field offset: 0x3920
	private int m_RaytracingReflectionsTransparentHalfResKernel; //Field offset: 0x3924
	private int m_ReflectionAdjustWeightKernel; //Field offset: 0x3928
	private int m_ReflectionRescaleAndAdjustWeightKernel; //Field offset: 0x392C
	private int m_ReflectionUpscaleKernel; //Field offset: 0x3930
	private int m_SSSClearTextureKernel; //Field offset: 0x3934
	private int m_RaytracingDiffuseDeferredKernel; //Field offset: 0x3938
	private int m_CombineSubSurfaceKernel; //Field offset: 0x393C
	private int m_CombineSubSurfaceWithGIKernel; //Field offset: 0x3940
	private ComputeShader m_WaterSimulationCS; //Field offset: 0x3948
	private int m_InitializePhillipsSpectrumKernel; //Field offset: 0x3950
	private int m_EvaluateDispersionKernel; //Field offset: 0x3954
	private int m_EvaluateNormalsFoamKernel; //Field offset: 0x3958
	private int m_CopyAdditionalDataKernel; //Field offset: 0x395C
	private int m_FindVerticalDisplacementsKernel; //Field offset: 0x3960
	private int m_PrepareCausticsGeometryKernel; //Field offset: 0x3964
	private int m_EvaluateInstanceDataKernel; //Field offset: 0x3968
	private ComputeShader m_FourierTransformCS; //Field offset: 0x3970
	private int m_RowPassTi_Kernel; //Field offset: 0x3978
	private int m_ColPassTi_Kernel; //Field offset: 0x397C
	private ComputeShader m_WaterLightingCS; //Field offset: 0x3980
	private int m_WaterPrepareSSRKernel; //Field offset: 0x3988
	private int m_WaterDeferredLightingKernel; //Field offset: 0x398C
	private int m_UnderWaterKernel; //Field offset: 0x3990
	private RTHandle m_HtRs; //Field offset: 0x3998
	private RTHandle m_HtIs; //Field offset: 0x39A0
	private RTHandle m_FFTRowPassRs; //Field offset: 0x39A8
	private RTHandle m_FFTRowPassIs; //Field offset: 0x39B0
	private RTHandle m_AdditionalData; //Field offset: 0x39B8
	private Material m_InternalWaterMaterial; //Field offset: 0x39C0
	private Mesh m_TessellableMesh; //Field offset: 0x39C8
	private ComputeBuffer m_WaterIndirectDispatchBuffer; //Field offset: 0x39D0
	private ComputeBuffer m_WaterPatchDataBuffer; //Field offset: 0x39D8
	private ComputeBuffer m_WaterCameraFrustrumBuffer; //Field offset: 0x39E0
	private FrustumGPU[] m_WaterCameraFrustumCPU; //Field offset: 0x39E8
	private bool m_ActiveWaterSimulation; //Field offset: 0x39F0
	private MaterialPropertyBlock m_WaterMaterialPropertyBlock; //Field offset: 0x39F8
	private ShaderVariablesWater m_ShaderVariablesWater; //Field offset: 0x3A00
	private WaterSimulationResolution m_WaterBandResolution; //Field offset: 0x3B70
	private WaterSurfaceProfile[] m_WaterSurfaceProfileArray; //Field offset: 0x3B78
	private ComputeBuffer m_WaterProfileArrayGPU; //Field offset: 0x3B80
	private GraphicsBuffer m_CausticsGeometry; //Field offset: 0x3B88
	private bool m_CausticsBufferGeometryInitialized; //Field offset: 0x3B90
	private Material m_CausticsMaterial; //Field offset: 0x3B98
	private ComputeBuffer m_WaterCameraHeightBuffer; //Field offset: 0x3BA0
	private bool m_ActiveWaterSimulationCPU; //Field offset: 0x3BA8
	internal NativeArray<float4> htR0; //Field offset: 0x3BB0
	internal NativeArray<float4> htI0; //Field offset: 0x3BC0
	internal NativeArray<float4> htR1; //Field offset: 0x3BD0
	internal NativeArray<float4> htI1; //Field offset: 0x3BE0
	internal NativeArray<float3> pingPong; //Field offset: 0x3BF0
	internal NativeArray<uint4> indices; //Field offset: 0x3C00
	internal int m_UnderWaterSurfaceIndex; //Field offset: 0x3C10

	public static event Action<RenderGraphContext, TextureHandle> PreRenderDecal
	{
		[CompilerGenerated]
		 add { } //Length: 459
		[CompilerGenerated]
		 remove { } //Length: 459
	}

	public static event Action<RenderGraphContext, Camera> PreUIOverlay
	{
		[CompilerGenerated]
		 add { } //Length: 459
		[CompilerGenerated]
		 remove { } //Length: 459
	}

	internal HDRenderPipelineAsset asset
	{
		internal get { } //Length: 8
	}

	private ComputeShader buildDispatchIndirectShader
	{
		private get { } //Length: 54
	}

	private ComputeShader buildMaterialFlagsShader
	{
		private get { } //Length: 54
	}

	private ComputeShader buildPerBigTileLightListShader
	{
		private get { } //Length: 54
	}

	private ComputeShader buildPerTileLightListShader
	{
		private get { } //Length: 54
	}

	private ComputeShader buildPerVoxelLightListShader
	{
		private get { } //Length: 54
	}

	private ComputeShader buildScreenAABBShader
	{
		private get { } //Length: 54
	}

	private ComputeShader clearClusterAtomicIndexShader
	{
		private get { } //Length: 54
	}

	private ComputeShader clearDispatchIndirectShader
	{
		private get { } //Length: 54
	}

	private ComputeShader contactShadowComputeShader
	{
		private get { } //Length: 54
	}

	internal static HDRenderPipelineAsset currentAsset
	{
		internal get { } //Length: 106
	}

	internal static HDRenderPipeline currentPipeline
	{
		internal get { } //Length: 199
	}

	internal RenderPipelineSettings currentPlatformRenderPipelineSettings
	{
		internal get { } //Length: 190
	}

	internal static bool currentSystemSupportsRayTracing
	{
		internal get { } //Length: 69
	}

	public DebugDisplaySettings debugDisplaySettings
	{
		 get { } //Length: 8
	}

	internal DiffusionProfileSettings defaultDiffusionProfile
	{
		internal get { } //Length: 8
	}

	internal HDRenderPipelineRuntimeResources defaultResources
	{
		internal get { } //Length: 33
	}

	public virtual RenderPipelineGlobalSettings defaultSettings
	{
		 get { } //Length: 8
	}

	private ComputeShader deferredComputeShader
	{
		private get { } //Length: 54
	}

	private Shader deferredTilePixelShader
	{
		private get { } //Length: 54
	}

	internal HDGpuLightsBuilder gpuLightList
	{
		internal get { } //Length: 8
	}

	internal static bool isReady
	{
		internal get { } //Length: 440
	}

	private ComputeShader m_ClearBuffer2DCS
	{
		private get { } //Length: 54
	}

	private ComputeShader m_LensFlareMergeOcclusionDataDrivenCS
	{
		private get { } //Length: 54
	}

	private ComputeShader m_ScreenSpaceReflectionsCS
	{
		private get { } //Length: 54
	}

	internal static bool pipelineSupportsRayTracing
	{
		internal get { } //Length: 125
	}

	internal static bool pipelineSupportsScreenSpaceShadows
	{
		internal get { } //Length: 283
	}

	private Vector2Int postProcessViewportSize
	{
		private get { } //Length: 25
	}

	public bool rayTracingSupported
	{
		 get { } //Length: 8
	}

	internal bool reflectionProbeBaking
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 7
	}

	private ResolutionGroup resGroup
	{
		[CompilerGenerated]
		private get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	private Shader screenSpaceShadowsShader
	{
		private get { } //Length: 54
	}

	internal bool showCascade
	{
		internal get { } //Length: 51
		internal set { } //Length: 76
	}

	internal SkyManager skyManager
	{
		internal get { } //Length: 8
	}

	private override IEnumerable<String> UnityEngine.Rendering.LookDev.IDataProvider.supportedDebugModes
	{
		private get { } //Length: 342
	}

	private static HDRenderPipeline() { }

	public HDRenderPipeline(HDRenderPipelineAsset asset, HDRenderPipelineAsset obsolete_defaultAsset) { }

	public HDRenderPipeline(HDRenderPipelineAsset asset) { }

	[CompilerGenerated]
	internal static void <BloomPass>g__DispatchWithGuardBands|982_1(CommandBuffer cmd, ComputeShader shader, int kernelId, in Vector2Int size, in int viewCount, ref <>c__DisplayClass982_0 unnamed_param_5) { }

	private TextureHandle AccumulateDistortion(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, RendererListHandle distortionRendererList) { }

	[CompilerGenerated]
	public static void add_PreRenderDecal(Action<RenderGraphContext, TextureHandle> value) { }

	[CompilerGenerated]
	public static void add_PreUIOverlay(Action<RenderGraphContext, Camera> value) { }

	private void AddHDProbeRenderRequests(HDProbe visibleProbe, Transform viewerTransform, List<ValueTuple`2<Int32, Single>> visibilities, ulong overrideSceneCullingMask, HDCamera hdParentCamera, float referenceFieldOfView, float referenceAspect, ref List<RenderData>& renderDatas, List<CameraSettings> cameraSettings, List<CameraPositionSettings> cameraPositionSettings, List<CubemapFace> cameraCubemapFaces, List<RenderRequest> renderRequests, ScriptableRenderContext renderContext) { }

	public static AccelerationStructureStatus AddInstanceToRAS(RayTracingAccelerationStructure targetRTAS, Renderer currentRenderer, HDEffectsParameters effectsParameters, ref bool transformDirty, ref bool materialsDirty) { }

	private void AddVisibleProbeVisibleIndexIfUpdateIsRequired(HDProbe probe, in RenderRequest request, Dictionary<HDProbe, List`1<ValueTuple`2<Int32, Single>>> renderRequestIndicesWhereTheProbeIsVisible) { }

	private void AdjustCloudMapTextureSize(in VolumetricClouds settings) { }

	private static void AdjustUIOverlayOwnership(int cameraCount) { }

	private TextureHandle AdjustWeightRTR(RenderGraph renderGraph, HDCamera hdCamera, ScreenSpaceReflection settings, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle clearCoatTexture, TextureHandle lightingTexture, TextureHandle directionTexture, bool fullResolution) { }

	private void AllocatePresetTextures() { }

	private static RTHandle AmbientOcclusionHistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private void ApplyCameraMipBias(HDCamera hdCamera) { }

	private void ApplyDebugDisplaySettings(HDCamera hdCamera, CommandBuffer cmd, bool aovOutput) { }

	private void BeginPostProcessFrame(CommandBuffer cmd, HDCamera camera, HDRenderPipeline hdInstance) { }

	public void BeginRecording(int samples, float shutterInterval, AnimationCurve shutterProfile) { }

	public void BeginRecording(int samples, float shutterInterval, float shutterFullyOpen = 0, float shutterBeginsClosing = 1) { }

	private static void BigTilePrepass(BuildGPULightListPassData data, CommandBuffer cmd) { }

	private void BindAPVRuntimeResources(CommandBuffer cmdBuffer, HDCamera hdCamera) { }

	private static void BindDBufferGlobalData(in DBufferOutput dBufferOutput, in RenderGraphContext ctx) { }

	private static void BindDefaultTexturesLightingBuffers(RenderGraphDefaultResources defaultResources, CommandBuffer cmd) { }

	private static void BindGlobalLightingBuffers(in LightingBuffers buffers, CommandBuffer cmd) { }

	private static void BindGlobalLightListBuffers(ForwardPassData data, RenderGraphContext ctx) { }

	private void BindMotionVectorPassColorBuffers(in RenderGraphBuilder builder, in PrepassOutput prepassOutput, HDCamera hdCamera) { }

	private static void BinRays(CommandBuffer cmd, in DeferredLightingRTParameters config, RTHandle directionBuffer, int texWidth, int texHeight) { }

	internal static void BlitCameraTexture(RenderGraph renderGraph, TextureHandle source, TextureHandle destination, float mipLevel = 0, bool bilinear = false) { }

	private void BlitFinalCameraTexture(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source, TextureHandle destination, TextureHandle uiTexture, TextureHandle afterPostProcessTexture, int viewIndex, bool outputsToHDR, CubemapFace cubemapFace) { }

	private TextureHandle BloomPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private void BuildCoarseStencilAndResolveIfNeeded(RenderGraph renderGraph, HDCamera hdCamera, bool resolveOnly, ref PrepassOutput output) { }

	private static void BuildDispatchIndirectArguments(BuildGPULightListPassData data, bool tileFlagsWritten, CommandBuffer cmd) { }

	private BuildGPULightListOutput BuildGPULightList(RenderGraph renderGraph, HDCamera hdCamera, TileAndClusterData tileAndClusterData, int totalLightCount, ref ShaderVariablesLightList constantBuffer, TextureHandle depthStencilBuffer, TextureHandle stencilBufferCopy, GBufferOutput gBuffer) { }

	internal static void BuildGridMesh(ref Mesh mesh) { }

	private static void BuildPerTileLightList(BuildGPULightListPassData data, ref bool tileFlagsWritten, CommandBuffer cmd) { }

	internal void BuildRayTracingAccelerationStructure(HDCamera hdCamera) { }

	internal void BuildRayTracingLightData(CommandBuffer cmd, HDCamera hdCamera, DebugDisplaySettings debugDisplaySettings) { }

	internal static int ButterFlyCount(WaterSimulationResolution simRes) { }

	private Vector2 CalcCropExtents(HDCamera camera, float d) { }

	private static float CalculateProbeLogVolume(Bounds bounds) { }

	private Vector2 CalcViewExtents(HDCamera camera) { }

	private static Matrix4x4 CameraProjectionNonObliqueLHS(HDCamera camera) { }

	private bool CanRunFixedExposurePass(HDCamera camera) { }

	private bool CheckAPIValidity() { }

	private void CheckBinningBuffersSize(HDCamera hdCamera) { }

	private CameraData CheckDirtiness(HDCamera hdCamera, int camID, CameraData camData) { }

	private void CheckRenderTexturesValidity() { }

	private bool CheckResourcesValidity() { }

	private void CleanupDebug() { }

	private void CleanupLightLoop() { }

	private void CleanupPostProcess() { }

	private void CleanupPrepass() { }

	private void CleanupRenderGraph() { }

	private void CleanupSubsurfaceScattering() { }

	private void CleanupSubsurfaceScatteringRT() { }

	private void CleanupVolumetricLighting() { }

	private TextureHandle ClearAndHeightFogVoxelizationPass(RenderGraph renderGraph, HDCamera hdCamera) { }

	private static void ClearColorBuffer2D(RenderSSRPassData data, CommandBuffer cmd, TextureHandle rt, Color clearColor, bool async) { }

	private static void ClearLightList(BuildGPULightListPassData data, CommandBuffer cmd, ComputeBuffer bufferToClear) { }

	private static void ClearLightLists(BuildGPULightListPassData data, CommandBuffer cmd) { }

	private void ClearStencilBuffer(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer) { }

	private void ClearUnusedProcessedReferences(CullingResults cullResults, HDProbeCullingResults hdProbeCullingResults) { }

	private static RTHandle CoCAllocatorMipsFalse(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static RTHandle CoCAllocatorMipsTrue(string id, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private void CollectLightsForRayTracing(HDCamera hdCamera, ref bool transformDirty) { }

	private void CollectScreenSpaceShadowData() { }

	private TextureHandle ColorGradingPass(RenderGraph renderGraph, HDCamera hdCamera) { }

	private int CombineIndirectDiffuseHistoryStateToMask(bool fullResolution, bool rayTraced) { }

	private int CombineRayTracedReflectionsHistoryStateToMask(bool fullResolution, bool rayTraced) { }

	private TextureHandle CombineRTSSS(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle rayTracedSSS, TextureHandle depthStencilBuffer, TextureHandle sssColor, TextureHandle ssgiBuffer, TextureHandle diffuseLightingBuffer, TextureHandle colorBuffer) { }

	private int CombineVolumetricCLoudsHistoryStateToMask(bool localClouds) { }

	private TextureHandle ComposeAO(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle aoTexture) { }

	private Vector4 ComputeDoFConstants(HDCamera hdCamera, PathTracing settings) { }

	private static void ComputeGridBounds(int x, int y, float centerGridSize, out float2 center, out float2 size) { }

	private void ComputeLiftGammaGain(out Vector4 lift, out Vector4 gamma, out Vector4 gain) { }

	private int ComputeLUTHash(HDCamera hdCamera) { }

	private float ComputeNormalizationFactor(float earthRadius, float lowerCloudRadius) { }

	private void ComputeProceduralMeteringParams(HDCamera camera, out Vector4 proceduralParams1, out Vector4 proceduralParams2) { }

	private void ComputeShadowsMidtonesHighlights(out Vector4 shadows, out Vector4 midtones, out Vector4 highlights, out Vector4 limits) { }

	private void ComputeSplitToning(out Vector4 shadows, out Vector4 highlights) { }

	internal static VBufferParameters ComputeVolumetricBufferParameters(HDCamera hdCamera) { }

	private static void ComputeVolumetricFogSliceCountAndScreenFraction(Fog fog, out int sliceCount, out float screenFraction) { }

	internal static Vector3Int ComputeVolumetricViewportSize(HDCamera hdCamera, ref float voxelSize) { }

	private void ComputeWeights(ref float centralWeight, ref Vector4[] filterWeights, Vector2 jitter) { }

	private void ConfigureKeywords(bool enableBakeShadowMask, HDCamera hdCamera, CommandBuffer cmd) { }

	private TextureHandle ContrastAdaptiveSharpeningPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private void CopyDepthBufferIfNeeded(RenderGraph renderGraph, HDCamera hdCamera, ref PrepassOutput output) { }

	private void CopyXRDepth(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle output) { }

	private static float CornetteShanksPhasePartConstant(float anisotropy) { }

	private TextureHandle CreateAmbientOcclusionTexture(RenderGraph renderGraph, bool fullResolution) { }

	private void CreateBoxVolumeDataAndBound(OrientedBBox obb, LightCategory category, LightFeatureFlags featureFlags, Matrix4x4 worldToView, float normalBiasDilation, out LightVolumeData volumeData, out SFiniteLightBound bound) { }

	private TextureHandle CreateColorBuffer(RenderGraph renderGraph, HDCamera hdCamera, bool msaa, bool fallbackToBlack = false) { }

	private TextureHandle CreateDepthAsColorBuffer(RenderGraph renderGraph, MSAASamples msaaSamples) { }

	private TextureHandle CreateDepthBuffer(RenderGraph renderGraph, bool clear, MSAASamples msaaSamples) { }

	private TextureHandle CreateDiffuseLightingBuffer(RenderGraph renderGraph, MSAASamples msaaSamples) { }

	internal TextureHandle CreateFlagMaskTexture(RenderGraph renderGraph) { }

	private TextureHandle CreateMotionVectorBuffer(RenderGraph renderGraph, bool clear, MSAASamples msaaSamples) { }

	private TextureHandle CreateNormalBuffer(RenderGraph renderGraph, HDCamera hdCamera, MSAASamples msaaSamples) { }

	private TextureHandle CreateOffscreenUIBuffer(RenderGraph renderGraph, MSAASamples msaaSamples) { }

	private static RendererListDesc CreateOpaqueRendererListDesc(CullingResults cull, Camera camera, ShaderTagId passName, PerObjectData rendererConfiguration = 0, Nullable<RenderQueueRange> renderQueueRange = null, Nullable<RenderStateBlock> stateBlock = null, Material overrideMaterial = null, bool excludeObjectMotionVectors = false) { }

	private static RendererListDesc CreateOpaqueRendererListDesc(CullingResults cull, Camera camera, ShaderTagId[] passNames, PerObjectData rendererConfiguration = 0, Nullable<RenderQueueRange> renderQueueRange = null, Nullable<RenderStateBlock> stateBlock = null, Material overrideMaterial = null, bool excludeObjectMotionVectors = false) { }

	private TextureHandle CreateRenderingLayersBuffer(RenderGraph renderGraph, MSAASamples msaaSamples, bool decalLayers) { }

	internal TextureHandle CreateScreenSpaceShadowTextureArray(RenderGraph renderGraph) { }

	private TextureHandle CreateSSSBuffer(RenderGraph renderGraph, HDCamera hdCamera, MSAASamples msaaSamples) { }

	private static RendererListDesc CreateTransparentRendererListDesc(CullingResults cull, Camera camera, ShaderTagId passName, PerObjectData rendererConfiguration = 0, Nullable<RenderQueueRange> renderQueueRange = null, Nullable<RenderStateBlock> stateBlock = null, Material overrideMaterial = null, bool excludeObjectMotionVectors = false) { }

	private static RendererListDesc CreateTransparentRendererListDesc(CullingResults cull, Camera camera, ShaderTagId[] passNames, PerObjectData rendererConfiguration = 0, Nullable<RenderQueueRange> renderQueueRange = null, Nullable<RenderStateBlock> stateBlock = null, Material overrideMaterial = null, bool excludeObjectMotionVectors = false) { }

	internal static void CreateVolumetricHistoryBuffers(HDCamera hdCamera, int bufferCount) { }

	internal void CreateVolumetricLightingBuffers() { }

	internal void CullForRayTracing(CommandBuffer cmd, HDCamera hdCamera) { }

	private TextureHandle CustomPostProcessPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectors, List<String> postProcessList, HDProfileId profileId) { }

	private void DecalNormalPatch(RenderGraph renderGraph, HDCamera hdCamera, ref PrepassOutput output) { }

	private TextureHandle DeferredLightingRT(RenderGraph renderGraph, in DeferredLightingRTParameters parameters, TextureHandle directionBuffer, in PrepassOutput prepassOutput, Texture skyTexture, TextureHandle rayCountTexture) { }

	private static bool DeferredUseComputeAsPixel(FrameSettings frameSettings) { }

	private void DeinitShadowSystem() { }

	private TextureHandle DenoiseAO(RenderGraph renderGraph, HDCamera hdCamera, TraceAmbientOcclusionResult traceAOResult, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorBuffer, TextureHandle historyValidationBuffer) { }

	private TextureHandle DenoiseDirectionalScreenSpaceShadow(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVetorsBuffer, TextureHandle historyValidityBuffer, TextureHandle noisyBuffer, TextureHandle velocityBuffer, TextureHandle distanceBuffer) { }

	private TextureHandle DenoisePunctualScreenSpaceShadow(RenderGraph renderGraph, HDCamera hdCamera, HDAdditionalLightData additionalLightData, in LightData lightData, PunctualShadowProperties properties, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVetorsBuffer, TextureHandle historyValidityBuffer, TextureHandle noisyBuffer, TextureHandle velocityBuffer, TextureHandle distanceBufferI) { }

	private TextureHandle DenoiseReflection(RenderGraph renderGraph, HDCamera hdCamera, bool fullResolution, int denoiserRadius, bool singleReflectionBounce, bool affectSmoothSurfaces, TextureHandle input, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle motionVectors, TextureHandle clearCoatTexture) { }

	private TextureHandle DenoiseRTGI(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle rtGIBuffer, TextureHandle depthStencilBuffer, TextureHandle normalBuffer, TextureHandle motionVectorBuffer, TextureHandle historyValidationTexture, bool fullResolution) { }

	private TextureHandle DenoiseRTSSS(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle rayTracedSSS, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle motionVectorBuffer, TextureHandle historyValidationTexture) { }

	private TextureHandle DenoiseSSGI(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle rtGIBuffer, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle motionVectorBuffer, TextureHandle historyValidationTexture, bool fullResolution) { }

	private TextureHandle DepthOfFieldPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle motionVectors, TextureHandle depthBufferMipChain, TextureHandle source, TextureHandle depthMinMaxAvgMSAA, TextureHandle stencilTexture) { }

	internal static void DestroyVolumetricHistoryBuffers(HDCamera hdCamera) { }

	internal void DestroyVolumetricLightingBuffers() { }

	private void DetermineVisibleProbesForRequest(in RenderRequest request, Dictionary<HDProbe, List`1<ValueTuple`2<Int32, Single>>> renderRequestIndicesWhereTheProbeIsVisible) { }

	private TextureHandle DirGenRTGI(RenderGraph renderGraph, HDCamera hdCamera, GlobalIllumination settings, TextureHandle depthStencilbuffer, TextureHandle normalBuffer, bool fullResolution) { }

	private TextureHandle DirGenRTR(RenderGraph renderGraph, HDCamera hdCamera, ScreenSpaceReflection settings, TextureHandle depthBuffer, TextureHandle stencilBuffer, TextureHandle normalBuffer, TextureHandle clearCoatTexture, bool fullResolution, bool transparent) { }

	protected virtual void Dispose(bool disposing) { }

	private void DisposeProbeCameraPool() { }

	private TextureHandle DoCopyAlpha(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private bool DoCustomPostProcess(RenderGraph renderGraph, HDCamera hdCamera, ref TextureHandle source, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectors, List<String> postProcessList) { }

	private static void DoDepthOfField(in DepthOfFieldParameters dofParameters, CommandBuffer cmd, RTHandle source, RTHandle destination, RTHandle depthBuffer, RTHandle pingNearRGB, RTHandle pongNearRGB, RTHandle nearCoC, RTHandle nearAlpha, RTHandle dilatedNearCoC, RTHandle pingFarRGB, RTHandle pongFarRGB, RTHandle farCoC, RTHandle fullresCoC, RTHandle[] mips, RTHandle dilationPingPong, RTHandle prevCoCHistory, RTHandle nextCoCHistory, RTHandle motionVecTexture, ComputeBuffer bokehNearKernel, ComputeBuffer bokehFarKernel, ComputeBuffer bokehIndirectCmd, ComputeBuffer nearBokehTileList, ComputeBuffer farBokehTileList, bool taaEnabled, RTHandle depthMinMaxAvgMSAA) { }

	private TextureHandle DoDLSSColorMaskPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle inputDepth) { }

	private TextureHandle DoDLSSPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source, TextureHandle depthBuffer, TextureHandle motionVectors, TextureHandle biasColorMask) { }

	private TextureHandle DoDLSSPasses(RenderGraph renderGraph, HDCamera hdCamera, UpsamplerScheduleType upsamplerSchedule, TextureHandle source, TextureHandle depthBuffer, TextureHandle motionVectors) { }

	private static void DoDynamicExposure(DynamicExposureData data, CommandBuffer cmd) { }

	private void DoFixedExposure(HDCamera hdCamera, CommandBuffer cmd) { }

	private static void DoHistogramBasedExposure(DynamicExposureData data, CommandBuffer cmd) { }

	private static void DoMotionBlur(MotionBlurData data, CommandBuffer cmd) { }

	private static void DoPhysicallyBasedDepthOfField(in DepthOfFieldParameters dofParameters, CommandBuffer cmd, RTHandle source, RTHandle destination, RTHandle fullresCoC, RTHandle prevCoCHistory, RTHandle nextCoCHistory, RTHandle motionVecTexture, RTHandle sourcePyramid, RTHandle depthBuffer, RTHandle minMaxCoCPing, RTHandle minMaxCoCPong, RTHandle scaledDof, bool taaEnabled, RTHandle depthMinMaxAvgMSAA) { }

	private TextureHandle DoTemporalAntialiasing(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle motionVectors, TextureHandle depthBufferMipChain, TextureHandle sourceTexture, TextureHandle stencilBuffer, bool postDoF, string outputName) { }

	private void DoUserAfterOpaqueAndSky(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectors) { }

	private void DownsampleDepthForLowResTransparency(RenderGraph renderGraph, HDCamera hdCamera, bool computeMip1OfPyramid, ref PrepassOutput output) { }

	private static void DrawOpaqueRendererList(in RenderGraphContext context, in FrameSettings frameSettings, in RendererList rendererList) { }

	private static void DrawOpaqueRendererList(in ScriptableRenderContext renderContext, CommandBuffer cmd, in FrameSettings frameSettings, RendererList rendererList) { }

	private static void DrawTransparentRendererList(in RenderGraphContext context, in FrameSettings frameSettings, RendererList rendererList) { }

	private static void DrawTransparentRendererList(in ScriptableRenderContext renderContext, CommandBuffer cmd, in FrameSettings frameSettings, RendererList rendererList) { }

	private TextureHandle DynamicExposurePass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private TextureHandle EdgeAdaptiveSpatialUpsampling(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	public void EndRecording() { }

	private void EndRenderRequest(in RenderRequest renderRequest, CommandBuffer cmd) { }

	private bool EnoughScreenSpaceShadowSlots(GPULightType gpuLightType, int screenSpaceChannelSlot) { }

	private float ErosionNoiseTypeToErosionCompensation(CloudErosionNoise noiseType) { }

	private Texture3D ErosionNoiseTypeToTexture(CloudErosionNoise noiseType) { }

	private static Vector3 EvaluateAmbientProbe(in Vector4[] packedCoeffs, Vector3 direction) { }

	internal static int EvaluateBandCount(WaterSurfaceType surfaceType, bool ripplesOn) { }

	internal static int EvaluateCPUBandCount(WaterSurfaceType surfaceType, bool ripplesOn, bool evaluateRipplesCPU) { }

	private static int EvaluateCurrentAdvancedHash(in VolumetricClouds settings) { }

	private static WaterSimulationTapData EvaluateDisplacementData(WaterSimSearchData wsd, float3 currentLocation, float3 referencePosition) { }

	public static HDEffectsParameters EvaluateEffectsParameters(HDCamera hdCamera, bool rayTracedShadows, bool rayTracedContactShadows) { }

	internal static float EvaluateFrequencyOffset(WaterSimulationResolution resolution) { }

	internal static void EvaluateGPULightType(HDLightType lightType, SpotLightShape spotLightShape, AreaLightShape areaLightShape, ref LightCategory lightCategory, ref GPULightType gpuLightType, ref LightVolumeType lightVolumeType) { }

	internal TextureHandle EvaluateHistoryValidationBuffer(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorsBuffer) { }

	internal static float EvaluateHistoryValidity(HDCamera hdCamera) { }

	private static float EvaluateHistoryValidityDirectionalShadow(HDCamera hdCamera, int dirShadowIndex, HDAdditionalLightData additionalLightData) { }

	private static float EvaluateHistoryValidityPointShadow(HDCamera hdCamera, LightData lightData, HDAdditionalLightData additionalLightData) { }

	private float EvaluateIndirectDiffuseHistoryValidity0(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	private float EvaluateIndirectDiffuseHistoryValidity1(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	private float EvaluateIndirectDiffuseHistoryValidityCombined(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	internal static float EvaluateMaxAmplitude(float patchSize, float windSpeed) { }

	internal static int EvaluateNormalMipOffset(WaterSimulationResolution resolution) { }

	internal static uint EvaluateNumberWaterPatches(uint numLOD) { }

	private float EvaluateRayTracedAmbientOcclusionHistoryValidity(HDCamera hdCamera) { }

	private float EvaluateRayTracedReflectionHistoryValidity(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	internal static Vector4 EvaluateRayTracingHistorySizeAndScale(HDCamera hdCamera, RTHandle buffer) { }

	internal void EvaluateRTASDebugView(RenderGraph renderGraph, HDCamera hdCamera) { }

	private float EvaluateRTSpecularOcclusionFlag(HDCamera hdCamera, ScreenSpaceAmbientOcclusion ssoSettings) { }

	private TextureHandle EvaluateShadowDebugView(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle screenSpaceShadowArray) { }

	private float EvaluateSpecularOcclusionFlag(HDCamera hdCamera) { }

	internal static float EvaluateSwellSecondPatchSize(float maxPatchSize) { }

	private void EvaluateUnderWaterSurface(HDCamera hdCamera) { }

	private static void EvaluateVolumetricCLoudMap(CommandBuffer cmd, CloudMapGenerationParameters parameters, RTHandle outputCloudMap) { }

	private bool EvaluateVolumetricCloudsHistoryValidity(HDCamera hdCamera, bool localClouds) { }

	private Vector3 EvaluateWaterAmbientProbe(HDCamera hdCamera, float ambientProbeDimmer) { }

	private void EvaluateWaterCaustics(CommandBuffer cmd, WaterSurface currentWater) { }

	internal static float3 EvaluateWaterDisplacement(WaterSimSearchData wsd, Vector3 positionAWS, Vector3 currentOrientation, Vector3 currentSpeed, float simulationTime, float4 bandsMultiplier) { }

	internal static int EvaluateWaterNoiseSampleOffset(WaterSimulationResolution resolution) { }

	private void EvaluateWaterRenderingData(WaterSurface currentWater, out bool customMesh, out bool infinite, out Mesh targetMesh) { }

	private void ExecuteAOVRenderRequests(in RenderRequest renderRequest, CommandBuffer cmd, ScriptableRenderContext renderContext) { }

	private void ExecuteRenderRequest(RenderRequest renderRequest, ScriptableRenderContext renderContext, CommandBuffer cmd, AOVRequestData aovRequest) { }

	private static void ExecuteSSSAreaRayTrace(CommandBuffer cmd, RTShadowAreaPassData data) { }

	private void ExecuteWithRenderGraph(RenderRequest renderRequest, AOVRequestData aovRequest, List<RTHandle> aovBuffers, List<RTHandle> aovCustomPassBuffers, ScriptableRenderContext renderContext, CommandBuffer commandBuffer) { }

	public Texture2D ExportSkyToTexture(Camera camera) { }

	private void FillVectorscopeData(MonitorsPassData data, int size, RenderGraphBuilder builder) { }

	private void FillVolumetricCloudsCommonData(bool enableExposureControl, VolumetricClouds settings, TVolumetricCloudsCameraType cameraType, in CloudModelData cloudModelData, ref VolumetricCloudCommonData commonData) { }

	private void FillWaterSurfaceProfile(HDCamera hdCamera, WaterRendering settings, WaterSurface waterSurface, int waterSurfaceIndex) { }

	private void FillWaveformData(MonitorsPassData data, RenderGraphBuilder builder) { }

	private void FinalPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle afterPostProcessTexture, TextureHandle alphaTexture, TextureHandle finalRT, TextureHandle source, TextureHandle uiBuffer, BlueNoise blueNoise, bool flipY, CubemapFace cubemapFace, bool postProcessIsFinalPass) { }

	internal static void FindWaterSurfaceHeight(WaterSimSearchData wsd, WaterSearchParameters wsp, out WaterSearchResult sr) { }

	private void FlattenRenderRequestGraph(List<RenderRequest> requests, List<Int32> renderIndices) { }

	private TextureHandle FogVolumeVoxelizationPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle densityBuffer, ComputeBuffer visibleVolumeBoundsBuffer) { }

	private TextureHandle FXAAPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private void GenerateColorPyramid(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle inputColor, TextureHandle output, FullScreenDebugMode fsDebugMode, Nullable<RendererListHandle> depedency = null) { }

	private TextureHandle GenerateDebugHDRxyMapping(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private void GenerateDebugImageHistogram(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private void GenerateDepthPyramid(RenderGraph renderGraph, HDCamera hdCamera, bool mip0AlreadyComputed, ref PrepassOutput output) { }

	private static void GenerateLightsScreenSpaceAABBs(BuildGPULightListPassData data, CommandBuffer cmd) { }

	private TextureHandle GenerateMaxZPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthTexture, PackedMipChainInfo depthMipInfo) { }

	internal static void GenerateMipmaps(RenderGraph renderGraph, TextureHandle texture) { }

	private void GenerateProbeRenderRequests(Dictionary<HDProbe, List`1<ValueTuple`2<Int32, Single>>> renderRequestIndicesWhereTheProbeIsVisible, List<RenderRequest> renderRequests, List<CameraSettings> cameraSettings, List<CameraPositionSettings> cameraPositionSettings, List<CubemapFace> cameraCubemapFaces, ScriptableRenderContext renderContext) { }

	internal HDRenderPipelineAsset get_asset() { }

	private ComputeShader get_buildDispatchIndirectShader() { }

	private ComputeShader get_buildMaterialFlagsShader() { }

	private ComputeShader get_buildPerBigTileLightListShader() { }

	private ComputeShader get_buildPerTileLightListShader() { }

	private ComputeShader get_buildPerVoxelLightListShader() { }

	private ComputeShader get_buildScreenAABBShader() { }

	private ComputeShader get_clearClusterAtomicIndexShader() { }

	private ComputeShader get_clearDispatchIndirectShader() { }

	private ComputeShader get_contactShadowComputeShader() { }

	internal static HDRenderPipelineAsset get_currentAsset() { }

	internal static HDRenderPipeline get_currentPipeline() { }

	internal RenderPipelineSettings get_currentPlatformRenderPipelineSettings() { }

	internal static bool get_currentSystemSupportsRayTracing() { }

	public DebugDisplaySettings get_debugDisplaySettings() { }

	internal DiffusionProfileSettings get_defaultDiffusionProfile() { }

	internal HDRenderPipelineRuntimeResources get_defaultResources() { }

	public virtual RenderPipelineGlobalSettings get_defaultSettings() { }

	private ComputeShader get_deferredComputeShader() { }

	private Shader get_deferredTilePixelShader() { }

	internal HDGpuLightsBuilder get_gpuLightList() { }

	internal static bool get_isReady() { }

	private ComputeShader get_m_ClearBuffer2DCS() { }

	private ComputeShader get_m_LensFlareMergeOcclusionDataDrivenCS() { }

	private ComputeShader get_m_ScreenSpaceReflectionsCS() { }

	internal static bool get_pipelineSupportsRayTracing() { }

	internal static bool get_pipelineSupportsScreenSpaceShadows() { }

	private Vector2Int get_postProcessViewportSize() { }

	public bool get_rayTracingSupported() { }

	[CompilerGenerated]
	internal bool get_reflectionProbeBaking() { }

	[CompilerGenerated]
	private ResolutionGroup get_resGroup() { }

	private Shader get_screenSpaceShadowsShader() { }

	internal bool get_showCascade() { }

	internal SkyManager get_skyManager() { }

	private AccelerationStructureSize GetAccelerationStructureSize(HDCamera hdCamera) { }

	private Vector4 GetBloomThresholdParams() { }

	internal BlueNoise GetBlueNoiseManager() { }

	private TVolumetricCloudsCameraType GetCameraType(HDCamera hdCamera) { }

	private CloudModelData GetCloudModelData(VolumetricClouds settings) { }

	private static Vector3 GetColorBalanceCoeffs(float temperature, float tint) { }

	private Color GetColorBufferClearColor(HDCamera hdCamera) { }

	internal GraphicsFormat GetColorBufferFormat() { }

	private void GetContactShadowMask(HDAdditionalLightData hdAdditionalLightData, BoolScalableSetting contactShadowEnabled, HDCamera hdCamera, bool isRasterization, ref int contactShadowMask, ref float rayTracingShadowFlag) { }

	internal int GetCookieAtlasMipCount() { }

	internal int GetCurrentShadowCount() { }

	private GraphicsFormat GetCustomBufferFormat() { }

	private HableCurve GetCustomToneMapCurve() { }

	private ComputeBuffer GetDebugImageHistogramBuffer() { }

	internal int GetDecalAtlasMipCount() { }

	private Material GetDeferredLightingMaterial(bool outputSplitLighting, bool shadowMask, bool debugDisplayEnabled) { }

	private int GetDeferredLightingMaterialIndex(int outputSplitLighting, int shadowMask, int debugDisplay) { }

	internal HDDiffuseDenoiser GetDiffuseDenoiser() { }

	internal HDDiffuseShadowDenoiser GetDiffuseShadowDenoiser() { }

	private static int GetDoFDilationPassCount(in DepthOfFieldParameters dofParameters, in float dofScale, in float nearMaxBlur) { }

	private static float GetDoFResolutionMaxMip(in DepthOfFieldParameters dofParameters) { }

	private static void GetDoFResolutionScale(in DepthOfFieldParameters dofParameters, out float scale, out float resolutionScale) { }

	internal bool GetEnvLightData(CommandBuffer cmd, HDCamera hdCamera, in ProcessedProbeData processedProbe, ref EnvLightData envLightData, out int fetchIndex, out Vector4 scaleOffset, out Matrix4x4 vp) { }

	private void GetEnvLightVolumeDataAndBound(HDProbe probe, LightVolumeType lightVolumeType, Matrix4x4 worldToView, int viewIndex) { }

	private RTHandle GetExposureDebugData() { }

	internal RTHandle GetExposureTexture(HDCamera camera) { }

	internal RTHandle GetExposureTextureHandle(RTHandle rt) { }

	private static bool GetFeatureVariantsEnabled(FrameSettings frameSettings) { }

	internal static void GetFFTKernels(ComputeShader fourierTransformCS, WaterSimulationResolution resolution, out int rowKernel, out int columnKernel) { }

	private HDAdditionalLightData GetHDAdditionalLightData(Light light) { }

	private static void GetHDROutputParameters(HDRDisplayInformation hdrDisplayInformation, ColorGamut hdrDisplayColorGamut, Tonemapping tonemappingComponent, out Vector4 hdrOutputParameters1, out Vector4 hdrOutputParameters2) { }

	private static void GetHexagonalClosePackedSpheres7(Vector2[] coords) { }

	private ComputeBuffer GetHistogramBuffer() { }

	private IndirectDiffuseMode GetIndirectDiffuseMode(HDCamera hdCamera) { }

	private static float GetLensFlareLightAttenuation(Light light, Camera cam, Vector3 wo) { }

	internal static Vector3 GetLightColor(VisibleLight light) { }

	private int GetLutSize() { }

	public Light GetMainLight() { }

	internal bool GetMaterialDirtiness(HDCamera hdCamera) { }

	internal int GetMaxScreenSpaceShadows() { }

	internal Material GetMSAAColorResolveMaterial() { }

	private static void GetNeighbourOffsets(ref Vector4[] neighbourOffsets) { }

	private static int GetNumTileBigTileX(HDCamera hdCamera) { }

	private static int GetNumTileBigTileY(HDCamera hdCamera) { }

	private static int GetNumTileClusteredX(HDCamera hdCamera) { }

	private static int GetNumTileClusteredY(HDCamera hdCamera) { }

	private static int GetNumTileFtplX(HDCamera hdCamera) { }

	private static int GetNumTileFtplY(HDCamera hdCamera) { }

	internal static float GetPixelSpreadAngle(float fov, int width, int height) { }

	internal static float GetPixelSpreadTangent(float fov, int width, int height) { }

	private TextureHandle GetPostprocessOutputHandle(HDCamera camera, RenderGraph renderGraph, string name, bool useMipMap = false) { }

	private TextureHandle GetPostprocessOutputHandle(RenderGraph renderGraph, string name, bool dynamicResolution, GraphicsFormat colorFormat, bool useMipMap) { }

	private TextureHandle GetPostprocessOutputHandle(RenderGraph renderGraph, string name, GraphicsFormat colorFormat, bool useMipMap = false) { }

	private GraphicsFormat GetPostprocessTextureFormat(HDCamera camera) { }

	private TextureHandle GetPostprocessUpsampledOutputHandle(HDCamera camera, RenderGraph renderGraph, string name) { }

	private Texture2D GetPresetCloudMapTexture() { }

	private void GetPresetCloudMapValues(CloudPresets preset, out CloudModelData cloudModelData) { }

	private RTHandle GetPreviousExposureTexture(HDCamera camera) { }

	public uint GetRaysPerFrame(RayCountValues rayValues) { }

	internal bool GetRayTracingClusterState() { }

	internal bool GetRayTracingState() { }

	internal HDReflectionDenoiser GetReflectionDenoiser() { }

	internal int GetReflectionProbeArraySize() { }

	internal int GetReflectionProbeMipCount() { }

	private ReflectionsMode GetReflectionsMode(HDCamera hdCamera) { }

	internal ShaderVariablesGlobal GetShaderVariablesGlobalCB() { }

	private static void GetShadowChannelMask(int shadowSlot, ScreenSpaceShadowType shadowType, ref Vector4 outputMask) { }

	private LightVolumeType GetSortedLightVolumeType(int sortIndex) { }

	private ProcessedProbeData GetSortedProcessedProbe(int sortIndex) { }

	internal Vector2 GetSSGILowResPercentage(HDCamera hdCamera) { }

	internal HDTemporalFilter GetTemporalFilter() { }

	internal bool GetTransformDirtiness(HDCamera hdCamera) { }

	private UberPostFeatureFlags GetUberFeatureFlags(HDCamera camera, bool isSceneView) { }

	private TextureDesc GetVolumetricCloudsIntermediateCubeTextureDesc() { }

	private TextureDesc GetVolumetricCloudsIntermediateDepthBufferDesc() { }

	private TextureDesc GetVolumetricCloudsIntermediateLightingBufferDesc() { }

	internal static Matrix4x4 GetWorldToViewMatrix(HDCamera hdCamera, int viewIndex) { }

	private bool GrabCoCHistory(HDCamera camera, out RTHandle previous, out RTHandle next, bool useMips = false) { }

	private void GrabExposureRequiredTextures(HDCamera camera, out RTHandle prevExposure, out RTHandle nextExposure) { }

	private bool GrabPostProcessHistoryTextures(HDCamera camera, HDCameraFrameHistoryType historyType, string name, GraphicsFormat format, out RTHandle previous, out RTHandle next, bool useMips = false) { }

	private bool GrabTemporalAntialiasingHistoryTextures(HDCamera camera, out RTHandle previous, out RTHandle next, bool postDoF = false) { }

	private bool GrabVelocityMagnitudeHistoryTextures(HDCamera camera, out RTHandle previous, out RTHandle next) { }

	private bool HasLightToCull() { }

	private static bool HasVolumetricClouds(HDCamera hdCamera, in VolumetricClouds settings) { }

	private static bool HasVolumetricClouds(HDCamera hdCamera) { }

	private bool HasVolumetricCloudsShadows(HDCamera hdCamera, in VolumetricClouds settings) { }

	private bool HasVolumetricCloudsShadows(HDCamera hdCamera) { }

	internal bool HasVolumetricCloudsShadows_IgnoreSun(HDCamera hdCamera, in VolumetricClouds settings) { }

	internal bool HasVolumetricCloudsShadows_IgnoreSun(HDCamera hdCamera) { }

	public static bool HDRDataDetectedProperly() { }

	private static ColorGamut HDRDisplayColorGamutForCamera(HDCamera camera) { }

	private static HDRDisplayInformation HDRDisplayInformationForCamera(HDCamera camera) { }

	private static bool HDROutputActiveForCameraType(HDCamera camera) { }

	internal static bool HDROutputForAnyDisplayIsActive() { }

	internal static bool HDROutputForMainDisplayIsActive() { }

	private static bool HDROutputIsActive(HDCamera camera) { }

	private static RTHandle IndirectDiffuseHistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private void InitializeCPUWaterSimulation() { }

	private void InitializeDebug() { }

	private void InitializeGlobalResources(ScriptableRenderContext renderContext) { }

	private void InitializeInstancingData() { }

	private void InitializeLightLoop(IBLFilterBSDF[] iBLFilterBSDFArray) { }

	private void InitializePostProcess() { }

	private void InitializePrepass(HDRenderPipelineAsset hdAsset) { }

	private void InitializeRenderStateBlocks() { }

	private void InitializeScreenSpaceShadows() { }

	private void InitializeSubsurfaceScattering() { }

	private void InitializeSubsurfaceScatteringRT() { }

	private void InitializeVolumetricClouds() { }

	private void InitializeVolumetricCloudsAmbientProbe() { }

	private void InitializeVolumetricCloudsMap() { }

	private void InitializeVolumetricCloudsShadows() { }

	private void InitializeVolumetricLighting() { }

	private void InitializeWaterSystem() { }

	private void InitPathTracing() { }

	private void InitRayTracedIndirectDiffuse() { }

	private void InitRayTracedReflections() { }

	private void InitRayTracingAmbientOcclusion() { }

	private void InitRaytracingDeferred() { }

	internal void InitRayTracingManager() { }

	private void InitRecursiveRenderer() { }

	private void InitScreenSpaceGlobalIllumination() { }

	private void InitShadowSystem(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources) { }

	internal void InternalRender(ScriptableRenderContext renderContext, List<Camera> cameras) { }

	private static bool IsAlphaTestedMaterial(Material currentMaterial) { }

	private bool IsAmbientOcclusionActive(HDCamera camera, ScreenSpaceAmbientOcclusion settings) { }

	private bool IsAPVEnabled() { }

	internal static bool IsBakedShadowMaskLight(Light light) { }

	public override bool IsCloudBackgroundUsable() { }

	private bool IsDynamicResUpscaleTargetEnabled() { }

	private bool IsExposureFixed(HDCamera camera) { }

	public bool IsFrameCompleted(HDCamera hdCamera) { }

	private bool IsSkySamplingEnabled(HDCamera hdCamera) { }

	private bool IsSupportedPlatformAndDevice(out GraphicsDeviceType unsupportedGraphicDevice) { }

	private static bool IsTransparentMaterial(Material currentMaterial) { }

	private static bool IsValidRayTracedMaterial(Material currentMaterial) { }

	public override bool IsVolumetricCloudUsable() { }

	private static uint LayerFromRTASDebugView(RTASDebugView debugView, HDCamera hdCamera) { }

	private void LensFlareComputeOcclusionDataDrivenPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle sunOcclusionTexture, bool taaEnabled) { }

	private TextureHandle LensFlareDataDrivenPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source, TextureHandle depthBuffer, TextureHandle sunOcclusionTexture, bool taaEnabled) { }

	private void LensFlareMergeOcclusionDataDrivenPass(RenderGraph renderGraph, HDCamera hdCamera, bool taaEnabled) { }

	private void LightLoopAllocResolutionDependentBuffers(HDCamera hdCamera, int width, int height) { }

	private void LightLoopNewFrame(CommandBuffer cmd, HDCamera hdCamera) { }

	private void LightLoopNewRender() { }

	private void LightLoopReleaseResolutionDependentBuffers() { }

	private void LightLoopUpdateCullingParameters(ref ScriptableCullingParameters cullingParams, HDCamera hdCamera) { }

	private static float4 LoadDisplacementData(NativeArray<float4> displacementBuffer, int2 coord, int bandIndex, int simResolution) { }

	private TextureHandle MotionBlurPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthTexture, TextureHandle motionVectors, TextureHandle source) { }

	private bool NeedClearColorBuffer(HDCamera hdCamera) { }

	private bool NeedClearGBuffer(HDCamera hdCamera) { }

	private bool NeedColorPickerDebug(DebugDisplaySettings debugSettings) { }

	private bool NeedExposureDebugMode(DebugDisplaySettings debugSettings) { }

	private bool NeedHDRDebugMode(DebugDisplaySettings debugSettings) { }

	private static bool NeedMotionVectorForTransparent(FrameSettings frameSettings) { }

	private bool NeedsFullScreenDebugMode() { }

	private static bool NeedTemporarySubsurfaceBuffer() { }

	private static int NumLightIndicesPerClusteredTile() { }

	internal static Vector2 OrientationToDirection(float orientation) { }

	private static void OverrideCullingForRayTracing(HDCamera hdCamera, Camera camera, ref ScriptableCullingParameters cullingParams) { }

	private uint PackFogVolumeSortKey(LocalVolumetricFog fog, int index) { }

	private static uint PackProbeKey(float logVolume, LightVolumeType lightVolumeType, uint listType, int probeIndex) { }

	private TextureHandle PaniniProjectionPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	private static RTHandle PathTracingHistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	internal static bool PipelineSupportsRayTracing(RenderPipelineSettings rpSetting) { }

	private bool PostProcessEnableAlpha(HDCamera camera) { }

	private void PrepareAlphaScaleParameters(UberPostPassData data, HDCamera camera) { }

	private bool PrepareAndCullCamera(Camera camera, XRPass xrPass, bool cameraRequestedDynamicRes, List<RenderRequest> renderRequests, ScriptableRenderContext renderContext, out RenderRequest renderRequest, CubemapFace cubemapFace = -1) { }

	private void PrepareBloomData(RenderGraph renderGraph, in RenderGraphBuilder builder, BloomData passData, HDCamera camera, TextureHandle source) { }

	private void PrepareBuildGPULightListPassData(RenderGraph renderGraph, RenderGraphBuilder builder, HDCamera hdCamera, TileAndClusterData tileAndClusterData, ref ShaderVariablesLightList constantBuffer, int totalLightCount, TextureHandle depthStencilBuffer, TextureHandle stencilBufferCopy, GBufferOutput gBuffer, BuildGPULightListPassData passData) { }

	private void PrepareChromaticAberrationParameters(UberPostPassData data, UberPostFeatureFlags flags) { }

	private CloudMapGenerationParameters PrepareCloudMapGenerationParameters(in VolumetricClouds settings) { }

	internal void PrepareColorGradingParameters(ColorGradingPassData passData, HDCamera hdCamera) { }

	private void PrepareCommonForwardPassData(RenderGraph renderGraph, RenderGraphBuilder builder, ForwardPassData data, bool opaque, FrameSettings frameSettings, RendererListDesc rendererListDesc, in BuildGPULightListOutput lightLists, ShadowResult shadowResult) { }

	private static void PrepareCoordinates(float2 uv, int resolution, out int2 tapCoord, out float2 fract) { }

	private void PrepareCustomLutData(in VolumetricClouds clouds) { }

	private DepthOfFieldParameters PrepareDoFParameters(HDCamera hdCamera) { }

	private void PrepareExposureCurveData(out float min, out float max) { }

	private void PrepareExposurePassData(RenderGraph renderGraph, RenderGraphBuilder builder, HDCamera hdCamera, TextureHandle source, DynamicExposureData passData) { }

	private RendererListDesc PrepareForwardOpaqueRendererList(CullingResults cullResults, HDCamera hdCamera) { }

	private RendererListDesc PrepareForwardTransparentRendererList(CullingResults cullResults, HDCamera hdCamera, bool preRefraction) { }

	private void PrepareGPULightdata(CommandBuffer cmd, HDCamera hdCamera, CullingResults cullResults) { }

	private void PrepareGPUProbeData(CommandBuffer cmd, HDCamera hdCamera, CullingResults cullResults, HDProbeCullingResults hdProbeCullingResults, int processedLightCount) { }

	private DeferredLightingRTParameters PrepareIndirectDiffuseDeferredLightingRTParameters(HDCamera hdCamera, bool fullResolution) { }

	private void PrepareLensDistortionParameters(UberPostPassData data, UberPostFeatureFlags flags) { }

	private LensFlareParameters PrepareLensFlareParameters(HDCamera camera) { }

	private bool PrepareLightsForGPU(CommandBuffer cmd, HDCamera hdCamera, CullingResults cullResults, HDProbeCullingResults hdProbeCullingResults, DebugDisplaySettings debugDisplaySettings, AOVRequestData aovRequest) { }

	private void PrepareMotionBlurPassData(RenderGraph renderGraph, in RenderGraphBuilder builder, MotionBlurData data, HDCamera hdCamera, TextureHandle source, TextureHandle motionVectors, TextureHandle depthTexture) { }

	public void PrepareNewSubFrame() { }

	private DeferredLightingRTParameters PrepareReflectionDeferredLightingRTParameters(HDCamera hdCamera, bool fullResolution, bool transparent) { }

	private RenderAOParameters PrepareRenderAOParameters(HDCamera camera, Vector2 historySize, in PackedMipChainInfo depthMipInfo) { }

	private SendGeometryGraphcisBuffersParameters PrepareSendGeometryBuffersParameters(HDCamera hdCamera) { }

	private void PrepareTAAPassData(RenderGraph renderGraph, RenderGraphBuilder builder, TemporalAntiAliasingData passData, HDCamera camera, TextureHandle depthBuffer, TextureHandle motionVectors, TextureHandle depthBufferMipChain, TextureHandle sourceTexture, TextureHandle stencilTexture, bool postDoF, string outputName) { }

	private void PrepareUberBloomParameters(UberPostPassData data, HDCamera camera) { }

	private void PrepareVignetteParameters(UberPostPassData data, UberPostFeatureFlags flags) { }

	private void PrepareVisibleLocalVolumetricFogList(HDCamera hdCamera, CommandBuffer cmd) { }

	private VolumetricCloudsParameters_Accumulation PrepareVolumetricCloudsParameters_Accumulation(HDCamera hdCamera, VolumetricClouds settings, TVolumetricCloudsCameraType cameraType, bool historyValidity, float downscaling) { }

	private VolumetricCloudsParameters_FullResolution PrepareVolumetricCloudsParameters_FullResolution(HDCamera hdCamera, int width, int height, int viewCount, bool exposureControl, VolumetricClouds settings, TVolumetricCloudsCameraType cameraType) { }

	private VolumetricCloudsParameters_LowResolution PrepareVolumetricCloudsParameters_LowResolution(HDCamera hdCamera, int width, int height, int viewCount, bool exposureControl, VolumetricClouds settings, TVolumetricCloudsCameraType cameraType) { }

	private VolumetricCloudsShadowsParameters PrepareVolumetricCloudsShadowsParameters(HDCamera hdCamera, VolumetricClouds settings) { }

	private void PrepareVolumetricCloudsSkyHighPassData(RenderGraph renderGraph, RenderGraphBuilder builder, HDCamera hdCamera, int width, int height, Matrix4x4[] pixelCoordToViewDir, CubemapFace cubemapFace, VolumetricClouds settings, ComputeBuffer ambientProbeBuffer, TextureHandle output, VolumetricCloudsSkyHighPassData data) { }

	private void PrepareVolumetricCloudsSkyLowPassData(RenderGraph renderGraph, RenderGraphBuilder builder, HDCamera hdCamera, int width, int height, Matrix4x4[] pixelCoordToViewDir, CubemapFace cubemapFace, VolumetricClouds settings, ComputeBuffer ambientProbeBuffer, VolumetricCloudsSkyLowPassData data) { }

	private WaterRenderingDeferredParameters PrepareWaterRenderingDeferredParameters(HDCamera hdCamera) { }

	private WaterRenderingParameters PrepareWaterRenderingParameters(HDCamera hdCamera, WaterRendering settings, WaterSurface currentWater, int surfaceIndex, bool insideUnderWaterVolume) { }

	internal static void PreprocessProbeData(ref ProcessedProbeData processedData, HDProbe probe, HDCamera hdCamera) { }

	internal static void PreprocessReflectionProbeData(ref ProcessedProbeData processedData, VisibleReflectionProbe probe, HDCamera hdCamera) { }

	private void PreprocessVisibleLights(CommandBuffer cmd, HDCamera hdCamera, in CullingResults cullResults, DebugDisplaySettings debugDisplaySettings, in AOVRequestData aovRequest) { }

	private int PreprocessVisibleProbes(HDCamera hdCamera, CullingResults cullResults, HDProbeCullingResults hdProbeCullingResults, in AOVRequestData aovRequest) { }

	private void PreRenderSky(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, TextureHandle normalbuffer) { }

	private void PreRenderVolumetricCloudMap(RenderGraph renderGraph, HDCamera hdCamera, in VolumetricClouds settings) { }

	private void PreRenderVolumetricClouds(RenderGraph renderGraph, HDCamera hdCamera) { }

	private void PropagateFrustumDataToGPU(HDCamera hdCamera) { }

	private void PropagateIndirectDiffuseHistoryValidity0(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	private void PropagateIndirectDiffuseHistoryValidity1(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	private void PropagateIndirectDiffuseHistoryValidityCombined(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	private void PropagateRayTracedAmbientOcclusionHistoryValidity(HDCamera hdCamera) { }

	private void PropagateRayTracedReflectionsHistoryValidity(HDCamera hdCamera, bool fullResolution, bool rayTraced) { }

	private void PropagateScreenSpaceShadowData() { }

	private void PropagateVolumetricCloudsHistoryValidity(HDCamera hdCamera, bool localClouds) { }

	private void PushCameraGlobalMipBiasPass(RenderGraph renderGraph, HDCamera hdCamera, float mipBias) { }

	private TextureHandle PushColorPickerDebugTexture(RenderGraph renderGraph, TextureHandle input) { }

	internal void PushFullScreenDebugTexture(RenderGraph renderGraph, TextureHandle input, FullScreenDebugMode debugMode, GraphicsFormat colorFormat = 48, bool xrTexture = true) { }

	internal void PushFullScreenDebugTexture(RenderGraph renderGraph, TextureHandle input, Vector2 scales, FullScreenDebugMode debugMode, GraphicsFormat colorFormat = 48, bool xrTexture = true) { }

	private void PushFullScreenDebugTexture(RenderGraph renderGraph, TextureHandle input, GraphicsFormat rtFormat = 48, int mipIndex = -1, bool xrTexture = true) { }

	private void PushFullScreenDebugTexture(RenderGraph renderGraph, TextureHandle input, bool useCustomScaleBias, Vector2 customScales, GraphicsFormat rtFormat = 48, int mipIndex = -1, bool xrTexture = true) { }

	private void PushFullScreenDebugTextureMip(RenderGraph renderGraph, TextureHandle input, int lodCount, Vector4 scaleBias, FullScreenDebugMode debugMode, GraphicsFormat colorFormat = 48) { }

	private void PushFullScreenExposureDebugTexture(RenderGraph renderGraph, TextureHandle input, GraphicsFormat colorFormat = 48) { }

	private void PushFullScreenHDRDebugTexture(RenderGraph renderGraph, TextureHandle input, GraphicsFormat colorFormat = 48) { }

	private void PushFullScreenLightingDebugTexture(RenderGraph renderGraph, TextureHandle input, GraphicsFormat colorFormat = 48) { }

	private void PushGlobalCameraParams(RenderGraph renderGraph, HDCamera hdCamera) { }

	private void PushLightDataGlobalParams(CommandBuffer cmd) { }

	private void PushShadowGlobalParams(CommandBuffer cmd) { }

	private TextureHandle QualityRTGI(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, TextureHandle normalBuffer, TextureHandle rayCountTexture) { }

	private TextureHandle QualityRTR(RenderGraph renderGraph, HDCamera hdCamera, ScreenSpaceReflection settings, TextureHandle depthPyramid, TextureHandle stencilBuffer, TextureHandle normalBuffer, TextureHandle clearCoatTexture, TextureHandle rayCountTexture, bool transparent) { }

	private static void RayMarchGBuffer(CommandBuffer cmd, in DeferredLightingRTRPassData data, int texWidth, int texHeight) { }

	internal bool RayTracedContactShadowsRequired() { }

	internal int RayTracingFrameIndex(HDCamera hdCamera, int targetFrameCount = 8) { }

	internal static int RayTracingFrameIndex(HDCamera hdCamera) { }

	internal bool RayTracingHalfResAllowed() { }

	internal bool RayTracingLightClusterRequired(HDCamera hdCamera) { }

	private TextureHandle RaytracingRecursiveRender(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthPyramid, TextureHandle flagMask, TextureHandle rayCountTexture) { }

	private static DBufferOutput ReadDBuffer(DBufferOutput dBufferOutput, RenderGraphBuilder builder) { }

	private static GBufferOutput ReadGBuffer(GBufferOutput gBufferOutput, RenderGraphBuilder builder) { }

	private static LightingBuffers ReadLightingBuffers(in LightingBuffers buffers, RenderGraphBuilder builder) { }

	private void RecordRenderGraph(RenderRequest renderRequest, AOVRequestData aovRequest, List<RTHandle> aovBuffers, List<RTHandle> aovCustomPassBuffers, ScriptableRenderContext renderContext, CommandBuffer commandBuffer) { }

	private static RTHandle ReflectionHistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private void RegisterRetrieveOfProbeVolumeExtraDataAction() { }

	internal static void ReinitializeVolumetricBufferParams(HDCamera hdCamera) { }

	private void ReleaseCPUWaterSimulation() { }

	private void ReleasePathTracing() { }

	public void ReleasePersistentShadowAtlases() { }

	private void ReleasePostDoFTAAHistoryTextures(HDCamera camera) { }

	private void ReleaseRayTracedIndirectDiffuse() { }

	private void ReleaseRayTracingDeferred() { }

	internal void ReleaseRayTracingManager() { }

	private void ReleaseScreenSpaceShadows() { }

	private void ReleaseVolumetricClouds() { }

	private void ReleaseVolumetricCloudsAmbientProbe() { }

	private void ReleaseVolumetricCloudsMap() { }

	private void ReleaseVolumetricCloudsShadows() { }

	private void ReleaseWaterSystem() { }

	internal static Color RemapScatteringColor(Color scatteringColor) { }

	[CompilerGenerated]
	public static void remove_PreRenderDecal(Action<RenderGraphContext, TextureHandle> value) { }

	[CompilerGenerated]
	public static void remove_PreUIOverlay(Action<RenderGraphContext, Camera> value) { }

	protected virtual void Render(ScriptableRenderContext renderContext, Camera[] cameras) { }

	protected virtual void Render(ScriptableRenderContext renderContext, List<Camera> cameras) { }

	private void RenderAccumulation(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle inputTexture, TextureHandle outputTexture, List<Tuple`2<TextureHandle, HDCameraFrameHistoryType>> AOVs, bool needExposure) { }

	private void RenderAccumulation(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle inputTexture, TextureHandle outputTexture, HDCameraFrameHistoryType historyType, Vector4 frameWeights, bool needExposure) { }

	private TextureHandle RenderAfterPostProcessObjects(RenderGraph renderGraph, HDCamera hdCamera, PathTracing pathTracing, CullingResults cullResults, in PrepassOutput prepassOutput) { }

	private TextureHandle RenderAmbientOcclusion(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle motionVectors, TextureHandle historyValidityBuffer, in PackedMipChainInfo depthMipInfo, ShaderVariablesRaytracing shaderVariablesRaytracing, TextureHandle rayCountTexture) { }

	private TextureHandle RenderAO(RenderGraph renderGraph, in RenderAOParameters parameters, TextureHandle depthPyramid, TextureHandle normalBuffer) { }

	private void RenderAreaScreenSpaceShadow(RenderGraph renderGraph, HDCamera hdCamera, in LightData lightData, HDAdditionalLightData additionalLightData, int lightIndex, PrepassOutput prepassOutput, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorsBuffer, TextureHandle rayCountTexture, TextureHandle screenSpaceShadowArray) { }

	private void RenderAtlasDebugOverlay(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, Texture atlas, int slice, int mipLevel, bool applyExposure, string passName, HDProfileId profileID) { }

	private void RenderCameraMotionVectors(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle motionVectorsBuffer) { }

	private static void RenderComputeAsPixelDeferredLighting(DeferredLightingPassData data, RenderTargetIdentifier[] colorBuffers, CommandBuffer cmd) { }

	private static void RenderComputeAsPixelDeferredLighting(DeferredLightingPassData data, RenderTargetIdentifier[] colorBuffers, Material deferredMat, bool outputSplitLighting, CommandBuffer cmd) { }

	private static void RenderComputeDeferredLighting(DeferredLightingPassData data, RenderTargetIdentifier[] colorBuffers, CommandBuffer cmd) { }

	private TextureHandle RenderContactShadows(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthTexture, in BuildGPULightListOutput lightLists, int firstMipOffsetY) { }

	private bool RenderCustomPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, in PrepassOutput prepassOutput, CullingResults cullingResults, CullingResults cameraCullingResults, CustomPassInjectionPoint injectionPoint, AOVRequestData aovRequest, List<RTHandle> aovCustomPassBuffers) { }

	private void RenderDBuffer(RenderGraph renderGraph, HDCamera hdCamera, ref PrepassOutput output, CullingResults cullingResults) { }

	private TextureHandle RenderDebug(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer, TextureHandle depthPyramidTexture, TextureHandle colorPickerDebugTexture, TextureHandle rayCountTexture, TextureHandle xyBufferMapping, in BuildGPULightListOutput lightLists, in ShadowResult shadowResult, CullingResults cullResults, GraphicsFormat colorFormat) { }

	private void RenderDebugOverlays(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, TextureHandle depthPyramidTexture, TextureHandle rayCountTexture, in BuildGPULightListOutput lightLists, in ShadowResult shadowResult, HDCamera hdCamera) { }

	private TextureHandle RenderDebugViewMaterial(RenderGraph renderGraph, CullingResults cull, HDCamera hdCamera, BuildGPULightListOutput lightLists, DBufferOutput dbuffer, GBufferOutput gbuffer, TextureHandle depthBuffer, TextureHandle vtFeedbackBuffer) { }

	private void RenderDecalOverlay(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, HDCamera hdCamera) { }

	private LightingOutput RenderDeferredLighting(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthStencilBuffer, TextureHandle depthPyramidTexture, in LightingBuffers lightingBuffers, in GBufferOutput gbuffer, in ShadowResult shadowResult, in BuildGPULightListOutput lightLists) { }

	private void RenderDenoisePass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle outputTexture) { }

	private bool RenderDepthPrepass(RenderGraph renderGraph, CullingResults cull, HDCamera hdCamera, ref PrepassOutput output) { }

	private void RenderDirectionalLightScreenSpaceShadow(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorsBuffer, TextureHandle historyValidityBuffer, TextureHandle rayCountTexture, TextureHandle screenSpaceShadowArray) { }

	private void RenderDistortion(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthStencilBuffer, TextureHandle colorPyramidBuffer, TextureHandle distortionBuffer, RendererListHandle distortionRendererList) { }

	private TextureHandle RenderExposureDebug(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void RenderForwardError(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthStencilBuffer, CullingResults cullResults) { }

	private void RenderForwardOpaque(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, in LightingBuffers lightingBuffers, in BuildGPULightListOutput lightLists, in PrepassOutput prepassOutput, TextureHandle vtFeedbackBuffer, ShadowResult shadowResult, CullingResults cullResults) { }

	internal static void RenderForwardRendererList(FrameSettings frameSettings, RendererList rendererList, bool opaque, ScriptableRenderContext renderContext, CommandBuffer cmd) { }

	private void RenderForwardTransparent(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle normalBuffer, in PrepassOutput prepassOutput, TextureHandle vtFeedbackBuffer, TextureHandle volumetricLighting, TextureHandle ssrLighting, Nullable<TextureHandle> colorPyramid, in BuildGPULightListOutput lightLists, in ShadowResult shadowResult, CullingResults cullResults, bool preRefractionPass) { }

	private void RenderFullScreenDebug(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, CullingResults cull, HDCamera hdCamera) { }

	private void RenderGBuffer(RenderGraph renderGraph, TextureHandle sssBuffer, TextureHandle vtFeedbackBuffer, ref PrepassOutput prepassOutput, CullingResults cull, HDCamera hdCamera) { }

	private void RenderGizmos(RenderGraph renderGraph, HDCamera hdCamera, GizmoSubset gizmoSubset) { }

	private TextureHandle RenderHDRDebug(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle xyBuff) { }

	private TextureHandle RenderIndirectDiffusePerformance(RenderGraph renderGraph, HDCamera hdCamera, in PrepassOutput prepassOutput, TextureHandle historyValidationTexture, TextureHandle rayCountTexture, Texture skyTexture, ShaderVariablesRaytracing shaderVariablesRaytracing) { }

	private TextureHandle RenderIndirectDiffuseQuality(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, TextureHandle normalBuffer, TextureHandle motionVectors, TextureHandle historyValidationTexture, TextureHandle rayCountTexture, Texture skyTexture, ShaderVariablesRaytracing shaderVariablesRaytracing) { }

	private bool RenderLightScreenSpaceShadows(RenderGraph renderGraph, HDCamera hdCamera, PrepassOutput prepassOutput, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorsBuffer, TextureHandle historyValidityBuffer, TextureHandle rayCountTexture, TextureHandle screenSpaceShadowArray) { }

	private void RenderLightVolumes(RenderGraph renderGraph, TextureHandle destination, TextureHandle depthBuffer, CullingResults cullResults, HDCamera hdCamera) { }

	private TextureHandle RenderLowResTransparent(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle downsampledDepth, CullingResults cullingResults, RendererListHandle rendererList) { }

	private void RenderMonitorsOverlay(RenderGraph renderGraph, TextureHandle colorBuffer, HDCamera hdCamera) { }

	private void RenderObjectsMotionVectors(RenderGraph renderGraph, CullingResults cull, HDCamera hdCamera, in PrepassOutput output) { }

	private TextureHandle RenderPathTracing(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer) { }

	private void RenderPathTracingFrame(RenderGraph renderGraph, HDCamera hdCamera, in CameraData cameraData, TextureHandle pathTracingBuffer, TextureHandle albedo, TextureHandle normal, TextureHandle motionVector) { }

	private static void RenderPixelDeferredLighting(DeferredLightingPassData data, RenderTargetIdentifier[] colorBuffers, CommandBuffer cmd) { }

	private TextureHandle RenderPostProcess(RenderGraph renderGraph, in PrepassOutput prepassOutput, TextureHandle inputColor, TextureHandle backBuffer, TextureHandle uiBuffer, TextureHandle afterPostProcessBuffer, TextureHandle sunOcclusionTexture, CullingResults cullResults, HDCamera hdCamera, CubemapFace cubemapFace, bool postProcessIsFinalPass) { }

	private PrepassOutput RenderPrepass(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle sssBuffer, TextureHandle vtFeedbackBuffer, CullingResults cullingResults, CullingResults customPassCullingResults, HDCamera hdCamera, AOVRequestData aovRequest, List<RTHandle> aovBuffers) { }

	private void RenderPunctualScreenSpaceShadow(RenderGraph renderGraph, HDCamera hdCamera, in LightData lightData, HDAdditionalLightData additionalLightData, int lightIndex, PrepassOutput prepassOutput, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorsBuffer, TextureHandle historyValidityBuffer, TextureHandle rayCountTexture, TextureHandle screenSpaceShadowArray) { }

	private void RenderRayCountOverlay(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer, TextureHandle rayCountTexture) { }

	private void RenderRayTracedDirectionalScreenSpaceShadow(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVetorsBuffer, TextureHandle historyValidityBuffer, TextureHandle rayCountTexture, TextureHandle screenSpaceShadowArray) { }

	private TextureHandle RenderRayTracedIndirectDiffuse(RenderGraph renderGraph, HDCamera hdCamera, in PrepassOutput prepassOutput, TextureHandle historyValidationTexture, Texture skyTexture, TextureHandle rayCountTexture, ShaderVariablesRaytracing shaderVariablesRaytracing) { }

	private TextureHandle RenderRayTracedReflections(RenderGraph renderGraph, HDCamera hdCamera, in PrepassOutput prepassOutput, TextureHandle clearCoatTexture, Texture skyTexture, TextureHandle rayCountTexture, ShaderVariablesRaytracing shaderVariablesRaytracing, bool transparent) { }

	private void RenderRayTracingDepthPrepass(RenderGraph renderGraph, CullingResults cull, HDCamera hdCamera, TextureHandle depthBuffer) { }

	private TextureHandle RenderRayTracingFlagMask(RenderGraph renderGraph, CullingResults cull, HDCamera hdCamera, TextureHandle depthBuffer) { }

	private TextureHandle RenderReflectionsPerformance(RenderGraph renderGraph, HDCamera hdCamera, in PrepassOutput prepassOutput, TextureHandle rayCountTexture, TextureHandle clearCoatTexture, Texture skyTexture, ShaderVariablesRaytracing shaderVariablesRaytracing, bool transparent) { }

	private TextureHandle RenderReflectionsQuality(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthPyramid, TextureHandle stencilBuffer, TextureHandle normalBuffer, TextureHandle motionVectors, TextureHandle rayCountTexture, TextureHandle clearCoatTexture, Texture skyTexture, ShaderVariablesRaytracing shaderVariablesRaytracing, bool transparent) { }

	private TextureHandle RenderRTAO(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectors, TextureHandle historyValidationBuffer, TextureHandle rayCountTexture, in ShaderVariablesRaytracing shaderVariablesRaytracing) { }

	private TextureHandle RenderScreenSpaceIndirectDiffuse(HDCamera hdCamera, in PrepassOutput prepassOutput, TextureHandle rayCountTexture, TextureHandle historyValidationTexture, ComputeBufferHandle lightList) { }

	private void RenderScreenSpaceOverlayUI(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer) { }

	private TextureHandle RenderScreenSpaceShadows(RenderGraph renderGraph, HDCamera hdCamera, PrepassOutput prepassOutput, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle motionVectorsBuffer, TextureHandle historyValidityBuffer, TextureHandle rayCountTexture) { }

	internal ShadowResult RenderShadows(RenderGraph renderGraph, HDCamera hdCamera, CullingResults cullResults, ref ShadowResult result) { }

	private void RenderShadowsDebugOverlay(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, in ShadowResult shadowResult) { }

	private void RenderSky(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle volumetricLighting, TextureHandle depthStencilBuffer, TextureHandle depthTexture) { }

	private void RenderSkyBackground(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle skyBuffer) { }

	private void RenderSkyReflectionOverlay(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, HDCamera hdCamera) { }

	private void RenderSkySamplingData(RenderGraph renderGraph, HDCamera hdCamera) { }

	private TextureHandle RenderSSGI(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthPyramid, TextureHandle depthStencilBuffer, TextureHandle normalBuffer, TextureHandle motionVectorsBuffer, TextureHandle historyValidationTexture, ShaderVariablesRaytracing shaderVariablesRayTracingCB, PackedMipChainInfo info, ComputeBufferHandle lightList) { }

	private TextureHandle RenderSSR(RenderGraph renderGraph, HDCamera hdCamera, ref PrepassOutput prepassOutput, TextureHandle clearCoatMask, TextureHandle rayCountTexture, Texture skyTexture, bool transparent) { }

	private void RenderSubsurfaceScattering(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle historyValidationTexture, ref LightingBuffers lightingBuffers, ref PrepassOutput prepassOutput) { }

	private TextureHandle RenderSubsurfaceScatteringRT(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, TextureHandle normalBuffer, TextureHandle colorBuffer, TextureHandle sssColor, TextureHandle diffuseBuffer, TextureHandle motionVectorsBuffer, TextureHandle historyValidationTexture, TextureHandle ssgiBuffer) { }

	private TextureHandle RenderSubsurfaceScatteringScreenSpace(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, in LightingBuffers lightingBuffers, ref PrepassOutput prepassOutput) { }

	private void RenderTileClusterDebugOverlay(RenderGraph renderGraph, TextureHandle colorBuffer, TextureHandle depthBuffer, in BuildGPULightListOutput lightLists, TextureHandle depthPyramidTexture, HDCamera hdCamera) { }

	private TextureHandle RenderTransparency(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle normalBuffer, TextureHandle vtFeedbackBuffer, TextureHandle currentColorPyramid, TextureHandle volumetricLighting, TextureHandle rayCountTexture, Texture skyTexture, in BuildGPULightListOutput lightLists, ref PrepassOutput prepassOutput, ShadowResult shadowResult, CullingResults cullingResults, CullingResults customPassCullingResults, AOVRequestData aovRequest, List<RTHandle> aovCustomPassBuffers) { }

	private void RenderTransparencyOverdraw(RenderGraph renderGraph, TextureHandle depthBuffer, CullingResults cull, HDCamera hdCamera) { }

	private void RenderTransparentDepthPostpass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, CullingResults cull) { }

	private void RenderTransparentDepthPrepass(RenderGraph renderGraph, HDCamera hdCamera, in PrepassOutput prepassOutput, CullingResults cull) { }

	private TextureHandle RenderTransparentUI(RenderGraph renderGraph, HDCamera hdCamera) { }

	private TextureHandle RenderUnderWaterVolume(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle normalBuffer, TextureHandle depthBuffer) { }

	private static void RenderVectorScopeDebug(MonitorsPassData data, RenderGraphContext ctx) { }

	private TextureHandle RenderVolumetricClouds(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthPyramid, TextureHandle motionVector, TextureHandle volumetricLighting, TextureHandle maxZMask) { }

	private TextureHandle RenderVolumetricClouds_Accumulation(RenderGraph renderGraph, HDCamera hdCamera, TVolumetricCloudsCameraType cameraType, TextureHandle colorBuffer, TextureHandle depthPyramid, TextureHandle motionVectors, TextureHandle volumetricLighting, TextureHandle maxZMask) { }

	private TextureHandle RenderVolumetricClouds_FullResolution(RenderGraph renderGraph, HDCamera hdCamera, TVolumetricCloudsCameraType cameraType, TextureHandle colorBuffer, TextureHandle depthPyramid, TextureHandle motionVectors, TextureHandle volumetricLighting, TextureHandle maxZMask) { }

	private TextureHandle RenderVolumetricClouds_LowResolution(RenderGraph renderGraph, HDCamera hdCamera, TVolumetricCloudsCameraType cameraType, TextureHandle colorBuffer, TextureHandle depthPyramid, TextureHandle motionVectors, TextureHandle volumetricLighting, TextureHandle maxZMask) { }

	internal TextureHandle RenderVolumetricClouds_Sky(RenderGraph renderGraph, HDCamera hdCamera, Matrix4x4[] pixelCoordToViewDir, VolumetricClouds settings, int width, int height, ComputeBuffer probeBuffer, TextureHandle skyboxCubemap) { }

	private static void RenderVolumetricClouds_Sky_High(CommandBuffer cmd, VolumetricCloudsSkyHighPassData passData, MaterialPropertyBlock mpb) { }

	internal ComputeBuffer RenderVolumetricCloudsAmbientProbe(RenderGraph renderGraph, HDCamera hdCamera, SkyUpdateContext lightingSky, bool staticSky) { }

	internal CookieParameters RenderVolumetricCloudsShadows(CommandBuffer cmd, HDCamera hdCamera) { }

	private void RenderWaterAsWireFrame(CommandBuffer cmd, HDCamera hdCamera) { }

	private void RenderWaterDebug(RenderGraph renderGraph, HDCamera hdCamera, bool msaa, TextureHandle colorBuffer, TextureHandle depthBuffer, in BuildGPULightListOutput lightLists) { }

	private WaterGBuffer RenderWaterGBuffer(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle colorPyramid, TextureHandle depthPyramid, in BuildGPULightListOutput lightLists) { }

	private void RenderWaterLighting(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer, TextureHandle depthPyramid, TextureHandle volumetricLightingTexture, TextureHandle ssrLighting, in WaterGBuffer waterGBuffer, in BuildGPULightListOutput lightLists) { }

	private static void RenderWaterSurface(CommandBuffer cmd, RTHandle displacementBuffer, RTHandle additionalDataBuffer, RTHandle causticsBuffer, RTHandle normalBuffer, RTHandle depthPyramid, ComputeBuffer layeredOffsetsBuffer, ComputeBuffer logBaseBuffer, ComputeBuffer cameraHeightBuffer, ComputeBuffer patchDataBuffer, ComputeBuffer indirectBuffer, ComputeBuffer cameraFrustumBuffer, WaterRenderingParameters parameters) { }

	private void RenderWaterSurfaceGBuffer(RenderGraph renderGraph, HDCamera hdCamera, WaterSurface currentWater, WaterRendering settings, int surfaceIdx, bool evaluateCameraPos, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle depthPyramid, ComputeBufferHandle layeredOffsetsBuffer, ComputeBufferHandle logBaseBuffer, TextureHandle WaterGbuffer0, TextureHandle WaterGbuffer1, TextureHandle WaterGbuffer2, TextureHandle WaterGbuffer3) { }

	private static void RenderWaveformDebug(MonitorsPassData data, RenderGraphContext ctx) { }

	private void RenderWireFrame(CullingResults cull, HDCamera hdCamera, RenderTargetIdentifier backbuffer, ScriptableRenderContext renderContext, CommandBuffer cmd) { }

	private void RenderWireOverlay(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer) { }

	private void RenderXROcclusionMeshes(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer) { }

	private static void ReprojectCoCHistory(in DepthOfFieldParameters parameters, CommandBuffer cmd, HDCamera camera, RTHandle prevCoC, RTHandle nextCoC, RTHandle motionVecTexture, ref RTHandle fullresCoC) { }

	internal RayTracingAccelerationStructure RequestAccelerationStructure(HDCamera hdCamera) { }

	private static RTHandle RequestAmbientOcclusionHistoryTexture(RenderGraph renderGraph, HDCamera hdCamera) { }

	private bool RequestedScreenSpaceShadows() { }

	private static RTHandle RequestIndirectDiffuseHistoryTextureHF(HDCamera hdCamera) { }

	private static RTHandle RequestIndirectDiffuseHistoryTextureLF(HDCamera hdCamera) { }

	internal HDRaytracingLightCluster RequestLightCluster() { }

	private static RTHandle RequestRayTracedIndirectDiffuseHistoryTexture(HDCamera hdCamera) { }

	private static RTHandle RequestRayTracedReflectionsHistoryTexture(HDCamera hdCamera) { }

	private RTHandle RequestRayTracedSSSHistoryTexture(HDCamera hdCamera) { }

	private RTHandle RequestShadowHistoryBuffer(HDCamera hdCamera) { }

	private RTHandle RequestShadowHistoryDistanceBuffer(HDCamera hdCamera) { }

	private RTHandle RequestShadowHistoryValidityBuffer(HDCamera hdCamera) { }

	public void RequestSkyEnvironmentUpdate() { }

	internal void RequestStaticSkyUpdate() { }

	private static RTHandle RequestVolumetricCloudsHistoryTexture(HDCamera hdCamera, bool current, HDCameraFrameHistoryType type, bool fullscale) { }

	private RTHandle RequestVolumetricCloudsShadowTexture(in VolumetricClouds settings) { }

	private RTHandle RequestVolumetricCloudsShadowTexture(HDCamera hdCamera) { }

	private bool RequiresCloudMapBaking(HDCamera hdCamera, in VolumetricClouds settings) { }

	internal void ReserveCookieAtlasTexture(HDAdditionalLightData hdLightData, Light light, HDLightType lightType) { }

	internal void ReserveRayTracingCookieAtlasSlots() { }

	private void ResetCameraMipBias(HDCamera hdCamera) { }

	private void ResetCameraSizeForAfterPostProcess(RenderGraph renderGraph, HDCamera hdCamera, CommandBuffer commandBuffer) { }

	internal void ResetMaterialDirtiness(HDCamera hdCamera) { }

	internal CameraData ResetPathTracing(int camID, CameraData camData) { }

	public void ResetPathTracing(HDCamera hdCamera) { }

	public void ResetPathTracing() { }

	public void ResetRTHandleReferenceSize(int width, int height) { }

	internal void ResetTransformDirtiness(HDCamera hdCamera) { }

	private void Resize(HDCamera hdCamera) { }

	internal static void ResizeVolumetricBuffer(ref RTHandle rt, string name, int viewportWidth, int viewportHeight, int viewportDepth) { }

	internal static void ResizeVolumetricHistoryBuffers(HDCamera hdCamera) { }

	private TextureHandle ResolveColorPickerDebug(RenderGraph renderGraph, TextureHandle inputColorPickerDebug, HDCamera hdCamera, GraphicsFormat rtFormat = 48) { }

	private TextureHandle ResolveFullScreenDebug(RenderGraph renderGraph, TextureHandle inputFullScreenDebug, TextureHandle depthPyramid, HDCamera hdCamera, GraphicsFormat rtFormat = 48) { }

	private TextureHandle ResolveMotionVector(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle input) { }

	private TextureHandle ResolveMSAAColor(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle input, TextureHandle output) { }

	private TextureHandle ResolveMSAAColor(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle input) { }

	private void ResolvePrepassBuffers(RenderGraph renderGraph, HDCamera hdCamera, ref PrepassOutput output) { }

	private void RestoreNonjitteredMatrices(RenderGraph renderGraph, HDCamera hdCamera) { }

	internal void RetrieveExtraDataFromProbeVolumeBake(ExtraDataActionInput input) { }

	internal static void SafeDestroy(ref RenderTexture rt) { }

	internal static int SampleCountToPassIndex(MSAASamples samples) { }

	private static float4 SampleDisplacementBilinear(NativeArray<float4> displacementBuffer, float2 uvCoord, int bandIndex, int simResolution) { }

	internal static float SampleMaxAmplitudeTable(int2 pixelCoord) { }

	private void SendColorGraphicsBuffer(RenderGraph renderGraph, HDCamera hdCamera) { }

	private void SendGeometryGraphicsBuffers(RenderGraph renderGraph, TextureHandle inputNormalBuffer, TextureHandle inputDepthBuffer, HDCamera camera) { }

	[CompilerGenerated]
	internal void set_reflectionProbeBaking(bool value) { }

	[CompilerGenerated]
	private void set_resGroup(ResolutionGroup value) { }

	internal void set_showCascade(bool value) { }

	private void SetCubeReflectionData(int index, ref Vector4 scaleOffset) { }

	private void SetCurrentResolutionGroup(RenderGraph renderGraph, HDCamera camera, ResolutionGroup newResGroup) { }

	private void SetDiffusionProfileAtIndex(DiffusionProfileSettings settings, int index) { }

	internal static void SetExposureTextureToEmpty(RTHandle exposureTexture) { }

	private void SetFinalTarget(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle finalTarget, CubemapFace finalTargetFace) { }

	internal static void SetGlobalBuffer(RenderGraph renderGraph, int shaderID, ComputeBuffer buffer) { }

	private void SetGlobalColorForCustomPass(RenderGraph renderGraph, TextureHandle colorBuffer) { }

	internal static void SetGlobalTexture(RenderGraph renderGraph, int shaderID, Texture texture) { }

	private void SetHDRState(HDCamera camera) { }

	private void SetPlanarReflectionData(int index, ref Matrix4x4 vp, ref Vector4 scaleOffset) { }

	private void SetRenderingFeatures() { }

	private void SetupCameraProperties(HDCamera hdCamera, ScriptableRenderContext renderContext, CommandBuffer cmd) { }

	private void SetupDBuffer(RenderGraph renderGraph, HDCamera hdCamera, ref PrepassOutput output, CullingResults cullingResults) { }

	private void SetupDBufferTargets(RenderGraph renderGraph, bool use4RTs, ref PrepassOutput output, RenderGraphBuilder builder) { }

	internal static void SetupDLSSFeature(HDRenderPipelineGlobalSettings globalSettings) { }

	private void SetupDLSSForCameraDataAndDynamicResHandler(in HDAdditionalCameraData hdCam, Camera camera, XRPass xrPass, bool cameraRequestedDynamicRes, ref GlobalDynamicResolutionSettings outDrsSettings) { }

	private void SetupGBufferTargets(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle sssBuffer, TextureHandle vtFeedbackBuffer, ref PrepassOutput prepassOutput, FrameSettings frameSettings, RenderGraphBuilder builder) { }

	private static void SetupWaterShaderKeyword(CommandBuffer cmd, int bandCount) { }

	private static RTHandle ShadowHistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static RTHandle ShadowHistoryDistanceBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static RTHandle ShadowHistoryValidityBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static Vector3 SHEvalLinearL0L1(Vector3 N, Vector4 shAr, Vector4 shAg, Vector4 shAb) { }

	private static Vector3 SHEvalLinearL2(Vector3 N, Vector4 shBr, Vector4 shBg, Vector4 shBb, Vector4 shC) { }

	private uint4 ShiftUInt(uint4 val, int numBits) { }

	private bool ShouldRenderWater(HDCamera hdCamera, WaterRendering settings) { }

	private static int SignedMod(int x, int m) { }

	private TextureHandle SMAAPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle source) { }

	private TextureHandle SpatialDenoiseAO(RenderGraph renderGraph, in RenderAOParameters parameters, TextureHandle aoPackedData) { }

	private float Square(float x) { }

	internal static void StartXRSinglePass(RenderGraph renderGraph, HDCamera hdCamera) { }

	private TextureHandle StopNaNsPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle source) { }

	internal static void StopXRSinglePass(RenderGraph renderGraph, HDCamera hdCamera) { }

	private static RTHandle SubSurfaceHistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private TextureHandle TemporalDenoiseAO(RenderGraph renderGraph, in RenderAOParameters parameters, TextureHandle depthTexture, TextureHandle motionVectors, TextureHandle aoPackedDataBlurred, TextureHandle currentHistory, TextureHandle outputHistory) { }

	private TraceAmbientOcclusionResult TraceAO(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle normalBuffer, TextureHandle rayCountTexture, in ShaderVariablesRaytracing shaderVariablesRaytracing) { }

	private TextureHandle TraceRTSSS(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthStencilBuffer, TextureHandle normalBuffer, TextureHandle sssColor, TextureHandle ssgiBuffer, TextureHandle colorBuffer) { }

	private TextureHandle TraceSSGI(RenderGraph renderGraph, HDCamera hdCamera, GlobalIllumination giSettings, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle stencilBuffer, TextureHandle motionVectorsBuffer, ComputeBufferHandle lightList) { }

	private static void TraceVolumetricClouds_Accumulation(CommandBuffer cmd, VolumetricCloudsParameters_Accumulation parameters, ComputeBuffer ambientProbe, RTHandle colorBuffer, RTHandle depthPyramid, RTHandle motionVectors, RTHandle volumetricLightingTexture, RTHandle scatteringFallbackTexture, RTHandle maxZMask, RTHandle currentHistory0Buffer, RTHandle previousHistory0Buffer, RTHandle currentHistory1Buffer, RTHandle previousHistory1Buffer, RTHandle intermediateLightingBuffer0, RTHandle intermediateLightingBuffer1, RTHandle intermediateDepthBuffer0, RTHandle intermediateDepthBuffer1, RTHandle intermediateDepthBuffer2, RTHandle intermediateColorBuffer, RTHandle intermediateUpscaleBuffer) { }

	private static void TraceVolumetricClouds_FullResolution(CommandBuffer cmd, VolumetricCloudsParameters_FullResolution parameters, ComputeBuffer ambientProbeBuffer, RTHandle colorBuffer, RTHandle depthPyramid, RTHandle volumetricLightingTexture, RTHandle scatteringFallbackTexture, RTHandle maxZMask, RTHandle intermediateLightingBuffer0, RTHandle intermediateDepthBuffer0, RTHandle intermediateColorBuffer, RTHandle intermediateUpscaleBuffer) { }

	private static void TraceVolumetricClouds_LowResolution(CommandBuffer cmd, VolumetricCloudsParameters_LowResolution parameters, ComputeBuffer ambientProbeBuffer, RTHandle colorBuffer, RTHandle depthPyramid, RTHandle volumetricLightingTexture, RTHandle scatteringFallbackTexture, RTHandle maxZMask, RTHandle intermediateLightingBuffer0, RTHandle intermediateLightingBuffer1, RTHandle intermediateLightingBuffer2, RTHandle intermediateDepthBuffer0, RTHandle intermediateDepthBuffer1, RTHandle intermediateColorBuffer, RTHandle intermediateUpscaleBuffer) { }

	private static void TraceVolumetricClouds_Sky_Low(CommandBuffer cmd, VolumetricCloudsSkyLowPassData passData, MaterialPropertyBlock mpb) { }

	private static void TraceVolumetricCloudShadow(CommandBuffer cmd, VolumetricCloudsShadowsParameters parameters, RTHandle intermediateTexture, RTHandle shadowTexture) { }

	private bool TrivialRejectLight(in VisibleLight light, Light lightComponent, int pixelCount, in AOVRequestData aovRequest) { }

	private bool TrivialRejectProbe(in ProcessedProbeData processedProbe, HDCamera hdCamera) { }

	private bool TryCalculateFrameParameters(Camera camera, XRPass xrPass, out HDAdditionalCameraData additionalCameraData, out HDCamera hdCamera, out ScriptableCullingParameters cullingParams) { }

	private static bool TryCull(Camera camera, HDCamera hdCamera, ScriptableRenderContext renderContext, SkyManager skyManager, ScriptableCullingParameters cullingParams, HDRenderPipelineAsset hdrp, ref HDCullingResults cullingResults) { }

	private TextureHandle UberPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle logLut, TextureHandle bloomTexture, TextureHandle source) { }

	private override void UnityEngine.Rendering.LookDev.IDataProvider.Cleanup(StageRuntimeInterface SRI) { }

	private override void UnityEngine.Rendering.LookDev.IDataProvider.FirstInitScene(StageRuntimeInterface SRI) { }

	private override IEnumerable<String> UnityEngine.Rendering.LookDev.IDataProvider.get_supportedDebugModes() { }

	private override void UnityEngine.Rendering.LookDev.IDataProvider.GetShadowMask(ref RenderTexture output, StageRuntimeInterface SRI) { }

	private override void UnityEngine.Rendering.LookDev.IDataProvider.OnBeginRendering(StageRuntimeInterface SRI) { }

	private override void UnityEngine.Rendering.LookDev.IDataProvider.OnEndRendering(StageRuntimeInterface SRI) { }

	private override void UnityEngine.Rendering.LookDev.IDataProvider.UpdateDebugMode(int debugIndex) { }

	private override void UnityEngine.Rendering.LookDev.IDataProvider.UpdateSky(Camera camera, Sky sky, StageRuntimeInterface SRI) { }

	private static int UnpackFogVolumeIndex(uint sortKey) { }

	private static void UnpackProbeSortKey(uint sortKey, out LightVolumeType lightVolumeType, out int probeIndex, out int listType) { }

	private void UnsetRenderingFeatures() { }

	public void UpdateCameraCBuffer(CommandBuffer cmd, HDCamera hdCamera) { }

	private void UpdateCPUWaterSimulation(WaterSurface waterSurface, bool evaluateSpetrum, ShaderVariablesWater shaderVariablesWater) { }

	private void UpdateCurrentDiffusionProfileSettings(HDCamera hdCamera) { }

	internal static void UpdateEnvLighCameraRelativetData(ref EnvLightData envLightData, Vector3 camPosWS) { }

	private void UpdateGlobalConstantBuffers(HDCamera hdCamera, CommandBuffer cmd) { }

	private void UpdateGPUWaterSimulation(CommandBuffer cmd, WaterSurface currentWater, bool gpuResourcesInvalid, bool validHistory, ShaderVariablesWater shaderVariablesWater) { }

	internal static void UpdateLightCameraRelativetData(ref LightData lightData, Vector3 camPosWS) { }

	private static bool UpdateMaterialCRC(int matInstanceId, int matCRC) { }

	private static void UpdateOffscreenRenderingConstants(ref ShaderVariablesGlobal cb, bool enabled, float factor) { }

	private void UpdateParentExposure(RenderGraph renderGraph, HDCamera hdCamera) { }

	internal void UpdatePostProcessScreenSize(RenderGraph renderGraph, HDCamera hdCamera, int postProcessWidth, int postProcessHeight) { }

	private void UpdateShaderVariableGlobalAmbientOcclusion(ref ShaderVariablesGlobal cb, HDCamera hdCamera) { }

	private void UpdateShaderVariablesGlobalCB(HDCamera hdCamera, CommandBuffer cmd) { }

	private void UpdateShaderVariablesGlobalDecal(ref ShaderVariablesGlobal cb, HDCamera hdCamera) { }

	private void UpdateShaderVariablesGlobalLightLoop(ref ShaderVariablesGlobal cb, HDCamera hdCamera) { }

	private void UpdateShaderVariablesGlobalSubsurface(ref ShaderVariablesGlobal cb, HDCamera hdCamera) { }

	private void UpdateShaderVariablesGlobalVolumetrics(ref ShaderVariablesGlobal cb, HDCamera hdCamera) { }

	private void UpdateShaderVariableslClouds(ref ShaderVariablesClouds cb, HDCamera hdCamera, VolumetricClouds settings, in VolumetricCloudsCameraData cameraData, in CloudModelData cloudModelData, bool shadowPass) { }

	private void UpdateShaderVariableslVolumetrics(ref ShaderVariablesVolumetric cb, HDCamera hdCamera, in Vector4 resolution) { }

	private void UpdateShaderVariablesProbeVolumes(ref ShaderVariablesGlobal cb, HDCamera hdCamera, CommandBuffer cmd) { }

	private void UpdateShaderVariablesRaytracingCB(HDCamera hdCamera, CommandBuffer cmd) { }

	private void UpdateShaderVariablesRaytracingLightLoopCB(HDCamera hdCamera, CommandBuffer cmd) { }

	private void UpdateShaderVariablesWater(WaterSurface currentWater, int surfaceIndex, ref ShaderVariablesWater cb) { }

	private void UpdateShaderVariablesWaterRendering(WaterSurface currentWater, HDCamera hdCamera, WaterRendering settings, bool insideUnderWaterVolume, bool infiniteSurface, Vector2 extent, float rotation, ref ShaderVariablesWaterRendering cb) { }

	private void UpdateShaderVariablesXRCB(HDCamera hdCamera, CommandBuffer cmd) { }

	private void UpdateSortKeysArray(int count) { }

	private void UpdateSSRConstantBuffer(HDCamera hdCamera, ScreenSpaceReflection settings, bool isTransparent, ref ShaderVariablesScreenSpaceReflection cb) { }

	internal static void UpdateVolumetricBufferParams(HDCamera hdCamera) { }

	private void UpdateVolumetricClouds(HDCamera hdCamera, in VolumetricClouds settings) { }

	private void UpdateWaterSurface(CommandBuffer cmd, WaterSurface currentWater, int surfaceIndex) { }

	private void UpdateWaterSurfaces(CommandBuffer cmd) { }

	private TextureHandle UpsampleAO(RenderGraph renderGraph, in RenderAOParameters parameters, TextureHandle input, TextureHandle depthTexture) { }

	private void UpsampleTransparent(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle lowResTransparentBuffer, TextureHandle downsampledDepthBuffer, RendererListHandle rendererList) { }

	private TextureHandle UpscaleRTGI(RenderGraph renderGraph, HDCamera hdCamera, GlobalIllumination settings, TextureHandle depthPyramid, TextureHandle normalBuffer, TextureHandle indirectDiffuseBuffer, TextureHandle directionBuffer, bool fullResolution) { }

	private TextureHandle UpscaleRTR(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthBuffer, TextureHandle lightingTexture) { }

	private TextureHandle UpscaleSSGI(RenderGraph renderGraph, HDCamera hdCamera, GlobalIllumination giSettings, PackedMipChainInfo info, TextureHandle depthPyramid, TextureHandle inputBuffer) { }

	private static void ValidateComputeBuffer(ref ComputeBuffer cb, int size, int stride, ComputeBufferType type = 0) { }

	private void VisitRenderRequestRecursive(List<RenderRequest> requests, List<Int32> visitStatus, int requestIndex, List<Int32> renderIndices) { }

	private static RTHandle VolumetricClouds0HistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static RTHandle VolumetricClouds0HistoryBufferAllocatorFunctionDownscaled(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static RTHandle VolumetricClouds1HistoryBufferAllocatorFunction(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static RTHandle VolumetricClouds1HistoryBufferAllocatorFunctionDownscaled(string viewName, int frameIndex, RTHandleSystem rtHandleSystem) { }

	private static RTHandle VolumetricCloudsHistoryBufferAllocatorFunction(HDCameraFrameHistoryType type, string viewName, int frameIndex, RTHandleSystem rtHandleSystem, bool fullscale) { }

	private static bool VolumetricCloudsRequireMaxZ(HDCamera hdCamera) { }

	private static uint VolumetricFrameIndex(HDCamera hdCamera) { }

	private TextureHandle VolumetricLightingPass(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle depthTexture, TextureHandle densityBuffer, TextureHandle maxZBuffer, ComputeBufferHandle bigTileLightListBuffer, ShadowResult shadowResult) { }

	private static void VoxelLightListGeneration(BuildGPULightListPassData data, CommandBuffer cmd) { }

	private float4 WaterHashFunctionFloat4(uint3 p) { }

	private uint4 WaterHashFunctionUInt4(uint3 coord) { }

	private bool WillRenderContactShadow() { }

	internal static Matrix4x4 WorldToCamera(Camera camera) { }

	private void WriteScreenSpaceShadow(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle shadowTexture, TextureHandle screenSpaceShadowArray, int shadowIndex, ScreenSpaceShadowType shadowType) { }

}

