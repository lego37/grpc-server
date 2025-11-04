namespace Uncapped.UI;

public class AutoControlGroupSettingModel : OptionSettingToggleModel
{

	private Variable AutoControlGroup
	{
		private get { } //Length: 33
	}

	private bool IsAutoControlGroupSet
	{
		private get { } //Length: 90
	}

	public AutoControlGroupSettingModel() { }

	public virtual void ApplyChange(bool isChecked) { }

	public virtual void CreateModel() { }

	private Variable get_AutoControlGroup() { }

	private bool get_IsAutoControlGroupSet() { }

	public virtual void LoadSetting() { }

	public virtual void ResetSetting() { }

}

