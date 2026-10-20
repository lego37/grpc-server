namespace Uncapped.UI;

public class OptionStringArrayDropdownVM : OptionSettingVM<OptionSettingStringListModel>
{
	private List<String> _stringArraydropdownItems; //Field offset: 0x78
	private string _currentDropdownItem; //Field offset: 0x80

	public private string CurrentDropdownItem
	{
		 get { } //Length: 8
		private set { } //Length: 148
	}

	public private List<String> StringArraydropdownItems
	{
		 get { } //Length: 5
		private set { } //Length: 145
	}

	public OptionStringArrayDropdownVM() { }

	public string get_CurrentDropdownItem() { }

	public List<String> get_StringArraydropdownItems() { }

	public void OnSettingChanged(int value) { }

	protected virtual void RefreshViewModel() { }

	private void set_CurrentDropdownItem(string value) { }

	private void set_StringArraydropdownItems(List<String> value) { }

}

