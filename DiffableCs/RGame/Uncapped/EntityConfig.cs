namespace Uncapped;

public class EntityConfig : IUnitPlacementAbility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IntKey`1<EntityLabel>, UInt32> <>9__38_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal uint <FromProto>b__38_0(IntKey<EntityLabel> label) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass42_0
	{
		public AbilityGroup abilityGroup; //Field offset: 0x10

		public <>c__DisplayClass42_0() { }

		internal bool <GetActiveAbility>b__0(ActiveAbilityGroup activeAbilityGroup) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass43_0
	{
		public AbilityConfig ability; //Field offset: 0x10

		public <>c__DisplayClass43_0() { }

		internal bool <GetActiveAbilityGroups>b__0(ActiveAbilityGroup group) { }

	}

	[CompilerGenerated]
	private sealed class <GetActiveAbilityGroups>d__43 : IEnumerable<ActiveAbilityGroup>, IEnumerable, IEnumerator<ActiveAbilityGroup>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ActiveAbilityGroup <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public EntityConfig <>4__this; //Field offset: 0x28
		private AbilityConfig[] <>7__wrap1; //Field offset: 0x30
		private int <>7__wrap2; //Field offset: 0x38

		private override ActiveAbilityGroup System.Collections.Generic.IEnumerator<Uncapped.ActiveAbilityGroup>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetActiveAbilityGroups>d__43(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ActiveAbilityGroup> System.Collections.Generic.IEnumerable<Uncapped.ActiveAbilityGroup>.GetEnumerator() { }

		[DebuggerHidden]
		private override ActiveAbilityGroup System.Collections.Generic.IEnumerator<Uncapped.ActiveAbilityGroup>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public IntKey<UnitType> UnitType; //Field offset: 0x10
	public float UnitRadius; //Field offset: 0x14
	public float SupplyCost; //Field offset: 0x18
	public float VisionRange; //Field offset: 0x1C
	public int LeaderPriority; //Field offset: 0x20
	public bool Selectable; //Field offset: 0x24
	public bool Targetable; //Field offset: 0x25
	public float OverrideActivationTime; //Field offset: 0x28
	public bool IsHQ; //Field offset: 0x2C
	public bool IsBuiltExpansion; //Field offset: 0x2D
	public bool IsWorker; //Field offset: 0x2E
	public UnitPlacementRules UnitPlacementRules; //Field offset: 0x30
	public ResourceCost ResourceCost; //Field offset: 0x38
	public Prerequisite Prerequisite; //Field offset: 0x40
	public Charges Charges; //Field offset: 0x48
	public GameAttribute[] Attributes; //Field offset: 0x50
	public AbilityCastType CastType; //Field offset: 0x58
	public DeckSlotFlags DeckSlotFlags; //Field offset: 0x5C
	public IntKey<EntityLabel>[] Labels; //Field offset: 0x60
	[CompilerGenerated]
	private IReadOnlySparseSet <LabelSet>k__BackingField; //Field offset: 0x68
	public FoWPersistenceType FowPersistence; //Field offset: 0x70
	public AttackConfig AttackConfig; //Field offset: 0x78
	public AbilityConfig[] Abilities; //Field offset: 0x80
	[CompilerGenerated]
	private IntKey<AbilityPresentationElement> <CreateUnitAbilityVisual>k__BackingField; //Field offset: 0x88

	public private IntKey<AbilityPresentationElement> CreateUnitAbilityVisual
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private IReadOnlySparseSet LabelSet
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 82
	}

	private override ResourceCost Uncapped.IUnitPlacementAbility.ResourceCost
	{
		private get { } //Length: 5
	}

	private override float Uncapped.IUnitPlacementAbility.SupplyCost
	{
		private get { } //Length: 6
	}

	private override UnitPlacementRules Uncapped.IUnitPlacementAbility.UnitPlacementRules
	{
		private get { } //Length: 5
	}

	private override IntKey<UnitType> Uncapped.IUnitPlacementAbility.UnitType
	{
		private get { } //Length: 112
	}

	public EntityConfig() { }

	public void FromProto(EntityConfig entityConfig, StaticGameData staticGameData) { }

	[CompilerGenerated]
	public IntKey<AbilityPresentationElement> get_CreateUnitAbilityVisual() { }

	[CompilerGenerated]
	public IReadOnlySparseSet get_LabelSet() { }

	public AbilityConfig GetActiveAbility() { }

	[IteratorStateMachine(typeof(<GetActiveAbilityGroups>d__43))]
	public IEnumerable<ActiveAbilityGroup> GetActiveAbilityGroups() { }

	public float GetAttributeValue(AttributeType attributeType) { }

	public bool IsValidInBuildReleaseForSlot(DeckSlotFlags slotType) { }

	[CompilerGenerated]
	private void set_CreateUnitAbilityVisual(IntKey<AbilityPresentationElement> value) { }

	[CompilerGenerated]
	private void set_LabelSet(IReadOnlySparseSet value) { }

	public bool TryGetAttributeValue(AttributeType attributeType, out float value) { }

	private override ResourceCost Uncapped.IUnitPlacementAbility.get_ResourceCost() { }

	private override float Uncapped.IUnitPlacementAbility.get_SupplyCost() { }

	private override UnitPlacementRules Uncapped.IUnitPlacementAbility.get_UnitPlacementRules() { }

	private override IntKey<UnitType> Uncapped.IUnitPlacementAbility.get_UnitType() { }

}

