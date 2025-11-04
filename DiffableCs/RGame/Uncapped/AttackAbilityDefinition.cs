namespace Uncapped;

[CreateAssetMenu(fileName = "AttackAbility", menuName = "Scriptable Objects/Abilities/Attack")]
public sealed class AttackAbilityDefinition : AbilityDefinition
{

	public AttackAbilityDefinition() { }

	public virtual AbilityConfig ToProto() { }

}

