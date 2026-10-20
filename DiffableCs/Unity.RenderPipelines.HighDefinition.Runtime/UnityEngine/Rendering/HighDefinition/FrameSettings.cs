namespace UnityEngine.Rendering.HighDefinition;

[DebuggerDisplay("{bitDatas.humanizedData}")]
[DebuggerTypeProxy(typeof(FrameSettingsDebugView))]
public struct FrameSettings
{
	[DebuggerDisplay("{m_Value}", Name = "{m_Label,nq}")]
	public class DebuggerEntry
	{
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private string m_Label; //Field offset: 0x10
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private object m_Value; //Field offset: 0x18

		public DebuggerEntry(string label, object value) { }

	}

	[DebuggerDisplay(null, Name = "{m_GroupName,nq}")]
	public class DebuggerGroup
	{
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private string m_GroupName; //Field offset: 0x10
		[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
		public DebuggerEntry[] m_Entries; //Field offset: 0x18

		public DebuggerGroup(string groupName, DebuggerEntry[] entries) { }

	}

	public class FrameSettingsDebugView
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<FrameSettingsFieldAttribute, Boolean> <>9__4_0; //Field offset: 0x8
			public static Func<FrameSettingsFieldAttribute, Int32> <>9__4_1; //Field offset: 0x10
			public static Func<KeyValuePair`2<FrameSettingsField, FrameSettingsFieldAttribute>, Int32> <>9__4_5; //Field offset: 0x18
			public static Func<FrameSettingsField, Boolean> <>9__4_2; //Field offset: 0x20

			private static <>c() { }

			public <>c() { }

			internal bool <get_Keys>b__4_0(FrameSettingsFieldAttribute a) { }

			internal int <get_Keys>b__4_1(FrameSettingsFieldAttribute a) { }

			internal bool <get_Keys>b__4_2(FrameSettingsField fs) { }

			internal int <get_Keys>b__4_5(KeyValuePair<FrameSettingsField, FrameSettingsFieldAttribute> pair) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public int groupIndex; //Field offset: 0x10

			public <>c__DisplayClass4_0() { }

			internal bool <get_Keys>b__4(KeyValuePair<FrameSettingsField, FrameSettingsFieldAttribute> pair) { }

		}

		private const int numberOfNonBitValues = 2; //Field offset: 0x0
		private FrameSettings m_FrameSettings; //Field offset: 0x10

		[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
		public DebuggerGroup[] Keys
		{
			 get { } //Length: 7671
		}

		public FrameSettingsDebugView(FrameSettings frameSettings) { }

		[CompilerGenerated]
		private DebuggerEntry <get_Keys>b__4_3(FrameSettingsField fs) { }

		[CompilerGenerated]
		private DebuggerEntry <get_Keys>b__4_6(KeyValuePair<FrameSettingsField, FrameSettingsFieldAttribute> kvp) { }

		public DebuggerGroup[] get_Keys() { }

	}

	[SerializeField]
	private BitArray128 bitDatas; //Field offset: 0x0
	[SerializeField]
	public float lodBias; //Field offset: 0x10
	[SerializeField]
	public LODBiasMode lodBiasMode; //Field offset: 0x14
	[SerializeField]
	public int lodBiasQualityLevel; //Field offset: 0x18
	[SerializeField]
	public int maximumLODLevel; //Field offset: 0x1C
	[SerializeField]
	public MaximumLODLevelMode maximumLODLevelMode; //Field offset: 0x20
	[SerializeField]
	public int maximumLODLevelQualityLevel; //Field offset: 0x24
	[SerializeField]
	public SssQualityMode sssQualityMode; //Field offset: 0x28
	[SerializeField]
	public int sssQualityLevel; //Field offset: 0x2C
	[SerializeField]
	public int sssCustomSampleBudget; //Field offset: 0x30
	[SerializeField]
	public MSAAMode msaaMode; //Field offset: 0x34
	internal int sssResolvedSampleBudget; //Field offset: 0x38
	public MaterialQuality materialQuality; //Field offset: 0x3C

	private bool asyncEnabled
	{
		private get { } //Length: 164
	}

	internal bool fptl
	{
		internal get { } //Length: 28
	}

	public LitShaderMode litShaderMode
	{
		 get { } //Length: 14
		 set { } //Length: 26
	}

	internal float specularGlobalDimmer
	{
		internal get { } //Length: 30
	}

	internal static void AggregateFrameSettings(ref FrameSettings aggregatedFrameSettings, Camera camera, HDAdditionalCameraData additionalData, HDRenderPipelineAsset hdrpAsset) { }

	internal static void AggregateFrameSettings(ref FrameSettings aggregatedFrameSettings, Camera camera, HDAdditionalCameraData additionalData, ref FrameSettings defaultFrameSettings, RenderPipelineSettings supportedFeatures) { }

	internal bool BuildLightListRunsAsync() { }

	internal bool ContactShadowsRunsAsync() { }

	public virtual bool Equals(object obj) { }

	private bool get_asyncEnabled() { }

	internal bool get_fptl() { }

	public LitShaderMode get_litShaderMode() { }

	internal float get_specularGlobalDimmer() { }

	public virtual int GetHashCode() { }

	public float GetResolvedLODBias(HDRenderPipelineAsset hdrp) { }

	public int GetResolvedMaximumLODLevel(HDRenderPipelineAsset hdrp) { }

	public MSAASamples GetResolvedMSAAMode(HDRenderPipelineAsset hdrp) { }

	public int GetResolvedSssSampleBudget(HDRenderPipelineAsset hdrp) { }

	public bool IsEnabled(FrameSettingsField field) { }

	internal static void MigrateFromClassVersion(ref ObsoleteFrameSettings oldFrameSettingsFormat, ref FrameSettings newFrameSettingsFormat, ref FrameSettingsOverrideMask newFrameSettingsOverrideMask) { }

	internal static void MigrateMSAA(ref FrameSettings cameraFrameSettings, ref FrameSettingsOverrideMask newFrameSettingsOverrideMask) { }

	internal static void MigrateRoughDistortion(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateSubsurfaceParams(ref FrameSettings fs, bool previouslyHighQuality) { }

	internal static void MigrateToAfterPostprocess(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToCustomPostprocessAndCustomPass(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToDefaultReflectionSettings(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToDirectSpecularLighting(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToLensFlare(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToNoDirectSpecularLighting(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToNoReflectionRealtimeSettings(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToNoReflectionSettings(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToPostProcess(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToRayTracing(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateToSeparateColorGradingAndTonemapping(ref FrameSettings cameraFrameSettings) { }

	internal static void MigrateVirtualTexturing(ref FrameSettings cameraFrameSettings) { }

	internal static FrameSettings NewDefaultCamera() { }

	internal static FrameSettings NewDefaultCustomOrBakeReflectionProbe() { }

	internal static FrameSettings NewDefaultRealtimeReflectionProbe() { }

	public static bool op_Equality(FrameSettings a, FrameSettings b) { }

	public static bool op_Inequality(FrameSettings a, FrameSettings b) { }

	internal static void Override(ref FrameSettings overriddenFrameSettings, FrameSettings overridingFrameSettings, FrameSettingsOverrideMask frameSettingsOverideMask) { }

	internal static void Sanitize(ref FrameSettings sanitizedFrameSettings, Camera camera, RenderPipelineSettings renderPipelineSettings) { }

	public void set_litShaderMode(LitShaderMode value) { }

	public void SetEnabled(FrameSettingsField field, bool value) { }

	internal bool SSAORunsAsync() { }

	internal bool SSRRunsAsync() { }

	internal bool VolumeVoxelizationRunsAsync() { }

}

