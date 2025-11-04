namespace Steamworks.Data;

internal struct HTML_URLChanged_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal string PchURL; //Field offset: 0x8
	internal string PchPostData; //Field offset: 0x10
	internal bool BIsRedirect; //Field offset: 0x18
	internal string PchPageTitle; //Field offset: 0x20
	internal bool BNewNavigation; //Field offset: 0x28

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_URLChanged_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

