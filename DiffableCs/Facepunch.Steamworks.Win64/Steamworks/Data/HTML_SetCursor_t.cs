namespace Steamworks.Data;

internal struct HTML_SetCursor_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal uint EMouseCursor; //Field offset: 0x4

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_SetCursor_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

