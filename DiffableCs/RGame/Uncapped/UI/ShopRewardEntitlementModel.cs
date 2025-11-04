namespace Uncapped.UI;

public class ShopRewardEntitlementModel
{
	public IntKey<Entitlement> EntitlementKey; //Field offset: 0x10
	public int ItemCount; //Field offset: 0x14
	public bool IsSeasonItem; //Field offset: 0x18

	public ShopRewardEntitlementModel(IntKey<Entitlement> entitlementKey, int itemCount, bool isSeasonItem) { }

}

