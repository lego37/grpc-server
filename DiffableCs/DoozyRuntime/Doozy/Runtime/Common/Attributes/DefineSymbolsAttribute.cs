namespace Doozy.Runtime.Common.Attributes;

[AttributeUsage(AttributeTargets::Method (64))]
public class DefineSymbolsAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <name>k__BackingField; //Field offset: 0x10

	public string name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefineSymbolsAttribute() { }

	public DefineSymbolsAttribute(string name) { }

	[CompilerGenerated]
	public string get_name() { }

}

