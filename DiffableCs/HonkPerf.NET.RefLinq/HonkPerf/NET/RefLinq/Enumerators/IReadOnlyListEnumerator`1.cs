namespace HonkPerf.NET.RefLinq.Enumerators;

[Nullable(0)]
[NullableContext(1)]
public struct IReadOnlyListEnumerator : IRefEnumerable<T>
{
	private readonly IReadOnlyList<T> list; //Field offset: 0x0
	private int curr; //Field offset: 0x0

	public override T Current
	{
		 get { } //Length: 98
	}

	public IReadOnlyListEnumerator`1(IReadOnlyList<T> list) { }

	public override T get_Current() { }

	public override bool MoveNext() { }

}

