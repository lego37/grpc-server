namespace Uncapped.UI;

public class CurrencyPreviewVM : ViewModel<CurrencyPreviewModel>
{
	private IntKey<Entitlement> _intKey; //Field offset: 0x58
	private RarityType _rarity; //Field offset: 0x5C
	private SteamDigitalCurrencyType _currencyType; //Field offset: 0x60
	private uint _currencyAmount; //Field offset: 0x64

	public uint CurrencyAmount
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public SteamDigitalCurrencyType CurrencyType
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public IntKey<Entitlement> IntKey
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public RarityType Rarity
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public CurrencyPreviewVM() { }

	public uint get_CurrencyAmount() { }

	public SteamDigitalCurrencyType get_CurrencyType() { }

	public IntKey<Entitlement> get_IntKey() { }

	public RarityType get_Rarity() { }

	public void PreviewCurrency(IntKey<Entitlement> currency, uint amount) { }

	protected virtual void RefreshViewModel() { }

	public void set_CurrencyAmount(uint value) { }

	public void set_CurrencyType(SteamDigitalCurrencyType value) { }

	public void set_IntKey(IntKey<Entitlement> value) { }

	public void set_Rarity(RarityType value) { }

}

