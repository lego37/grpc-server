namespace HonkPerf.NET.RefLinq.Enumerators;

public struct RangeEnumerator : IRefEnumerable<Int32>
{
	private readonly int end; //Field offset: 0x0
	private int current; //Field offset: 0x4

	public override int Current
	{
		 get { } //Length: 4
	}

	public RangeEnumerator(int start, int count) { }

	public override int get_Current() { }

	public override bool MoveNext() { }

}

