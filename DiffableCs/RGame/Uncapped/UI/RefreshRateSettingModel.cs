namespace Uncapped.UI;

public class RefreshRateSettingModel : OptionSettingStringListModel
{
	private List<String> _availableRefreshRateStrings; //Field offset: 0x30
	private List<RefreshRate> _availableRefreshRates; //Field offset: 0x38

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

	public RefreshRateSettingModel() { }

	public virtual void ApplyChange(int index) { }

	public virtual void CreateModel() { }

	private Variable get_Resolution() { }

	private Variable get_UserFullScreenMode() { }

	private Variable get_UserRefreshRate() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

