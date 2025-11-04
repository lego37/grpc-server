namespace UnityEngine.Rendering.HighDefinition;

public class HDRenderPipelineAsset : RenderPipelineAsset, IVirtualTexturingEnabledRenderPipeline, IVersionable<Version>, IMigratableAsset
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ReflectionProbeTextureCacheResolution, Int32> <>9__69_19; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__69_0(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_1(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_10(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_11(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_12(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_13(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_14(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_15(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_16(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_17(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_18(HDRenderPipelineAsset data) { }

		internal int <.cctor>b__69_19(ReflectionProbeTextureCacheResolution r) { }

		internal void <.cctor>b__69_2(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_3(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_4(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_5(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_6(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_7(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_8(HDRenderPipelineAsset data) { }

		internal void <.cctor>b__69_9(HDRenderPipelineAsset data) { }

	}

	private enum Version
	{
		None = 0,
		First = 1,
		UpgradeFrameSettingsToStruct = 2,
		AddAfterPostProcessFrameSetting = 3,
		AddFrameSettingSpecularLighting = 5,
		AddReflectionSettings = 6,
		AddPostProcessFrameSettings = 7,
		AddRayTracingFrameSettings = 8,
		AddFrameSettingDirectSpecularLighting = 9,
		AddCustomPostprocessAndCustomPass = 10,
		ScalableSettingsRefactor = 11,
		ShadowFilteringVeryHighQualityRemoval = 12,
		SeparateColorGradingAndTonemappingFrameSettings = 13,
		ReplaceTextureArraysByAtlasForCookieAndPlanar = 14,
		AddedAdaptiveSSS = 15,
		RemoveCookieCubeAtlasToOctahedral2D = 16,
		RoughDistortion = 17,
		VirtualTexturing = 18,
		AddedHDRenderPipelineGlobalSettings = 19,
		DecalSurfaceGradient = 20,
		RemovalOfUpscaleFilter = 21,
		CombinedPlanarAndCubemapReflectionAtlases = 22,
	}

	private static readonly MigrationDescription<Version, HDRenderPipelineAsset> k_Migration; //Field offset: 0x0
	internal bool isInOnValidateCall; //Field offset: 0x18
	[CompilerGenerated]
	private bool <frameSettingsHistory>k__BackingField; //Field offset: 0x19
	[FormerlySerializedAs("renderPipelineSettings")]
	[SerializeField]
	private RenderPipelineSettings m_RenderPipelineSettings; //Field offset: 0x20
	[SerializeField]
	internal bool allowShaderVariantStripping; //Field offset: 0x278
	[SerializeField]
	internal bool enableSRPBatcher; //Field offset: 0x279
	[FormerlySerializedAs("materialQualityLevels")]
	public MaterialQuality availableMaterialQualityLevels; //Field offset: 0x27C
	[FormerlySerializedAs("m_CurrentMaterialQualityLevel")]
	[SerializeField]
	private MaterialQuality m_DefaultMaterialQualityLevel; //Field offset: 0x280
	[Obsolete("Use HDRP Global Settings' diffusionProfileSettingsList instead")]
	[SerializeField]
	internal DiffusionProfileSettings diffusionProfileSettings; //Field offset: 0x288
	[SerializeField]
	internal VirtualTexturingSettingsSRP virtualTexturingSettings; //Field offset: 0x290
	[SerializeField]
	private bool m_UseRenderGraph; //Field offset: 0x298
	[SerializeField]
	private Version m_Version; //Field offset: 0x29C
	[FormerlySerializedAs("serializedFrameSettings")]
	[FormerlySerializedAs("m_FrameSettings")]
	[Obsolete("For data migration")]
	[SerializeField]
	private ObsoleteFrameSettings m_ObsoleteFrameSettings; //Field offset: 0x2A0
	[FormerlySerializedAs("m_BakedOrCustomReflectionFrameSettings")]
	[Obsolete("For data migration")]
	[SerializeField]
	private ObsoleteFrameSettings m_ObsoleteBakedOrCustomReflectionFrameSettings; //Field offset: 0x2A8
	[FormerlySerializedAs("m_RealtimeReflectionFrameSettings")]
	[Obsolete("For data migration")]
	[SerializeField]
	private ObsoleteFrameSettings m_ObsoleteRealtimeReflectionFrameSettings; //Field offset: 0x2B0
	[FormerlySerializedAs("m_DefaultVolumeProfile")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal VolumeProfile m_ObsoleteDefaultVolumeProfile; //Field offset: 0x2B8
	[FormerlySerializedAs("m_DefaultLookDevProfile")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal VolumeProfile m_ObsoleteDefaultLookDevProfile; //Field offset: 0x2C0
	[FormerlySerializedAs("m_RenderingPathDefaultCameraFrameSettings")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal FrameSettings m_ObsoleteFrameSettingsMovedToDefaultSettings; //Field offset: 0x2C8
	[FormerlySerializedAs("m_RenderingPathDefaultBakedOrCustomReflectionFrameSettings")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal FrameSettings m_ObsoleteBakedOrCustomReflectionFrameSettingsMovedToDefaultSettings; //Field offset: 0x308
	[FormerlySerializedAs("m_RenderingPathDefaultRealtimeReflectionFrameSettings")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal FrameSettings m_ObsoleteRealtimeReflectionFrameSettingsMovedToDefaultSettings; //Field offset: 0x348
	[FormerlySerializedAs("m_RenderPipelineResources")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal HDRenderPipelineRuntimeResources m_ObsoleteRenderPipelineResources; //Field offset: 0x388
	[FormerlySerializedAs("m_RenderPipelineRayTracingResources")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal HDRenderPipelineRayTracingResources m_ObsoleteRenderPipelineRayTracingResources; //Field offset: 0x390
	[FormerlySerializedAs("beforeTransparentCustomPostProcesses")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal List<String> m_ObsoleteBeforeTransparentCustomPostProcesses; //Field offset: 0x398
	[FormerlySerializedAs("beforePostProcessCustomPostProcesses")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal List<String> m_ObsoleteBeforePostProcessCustomPostProcesses; //Field offset: 0x3A0
	[FormerlySerializedAs("afterPostProcessCustomPostProcesses")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal List<String> m_ObsoleteAfterPostProcessCustomPostProcesses; //Field offset: 0x3A8
	[FormerlySerializedAs("beforeTAACustomPostProcesses")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal List<String> m_ObsoleteBeforeTAACustomPostProcesses; //Field offset: 0x3B0
	[FormerlySerializedAs("shaderVariantLogLevel")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal int m_ObsoleteShaderVariantLogLevel; //Field offset: 0x3B8
	[FormerlySerializedAs("m_LensAttenuation")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal LensAttenuationMode m_ObsoleteLensAttenuation; //Field offset: 0x3BC
	[FormerlySerializedAs("diffusionProfileSettingsList")]
	[Obsolete("Moved from HDRPAsset to HDGlobal Settings")]
	[SerializeField]
	internal DiffusionProfileSettings[] m_ObsoleteDiffusionProfileSettingsList; //Field offset: 0x3C0

	public RenderPipelineSettings currentPlatformRenderPipelineSettings
	{
		 get { } //Length: 162
		 set { } //Length: 245
	}

	public String[] decalLayerNames
	{
		 get { } //Length: 457
	}

	public MaterialQuality defaultMaterialQualityLevel
	{
		 get { } //Length: 7
	}

	public virtual Shader defaultShader
	{
		 get { } //Length: 112
	}

	internal bool frameSettingsHistory
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	private HDRenderPipelineGlobalSettings globalSettings
	{
		private get { } //Length: 69
	}

	public String[] lightLayerNames
	{
		 get { } //Length: 457
	}

	public virtual String[] prefixedRenderingLayerMaskNames
	{
		 get { } //Length: 113
	}

	internal ReflectionSystemParameters reflectionSystemParameters
	{
		internal get { } //Length: 24
	}

	public virtual String[] renderingLayerMaskNames
	{
		 get { } //Length: 113
	}

	internal HDRenderPipelineRuntimeResources renderPipelineResources
	{
		internal get { } //Length: 87
	}

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineAsset.Version>.version
	{
		private get { } //Length: 7
		private set { } //Length: 7
	}

	internal bool useRenderGraph
	{
		internal get { } //Length: 8
		internal set { } //Length: 7
	}

	public override bool virtualTexturingEnabled
	{
		 get { } //Length: 3
	}

	private static HDRenderPipelineAsset() { }

	private HDRenderPipelineAsset() { }

	protected virtual RenderPipeline CreatePipeline() { }

	public RenderPipelineSettings get_currentPlatformRenderPipelineSettings() { }

	public String[] get_decalLayerNames() { }

	public MaterialQuality get_defaultMaterialQualityLevel() { }

	public virtual Shader get_defaultShader() { }

	[CompilerGenerated]
	internal bool get_frameSettingsHistory() { }

	private HDRenderPipelineGlobalSettings get_globalSettings() { }

	public String[] get_lightLayerNames() { }

	public virtual String[] get_prefixedRenderingLayerMaskNames() { }

	internal ReflectionSystemParameters get_reflectionSystemParameters() { }

	public virtual String[] get_renderingLayerMaskNames() { }

	internal HDRenderPipelineRuntimeResources get_renderPipelineResources() { }

	internal bool get_useRenderGraph() { }

	public override bool get_virtualTexturingEnabled() { }

	private bool Migrate() { }

	private void OnEnable() { }

	protected virtual void OnValidate() { }

	private void Reset() { }

	public void set_currentPlatformRenderPipelineSettings(RenderPipelineSettings value) { }

	[CompilerGenerated]
	internal void set_frameSettingsHistory(bool value) { }

	internal void set_useRenderGraph(bool value) { }

	internal void TurnOffRayTracing() { }

	private override Version UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineAsset.Version>.get_version() { }

	private override void UnityEngine.Rendering.HighDefinition.IVersionable<UnityEngine.Rendering.HighDefinition.HDRenderPipelineAsset.Version>.set_version(Version value) { }

}

