namespace Doozy.Runtime.Reactor.ScriptableObjects;

public class UIAnimationPreset : ScriptableObject
{
	private const string DEFAULT_ASSET_FILENAME = "AnimationPreset"; //Field offset: 0x0
	private const string INITIAL_CATEGORY_NAME = "PresetCategory"; //Field offset: 0x0
	private const string INITIAL_PRESET_NAME = "PresetName"; //Field offset: 0x0
	[SerializeField]
	private string Category; //Field offset: 0x18
	[SerializeField]
	private string PresetName; //Field offset: 0x20
	[SerializeField]
	private UIAnimationSettings Settings; //Field offset: 0x28

	public UIAnimationType animationType
	{
		 get { } //Length: 26
	}

	public string category
	{
		 get { } //Length: 5
		 set { } //Length: 119
	}

	private string dataFileName
	{
		private get { } //Length: 94
	}

	private string dataFilePath
	{
		private get { } //Length: 302
	}

	private static string dataFolderPath
	{
		private get { } //Length: 151
	}

	public string presetName
	{
		 get { } //Length: 5
		 set { } //Length: 119
	}

	public UIAnimationSettings settings
	{
		 get { } //Length: 5
	}

	public UIAnimationPreset(UIAnimation source, string category = "PresetCategory", string presetName = "PresetName") { }

	public UIAnimationPreset(UIAnimationType animationType, string category = "PresetCategory", string presetName = "PresetName") { }

	public UIAnimationPreset() { }

	public void CleanCategory() { }

	public void CleanPresetName() { }

	public static string CleanString(string value) { }

	public static string DataFileName(UIAnimationType animationType, string category, string presetName, string extension = ".asset") { }

	public UIAnimationType get_animationType() { }

	public string get_category() { }

	private string get_dataFileName() { }

	private string get_dataFilePath() { }

	private static string get_dataFolderPath() { }

	public string get_presetName() { }

	public UIAnimationSettings get_settings() { }

	public UIAnimationPreset GetAnimationSettings(UIAnimation source) { }

	internal static UIAnimationPreset NewDefaultPreset(UIAnimationType animationType) { }

	public static UIAnimationPreset NewPreset(UIAnimation source, string category, string presetName, string path = "") { }

	public UIAnimationPreset RenamePreset(string newCategory, string newPresetName) { }

	public void set_category(string value) { }

	public void set_presetName(string value) { }

	public UIAnimationPreset SetAnimationSettings(UIAnimation target) { }

	public UIAnimationPreset SetCategory(string value) { }

	public UIAnimationPreset SetPresetName(string value) { }

	private void UpdateAssetFileName() { }

	private void UpdateCategory(string value, bool updateAssetFileName = false) { }

	private void UpdatePresetName(string value, bool updateAssetFileName = false) { }

}

