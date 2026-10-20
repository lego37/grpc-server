namespace Uncapped;

public class ABTestingInPGBotConfig : AbGroup<ABTestingBotDifficultyConfigGroup>
{

	protected virtual int ABGroupCount
	{
		 get { } //Length: 6
	}

	public ABTestingInPGBotConfig() { }

	protected virtual int get_ABGroupCount() { }

	public ABTestingInPGBotConfig ToProto() { }

}

