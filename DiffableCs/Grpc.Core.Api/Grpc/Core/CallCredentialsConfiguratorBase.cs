namespace Grpc.Core;

public abstract class CallCredentialsConfiguratorBase
{

	protected CallCredentialsConfiguratorBase() { }

	public abstract void SetAsyncAuthInterceptorCredentials(object state, AsyncAuthInterceptor interceptor) { }

	public abstract void SetCompositeCredentials(object state, IReadOnlyList<CallCredentials> credentials) { }

}

