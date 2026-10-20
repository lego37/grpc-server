namespace Doozy.Runtime.UIManager.Components;

[AddComponentMenu("UI/Components/UITag")]
[RequireComponent(typeof(RectTransform))]
public class UITag : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass10_0() { }

		internal bool <GetFirstTag>b__0(UITag tag) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public string category; //Field offset: 0x10
		public string name; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal bool <GetTags>b__0(UITag item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public string category; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal bool <GetAllTagsInCategory>b__0(UITag item) { }

	}

	[CompilerGenerated]
	private static HashSet<UITag> <database>k__BackingField; //Field offset: 0x0
	public UITagId Id; //Field offset: 0x20

	[ClearOnReload]
	public private static HashSet<UITag> database
	{
		[CompilerGenerated]
		 get { } //Length: 83
		[CompilerGenerated]
		private set { } //Length: 167
	}

	private static UITag() { }

	protected UITag() { }

	protected override void Awake() { }

	[CompilerGenerated]
	public static HashSet<UITag> get_database() { }

	public static IEnumerable<UITag> GetAllTagsInCategory(string category) { }

	public static UITag GetFirstTag(string category, string name) { }

	public static IEnumerable<UITag> GetTags(string category, string name) { }

	protected override void OnDestroy() { }

	protected override void OnEnable() { }

	[ExecuteOnReload]
	private static void OnReload() { }

	[CompilerGenerated]
	private static void set_database(HashSet<UITag> value) { }

}

