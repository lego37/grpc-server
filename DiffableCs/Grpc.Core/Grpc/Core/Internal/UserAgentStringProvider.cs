namespace Grpc.Core.Internal;

internal class UserAgentStringProvider
{
	private static readonly UserAgentStringProvider defaultInstance; //Field offset: 0x0
	private readonly string userAgentString; //Field offset: 0x10

	public static UserAgentStringProvider DefaultInstance
	{
		 get { } //Length: 83
	}

	public string GrpcCsharpUserAgentString
	{
		 get { } //Length: 5
	}

	private static UserAgentStringProvider() { }

	public UserAgentStringProvider(string grpcCsharpVersion, string frameworkDescription, string clrVersion, string tfm, CpuArchitecture arch) { }

	public static UserAgentStringProvider get_DefaultInstance() { }

	public string get_GrpcCsharpUserAgentString() { }

	private static string SanitizeFrameworkDescription(string frameworkDescription) { }

	private static string TryGetArchitectureString(CpuArchitecture arch) { }

}

