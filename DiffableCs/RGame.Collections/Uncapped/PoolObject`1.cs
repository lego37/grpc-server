namespace Uncapped;

public struct PoolObject : IEquatable<PoolObject`1<T>>
{
	private T _instance; //Field offset: 0x0
	private Pool<T> _pool; //Field offset: 0x0

	public T Obj
	{
		 get { } //Length: 4
	}

	public Pool<T> Pool
	{
		 get { } //Length: 5
	}

	public virtual bool Equals(object other) { }

	public override bool Equals(PoolObject<T> other) { }

	public T get_Obj() { }

	public Pool<T> get_Pool() { }

	public virtual int GetHashCode() { }

	public void Init(T inst, Pool<T> pool) { }

	public void Release() { }

}

