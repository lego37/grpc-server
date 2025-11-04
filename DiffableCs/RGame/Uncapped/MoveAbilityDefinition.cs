namespace Uncapped;

[CreateAssetMenu(fileName = "MoveAbility", menuName = "Scriptable Objects/Abilities/Move")]
public sealed class MoveAbilityDefinition : AbilityDefinition
{

	public MoveAbilityDefinition() { }

	public virtual AbilityConfig ToProto() { }

}

