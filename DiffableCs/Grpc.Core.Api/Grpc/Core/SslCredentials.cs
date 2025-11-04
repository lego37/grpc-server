namespace Grpc.Core;

public sealed class SslCredentials : ChannelCredentials
{
	private readonly string rootCertificates; //Field offset: 0x10
	private readonly KeyCertificatePair keyCertificatePair; //Field offset: 0x18
	private readonly VerifyPeerCallback verifyPeerCallback; //Field offset: 0x20

	internal virtual bool IsComposable
	{
		internal get { } //Length: 3
	}

	public KeyCertificatePair KeyCertificatePair
	{
		 get { } //Length: 5
	}

	public string RootCertificates
	{
		 get { } //Length: 5
	}

	public SslCredentials() { }

	public SslCredentials(string rootCertificates) { }

	public SslCredentials(string rootCertificates, KeyCertificatePair keyCertificatePair) { }

	public SslCredentials(string rootCertificates, KeyCertificatePair keyCertificatePair, VerifyPeerCallback verifyPeerCallback) { }

	internal virtual bool get_IsComposable() { }

	public KeyCertificatePair get_KeyCertificatePair() { }

	public string get_RootCertificates() { }

	public virtual void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state) { }

}

