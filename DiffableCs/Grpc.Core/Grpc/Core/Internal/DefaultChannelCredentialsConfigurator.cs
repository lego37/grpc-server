namespace Grpc.Core.Internal;

internal class DefaultChannelCredentialsConfigurator : ChannelCredentialsConfiguratorBase
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public DefaultChannelCredentialsConfigurator <>4__this; //Field offset: 0x10
		public string rootCertificates; //Field offset: 0x18
		public KeyCertificatePair keyCertificatePair; //Field offset: 0x20
		public VerifyPeerCallback verifyPeerCallback; //Field offset: 0x28

		public <>c__DisplayClass8_0() { }

		internal ChannelCredentialsSafeHandle <SetSslCredentials>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public DefaultChannelCredentialsConfigurator <>4__this; //Field offset: 0x10
		public ChannelCredentials channelCredentials; //Field offset: 0x18
		public CallCredentials callCredentials; //Field offset: 0x20

		public <>c__DisplayClass9_0() { }

		internal ChannelCredentialsSafeHandle <SetCompositeCredentials>b__0() { }

	}

	private class VerifyPeerCallbackRegistration
	{
		private readonly VerifyPeerCallback verifyPeerCallback; //Field offset: 0x10
		private readonly NativeCallbackRegistration callbackRegistration; //Field offset: 0x18

		public NativeCallbackRegistration CallbackRegistration
		{
			 get { } //Length: 5
		}

		public VerifyPeerCallbackRegistration(VerifyPeerCallback verifyPeerCallback) { }

		public NativeCallbackRegistration get_CallbackRegistration() { }

		private int HandleUniversalCallback(IntPtr arg0, IntPtr arg1, IntPtr arg2, IntPtr arg3, IntPtr arg4, IntPtr arg5) { }

		private int VerifyPeerCallbackHandler(IntPtr targetName, IntPtr peerPem, bool isDestroy) { }

	}

	private static readonly ILogger Logger; //Field offset: 0x0
	private static readonly ConditionalWeakTable<ChannelCredentials, Lazy`1<ChannelCredentialsSafeHandle>> CachedNativeCredentials; //Field offset: 0x8
	private static readonly object StaticLock; //Field offset: 0x10
	private bool configured; //Field offset: 0x10
	private ChannelCredentialsSafeHandle nativeCredentials; //Field offset: 0x18

	public ChannelCredentialsSafeHandle NativeCredentials
	{
		 get { } //Length: 5
	}

	private static DefaultChannelCredentialsConfigurator() { }

	public DefaultChannelCredentialsConfigurator() { }

	private ChannelCredentialsSafeHandle CreateNativeCompositeCredentials(ChannelCredentials channelCredentials, CallCredentials callCredentials) { }

	private ChannelCredentialsSafeHandle CreateNativeSslCredentials(string rootCertificates, KeyCertificatePair keyCertificatePair, VerifyPeerCallback verifyPeerCallback) { }

	public ChannelCredentialsSafeHandle get_NativeCredentials() { }

	private ChannelCredentialsSafeHandle GetOrCreateNativeCredentials(ChannelCredentials key, Func<ChannelCredentialsSafeHandle> nativeCredentialsFactory) { }

	public virtual void SetCompositeCredentials(object state, ChannelCredentials channelCredentials, CallCredentials callCredentials) { }

	public virtual void SetInsecureCredentials(object state) { }

	public virtual void SetSslCredentials(object state, string rootCertificates, KeyCertificatePair keyCertificatePair, VerifyPeerCallback verifyPeerCallback) { }

}

