namespace CommandTerminal;

public struct CommandArg
{
	[CompilerGenerated]
	private string <String>k__BackingField; //Field offset: 0x0

	public bool Bool
	{
		 get { } //Length: 637
	}

	public float Float
	{
		 get { } //Length: 258
	}

	public int Int
	{
		 get { } //Length: 312
	}

	public long Long
	{
		 get { } //Length: 314
	}

	public string String
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public uint Uint
	{
		 get { } //Length: 312
	}

	public TEnum Enum() { }

	public bool get_Bool() { }

	public float get_Float() { }

	public int get_Int() { }

	public long get_Long() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_String() { }

	public uint get_Uint() { }

	public void IssueTypeError(string expected_type, String[] possibleValues) { }

	[CompilerGenerated]
	public void set_String(string value) { }

	public virtual string ToString() { }

}

