namespace Uncapped.UI;

public class SelectArmyColorPreviewUnitVM : ViewModel<Deck>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CosmeticItemEventCollectionKey, IntKey`1<EventCollection>> <>9__23_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IntKey<EventCollection> <UpdateSelectedUnitEquippedCosmeticEvents>b__23_0(CosmeticItemEventCollectionKey eventCollectionCosmetic) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public IntKey<UnitType> selectedUnit; //Field offset: 0x10
		public Func<CosmeticSlotUnitKey, Boolean> <>9__1; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal bool <UpdateSelectedUnitEquippedCosmeticEvents>b__1(CosmeticSlotUnitKey unitKey) { }

	}

	private SelectArmyColorPreviewUnitItemVM[] _selectUnitItemVMs; //Field offset: 0x58
	private int _selectedUnitIndex; //Field offset: 0x60
	private IntKey<CosmeticItem> _selectedArmyColor; //Field offset: 0x64
	private IntKey<CosmeticItem> _equippedCosmeticSkin; //Field offset: 0x68
	private IntKey<EventCollection>[] _equippedUnitCosmeticEvents; //Field offset: 0x70
	private IDeckSelector _deckSelector; //Field offset: 0x78
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x80
	private SignalRouter _signalRouter; //Field offset: 0x88
	private IMenuSceneManager _menuSceneManager; //Field offset: 0x90
	private Cosmetics _cosmetics; //Field offset: 0x98
	private ClientGlobalConfigDefinition _clientConfig; //Field offset: 0xA0
	private bool _hasAnyUnitsEquipped; //Field offset: 0xA8

	public bool HasAnyUnitsEquipped
	{
		 get { } //Length: 8
		 set { } //Length: 149
	}

	public SelectArmyColorPreviewUnitVM() { }

	public virtual void Create() { }

	public bool get_HasAnyUnitsEquipped() { }

	public virtual void Initialize() { }

	public void OnDownArrow() { }

	private void OnSelectCosmeticItem(SelectCosmeticItemSignal selectedArmyColor) { }

	private void OnSelectNextUnit(bool up) { }

	public void OnUpArrow() { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	public void set_HasAnyUnitsEquipped(bool value) { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	public void UpdateSelectedArmyColor(IntKey<CosmeticItem> armyColorItem) { }

	private void UpdateSelectedUnit(SelectedArmyColorUnitSignal signal) { }

	private void UpdateSelectedUnitEquippedCosmeticEvents(IntKey<UnitType> selectedUnit) { }

	private void UpdateUnitPreview() { }

}

