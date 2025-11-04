namespace Uncapped;

public class Modifier : IntegerElement<Modifier, ModifierTable>
{
	[SerializeField]
	private ModifierDefinition _definition; //Field offset: 0x18

	public ModifierDefinition Definition
	{
		 get { } //Length: 5
	}

	public Modifier() { }

	public ModifierDefinition get_Definition() { }

	public virtual string GetName() { }

}

