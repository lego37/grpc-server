namespace Grpc.Core.Interceptors;

[Extension]
public static class ChannelExtensions
{

	[Extension]
	public static CallInvoker Intercept(ChannelBase channel, Interceptor interceptor) { }

	[Extension]
	public static CallInvoker Intercept(ChannelBase channel, Interceptor[] interceptors) { }

	[Extension]
	public static CallInvoker Intercept(ChannelBase channel, Func<Metadata, Metadata> interceptor) { }

}

