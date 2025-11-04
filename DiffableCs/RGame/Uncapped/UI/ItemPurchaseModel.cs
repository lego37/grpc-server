namespace Uncapped.UI;

public class ItemPurchaseModel
{
	[CompilerGenerated]
	private IntKey<Entitlement> <Item>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SteamDigitalCurrencyType <CurrencyType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private uint <Amount>k__BackingField; //Field offset: 0x18

	public private uint Amount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private SteamDigitalCurrencyType CurrencyType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IntKey<Entitlement> Item
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		private set { } //Length: 876
	}

	public ItemPurchaseModel(IntKey<Entitlement> item, SteamDigitalCurrencyType currencyType, uint amount = 1) { }

	[CompilerGenerated]
	public uint get_Amount() { }

	[CompilerGenerated]
	public SteamDigitalCurrencyType get_CurrencyType() { }

	[CompilerGenerated]
	public IntKey<Entitlement> get_Item() { }

	[CompilerGenerated]
	private void set_Amount(uint value) { }

	[CompilerGenerated]
	private void set_CurrencyType(SteamDigitalCurrencyType value) { }

	[CompilerGenerated]
	private void set_Item(IntKey<Entitlement> value) { }

}

