namespace Uncapped;

public class MatchmakingRating
{
	public GameMode GameMode; //Field offset: 0x10
	public int ExternalRating; //Field offset: 0x14
	public MatchmakingLeague League; //Field offset: 0x18
	public PlayerGameHandle PlayerHandle; //Field offset: 0x20
	public double DebugMMR; //Field offset: 0x28
	public double DebugVariance; //Field offset: 0x30

	public MatchmakingRating() { }

	public MatchmakingRating(MatchmakingRating rating) { }

	public void FromProto(MatchmakingRating rating) { }

}

