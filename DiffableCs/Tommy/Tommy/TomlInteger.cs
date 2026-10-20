namespace Tommy;

public class TomlInteger : TomlNode
{
	internal enum Base
	{
		Binary = 2,
		Octal = 8,
		Decimal = 10,
		Hexadecimal = 16,
	}

	[CompilerGenerated]
	private readonly bool <IsInteger>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private Base <IntegerBase>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private long <Value>k__BackingField; //Field offset: 0x30

	public virtual bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Base IntegerBase
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public virtual bool IsInteger
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TomlInteger() { }

	[CompilerGenerated]
	public virtual bool get_HasValue() { }

	[CompilerGenerated]
	public Base get_IntegerBase() { }

	[CompilerGenerated]
	public virtual bool get_IsInteger() { }

	[CompilerGenerated]
	public long get_Value() { }

	[CompilerGenerated]
	public void set_IntegerBase(Base value) { }

	[CompilerGenerated]
	public void set_Value(long value) { }

	public virtual string ToInlineToml() { }

	public virtual string ToString() { }

}

