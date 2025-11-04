namespace Tommy;

public class TomlFloat : TomlNode, IFormattable
{
	[CompilerGenerated]
	private readonly bool <IsFloat>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private double <Value>k__BackingField; //Field offset: 0x30

	public virtual bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual bool IsFloat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public double Value
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public TomlFloat() { }

	[CompilerGenerated]
	public virtual bool get_HasValue() { }

	[CompilerGenerated]
	public virtual bool get_IsFloat() { }

	[CompilerGenerated]
	public double get_Value() { }

	[CompilerGenerated]
	public void set_Value(double value) { }

	public virtual string ToInlineToml() { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

	public string ToString(IFormatProvider formatProvider) { }

}

