namespace Doozy.Runtime.Nody;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = True, Inherited = False)]
public class NodyMenuPathAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <category>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <name>k__BackingField; //Field offset: 0x18

	public string category
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public NodyMenuPathAttribute(string category, string name) { }

	[CompilerGenerated]
	public string get_category() { }

	[CompilerGenerated]
	public string get_name() { }

}

