namespace Grpc.Core;

public sealed class KeyCertificatePair
{
	private readonly string certificateChain; //Field offset: 0x10
	private readonly string privateKey; //Field offset: 0x18

	public string CertificateChain
	{
		 get { } //Length: 5
	}

	public string PrivateKey
	{
		 get { } //Length: 5
	}

	public KeyCertificatePair(string certificateChain, string privateKey) { }

	public string get_CertificateChain() { }

	public string get_PrivateKey() { }

}

