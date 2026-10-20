namespace Doozy.Runtime.Reactor.ScriptableObjects;

public class UIAnimationPresetDatabase : ScriptableObject
{
	private static UIAnimationPresetDatabase s_instance; //Field offset: 0x0
	[SerializeField]
	private UIAnimationPresetGroup ShowPresets; //Field offset: 0x18
	[SerializeField]
	private UIAnimationPresetGroup HidePresets; //Field offset: 0x20
	[SerializeField]
	private UIAnimationPresetGroup LoopPresets; //Field offset: 0x28
	[SerializeField]
	private UIAnimationPresetGroup ButtonPresets; //Field offset: 0x30
	[SerializeField]
	private UIAnimationPresetGroup StatePresets; //Field offset: 0x38
	[SerializeField]
	private UIAnimationPresetGroup ResetPresets; //Field offset: 0x40
	[SerializeField]
	private UIAnimationPresetGroup CustomPresets; //Field offset: 0x48

	private static string assetFileName
	{
		private get { } //Length: 96
	}

	private static string assetFilePath
	{
		private get { } //Length: 299
	}

	private static string assetFolderPath
	{
		private get { } //Length: 151
	}

	public UIAnimationPresetGroup buttonPresets
	{
		 get { } //Length: 5
	}

	public UIAnimationPresetGroup customPresets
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

	private static string fileName
	{
		private get { } //Length: 49
	}

	public UIAnimationPresetGroup hidePresets
	{
		 get { } //Length: 5
	}

	public static UIAnimationPresetDatabase instance
	{
		 get { } //Length: 360
	}

	public UIAnimationPresetGroup loopPresets
	{
		 get { } //Length: 5
	}

	public UIAnimationPresetGroup resetPresets
	{
		 get { } //Length: 5
	}

	public UIAnimationPresetGroup showPresets
	{
		 get { } //Length: 5
	}

	public UIAnimationPresetGroup statePresets
	{
		 get { } //Length: 5
	}

	public UIAnimationPresetDatabase() { }

	public void AddPreset(UIAnimationPreset preset, bool saveAssets = true, bool allowDefaultPresets = false) { }

	public ValueTuple<Boolean, String> CanAddPreset(UIAnimationType animationType, string category, string presetName) { }

	public bool ContainsPreset(UIAnimationPreset preset) { }

	public bool ContainsPreset(UIAnimationType animationType, string category, string presetName) { }

	private static string get_assetFileName() { }

	private static string get_assetFilePath() { }

	private static string get_assetFolderPath() { }

	public UIAnimationPresetGroup get_buttonPresets() { }

	public UIAnimationPresetGroup get_customPresets() { }

	public static string get_defaultCategoryName() { }

	public static string get_defaultPresetName() { }

	private static string get_fileName() { }

	public UIAnimationPresetGroup get_hidePresets() { }

	public static UIAnimationPresetDatabase get_instance() { }

	public UIAnimationPresetGroup get_loopPresets() { }

	public UIAnimationPresetGroup get_resetPresets() { }

	public UIAnimationPresetGroup get_showPresets() { }

	public UIAnimationPresetGroup get_statePresets() { }

	public UIAnimationPreset GetDefaultPreset(UIAnimationType animationType) { }

	public UIAnimationPreset GetPreset(UIAnimationType animationType, string category, string presetName) { }

	public UIAnimationPresetGroup GetPresetGroup(UIAnimationType animationType) { }

	[RefreshData("UIAnimationPresetDatabase")]
	public static void RefreshData() { }

	public void RefreshDatabase(bool saveAssets = true, bool refreshAssetDatabase = false) { }

	public bool RemovePreset(UIAnimationType animationType, string category, string presetName) { }

	public bool RemovePreset(UIAnimationPreset preset) { }

	public UIAnimationPresetDatabase Sort() { }

	public UIAnimationPresetDatabase Validate() { }

	private bool ValidatePreset(UIAnimationPreset preset) { }

}

