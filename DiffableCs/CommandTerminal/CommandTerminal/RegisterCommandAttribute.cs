namespace CommandTerminal;

[AttributeUsage(AttributeTargets::Method (64))]
public class RegisterCommandAttribute : Attribute
{
	private int min_arg_count; //Field offset: 0x10
	private int max_arg_count; //Field offset: 0x14
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <Help>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Hint>k__BackingField; //Field offset: 0x28

	public string Help
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public string Hint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int MaxArgCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int MinArgCount
	{
		 get { } //Length: 112
		 set { } //Length: 876
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public RegisterCommandAttribute(string command_name = null) { }

	[CompilerGenerated]
	public string get_Help() { }

	[CompilerGenerated]
	public string get_Hint() { }

	public int get_MaxArgCount() { }

	public int get_MinArgCount() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public void set_Help(string value) { }

	[CompilerGenerated]
	public void set_Hint(string value) { }

	public void set_MaxArgCount(int value) { }

	public void set_MinArgCount(int value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

}

