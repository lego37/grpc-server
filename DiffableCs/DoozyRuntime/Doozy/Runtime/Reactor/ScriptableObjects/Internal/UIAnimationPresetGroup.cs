namespace Doozy.Runtime.Reactor.ScriptableObjects.Internal;

public class UIAnimationPresetGroup
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UIAnimationPreset, Boolean> <>9__29_0; //Field offset: 0x8
		public static Func<PresetCategory, Boolean> <>9__29_1; //Field offset: 0x10
		public static Func<UIAnimationPreset, String> <>9__30_0; //Field offset: 0x18
		public static Func<UIAnimationPreset, String> <>9__30_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal string <Sort>b__30_0(UIAnimationPreset p) { }

		internal string <Sort>b__30_1(UIAnimationPreset p) { }

		internal bool <Validate>b__29_0(UIAnimationPreset p) { }

		internal bool <Validate>b__29_1(PresetCategory pc) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public string categoryName; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal bool <ContainsCategory>b__0(PresetCategory c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		public string categoryName; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		internal bool <GetCategory>b__0(PresetCategory presetCategory) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public string category; //Field offset: 0x10

		public <>c__DisplayClass20_0() { }

		internal bool <RemoveCategory>b__0(PresetCategory pc) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public string category; //Field offset: 0x10
		public string presetName; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal bool <GetPreset>b__0(UIAnimationPreset p) { }

		internal bool <GetPreset>b__1(UIAnimationPreset p) { }

	}

	[SerializeField]
	private UIAnimationType GroupAnimationType; //Field offset: 0x10
	[SerializeField]
	private List<UIAnimationPreset> Presets; //Field offset: 0x18
	[SerializeField]
	private List<String> CategoryNames; //Field offset: 0x20
	[SerializeField]
	private List<PresetCategory> PresetCategories; //Field offset: 0x28

	public List<String> categoryNames
	{
		 get { } //Length: 5
	}

	public static string defaultCategoryName
	{
		 get { } //Length: 49
	}

	public static string defaultPresetName
	{
		 get { } //Length: 49
	}

	public List<PresetCategory> presetCategories
	{
		 get { } //Length: 5
	}

	public List<UIAnimationPreset> presets
	{
		 get { } //Length: 5
	}

	public UIAnimationPresetGroup(UIAnimationType animationType) { }

	internal void AddDefaultPreset() { }

	public UIAnimationPresetGroup AddPreset(UIAnimationPreset preset, bool validate = false, bool sort = false, bool allowDefaultPresets = false) { }

	public ValueTuple<Boolean, String> CanAddPreset(UIAnimationType animationType, string category, string presetName, bool allowDefaultPresets = false) { }

	public ValueTuple<Boolean, String> CanAddPreset(UIAnimationPreset preset, bool allowDefaultPresets = false) { }

	public UIAnimationPresetGroup Clear() { }

	public bool Contains(string category, string presetName) { }

	public bool Contains(UIAnimationPreset preset) { }

	private bool ContainsCategory(string categoryName) { }

	public List<String> get_categoryNames() { }

	public static string get_defaultCategoryName() { }

	public static string get_defaultPresetName() { }

	public List<PresetCategory> get_presetCategories() { }

	public List<UIAnimationPreset> get_presets() { }

	public PresetCategory GetCategory(string categoryName) { }

	public UIAnimationPreset GetPreset(string category, string presetName) { }

	public List<String> GetPresetNames(string categoryName) { }

	public void RemoveCategory(string category) { }

	public bool RemovePreset(UIAnimationPreset preset) { }

	public bool RemovePreset(string category, string presetName) { }

	public UIAnimationPresetGroup Sort() { }

	public UIAnimationPresetGroup Validate(bool addDefaultPreset = true) { }

}

