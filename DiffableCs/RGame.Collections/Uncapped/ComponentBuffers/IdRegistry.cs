namespace Uncapped.ComponentBuffers;

public class IdRegistry
{
	private uint _nextIndex; //Field offset: 0x10
	private Id[] _ids; //Field offset: 0x18

	public bool AtCapacity
	{
		 get { } //Length: 36
	}

	public int Capacity
	{
		 get { } //Length: 28
	}

	public IdRegistry(int capacity) { }

	public Id CreateId() { }

	public bool get_AtCapacity() { }

	public int get_Capacity() { }

	public bool IsValid(Id id) { }

	public void ReleaseId(Id id) { }

	public void Reset() { }

}

