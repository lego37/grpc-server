namespace Tommy.Serializer;

internal struct SortNode
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private TomlNode <Value>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private int <SortOrder>k__BackingField; //Field offset: 0x10

	public string Name
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public int SortOrder
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 112
		[CompilerGenerated]
		 set { } //Length: 876
	}

	public TomlNode Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	[CompilerGenerated]
	[IsReadOnly]
	public string get_Name() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_SortOrder() { }

	[CompilerGenerated]
	[IsReadOnly]
	public TomlNode get_Value() { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_SortOrder(int value) { }

	[CompilerGenerated]
	public void set_Value(TomlNode value) { }

}

