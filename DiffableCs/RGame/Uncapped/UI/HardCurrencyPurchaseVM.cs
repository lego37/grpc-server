namespace Uncapped.UI;

public class HardCurrencyPurchaseVM : ViewModel<HardCurrencyPurchaseModel>
{
	private SteamPrice _price; //Field offset: 0x58
	private uint _purchaseCount; //Field offset: 0x5C
	private int _bonus; //Field offset: 0x60

	public int Bonus
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public SteamPrice Price
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public uint PurchaseCount
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public HardCurrencyPurchaseVM() { }

	public int get_Bonus() { }

	public SteamPrice get_Price() { }

	public uint get_PurchaseCount() { }

	protected virtual void RefreshViewModel() { }

	public void set_Bonus(int value) { }

	public void set_Price(SteamPrice value) { }

	public void set_PurchaseCount(uint value) { }

	public void StartPurchase() { }

}

