namespace Uncapped;

public class ABTestingPostPGBotConfig : AbGroup<ABTestingLosingBotProbabilityValues>
{

	protected virtual int ABGroupCount
	{
		 get { } //Length: 6
	}

	public ABTestingPostPGBotConfig() { }

	protected virtual int get_ABGroupCount() { }

	public ABTestingPostPGBotConfig ToProto() { }

}

