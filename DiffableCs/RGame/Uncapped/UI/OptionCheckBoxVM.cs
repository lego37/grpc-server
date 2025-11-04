namespace Uncapped.UI;

public class OptionCheckBoxVM : OptionSettingVM<OptionSettingToggleModel>
{
	private bool _isChecked; //Field offset: 0x78

	public private bool IsChecked
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public OptionCheckBoxVM() { }

	public bool get_IsChecked() { }

	public void OnSettingChanged(bool value) { }

	protected virtual void RefreshViewModel() { }

	private void set_IsChecked(bool value) { }

}

