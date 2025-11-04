namespace Uncapped.UI;

public class ShopItemPreviewScreenVM : ViewModel<EntitlementModel>, IInjectMenuDependencies
{
	private List<RewardItemVM> _itemPreviews; //Field offset: 0x58
	[SerializeField]
	private RectTransform _itemsGrid; //Field offset: 0x60
	[SerializeField]
	private RectTransform _seasonItemsGrid; //Field offset: 0x68
	[SerializeField]
	private IntKey<UIPrefabType> _purchaseDialogLinkPrefab; //Field offset: 0x70
	[SerializeField]
	private IntKey<UIPrefabType> _shopPreviewItemPrefab; //Field offset: 0x74
	[SerializeField]
	private EntitlementVM _entitlementVM; //Field offset: 0x78
	private IUIObjectPool _uiObjectPool; //Field offset: 0x80
	private IMenuFlowController _menuFlowController; //Field offset: 0x88
	private SignalRouter _signalRouter; //Field offset: 0x90
	private int _previewScreenItemCount; //Field offset: 0x98

	public int PreviewScreenItemCount
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public bool ShowItemCount
	{
		 get { } //Length: 11
	}

	public ShopItemPreviewScreenVM() { }

	private void ClearGrid() { }

	public int get_PreviewScreenItemCount() { }

	public bool get_ShowItemCount() { }

	private RewardItemVM InitializeNewPreviewRow(EntitlementModel model) { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public void set_PreviewScreenItemCount(int value) { }

	public void StartHCPurchase() { }

	private void StartPurchase(SteamDigitalCurrencyType currencyType) { }

	public void StartSCPurchase() { }

}

