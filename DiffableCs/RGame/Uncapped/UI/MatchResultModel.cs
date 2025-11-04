namespace Uncapped.UI;

public class MatchResultModel
{
	public GameMode GameMode; //Field offset: 0x10
	public bool IsCustomGame; //Field offset: 0x14
	public uint WinningAlliance; //Field offset: 0x18
	public uint PlayerCount; //Field offset: 0x1C
	public SimPlayer[] Players; //Field offset: 0x20
	public bool IsReplay; //Field offset: 0x28
	public MatchmakingLeague PrevLeague; //Field offset: 0x2C
	public int Rating; //Field offset: 0x30
	public int RatingChange; //Field offset: 0x34
	public int SCOwned; //Field offset: 0x38
	public int SCEarned; //Field offset: 0x3C

	public MatchResultModel() { }

}

