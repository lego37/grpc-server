namespace Uncapped;

[CreateAssetMenu(fileName = "GrantImmunityArmyAbility", menuName = "Scriptable Objects/Abilities/GrantImmunityArmyAbility")]
public sealed class GrantImmunityArmyAbilityDefinition : AbilityDefinition
{
	[SerializeField]
	private LabelFilter _immunityTargetFilter; //Field offset: 0x48

	public LabelFilter ImmunityTargetFilter
	{
		 get { } //Length: 5
	}

	public GrantImmunityArmyAbilityDefinition() { }

	public LabelFilter get_ImmunityTargetFilter() { }

	public virtual AbilityConfig ToProto() { }

}

