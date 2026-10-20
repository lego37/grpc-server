namespace Uncapped.UI;

public class ProgressionRewardItemRuntime : IObservableModel
{
	private uint _id; //Field offset: 0x10
	private bool _justAcquired; //Field offset: 0x14
	private RewardState _state; //Field offset: 0x18
	private bool _requiresSubscription; //Field offset: 0x1C
	private Reward _reward; //Field offset: 0x20
	private DateTime _lastActioned; //Field offset: 0x28
	private ProgressionCriteria _criteria; //Field offset: 0x30
	public Action RuntimeUpdated; //Field offset: 0x38
	[CompilerGenerated]
	private uint <RequiredLevel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ulong <RequiredProgress>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <ShowRequiredProgress>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <ClaimAnimationFinished>k__BackingField; //Field offset: 0x51

	public bool ClaimAnimationFinished
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ProgressionCriteria Criteria
	{
		 get { } //Length: 5
	}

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

	public bool JustAcquired
	{
		 get { } //Length: 5
	}

	public DateTime LastActioned
	{
		 get { } //Length: 5
	}

	public uint RequiredLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private ulong RequiredProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public bool RequiresSubscription
	{
		 get { } //Length: 5
	}

	public Reward Reward
	{
		 get { } //Length: 5
	}

	public bool ShowRequiredProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RewardState State
	{
		 get { } //Length: 4
	}

	public ProgressionRewardItemRuntime() { }

	public void DebugClearProgression() { }

	public void FromProto(ProgressionItemConfig message, ProgressionItemState state, bool isFree) { }

	[CompilerGenerated]
	public bool get_ClaimAnimationFinished() { }

	public ProgressionCriteria get_Criteria() { }

	public uint get_Id() { }

	public bool get_ItemClaimed() { }

	public bool get_ItemLocked() { }

	public bool get_ItemPending() { }

	public RewardType get_ItemRewardType() { }

	public bool get_JustAcquired() { }

	public DateTime get_LastActioned() { }

	[CompilerGenerated]
	public uint get_RequiredLevel() { }

	[CompilerGenerated]
	public ulong get_RequiredProgress() { }

	public bool get_RequiresSubscription() { }

	public Reward get_Reward() { }

	[CompilerGenerated]
	public bool get_ShowRequiredProgress() { }

	public RewardState get_State() { }

	public override void Observe(IModelObserver observer) { }

	[CompilerGenerated]
	public void set_ClaimAnimationFinished(bool value) { }

	[CompilerGenerated]
	public void set_RequiredLevel(uint value) { }

	[CompilerGenerated]
	private void set_RequiredProgress(ulong value) { }

	[CompilerGenerated]
	public void set_ShowRequiredProgress(bool value) { }

	public override void Unobserve(IModelObserver observer) { }

	public void UpdateState(ProgressionItemState state) { }

}

