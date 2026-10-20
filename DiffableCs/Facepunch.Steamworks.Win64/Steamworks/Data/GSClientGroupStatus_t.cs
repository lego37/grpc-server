namespace Steamworks.Data;

internal struct GSClientGroupStatus_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDUser; //Field offset: 0x0
	internal ulong SteamIDGroup; //Field offset: 0x8
	internal bool Member; //Field offset: 0x10
	internal bool Officer; //Field offset: 0x11

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GSClientGroupStatus_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

