namespace Grpc.Core.Internal;

internal class ServerCredentialsSafeHandle : SafeHandleZeroIsInvalid
{
	private static readonly NativeMethods Native; //Field offset: 0x0

	private static ServerCredentialsSafeHandle() { }

	private ServerCredentialsSafeHandle() { }

	public static ServerCredentialsSafeHandle CreateSslCredentials(string pemRootCerts, String[] keyCertPairCertChainArray, String[] keyCertPairPrivateKeyArray, SslClientCertificateRequestType clientCertificateRequest) { }

	protected virtual bool ReleaseHandle() { }

}

