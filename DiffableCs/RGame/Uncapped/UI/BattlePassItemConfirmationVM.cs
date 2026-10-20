namespace Uncapped.UI;

public class BattlePassItemConfirmationVM : ViewModel<InventoryItemCollectionModel>, IInjectMenuDependencies
{
	private IUIObjectPool _pool; //Field offset: 0x58
	[SerializeField]
	private RectTransform _rewardItemContainer; //Field offset: 0x60
	private List<RewardItemVM> _rewardItems; //Field offset: 0x68
	private uint _levelPurchased; //Field offset: 0x70
	private bool _isSingleItem; //Field offset: 0x74

	public bool IsSingleItem
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public uint LevelPurchased
	{
		 get { } //Length: 4
		 set { } //Length: 132
	}

	public BattlePassItemConfirmationVM() { }

	private void ClearGrid() { }

	public bool get_IsSingleItem() { }

	public uint get_LevelPurchased() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_IsSingleItem(bool value) { }

	public void set_LevelPurchased(uint value) { }

}

