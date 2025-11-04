namespace UnityEngine.Rendering.HighDefinition;

public struct RenderPipelineSettings
{
	internal enum ColorBufferFormat
	{
		R11G11B10 = 74,
		R16G16B16A16 = 48,
	}

	internal enum CustomBufferFormat
	{
		SignedR8G8B8A8 = 12,
		R8G8B8A8 = 8,
		R16G16B16A16 = 48,
		R11G11B10 = 74,
	}

	internal enum LightProbeSystem
	{
		LegacyLightProbes = 0,
		ProbeVolumes = 1,
	}

	internal struct LightSettings
	{
		public BoolScalableSetting useContactShadow; //Field offset: 0x0

		internal static LightSettings NewDefault() { }

	}

	internal class PlanarReflectionAtlasResolutionScalableSetting : ScalableSetting<PlanarReflectionAtlasResolution>
	{

		public PlanarReflectionAtlasResolutionScalableSetting(PlanarReflectionAtlasResolution[] values, ScalableSettingSchemaId schemaId) { }

	}

	internal class ReflectionProbeResolutionScalableSetting : ScalableSetting<CubeReflectionResolution>
	{

		public ReflectionProbeResolutionScalableSetting(CubeReflectionResolution[] values, ScalableSettingSchemaId schemaId) { }

	}

	internal enum SupportedLitShaderMode
	{
		ForwardOnly = 1,
		DeferredOnly = 2,
		Both = 3,
	}

	internal enum SupportedRayTracingMode
	{
		Performance = 1,
		Quality = 2,
		Both = 3,
	}

