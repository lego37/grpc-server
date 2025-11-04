namespace Uncapped.UI;

public class UIShopRewardSummaryVM : ViewModel<OpenChestItemCollectionModel>, IInjectMenuDependencies
{
	private IUIObjectPool _pool; //Field offset: 0x58
	private ServiceManager _serviceManager; //Field offset: 0x60
	private List<ShopRewardSummaryItemVM> _summaryItems; //Field offset: 0x68
	[SerializeField]
	private RectTransform _rewardSummaryContainer; //Field offset: 0x70
	private bool _hasSeasonItem; //Field offset: 0x78
	private int _numberOfChestsOpened; //Field offset: 0x7C
	private int _totalNumberOfSeasonItem; //Field offset: 0x80
	private int _numberOfOwnedSeasonItem; //Field offset: 0x84
	private float _seasonItemProgress; //Field offset: 0x88

	public bool HasSeasonItem
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public int NumberOfChestsOpened
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public int NumberOfOwnedSeasonItem
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public float SeasonItemProgress
	{
		 get { } //Length: 9
		 set { } //Length: 137
	}

	public int TotalNumberOfSeasonItem
	{
		 get { } //Length: 7
		 set { } //Length: 147
	}

	public UIShopRewardSummaryVM() { }

	private void ClearGrid() { }

	public bool get_HasSeasonItem() { }

	public int get_NumberOfChestsOpened() { }

	public int get_NumberOfOwnedSeasonItem() { }

	public float get_SeasonItemProgress() { }

	public int get_TotalNumberOfSeasonItem() { }

	public virtual void Initialize() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_HasSeasonItem(bool value) { }

	public void set_NumberOfChestsOpened(int value) { }

	public void set_NumberOfOwnedSeasonItem(int value) { }

	public void set_SeasonItemProgress(float value) { }

	public void set_TotalNumberOfSeasonItem(int value) { }

	private void UpdateRewardSummaryItemsPreview() { }

}

