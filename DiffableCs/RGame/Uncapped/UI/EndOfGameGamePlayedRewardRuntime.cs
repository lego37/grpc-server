namespace Uncapped.UI;

public class EndOfGameGamePlayedRewardRuntime
{
	private RewardState _rewardState; //Field offset: 0x10
	private Reward _reward; //Field offset: 0x18
	private GameHandle _gameHandle; //Field offset: 0x20
	private DateTime _lastActioned; //Field offset: 0x28

	public GameHandle GameHandle
	{
		 get { } //Length: 5
	}

	public DateTime LastActioned
	{
		 get { } //Length: 5
	}

	public Reward Reward
	{
		 get { } //Length: 5
	}

	public RewardState RewardState
	{
		 get { } //Length: 112
	}

	public EndOfGameGamePlayedRewardRuntime(GamePlayedRecord gamePlayed) { }

	public void FromProto(GamePlayedRecord gamePlayed) { }

	public GameHandle get_GameHandle() { }

	public DateTime get_LastActioned() { }

	public Reward get_Reward() { }

	public RewardState get_RewardState() { }

}

