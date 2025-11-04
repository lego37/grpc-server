namespace Uncapped;

public class ExchangeResultsByInput
{
	public IntKey<Entitlement> EntitlementKey; //Field offset: 0x10
	public int OccurenceCount; //Field offset: 0x14
	public Dictionary<IntKey`1<Entitlement>, Int32> GeneratedOutput; //Field offset: 0x18

	public ExchangeResultsByInput(IntKey<Entitlement> entitlementKey, int occurenceCount) { }

}

