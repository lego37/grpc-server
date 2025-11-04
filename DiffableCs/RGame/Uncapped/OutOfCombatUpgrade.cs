namespace Uncapped;

public class OutOfCombatUpgrade
{
	[SerializeField]
	private Prerequisite _prerequisite; //Field offset: 0x10
	[SerializeField]
	private IntKey<Modifier> _modifierKey; //Field offset: 0x18

	public IntKey<Modifier> ModifierKey
	{
		 get { } //Length: 4
	}

	public Prerequisite Prerequisite
	{
		 get { } //Length: 5
	}

	public OutOfCombatUpgrade() { }

	public IntKey<Modifier> get_ModifierKey() { }

	public Prerequisite get_Prerequisite() { }

	public OutOfCombatUpgrade ToProto() { }

}

