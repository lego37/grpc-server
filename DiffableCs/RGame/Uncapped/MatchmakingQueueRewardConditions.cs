namespace Uncapped;

public class MatchmakingQueueRewardConditions
{
	[SerializeField]
	private GameMode _queueType; //Field offset: 0x10
	[SerializeField]
	private double _xpEarnedPerMinute; //Field offset: 0x18
	[SerializeField]
	private double _xpEarnedMax; //Field offset: 0x20
	private GameMode[] _validGameModes; //Field offset: 0x28

	public GameMode QueueType
	{
		 get { } //Length: 112
	}

	public double XpEarnedMax
	{
		 get { } //Length: 6
	}

	public double XpEarnedPerMinute
	{
		 get { } //Length: 6
	}

	public MatchmakingQueueRewardConditions() { }

	public GameMode get_QueueType() { }

	public double get_XpEarnedMax() { }

	public double get_XpEarnedPerMinute() { }

	public MatchmakingQueueRewardConditions ToProto() { }

}

