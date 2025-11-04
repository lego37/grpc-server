namespace HonkPerf.NET.RefLinq;

[DefaultMember("Item")]
public struct FixedReadOnlySpan
{
	private readonly T* pointer; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <Length>k__BackingField; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 166
	}

	public int Length
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public FixedReadOnlySpan`1(T* ptr, int length) { }

	public T get_Item(int index) { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_Length() { }

}

