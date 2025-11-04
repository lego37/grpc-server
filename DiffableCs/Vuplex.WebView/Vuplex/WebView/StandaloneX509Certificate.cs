namespace Vuplex.WebView;

public class StandaloneX509Certificate
{
	public readonly int ID; //Field offset: 0x10
	public readonly StandaloneX509CertificatePrincipal Issuer; //Field offset: 0x18
	public readonly StandaloneX509CertificatePrincipal Subject; //Field offset: 0x20
	public readonly DateTime ValidStart; //Field offset: 0x28
	public readonly DateTime ValidExpiry; //Field offset: 0x30

	internal StandaloneX509Certificate(MessageCertificate cert) { }

	public virtual string ToString() { }

}

