namespace Google.Protobuf;

internal static class ByteStringAsync
{
	[CompilerGenerated]
	private struct <FromStreamAsyncCore>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<ByteString> <>t__builder; //Field offset: 0x8
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private MemoryStream <memoryStream>5__2; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<FromStreamAsyncCore>d__0))]
	internal static Task<ByteString> FromStreamAsyncCore(Stream stream, CancellationToken cancellationToken) { }

}

