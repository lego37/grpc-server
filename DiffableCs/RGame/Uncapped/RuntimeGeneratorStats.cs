namespace Uncapped;

public class RuntimeGeneratorStats
{
	private Dictionary<IntKey`1<Entitlement>, RuntimeGeneratorItem> _generatedItems; //Field offset: 0x10

	public RuntimeGeneratorStats(InventoryDef generatorDef) { }

	public ValueCollection<IntKey<Entitlement>, RuntimeGeneratorItem> GetGeneratedItemsCollection() { }

	public RuntimeGeneratorItem GetItemStats(IntKey<Entitlement> entitlement) { }

	private void UnpackBundle(InventoryDef bundleDef, Entitlement topLevelGenerator, double weight) { }

	private double UnpackGenerator(InventoryDef currentGenerator, Entitlement topLevelGenerator, bool root, double parentWeight) { }

}

