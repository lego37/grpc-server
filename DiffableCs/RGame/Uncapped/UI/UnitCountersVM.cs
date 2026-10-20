namespace Uncapped.UI;

public class UnitCountersVM : ViewModel<UnitModel>, IInjectMenuDependencies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__52_0(EntityConfig a, EntityConfig b) { }

	}

	[CompilerGenerated]
	private sealed class <UpdateAutoExpandLayouts>d__46 : IEnumerator<Single>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private float <>2__current; //Field offset: 0x14
		public UnitCountersVM <>4__this; //Field offset: 0x18

		private override float System.Collections.Generic.IEnumerator<System.Single>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 6
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 76
		}

		[DebuggerHidden]
		public <UpdateAutoExpandLayouts>d__46(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override float System.Collections.Generic.IEnumerator<System.Single>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static Comparison<EntityConfig> UnitCountersOrderComparison; //Field offset: 0x0
	private List<UnitCounterItemVM> _counterVMs; //Field offset: 0x58
	private List<UnitCounterItemVM> _counteredByVMs; //Field offset: 0x60
	[SerializeField]
	private ShowUIObject<UnitCounterItemVM> _showCounterVM; //Field offset: 0x68
	[SerializeField]
	private ShowUIObject<UnitCounterItemVM> _showCounteredByVM; //Field offset: 0x70
	[SerializeField]
	private bool _canClickCounterItems; //Field offset: 0x78
	[SerializeField]
	private CheckOverlappingRectTransforms _checkCounteredByHeaderIsVisible; //Field offset: 0x80
	[SerializeField]
	[Tooltip("Specify layout roots in the order up relayout dependency (ex. relayout children layouts before a root)")]
	private RectTransform[] _requiredLayoutsForIsVisibleCheck; //Field offset: 0x88
	private IStaticGameDataProvider _staticGameDataProvider; //Field offset: 0x90
	private UnitCounterClientConfig _unitCountersConfig; //Field offset: 0x98
	private IUIObjectPool _uiPool; //Field offset: 0xA0
	private CoroutineHandle _updateAutoExpandLayoutsLateHandle; //Field offset: 0xA8
	private UnitTrait _counterTraits; //Field offset: 0xAC
	private UnitTrait _counteredByTraits; //Field offset: 0xB0
	private int _countersCount; //Field offset: 0xB4
	private int _counteredByCount; //Field offset: 0xB8
	private DeckSlotFlags _filter; //Field offset: 0xBC
	private bool _shouldAutoExpandCounters; //Field offset: 0xC0
	private bool _shouldAutoExpandCounteredBy; //Field offset: 0xC1

	public private int CounteredByCount
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private UnitTrait CounteredByTraits
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private int CountersCount
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private UnitTrait CountersTraits
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private DeckSlotFlags Filter
	{
		 get { } //Length: 7
		private set { } //Length: 147
	}

	public private bool ShouldAutoExpandCounteredBy
	{
		 get { } //Length: 8
		private set { } //Length: 133
	}

	public private bool ShouldAutoExpandCounters
	{
		 get { } //Length: 8
		private set { } //Length: 133
	}

	private static UnitCountersVM() { }

	public UnitCountersVM() { }

	private void CreateUnitVMs(List<EntityConfig> units, List<UnitCounterItemVM> unitVMs, ShowUIObject<UnitCounterItemVM> showUnitVM) { }

	public int get_CounteredByCount() { }

	public UnitTrait get_CounteredByTraits() { }

	public int get_CountersCount() { }

	public UnitTrait get_CountersTraits() { }

	public DeckSlotFlags get_Filter() { }

	public bool get_ShouldAutoExpandCounteredBy() { }

	public bool get_ShouldAutoExpandCounters() { }

	protected void OnEnable() { }

	public void OnFilterDeckSlotDropdownValueChanged(int filterValue) { }

	private bool PassesFilter(EntityConfig entityConfig) { }

	private void RebuildUnitCounterVMs(StaticGameData staticGameData, EntityConfig entityConfig) { }

	protected virtual void RefreshViewModel() { }

	public virtual void Release() { }

	private void ReleaseUnitVMs(List<UnitCounterItemVM> unitVMs) { }

	private void set_CounteredByCount(int value) { }

	private void set_CounteredByTraits(UnitTrait value) { }

	private void set_CountersCount(int value) { }

	private void set_CountersTraits(UnitTrait value) { }

	private void set_Filter(DeckSlotFlags value) { }

	private void set_ShouldAutoExpandCounteredBy(bool value) { }

	private void set_ShouldAutoExpandCounters(bool value) { }

	private void StartUpdateAutoExpandLayoutsLate() { }

	private override void Uncapped.UI.IInjectMenuDependencies.Inject(IMenuDependenciesProvider deps) { }

	[IteratorStateMachine(typeof(<UpdateAutoExpandLayouts>d__46))]
	private IEnumerator<Single> UpdateAutoExpandLayouts() { }

}

