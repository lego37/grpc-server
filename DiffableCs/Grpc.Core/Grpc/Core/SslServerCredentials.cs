namespace Grpc.Core;

public class SslServerCredentials : ServerCredentials
{
	private readonly IList<KeyCertificatePair> keyCertificatePairs; //Field offset: 0x10
	private readonly string rootCertificates; //Field offset: 0x18
	private readonly SslClientCertificateRequestType clientCertificateRequest; //Field offset: 0x20

	public SslClientCertificateRequestType ClientCertificateRequest
	{
		 get { } //Length: 4
	}

	public bool ForceClientAuthentication
	{
		 get { } //Length: 8
	}

	public IList<KeyCertificatePair> KeyCertificatePairs
	{
		 get { } //Length: 5
	}

	public string RootCertificates
	{
		 get { } //Length: 5
	}

	public SslServerCredentials(IEnumerable<KeyCertificatePair> keyCertificatePairs, string rootCertificates, bool forceClientAuth) { }

	public SslServerCredentials(IEnumerable<KeyCertificatePair> keyCertificatePairs, string rootCertificates, SslClientCertificateRequestType clientCertificateRequest) { }

	public SslServerCredentials(IEnumerable<KeyCertificatePair> keyCertificatePairs) { }

	public SslClientCertificateRequestType get_ClientCertificateRequest() { }

	public bool get_ForceClientAuthentication() { }

	public IList<KeyCertificatePair> get_KeyCertificatePairs() { }

	public string get_RootCertificates() { }

	internal virtual ServerCredentialsSafeHandle ToNativeCredentials() { }

}

