namespace Uncapped;

public struct CadenceHandle : IEquatable<CadenceHandle>
{
	private CadenceManager _manager; //Field offset: 0x0
	private int _key; //Field offset: 0x8

	public CadenceHandle(int key, CadenceManager man) { }

	public virtual bool Equals(object other) { }

	public virtual int GetHashCode() { }

	public bool IsReady() { }

	public void ReleaseHandle() { }

	public bool RequestExecution() { }

	private override bool System.IEquatable<Uncapped.CadenceHandle>.Equals(CadenceHandle other) { }

}

