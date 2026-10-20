namespace Uncapped;

public class ExchangeGeneratorContext
{
	public Dictionary<InventoryItem, Int32> Results; //Field offset: 0x10
	public IntKey<Entitlement> GeneratorEntitlementKey; //Field offset: 0x18
	public int GeneratorsOpened; //Field offset: 0x1C

	public ExchangeGeneratorContext() { }

	public void Complete() { }

}

