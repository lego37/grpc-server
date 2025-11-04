namespace Steamworks.Data;

internal struct HTML_StartRequest_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal string PchURL; //Field offset: 0x8
	internal string PchTarget; //Field offset: 0x10
	internal string PchPostData; //Field offset: 0x18
	internal bool BIsRedirect; //Field offset: 0x20

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_StartRequest_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

