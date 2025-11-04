namespace Steamworks.Data;

internal struct HTML_LinkAtPosition_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal uint UnBrowserHandle; //Field offset: 0x0
	internal uint X; //Field offset: 0x4
	internal uint Y; //Field offset: 0x8
	internal string PchURL; //Field offset: 0x10
	internal bool BInput; //Field offset: 0x18
	internal bool BLiveLink; //Field offset: 0x19

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static HTML_LinkAtPosition_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

