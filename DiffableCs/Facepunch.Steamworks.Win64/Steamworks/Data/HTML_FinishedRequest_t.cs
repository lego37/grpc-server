namespace Steamworks.Data;

internal struct HTML_FinishedRequest_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal string PchURL; //Field offset: 0x8
	internal string PchPageTitle; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_FinishedRequest_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