	public bool supportShadowMask; //Field offset: 0x0
	public bool supportSSR; //Field offset: 0x1
	public bool supportSSRTransparent; //Field offset: 0x2
	public bool supportSSAO; //Field offset: 0x3
	public bool supportSSGI; //Field offset: 0x4
	public bool supportSubsurfaceScattering; //Field offset: 0x5
	public IntScalableSetting sssSampleBudget; //Field offset: 0x8
	public bool supportVolumetrics; //Field offset: 0x10
	public bool supportVolumetricClouds; //Field offset: 0x11
	public bool supportLightLayers; //Field offset: 0x12
	public bool supportWater; //Field offset: 0x13
	public WaterSimulationResolution waterSimulationResolution; //Field offset: 0x14
	public bool waterCPUSimulation; //Field offset: 0x18
	public bool supportDistortion; //Field offset: 0x19
	public bool supportTransparentBackface; //Field offset: 0x1A
	public bool supportTransparentDepthPrepass; //Field offset: 0x1B
	public bool supportTransparentDepthPostpass; //Field offset: 0x1C
	public ColorBufferFormat colorBufferFormat; //Field offset: 0x20
	public bool supportCustomPass; //Field offset: 0x24
	public CustomBufferFormat customBufferFormat; //Field offset: 0x28
	public SupportedLitShaderMode supportedLitShaderMode; //Field offset: 0x2C
	public PlanarReflectionAtlasResolutionScalableSetting planarReflectionResolution; //Field offset: 0x30
	public ReflectionProbeResolutionScalableSetting cubeReflectionResolution; //Field offset: 0x38
	public bool supportDecals; //Field offset: 0x40
	public bool supportDecalLayers; //Field offset: 0x41
	public bool supportSurfaceGradient; //Field offset: 0x42
	public bool decalNormalBufferHP; //Field offset: 0x43
	public MSAASamples msaaSampleCount; //Field offset: 0x44
	public bool supportMotionVectors; //Field offset: 0x48
	public bool supportDataDrivenLensFlare; //Field offset: 0x49
	public bool supportRuntimeAOVAPI; //Field offset: 0x4A
	public bool supportDitheringCrossFade; //Field offset: 0x4B
	public bool supportTerrainHole; //Field offset: 0x4C
	public LightProbeSystem lightProbeSystem; //Field offset: 0x50
	public ProbeVolumeTextureMemoryBudget probeVolumeMemoryBudget; //Field offset: 0x54
	public ProbeVolumeBlendingTextureMemoryBudget probeVolumeBlendingMemoryBudget; //Field offset: 0x58
	public bool supportProbeVolumeStreaming; //Field offset: 0x5C
	public ProbeVolumeSHBands probeVolumeSHBands; //Field offset: 0x60
	public bool supportRayTracing; //Field offset: 0x64
	public SupportedRayTracingMode supportedRayTracingMode; //Field offset: 0x68
	public GlobalLightLoopSettings lightLoopSettings; //Field offset: 0x6C
	public HDShadowInitParameters hdShadowInitParams; //Field offset: 0xD8
	public GlobalDecalSettings decalSettings; //Field offset: 0x140
	public GlobalPostProcessSettings postProcessSettings; //Field offset: 0x150
	public GlobalDynamicResolutionSettings dynamicResolutionSettings; //Field offset: 0x15C
	public GlobalLowResolutionTransparencySettings lowresTransparentSettings; //Field offset: 0x198
	public GlobalXRSettings xrSettings; //Field offset: 0x19B
	public GlobalPostProcessingQualitySettings postProcessQualitySettings; //Field offset: 0x1A0
	public LightSettings lightSettings; //Field offset: 0x1A8
	public IntScalableSetting maximumLODLevel; //Field offset: 0x1B0
	public FloatScalableSetting lodBias; //Field offset: 0x1B8
	public GlobalLightingQualitySettings lightingQualitySettings; //Field offset: 0x1C0
	[Obsolete("For data migration")]
	internal bool m_ObsoleteincreaseSssSampleCount; //Field offset: 0x1C8
	[FormerlySerializedAs("lightLayerName0")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName0; //Field offset: 0x1D0
	[FormerlySerializedAs("lightLayerName1")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName1; //Field offset: 0x1D8
	[FormerlySerializedAs("lightLayerName2")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName2; //Field offset: 0x1E0
	[FormerlySerializedAs("lightLayerName3")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName3; //Field offset: 0x1E8
	[FormerlySerializedAs("lightLayerName4")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName4; //Field offset: 0x1F0
	[FormerlySerializedAs("lightLayerName5")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName5; //Field offset: 0x1F8
	[FormerlySerializedAs("lightLayerName6")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName6; //Field offset: 0x200
	[FormerlySerializedAs("lightLayerName7")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteLightLayerName7; //Field offset: 0x208
	[FormerlySerializedAs("decalLayerName0")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName0; //Field offset: 0x210
	[FormerlySerializedAs("decalLayerName1")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName1; //Field offset: 0x218
	[FormerlySerializedAs("decalLayerName2")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName2; //Field offset: 0x220
	[FormerlySerializedAs("decalLayerName3")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName3; //Field offset: 0x228
	[FormerlySerializedAs("decalLayerName4")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName4; //Field offset: 0x230
	[FormerlySerializedAs("decalLayerName5")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName5; //Field offset: 0x238
	[FormerlySerializedAs("decalLayerName6")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName6; //Field offset: 0x240
	[FormerlySerializedAs("decalLayerName7")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal string m_ObsoleteDecalLayerName7; //Field offset: 0x248
	[FormerlySerializedAs("supportRuntimeDebugDisplay")]
	[Obsolete("Moved to HDGlobal Settings")]
	[SerializeField]
	internal bool m_ObsoleteSupportRuntimeDebugDisplay; //Field offset: 0x250

	public string decalLayerName0
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string decalLayerName1
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string decalLayerName2
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string decalLayerName3
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string decalLayerName4
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string decalLayerName5
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string decalLayerName6
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string decalLayerName7
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName0
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName1
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName2
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName3
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName4
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName5
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName6
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	public string lightLayerName7
	{
		 get { } //Length: 87
		 set { } //Length: 156
	}

	[Obsolete]
	public bool supportMSAA
	{
		 get { } //Length: 8
	}

	internal bool supportProbeVolume
	{
		internal get { } //Length: 8
	}

	public bool supportRuntimeDebugDisplay
	{
		 get { } //Length: 87
		 set { } //Length: 92
	}

	public string get_decalLayerName0() { }

	public string get_decalLayerName1() { }

	public string get_decalLayerName2() { }

	public string get_decalLayerName3() { }

	public string get_decalLayerName4() { }

	public string get_decalLayerName5() { }

	public string get_decalLayerName6() { }

	public string get_decalLayerName7() { }

	public string get_lightLayerName0() { }

	public string get_lightLayerName1() { }

	public string get_lightLayerName2() { }

	public string get_lightLayerName3() { }

	public string get_lightLayerName4() { }

	public string get_lightLayerName5() { }

	public string get_lightLayerName6() { }

	public string get_lightLayerName7() { }

	public bool get_supportMSAA() { }

	internal bool get_supportProbeVolume() { }

	public bool get_supportRuntimeDebugDisplay() { }

	internal static RenderPipelineSettings NewDefault() { }

	public void set_decalLayerName0(string value) { }

	public void set_decalLayerName1(string value) { }

	public void set_decalLayerName2(string value) { }

	public void set_decalLayerName3(string value) { }

	public void set_decalLayerName4(string value) { }

	public void set_decalLayerName5(string value) { }

	public void set_decalLayerName6(string value) { }

	public void set_decalLayerName7(string value) { }

	public void set_lightLayerName0(string value) { }

	public void set_lightLayerName1(string value) { }

	public void set_lightLayerName2(string value) { }

	public void set_lightLayerName3(string value) { }

	public void set_lightLayerName4(string value) { }

	public void set_lightLayerName5(string value) { }

	public void set_lightLayerName6(string value) { }

	public void set_lightLayerName7(string value) { }

	public void set_supportRuntimeDebugDisplay(bool value) { }

	internal bool SupportsAlpha() { }

}

