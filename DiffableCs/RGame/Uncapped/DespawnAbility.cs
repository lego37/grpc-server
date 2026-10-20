namespace Uncapped;

[CreateAssetMenu(fileName = "DespawnAbility", menuName = "Scriptable Objects/Abilities/Passive/Despawn")]
public sealed class DespawnAbility : AbilityDefinition
{
	public float TimeToDespawn; //Field offset: 0x48

	public DespawnAbility() { }

	public virtual AbilityConfig ToProto() { }

}

