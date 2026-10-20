namespace Uncapped.UI;

public class PurchaseUnitVM : ViewModel<PurchaseUnitModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UnitPreviewVM _unitPreviewVM; //Field offset: 0x58
	[SerializeField]
	private ShopPurchaseItemVM _scPurchaseVM; //Field offset: 0x60
	[SerializeField]
	private ShopPurchaseItemVM _hcPurchaseVM; //Field offset: 0x68
	private IUIObjectPool _pool; //Field offset: 0x70

	public PurchaseUnitVM() { }

	public void FinalizePurchase() { }

	protected virtual void RefreshViewModel() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

}

