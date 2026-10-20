namespace Vuplex.WebView.Internal;

internal class CertificateRequestedMessage
{
	public MessageCertificate[] Certificates; //Field offset: 0x10
	public string Host; //Field offset: 0x18
	public int Port; //Field offset: 0x20
	public bool IsProxy; //Field offset: 0x24

	public CertificateRequestedMessage() { }

}

