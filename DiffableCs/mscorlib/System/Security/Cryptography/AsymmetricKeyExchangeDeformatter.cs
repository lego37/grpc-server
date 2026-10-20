namespace System.Security.Cryptography;

[ComVisible(True)]
public abstract class AsymmetricKeyExchangeDeformatter
{

	protected AsymmetricKeyExchangeDeformatter() { }

	public abstract Byte[] DecryptKeyExchange(Byte[] rgb) { }

}

