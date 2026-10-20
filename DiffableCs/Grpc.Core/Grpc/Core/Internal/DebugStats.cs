namespace Grpc.Core.Internal;

internal class DebugStats
{
	public readonly AtomicCounter PendingBatchCompletions; //Field offset: 0x10

	public DebugStats() { }

	public void CheckOK() { }

	private void DebugWarning(string message) { }

}

