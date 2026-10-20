namespace Uncapped.UI;

[RequireComponent(typeof(TMP_Dropdown))]
public class TMPDropdownEnumBindReceiver : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public EnumKeyValuePair<LocalizedString> pair; //Field offset: 0x10

		public <>c__DisplayClass21_0() { }

		internal bool <PopulateDropdownOptions>b__0(Enum whitelistOption) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private SerializableType <EnumType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumToLocalizedStringTransformer <StringOptions>k__BackingField; //Field offset: 0x28
	public UnityEvent<Int32> EnumValueChanged; //Field offset: 0x30
	private Enum _selectedEnumValue; //Field offset: 0x38
	private Enum[] _whitelistDropdownOptions; //Field offset: 0x40
	private TMP_Dropdown _tmpDropdown; //Field offset: 0x48
	private List<Int32> _dropdownEnumValues; //Field offset: 0x50

	public private SerializableType EnumType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[Tooltip("Shown in inspector editor preview debugging only. This value will not be saved.")]
	public Enum SelectedEnumValue
	{
		 get { } //Length: 5
		 set { } //Length: 561
	}

	public private EnumToLocalizedStringTransformer StringOptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[Tooltip("Shown in inspector editor preview debugging only. This value will not be saved.")]
	public Enum[] WhitelistDropdownOptions
	{
		 get { } //Length: 5
		 set { } //Length: 605
	}

	public TMPDropdownEnumBindReceiver() { }

	[CompilerGenerated]
	public SerializableType get_EnumType() { }

	public Enum get_SelectedEnumValue() { }

	[CompilerGenerated]
	public EnumToLocalizedStringTransformer get_StringOptions() { }

	public Enum[] get_WhitelistDropdownOptions() { }

	private void OnValueChanged(int dropdownIndex) { }

	private void PopulateDropdownOptions(int selectedEnumIntValue, ref int selectedDropdownIndex) { }

	[CompilerGenerated]
	private void set_EnumType(SerializableType value) { }

	public void set_SelectedEnumValue(Enum value) { }

	[CompilerGenerated]
	private void set_StringOptions(EnumToLocalizedStringTransformer value) { }

	public void set_WhitelistDropdownOptions(Enum[] value) { }

	private void UpdateDropdownOptions() { }

	private bool ValidateStringOptions(ref string errorMessage) { }

}

