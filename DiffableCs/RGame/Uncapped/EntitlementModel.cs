namespace Uncapped;

public class EntitlementModel : IObservableModel
{
	public IntKey<Entitlement> EntitlementKey; //Field offset: 0x10
	public RarityType DefaultRarity; //Field offset: 0x14

	public EntitlementModel(IntKey<Entitlement> entitlementKey, RarityType defaultRarity = 1) { }

	public EntitlementModel(RewardItemEntitlement[] rewards, RarityType defaultRarity = 1) { }

	private override void Uncapped.UI.IObservableModel.Observe(IModelObserver observer) { }

	private override void Uncapped.UI.IObservableModel.Unobserve(IModelObserver observer) { }

}

