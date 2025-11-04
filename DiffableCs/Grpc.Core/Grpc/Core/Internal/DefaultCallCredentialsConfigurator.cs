namespace Grpc.Core.Internal;

internal class DefaultCallCredentialsConfigurator : CallCredentialsConfiguratorBase
{
	private CallCredentialsSafeHandle nativeCredentials; //Field offset: 0x10

	public CallCredentialsSafeHandle NativeCredentials
	{
		 get { } //Length: 5
	}

	public DefaultCallCredentialsConfigurator() { }

	private CallCredentialsSafeHandle CompositeToNativeRecursive(IReadOnlyList<CallCredentials> credentials, int startIndex) { }

	public CallCredentialsSafeHandle get_NativeCredentials() { }

	public virtual void SetAsyncAuthInterceptorCredentials(object state, AsyncAuthInterceptor interceptor) { }

	public virtual void SetCompositeCredentials(object state, IReadOnlyList<CallCredentials> credentials) { }

}

