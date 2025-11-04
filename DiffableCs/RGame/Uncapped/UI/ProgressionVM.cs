namespace Uncapped.UI;

public abstract class ProgressionVM : ViewModel<ProgressionRuntime>, IInjectMenuDependencies
{
	protected SignalRouter _signalRouter; //Field offset: 0x58
	protected IUIObjectPool _pool; //Field offset: 0x60
	protected ServiceManager _serviceManager; //Field offset: 0x68
	protected NavigationStack _navigationStack; //Field offset: 0x70
	[SerializeField]
	private UIProgressionRewardItemVMContainer _rewardsContainer; //Field offset: 0x78
	[SerializeField]
	private ProgressionRewardItemPagerVM _rewardItemPagerVM; //Field offset: 0x80
	[SerializeField]
	private RectTransform _pageButtonContainer; //Field offset: 0x88
	private List<ProgressionPageButtonVM> _pageButtons; //Field offset: 0x90
	protected ProgressionRewardItemRuntime _currentSelectedRewardItem; //Field offset: 0x98
	[SerializeField]
	private CosmeticItemPreviewVM _cosmeticItemPreviewVM; //Field offset: 0xA0
	[SerializeField]
	private UnitPreviewVM _unitPreviewVM; //Field offset: 0xA8
	[SerializeField]
	private CurrencyPreviewVM _currencyPreviewVM; //Field offset: 0xB0
	[SerializeField]
	private BundlePreviewVM _bundlePreviewVM; //Field offset: 0xB8
	[SerializeField]
	private UIGameFeatureUnlockVM _gameFeatureUnlockVM; //Field offset: 0xC0
	[SerializeField]
	private UnityEvent _selectedItemChanged; //Field offset: 0xC8
	private bool _isSubscribed; //Field offset: 0xD0
	private uint _subscriptionPrice; //Field offset: 0xD4
	private uint _currentLevel; //Field offset: 0xD8
	private ulong _currentLevelProgress; //Field offset: 0xE0
	private ulong _totalProgressToNextLevel; //Field offset: 0xE8
	private float _levelProgressValue; //Field offset: 0xF0
	private bool _hasReachedMaxLevel; //Field offset: 0xF4
	private bool _showLevelPurchaseButton; //Field offset: 0xF5
	private EntitlementItemType _previewItemEntitlementType; //Field offset: 0xF8
	private bool _isFeature; //Field offset: 0xFC
	private bool _isPreviewItemLocked; //Field offset: 0xFD
	private bool _shouldPlayItemGlitchAnimation; //Field offset: 0xFE
	private bool _shouldPlayItemClaimAnimation; //Field offset: 0xFF
	private bool _showBundleItemList; //Field offset: 0x100

	public uint CurrentLevel
	{
		 get { } //Length: 7
		 set { } //Length: 135
	}

	public ulong CurrentLevelProgress
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	public bool HasReachedMaxLevel
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsFeature
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsPreviewItemLocked
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsSubscribed
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public float LevelProgressValue
	{
		 get { } //Length: 9
		 set { } //Length: 137
	}

	public EntitlementItemType PreviewItemEntitlementType
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public bool ShouldPlayItemClaimAnimation
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool ShouldPlayItemGlitchAnimation
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool ShowBundleItemList
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool ShowLevelPurchaseButton
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public uint SubscriptionPrice
	{
		 get { } //Length: 7
		 set { } //Length: 135
	}

	public ulong TotalProgressToNextLevel
	{
		 get { } //Length: 8
		 set { } //Length: 136
	}

	protected ProgressionVM() { }

	private void AutoSelectItem() { }

	private void ClearPageButton() { }

	private void ClearRewardPreviewModel() { }

	protected void DeselectAllItemsInCurrentPage() { }

	public uint get_CurrentLevel() { }

	public ulong get_CurrentLevelProgress() { }

	public bool get_HasReachedMaxLevel() { }

	public bool get_IsFeature() { }

	public bool get_IsPreviewItemLocked() { }

	public bool get_IsSubscribed() { }

	public float get_LevelProgressValue() { }

	public EntitlementItemType get_PreviewItemEntitlementType() { }

	public bool get_ShouldPlayItemClaimAnimation() { }

	public bool get_ShouldPlayItemGlitchAnimation() { }

	public bool get_ShowBundleItemList() { }

	public bool get_ShowLevelPurchaseButton() { }

	public uint get_SubscriptionPrice() { }

	public ulong get_TotalProgressToNextLevel() { }

	protected GameObject GetCurrentlySelectedItemGameObject() { }

	public void GoToNextPage() { }

	public void GoToPreviousPage() { }

	public virtual void Initialize() { }

	private void InitializeProgressionRewardItems() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnFinalRewardSelected(IntKey<Entitlement> rewardIntKey) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	protected void SelectItemByLevel(uint level, bool isJustReached = false) { }

	public void set_CurrentLevel(uint value) { }

	public void set_CurrentLevelProgress(ulong value) { }

	public void set_HasReachedMaxLevel(bool value) { }

	public void set_IsFeature(bool value) { }

	public void set_IsPreviewItemLocked(bool value) { }

	public void set_IsSubscribed(bool value) { }

	public void set_LevelProgressValue(float value) { }

	public void set_PreviewItemEntitlementType(EntitlementItemType value) { }

	public void set_ShouldPlayItemClaimAnimation(bool value) { }

	public void set_ShouldPlayItemGlitchAnimation(bool value) { }

	public void set_ShowBundleItemList(bool value) { }

	public void set_ShowLevelPurchaseButton(bool value) { }

	public void set_SubscriptionPrice(uint value) { }

	public void set_TotalProgressToNextLevel(ulong value) { }

	protected void SetShowRequiredProgress(bool visibility) { }

	public void TravelToGivenPage(int pageIndex) { }

	private void TriggerItemJustReachedAnimation(ProgressionRewardItemRuntime item) { }

	private void UpdateCurrentSelectedItem(SelectedProgressionRewardItemChangedSignal signal) { }

	private void UpdateCurrentSelectedItem(ProgressionRewardItemRuntime item) { }

	private void UpdateEntitlementPreview() { }

	private void UpdateEntitlementPreview(IntKey<Entitlement> itemEntitlement, uint amount = 1) { }

	private void UpdateFeatureUnlockPreview(FeatureUnlockBit feature) { }

	protected void UpdateNextLevelItem(uint level) { }

	private void UpdatePageButtonSelectedStatus(int selectedPageIndex) { }

	private void UpdateRewardItemPreview(ProgressionRewardItemRuntime rewardItem) { }

	private void UpdateSelectedBundleItem(SelectedBundleItemChangedSignal signal) { }

}

