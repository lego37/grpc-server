namespace Uncapped;

public class AIProfilesByGameMode
{
	[SerializeField]
	private GameMode _gameMode; //Field offset: 0x10
	[SerializeField]
	private AIProfileByWeight[] _opponentAIProfilesByWeight; //Field offset: 0x18
	[SerializeField]
	private AIProfileByWeight[] _teammateAIProfilesByWeight; //Field offset: 0x20
	[SerializeField]
	private AIProvingGroundsProfile[] _provingGroundsProfiles; //Field offset: 0x28

	public GameMode GameMode
	{
		 get { } //Length: 112
	}

	public AIProfileByWeight[] OpponentAIProfilesByWeight
	{
		 get { } //Length: 5
	}

	public AIProvingGroundsProfile[] ProvingGroundsProfiles
	{
		 get { } //Length: 5
	}

	public AIProfileByWeight[] TeammateAIProfilesByWeight
	{
		 get { } //Length: 5
	}

	public AIProfilesByGameMode() { }

	public GameMode get_GameMode() { }

	public AIProfileByWeight[] get_OpponentAIProfilesByWeight() { }

	public AIProvingGroundsProfile[] get_ProvingGroundsProfiles() { }

	public AIProfileByWeight[] get_TeammateAIProfilesByWeight() { }

	public AIConfigsByGameMode ToProto() { }

}

