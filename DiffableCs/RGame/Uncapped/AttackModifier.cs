namespace Uncapped;

public class AttackModifier : IntegerElement<AttackModifier, AttackModifierTable>
{
	[SerializeField]
	private AttackModifierDefinition _definition; //Field offset: 0x18

	public AttackModifierDefinition Definition
	{
		 get { } //Length: 5
	}

	public AttackModifier() { }

	public AttackModifierDefinition get_Definition() { }

	public virtual string GetName() { }

}

