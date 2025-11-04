namespace Tommy;

public class TomlDateTime : TomlNode, IFormattable
{
	[CompilerGenerated]
	private readonly bool <IsDateTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <HasValue>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <OnlyDate>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private bool <OnlyTime>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private int <SecondsPrecision>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private DateTime <Value>k__BackingField; //Field offset: 0x30

	public virtual bool HasValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public virtual bool IsDateTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool OnlyDate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool OnlyTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int SecondsPrecision
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DateTime Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public TomlDateTime() { }

	[CompilerGenerated]
	public virtual bool get_HasValue() { }

	[CompilerGenerated]
	public virtual bool get_IsDateTime() { }

	[CompilerGenerated]
	public bool get_OnlyDate() { }

	[CompilerGenerated]
	public bool get_OnlyTime() { }

	[CompilerGenerated]
	public int get_SecondsPrecision() { }

	[CompilerGenerated]
	public DateTime get_Value() { }

	[CompilerGenerated]
	public void set_OnlyDate(bool value) { }

	[CompilerGenerated]
	public void set_OnlyTime(bool value) { }

	[CompilerGenerated]
	public void set_SecondsPrecision(int value) { }

	[CompilerGenerated]
	public void set_Value(DateTime value) { }

	public virtual string ToInlineToml() { }

	public virtual string ToString() { }

	public string ToString(IFormatProvider formatProvider) { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

}

