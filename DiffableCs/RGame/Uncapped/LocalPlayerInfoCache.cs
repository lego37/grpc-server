namespace Uncapped;

public class LocalPlayerInfoCache
{
	public int Rating; //Field offset: 0x10
	public int PrevRating; //Field offset: 0x14
	public MatchmakingLeague League; //Field offset: 0x18
	public MatchmakingLeague PrevLeague; //Field offset: 0x1C
	public bool WonMatch; //Field offset: 0x20
	public bool IsPlayerAFK; //Field offset: 0x21
	public bool IsFeatureJustUnlocked; //Field offset: 0x22
	public List<Reward> NewRewards; //Field offset: 0x28
	public List<EndOfGameProgressionReward> NewProgressionRewards; //Field offset: 0x30

	public LocalPlayerInfoCache() { }

	public void Reset() { }

}

