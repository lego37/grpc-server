namespace FTS;

[AttributeUsage(AttributeTargets::Field (256), AllowMultiple = False, Inherited = True)]
public class PluginFunctionAttr : Attribute
{
	[CompilerGenerated]
	private readonly string <FunctionName>k__BackingField; //Field offset: 0x10

	public string FunctionName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PluginFunctionAttr(string functionName) { }

	[CompilerGenerated]
	public string get_FunctionName() { }

}

