namespace Steamworks.Data;

internal struct HTML_NeedsPaint_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal string PBGRA; //Field offset: 0x8
	internal uint UnWide; //Field offset: 0x10
	internal uint UnTall; //Field offset: 0x14
	internal uint UnUpdateX; //Field offset: 0x18
	internal uint UnUpdateY; //Field offset: 0x1C
	internal uint UnUpdateWide; //Field offset: 0x20
	internal uint UnUpdateTall; //Field offset: 0x24
	internal uint UnScrollX; //Field offset: 0x28
	internal uint UnScrollY; //Field offset: 0x2C
	internal float FlPageScale; //Field offset: 0x30
	internal uint UnPageSerial; //Field offset: 0x34

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_NeedsPaint_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

