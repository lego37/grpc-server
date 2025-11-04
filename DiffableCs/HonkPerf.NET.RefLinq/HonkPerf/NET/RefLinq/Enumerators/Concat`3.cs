namespace HonkPerf.NET.RefLinq.Enumerators;

[Nullable(0)]
[NullableContext(1)]
public struct Concat : IRefEnumerable<T>
{
	private TEnumerator1 first; //Field offset: 0x0
	private TEnumerator2 second; //Field offset: 0x0
	private bool firstIsOver; //Field offset: 0x0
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

	public Concat`3(TEnumerator1 first, TEnumerator2 second) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override T get_Current() { }

	public override bool MoveNext() { }

	[CompilerGenerated]
	private void set_Current(T value) { }

}

