namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(FixedCapacityArrayView`1))]
[DefaultMember("Item")]
public class FixedCapacityArray
{
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x0
	private T[] _data; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 26
	}

	public internal int Count
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		internal set { } //Length: 876
	}

	public T Item
	{
		 get { } //Length: 56
		 set { } //Length: 129
	}

	public Memory<T> Memory
	{
		 get { } //Length: 551
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public Span<T> Span
	{
		 get { } //Length: 130
	}

	public FixedCapacityArray`1(int capacity) { }

	public void Add(T data) { }

	public void Clear() { }

	public void CopyFrom(ReadOnlySpan<T> values, bool allowResize) { }

	public int get_Capacity() { }

	[CompilerGenerated]
	public int get_Count() { }

	public T get_Item(int index) { }

	public Memory<T> get_Memory() { }

	public Span<T> get_Span() { }

	public bool Remove(T value) { }

	public void RemoveAt(int index) { }

	public void RemoveRange(Range range) { }

	[CompilerGenerated]
	internal void set_Count(int value) { }

	public void set_Item(int index, T value) { }

}

