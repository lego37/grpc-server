namespace Uncapped.UI;

public abstract class DailyLoginRewardTrackRuntime : IObservableModel
{
	protected DailyLoginRewardTrackKey _key; //Field offset: 0x10
	protected List<DailyLoginRewardItemRuntime> _rewardItems; //Field offset: 0x18
	public Action RewardTrackUpdated; //Field offset: 0x20
	[CompilerGenerated]
	private uint <Id>k__BackingField; //Field offset: 0x28

	public uint Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public List<DailyLoginRewardItemRuntime> RewardItems
	{
		 get { } //Length: 5
	}

	protected DailyLoginRewardTrackRuntime() { }

	public void FromProto(DailyLoginRewardTrackRuntimeState dailyRewardTrackRuntime) { }

	[CompilerGenerated]
	public uint get_Id() { }

	public List<DailyLoginRewardItemRuntime> get_RewardItems() { }

	public bool HasRewardItemByEntitlement(IntKey<Entitlement> entitlementKey) { }

	public override void Observe(IModelObserver observer) { }

	[CompilerGenerated]
	protected void set_Id(uint value) { }

	public override void Unobserve(IModelObserver observer) { }

	public void UpdateState(DailyLoginRewardTrackState updatedState) { }

}

