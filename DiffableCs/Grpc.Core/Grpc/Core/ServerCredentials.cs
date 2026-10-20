namespace Grpc.Core;

public abstract class ServerCredentials
{
	private sealed class InsecureServerCredentialsImpl : ServerCredentials
	{

		public InsecureServerCredentialsImpl() { }

		internal virtual ServerCredentialsSafeHandle ToNativeCredentials() { }

	}

	private static readonly ServerCredentials InsecureInstance; //Field offset: 0x0

	public static ServerCredentials Insecure
	{
		 get { } //Length: 83
	}

	private static ServerCredentials() { }

	protected ServerCredentials() { }

	public static ServerCredentials get_Insecure() { }

	internal abstract ServerCredentialsSafeHandle ToNativeCredentials() { }

}

