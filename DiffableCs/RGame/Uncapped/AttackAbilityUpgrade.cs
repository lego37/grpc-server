namespace Uncapped;

public class AttackAbilityUpgrade
{
	[SerializeField]
	private Prerequisite _prerequisite; //Field offset: 0x10
	[SerializeField]
	private IntKey<AttackModifier> _attackModifier; //Field offset: 0x18

	public IntKey<AttackModifier> AttackModifier
	{
		 get { } //Length: 4
	}

	public Prerequisite Prerequisite
	{
		 get { } //Length: 5
	}

	public AttackAbilityUpgrade() { }

	public void FromProto(AttackAbilityUpgrade proto) { }

	public IntKey<AttackModifier> get_AttackModifier() { }

	public Prerequisite get_Prerequisite() { }

	public AttackAbilityUpgrade ToProto() { }

}

