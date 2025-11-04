namespace HonkPerf.NET.RefLinq.Enumerators;

[Nullable(0)]
[NullableContext(1)]
public struct Zip : IRefEnumerable<ValueTuple`2<T1, T2>>
{
	private TEnumerator1 en1; //Field offset: 0x0
	private TEnumerator2 en2; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1}])]
	private ValueTuple<T1, T2> <Current>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1}])]
	public private override ValueTuple<T1, T2> Current
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 218
		[CompilerGenerated]
		private set { } //Length: 202
	}

	public Zip`4(TEnumerator1 en1, TEnumerator2 en2) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override ValueTuple<T1, T2> get_Current() { }

	public Zip<T1, T2, TEnumerator1, TEnumerator2> GetEnumerator() { }

	public override bool MoveNext() { }

	[CompilerGenerated]
	private void set_Current(ValueTuple<T1, T2> value) { }

	private static void ThrowInvalid() { }

}

