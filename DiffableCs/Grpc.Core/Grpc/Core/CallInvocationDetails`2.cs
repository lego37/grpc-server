namespace Grpc.Core;

public struct CallInvocationDetails
{
	private readonly Channel channel; //Field offset: 0x0
	private readonly string method; //Field offset: 0x0
	private readonly string host; //Field offset: 0x0
	private readonly Marshaller<TRequest> requestMarshaller; //Field offset: 0x0
	private readonly Marshaller<TResponse> responseMarshaller; //Field offset: 0x0
	private CallOptions options; //Field offset: 0x0

	public Channel Channel
	{
		 get { } //Length: 4
	}

	public string Host
	{
		 get { } //Length: 5
	}

	public string Method
	{
		 get { } //Length: 5
	}

	public CallOptions Options
	{
		 get { } //Length: 35
	}

	public Marshaller<TRequest> RequestMarshaller
	{
		 get { } //Length: 5
	}

	public Marshaller<TResponse> ResponseMarshaller
	{
		 get { } //Length: 5
	}

	public CallInvocationDetails`2(Channel channel, Method<TRequest, TResponse> method, CallOptions options) { }

	public CallInvocationDetails`2(Channel channel, Method<TRequest, TResponse> method, string host, CallOptions options) { }

	public CallInvocationDetails`2(Channel channel, string method, string host, Marshaller<TRequest> requestMarshaller, Marshaller<TResponse> responseMarshaller, CallOptions options) { }

	public Channel get_Channel() { }

	public string get_Host() { }

	public string get_Method() { }

	public CallOptions get_Options() { }

	public Marshaller<TRequest> get_RequestMarshaller() { }

	public Marshaller<TResponse> get_ResponseMarshaller() { }

	public CallInvocationDetails<TRequest, TResponse> WithOptions(CallOptions options) { }

}

