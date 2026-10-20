namespace Steamworks.Data;

internal struct HTML_HorizontalScroll_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal uint UnScrollMax; //Field offset: 0x4
	internal uint UnScrollCurrent; //Field offset: 0x8
	internal float FlPageScale; //Field offset: 0xC
	internal bool BVisible; //Field offset: 0x10
	internal uint UnPageSize; //Field offset: 0x14

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_HorizontalScroll_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

