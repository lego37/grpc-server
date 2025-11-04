namespace Uncapped;

[AttributeUsage(384)]
[Conditional("UNITY_EDITOR")]
public class IntKeyValueDropdownSourceAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <DropdownValuesGetter>k__BackingField; //Field offset: 0x10

	public string DropdownValuesGetter
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IntKeyValueDropdownSourceAttribute(string dropdownValuesGetter) { }

	[CompilerGenerated]
	public string get_DropdownValuesGetter() { }

}

