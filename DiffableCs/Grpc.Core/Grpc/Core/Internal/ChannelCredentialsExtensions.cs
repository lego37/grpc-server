namespace Grpc.Core.Internal;

[Extension]
internal static class ChannelCredentialsExtensions
{

	[Extension]
	public static ChannelCredentialsSafeHandle ToNativeCredentials(ChannelCredentials credentials) { }

}

