namespace Uncapped.UI;

public class HCPurchaseVM : ViewModel, IInjectMenuDependencies
{
	private MockShopData _mockShopData; //Field offset: 0x50
	[SerializeField]
	private List<HardCurrencyPurchaseVM> _purchaseVMs; //Field offset: 0x58
	private HardCurrencyPurchaseModel _mockPurchaseModel; //Field offset: 0x60

	public HCPurchaseVM() { }

	public virtual void Initialize() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

