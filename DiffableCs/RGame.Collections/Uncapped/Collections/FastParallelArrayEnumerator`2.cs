namespace Uncapped.Collections;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct FastParallelArrayEnumerator
{
	private ValueTuple<T1, T2> _currentValue; //Field offset: 0x0
	private readonly ReadOnlySpan<T1> _span1; //Field offset: 0x0
	private readonly ReadOnlySpan<T2> _span2; //Field offset: 0x0
	private int _index; //Field offset: 0x0

	public ValueTuple<T1, T2> Current
	{
		[IsReadOnly]
		 get { } //Length: 4
	}

	public FastParallelArrayEnumerator`2(T1[] array1, T2[] array2) { }

	public FastParallelArrayEnumerator`2(ReadOnlySpan<T1> span1, ReadOnlySpan<T2> span2) { }

	[IsReadOnly]
	public ValueTuple<T1, T2> get_Current() { }

	public bool MoveNext() { }

}

