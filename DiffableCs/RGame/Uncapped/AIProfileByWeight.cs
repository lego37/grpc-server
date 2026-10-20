namespace Uncapped;

public class AIProfileByWeight
{
	private AIProfilesByGameMode _aiProfilesByGameMode; //Field offset: 0x10
	public IntKey<AIProfile> AiProfile; //Field offset: 0x18
	[SerializeField]
	private uint _weight; //Field offset: 0x1C

	public uint Weight
	{
		 get { } //Length: 4
	}

	public AIProfileByWeight(AIProfilesByGameMode config) { }

	public uint get_Weight() { }

	public AIProfileByWeight ToProto() { }

}

