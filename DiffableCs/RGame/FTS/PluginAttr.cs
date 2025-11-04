namespace FTS;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False, Inherited = True)]
public class PluginAttr : Attribute
{
	[CompilerGenerated]
	private readonly string <PluginName>k__BackingField; //Field offset: 0x10

	public string PluginName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PluginAttr(string pluginName) { }

	[CompilerGenerated]
	public string get_PluginName() { }

}

