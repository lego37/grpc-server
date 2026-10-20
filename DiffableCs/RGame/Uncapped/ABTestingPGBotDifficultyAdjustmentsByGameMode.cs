namespace Uncapped;

public class ABTestingPGBotDifficultyAdjustmentsByGameMode
{
	public GameMode GameMode; //Field offset: 0x10
	public ABTestingPGBotDifficultyAdjustment[] DifficultyAdjustments; //Field offset: 0x18

	public ABTestingPGBotDifficultyAdjustmentsByGameMode() { }

	public ABTestingPGBotDifficultyAdjustmentByGameMode ToProto() { }

}

