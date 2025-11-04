namespace Uncapped;

public struct ApplyForce : ISpawnPrefabEventProperty, IEventProperty
{
	public float HitDirectionMul; //Field offset: 0x0
	public float MoveDirectionMul; //Field offset: 0x4

	private override void Uncapped.ISpawnPrefabEventProperty.Apply(PoolObject<GameObject> spawned, EventContext eventContext) { }

}

