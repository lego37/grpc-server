namespace Uncapped.UI;

public class UIShopOpenLootBoxVM : ViewModel<ShopOpenLootBoxModel>, IInjectMenuDependencies
{
	private IUIObjectPool _pool; //Field offset: 0x58
	private Dictionary<IntKey`1<Entitlement>, Int32> _chestOpenResult; //Field offset: 0x60
	private uint _seasonLootBoxCount; //Field offset: 0x68
	private IntKey<Entitlement> _lootBoxIntKey; //Field offset: 0x6C

	public IntKey<Entitlement> LootBoxIntKey
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public uint SeasonLootBoxCount
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public UIShopOpenLootBoxVM() { }

	public IntKey<Entitlement> get_LootBoxIntKey() { }

	public uint get_SeasonLootBoxCount() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	private void OnCraftChestGenerator(SteamCraftItemsResults result) { }

	private void OnGenratorDuplicatesToCurrency(SteamDuplicateToCurrencyResults result) { }

	private void OnSteamInventoryUpdated(SteamInventoryUpdatedSignal _) { }

	public void OpenAllLootBoxes() { }

	public void OpenOneLootBox() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_LootBoxIntKey(IntKey<Entitlement> value) { }

	public void set_SeasonLootBoxCount(uint value) { }

	private void ShowChestOpenResultUI() { }

}

