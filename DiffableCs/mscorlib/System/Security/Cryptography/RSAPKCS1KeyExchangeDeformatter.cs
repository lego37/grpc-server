namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAPKCS1KeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
{
	private RSA _rsaKey; //Field offset: 0x10
	private Nullable<Boolean> _rsaOverridesDecrypt; //Field offset: 0x18

	private bool OverridesDecrypt
	{
		private get { } //Length: 477
	}

	public RSAPKCS1KeyExchangeDeformatter(AsymmetricAlgorithm key) { }

	public virtual Byte[] DecryptKeyExchange(Byte[] rgbIn) { }

	private bool get_OverridesDecrypt() { }

}

