namespace Uncapped.UI;

public class RewardItemVM : ViewModel<EntitlementModel>, IInjectMenuDependencies
{
	[SerializeField]
	private IntKey<UIPrefabType> _cosmeticItemRewardPrefab; //Field offset: 0x58
	[SerializeField]
	private IntKey<UIPrefabType> _unitRewardPrefab; //Field offset: 0x5C
	[SerializeField]
	private IntKey<UIPrefabType> _lootboxRewardPrefab; //Field offset: 0x60
	[SerializeField]
	private IntKey<UIPrefabType> _bundleRewardPrefab; //Field offset: 0x64
	[SerializeField]
	private IntKey<UIPrefabType> _currencyRewardPrefab; //Field offset: 0x68
	[SerializeField]
	private RectTransform _previewItemContainer; //Field offset: 0x70
	private SignalRouter _signalRouter; //Field offset: 0x78
	private IUIObjectPool _pool; //Field offset: 0x80
	private UIObject _previewUIObject; //Field offset: 0x88
	private IntKey<UIPrefabType> _previewRewardPrefabKey; //Field offset: 0x90
	private UIObjectLocalPool _rewardItemPool; //Field offset: 0x98
	private IntKey<Entitlement> _itemIntKey; //Field offset: 0xA0
	private bool _isOwnedItem; //Field offset: 0xA4
	private bool _isNewItem; //Field offset: 0xA5

	public private bool IsNewItem
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool IsOwnedItem
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private IntKey<Entitlement> ItemIntKey
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public RewardItemVM() { }

	private void AssignPreviewUIObject(IntKey<UIPrefabType> prefabKey) { }

	public virtual void Create() { }

	public virtual void Destroy() { }

	public bool get_IsNewItem() { }

	public bool get_IsOwnedItem() { }

	public IntKey<Entitlement> get_ItemIntKey() { }

	private void HandleBundleType(EntitlementConfig entitlementConfig) { }

	private void HandleItemType(EntitlementConfig entitlementConfig) { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnShopPreviewItemClicked() { }

	public void PreviewItemUICleanUp() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void ResetBindingValues() { }

	private void set_IsNewItem(bool value) { }

	private void set_IsOwnedItem(bool value) { }

	private void set_ItemIntKey(IntKey<Entitlement> value) { }

}

