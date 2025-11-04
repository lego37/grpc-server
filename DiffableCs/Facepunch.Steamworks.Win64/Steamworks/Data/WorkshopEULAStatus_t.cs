namespace Steamworks.Data;

internal struct WorkshopEULAStatus_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal AppId AppID; //Field offset: 0x4
	internal uint Version; //Field offset: 0x8
	internal uint TAction; //Field offset: 0xC
	internal bool Accepted; //Field offset: 0x10
	internal bool NeedsAction; //Field offset: 0x11

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static WorkshopEULAStatus_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

