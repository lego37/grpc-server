namespace IE.RichFX;

[DefaultMember("Item")]
internal sealed class StreakPyramid
{
	public const int MaxMipLevel = 16; //Field offset: 0x0
	private int _baseWidth; //Field offset: 0x10
	private int _baseHeight; //Field offset: 0x14
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"down", "up"}])]
	private readonly ValueTuple<RTHandle, RTHandle>[] _mips; //Field offset: 0x18

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"down", "up"}])]
	public ValueTuple<RTHandle, RTHandle> Item
	{
		 get { } //Length: 56
	}

	public StreakPyramid(HDCamera camera) { }

	private void Allocate(HDCamera camera) { }

	public bool CheckSize(HDCamera camera) { }

	public ValueTuple<RTHandle, RTHandle> get_Item(int index) { }

	public void Reallocate(HDCamera camera) { }

	public void Release() { }

}

