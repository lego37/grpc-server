namespace Uncapped.UI;

public class DailyLoginRewardItemRuntime : IObservableModel
{
	private uint _id; //Field offset: 0x10
	private RewardState _state; //Field offset: 0x14
	private Reward _reward; //Field offset: 0x18
	private DateTime _lastActioned; //Field offset: 0x20
	public Action RuntimeUpdated; //Field offset: 0x28

	public uint Id
	{
		 get { } //Length: 112
	}

	public bool ItemClaimed
	{
		 get { } //Length: 8
	}

	public bool ItemLocked
	{
		 get { } //Length: 8
	}

	public bool ItemPending
	{
		 get { } //Length: 8
	}

	public RewardType ItemRewardType
	{
		 get { } //Length: 26
	}

	public DateTime LastActioned
	{
		 get { } //Length: 5
	}

	public Reward Reward
	{
		 get { } //Length: 5
	}

	public RewardState State
	{
		 get { } //Length: 4
	}

	public DailyLoginRewardItemRuntime() { }

	public void DebugClearProgression() { }

	public void FromProto(DailyLoginRewardItemConfig message, DailyLoginRewardItemState state) { }

	public uint get_Id() { }

	public bool get_ItemClaimed() { }

	public bool get_ItemLocked() { }

	public bool get_ItemPending() { }

	public RewardType get_ItemRewardType() { }

	public DateTime get_LastActioned() { }

	public Reward get_Reward() { }

	public RewardState get_State() { }

	public override void Observe(IModelObserver observer) { }

	public override void Unobserve(IModelObserver observer) { }

	public void UpdateState(DailyLoginRewardItemState state) { }

}

