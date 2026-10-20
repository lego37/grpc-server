namespace Uncapped;

[CreateAssetMenu(fileName = "ABTestingBotConfigDefinition", menuName = "Scriptable Objects/AB Testing Bot Config")]
public class ABTestingBotConfigDefinition : ScriptableObject
{
	[SerializeField]
	private ABTestingPostPGBotConfig _postPGConfig; //Field offset: 0x18
	[SerializeField]
	private ABTestingInPGBotConfig _inPGConfig; //Field offset: 0x20

	public ABTestingInPGBotConfig InPGConfig
	{
		 get { } //Length: 5
	}

	public ABTestingPostPGBotConfig PostPGConfig
	{
		 get { } //Length: 5
	}

	public ABTestingBotConfigDefinition() { }

	public ABTestingInPGBotConfig get_InPGConfig() { }

	public ABTestingPostPGBotConfig get_PostPGConfig() { }

	public ABTestingBotConfig ToProto() { }

}

