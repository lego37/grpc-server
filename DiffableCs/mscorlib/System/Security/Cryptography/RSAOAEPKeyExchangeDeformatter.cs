namespace System.Security.Cryptography;

[ComVisible(True)]
public class RSAOAEPKeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
{
	private RSA _rsaKey; //Field offset: 0x10
	private Nullable<Boolean> _rsaOverridesDecrypt; //Field offset: 0x18

	private bool OverridesDecrypt
	{
		private get { } //Length: 477
	}

	public RSAOAEPKeyExchangeDeformatter(AsymmetricAlgorithm key) { }

	public virtual Byte[] DecryptKeyExchange(Byte[] rgbData) { }

	private bool get_OverridesDecrypt() { }

}

