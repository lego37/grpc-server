namespace Uncapped.UI;

public class ShopRewardConfirmationVM : ViewModel<EntitlementModel>, IInjectMenuDependencies
{
	private List<RewardItemVM> _rewardItems; //Field offset: 0x58
	[SerializeField]
	private RectTransform _itemsGrid; //Field offset: 0x60
	private IUIObjectPool _uiObjectPool; //Field offset: 0x68
	private IntKey<Entitlement> _intKey; //Field offset: 0x70

	public IntKey<Entitlement> IntKey
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public ShopRewardConfirmationVM() { }

	private void ClearGrid() { }

	public IntKey<Entitlement> get_IntKey() { }

	private RewardItemVM InitializeNewRewardItem(EntitlementModel model) { }

	protected virtual void RefreshViewModel() { }

	public void set_IntKey(IntKey<Entitlement> value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

