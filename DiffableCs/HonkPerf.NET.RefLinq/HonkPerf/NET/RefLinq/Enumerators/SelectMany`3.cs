namespace HonkPerf.NET.RefLinq.Enumerators;

[Nullable(0)]
[NullableContext(1)]
public struct SelectMany : IRefEnumerable<T>
{
	private TEnumeratorOfEnumerators en; //Field offset: 0x0
	private TEnumerator currEn; //Field offset: 0x0
	private bool iterStarted; //Field offset: 0x0
	[CompilerGenerated]
	private T <Current>k__BackingField; //Field offset: 0x0

	public private override T Current
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public SelectMany`3(TEnumeratorOfEnumerators en) { }

	[CompilerGenerated]
	[IsReadOnly]
	public override T get_Current() { }

	public override bool MoveNext() { }

	[CompilerGenerated]
	private void set_Current(T value) { }

}

