namespace Uncapped.UI;

public class UILootBoxInfoVM : ViewModel<LootBoxInfoModel>, IInjectMenuDependencies
{
	[SerializeField]
	private Transform _lootBoxDropItemContainer; //Field offset: 0x58
	private List<ShopProbabilityItemVM> _shopProbabilityItemVMs; //Field offset: 0x60
	private ServiceManager _serviceManager; //Field offset: 0x68
	private IUIObjectPool _pool; //Field offset: 0x70

	public UILootBoxInfoVM() { }

	private void ClearGrid() { }

	private void GenerateLootBoxDropItems() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

}

