namespace Uncapped;

public class ABTestingPGBotDifficultyAdjustment
{
	public int WinThreshold; //Field offset: 0x10
	public uint NumConsecutiveWins; //Field offset: 0x14
	public int WinAdjustmentValue; //Field offset: 0x18
	public uint NumConsecutiveLosses; //Field offset: 0x1C
	public int LossAdjustmentValue; //Field offset: 0x20

	public ABTestingPGBotDifficultyAdjustment() { }

	public ABTestingBotDifficultyAdjustment ToProto() { }

}

