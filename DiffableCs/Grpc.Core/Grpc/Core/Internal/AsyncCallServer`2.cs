namespace Grpc.Core.Internal;

internal class AsyncCallServer : AsyncCallBase<TResponse, TRequest>, IReceivedCloseOnServerCallback, ISendStatusFromServerCompletionCallback
{
	internal struct ResponseWithFlags
	{
		[CompilerGenerated]
		private readonly TResponse <Response>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly WriteFlags <WriteFlags>k__BackingField; //Field offset: 0x0

		public TResponse Response
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public WriteFlags WriteFlags
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public ResponseWithFlags(TResponse response, WriteFlags writeFlags) { }

		[CompilerGenerated]
		public TResponse get_Response() { }

		[CompilerGenerated]
		public WriteFlags get_WriteFlags() { }

	}

	private readonly TaskCompletionSource<Object> finishedServersideTcs; //Field offset: 0x0
	private readonly CancellationTokenSource cancellationTokenSource; //Field offset: 0x0
	private readonly Server server; //Field offset: 0x0

	public CancellationToken CancellationToken
	{
		 get { } //Length: 29
	}

	protected virtual bool IsClient
	{
		 get { } //Length: 3
	}

	public string Peer
	{
		 get { } //Length: 78
	}

	private IReceivedCloseOnServerCallback ReceiveCloseOnServerCallback
	{
		private get { } //Length: 4
	}

	private ISendStatusFromServerCompletionCallback SendStatusFromServerCompletionCallback
	{
		private get { } //Length: 4
	}

	public AsyncCallServer`2(Action<TResponse, SerializationContext> serializer, Func<DeserializationContext, TRequest> deserializer, Server server) { }

	protected virtual Task CheckSendAllowedOrEarlyResult() { }

	public CancellationToken get_CancellationToken() { }

	protected virtual bool get_IsClient() { }

	public string get_Peer() { }

	private IReceivedCloseOnServerCallback get_ReceiveCloseOnServerCallback() { }

	private ISendStatusFromServerCompletionCallback get_SendStatusFromServerCompletionCallback() { }

	protected virtual Exception GetRpcExceptionClientOnly() { }

	private override void Grpc.Core.Internal.IReceivedCloseOnServerCallback.OnReceivedCloseOnServer(bool success, bool cancelled) { }

	private override void Grpc.Core.Internal.ISendStatusFromServerCompletionCallback.OnSendStatusFromServerCompletion(bool success) { }

	private void HandleFinishedServerside(bool success, bool cancelled) { }

	public void Initialize(CallSafeHandle call, CompletionQueueSafeHandle completionQueue) { }

	public void InitializeForTesting(INativeCall call) { }

	protected virtual void OnAfterReleaseResourcesLocked() { }

	public Task<TRequest> ReadMessageAsync() { }

	public Task SendInitialMetadataAsync(Metadata headers) { }

	public Task SendMessageAsync(TResponse msg, WriteFlags writeFlags) { }

	public Task SendStatusFromServerAsync(Status status, Metadata trailers, Nullable<ResponseWithFlags<TRequest, TResponse>> optionalWrite) { }

	public Task ServerSideCallAsync() { }

}

