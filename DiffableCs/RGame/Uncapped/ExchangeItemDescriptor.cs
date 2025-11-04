namespace Uncapped;

public class ExchangeItemDescriptor
{
	[SerializeField]
	private ItemDescriptorType _itemDescriptorType; //Field offset: 0x10
	[SerializeField]
	private IntKey<Entitlement> _itemId; //Field offset: 0x14
	[SerializeField]
	private RarityType _rarity; //Field offset: 0x18
	[SerializeField]
	private uint _quantity; //Field offset: 0x1C

	public IntKey<Entitlement> EntitlementKey
	{
		 get { } //Length: 4
	}

	public ItemDescriptorType ItemDescriptorType
	{
		 get { } //Length: 112
	}

	public uint Quantity
	{
		 get { } //Length: 4
	}

	public RarityType Rarity
	{
		 get { } //Length: 4
	}

	public ExchangeItemDescriptor() { }

	public IntKey<Entitlement> get_EntitlementKey() { }

	public ItemDescriptorType get_ItemDescriptorType() { }

	public uint get_Quantity() { }

	public RarityType get_Rarity() { }

	public string Summarize() { }

}

