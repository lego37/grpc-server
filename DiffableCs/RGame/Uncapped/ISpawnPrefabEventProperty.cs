namespace Uncapped;

public interface ISpawnPrefabEventProperty : IEventProperty
{

	public void Apply(PoolObject<GameObject> spawned, EventContext eventContext) { }

	public void OnRelease(GameObject released) { }

	public bool ShouldRegisterOnReleaseCallback(GameObject released) { }

}

