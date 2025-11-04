namespace Uncapped.UI;

public class ProgressionRewardItemVM : ViewModel<ProgressionRewardItemRuntime>, IInjectMenuDependencies
{
	private SignalRouter _signalRouter; //Field offset: 0x58
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x60
	[SerializeField]
	private RewardItemVM _rewardItemVM; //Field offset: 0x68
	[SerializeField]
	private UIGameFeatureUnlockVM _gameFeatureUnlockVM; //Field offset: 0x70
	[SerializeField]
	private BundlePreviewVM _bundlePreviewVM; //Field offset: 0x78
	public UnityEvent OnRewardJustReached; //Field offset: 0x80
	private bool _requiresSubscription; //Field offset: 0x88
	private bool _itemLocked; //Field offset: 0x89
	private bool _itemPending; //Field offset: 0x8A
	private bool _itemClaimed; //Field offset: 0x8B
	private bool _isSelected; //Field offset: 0x8C
	private bool _isNextLevel; //Field offset: 0x8D
	private bool _showRequiredLevel; //Field offset: 0x8E
	private uint _requiredLevel; //Field offset: 0x90
	private bool _showRequiredProgress; //Field offset: 0x94
	private uint _requiredProgress; //Field offset: 0x98
	private UIRewardType _rewardType; //Field offset: 0x9C
	private bool _isCBTOnly; //Field offset: 0xA0

	public private bool IsCBTOnly
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public bool IsNextLevel
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public bool IsSelected
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public private bool ItemClaimed
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ItemLocked
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ItemPending
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private uint RequiredLevel
	{
		 get { } //Length: 7
		private set { } //Length: 135
	}

	public private uint RequiredProgress
	{
		 get { } //Length: 7
		private set { } //Length: 135
	}

	public private bool RequiresSubscription
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private UIRewardType RewardType
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool ShowRequiredLevel
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public private bool ShowRequiredProgress
	{
		 get { } //Length: 8
		private set { } //Length: 149
	}

	public ProgressionRewardItemVM() { }

	private bool AreAllItemsCBTOnly(Reward reward) { }

	private bool AreAllItemsCBTOnly(RewardItemEntitlement[] rewardItems) { }

	private void ClearRewardPreviewModels() { }

	public bool get_IsCBTOnly() { }

	public bool get_IsNextLevel() { }

	public bool get_IsSelected() { }

	public bool get_ItemClaimed() { }

	public bool get_ItemLocked() { }

	public bool get_ItemPending() { }

	public uint get_RequiredLevel() { }

	public uint get_RequiredProgress() { }

	public bool get_RequiresSubscription() { }

	public UIRewardType get_RewardType() { }

	public bool get_ShowRequiredLevel() { }

	public bool get_ShowRequiredProgress() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void OnItemSelected() { }

	protected virtual void RefreshViewModel() { }

	private void set_IsCBTOnly(bool value) { }

	public void set_IsNextLevel(bool value) { }

	public void set_IsSelected(bool value) { }

	private void set_ItemClaimed(bool value) { }

	private void set_ItemLocked(bool value) { }

	private void set_ItemPending(bool value) { }

	private void set_RequiredLevel(uint value) { }

	private void set_RequiredProgress(uint value) { }

	private void set_RequiresSubscription(bool value) { }

	private void set_RewardType(UIRewardType value) { }

	private void set_ShowRequiredLevel(bool value) { }

	private void set_ShowRequiredProgress(bool value) { }

}

