namespace Grpc.Core.Internal;

internal class CompletionRegistry
{
	private class IntPtrComparer : IEqualityComparer<IntPtr>
	{

		public IntPtrComparer() { }

		public override bool Equals(IntPtr x, IntPtr y) { }

		public override int GetHashCode(IntPtr obj) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private readonly GrpcEnvironment environment; //Field offset: 0x10
	private readonly Func<BatchContextSafeHandle> batchContextFactory; //Field offset: 0x18
	private readonly Func<RequestCallContextSafeHandle> requestCallContextFactory; //Field offset: 0x20
	private readonly Dictionary<IntPtr, IOpCompletionCallback> dict; //Field offset: 0x28
	private SpinLock spinLock; //Field offset: 0x30
	private IntPtr lastRegisteredKey; //Field offset: 0x38

	public IntPtr LastRegisteredKey
	{
		 get { } //Length: 5
	}

	private static CompletionRegistry() { }

	public CompletionRegistry(GrpcEnvironment environment, Func<BatchContextSafeHandle> batchContextFactory, Func<RequestCallContextSafeHandle> requestCallContextFactory) { }

	public IOpCompletionCallback Extract(IntPtr key) { }

	public IntPtr get_LastRegisteredKey() { }

	public void Register(IntPtr key, IOpCompletionCallback callback) { }

	public BatchContextSafeHandle RegisterBatchCompletion(BatchCompletionDelegate callback, object state) { }

	public RequestCallContextSafeHandle RegisterRequestCallCompletion(RequestCallCompletionDelegate callback) { }

}

