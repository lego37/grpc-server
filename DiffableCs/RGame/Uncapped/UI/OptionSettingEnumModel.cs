namespace Uncapped.UI;

public abstract class OptionSettingEnumModel : OptionSettingModel<Int32>
{
	[CompilerGenerated]
	private Enum <OptionEnumDropdownSavedItem>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Enum[] <WhiteListedEnumValues>k__BackingField; //Field offset: 0x20

	public Enum OptionEnumDropdownSavedItem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public Enum[] WhiteListedEnumValues
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	protected OptionSettingEnumModel() { }

	protected void ApplyChangeToSingleEnumVariable(Variable variable) { }

	[CompilerGenerated]
	public Enum get_OptionEnumDropdownSavedItem() { }

	[CompilerGenerated]
	public Enum[] get_WhiteListedEnumValues() { }

	[CompilerGenerated]
	public void set_OptionEnumDropdownSavedItem(Enum value) { }

	[CompilerGenerated]
	public void set_WhiteListedEnumValues(Enum[] value) { }

}

