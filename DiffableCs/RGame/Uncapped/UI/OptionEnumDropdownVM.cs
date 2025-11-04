namespace Uncapped.UI;

public class OptionEnumDropdownVM : OptionSettingVM<OptionSettingEnumModel>
{
	private Enum _currentDropdownItem; //Field offset: 0x78
	private Enum[] _whiteListedEnumValues; //Field offset: 0x80

	public private Enum CurrentDropdownItem
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public private Enum[] WhiteListedEnumValues
	{
		 get { } //Length: 8
		private set { } //Length: 283
	}

	public OptionEnumDropdownVM() { }

	public Enum get_CurrentDropdownItem() { }

	public Enum[] get_WhiteListedEnumValues() { }

	public void OnSettingChanged(int value) { }

	protected virtual void RefreshViewModel() { }

	private void set_CurrentDropdownItem(Enum value) { }

	private void set_WhiteListedEnumValues(Enum[] value) { }

}

