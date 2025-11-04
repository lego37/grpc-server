namespace Uncapped;

public class ActiveAbilityGroup : IntegerElement<ActiveAbilityGroup, ActiveAbilityGroupTable>
{
	[SerializeField]
	private AbilityGroup _abilityGroup; //Field offset: 0x18

	public AbilityGroup AbilityGroup
	{
		 get { } //Length: 5
	}

	public ActiveAbilityGroup() { }

	public AbilityGroup get_AbilityGroup() { }

	public virtual string GetName() { }

}

