namespace Uncapped.UI;

public class ShopLootBoxVM : ViewModel<SeasonRuntime>, IInjectMenuDependencies
{
	private ServiceManager _serviceManager; //Field offset: 0x58
	private IMenuFlowController _menuFlowController; //Field offset: 0x60
	private IUIObjectPool _pool; //Field offset: 0x68
	private MockShopData _shopData; //Field offset: 0x70
	private List<RewardItemVM> _seasonItemVMs; //Field offset: 0x78
	[SerializeField]
	private RectTransform _seasonItemContainer; //Field offset: 0x80
	private EntitlementExchangeCost _entitlementExchangeCost; //Field offset: 0x88
	private uint _purchaseOneLootBoxDisplayPrice; //Field offset: 0x90
	private uint _purchaseTenLootBoxDisplayPrice; //Field offset: 0x94
	private uint _seasonLootBoxCount; //Field offset: 0x98

	public uint PurchaseOneLootBoxDisplayPrice
	{
		 get { } //Length: 7
		 set { } //Length: 197
	}

	public uint PurchaseTenLootBoxDisplayPrice
	{
		 get { } //Length: 12
		 set { } //Length: 135
	}

	public uint SeasonLootBoxCount
	{
		 get { } //Length: 7
		 set { } //Length: 135
	}

	public ShopLootBoxVM() { }

	private void ClearGrid() { }

	private void GenerateSeasonItems() { }

	public uint get_PurchaseOneLootBoxDisplayPrice() { }

	public uint get_PurchaseTenLootBoxDisplayPrice() { }

	public uint get_SeasonLootBoxCount() { }

	private void GetSingleLootBoxPrice() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnClickClaimLegendaryLootBox() { }

	public void OnClickLegendaryLootBoxDropInfo() { }

	public void OnClickNormalLootBoxDropInfo() { }

	public void OnClickOpenNormalLootBox() { }

	public void OnClickPurchaseOneLootBox() { }

	public void OnClickPurchaseTenLootBox() { }

	public void OnClickViewAllSeasonItems() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_PurchaseOneLootBoxDisplayPrice(uint value) { }

	public void set_PurchaseTenLootBoxDisplayPrice(uint value) { }

	public void set_SeasonLootBoxCount(uint value) { }

}

