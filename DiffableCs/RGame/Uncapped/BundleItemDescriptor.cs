namespace Uncapped;

public class BundleItemDescriptor
{
	[SerializeField]
	private IntKey<Entitlement> _itemId; //Field offset: 0x10
	[SerializeField]
	private uint _quantity; //Field offset: 0x14

	public IntKey<Entitlement> EntitlementKey
	{
		 get { } //Length: 112
	}

	public uint Quantity
	{
		 get { } //Length: 4
	}

	public BundleItemDescriptor() { }

	public IntKey<Entitlement> get_EntitlementKey() { }

	public uint get_Quantity() { }

}

