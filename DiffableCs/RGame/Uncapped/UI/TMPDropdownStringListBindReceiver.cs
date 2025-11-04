namespace Uncapped.UI;

[RequireComponent(typeof(TMP_Dropdown))]
public class TMPDropdownStringListBindReceiver : MonoBehaviour
{
	public UnityEvent<Int32> DropdownValueChanged; //Field offset: 0x20
	private List<String> _dropdownOptions; //Field offset: 0x28
	private string _currentOption; //Field offset: 0x30
	private TMP_Dropdown _tmpDropdown; //Field offset: 0x38

	[Tooltip("For editor preview debugging only. This value will not be saved.")]
	public string CurrentOption
	{
		 get { } //Length: 5
		 set { } //Length: 86
	}

	[Tooltip("For editor preview debugging only. This value will not be saved.")]
	public List<String> DropdownOptions
	{
		 get { } //Length: 5
		 set { } //Length: 252
	}

	public TMPDropdownStringListBindReceiver() { }

	public string get_CurrentOption() { }

	public List<String> get_DropdownOptions() { }

	private void OnValueChanged(int dropdownIndex) { }

	private void PopulateDropdownOptions(ref int selectedDropdownIndex) { }

	public void set_CurrentOption(string value) { }

	public void set_DropdownOptions(List<String> value) { }

	private void UpdateDropdownOptions() { }

}

