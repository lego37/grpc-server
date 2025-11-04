namespace Uncapped.UI;

public class ScreenResolutionSettingModel : OptionSettingStringListModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Resolution, Int32> <>9__12_0; //Field offset: 0x8
		public static Func<Resolution, Int32> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <CreateModel>b__12_0(Resolution res) { }

		internal int <CreateModel>b__12_1(Resolution res) { }

	}

	[SerializeField]
	private LockAspectRatioSettings _aspectRatioSettings; //Field offset: 0x30
	private List<Resolution> _availableResolutions; //Field offset: 0x38
	private Tuple<Int32, Int32> _previousScreenResolution; //Field offset: 0x40

	private Variable DefaultResolution
	{
		private get { } //Length: 33
	}

	private Variable Resolution
	{
		private get { } //Length: 33
	}

	private Variable UserFullScreenMode
	{
		private get { } //Length: 33
	}

	private Variable UserRefreshRate
	{
		private get { } //Length: 33
	}

	public ScreenResolutionSettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	private Variable get_DefaultResolution() { }

	private Variable get_Resolution() { }

	private Variable get_UserFullScreenMode() { }

	private Variable get_UserRefreshRate() { }

	private string GetResolutionString(Resolution res) { }

	private string GetResolutionString(Tuple<Int32, Int32> resolutionTuple) { }

	public virtual void LoadSetting() { }

	private bool MatchAspectRatioSetting(Resolution res) { }

	private void OnScreenResolutionChanged(object sender, Vector2Int resolution) { }

	public virtual void ResetSetting() { }

	public virtual void RevertSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public virtual void UnsubscribeRelatedEvents() { }

}

