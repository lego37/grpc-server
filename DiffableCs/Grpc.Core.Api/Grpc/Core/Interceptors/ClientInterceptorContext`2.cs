namespace Grpc.Core.Interceptors;

public struct ClientInterceptorContext
{
	[CompilerGenerated]
	private readonly Method<TRequest, TResponse> <Method>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Host>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly CallOptions <Options>k__BackingField; //Field offset: 0x0

	public string Host
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Method<TRequest, TResponse> Method
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CallOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 35
	}

	public ClientInterceptorContext`2(Method<TRequest, TResponse> method, string host, CallOptions options) { }

	[CompilerGenerated]
	public string get_Host() { }

	[CompilerGenerated]
	public Method<TRequest, TResponse> get_Method() { }

	[CompilerGenerated]
	public CallOptions get_Options() { }

}

