namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(UnitSetDebugView))]
[DefaultMember("Item")]
public class UnitSet : ISet<Unit>, ICollection<Unit>, IEnumerable<Unit>, IEnumerable, IReadOnlyUnitSet, IReadOnlySet<Unit>, IReadOnlyCollection<Unit>, IReadOnlyList<Unit>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Unit, UInt32> <>9__31_0; //Field offset: 0x8
		public static Func<Unit, UInt32> <>9__33_0; //Field offset: 0x10
		public static Func<Unit, UInt32> <>9__35_0; //Field offset: 0x18
		public static Func<Unit, UInt32> <>9__37_0; //Field offset: 0x20
		public static Func<Unit, UInt32> <>9__39_0; //Field offset: 0x28
		public static Func<Unit, UInt32> <>9__41_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal uint <IsProperSubsetOf>b__31_0(Unit unit) { }

		internal uint <IsProperSupersetOf>b__33_0(Unit unit) { }

		internal uint <IsSubsetOf>b__35_0(Unit unit) { }

		internal uint <IsSupersetOf>b__37_0(Unit unit) { }

		internal uint <Overlaps>b__39_0(Unit unit) { }

		internal uint <SetEquals>b__41_0(Unit unit) { }

	}

	internal struct Enumerator : IEnumerator<Unit>, IEnumerator, IDisposable
	{
		internal const string InvalidOperation_EnumFailedVersion = "Collection was modified; enumeration operation may not execute"; //Field offset: 0x0
		internal const string InvalidOperation_EnumOpCantHappen = "Enumeration has either not started or has already finished"; //Field offset: 0x0
		private UnitSet _unitSet; //Field offset: 0x0
		private int _version; //Field offset: 0x8
		private int _index; //Field offset: 0xC
		private Unit _currentValue; //Field offset: 0x10

		public override Unit Current
		{
			 get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 136
		}

		internal Enumerator(UnitSet units) { }

		public override void Dispose() { }

		public override Unit get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	private Unit[] _units; //Field offset: 0x10
	private EntityIdSet _entityIds; //Field offset: 0x18
	private int _version; //Field offset: 0x20

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public override ReadOnlySpan<Unit> AsSpan
	{
		 get { } //Length: 246
	}

	public override int Count
	{
		 get { } //Length: 26
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public override ReadOnlySpan<UInt32> EntityIds
	{
		 get { } //Length: 62
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public override IReadOnlySet<UInt32> EntitySet
	{
		 get { } //Length: 5
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public override Unit Item
	{
		 get { } //Length: 61
	}

	private override Unit System.Collections.Generic.IReadOnlyList<Uncapped.Unit>.Item
	{
		private get { } //Length: 43
	}

	public UnitSet() { }

	public UnitSet(int capacity) { }

	public override bool Add(Unit unit) { }

	public override void Clear() { }

	public override bool Contains(uint entityId) { }

	public override bool Contains(Unit unit) { }

	public override void ExceptWith(IEnumerable<Unit> other) { }

	public void ExceptWith(UnitSet other) { }

	public override ReadOnlySpan<Unit> get_AsSpan() { }

	public override int get_Count() { }

	public override ReadOnlySpan<UInt32> get_EntityIds() { }

	public override IReadOnlySet<UInt32> get_EntitySet() { }

	public override bool get_IsReadOnly() { }

	public override Unit get_Item(uint entityId) { }

	public override Enumerator GetEnumerator() { }

	public override void IntersectWith(IEnumerable<Unit> other) { }

	public bool IsProperSubsetOf(UnitSet other) { }

	public override bool IsProperSubsetOf(IEnumerable<Unit> other) { }

	public override bool IsProperSupersetOf(IEnumerable<Unit> other) { }

	public bool IsProperSupersetOf(UnitSet other) { }

	public bool IsSubsetOf(UnitSet otherSet) { }

	public override bool IsSubsetOf(IEnumerable<Unit> other) { }

	public bool IsSupersetOf(UnitSet otherSet) { }

	public override bool IsSupersetOf(IEnumerable<Unit> other) { }

	public bool Overlaps(UnitSet otherSet) { }

	public override bool Overlaps(IEnumerable<Unit> other) { }

	public bool Remove(uint entityId) { }

	public override bool Remove(Unit unit) { }

	public bool SetEquals(UnitSet otherSet) { }

	public override bool SetEquals(IEnumerable<Unit> other) { }

	public override void SymmetricExceptWith(IEnumerable<Unit> other) { }

	private void SymmetricExceptWithSet(IEnumerable<Unit> otherSet) { }

	private override void System.Collections.Generic.ICollection<Uncapped.Unit>.Add(Unit unit) { }

	private override void System.Collections.Generic.ICollection<Uncapped.Unit>.CopyTo(Unit[] array, int arrayIndex) { }

	private override IEnumerator<Unit> System.Collections.Generic.IEnumerable<Uncapped.Unit>.GetEnumerator() { }

	private override Unit System.Collections.Generic.IReadOnlyList<Uncapped.Unit>.get_Item(int index) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGet(uint entityId, out Unit unit) { }

	public override void UnionWith(IEnumerable<Unit> other) { }

}

