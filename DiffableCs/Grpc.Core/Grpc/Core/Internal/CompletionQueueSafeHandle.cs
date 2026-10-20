namespace Grpc.Core.Internal;

internal class CompletionQueueSafeHandle : SafeHandleZeroIsInvalid
{
	internal struct UsageScope : IDisposable
	{
		private readonly CompletionQueueSafeHandle cq; //Field offset: 0x0

		public UsageScope(CompletionQueueSafeHandle cq) { }

		public override void Dispose() { }

	}

	private static readonly NativeMethods Native; //Field offset: 0x0
	private AtomicCounter shutdownRefcount; //Field offset: 0x20
	private CompletionRegistry completionRegistry; //Field offset: 0x28

	public CompletionRegistry CompletionRegistry
	{
		 get { } //Length: 5
	}

	private static CompletionQueueSafeHandle() { }

	private CompletionQueueSafeHandle() { }

	private void BeginOp() { }

	public static CompletionQueueSafeHandle CreateAsync(CompletionRegistry completionRegistry) { }

	public static CompletionQueueSafeHandle CreateSync() { }

	private void DecrementShutdownRefcount() { }

	private void EndOp() { }

	public CompletionRegistry get_CompletionRegistry() { }

	public UsageScope NewScope() { }

	public CompletionQueueEvent Next() { }

	public CompletionQueueEvent Pluck(IntPtr tag) { }

	protected virtual bool ReleaseHandle() { }

	public void Shutdown() { }

}

