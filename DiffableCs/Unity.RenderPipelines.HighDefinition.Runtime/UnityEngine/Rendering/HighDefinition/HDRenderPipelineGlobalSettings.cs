namespace UnityEngine.Rendering.HighDefinition;

internal class HDRenderPipelineGlobalSettings : RenderPipelineGlobalSettings, IVersionable<Version>, IMigratableAsset, IShaderVariantSettings
{
	private enum Version
	{
		First = 0,
		UpdateMSAA = 1,
		UpdateLensFlare = 2,
		MovedSupportRuntimeDebugDisplayToGlobalSettings = 3,
		DisableAutoRegistration = 4,
		MoveDiffusionProfilesToVolume = 5,
	}

	private static HDRenderPipelineGlobalSettings cachedInstance; //Field offset: 0x0
	private static readonly String[] k_DefaultLightLayerNames; //Field offset: 0x8
	private static readonly String[] k_DefaultDecalLayerNames; //Field offset: 0x10
	private static readonly DiffusionProfileSettings[] kEmptyProfiles; //Field offset: 0x18
	private static Version[] skipedStepWhenCreatedFromHDRPAsset; //Field offset: 0x20
	private Volume s_DefaultVolume; //Field offset: 0x18
	[FormerlySerializedAs("m_VolumeProfileDefault")]
	[SerializeField]
	private VolumeProfile m_DefaultVolumeProfile; //Field offset: 0x20
	[SerializeField]
	private FrameSettings m_RenderingPathDefaultCameraFrameSettings; //Field offset: 0x28
	[SerializeField]
	private FrameSettings m_RenderingPathDefaultBakedOrCustomReflectionFrameSettings; //Field offset: 0x68
	[SerializeField]
	private FrameSettings m_RenderingPathDefaultRealtimeReflectionFrameSettings; //Field offset: 0xA8
	[SerializeField]
	private HDRenderPipelineRuntimeResources m_RenderPipelineResources; //Field offset: 0xE8
	[SerializeField]
	private HDRenderPipelineRayTracingResources m_RenderPipelineRayTracingResources; //Field offset: 0xF0
	[SerializeField]
	internal List<String> beforeTransparentCustomPostProcesses; //Field offset: 0xF8
	[SerializeField]
	internal List<String> beforePostProcessCustomPostProcesses; //Field offset: 0x100
	[SerializeField]
	internal List<String> afterPostProcessBlursCustomPostProcesses; //Field offset: 0x108
	[SerializeField]
	internal List<String> afterPostProcessCustomPostProcesses; //Field offset: 0x110
	[SerializeField]
	internal List<String> beforeTAACustomPostProcesses; //Field offset: 0x118
	public string lightLayerName0; //Field offset: 0x120
	public string lightLayerName1; //Field offset: 0x128
	public string lightLayerName2; //Field offset: 0x130
	public string lightLayerName3; //Field offset: 0x138
	public string lightLayerName4; //Field offset: 0x140
	public string lightLayerName5; //Field offset: 0x148
	public string lightLayerName6; //Field offset: 0x150
	public string lightLayerName7; //Field offset: 0x158
	private String[] m_LightLayerNames; //Field offset: 0x160
	private String[] m_PrefixedLightLayerNames; //Field offset: 0x168
	public string decalLayerName0; //Field offset: 0x170
	public string decalLayerName1; //Field offset: 0x178
	public string decalLayerName2; //Field offset: 0x180
	public string decalLayerName3; //Field offset: 0x188
	public string decalLayerName4; //Field offset: 0x190
	public string decalLayerName5; //Field offset: 0x198
	public string decalLayerName6; //Field offset: 0x1A0
	public string decalLayerName7; //Field offset: 0x1A8
	private String[] m_DecalLayerNames; //Field offset: 0x1B0
	private String[] m_PrefixedDecalLayerNames; //Field offset: 0x1B8
	private String[] m_RenderingLayerNames; //Field offset: 0x1C0
	private String[] m_PrefixedRenderingLayerNames; //Field offset: 0x1C8
	[SerializeField]
	internal LensAttenuationMode lensAttenuationMode; //Field offset: 0x1D0
	[SerializeField]
	internal ColorGradingSpace colorGradingSpace; //Field offset: 0x1D4
	[FormerlySerializedAs("diffusionProfileSettingsList")]
	[SerializeField]
	internal DiffusionProfileSettings[] m_ObsoleteDiffusionProfileSettingsList; //Field offset: 0x1D8
	[SerializeField]
	internal bool rendererListCulling; //Field offset: 0x1E0
	[SerializeField]
	internal string DLSSProjectId; //Field offset: 0x1E8
	[SerializeField]
	internal bool useDLSSCustomProjectId; //Field offset: 0x1F0
	[SerializeField]
	internal bool supportProbeVolumes; //Field offset: 0x1F1
	public bool supportRuntimeDebugDisplay; //Field offset: 0x1F2
	public bool autoRegisterDiffusionProfiles; //Field offset: 0x1F3
	[SerializeField]
	internal ProbeVolumeSceneData apvScenesData; //Field offset: 0x1F8
	[SerializeField]
	private Version m_Version; //Field offset: 0x200
	[FormerlySerializedAs("shaderVariantLogLevel")]
	[SerializeField]
	internal ShaderVariantLogLevel m_ShaderVariantLogLevel; //Field offset: 0x204
	[SerializeField]
	internal bool m_ExportShaderVariants; //Field offset: 0x208

