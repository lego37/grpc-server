namespace Grpc.Core.Internal;

internal sealed class ServerSafeHandle : SafeHandleZeroIsInvalid
{
	private static readonly NativeMethods Native; //Field offset: 0x0

	private static ServerSafeHandle() { }

	private ServerSafeHandle() { }

	public int AddInsecurePort(string addr) { }

	public int AddSecurePort(string addr, ServerCredentialsSafeHandle credentials) { }

	public void CancelAllCalls() { }

	public static ServerSafeHandle NewServer(ChannelArgsSafeHandle args) { }

	public void RegisterCompletionQueue(CompletionQueueSafeHandle cq) { }

	protected virtual bool ReleaseHandle() { }

	public void RequestCall(RequestCallCompletionDelegate callback, CompletionQueueSafeHandle completionQueue) { }

	public void ShutdownAndNotify(BatchCompletionDelegate callback, CompletionQueueSafeHandle completionQueue) { }

	public void Start() { }

}

