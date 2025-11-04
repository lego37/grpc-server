namespace Uncapped;

public class GameObjectPoolManager : ManagedLifecyclePoolManager<GameObject, GameObject, ManagedLifecyclePool`1<GameObject>>, IGameObjectPool
{

	public GameObjectPoolManager() { }

	protected virtual ManagedLifecyclePool<GameObject> PoolByKey(GameObject prefab) { }

	private override PoolObject<GameObject> Uncapped.IGameObjectPool.Take(GameObject go) { }

}

