namespace Uncapped.Collections;

[DefaultMember("Item")]
public struct NativeSparseSetJobData
{
	[ReadOnly]
	internal ReadOnly<Int32> _sparse; //Field offset: 0x0
	[ReadOnly]
	internal NativeSlice<UInt32> _dense; //Field offset: 0x0
	[ReadOnly]
	internal uint _valueMask; //Field offset: 0x0
	[ReadOnly]
	internal NativeSlice<T> _data; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 102
	}

	public T get_Item(int index) { }

	public bool ResolveIndex(uint item, out int index) { }

}

