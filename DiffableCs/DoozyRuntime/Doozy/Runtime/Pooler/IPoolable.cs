namespace Doozy.Runtime.Pooler;

public interface IPoolable : IDisposable
{

	public bool inPool
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_inPool() { }

	public void Recycle(bool debug = false) { }

	public void Reset() { }

	public void set_inPool(bool value) { }

}

