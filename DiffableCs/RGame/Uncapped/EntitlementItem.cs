namespace Uncapped;

public class EntitlementItem
{
	private InventoryItem _inventoryItem; //Field offset: 0x10

	public IntKey<Entitlement> EntitlementKey
	{
		 get { } //Length: 60
	}

	internal ulong InventoryId
	{
		internal get { } //Length: 5
	}

	public int Quantity
	{
		 get { } //Length: 5
	}

	public EntitlementItem(InventoryItem inventoryItem) { }

	public IntKey<Entitlement> get_EntitlementKey() { }

	internal ulong get_InventoryId() { }

	public int get_Quantity() { }

	internal Amount ToAmount() { }

}

