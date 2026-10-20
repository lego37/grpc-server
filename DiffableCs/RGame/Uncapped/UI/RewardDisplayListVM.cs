namespace Uncapped.UI;

public class RewardDisplayListVM : ViewModel<RewardDisplayListModel>, IInjectMenuDependencies
{
	private IUIObjectPool _pool; //Field offset: 0x58
	[SerializeField]
	private RectTransform _rewardItemContainer; //Field offset: 0x60
	private List<RewardItemVM> _rewardItems; //Field offset: 0x68

	public RewardDisplayListVM() { }

	private void ClearGrid() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

}

