namespace UnityEngine.Rendering.HighDefinition;

[AttributeUsage(AttributeTargets::Field (256))]
internal class FrameSettingsFieldAttribute : Attribute
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public FrameSettingsField frameSettingsField; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal bool <IsNegativeDependency>b__0(FrameSettingsField fsf) { }

	}

	internal enum DisplayType
	{
		BoolAsCheckbox = 0,
		BoolAsEnumPopup = 1,
		Others = 2,
	}

	private static int autoOrder; //Field offset: 0x0
	private static Dictionary<FrameSettingsField, String> s_FrameSettingsEnumNameMap; //Field offset: 0x8
	public readonly DisplayType type; //Field offset: 0x10
	public readonly string displayedName; //Field offset: 0x18
	public readonly string tooltip; //Field offset: 0x20
	public readonly int group; //Field offset: 0x28
	public readonly int orderInGroup; //Field offset: 0x2C
	public readonly Type targetType; //Field offset: 0x30
	public readonly int indentLevel; //Field offset: 0x38
	public readonly FrameSettingsField[] dependencies; //Field offset: 0x40
	private readonly int dependencySeparator; //Field offset: 0x48

	private static FrameSettingsFieldAttribute() { }

	public FrameSettingsFieldAttribute(int group, FrameSettingsField autoName = -1, string displayedName = null, string tooltip = null, DisplayType type = 0, Type targetType = null, FrameSettingsField[] positiveDependencies = null, FrameSettingsField[] negativeDependencies = null, int customOrderInGroup = -1) { }

	public static Dictionary<FrameSettingsField, String> GetEnumNameMap() { }

	public bool IsNegativeDependency(FrameSettingsField frameSettingsField) { }

}

