namespace Uncapped;

[CreateAssetMenu(fileName = "WorkerAbility", menuName = "Scriptable Objects/Abilities/Worker")]
public sealed class WorkerAbilityDefinition : AbilityDefinition
{

	public WorkerAbilityDefinition() { }

	public virtual AbilityConfig ToProto() { }

}

