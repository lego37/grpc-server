namespace Uncapped.UI;

public class ShopRewardSummaryItemVM : ViewModel<ShopRewardEntitlementModel>
{
	[SerializeField]
	private RewardItemVM _shopRewardItemVM; //Field offset: 0x58
	private int _itemCount; //Field offset: 0x60
	private bool _showItemCount; //Field offset: 0x64
	private bool _isSeasonItem; //Field offset: 0x65

	public bool IsSeasonItem
	{
		 get { } //Length: 5
		 set { } //Length: 146
	}

	public int ItemCount
	{
		 get { } //Length: 4
		 set { } //Length: 206
	}

	public bool ShowItemCount
	{
		 get { } //Length: 8
		 set { } //Length: 146
	}

	public ShopRewardSummaryItemVM() { }

	public bool get_IsSeasonItem() { }

	public int get_ItemCount() { }

	public bool get_ShowItemCount() { }

	protected virtual void RefreshViewModel() { }

	public void set_IsSeasonItem(bool value) { }

	public void set_ItemCount(int value) { }

	public void set_ShowItemCount(bool value) { }

}

