namespace Grpc.Core;

public class Method : IMethod
{
	private readonly MethodType type; //Field offset: 0x0
	private readonly string serviceName; //Field offset: 0x0
	private readonly string name; //Field offset: 0x0
	private readonly Marshaller<TRequest> requestMarshaller; //Field offset: 0x0
	private readonly Marshaller<TResponse> responseMarshaller; //Field offset: 0x0
	private readonly string fullName; //Field offset: 0x0

	public override string FullName
	{
		 get { } //Length: 5
	}

	public override string Name
	{
		 get { } //Length: 5
	}

	public Marshaller<TRequest> RequestMarshaller
	{
		 get { } //Length: 5
	}

	public Marshaller<TResponse> ResponseMarshaller
	{
		 get { } //Length: 5
	}

	public override string ServiceName
	{
		 get { } //Length: 5
	}

	public override MethodType Type
	{
		 get { } //Length: 112
	}

	public Method`2(MethodType type, string serviceName, string name, Marshaller<TRequest> requestMarshaller, Marshaller<TResponse> responseMarshaller) { }

	public override string get_FullName() { }

	public override string get_Name() { }

	public Marshaller<TRequest> get_RequestMarshaller() { }

	public Marshaller<TResponse> get_ResponseMarshaller() { }

	public override string get_ServiceName() { }

	public override MethodType get_Type() { }

	internal static string GetFullName(string serviceName, string methodName) { }

}

