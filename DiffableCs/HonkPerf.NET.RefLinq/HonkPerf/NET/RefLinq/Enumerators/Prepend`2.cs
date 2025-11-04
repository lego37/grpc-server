namespace HonkPerf.NET.RefLinq.Enumerators;

[Nullable(0)]
[NullableContext(1)]
public struct Prepend : IRefEnumerable<T>
{
	private TEnumerator prev; //Field offset: 0x0
	private readonly T toPrepend; //Field offset: 0x0
	private bool theFirstAlreadyYielded; //Field offset: 0x0
	[CompilerGenerated]
	private T <Current>k__BackingField; //Field offset: 0x0

	public private override T Current
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 218
		[CompilerGenerated]
		private set { } //Length: 249
	}

	public Prepend`2(TEnumerator prev, T toPrepend) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override T get_Current() { }

	public override bool MoveNext() { }

	[CompilerGenerated]
	private void set_Current(T value) { }

}

