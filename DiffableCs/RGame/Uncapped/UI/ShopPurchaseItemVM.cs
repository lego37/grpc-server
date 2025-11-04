namespace Uncapped.UI;

public class ShopPurchaseItemVM : ViewModel<ItemPurchaseModel>, IInjectMenuDependencies
{
	private const int ErrorPrice = 2147483647; //Field offset: 0x0
	private MockShopData _mockShopData; //Field offset: 0x58
	private IMenuFlowController _menuFlowController; //Field offset: 0x60
	private IUIObjectPool _pool; //Field offset: 0x68
	private SignalRouter _signalRouter; //Field offset: 0x70
	private bool _steamConnected; //Field offset: 0x78
	private PurchaseProcessingVM _purchaseProcessingVM; //Field offset: 0x80
	[SerializeField]
	private RewardItemVM _entitlementRewardVM; //Field offset: 0x88
	private bool _purchaseMoreThanOne; //Field offset: 0x90
	private uint _amount; //Field offset: 0x94
	private int _displayPrice; //Field offset: 0x98
	private bool _isHardCurrencyPurchase; //Field offset: 0x9C
	private bool _isSoftCurrencyPurchase; //Field offset: 0x9D
	private bool _isItemOwned; //Field offset: 0x9E
	private InsufficientType _insufficientType; //Field offset: 0xA0
	private bool _canPurchaseItem; //Field offset: 0xA4

	public uint Amount
	{
		 get { } //Length: 7
		 set { } //Length: 197
	}

	public private bool CanPurchaseItem
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public int DisplayPrice
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public InsufficientType InsufficientType
	{
		 get { } //Length: 7
		 set { } //Length: 246
	}

	public bool IsHardCurrencyPurchase
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsItemOwned
	{
		 get { } //Length: 8
		 set { } //Length: 248
	}

	public bool IsSoftCurrencyPurchase
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public private bool PurchaseMoreThanOne
	{
		 get { } //Length: 11
		private set { } //Length: 149
	}

	public bool ShowCurrencyInsufficiency
	{
		 get { } //Length: 23
	}

	public ShopPurchaseItemVM() { }

	public void FinalizePurchase() { }

	public CraftItemStatus FinalizePurchaseWithSteam() { }

	public uint get_Amount() { }

	public bool get_CanPurchaseItem() { }

	public int get_DisplayPrice() { }

	public InsufficientType get_InsufficientType() { }

	public bool get_IsHardCurrencyPurchase() { }

	public bool get_IsItemOwned() { }

	public bool get_IsSoftCurrencyPurchase() { }

	public bool get_PurchaseMoreThanOne() { }

	public bool get_ShowCurrencyInsufficiency() { }

	public virtual void Initialize() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_Amount(uint value) { }

	private void set_CanPurchaseItem(bool value) { }

	public void set_DisplayPrice(int value) { }

	public void set_InsufficientType(InsufficientType value) { }

	public void set_IsHardCurrencyPurchase(bool value) { }

	public void set_IsItemOwned(bool value) { }

	public void set_IsSoftCurrencyPurchase(bool value) { }

	private void set_PurchaseMoreThanOne(bool value) { }

	private void ShowErrorPopup(CraftItemStatus status) { }

	private CraftItemStatus ShowRandomErrorPopUp() { }

	private void SteamConnected(SteamServersConnectedSignal _) { }

	private void SteamDisconnected(SteamServersDisconnectedSignal _) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

