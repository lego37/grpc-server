namespace Uncapped.UI;

public class SeasonBadgesVM : ViewModel<SeasonBadgesModel>, IInjectMenuDependencies
{
	[SerializeField]
	private int _maxBadgesToDisplay; //Field offset: 0x58
	[SerializeField]
	private RectTransform _badgeGrid; //Field offset: 0x60
	private IUIObjectPool _pool; //Field offset: 0x68
	private List<SeasonStatsVM> _badges; //Field offset: 0x70

	public SeasonBadgesVM() { }

	private void ClearGrid() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	protected virtual void RefreshViewModel() { }

}

