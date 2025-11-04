namespace Steamworks.Data;

public struct LeaderboardEntry
{
	public Friend User; //Field offset: 0x0
	public int GlobalRank; //Field offset: 0x8
	public int Score; //Field offset: 0xC
	public Int32[] Details; //Field offset: 0x10

	internal static LeaderboardEntry From(LeaderboardEntry_t e, Int32[] detailsBuffer) { }

}

