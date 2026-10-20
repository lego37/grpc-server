namespace Uncapped.UI;

public class InvertMousePanSettingModel : OptionSettingToggleModel
{

	private Variable IsMousePanInverted
	{
		private get { } //Length: 33
	}

	public InvertMousePanSettingModel() { }

	public virtual void ApplyChange(bool isChecked) { }

	public virtual void CreateModel() { }

	private Variable get_IsMousePanInverted() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

