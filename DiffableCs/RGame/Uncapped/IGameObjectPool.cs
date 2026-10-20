namespace Uncapped;

public interface IGameObjectPool
{

	public void AbortPrewarm() { }

	public void BeginPrewarm(PrewarmInfo<GameObject, GameObject, ManagedLifecyclePool<GameObject>> prewarmInfo) { }

	public PoolObject<GameObject> Take(GameObject go) { }

}

