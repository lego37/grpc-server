namespace Uncapped;

public class CollectionUnitsBySlot
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<IntKey`1<UnitType>> <>9__13_0; //Field offset: 0x8
		public static Comparison<IntKey`1<UnitType>> <>9__13_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <FilterUnits>b__13_0(IntKey<UnitType> a, IntKey<UnitType> b) { }

		internal int <FilterUnits>b__13_1(IntKey<UnitType> a, IntKey<UnitType> b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public CollectionUnitsBySlot <>4__this; //Field offset: 0x10
		public bool unowned; //Field offset: 0x18

		public <>c__DisplayClass12_0() { }

		internal int <CompareUnitsOwned>b__0(IntKey<UnitType> a, IntKey<UnitType> b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_1
	{
		public IntKey<UnitType> a; //Field offset: 0x10
		public IntKey<UnitType> b; //Field offset: 0x14

		public <>c__DisplayClass12_1() { }

		internal bool <CompareUnitsOwned>b__1(CollectionUnitItemVM x) { }

		internal bool <CompareUnitsOwned>b__2(CollectionUnitItemVM x) { }

	}

	[SerializeField]
	private RectTransform _grid; //Field offset: 0x10
	[SerializeField]
	private DeckSlotFlags _slotType; //Field offset: 0x18
	private List<CollectionUnitItemVM> _buttonList; //Field offset: 0x20
	private List<IntKey`1<UnitType>> _unitList; //Field offset: 0x28

	public DeckSlotFlags SlotType
	{
		 get { } //Length: 4
	}

	public List<IntKey`1<UnitType>> UnitList
	{
		 get { } //Length: 5
	}

	public CollectionUnitsBySlot() { }

	public void ClearUnitList() { }

	public void CompareUnitsOwned(bool unowned) { }

	public void CreateUnitList(StaticGameData staticGameData) { }

	public void FilterUnits(FilterCollectionUnits filter) { }

	public DeckSlotFlags get_SlotType() { }

	public List<IntKey`1<UnitType>> get_UnitList() { }

	public void InitializeUnits(IUIObjectPool pool) { }

	public void ReleaseUnits(IUIObjectPool pool) { }

}

