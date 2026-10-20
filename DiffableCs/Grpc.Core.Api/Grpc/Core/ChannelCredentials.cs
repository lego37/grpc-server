namespace Grpc.Core;

public abstract class ChannelCredentials
{
	private sealed class CompositeChannelCredentials : ChannelCredentials
	{
		private readonly ChannelCredentials channelCredentials; //Field offset: 0x10
		private readonly CallCredentials callCredentials; //Field offset: 0x18

		public CompositeChannelCredentials(ChannelCredentials channelCredentials, CallCredentials callCredentials) { }

		public virtual void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state) { }

	}

	private sealed class InsecureCredentials : ChannelCredentials
	{

		public InsecureCredentials() { }

		public virtual void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state) { }

	}

	private static readonly ChannelCredentials InsecureInstance; //Field offset: 0x0

	public static ChannelCredentials Insecure
	{
		 get { } //Length: 83
	}

	internal override bool IsComposable
	{
		internal get { } //Length: 3
	}

	private static ChannelCredentials() { }

	public ChannelCredentials() { }

	public static ChannelCredentials Create(ChannelCredentials channelCredentials, CallCredentials callCredentials) { }

	public static ChannelCredentials get_Insecure() { }

	internal override bool get_IsComposable() { }

	public abstract void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state) { }

}

