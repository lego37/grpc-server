namespace Steamworks.Data;

internal struct UserStatsUnloaded_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamIDUser; //Field offset: 0x0

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static UserStatsUnloaded_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

