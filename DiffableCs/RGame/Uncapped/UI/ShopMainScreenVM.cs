namespace Uncapped.UI;

public class ShopMainScreenVM : ViewModel, IInjectMenuDependencies
{
	private MockShopData _mockShopData; //Field offset: 0x50
	private IMenuFlowController _menuFlowController; //Field offset: 0x58
	[SerializeField]
	private List<ShopMainScreenPreviewElementVM> _listedFeatured; //Field offset: 0x60
	[SerializeField]
	private List<ShopMainScreenPreviewElementVM> _listedDailyDeals; //Field offset: 0x68
	[SerializeField]
	private List<ShopMainScreenPreviewElementVM> _listedBundles; //Field offset: 0x70

	public ShopMainScreenVM() { }

	public virtual void Initialize() { }

	public virtual void Release() { }

	public void TravelToItemPreviewScreen(ShopPreviewElementClickedSignal target) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

