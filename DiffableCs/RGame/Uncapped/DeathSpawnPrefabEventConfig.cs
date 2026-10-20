namespace Uncapped;

[DisplayName("Death Spawn Prefab")]
public class DeathSpawnPrefabEventConfig : UnitEventData
{
	public GameObject Prefab; //Field offset: 0x18
	[SerializeReference]
	public IDuration Lifetime; //Field offset: 0x20
	public float YawTorque; //Field offset: 0x28
	public float RollTorque; //Field offset: 0x2C
	public float PitchTorque; //Field offset: 0x30

	public DeathSpawnPrefabEventConfig() { }

	public virtual void Trigger(EventContext eventContext) { }

}

