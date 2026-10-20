namespace Uncapped.UI;

public abstract class ProgressionRuntime : IObservableModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ProgressionRewardItemRuntime, Boolean> <>9__61_1; //Field offset: 0x8
		public static Comparison<ProgressionRewardItemRuntime> <>9__69_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <GetAllLockedItemsToLevel>b__61_1(ProgressionRewardItemRuntime item) { }

		internal int <MergeRewardsByRequiredProgress>b__69_0(ProgressionRewardItemRuntime a, ProgressionRewardItemRuntime b) { }

	}

	protected List<ProgressionRewardItemRuntime> _rewardItems; //Field offset: 0x10
	protected StatSourceCollection _statSourceCollection; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <MaxLevelProgress>k__BackingField; //Field offset: 0x20
	public Action ProgressionUpdated; //Field offset: 0x28
	[CompilerGenerated]
	private uint <Id>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private uint <CurrentLevel>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private ulong <CurrentTotalProgress>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ulong <CurrentProgressToNextLevel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private ulong <TotalProgressToNextLevel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private uint <PreviousLevel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ulong <PreviousProgressToNextLevel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private ulong <PreviousTotalProgressToNextLevel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private ulong <PreviousTotalProgress>k__BackingField; //Field offset: 0x68
	private Nullable<IntKey`1<Entitlement>> _autoSelectedEntitlementReward; //Field offset: 0x70

	public Nullable<IntKey`1<Entitlement>> AutoSelectedEntitlementReward
	{
		 get { } //Length: 5
	}

	public private uint CurrentLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ulong CurrentProgressToNextLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private ulong CurrentTotalProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public bool HasClaimedAllRewards
	{
		 get { } //Length: 374
	}

	public uint Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool JustAcquiredLastRewardItem
	{
		 get { } //Length: 152
	}

	public uint MaximumLevel
	{
		 get { } //Length: 65
	}

	public private ulong MaxLevelProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private uint PreviousLevel
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ulong PreviousProgressToNextLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private ulong PreviousTotalProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private ulong PreviousTotalProgressToNextLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public List<ProgressionRewardItemRuntime> RewardItems
	{
		 get { } //Length: 5
	}

	public private ulong TotalProgressToNextLevel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	protected ProgressionRuntime() { }

	[CompilerGenerated]
	private ProgressionRewardItemRuntime <GetAllLockedItemsToLevel>b__61_0(int i) { }

	protected void AssignProgressionRequiredLevel() { }

	public void AutoSelectProgressionReward(IntKey<Entitlement> entitlementKey) { }

	public void ClearAutoSelectedEntitlementReward() { }

	internal void CompleteAutoSelection() { }

	public List<ProgressionRewardItemRuntime> FromProto(ProgressionRuntimeState progressionTrack, bool isFree) { }

	public Nullable<IntKey`1<Entitlement>> get_AutoSelectedEntitlementReward() { }

	[CompilerGenerated]
	public uint get_CurrentLevel() { }

	[CompilerGenerated]
	public ulong get_CurrentProgressToNextLevel() { }

	[CompilerGenerated]
	public ulong get_CurrentTotalProgress() { }

	public bool get_HasClaimedAllRewards() { }

	[CompilerGenerated]
	public uint get_Id() { }

	public bool get_JustAcquiredLastRewardItem() { }

	public uint get_MaximumLevel() { }

	[CompilerGenerated]
	public ulong get_MaxLevelProgress() { }

	[CompilerGenerated]
	public uint get_PreviousLevel() { }

	[CompilerGenerated]
	public ulong get_PreviousProgressToNextLevel() { }

	[CompilerGenerated]
	public ulong get_PreviousTotalProgress() { }

	[CompilerGenerated]
	public ulong get_PreviousTotalProgressToNextLevel() { }

	public List<ProgressionRewardItemRuntime> get_RewardItems() { }

	[CompilerGenerated]
	public ulong get_TotalProgressToNextLevel() { }

	public IEnumerable<ProgressionRewardItemRuntime> GetAllLockedItemsToLevel(uint level) { }

	public Reward GetNewlyGrantedAdditionalReward(EndOfGameProgressionReward reward, ProgressionKey targetProgressionKey) { }

	public ProgressionRewardItemRuntime GetRewardItemForLevel(uint level) { }

	private Reward[] GetRewardsToMerge(List<ProgressionRewardItemRuntime> rewardItems, int start, int end) { }

	public ulong GetTotalProgressToLevel(uint level) { }

	public bool HasRewardItemByEntitlement(IntKey<Entitlement> entitlementKey) { }

	private bool IsRewardInProgressionRewardCollection(List<EndOfGameProgressionReward> newRewards, ProgressionKey targetProgressionKey) { }

	public abstract bool IsSubscribed() { }

	private void MergeRewardsByRequiredProgress(List<ProgressionRewardItemRuntime> rewardItems) { }

	public override void Observe(IModelObserver observer) { }

	[CompilerGenerated]
	private void set_CurrentLevel(uint value) { }

	[CompilerGenerated]
	private void set_CurrentProgressToNextLevel(ulong value) { }

	[CompilerGenerated]
	private void set_CurrentTotalProgress(ulong value) { }

	[CompilerGenerated]
	protected void set_Id(uint value) { }

	[CompilerGenerated]
	private void set_MaxLevelProgress(ulong value) { }

	[CompilerGenerated]
	private void set_PreviousLevel(uint value) { }

	[CompilerGenerated]
	private void set_PreviousProgressToNextLevel(ulong value) { }

	[CompilerGenerated]
	private void set_PreviousTotalProgress(ulong value) { }

	[CompilerGenerated]
	private void set_PreviousTotalProgressToNextLevel(ulong value) { }

	[CompilerGenerated]
	private void set_TotalProgressToNextLevel(ulong value) { }

	public abstract uint SubscriptionPrice() { }

	public override void Unobserve(IModelObserver observer) { }

	public void UpdateProgressionLevel(ulong playerProgress, StateUpdateSource source) { }

	public void UpdateState(IEnumerable<ProgressionRewardItemRuntime> rewardItems, ProgressionState updatedState) { }

	public bool WereAdditionalRewardsGranted(List<EndOfGameProgressionReward> newRewards, ProgressionKey targetProgressionKey) { }

}

