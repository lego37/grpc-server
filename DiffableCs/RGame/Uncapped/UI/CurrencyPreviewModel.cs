namespace Uncapped.UI;

public class CurrencyPreviewModel
{
	[CompilerGenerated]
	private IntKey<Entitlement> <CurrencyIntKey>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private uint <CurrencyAmount>k__BackingField; //Field offset: 0x14

	public private uint CurrencyAmount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IntKey<Entitlement> CurrencyIntKey
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public CurrencyPreviewModel(IntKey<Entitlement> intkey, uint amount) { }

	public CurrencyPreviewModel(IntKey<Entitlement> intkey) { }

	[CompilerGenerated]
	public uint get_CurrencyAmount() { }

	[CompilerGenerated]
	public IntKey<Entitlement> get_CurrencyIntKey() { }

	[CompilerGenerated]
	private void set_CurrencyAmount(uint value) { }

	[CompilerGenerated]
	private void set_CurrencyIntKey(IntKey<Entitlement> value) { }

}

