namespace HonkPerf.NET.RefLinq.Enumerators;

[Nullable(0)]
[NullableContext(1)]
public struct Select : IRefEnumerable<U>
{
	private TEnumerator prev; //Field offset: 0x0
	private readonly TDelegate map; //Field offset: 0x0
	[CompilerGenerated]
	private U <Current>k__BackingField; //Field offset: 0x0

	public private override U Current
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Select`4(TEnumerator prev, TDelegate map) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override U get_Current() { }

	public Select<T, U, TDelegate, TEnumerator> GetEnumerator() { }

	public override bool MoveNext() { }

	[CompilerGenerated]
	private void set_Current(U value) { }

}

