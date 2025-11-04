namespace Steamworks.Data;

public struct LeaderboardUpdate
{
	public int Score; //Field offset: 0x0
	public bool Changed; //Field offset: 0x4
	public int NewGlobalRank; //Field offset: 0x8
	public int OldGlobalRank; //Field offset: 0xC

	public int RankChange
	{
		 get { } //Length: 7
	}

	internal static LeaderboardUpdate From(LeaderboardScoreUploaded_t e) { }

	public int get_RankChange() { }

}

