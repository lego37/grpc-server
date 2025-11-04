namespace Uncapped;

[CreateAssetMenu(fileName = "SelfDestructAbility", menuName = "Scriptable Objects/Abilities/Self Destruct")]
public sealed class SelfDestructAbilityDefinition : AbilityDefinition
{

	public SelfDestructAbilityDefinition() { }

	public virtual AbilityConfig ToProto() { }

}

