namespace Uncapped;

public class PoolManager
{
	protected Dictionary<T, TPool> _pools; //Field offset: 0x0
	protected Dictionary<UInt32, TPool> _poolsByKey; //Field offset: 0x0
	protected IPoolAllocator<TPool> _poolAllocator; //Field offset: 0x0

	public PoolManager`2() { }

	public void Init(IPoolAllocator<TPool> poolAllocator) { }

	internal TPool PoolByKey(uint key, T go) { }

	public void ReleaseAll() { }

	public void ReleaseByKey(uint key, T go) { }

	public PoolObject<T> Take(T go) { }

	public PoolObject<T> TakeByKey(uint key, T go) { }

	public T TakeByKeyRaw(uint key, T go) { }

}

