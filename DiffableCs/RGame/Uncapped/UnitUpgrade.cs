namespace Uncapped;

public class UnitUpgrade
{
	[SerializeField]
	private Prerequisite _prerequisite; //Field offset: 0x10
	[SerializeField]
	private IntKey<Modifier> _attributeModifier; //Field offset: 0x18

	public IntKey<Modifier> Attribute_modifier
	{
		 get { } //Length: 4
	}

	public Prerequisite Prerequisite
	{
		 get { } //Length: 5
	}

	public UnitUpgrade() { }

	public IntKey<Modifier> get_Attribute_modifier() { }

	public Prerequisite get_Prerequisite() { }

}

