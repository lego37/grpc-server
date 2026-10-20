namespace Uncapped;

public class GeneratorItemDescriptor
{
	[SerializeField]
	private IntKey<Entitlement> _itemId; //Field offset: 0x10
	[SerializeField]
	private uint _weight; //Field offset: 0x14

	public IntKey<Entitlement> EntitlementKey
	{
		 get { } //Length: 112
	}

	public uint Weight
	{
		 get { } //Length: 4
	}

	public GeneratorItemDescriptor() { }

	public IntKey<Entitlement> get_EntitlementKey() { }

	public uint get_Weight() { }

}