	public String[] decalLayerNames
	{
		 get { } //Length: 377
	}

	internal DiffusionProfileSettings[] diffusionProfileSettingsList
	{
		internal get { } //Length: 434
		internal set { } //Length: 372
	}

	public override bool exportShaderVariants
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public static HDRenderPipelineGlobalSettings instance
	{
		 get { } //Length: 841
	}

	public String[] lightLayerNames
	{
		 get { } //Length: 377
	}

	public String[] prefixedDecalLayerNames
	{
		 get { } //Length: 52
	}

	public String[] prefixedLightLayerNames
	{
		 get { } //Length: 52
	}

	public String[] prefixedRenderingLayerMaskNames
	{
		 get { } //Length: 52
	}

	private String[] prefixedRenderingLayerNames
	{
		private get { } //Length: 52
	}

	public String[] renderingLayerMaskNames
	{
		 get { } //Length: 52
	}

	private String[] renderingLayerNames
	{
		private get { } //Length: 52
	}

	internal HDRenderPipelineRayTracingResources renderPipelineRayTracingResources
	{
		internal get { } //Length: 8
	}

	internal HDRenderPipelineRuntimeResources renderPipelineResources
	{
		internal get { } //Length: 8
	}

	public override ShaderVariantLogLevel shaderVariantLogLevel
	{
		 get { } //Length: 7
		 set { } //Length: 7
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineGlobalSettings.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	internal VolumeProfile volumeProfile
	{
		internal get { } //Length: 5
		internal set { } //Length: 82
	}

	private static HDRenderPipelineGlobalSettings() { }

	public HDRenderPipelineGlobalSettings() { }

	public String[] get_decalLayerNames() { }

	internal DiffusionProfileSettings[] get_diffusionProfileSettingsList() { }

	public override bool get_exportShaderVariants() { }

	public static HDRenderPipelineGlobalSettings get_instance() { }

	public String[] get_lightLayerNames() { }

	public String[] get_prefixedDecalLayerNames() { }

	public String[] get_prefixedLightLayerNames() { }

	public String[] get_prefixedRenderingLayerMaskNames() { }

	private String[] get_prefixedRenderingLayerNames() { }

	public String[] get_renderingLayerMaskNames() { }

	private String[] get_renderingLayerNames() { }

	internal HDRenderPipelineRayTracingResources get_renderPipelineRayTracingResources() { }

	internal HDRenderPipelineRuntimeResources get_renderPipelineResources() { }

	public override ShaderVariantLogLevel get_shaderVariantLogLevel() { }

	internal VolumeProfile get_volumeProfile() { }

	internal FrameSettings GetDefaultFrameSettings(FrameSettingsRenderType type) { }

	internal ProbeVolumeSceneData GetOrCreateAPVSceneData() { }

	internal Volume GetOrCreateDefaultVolume() { }

	internal VolumeProfile GetOrCreateDefaultVolumeProfile() { }

	internal DiffusionProfileList GetOrCreateDiffusionProfileList() { }

	public bool IsCustomPostProcessRegistered(Type customPostProcessType) { }

	internal void ResetRenderingLayerNames(bool lightLayers, bool decalLayers) { }

	internal void set_diffusionProfileSettingsList(DiffusionProfileSettings[] value) { }

	public override void set_exportShaderVariants(bool value) { }

	public override void set_shaderVariantLogLevel(ShaderVariantLogLevel value) { }

	internal void set_volumeProfile(VolumeProfile value) { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineGlobalSettings.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineGlobalSettings.Version>.set_version(Version value) { }

	internal static void UpdateGraphicsSettings(HDRenderPipelineGlobalSettings newSettings) { }

	internal void UpdateRenderingLayerNames() { }

}

