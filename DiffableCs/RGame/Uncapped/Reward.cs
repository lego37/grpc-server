namespace Uncapped;

public class Reward
{
	[SerializeField]
	private RewardType _rewardType; //Field offset: 0x10
	[SerializeField]
	private RewardItemEntitlement[] _items; //Field offset: 0x18
	[SerializeField]
	private RewardItemFeatureUnlock[] _features; //Field offset: 0x20
	[SerializeField]
	private RewardItemStat[] _stats; //Field offset: 0x28

	public RewardItemFeatureUnlock[] Features
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public RewardItemEntitlement[] Items
	{
		 get { } //Length: 5
		 set { } //Length: 82
	}

	public RewardType RewardType
	{
		 get { } //Length: 112
	}

	public RewardItemStat[] Stats
	{
		 get { } //Length: 5
	}

	public Reward() { }

	public void FromProto(Reward reward) { }

	public RewardItemFeatureUnlock[] get_Features() { }

	public RewardItemEntitlement[] get_Items() { }

	public RewardType get_RewardType() { }

	public RewardItemStat[] get_Stats() { }

	public bool IsEmpty() { }

	public void MergeWithRewards(IEnumerable<Reward> rewards) { }

	public void Reset() { }

	public void set_Features(RewardItemFeatureUnlock[] value) { }

	public void set_Items(RewardItemEntitlement[] value) { }

	public Reward ToProto() { }

}

