namespace Uncapped.UI;

public class BundlePreviewVM : ViewModel<BundlePreviewModel>, IInjectMenuDependencies
{
	[SerializeField]
	private RectTransform _itemsContainer; //Field offset: 0x58
	private List<BundleItemPreviewVM> _bundledItemVMs; //Field offset: 0x60
	private IUIObjectPool _pool; //Field offset: 0x68
	private SignalRouter _signalRouter; //Field offset: 0x70
	private int _itemCount; //Field offset: 0x78

	public int ItemCount
	{
		 get { } //Length: 4
		 set { } //Length: 144
	}

	public BundlePreviewVM() { }

	private void AutoSelectFirstItem() { }

	private void ClearBundleItems() { }

	public int get_ItemCount() { }

	public virtual void Initialize() { }

	private void InitializeBundleItems() { }

	public override void Inject(IMenuDependenciesProvider dependencies) { }

	public void PreviewBundleItems(IntKey<Entitlement> bundleIntkey) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_ItemCount(int value) { }

	private void UpdateSelectedItem(SelectedBundleItemChangedSignal signal) { }

	private void UpdateSelectedItem(BundleItemPreviewModel selectedItem) { }

}

