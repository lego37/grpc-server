namespace Grpc.Core.Internal;

[Extension]
internal static class CallCredentialsExtensions
{

	[Extension]
	public static CallCredentialsSafeHandle ToNativeCredentials(CallCredentials credentials) { }

}

