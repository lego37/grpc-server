namespace Uncapped;

public class RuntimeGeneratorItem
{
	public IntKey<Entitlement> Entitlement; //Field offset: 0x10
	public double Weight; //Field offset: 0x18
	public double DropChance; //Field offset: 0x20
	public double DropChanceEditor; //Field offset: 0x28

	public RuntimeGeneratorItem(Entitlement topLevelGenerator, InventoryDef itemDef, double weight) { }

}

