namespace Tommy;

public class TomlBoolean : TomlNode
{
	[CompilerGenerated]
	private readonly bool <IsBoolean>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <Value>k__BackingField; //Field offset: 0x2A

	public virtual bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual bool IsBoolean
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public TomlBoolean() { }

	[CompilerGenerated]
	public virtual bool get_HasValue() { }

	[CompilerGenerated]
	public virtual bool get_IsBoolean() { }

	[CompilerGenerated]
	public bool get_Value() { }

	[CompilerGenerated]
	public void set_Value(bool value) { }

	public virtual string ToInlineToml() { }

	public virtual string ToString() { }

}

