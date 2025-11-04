namespace Uncapped.UI;

public class UnitCounterItemVM : ViewModel<UnitCounterItemModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UnitVM _unitVM; //Field offset: 0x58
	[SerializeField]
	private ShowUIObject<PurchaseUnitVM> _showPurchaseUnitVM; //Field offset: 0x60
	private IUIObjectPool _uiPool; //Field offset: 0x68
	private bool _canClick; //Field offset: 0x70

	public private bool CanClick
	{
		 get { } //Length: 5
		private set { } //Length: 146
	}

	public UnitCounterItemVM() { }

	public bool get_CanClick() { }

	protected virtual void RefreshViewModel() { }

	private void set_CanClick(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

	public void UnitClicked() { }

}

