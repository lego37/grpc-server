namespace Uncapped.Collections;

public abstract class Pool
{
	protected T _typeTemplate; //Field offset: 0x0
	private int _maxObjectCount; //Field offset: 0x0
	private Stack<T> _availableObjects; //Field offset: 0x0
	internal bool _collectionCheck; //Field offset: 0x0
	private HashSet<T> _createdObjectTracker; //Field offset: 0x0
	protected HashSet<PoolObject`1<T>> _outstandingObjects; //Field offset: 0x0
	[CompilerGenerated]
	private int <CountAll>k__BackingField; //Field offset: 0x0

	public int CountActive
	{
		 get { } //Length: 29
	}

	public private int CountAll
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public int CountInactive
	{
		 get { } //Length: 26
	}

	public int MaxObjectCount
	{
		 get { } //Length: 4
	}

	protected Pool`1() { }

	protected abstract T CreatePooledItem() { }

	public PoolObject<T> Get() { }

	public int get_CountActive() { }

	[CompilerGenerated]
	public int get_CountAll() { }

	public int get_CountInactive() { }

	public int get_MaxObjectCount() { }

	public T GetRaw() { }

	public override void Init(int maxObjects = 2147483647, T poolType = null, int defaultCapacity = 2000, bool collectionCheck = false) { }

	protected abstract void OnDestroyPoolObject(T obj) { }

	protected abstract void OnReleasedToPool(T obj) { }

	protected abstract void OnTakeFromPool(T obj) { }

	public void Release(PoolObject<T> poolObj) { }

	public void Release(T element) { }

	public override void ReleaseAll() { }

	public void Reserve(int count, Action<T> actionOnReserve) { }

	[CompilerGenerated]
	private void set_CountAll(int value) { }

}

