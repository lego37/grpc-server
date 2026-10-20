namespace Steamworks.Data;

internal struct LeaderboardScoreUploaded_t : ICallbackData
{
	public static int _datasize; //Field offset: 0x0
	internal byte Success; //Field offset: 0x0
	internal ulong SteamLeaderboard; //Field offset: 0x8
	internal int Score; //Field offset: 0x10
	internal byte ScoreChanged; //Field offset: 0x14
	internal int GlobalRankNew; //Field offset: 0x18
	internal int GlobalRankPrevious; //Field offset: 0x1C

	public override CallbackType CallbackType
	{
		 get { } //Length: 6
	}

	public override int DataSize
	{
		 get { } //Length: 82
	}

	private static LeaderboardScoreUploaded_t() { }

	public override CallbackType get_CallbackType() { }

	public override int get_DataSize() { }

}

