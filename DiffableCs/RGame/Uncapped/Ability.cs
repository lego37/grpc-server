namespace Uncapped;

public class Ability : IntegerElement<Ability, AbilityTable>
{
	[SerializeField]
	private AbilityDefinition _definition; //Field offset: 0x18

	public AbilityDefinition Definition
	{
		 get { } //Length: 5
	}

	private string Name
	{
		private get { } //Length: 20
	}

	public Ability() { }

	public AbilityDefinition get_Definition() { }

	private string get_Name() { }

	public virtual string GetName() { }

}

