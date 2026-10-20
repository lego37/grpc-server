namespace HonkPerf.NET.RefLinq.Enumerators;

public struct FixedReadOnlySpanEnumerator : IRefEnumerable<T>
{
	private readonly FixedReadOnlySpan<T> span; //Field offset: 0x0
	private int curr; //Field offset: 0x0
	[CompilerGenerated]
	private T <Current>k__BackingField; //Field offset: 0x0

	public private override T Current
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 218
		[CompilerGenerated]
		private set { } //Length: 202
	}

	public FixedReadOnlySpanEnumerator`1(FixedReadOnlySpan<T> span) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override T get_Current() { }

	public override bool MoveNext() { }

	[CompilerGenerated]
	private void set_Current(T value) { }

}

