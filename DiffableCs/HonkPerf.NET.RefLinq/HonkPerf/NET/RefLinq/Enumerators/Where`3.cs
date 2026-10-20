namespace HonkPerf.NET.RefLinq.Enumerators;

[Nullable(0)]
[NullableContext(1)]
public struct Where : IRefEnumerable<T>
{
	private TEnumerator prev; //Field offset: 0x0
	private readonly TDelegate map; //Field offset: 0x0

	public override T Current
	{
		 get { } //Length: 36
	}

	public Where`3(TEnumerator prev, TDelegate map) { }

	public override T get_Current() { }

	public Where<T, TDelegate, TEnumerator> GetEnumerator() { }

	public override bool MoveNext() { }

}

