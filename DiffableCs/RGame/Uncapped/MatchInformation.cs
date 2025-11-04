namespace Uncapped;

public class MatchInformation
{
	public bool InActiveMatch; //Field offset: 0x10
	public bool IsReplay; //Field offset: 0x11
	public bool IsFTUE; //Field offset: 0x12
	public bool IsAiMatch; //Field offset: 0x13
	public bool IsCustomGame; //Field offset: 0x14
	public bool IsCompletedFTUE; //Field offset: 0x15
	public ProvingGroundsRewardScreenState ProvingGroundsRewardScreen; //Field offset: 0x18
	public bool MatchCompleted; //Field offset: 0x1C
	public uint WinningAllianceId; //Field offset: 0x20
	public uint PlayerCount; //Field offset: 0x24
	public GameMode GameMode; //Field offset: 0x28

	public MatchInformation() { }

	public void Reset() { }

}

