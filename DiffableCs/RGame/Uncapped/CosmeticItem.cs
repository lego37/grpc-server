namespace Uncapped;

public class CosmeticItem : IntegerElement<CosmeticItem, CosmeticItemTable>, IEntitlementEnforced, IIntegerElement, IComparable
{
	[SerializeField]
	private CosmeticDefinition _definition; //Field offset: 0x18

	public CosmeticDefinition Definition
	{
		 get { } //Length: 5
	}

	private string Name
	{
		private get { } //Length: 20
	}

	public CosmeticItem() { }

	public CosmeticDefinition get_Definition() { }

	private string get_Name() { }

	public virtual string GetName() { }

	private override IntKey<Entitlement> Uncapped.IEntitlementEnforced.GetEntitlement() { }

}

