namespace Uncapped.Collections;

public class UnitSelectionSet : ISet<UInt32>, ICollection<UInt32>, IEnumerable<UInt32>, IEnumerable, IReadOnlyUnitSelectionSet, IReadOnlySet<UInt32>, IReadOnlyCollection<UInt32>
{
	internal struct Enumerator : IEnumerator<UInt32>, IEnumerator, IDisposable
	{
		private IReadOnlySparseSet _setAll; //Field offset: 0x0
		private IReadOnlySparseSet _setResolvable; //Field offset: 0x8
		private int _index; //Field offset: 0x10
		private uint _currentValue; //Field offset: 0x14

		public override uint Current
		{
			 get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 219
		}

		internal Enumerator(IReadOnlySparseSet setAll, IReadOnlySparseSet setResolvable) { }

		public override void Dispose() { }

		public override uint get_Current() { }

		public override bool MoveNext() { }

		private bool MoveNextRare() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	private class LedUnitSet : ISet<UInt32>, ICollection<UInt32>, IEnumerable<UInt32>, IEnumerable, IReadOnlySet<UInt32>, IReadOnlyCollection<UInt32>
	{
		[CompilerGenerated]
		private readonly EntityIdSet <Entities>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private uint <Leader>k__BackingField; //Field offset: 0x18
		private uint _lastKnownLeaderId; //Field offset: 0x1C

		public override int Count
		{
			 get { } //Length: 26
		}

		public EntityIdSet Entities
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 3
		}

		public uint Leader
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		internal LedUnitSet() { }

		public override bool Add(uint entity) { }

		public override void Clear() { }

		public override bool Contains(uint unit) { }

		public override void CopyTo(UInt32[] array, int arrayIndex) { }

		public override void ExceptWith(IEnumerable<UInt32> other) { }

		public override int get_Count() { }

		[CompilerGenerated]
		public EntityIdSet get_Entities() { }

		public override bool get_IsReadOnly() { }

		[CompilerGenerated]
		public uint get_Leader() { }

		public Enumerator GetEnumerator() { }

		public override void IntersectWith(IEnumerable<UInt32> other) { }

		public override bool IsProperSubsetOf(IEnumerable<UInt32> other) { }

		public override bool IsProperSupersetOf(IEnumerable<UInt32> other) { }

		public override bool IsSubsetOf(IEnumerable<UInt32> other) { }

		public override bool IsSupersetOf(IEnumerable<UInt32> other) { }

		public override bool Overlaps(IEnumerable<UInt32> other) { }

		public override bool Remove(uint entity) { }

		[CompilerGenerated]
		public void set_Leader(uint value) { }

		public override bool SetEquals(IEnumerable<UInt32> other) { }

		public override void SymmetricExceptWith(IEnumerable<UInt32> other) { }

		private override void System.Collections.Generic.ICollection<System.UInt32>.Add(uint unit) { }

		private override IEnumerator<UInt32> System.Collections.Generic.IEnumerable<System.UInt32>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public override void UnionWith(IEnumerable<UInt32> other) { }

		public void UnionWith(LedUnitSet other) { }

		private void UpdateLeaderIfMissing() { }

	}

	internal struct SelectedEntitiesOfType : IEnumerable<UInt32>, IEnumerable
	{
		private UnitSelectionSet _selectionSet; //Field offset: 0x0
		private IntKey<UnitType> _unitType; //Field offset: 0x8

		public SelectedEntitiesOfType(UnitSelectionSet selectionSet, IntKey<UnitType> unitType) { }

		public SelectedEntitiesOfTypeEnumerator GetEnumerator() { }

