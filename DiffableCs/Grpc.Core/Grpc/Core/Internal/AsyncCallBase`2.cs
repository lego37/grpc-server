namespace Grpc.Core.Internal;

internal abstract class AsyncCallBase : IReceivedMessageCallback, ISendCompletionCallback
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TWrite, TRead> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__45_0(object state) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private static readonly Action<Object> CancelCallFromToken; //Field offset: 0x0
	protected static readonly Status DeserializeResponseFailureStatus; //Field offset: 0x0
	private readonly Action<TWrite, SerializationContext> serializer; //Field offset: 0x0
	protected bool initialMetadataSent; //Field offset: 0x0
	protected bool finished; //Field offset: 0x0
	protected bool halfcloseRequested; //Field offset: 0x0
	protected bool readingDone; //Field offset: 0x0
	protected bool isStreamingWriteCompletionDelayed; //Field offset: 0x0
	protected TaskCompletionSource<Object> sendStatusFromServerTcs; //Field offset: 0x0
	protected TaskCompletionSource<Object> streamingWriteTcs; //Field offset: 0x0
	protected bool cancelRequested; //Field offset: 0x0
	protected bool started; //Field offset: 0x0
	protected bool disposed; //Field offset: 0x0
	protected INativeCall call; //Field offset: 0x0
	protected readonly object myLock; //Field offset: 0x0
	private readonly Func<DeserializationContext, TRead> deserializer; //Field offset: 0x0
	protected long streamingWritesCounter; //Field offset: 0x0
	protected TaskCompletionSource<TRead> streamingReadTcs; //Field offset: 0x0

	protected abstract bool IsClient
	{
		 get { } //Length: 0
	}

	private IReceivedMessageCallback ReceivedMessageCallback
	{
		private get { } //Length: 4
	}

	protected ISendCompletionCallback SendCompletionCallback
	{
		 get { } //Length: 4
	}

	private static AsyncCallBase`2() { }

	public AsyncCallBase`2(Action<TWrite, SerializationContext> serializer, Func<DeserializationContext, TRead> deserializer) { }

	public void Cancel() { }

	protected void CancelWithStatus(Status status) { }

	protected abstract Task CheckSendAllowedOrEarlyResult() { }

	protected abstract bool get_IsClient() { }

	private IReceivedMessageCallback get_ReceivedMessageCallback() { }

	protected ISendCompletionCallback get_SendCompletionCallback() { }

	protected abstract Exception GetRpcExceptionClientOnly() { }

	private override void Grpc.Core.Internal.IReceivedMessageCallback.OnReceivedMessage(bool success, IBufferReader receivedMessageReader) { }

	private override void Grpc.Core.Internal.ISendCompletionCallback.OnSendCompletion(bool success) { }

	protected void HandleReadFinished(bool success, IBufferReader receivedMessageReader) { }

	protected void HandleSendFinished(bool success) { }

	protected void HandleSendStatusFromServerFinished(bool success) { }

	protected void InitializeInternal(INativeCall call) { }

	protected override void OnAfterReleaseResourcesLocked() { }

	protected override void OnAfterReleaseResourcesUnlocked() { }

	protected Task<TRead> ReadMessageInternalAsync() { }

	internal CancellationTokenRegistration RegisterCancellationCallbackForToken(CancellationToken cancellationToken) { }

	protected void ReleaseResources() { }

	protected bool ReleaseResourcesIfPossible() { }

	protected Task SendMessageInternalAsync(TWrite msg, WriteFlags writeFlags) { }

	protected Exception TryDeserialize(IBufferReader reader, out TRead msg) { }

	protected SliceBufferSafeHandle UnsafeSerialize(TWrite msg, DefaultSerializationContext context) { }

}

