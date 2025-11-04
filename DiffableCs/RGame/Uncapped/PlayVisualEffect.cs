namespace Uncapped;

public struct PlayVisualEffect : ISpawnPrefabEventProperty, IEventProperty
{

	private override void Uncapped.ISpawnPrefabEventProperty.Apply(PoolObject<GameObject> spawned, EventContext eventContext) { }

	private override void Uncapped.ISpawnPrefabEventProperty.OnRelease(GameObject releasedObj) { }

	private override bool Uncapped.ISpawnPrefabEventProperty.ShouldRegisterOnReleaseCallback(GameObject releasedObj) { }

}

