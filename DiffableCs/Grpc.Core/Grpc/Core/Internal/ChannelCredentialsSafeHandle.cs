namespace Grpc.Core.Internal;

internal class ChannelCredentialsSafeHandle : SafeHandleZeroIsInvalid
{
	private static readonly NativeMethods Native; //Field offset: 0x0

	private static ChannelCredentialsSafeHandle() { }

	private ChannelCredentialsSafeHandle() { }

	public static ChannelCredentialsSafeHandle CreateComposite(ChannelCredentialsSafeHandle channelCreds, CallCredentialsSafeHandle callCreds) { }

	public static ChannelCredentialsSafeHandle CreateNullCredentials() { }

	public static ChannelCredentialsSafeHandle CreateSslCredentials(string pemRootCerts, KeyCertificatePair keyCertPair, IntPtr verifyPeerCallbackTag) { }

	protected virtual bool ReleaseHandle() { }

}

