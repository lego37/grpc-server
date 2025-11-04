namespace Steamworks.Data;

internal struct HTML_NewWindow_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal string PchURL; //Field offset: 0x8
	internal uint UnX; //Field offset: 0x10
	internal uint UnY; //Field offset: 0x14
	internal uint UnWide; //Field offset: 0x18
	internal uint UnTall; //Field offset: 0x1C
	internal uint UnNewWindow_BrowserHandle_IGNORE; //Field offset: 0x20

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_NewWindow_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

