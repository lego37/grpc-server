namespace Grpc.Core.Internal;

internal class AtomicCounter
{
	private long counter; //Field offset: 0x10

	public long Count
	{
		 get { } //Length: 9
	}

	public AtomicCounter(long initialCount = 0) { }

	public long Decrement() { }

	public long get_Count() { }

	public long Increment() { }

	public void IncrementIfNonzero(ref bool success) { }

}

