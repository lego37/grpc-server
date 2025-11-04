namespace Uncapped.UI;

public class DigitalCurrencyVM : ViewModel<DigitalCurrencyModel>
{
	private int _count; //Field offset: 0x58
	[SerializeField]
	private IntKey<Entitlement> _currencyType; //Field offset: 0x5C

	public int Count
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public DigitalCurrencyVM() { }

	public int get_Count() { }

	public virtual void Initialize() { }

	public void RefreshHardCurrencyCount() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_Count(int value) { }

	private void SteamInventory_OnInventoryUpdated(SteamInventoryUpdatedSignal _) { }

}

