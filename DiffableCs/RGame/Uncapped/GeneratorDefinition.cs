namespace Uncapped;

public class GeneratorDefinition
{
	[SerializeField]
	private GeneratorItemDescriptor[] _items; //Field offset: 0x10

	public GeneratorItemDescriptor[] Items
	{
		 get { } //Length: 5
	}

	public GeneratorDefinition() { }

	public GeneratorItemDescriptor[] get_Items() { }

	public double GetDropChance(IntKey<Entitlement> entitlementKey) { }

	public string ToJson() { }

	private void UnpackBundle(EntitlementDefinition incomingBundle, IntKey<Entitlement> parentEntitlementKey, double weight, ref double itemWeight) { }

	private void UnpackGenerator(EntitlementDefinition incomingGenerator, IntKey<Entitlement> parentEntitlementKey, double parentWeight, ref double itemWeight) { }

}

