namespace Uncapped.UI;

public class EnableFocusFireSettingModel : OptionSettingToggleModel
{

	private Variable EnableFocusFire
	{
		private get { } //Length: 33
	}

	public EnableFocusFireSettingModel() { }

	public virtual void ApplyChange(bool isChecked) { }

	public virtual void CreateModel() { }

	private Variable get_EnableFocusFire() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

