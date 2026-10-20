namespace Uncapped;

[CreateAssetMenu(fileName = "SpawnWorkerAbility", menuName = "Scriptable Objects/Abilities/Spawn Worker")]
public sealed class SpawnWorkerAbilityDefinition : AbilityDefinition
{
	public const string SpawnLocationTag = "SpawnWorkerLocation"; //Field offset: 0x0

	public SpawnWorkerAbilityDefinition() { }

	public virtual AbilityConfig ToProto() { }

}

