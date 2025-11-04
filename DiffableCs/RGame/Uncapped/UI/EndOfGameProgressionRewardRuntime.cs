namespace Uncapped.UI;

public class EndOfGameProgressionRewardRuntime
{
	private ProgressionKey _key; //Field offset: 0x10
	private uint _id; //Field offset: 0x18
	private RewardState _rewardState; //Field offset: 0x1C
	private Reward _reward; //Field offset: 0x20
	private DateTime _lastActioned; //Field offset: 0x28

	public uint Id
	{
		 get { } //Length: 4
	}

	public ProgressionKey Key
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
		 get { } //Length: 4
	}

	public EndOfGameProgressionRewardRuntime(EndOfGameProgressionReward message) { }

	public void FromProto(EndOfGameProgressionReward message) { }

	public uint get_Id() { }

	public ProgressionKey get_Key() { }

	public DateTime get_LastActioned() { }

	public Reward get_Reward() { }

	public RewardState get_RewardState() { }

}

