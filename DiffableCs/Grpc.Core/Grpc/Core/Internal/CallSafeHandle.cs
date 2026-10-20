namespace Grpc.Core.Internal;

internal class CallSafeHandle : SafeHandleZeroIsInvalid, INativeCall, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__33_0(bool success, BatchContextSafeHandle context, object state) { }

		internal void <.cctor>b__33_1(bool success, BatchContextSafeHandle context, object state) { }

		internal void <.cctor>b__33_2(bool success, BatchContextSafeHandle context, object state) { }

		internal void <.cctor>b__33_3(bool success, BatchContextSafeHandle context, object state) { }

		internal void <.cctor>b__33_4(bool success, BatchContextSafeHandle context, object state) { }

		internal void <.cctor>b__33_5(bool success, BatchContextSafeHandle context, object state) { }

		internal void <.cctor>b__33_6(bool success, BatchContextSafeHandle context, object state) { }

	}

	public static readonly CallSafeHandle NullInstance; //Field offset: 0x0
	private const uint GRPC_WRITE_BUFFER_HINT = 1; //Field offset: 0x0
	private static readonly NativeMethods Native; //Field offset: 0x8
	private static readonly BatchCompletionDelegate CompletionHandler_IUnaryResponseClientCallback; //Field offset: 0x10
	private static readonly BatchCompletionDelegate CompletionHandler_IReceivedStatusOnClientCallback; //Field offset: 0x18
	private static readonly BatchCompletionDelegate CompletionHandler_IReceivedMessageCallback; //Field offset: 0x20
	private static readonly BatchCompletionDelegate CompletionHandler_IReceivedResponseHeadersCallback; //Field offset: 0x28
	private static readonly BatchCompletionDelegate CompletionHandler_ISendCompletionCallback; //Field offset: 0x30
	private static readonly BatchCompletionDelegate CompletionHandler_ISendStatusFromServerCompletionCallback; //Field offset: 0x38
	private static readonly BatchCompletionDelegate CompletionHandler_IReceivedCloseOnServerCallback; //Field offset: 0x40
	private CompletionQueueSafeHandle completionQueue; //Field offset: 0x20

	private static CallSafeHandle() { }

	private CallSafeHandle() { }

	public override void Cancel() { }

	public override void CancelWithStatus(Status status) { }

	public static CallSafeHandle CreateFake(IntPtr ptr, CompletionQueueSafeHandle cq) { }

	public AuthContextSafeHandle GetAuthContext() { }

	private static uint GetFlags(bool buffered) { }

	public override string GetPeer() { }

	public void Initialize(CompletionQueueSafeHandle completionQueue) { }

	protected virtual bool ReleaseHandle() { }

	public void SetCredentials(CallCredentialsSafeHandle credentials) { }

	public override void StartClientStreaming(IUnaryResponseClientCallback callback, MetadataArraySafeHandle metadataArray, CallFlags callFlags) { }

	public override void StartDuplexStreaming(IReceivedStatusOnClientCallback callback, MetadataArraySafeHandle metadataArray, CallFlags callFlags) { }

	public override void StartReceiveInitialMetadata(IReceivedResponseHeadersCallback callback) { }

	public override void StartReceiveMessage(IReceivedMessageCallback callback) { }

	public override void StartSendCloseFromClient(ISendCompletionCallback callback) { }

	public override void StartSendInitialMetadata(ISendCompletionCallback callback, MetadataArraySafeHandle metadataArray) { }

	public override void StartSendMessage(ISendCompletionCallback callback, SliceBufferSafeHandle payload, WriteFlags writeFlags, bool sendEmptyInitialMetadata) { }

	public override void StartSendStatusFromServer(ISendStatusFromServerCompletionCallback callback, Status status, MetadataArraySafeHandle metadataArray, bool sendEmptyInitialMetadata, SliceBufferSafeHandle optionalPayload, WriteFlags writeFlags) { }

	public override void StartServerSide(IReceivedCloseOnServerCallback callback) { }

	public override void StartServerStreaming(IReceivedStatusOnClientCallback callback, SliceBufferSafeHandle payload, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags callFlags) { }

	public override void StartUnary(BatchContextSafeHandle ctx, SliceBufferSafeHandle payload, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags callFlags) { }

	public override void StartUnary(IUnaryResponseClientCallback callback, SliceBufferSafeHandle payload, WriteFlags writeFlags, MetadataArraySafeHandle metadataArray, CallFlags callFlags) { }

}

