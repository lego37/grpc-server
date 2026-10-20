namespace UnityEngine.Rendering.HighDefinition;

[GenerateHLSL(PackingRules::Exact (0), True, False, False, 1, False, False, False, -1, ".\\Packages\\com.unity.render-pipelines.high-definition@14.0.11\\Runtime\\ShaderLibrary\\ShaderVariablesGlobal.cs", needAccessors = False, generateCBuffer = True, constantRegister = 0)]
internal struct ShaderVariablesGlobal
{
	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_DiffusionProfileHashTable>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_FrustumPlanes>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_ShadowFrustumPlanes>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_ShapeParamsAndMaxScatterDists>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_TransmissionTintsAndFresnel0>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	[CompilerGenerated]
	[UnsafeValueType]
	internal struct <_WorldScalesAndFilterRadiiAndThicknessRemaps>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	public const int RenderingLightLayersMask = 255; //Field offset: 0x0
	public const int RenderingLightLayersMaskShift = 0; //Field offset: 0x0
	public const int RenderingDecalLayersMask = 65280; //Field offset: 0x0
	public const int RenderingDecalLayersMaskShift = 8; //Field offset: 0x0
	public const int DefaultRenderingLayerMask = 257; //Field offset: 0x0
	public const int DefaultDecalLayers = 255; //Field offset: 0x0
	public Matrix4x4 _ViewMatrix; //Field offset: 0x0
	public Matrix4x4 _CameraViewMatrix; //Field offset: 0x40
	public Matrix4x4 _InvViewMatrix; //Field offset: 0x80
	public Matrix4x4 _ProjMatrix; //Field offset: 0xC0
	public Matrix4x4 _InvProjMatrix; //Field offset: 0x100
	public Matrix4x4 _ViewProjMatrix; //Field offset: 0x140
	public Matrix4x4 _CameraViewProjMatrix; //Field offset: 0x180
	public Matrix4x4 _InvViewProjMatrix; //Field offset: 0x1C0
	public Matrix4x4 _NonJitteredViewProjMatrix; //Field offset: 0x200
	public Matrix4x4 _PrevViewProjMatrix; //Field offset: 0x240
	public Matrix4x4 _PrevInvViewProjMatrix; //Field offset: 0x280
	public Vector4 _WorldSpaceCameraPos_Internal; //Field offset: 0x2C0
	public Vector4 _PrevCamPosRWS_Internal; //Field offset: 0x2D0
	public Vector4 _ScreenSize; //Field offset: 0x2E0
	public Vector4 _PostProcessScreenSize; //Field offset: 0x2F0
	public Vector4 _RTHandleScale; //Field offset: 0x300
	public Vector4 _RTHandleScaleHistory; //Field offset: 0x310
	public Vector4 _RTHandlePostProcessScale; //Field offset: 0x320
	public Vector4 _RTHandlePostProcessScaleHistory; //Field offset: 0x330
	public Vector4 _DynamicResolutionFullscreenScale; //Field offset: 0x340
	public Vector4 _ZBufferParams; //Field offset: 0x350
	public Vector4 _ProjectionParams; //Field offset: 0x360
	public Vector4 unity_OrthoParams; //Field offset: 0x370
	public Vector4 _ScreenParams; //Field offset: 0x380
	[FixedBuffer(typeof(float, 24)]
	[HLSLArray(6, typeof(Vector4))]
	public <_FrustumPlanes>e__FixedBuffer _FrustumPlanes; //Field offset: 0x390
	[FixedBuffer(typeof(float, 24)]
	[HLSLArray(6, typeof(Vector4))]
	public <_ShadowFrustumPlanes>e__FixedBuffer _ShadowFrustumPlanes; //Field offset: 0x3F0
	public Vector4 _TaaFrameInfo; //Field offset: 0x450
	public Vector4 _TaaJitterStrength; //Field offset: 0x460
	public Vector4 _Time; //Field offset: 0x470
	public Vector4 _SinTime; //Field offset: 0x480
	public Vector4 _CosTime; //Field offset: 0x490
	public Vector4 unity_DeltaTime; //Field offset: 0x4A0
	public Vector4 _TimeParameters; //Field offset: 0x4B0
	public Vector4 _LastTimeParameters; //Field offset: 0x4C0
	public int _FogEnabled; //Field offset: 0x4D0
	public int _PBRFogEnabled; //Field offset: 0x4D4
	public int _EnableVolumetricFog; //Field offset: 0x4D8
	public float _MaxFogDistance; //Field offset: 0x4DC
	public Vector4 _FogColor; //Field offset: 0x4E0
	public float _FogColorMode; //Field offset: 0x4F0
	public float _GlobalMipBias; //Field offset: 0x4F4
	public float _GlobalMipBiasPow2; //Field offset: 0x4F8
	public float _Pad0; //Field offset: 0x4FC
	public Vector4 _MipFogParameters; //Field offset: 0x500
	public Vector4 _HeightFogBaseScattering; //Field offset: 0x510
	public float _HeightFogBaseExtinction; //Field offset: 0x520
	public float _HeightFogBaseHeight; //Field offset: 0x524
	public float _GlobalFogAnisotropy; //Field offset: 0x528
	public int _VolumetricFilteringEnabled; //Field offset: 0x52C
	public Vector2 _HeightFogExponents; //Field offset: 0x530
	public int _FogDirectionalOnly; //Field offset: 0x538
	public float _FogGIDimmer; //Field offset: 0x53C
	public Vector4 _VBufferViewportSize; //Field offset: 0x540
	public Vector4 _VBufferLightingViewportScale; //Field offset: 0x550
	public Vector4 _VBufferLightingViewportLimit; //Field offset: 0x560
	public Vector4 _VBufferDistanceEncodingParams; //Field offset: 0x570
	public Vector4 _VBufferDistanceDecodingParams; //Field offset: 0x580
	public uint _VBufferSliceCount; //Field offset: 0x590
	public float _VBufferRcpSliceCount; //Field offset: 0x594
	public float _VBufferRcpInstancedViewCount; //Field offset: 0x598
	public float _VBufferLastSliceDist; //Field offset: 0x59C
	public Vector4 _ShadowAtlasSize; //Field offset: 0x5A0
	public Vector4 _CascadeShadowAtlasSize; //Field offset: 0x5B0
	public Vector4 _AreaShadowAtlasSize; //Field offset: 0x5C0
	public Vector4 _CachedShadowAtlasSize; //Field offset: 0x5D0
	public Vector4 _CachedAreaShadowAtlasSize; //Field offset: 0x5E0
	public int _ReflectionsMode; //Field offset: 0x5F0
	public int _UnusedPadding0; //Field offset: 0x5F4
	public int _UnusedPadding1; //Field offset: 0x5F8
	public int _UnusedPadding2; //Field offset: 0x5FC
	public uint _DirectionalLightCount; //Field offset: 0x600
	public uint _PunctualLightCount; //Field offset: 0x604
	public uint _AreaLightCount; //Field offset: 0x608
	public uint _EnvLightCount; //Field offset: 0x60C
	public int _EnvLightSkyEnabled; //Field offset: 0x610
	public uint _CascadeShadowCount; //Field offset: 0x614
	public int _DirectionalShadowIndex; //Field offset: 0x618
	public uint _EnableLightLayers; //Field offset: 0x61C
	public uint _EnableSkyReflection; //Field offset: 0x620
	public uint _EnableSSRefraction; //Field offset: 0x624
	public float _SSRefractionInvScreenWeightDistance; //Field offset: 0x628
	public float _ColorPyramidLodCount; //Field offset: 0x62C
	public float _DirectionalTransmissionMultiplier; //Field offset: 0x630
	public float _ProbeExposureScale; //Field offset: 0x634
	public float _ContactShadowOpacity; //Field offset: 0x638
	public float _ReplaceDiffuseForIndirect; //Field offset: 0x63C
	public Vector4 _AmbientOcclusionParam; //Field offset: 0x640
	public float _IndirectDiffuseLightingMultiplier; //Field offset: 0x650
	public uint _IndirectDiffuseLightingLayers; //Field offset: 0x654
	public float _ReflectionLightingMultiplier; //Field offset: 0x658
	public uint _ReflectionLightingLayers; //Field offset: 0x65C
	public float _MicroShadowOpacity; //Field offset: 0x660
	public uint _EnableProbeVolumes; //Field offset: 0x664
	public uint _ProbeVolumeCount; //Field offset: 0x668
	public float _SlopeScaleDepthBias; //Field offset: 0x66C
	public Vector4 _CookieAtlasSize; //Field offset: 0x670
	public Vector4 _CookieAtlasData; //Field offset: 0x680
	public Vector4 _ReflectionAtlasCubeData; //Field offset: 0x690
	public Vector4 _ReflectionAtlasPlanarData; //Field offset: 0x6A0
	public uint _NumTileFtplX; //Field offset: 0x6B0
	public uint _NumTileFtplY; //Field offset: 0x6B4
	public float g_fClustScale; //Field offset: 0x6B8
	public float g_fClustBase; //Field offset: 0x6BC
	public float g_fNearPlane; //Field offset: 0x6C0
	public float g_fFarPlane; //Field offset: 0x6C4
	public int g_iLog2NumClusters; //Field offset: 0x6C8
	public uint g_isLogBaseBufferEnabled; //Field offset: 0x6CC
	public uint _NumTileClusteredX; //Field offset: 0x6D0
	public uint _NumTileClusteredY; //Field offset: 0x6D4
	public int _EnvSliceSize; //Field offset: 0x6D8
	public uint _EnableDecalLayers; //Field offset: 0x6DC
	[FixedBuffer(typeof(float, 64)]
	[HLSLArray(16, typeof(Vector4))]
	public <_ShapeParamsAndMaxScatterDists>e__FixedBuffer _ShapeParamsAndMaxScatterDists; //Field offset: 0x6E0
	[FixedBuffer(typeof(float, 64)]
	[HLSLArray(16, typeof(Vector4))]
	public <_TransmissionTintsAndFresnel0>e__FixedBuffer _TransmissionTintsAndFresnel0; //Field offset: 0x7E0
	[FixedBuffer(typeof(float, 64)]
	[HLSLArray(16, typeof(Vector4))]
	public <_WorldScalesAndFilterRadiiAndThicknessRemaps>e__FixedBuffer _WorldScalesAndFilterRadiiAndThicknessRemaps; //Field offset: 0x8E0
	[FixedBuffer(typeof(uint, 64)]
	[HLSLArray(16, typeof(ShaderGenUInt4))]
	public <_DiffusionProfileHashTable>e__FixedBuffer _DiffusionProfileHashTable; //Field offset: 0x9E0
	public uint _EnableSubsurfaceScattering; //Field offset: 0xAE0
	public uint _TexturingModeFlags; //Field offset: 0xAE4
	public uint _TransmissionFlags; //Field offset: 0xAE8
	public uint _DiffusionProfileCount; //Field offset: 0xAEC
	public Vector2 _DecalAtlasResolution; //Field offset: 0xAF0
	public uint _EnableDecals; //Field offset: 0xAF8
	public uint _DecalCount; //Field offset: 0xAFC
	public float _OffScreenDownsampleFactor; //Field offset: 0xB00
	public uint _OffScreenRendering; //Field offset: 0xB04
	public uint _XRViewCount; //Field offset: 0xB08
	public int _FrameCount; //Field offset: 0xB0C
	public Vector4 _CoarseStencilBufferSize; //Field offset: 0xB10
	public int _IndirectDiffuseMode; //Field offset: 0xB20
	public int _EnableRayTracedReflections; //Field offset: 0xB24
	public int _RaytracingFrameIndex; //Field offset: 0xB28
	public uint _EnableRecursiveRayTracing; //Field offset: 0xB2C
	public int _TransparentCameraOnlyMotionVectors; //Field offset: 0xB30
	public float _GlobalTessellationFactorMultiplier; //Field offset: 0xB34
	public float _SpecularOcclusionBlend; //Field offset: 0xB38
	public float _DeExposureMultiplier; //Field offset: 0xB3C
	public Vector4 _ScreenSizeOverride; //Field offset: 0xB40
	public Vector4 _ScreenCoordScaleBias; //Field offset: 0xB50
	public Vector4 _ColorPyramidUvScaleAndLimitPrevFrame; //Field offset: 0xB60

}

