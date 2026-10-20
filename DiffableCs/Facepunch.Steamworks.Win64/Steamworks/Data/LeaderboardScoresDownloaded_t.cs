namespace Steamworks.Data;

internal struct LeaderboardScoresDownloaded_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal ulong SteamLeaderboard; //Field offset: 0x0
	internal ulong SteamLeaderboardEntries; //Field offset: 0x8
	internal int CEntryCount; //Field offset: 0x10

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LeaderboardScoresDownloaded_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

