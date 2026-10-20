namespace Grpc.Core;

public abstract class ClientBase
{
	private class ClientBaseConfiguration
	{
		public struct ClientBaseConfigurationInfo
		{
			internal readonly string Host; //Field offset: 0x0
			internal readonly CallOptions CallOptions; //Field offset: 0x8

			internal ClientBaseConfigurationInfo(string host, CallOptions callOptions) { }

		}

		private class ClientBaseConfigurationInterceptor : Interceptor
		{
			private readonly Func<IMethod, String, CallOptions, ClientBaseConfigurationInfo> interceptor; //Field offset: 0x10

			public ClientBaseConfigurationInterceptor(Func<IMethod, String, CallOptions, ClientBaseConfigurationInfo> interceptor) { }

			public virtual AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(ClientInterceptorContext<TRequest, TResponse> context, AsyncClientStreamingCallContinuation<TRequest, TResponse> continuation) { }

			public virtual AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(ClientInterceptorContext<TRequest, TResponse> context, AsyncDuplexStreamingCallContinuation<TRequest, TResponse> continuation) { }

			public virtual AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation) { }

			public virtual AsyncUnaryCall<TResponse> AsyncUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, AsyncUnaryCallContinuation<TRequest, TResponse> continuation) { }

			public virtual TResponse BlockingUnaryCall(TRequest request, ClientInterceptorContext<TRequest, TResponse> context, BlockingUnaryCallContinuation<TRequest, TResponse> continuation) { }

			private ClientInterceptorContext<TRequest, TResponse> GetNewContext(ClientInterceptorContext<TRequest, TResponse> context) { }

		}

		private readonly CallInvoker undecoratedCallInvoker; //Field offset: 0x10
		private readonly string host; //Field offset: 0x18

		internal ClientBaseConfiguration(CallInvoker undecoratedCallInvoker, string host) { }

		[CompilerGenerated]
		private ClientBaseConfigurationInfo <CreateDecoratedCallInvoker>b__5_0(IMethod method, string host, CallOptions options) { }

		internal CallInvoker CreateDecoratedCallInvoker() { }

		internal ClientBaseConfiguration WithHost(string host) { }

	}

	private readonly ClientBaseConfiguration configuration; //Field offset: 0x10
	private readonly CallInvoker callInvoker; //Field offset: 0x18

	protected CallInvoker CallInvoker
	{
		 get { } //Length: 5
	}

	internal ClientBaseConfiguration Configuration
	{
		internal get { } //Length: 5
	}

	protected ClientBase() { }

	protected ClientBase(ClientBaseConfiguration configuration) { }

	public ClientBase(ChannelBase channel) { }

	public ClientBase(CallInvoker callInvoker) { }

	protected CallInvoker get_CallInvoker() { }

	internal ClientBaseConfiguration get_Configuration() { }

}