		private override IEnumerator<UInt32> System.Collections.Generic.IEnumerable<System.UInt32>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	internal struct SelectedEntitiesOfTypeEnumerator : IEnumerator<UInt32>, IEnumerator, IDisposable
	{
		private UnitSelectionSet _selectionSet; //Field offset: 0x0
		private Enumerator _enumerator; //Field offset: 0x8
		private IntKey<UnitType> _unitType; //Field offset: 0x20
		private uint _leadUnit; //Field offset: 0x24
		private uint _current; //Field offset: 0x28
		private bool _leadIterated; //Field offset: 0x2C

		public override uint Current
		{
			 get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 72
		}

		internal SelectedEntitiesOfTypeEnumerator(UnitSelectionSet selectionSet, IntKey<UnitType> unitType) { }

		public override void Dispose() { }

		public override uint get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private bool SetCurrentAndCheck(uint entity) { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	internal struct SelectedEntitiesWithAbility : IEnumerable<UInt32>, IEnumerable
	{
		private UnitSelectionSet _selectionSet; //Field offset: 0x0
		private AbilityGroup _abilityGroup; //Field offset: 0x8

		public SelectedEntitiesWithAbility(UnitSelectionSet selectionSet, AbilityGroup abilityGroup) { }

		public SelectedEntitiesWithAbilityEnumerator GetEnumerator() { }

		private override IEnumerator<UInt32> System.Collections.Generic.IEnumerable<System.UInt32>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	internal struct SelectedEntitiesWithAbilityEnumerator : IEnumerator<UInt32>, IEnumerator, IDisposable
	{
		private UnitSelectionSet _selectionSet; //Field offset: 0x0
		private AbilityGroup _abilityGroup; //Field offset: 0x8
		private SelectedUnitTypesEnumerator _typeEnumerator; //Field offset: 0x10
		private SelectedEntitiesOfTypeEnumerator _unitEnumerator; //Field offset: 0x40
		private uint _current; //Field offset: 0x70
		private bool _typeLocked; //Field offset: 0x74

		public override uint Current
		{
			 get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 72
		}

		internal SelectedEntitiesWithAbilityEnumerator(UnitSelectionSet selectionSet, AbilityGroup abilityGroup) { }

		public override void Dispose() { }

		public override uint get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	internal struct SelectedUnitTypeAndAbilities : IEnumerable<ValueTuple`2<IntKey`1<UnitType>, UInt32>>, IEnumerable
	{
		private UnitSelectionSet _unitSelectionSet; //Field offset: 0x0
		private AbilityGroup _abilityGroup; //Field offset: 0x8

		internal SelectedUnitTypeAndAbilities(UnitSelectionSet unitSelectionSet, AbilityGroup abilityGroup) { }

		public SelectedUnitTypesAndAbilitiesEnumerator GetEnumerator() { }

		private override IEnumerator<ValueTuple`2<IntKey`1<UnitType>, UInt32>> System.Collections.Generic.IEnumerable<(Uncapped.IntKey<Uncapped.UnitType>unitType,System.UInt32abilityId)>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	internal struct SelectedUnitTypes : IEnumerable<IntKey`1<UnitType>>, IEnumerable
	{
		private UnitSelectionSet _selectionSet; //Field offset: 0x0

		public SelectedUnitTypes(UnitSelectionSet selectionSet) { }

		public SelectedUnitTypesEnumerator GetEnumerator() { }

		private override IEnumerator<IntKey`1<UnitType>> System.Collections.Generic.IEnumerable<Uncapped.IntKey<Uncapped.UnitType>>.GetEnumerator() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	internal struct SelectedUnitTypesAndAbilitiesEnumerator : IEnumerator<ValueTuple`2<IntKey`1<UnitType>, UInt32>>, IEnumerator, IDisposable
	{
		private StaticGameData _staticData; //Field offset: 0x0
		private AbilityGroup _abilityGroup; //Field offset: 0x8
		private SelectedUnitTypesEnumerator _enumerator; //Field offset: 0x10
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"unitType", "abilityId"}])]
		private ValueTuple<IntKey`1<UnitType>, UInt32> _current; //Field offset: 0x40

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"unitType", "abilityId"}])]
		public override ValueTuple<IntKey`1<UnitType>, UInt32> Current
		{
			 get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 74
		}

		internal SelectedUnitTypesAndAbilitiesEnumerator(UnitSelectionSet selectionSet, AbilityGroup abilityGroup) { }

		public override void Dispose() { }

		public override ValueTuple<IntKey`1<UnitType>, UInt32> get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	internal struct SelectedUnitTypesEnumerator : IEnumerator<IntKey`1<UnitType>>, IEnumerator, IDisposable
	{
		private UnitSelectionSet _selectionSet; //Field offset: 0x0
		private Enumerator<IntKey<UnitType>, LedUnitSet> _enumerator; //Field offset: 0x8

		public override IntKey<UnitType> Current
		{
			 get { } //Length: 78
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 236
		}

		internal SelectedUnitTypesEnumerator(UnitSelectionSet selectionSet) { }

		public override void Dispose() { }

		public override IntKey<UnitType> get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private bool _recomputeOverallLeader; //Field offset: 0x10
	private LedUnitSet _allUnits; //Field offset: 0x18
	private Dictionary<IntKey`1<UnitType>, LedUnitSet> _subsetsByType; //Field offset: 0x20
	private ComponentBuffer<UInt32> _localSpatialClusterBuffer; //Field offset: 0x28
	private ComponentLookup _localSpatialClusterLookup; //Field offset: 0x30
	private uint _backupLeader; //Field offset: 0x38
	private StaticGameData _staticGameData; //Field offset: 0x40
	private IReadOnlySimFrameCollection _simFrames; //Field offset: 0x48
	private int _typeResolvableCount; //Field offset: 0x50
	private int _lastFrameCountRecalculated; //Field offset: 0x54
	[CompilerGenerated]
	private bool <OnlyHQSelected>k__BackingField; //Field offset: 0x58

	public override int Count
	{
		 get { } //Length: 715
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public private bool OnlyHQSelected
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public UnitSelectionSet(StaticGameData staticGameData, IReadOnlySimFrameCollection simframes) { }

	[CompilerGenerated]
	private string <ToString>b__31_0(IntKey<UnitType> unitType) { }

	public override bool Add(uint entityId) { }

	private void BuildLocalSpatialClusterBuff() { }

	public uint CalculateCentermostUnit(ReadOnlySpan<UInt32> entities) { }

	public override void Clear() { }

	public override bool Contains(uint unit) { }

	public override void CopyTo(UInt32[] array, int arrayIndex) { }

	public override void ExceptWith(IEnumerable<UInt32> other) { }

	private void ExceptWith(UnitSelectionSet other) { }

	public uint FindControlGroupFocusUnit(Vector3 refPosition) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	[CompilerGenerated]
	public bool get_OnlyHQSelected() { }

	private Vector3 GetCenterPosition(ReadOnlySpan<UInt32> entities) { }

	public override Enumerator GetEnumerator() { }

	public override uint GetSelectionLeader() { }

	public override SelectedEntitiesOfType GetUnitsOfType(IntKey<UnitType> unitType) { }

	public override SelectedEntitiesWithAbility GetUnitsWithAbility(AbilityGroup abilityGroup) { }

	public override SelectedUnitTypes GetUnitTypes() { }

	public override SelectedUnitTypeAndAbilities GetUnitTypesWithAbility(AbilityGroup abilityGroup) { }

	private bool HasPosition(uint entity) { }

	private bool HasType(uint entity) { }

	private void IntersectWith(UnitSelectionSet other) { }

	public override void IntersectWith(IEnumerable<UInt32> other) { }

	public override bool IsProperSubsetOf(IEnumerable<UInt32> other) { }

	public override bool IsProperSupersetOf(IEnumerable<UInt32> other) { }

	public override bool IsSubsetOf(IEnumerable<UInt32> other) { }

	public override bool IsSupersetOf(IEnumerable<UInt32> other) { }

	private void MarkCountAsDirty() { }

	public override bool Overlaps(IEnumerable<UInt32> other) { }

	private uint PickBestLeader() { }

	public override bool Remove(uint entityId) { }

	[CompilerGenerated]
	private void set_OnlyHQSelected(bool value) { }

	public override bool SetEquals(IEnumerable<UInt32> other) { }

	public void StreamSubsetByAbilityGroup(AbilityGroup abilityGroup, UnitSelectionSet destination) { }

	public override void SymmetricExceptWith(IEnumerable<UInt32> other) { }

	private void SymmetricExceptWith(UnitSelectionSet other) { }

	private override void System.Collections.Generic.ICollection<System.UInt32>.Add(uint unitEntity) { }

	private override IEnumerator<UInt32> System.Collections.Generic.IEnumerable<System.UInt32>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

	private void UnionWith(UnitSelectionSet other) { }

	public override void UnionWith(IEnumerable<UInt32> other) { }

	private void ValidateClusterSubsets() { }

}

