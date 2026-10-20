namespace Uncapped;

public class EntitlementExchangeCost
{
	public SteamDigitalCurrencyType CurrencyType; //Field offset: 0x10
	public IntKey<Entitlement> EntitlementKey; //Field offset: 0x14
	public int CostAmount; //Field offset: 0x18

	public EntitlementExchangeCost(SteamDigitalCurrencyType currencyType, IntKey<Entitlement> entitlementKey, int costAmount) { }

	public bool CanPurchase(int amount) { }

	public bool IsDigitalCurrency() { }

}

