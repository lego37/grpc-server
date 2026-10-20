namespace Uncapped;

[DefaultMember("Item")]
public class IndentableStringBuilder
{
	private StringBuilder _stringBuilder; //Field offset: 0x10
	private bool _beginningNewLine; //Field offset: 0x18
	[CompilerGenerated]
	private int <IndentSize>k__BackingField; //Field offset: 0x1C
	private int _indentationLevel; //Field offset: 0x20

	public int Capacity
	{
		 get { } //Length: 38
		 set { } //Length: 30
	}

	public int IndentSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public char Item
	{
		 get { } //Length: 30
		 set { } //Length: 30
	}

	public int Length
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public int MaxCapacity
	{
		 get { } //Length: 26
	}

	public IndentableStringBuilder() { }

	public IndentableStringBuilder(int capacity) { }

	public IndentableStringBuilder(string value) { }

	public IndentableStringBuilder(int capacity, int maxCapacity) { }

	public IndentableStringBuilder(string value, int capacity) { }

	public IndentableStringBuilder(string value, int startIndex, int length, int capacity) { }

	public IndentableStringBuilder Append(char value) { }

	public IndentableStringBuilder Append(string value, int startIndex, int count) { }

	public IndentableStringBuilder Append(string value) { }

	public IndentableStringBuilder Append(sbyte value) { }

	public IndentableStringBuilder Append(ReadOnlySpan<Char> value) { }

	public IndentableStringBuilder Append(object value) { }

	public IndentableStringBuilder Append(short value) { }

	public IndentableStringBuilder Append(int value) { }

	public IndentableStringBuilder Append(ushort value) { }

	public IndentableStringBuilder Append(double value) { }

	public IndentableStringBuilder Append(Char[] value) { }

	public IndentableStringBuilder Append(float value) { }

	public IndentableStringBuilder Append(decimal value) { }

	public IndentableStringBuilder Append(long value) { }

	public IndentableStringBuilder Append(uint value) { }

	public IndentableStringBuilder Append(Char[] value, int startIndex, int charCount) { }

	public IndentableStringBuilder Append(bool value) { }

	public IndentableStringBuilder Append(byte value) { }

	public IndentableStringBuilder Append(char value, int repeatCount) { }

	public IndentableStringBuilder Append(ulong value) { }

	public IndentableStringBuilder AppendLine(string value) { }

	public IndentableStringBuilder AppendLine() { }

	public IndentableStringBuilder Clear() { }

	public void CopyTo(int sourceIndex, Span<Char> destination, int count) { }

	public void CopyTo(int sourceIndex, Char[] destination, int destinationIndex, int count) { }

	public int EnsureCapacity(int capacity) { }

	public bool Equals(ReadOnlySpan<Char> span) { }

	public bool Equals(StringBuilder sb) { }

	public int get_Capacity() { }

	[CompilerGenerated]
	public int get_IndentSize() { }

	public char get_Item(int index) { }

	public int get_Length() { }

	public int get_MaxCapacity() { }

	private void HandleIndentation() { }

	public IndentableStringBuilder Indent() { }

	public IndentableStringBuilder Insert(int index, int value) { }

	public IndentableStringBuilder Insert(int index, Char[] value, int startIndex, int charCount) { }

	public IndentableStringBuilder Insert(int index, decimal value) { }

	public IndentableStringBuilder Insert(int index, double value) { }

	public IndentableStringBuilder Insert(int index, short value) { }

	public IndentableStringBuilder Insert(int index, Char[] value) { }

	public IndentableStringBuilder Insert(int index, char value) { }

	public IndentableStringBuilder Insert(int index, long value) { }

	public IndentableStringBuilder Insert(int index, byte value) { }

	public IndentableStringBuilder Insert(int index, bool value) { }

	public IndentableStringBuilder Insert(int index, object value) { }

	public IndentableStringBuilder Insert(int index, string value) { }

	public IndentableStringBuilder Insert(int index, ulong value) { }

	public IndentableStringBuilder Insert(int index, sbyte value) { }

	public IndentableStringBuilder Insert(int index, float value) { }

	public IndentableStringBuilder Insert(int index, string value, int count) { }

	public IndentableStringBuilder Insert(int index, ushort value) { }

	public IndentableStringBuilder Insert(int index, uint value) { }

	public IndentableStringBuilder Insert(int index, ReadOnlySpan<Char> value) { }

	public IndentableStringBuilder Remove(int startIndex, int length) { }

	public IndentableStringBuilder Replace(char oldChar, char newChar) { }

	public IndentableStringBuilder Replace(string oldValue, string newValue, int startIndex, int count) { }

	public IndentableStringBuilder Replace(char oldChar, char newChar, int startIndex, int count) { }

	public IndentableStringBuilder Replace(string oldValue, string newValue) { }

	public void set_Capacity(int value) { }

	[CompilerGenerated]
	public void set_IndentSize(int value) { }

	public void set_Item(int index, char value) { }

	public void set_Length(int value) { }

	public virtual string ToString() { }

	public string ToString(int startIndex, int length) { }

	public IndentableStringBuilder Unindent() { }

}

