namespace Uncapped.UI;

public class SocialLinkRewardRuntime : IObservableModel
{
	[CompilerGenerated]
	private readonly List<SocialLinkRewardItemRuntime> <RewardItems>k__BackingField; //Field offset: 0x10
	public Action SocialLinkRewardsUpdated; //Field offset: 0x18

	public List<SocialLinkRewardItemRuntime> RewardItems
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SocialLinkRewardRuntime() { }

	public void FromProto(RepeatedField<GrantedNewReward> unfilteredNewRewards) { }

	[CompilerGenerated]
	public List<SocialLinkRewardItemRuntime> get_RewardItems() { }

	public override void Observe(IModelObserver observer) { }

	public override void Unobserve(IModelObserver observer) { }

}

