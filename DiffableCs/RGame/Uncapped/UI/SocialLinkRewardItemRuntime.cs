namespace Uncapped.UI;

public class SocialLinkRewardItemRuntime : IObservableModel
{
	[CompilerGenerated]
	private Reward <Reward>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SocialLinkTypeFlag <SocialLinkType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RewardState <State>k__BackingField; //Field offset: 0x1C
	public Action RuntimeItemUpdated; //Field offset: 0x20

	public bool IsTwitchReward
	{
		 get { } //Length: 7
	}

	public private Reward Reward
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public private SocialLinkTypeFlag SocialLinkType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private RewardState State
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SocialLinkRewardItemRuntime() { }

	public static SocialLinkRewardItemRuntime FromProto(SocialLinkRewardItemState state) { }

	public bool get_IsTwitchReward() { }

	[CompilerGenerated]
	public Reward get_Reward() { }

	[CompilerGenerated]
	public SocialLinkTypeFlag get_SocialLinkType() { }

	[CompilerGenerated]
	public RewardState get_State() { }

	public override void Observe(IModelObserver observer) { }

	[CompilerGenerated]
	private void set_Reward(Reward value) { }

	[CompilerGenerated]
	private void set_SocialLinkType(SocialLinkTypeFlag value) { }

	[CompilerGenerated]
	private void set_State(RewardState value) { }

	public override void Unobserve(IModelObserver observer) { }

}

