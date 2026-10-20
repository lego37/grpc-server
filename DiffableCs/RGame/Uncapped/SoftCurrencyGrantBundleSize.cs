namespace Uncapped;

public class SoftCurrencyGrantBundleSize
{
	[SerializeField]
	private IntKey<Entitlement> _entitlement; //Field offset: 0x10
	[SerializeField]
	private uint _bundledAmount; //Field offset: 0x14

	public uint BundledAmount
	{
		 get { } //Length: 4
	}

	public IntKey<Entitlement> Entitlement
	{
		 get { } //Length: 112
	}

	public SoftCurrencyGrantBundleSize() { }

	public uint get_BundledAmount() { }

	public IntKey<Entitlement> get_Entitlement() { }

	public SoftCurrencyGrantBundleSize ToProto() { }

}

