namespace Uncapped;

public class UICollectionScreen : ViewModel, IInjectMenuDependencies
{
	[SerializeField]
	private UnitCollectionSlotAndTab[] _unitCollectionSlotAndTabs; //Field offset: 0x50
	private CollectionUnitsBySlot[] _unitCollectionSlots; //Field offset: 0x58
	private FilterCollectionUnits _filter; //Field offset: 0x60
	private IUIObjectPool _pool; //Field offset: 0x68
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x70
	private SignalRouter _signalRouter; //Field offset: 0x78

	public private FilterCollectionUnits Filter
	{
		 get { } //Length: 4
		private set { } //Length: 144
	}

	public UICollectionScreen() { }

	public virtual void Create() { }

	public virtual void Destroy() { }

	public FilterCollectionUnits get_Filter() { }

	public virtual void Initialize() { }

	private void OnBuildReleaseChanged(BuildRelease release) { }

	public void OnFilterValueChanged(int filterValue) { }

	private void OnSelectNextCollectionUnit(SelectNextCollectionUnitSignal signal) { }

	public virtual void Release() { }

	private void SelectNextUnit(bool isPrevious, int slotIndex, int indexInSlot) { }

	private void set_Filter(FilterCollectionUnits value) { }

	private bool TrySelectInSlot(CollectionUnitsBySlot slot, int slotIndex, EntityConfig config, SelectNextCollectionUnitSignal signal) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider dependencies) { }

}

