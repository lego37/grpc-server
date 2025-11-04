namespace Uncapped.UI;

public class FullScreenModeSettingModel : OptionSettingEnumModel
{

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

	public FullScreenModeSettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	private Variable get_Resolution() { }

	private Variable get_UserFullScreenMode() { }

	private Variable get_UserRefreshRate() { }

	public virtual void LoadSetting() { }

	private void OnFullScreenModeChanged(object sender, FullScreenMode mode) { }

	public virtual void ResetSetting() { }

	public virtual void SubscribeRelatedEvents() { }

	public static FullScreenMode UncappedToUnityScreenMode(UncappedScreenMode uncappedMode) { }

	public static UncappedScreenMode UnityToUncappedScreenMode(FullScreenMode unityMode) { }

	public virtual void UnsubscribeRelatedEvents() { }

}

