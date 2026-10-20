namespace Steamworks.Data;

internal struct GSStatsReceived_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal Result Result; //Field offset: 0x0
	internal ulong SteamIDUser; //Field offset: 0x4

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static GSStatsReceived_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

