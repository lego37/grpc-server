namespace Grpc.Core;

public class AuthInterceptorContext
{
	private readonly string serviceUrl; //Field offset: 0x10
	private readonly string methodName; //Field offset: 0x18

	public string MethodName
	{
		 get { } //Length: 5
	}

	public string ServiceUrl
	{
		 get { } //Length: 5
	}

	public AuthInterceptorContext(string serviceUrl, string methodName) { }

	public string get_MethodName() { }

	public string get_ServiceUrl() { }

}

