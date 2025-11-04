namespace Grpc.Core.Internal;

internal class AsyncCall : AsyncCallBase<TRequest, TResponse>, IUnaryResponseClientCallback, IReceivedStatusOnClientCallback, IReceivedResponseHeadersCallback
{
	private static readonly ILogger Logger; //Field offset: 0x0
	private readonly CallInvocationDetails<TRequest, TResponse> details; //Field offset: 0x0
	private readonly INativeCall injectedNativeCall; //Field offset: 0x0
	private bool registeredWithChannel; //Field offset: 0x0
	private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x0
	private TaskCompletionSource<TResponse> unaryResponseTcs; //Field offset: 0x0
	private TaskCompletionSource<Object> streamingResponseCallFinishedTcs; //Field offset: 0x0
	private TaskCompletionSource<Metadata> responseHeadersTcs; //Field offset: 0x0
	private Nullable<ClientSideStatus> finishedStatus; //Field offset: 0x0

	public CallInvocationDetails<TRequest, TResponse> Details
	{
		 get { } //Length: 76
	}

	protected virtual bool IsClient
	{
		 get { } //Length: 3
	}

	private IReceivedResponseHeadersCallback ReceivedResponseHeadersCallback
	{
		private get { } //Length: 4
	}

	private IReceivedStatusOnClientCallback ReceivedStatusOnClientCallback
	{
		private get { } //Length: 4
	}

	public Task<Metadata> ResponseHeadersAsync
	{
		 get { } //Length: 69
	}

	public Task StreamingResponseCallFinishedTask
	{
		 get { } //Length: 69
	}

	private IUnaryResponseClientCallback UnaryResponseClientCallback
	{
		private get { } //Length: 4
	}

	private static AsyncCall`2() { }

	public AsyncCall`2(CallInvocationDetails<TRequest, TResponse> callDetails, INativeCall injectedNativeCall) { }

	public AsyncCall`2(CallInvocationDetails<TRequest, TResponse> callDetails) { }

	[CompilerGenerated]
	private void <OnFailedToStartCallLocked>b__35_0(object state) { }

	protected virtual Task CheckSendAllowedOrEarlyResult() { }

	private Task CheckSendPreconditionsClientSide() { }

	public Task<TResponse> ClientStreamingCallAsync() { }

	private INativeCall CreateNativeCall(CompletionQueueSafeHandle cq) { }

	public CallInvocationDetails<TRequest, TResponse> get_Details() { }

	protected virtual bool get_IsClient() { }

	private IReceivedResponseHeadersCallback get_ReceivedResponseHeadersCallback() { }

	private IReceivedStatusOnClientCallback get_ReceivedStatusOnClientCallback() { }

	public Task<Metadata> get_ResponseHeadersAsync() { }

	public Task get_StreamingResponseCallFinishedTask() { }

	private IUnaryResponseClientCallback get_UnaryResponseClientCallback() { }

	protected virtual Exception GetRpcExceptionClientOnly() { }

	public Status GetStatus() { }

	public Metadata GetTrailers() { }

	private WriteFlags GetWriteFlagsForCall() { }

	private override void Grpc.Core.Internal.IReceivedResponseHeadersCallback.OnReceivedResponseHeaders(bool success, Metadata responseHeaders) { }

	private override void Grpc.Core.Internal.IReceivedStatusOnClientCallback.OnReceivedStatusOnClient(bool success, ClientSideStatus receivedStatus) { }

	private override void Grpc.Core.Internal.IUnaryResponseClientCallback.OnUnaryResponseClient(bool success, ClientSideStatus receivedStatus, IBufferReader receivedMessageReader, Metadata responseHeaders) { }

	private void HandleFinished(bool success, ClientSideStatus receivedStatus) { }

	private void HandleReceivedResponseHeaders(bool success, Metadata responseHeaders) { }

	private void HandleUnaryResponse(bool success, ClientSideStatus receivedStatus, IBufferReader receivedMessageReader, Metadata responseHeaders) { }

	private void Initialize(CompletionQueueSafeHandle cq) { }

	protected virtual void OnAfterReleaseResourcesLocked() { }

	protected virtual void OnAfterReleaseResourcesUnlocked() { }

	private void OnFailedToStartCallLocked() { }

	public Task<TResponse> ReadMessageAsync() { }

	private void RegisterCancellationCallback() { }

	public Task SendCloseFromClientAsync() { }

	public Task SendMessageAsync(TRequest msg, WriteFlags writeFlags) { }

	public void StartDuplexStreamingCall() { }

	public void StartServerStreamingCall(TRequest msg) { }

	public TResponse UnaryCall(TRequest msg) { }

	public Task<TResponse> UnaryCallAsync(TRequest msg) { }

}

