namespace Uncapped.UI;

public class BundlePreviewModel
{
	private List<ValueTuple`2<IntKey`1<Entitlement>, UInt32>> _bundledEntitlements; //Field offset: 0x10
	private List<FeatureUnlockBit> _bundledFeatures; //Field offset: 0x18

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"entitlememnt", "amount"}])]
	public List<ValueTuple`2<IntKey`1<Entitlement>, UInt32>> BundledEntitlements
	{
		 get { } //Length: 5
	}

	public List<FeatureUnlockBit> BundledFeatures
	{
		 get { } //Length: 5
	}

	public BundlePreviewModel(IntKey<Entitlement> bundleEntitlement) { }

	public BundlePreviewModel(RewardItemEntitlement[] entitlementItems) { }

	public BundlePreviewModel(Reward reward) { }

	public List<ValueTuple`2<IntKey`1<Entitlement>, UInt32>> get_BundledEntitlements() { }

	public List<FeatureUnlockBit> get_BundledFeatures() { }

}

