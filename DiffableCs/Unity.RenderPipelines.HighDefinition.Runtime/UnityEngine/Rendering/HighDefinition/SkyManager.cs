namespace UnityEngine.Rendering.HighDefinition;

internal class SkyManager
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__55_0; //Field offset: 0x8
		public static Func<Type, Boolean> <>9__56_0; //Field offset: 0x10
		public static RenderFunc<SetGlobalSkyDataPassData> <>9__59_0; //Field offset: 0x18
		public static RenderFunc<RenderSkyToCubemapPassData> <>9__79_0; //Field offset: 0x20
		public static RenderFunc<UpdateAmbientProbePassData> <>9__82_0; //Field offset: 0x28
		public static RenderFunc<SkyEnvironmentConvolutionPassData> <>9__85_0; //Field offset: 0x30
		public static RenderFunc<RenderSkyPassData> <>9__100_0; //Field offset: 0x38
		public static RenderFunc<RenderSkyPassData> <>9__102_0; //Field offset: 0x40
		public static RenderFunc<OpaqueAtmosphericScatteringPassData> <>9__104_0; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal void <PreRenderSky>b__100_0(RenderSkyPassData data, RenderGraphContext ctx) { }

		internal void <RenderCubemapGGXConvolution>b__85_0(SkyEnvironmentConvolutionPassData data, RenderGraphContext ctx) { }

		internal void <RenderOpaqueAtmosphericScattering>b__104_0(OpaqueAtmosphericScatteringPassData data, RenderGraphContext ctx) { }

		internal void <RenderSky>b__102_0(RenderSkyPassData data, RenderGraphContext ctx) { }

		internal void <RenderSkyToCubemap>b__79_0(RenderSkyToCubemapPassData data, RenderGraphContext ctx) { }

		internal void <SetGlobalSkyData>b__59_0(SetGlobalSkyDataPassData data, RenderGraphContext ctx) { }

		internal void <UpdateAmbientProbe>b__82_0(UpdateAmbientProbePassData data, RenderGraphContext ctx) { }

		internal bool <UpdateCloudTypes>b__56_0(Type t) { }

		internal bool <UpdateSkyTypes>b__55_0(Type t) { }

	}

	private class OpaqueAtmosphericScatteringPassData
	{
		public TextureHandle colorBuffer; //Field offset: 0x10
		public TextureHandle depthTexture; //Field offset: 0x18
		public TextureHandle volumetricLighting; //Field offset: 0x20
		public TextureHandle depthBuffer; //Field offset: 0x28
		public TextureHandle intermediateTexture; //Field offset: 0x30
		public Matrix4x4 pixelCoordToViewDirWS; //Field offset: 0x38
		public Material opaqueAtmosphericalScatteringMaterial; //Field offset: 0x78
		public bool pbrFog; //Field offset: 0x80
		public bool msaa; //Field offset: 0x81

		public OpaqueAtmosphericScatteringPassData() { }

	}

	private class RenderSkyPassData
	{
		public BuiltinSkyParameters builtinParameters; //Field offset: 0x10
		public TextureHandle colorBuffer; //Field offset: 0x18
		public TextureHandle cloudOpacityBuffer; //Field offset: 0x20
		public TextureHandle depthBuffer; //Field offset: 0x28
		public SkyUpdateContext skyContext; //Field offset: 0x30
		public bool renderSunDisk; //Field offset: 0x38

		public RenderSkyPassData() { }

	}

	private class RenderSkyToCubemapPassData
	{
		public BuiltinSkyParameters builtinParameters; //Field offset: 0x10
		public SkyRenderer skyRenderer; //Field offset: 0x18
		public CloudRenderer cloudRenderer; //Field offset: 0x20
		public Matrix4x4[] cameraViewMatrices; //Field offset: 0x28
		public Matrix4x4[] facePixelCoordToViewDirMatrices; //Field offset: 0x30
		public bool includeSunInBaking; //Field offset: 0x38
		public TextureHandle output; //Field offset: 0x3C

		public RenderSkyToCubemapPassData() { }

	}

	private class SetGlobalSkyDataPassData
	{
		public BuiltinSkyParameters builtinParameters; //Field offset: 0x10
		public SkyRenderer skyRenderer; //Field offset: 0x18

		public SetGlobalSkyDataPassData() { }

	}

	private class SkyEnvironmentConvolutionPassData
	{
		public TextureHandle input; //Field offset: 0x10
		public TextureHandle intermediateTexture; //Field offset: 0x18
		public CubemapArray output; //Field offset: 0x20
		public IBLFilterBSDF[] bsdfs; //Field offset: 0x28

		public SkyEnvironmentConvolutionPassData() { }

	}

	private class UpdateAmbientProbePassData
	{
		public ComputeShader computeAmbientProbeCS; //Field offset: 0x10
		public int computeAmbientProbeKernel; //Field offset: 0x18
		public TextureHandle skyCubemap; //Field offset: 0x1C
		public ComputeBuffer ambientProbeResult; //Field offset: 0x28
		public ComputeBuffer diffuseAmbientProbeResult; //Field offset: 0x30
		public ComputeBuffer volumetricAmbientProbeResult; //Field offset: 0x38
		public ComputeBufferHandle scratchBuffer; //Field offset: 0x40
		public Vector4 fogParameters; //Field offset: 0x48
		public Action<AsyncGPUReadbackRequest> callback; //Field offset: 0x58

		public UpdateAmbientProbePassData() { }

	}

	private static Dictionary<Int32, Type> m_SkyTypesDict; //Field offset: 0x0
	private static Dictionary<Int32, Type> m_CloudTypesDict; //Field offset: 0x8
	private static List<StaticLightingSky> m_StaticLightingSkies; //Field offset: 0x10
	private static bool logOnce; //Field offset: 0x18
	private static readonly int s_AmbientProbeOutputBufferParam; //Field offset: 0x1C
	private static readonly int s_VolumetricAmbientProbeOutputBufferParam; //Field offset: 0x20
	private static readonly int s_DiffuseAmbientProbeOutputBufferParam; //Field offset: 0x24
	private static readonly int s_ScratchBufferParam; //Field offset: 0x28
	private static readonly int s_AmbientProbeInputCubemap; //Field offset: 0x2C
	private static readonly int s_FogParameters; //Field offset: 0x30
	private Material m_StandardSkyboxMaterial; //Field offset: 0x10
	private Material m_BlitCubemapMaterial; //Field offset: 0x18
	private Material m_OpaqueAtmScatteringMaterial; //Field offset: 0x20
	private SphericalHarmonicsL2 m_BlackAmbientProbe; //Field offset: 0x28
	private bool m_UpdateRequired; //Field offset: 0x94
	private bool m_StaticSkyUpdateRequired; //Field offset: 0x95
	private int m_Resolution; //Field offset: 0x98
	private int m_LowResolution; //Field offset: 0x9C
	private SkyUpdateContext m_StaticLightingSky; //Field offset: 0xA0
	[CompilerGenerated]
	private VolumeStack <lightingOverrideVolumeStack>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private LayerMask <lightingOverrideLayerMask>k__BackingField; //Field offset: 0xB0
	private IBLFilterBSDF[] m_IBLFilterArray; //Field offset: 0xB8
	private Vector4 m_CubemapScreenSize; //Field offset: 0xC0
	private Vector4 m_LowResCubemapScreenSize; //Field offset: 0xD0
	private Matrix4x4[] m_FacePixelCoordToViewDirMatrices; //Field offset: 0xE0
	private Matrix4x4[] m_FacePixelCoordToViewDirMatricesLowRes; //Field offset: 0xE8
	private Matrix4x4[] m_CameraRelativeViewMatrices; //Field offset: 0xF0
	private BuiltinSkyParameters m_BuiltinParameters; //Field offset: 0xF8
	private ComputeShader m_ComputeAmbientProbeCS; //Field offset: 0x100
	private int m_ComputeAmbientProbeKernel; //Field offset: 0x108
	private int m_ComputeAmbientProbeVolumetricKernel; //Field offset: 0x10C
	private int m_ComputeAmbientProbeCloudsKernel; //Field offset: 0x110
	private CubemapArray m_BlackCubemapArray; //Field offset: 0x118
	private ComputeBuffer m_BlackAmbientProbeBuffer; //Field offset: 0x120
	private DynamicArray<CachedSkyContext> m_CachedSkyContexts; //Field offset: 0x128
	private DebugDisplaySettings m_CurrentDebugDisplaySettings; //Field offset: 0x130
	private Light m_CurrentSunLight; //Field offset: 0x138
	private TextureHandle m_CloudOpacity; //Field offset: 0x140

	public TextureHandle cloudOpacity
	{
		 get { } //Length: 8
	}

	public static Dictionary<Int32, Type> cloudTypesDict
	{
		 get { } //Length: 160
	}

	public private LayerMask lightingOverrideLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private VolumeStack lightingOverrideVolumeStack
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public static Dictionary<Int32, Type> skyTypesDict
	{
		 get { } //Length: 157
	}

	private static SkyManager() { }

	public SkyManager() { }

	private bool AcquireSkyRenderingContext(SkyUpdateContext updateContext, int newHash, string name = "", bool supportConvolution = true) { }

	private void AllocateNewRenderingContext(SkyUpdateContext skyContext, int slot, int newHash, bool supportConvolution, in SphericalHarmonicsL2 previousAmbientProbe, string name) { }

	private void BlitCubemap(CommandBuffer cmd, Cubemap source, RenderTexture dest) { }

	public void Build(HDRenderPipelineAsset hdAsset, HDRenderPipelineRuntimeResources defaultResources, IBLFilterBSDF[] iblFilterBSDFArray) { }

	private bool CachedContextNeedsCleanup(SkyUpdateContext skyContext) { }

	public void Cleanup() { }

	private int ComputeSkyHash(HDCamera camera, SkyUpdateContext skyContext, Light sunLight, SkyAmbientMode ambientMode, bool staticSky = false) { }

	public Texture2D ExportSkyToTexture(Camera camera) { }

	protected virtual void Finalize() { }

	private TextureHandle GenerateSkyCubemap(RenderGraph renderGraph, HDCamera hdCamera, SkyUpdateContext skyContext, ComputeBuffer cloudsProbeBuffer) { }

	public TextureHandle get_cloudOpacity() { }

	public static Dictionary<Int32, Type> get_cloudTypesDict() { }

	[CompilerGenerated]
	public LayerMask get_lightingOverrideLayerMask() { }

	[CompilerGenerated]
	public VolumeStack get_lightingOverrideVolumeStack() { }

	public static Dictionary<Int32, Type> get_skyTypesDict() { }

	private SphericalHarmonicsL2 GetAmbientProbe(SkyUpdateContext skyContext) { }

	internal SphericalHarmonicsL2 GetAmbientProbe(HDCamera hdCamera) { }

	internal static CloudSettings GetCloudSetting(VolumeStack stack) { }

	internal ComputeBuffer GetDiffuseAmbientProbeBuffer(HDCamera hdCamera) { }

	private ComputeBuffer GetDiffuseAmbientProbeBuffer(SkyUpdateContext skyContext) { }

	private SkyUpdateContext GetLightingSky(HDCamera hdCamera) { }

	private Texture GetReflectionTexture(SkyUpdateContext skyContext) { }

	private Texture GetSkyCubemap(SkyUpdateContext skyContext) { }

	public Texture GetSkyReflection(HDCamera hdCamera) { }

	internal static SkySettings GetSkySetting(VolumeStack stack) { }

	public static StaticLightingSky GetStaticLightingSky() { }

	private int GetSunLightHashCode(Light light) { }

	private ComputeBuffer GetVolumetricAmbientProbeBuffer(SkyUpdateContext skyContext) { }

	internal ComputeBuffer GetVolumetricAmbientProbeBuffer(HDCamera hdCamera) { }

	internal static VolumetricClouds GetVolumetricClouds(VolumeStack stack) { }

	internal bool HasSetValidAmbientProbe(HDCamera hdCamera) { }

	private void InitializeBlackCubemapArray() { }

	private bool IsCachedContextValid(SkyUpdateContext skyContext) { }

	public bool IsLightingSkyValid(HDCamera hdCamera) { }

	public bool IsVisualSkyValid(HDCamera hdCamera) { }

	public void PreRenderSky(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle normalBuffer, TextureHandle depthBuffer) { }

	public static void RegisterStaticLightingSky(StaticLightingSky staticLightingSky) { }

	internal void ReleaseCachedContext(int id) { }

	private void RenderCubemapGGXConvolution(RenderGraph renderGraph, TextureHandle input, CubemapArray output) { }

	public void RenderOpaqueAtmosphericScattering(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthTexture, TextureHandle volumetricLighting, TextureHandle depthBuffer) { }

	public void RenderSky(RenderGraph renderGraph, HDCamera hdCamera, TextureHandle colorBuffer, TextureHandle depthBuffer, string passName, ProfilingSampler sampler = null) { }

	internal void RenderSkyAmbientProbe(RenderGraph renderGraph, SkyUpdateContext skyContext, HDCamera hdCamera, ComputeBuffer probeBuffer, bool renderBackgroundClouds, HDProfileId profileId, float dimmer = 1, float anisotropy = 0,7) { }

	private void RenderSkyToCubemap(RenderGraph renderGraph, SkyUpdateContext skyContext, HDCamera hdCamera, TextureHandle cubemap, Matrix4x4[] pixelCoordToViewDir, bool renderBackgroundClouds, HDProfileId profileId) { }

	public void RequestEnvironmentUpdate() { }

	internal void RequestStaticEnvironmentUpdate() { }

	private bool RequiresPreRenderSky(HDCamera hdCamera) { }

	[CompilerGenerated]
	private void set_lightingOverrideLayerMask(LayerMask value) { }

	[CompilerGenerated]
	private void set_lightingOverrideVolumeStack(VolumeStack value) { }

	private void SetGlobalSkyData(RenderGraph renderGraph, SkyUpdateContext skyContext, BuiltinSkyParameters builtinParameters) { }

	internal void SetupAmbientProbe(HDCamera hdCamera) { }

	public bool TryGetCloudSettings(HDCamera hdCamera, out CloudSettings cloudSettings, out CloudRenderer cloudRenderer) { }

	public static void UnRegisterStaticLightingSky(StaticLightingSky staticLightingSky) { }

	internal void UpdateAmbientProbe(RenderGraph renderGraph, TextureHandle skyCubemap, bool outputForClouds, ComputeBuffer ambientProbeResult, ComputeBuffer diffuseAmbientProbeResult, ComputeBuffer volumetricAmbientProbeResult, Vector4 fogParameters, Action<AsyncGPUReadbackRequest> callback) { }

	private static void UpdateBuiltinParameters(ref BuiltinSkyParameters builtinParameters, SkyUpdateContext skyContext, HDCamera hdCamera, Light sunLight, DebugDisplaySettings debugSettings) { }

	private static void UpdateCloudTypes() { }

	public void UpdateCurrentSkySettings(HDCamera hdCamera) { }

	private void UpdateEnvironment(RenderGraph renderGraph, HDCamera hdCamera, SkyUpdateContext skyContext, Light sunLight, bool updateRequired, bool updateAmbientProbe, bool staticSky, SkyAmbientMode ambientMode) { }

	public void UpdateEnvironment(RenderGraph renderGraph, HDCamera hdCamera, Light sunLight, DebugDisplaySettings debugSettings) { }

	private static void UpdateSkyTypes() { }

}

