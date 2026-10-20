namespace Grpc.Core.Internal;

internal class NativeMetadataCredentialsPlugin
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public NativeMetadataCredentialsPlugin <>4__this; //Field offset: 0x10
		public IntPtr callbackPtr; //Field offset: 0x18
		public IntPtr userDataPtr; //Field offset: 0x20

		public <>c__DisplayClass11_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		private struct <<NativeMetadataInterceptorHandler>b__0>d : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncVoidMethodBuilder <>t__builder; //Field offset: 0x8
			public <>c__DisplayClass11_1 <>4__this; //Field offset: 0x28
			private TaskAwaiter <>u__1; //Field offset: 0x30

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		public AuthInterceptorContext context; //Field offset: 0x10
		public <>c__DisplayClass11_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass11_1() { }

		[AsyncStateMachine(typeof(<<NativeMetadataInterceptorHandler>b__0>d))]
		internal void <NativeMetadataInterceptorHandler>b__0(object stateInfo) { }

	}

	[CompilerGenerated]
	private struct <GetMetadataAsync>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public NativeMetadataCredentialsPlugin <>4__this; //Field offset: 0x20
		public AuthInterceptorContext context; //Field offset: 0x28
		public IntPtr callbackPtr; //Field offset: 0x30
		public IntPtr userDataPtr; //Field offset: 0x38
		private Metadata <metadata>5__2; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const string GetMetadataExceptionStatusMsg = "Exception occurred in metadata credentials plugin."; //Field offset: 0x0
	private const string GetMetadataExceptionLogMsg = "Exception occurred in metadata credentials plugin. This is likely not a problem with gRPC itself. Please verify that the code supplying the metadata (usually an authentication token) works correctly."; //Field offset: 0x0
	private static readonly ILogger Logger; //Field offset: 0x0
	private static readonly NativeMethods Native; //Field offset: 0x8
	private AsyncAuthInterceptor interceptor; //Field offset: 0x10
	private CallCredentialsSafeHandle credentials; //Field offset: 0x18
	private NativeCallbackRegistration callbackRegistration; //Field offset: 0x20

	public CallCredentialsSafeHandle Credentials
	{
		 get { } //Length: 5
	}

	private static NativeMetadataCredentialsPlugin() { }

	public NativeMetadataCredentialsPlugin(AsyncAuthInterceptor interceptor) { }

	public CallCredentialsSafeHandle get_Credentials() { }

	[AsyncStateMachine(typeof(<GetMetadataAsync>d__12))]
	private Task GetMetadataAsync(AuthInterceptorContext context, IntPtr callbackPtr, IntPtr userDataPtr) { }

	private int HandleUniversalCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2, IntPtr arg3, IntPtr arg4, IntPtr arg5) { }

	private void NativeMetadataInterceptorHandler(IntPtr serviceUrlPtr, IntPtr methodNamePtr, IntPtr callbackPtr, IntPtr userDataPtr, bool isDestroy) { }

}

