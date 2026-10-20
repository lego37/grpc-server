namespace Uncapped;

public class Entitlement : IntegerElement<Entitlement, EntitlementTable>
{
	[SerializeField]
	private bool _active; //Field offset: 0x18
	[SerializeField]
	private EntitlementDefinition _definition; //Field offset: 0x20

	public bool Active
	{
		 get { } //Length: 5
	}

	public EntitlementDefinition Definition
	{
		 get { } //Length: 5
	}

	public Entitlement() { }

	public bool get_Active() { }

	public EntitlementDefinition get_Definition() { }

	public virtual string GetName() { }

}

