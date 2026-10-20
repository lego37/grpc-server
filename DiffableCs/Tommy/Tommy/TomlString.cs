namespace Tommy;

public class TomlString : TomlNode
{
	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsString>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <IsMultiline>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private bool <PreferLiteral>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private string <Value>k__BackingField; //Field offset: 0x30

	public virtual bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsMultiline
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public virtual bool IsString
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool PreferLiteral
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public TomlString() { }

	[CompilerGenerated]
	public virtual bool get_HasValue() { }

	[CompilerGenerated]
	public bool get_IsMultiline() { }

	[CompilerGenerated]
	public virtual bool get_IsString() { }

	[CompilerGenerated]
	public bool get_PreferLiteral() { }

	[CompilerGenerated]
	public string get_Value() { }

	[CompilerGenerated]
	public void set_IsMultiline(bool value) { }

	[CompilerGenerated]
	public void set_PreferLiteral(bool value) { }

	[CompilerGenerated]
	public void set_Value(string value) { }

	public virtual string ToInlineToml() { }

	public virtual string ToString() { }

}

