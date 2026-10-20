namespace Uncapped;

public class RuntimeBundle
{
	public RuntimeBundleItem[] BundleItems; //Field offset: 0x10

	public RuntimeBundle(InventoryDef bundleDef) { }

	public int GetBundleTotalCurrencyAmount(SteamDigitalCurrencyType currencyType) { }

	private bool IsCurrencyBundle() { }

}

