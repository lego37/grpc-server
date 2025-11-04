namespace Grpc.Core;

public abstract class CallCredentials
{
	private class AsyncAuthInterceptorCredentials : CallCredentials
	{
		private readonly AsyncAuthInterceptor interceptor; //Field offset: 0x10

		public AsyncAuthInterceptorCredentials(AsyncAuthInterceptor interceptor) { }

		public virtual void InternalPopulateConfiguration(CallCredentialsConfiguratorBase configurator, object state) { }

	}

	private class CompositeCallCredentials : CallCredentials
	{
		private readonly IReadOnlyList<CallCredentials> credentials; //Field offset: 0x10

		public CompositeCallCredentials(CallCredentials[] credentials) { }

		public virtual void InternalPopulateConfiguration(CallCredentialsConfiguratorBase configurator, object state) { }

	}


	protected CallCredentials() { }

	public static CallCredentials Compose(CallCredentials[] credentials) { }

	public static CallCredentials FromInterceptor(AsyncAuthInterceptor interceptor) { }

	public abstract void InternalPopulateConfiguration(CallCredentialsConfiguratorBase configurator, object state) { }

}

