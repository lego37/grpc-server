namespace UnityEngine.Rendering.HighDefinition;

internal struct FrameSettingsHistory
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IFrameSettingsHistoryContainer, Boolean> <>9__14_0; //Field offset: 0x8
		public static Action<Int32> <>9__19_3; //Field offset: 0x10
		public static Func<KeyValuePair`2<FrameSettingsField, FrameSettingsFieldAttribute>, Int32> <>9__20_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal int <GenerateHistoryArea>b__20_1(KeyValuePair<FrameSettingsField, FrameSettingsFieldAttribute> pair) { }

		internal void <GenerateHistoryEnumField>b__19_3(int a) { }

		internal bool <get_enabled>b__14_0(IFrameSettingsHistoryContainer history) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass18_0
	{
		public IFrameSettingsHistoryContainer frameSettingsContainer; //Field offset: 0x10
		public FrameSettingsField field; //Field offset: 0x18

		public <>c__DisplayClass18_0() { }

		internal bool <GenerateHistoryBoolField>b__0() { }

		internal void <GenerateHistoryBoolField>b__1(bool value) { }

		internal bool <GenerateHistoryBoolField>b__2() { }

		internal bool <GenerateHistoryBoolField>b__3() { }

		internal bool <GenerateHistoryBoolField>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public IFrameSettingsHistoryContainer frameSettingsContainer; //Field offset: 0x10
		public FrameSettingsField field; //Field offset: 0x18

		public <>c__DisplayClass19_0() { }

		internal int <GenerateHistoryEnumField>b__0() { }

		internal void <GenerateHistoryEnumField>b__1(int value) { }

		internal int <GenerateHistoryEnumField>b__2() { }

		internal int <GenerateHistoryEnumField>b__4() { }

		internal int <GenerateHistoryEnumField>b__5() { }

		internal int <GenerateHistoryEnumField>b__6() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public int groupIndex; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <GenerateHistoryArea>b__0(KeyValuePair<FrameSettingsField, FrameSettingsFieldAttribute> pair) { }

	}

	internal static readonly String[] foldoutNames; //Field offset: 0x0
	private static readonly String[] columnNames; //Field offset: 0x8
	private static readonly String[] columnTooltips; //Field offset: 0x10
	private static readonly Dictionary<FrameSettingsField, FrameSettingsFieldAttribute> attributes; //Field offset: 0x18
	private static Dictionary<Int32, IOrderedEnumerable`1<KeyValuePair`2<FrameSettingsField, FrameSettingsFieldAttribute>>> attributesGroup; //Field offset: 0x20
	internal static HashSet<IFrameSettingsHistoryContainer> containers; //Field offset: 0x28
	private static bool s_PossiblyInUse; //Field offset: 0x30
	public FrameSettingsRenderType defaultType; //Field offset: 0x0
	public FrameSettings overridden; //Field offset: 0x8
	public FrameSettingsOverrideMask customMask; //Field offset: 0x48
	public FrameSettings sanitazed; //Field offset: 0x58
	public FrameSettings debug; //Field offset: 0x98
	private bool hasDebug; //Field offset: 0xD8

	public static bool enabled
	{
		 get { } //Length: 809
	}

	private static FrameSettingsHistory() { }

	public static void AggregateFrameSettings(ref FrameSettings aggregatedFrameSettings, Camera camera, HDAdditionalCameraData additionalData, HDRenderPipelineAsset hdrpAsset, HDRenderPipelineAsset defaultHdrpAsset) { }

	public static void AggregateFrameSettings(ref FrameSettings aggregatedFrameSettings, Camera camera, IFrameSettingsHistoryContainer historyContainer, ref FrameSettings defaultFrameSettings, RenderPipelineSettings supportedFeatures) { }

	private static void GenerateFrameSettingsPanel(string menuName, IFrameSettingsHistoryContainer frameSettingsContainer) { }

	private static Widget[] GenerateFrameSettingsPanelContent(IFrameSettingsHistoryContainer frameSettingsContainer) { }

	private static ObservableList<Widget> GenerateHistoryArea(IFrameSettingsHistoryContainer frameSettingsContainer, int groupIndex) { }

	private static HistoryBoolField GenerateHistoryBoolField(IFrameSettingsHistoryContainer frameSettingsContainer, FrameSettingsField field, FrameSettingsFieldAttribute attribute) { }

	private static HistoryEnumField GenerateHistoryEnumField(IFrameSettingsHistoryContainer frameSettingsContainer, FrameSettingsField field, FrameSettingsFieldAttribute attribute, Type autoEnum) { }

	public static bool get_enabled() { }

	public static bool IsRegistered(IFrameSettingsHistoryContainer container, bool sceneViewCamera = false) { }

	public static IDebugData RegisterDebug(IFrameSettingsHistoryContainer frameSettingsContainer, bool sceneViewCamera = false) { }

	private static Type RetrieveEnumTypeByField(FrameSettingsField field) { }

	internal void TriggerReset() { }

	public static void UnRegisterDebug(IFrameSettingsHistoryContainer container) { }

}

