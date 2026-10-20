namespace Grpc.Core.Internal;

internal class RequestCallContextSafeHandle : SafeHandleZeroIsInvalid, IOpCompletionCallback, IPooledObject<RequestCallContextSafeHandle>, IDisposable
{
	private static readonly NativeMethods Native; //Field offset: 0x0
	private static readonly ILogger Logger; //Field offset: 0x8
	private Action<RequestCallContextSafeHandle> returnToPoolAction; //Field offset: 0x20
	[CompilerGenerated]
	private RequestCallCompletionDelegate <CompletionCallback>k__BackingField; //Field offset: 0x28

	public RequestCallCompletionDelegate CompletionCallback
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 82
	}

	public IntPtr Handle
	{
		 get { } //Length: 5
	}

	private static RequestCallContextSafeHandle() { }

	private RequestCallContextSafeHandle() { }

	public static RequestCallContextSafeHandle Create() { }

	[CompilerGenerated]
	public RequestCallCompletionDelegate get_CompletionCallback() { }

	public IntPtr get_Handle() { }

	public ServerRpcNew GetServerRpcNew(Server server) { }

	private override void Grpc.Core.Internal.IOpCompletionCallback.OnComplete(bool success) { }

	public void Recycle() { }

	protected virtual bool ReleaseHandle() { }

	[CompilerGenerated]
	public void set_CompletionCallback(RequestCallCompletionDelegate value) { }

	public override void SetReturnToPoolAction(Action<RequestCallContextSafeHandle> returnAction) { }

}

