namespace UnityEngine.Pool;

public interface IObjectPool
{

	public void Clear() { }

	public T Get() { }

	public void Release(T element) { }

}

