namespace Uncapped;

public class PurchaseErrorStringEntry : IntegerElement<PurchaseErrorStringEntry, PurchaseErrorStringTable>
{
	public CraftItemStatus ErrorType; //Field offset: 0x18
	public LocalizedString Description; //Field offset: 0x20

	public PurchaseErrorStringEntry() { }

	public virtual string GetName() { }

}

