namespace Grpc.Core.Internal;

internal class BatchContextSafeHandle : SafeHandleZeroIsInvalid, IOpCompletionCallback, IPooledObject<BatchContextSafeHandle>, IDisposable, IBufferReader
{
	private struct CompletionCallbackData
	{
		[CompilerGenerated]
		private readonly BatchCompletionDelegate <Callback>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly object <State>k__BackingField; //Field offset: 0x8

		public BatchCompletionDelegate Callback
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public object State
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public CompletionCallbackData(BatchCompletionDelegate callback, object state) { }

		[CompilerGenerated]
		public BatchCompletionDelegate get_Callback() { }

		[CompilerGenerated]
		public object get_State() { }

	}

	private static readonly NativeMethods Native; //Field offset: 0x0
	private static readonly ILogger Logger; //Field offset: 0x8
	private Action<BatchContextSafeHandle> returnToPoolAction; //Field offset: 0x20
	private CompletionCallbackData completionCallbackData; //Field offset: 0x28

	private override Nullable<Int32> Grpc.Core.Internal.IBufferReader.TotalLength
	{
		private get { } //Length: 179
	}

	public IntPtr Handle
	{
		 get { } //Length: 5
	}

	private static BatchContextSafeHandle() { }

	private BatchContextSafeHandle() { }

	public static BatchContextSafeHandle Create() { }

	public IntPtr get_Handle() { }

	public bool GetReceivedCloseOnServerCancelled() { }

	public Metadata GetReceivedInitialMetadata() { }

	public IBufferReader GetReceivedMessageReader() { }

	public ClientSideStatus GetReceivedStatusOnClient() { }

	private override Nullable<Int32> Grpc.Core.Internal.IBufferReader.get_TotalLength() { }

	private override bool Grpc.Core.Internal.IBufferReader.TryGetNextSlice(out Slice slice) { }

	private override void Grpc.Core.Internal.IOpCompletionCallback.OnComplete(bool success) { }

	public void Recycle() { }

	protected virtual bool ReleaseHandle() { }

	public void SetCompletionCallback(BatchCompletionDelegate callback, object state) { }

	public override void SetReturnToPoolAction(Action<BatchContextSafeHandle> returnAction) { }

}

