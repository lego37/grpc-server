namespace Uncapped;

public class CollectionUnitItemVM : ViewModel<CollectionUnitItemModel>, IInjectMenuDependencies
{
	[SerializeField]
	private UnitVM _unitViewModel; //Field offset: 0x58
	private bool _unitOwned; //Field offset: 0x60
	private IMenuFlowController _menuFlowController; //Field offset: 0x68

	public bool UnitOwned
	{
		 get { } //Length: 5
	}

	public CollectionUnitItemVM() { }

	public bool get_UnitOwned() { }

	public override void Inject(IMenuDependenciesProvider deps) { }

	public void OnUnitClicked() { }

	protected virtual void RefreshViewModel() { }

}

