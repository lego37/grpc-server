namespace Uncapped;

public class SteamGeneratorContext : ICloneable
{
	public Dictionary<InventoryItem, Int32> Results; //Field offset: 0x10
	public Dictionary<IntKey`1<Entitlement>, Int32> ContinuationResults; //Field offset: 0x18
	public InventoryDefId GeneratorDefId; //Field offset: 0x20
	public int RequestedNumberToGenerate; //Field offset: 0x24
	public int GenerationsThisBatch; //Field offset: 0x28
	public int GenerationsWithContinuation; //Field offset: 0x2C
	public bool WasSuccessful; //Field offset: 0x30
	public Mutex Mutex; //Field offset: 0x38

	public SteamGeneratorContext() { }

	public override object Clone() { }

}

