namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SparseSetDebugView`1))]
[DefaultMember("Item")]
public abstract class AbstractSparseSet : IReadOnlySparseSet, IReadOnlySet<UInt32>, IReadOnlyCollection<UInt32>, IEnumerable<UInt32>, IEnumerable, ISet<UInt32>, ICollection<UInt32>
{
	public class BitHelper
	{
		private const byte MarkedBitFlag = 1; //Field offset: 0x0
		private const byte IntSize = 32; //Field offset: 0x0
		private int _length; //Field offset: 0x10
		private Int32[] _array; //Field offset: 0x18

		internal BitHelper(Int32[] bitArray, int length) { }

		internal bool IsMarked(int bitPosition) { }

		internal void MarkBit(int bitPosition) { }

		internal static int ToIntArrayLength(int n) { }

	}

	internal struct Enumerator : IEnumerator<UInt32>, IEnumerator, IDisposable
	{
		private AbstractSparseSet _sparseSet; //Field offset: 0x0
		private int _index; //Field offset: 0x8
		private uint _currentValue; //Field offset: 0xC
		private int _version; //Field offset: 0x10

		public override uint Current
		{
			 get { } //Length: 4
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 174
		}

		internal Enumerator(AbstractSparseSet sparseSet) { }

		public override void Dispose() { }

		public override uint get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	internal enum LookupResult
	{
		IndexUnused = 0,
		ValueExceedsMax = 1,
		ValuesDiffer = 2,
		ValueExists = 3,
	}

	internal const string InvalidOperation_EnumFailedVersion = "Collection was modified; enumeration operation may not execute"; //Field offset: 0x0
	internal const string InvalidOperation_EnumOpCantHappen = "Enumeration has either not started or has already finished"; //Field offset: 0x0
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Capacity>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <MaxValue>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly uint <ValueMask>k__BackingField; //Field offset: 0x1C
	protected int _version; //Field offset: 0x20

	public private override int Capacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override int Count
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		 set { } //Length: 876
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 3
	}

	public abstract uint Item
	{
		 get { } //Length: 0
	}

	public private override int MaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override bool UsesValueMasking
	{
		 get { } //Length: 8
	}

	public override uint ValueMask
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public abstract ReadOnlySpan<UInt32> Values
	{
		 get { } //Length: 0
	}

	protected AbstractSparseSet(int maxValue, int capacity, uint valueMask = 4294967295) { }

	protected AbstractSparseSet(int maxValue) { }

	public override bool Add(uint item) { }

	public bool Add(uint item, out int index) { }

	protected private abstract void AddUnchecked(uint item) { }

	private ValueTuple<Int32, Int32> CheckUniqueAndMissingElements(IEnumerable<UInt32> other, bool returnIfAnyMissing) { }

	private ValueTuple<Int32, Int32> CheckUniqueAndMissingElements(IReadOnlySparseSet other, bool returnIfAnyMissing, BitHelper bitHelper) { }

	public override void Clear() { }

	public override bool Contains(uint item) { }

	private bool ContainsAllElements(IEnumerable<UInt32> other) { }

	private bool ContainsAllElements(IReadOnlySparseSet other) { }

	public override void CopyTo(UInt32[] array, int arrayIndex) { }

	public override void ExceptWith(IEnumerable<UInt32> other) { }

	public void ExceptWith(IReadOnlySparseSet other) { }

	public void Fill(ReadOnlySpan<UInt32> items) { }

	public void Fill(IEnumerable<UInt32> items) { }

	public void Fill(ISet<UInt32> items) { }

	internal void Fill_Unchecked(IEnumerable<UInt32> distinctItems) { }

	protected private abstract void Fill_Unchecked(ReadOnlySpan<UInt32> distinctItems) { }

	[CompilerGenerated]
	public override int get_Capacity() { }

	[CompilerGenerated]
	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public abstract uint get_Item(int index) { }

	[CompilerGenerated]
	public override int get_MaxValue() { }

	public override bool get_UsesValueMasking() { }

	[CompilerGenerated]
	public override uint get_ValueMask() { }

	public abstract ReadOnlySpan<UInt32> get_Values() { }

	public override Enumerator GetEnumerator() { }

	public override int GetIndex(uint item) { }

	public override void IntersectWith(IEnumerable<UInt32> other) { }

	private void IntersectWith(IReadOnlySparseSet other) { }

	public override bool IsProperSubsetOf(IEnumerable<UInt32> other) { }

	public override bool IsProperSupersetOf(IEnumerable<UInt32> other) { }

	public override bool IsSubsetOf(IEnumerable<UInt32> other) { }

	private bool IsSubsetOfOtherSet(ISet<UInt32> other) { }

	public override bool IsSupersetOf(IEnumerable<UInt32> other) { }

	protected abstract LookupResult Lookup(uint item, out int index) { }

	private bool Overlaps(IReadOnlySparseSet other) { }

	public override bool Overlaps(IEnumerable<UInt32> other) { }

	public bool Remove(uint item, out int index) { }

	public override bool Remove(uint item) { }

	protected private abstract void RemoveUnchecked(uint item, int index) { }

	[CompilerGenerated]
	private void set_Capacity(int value) { }

	[CompilerGenerated]
	protected void set_Count(int value) { }

	[CompilerGenerated]
	private void set_MaxValue(int value) { }

	public override bool SetEquals(IEnumerable<UInt32> other) { }

	public override void SymmetricExceptWith(IEnumerable<UInt32> other) { }

	private void SymmetricExceptWithSet(IEnumerable<UInt32> otherSet) { }

	private void SymmetricExceptWithSet(IReadOnlySparseSet otherSet) { }

	private override void System.Collections.Generic.ICollection<System.UInt32>.Add(uint item) { }

	private override IEnumerator<UInt32> System.Collections.Generic.IEnumerable<System.UInt32>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryFindIndex(uint item, out int index) { }

	public override void UnionWith(IEnumerable<UInt32> other) { }

	public void UnionWith(IReadOnlySparseSet other) { }

}

