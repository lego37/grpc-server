namespace Grpc.Core;

public static class Calls
{
	private static class Callbacks
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<TRequest, TResponse> <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal Task<Metadata> <.cctor>b__4_0(object state) { }

			internal Status <.cctor>b__4_1(object state) { }

			internal Metadata <.cctor>b__4_2(object state) { }

			internal void <.cctor>b__4_3(object state) { }

		}

		internal static readonly Func<Object, Task`1<Metadata>> GetHeaders; //Field offset: 0x0
		internal static readonly Func<Object, Status> GetStatus; //Field offset: 0x0
		internal static readonly Func<Object, Metadata> GetTrailers; //Field offset: 0x0
		internal static readonly Action<Object> Cancel; //Field offset: 0x0

		private static Callbacks`2() { }

	}


	public static AsyncClientStreamingCall<TRequest, TResponse> AsyncClientStreamingCall(CallInvocationDetails<TRequest, TResponse> call) { }

	public static AsyncDuplexStreamingCall<TRequest, TResponse> AsyncDuplexStreamingCall(CallInvocationDetails<TRequest, TResponse> call) { }

	public static AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall(CallInvocationDetails<TRequest, TResponse> call, TRequest req) { }

	public static AsyncUnaryCall<TResponse> AsyncUnaryCall(CallInvocationDetails<TRequest, TResponse> call, TRequest req) { }

	public static TResponse BlockingUnaryCall(CallInvocationDetails<TRequest, TResponse> call, TRequest req) { }

}

