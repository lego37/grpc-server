namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SparseSetDebugView`1))]
[DefaultMember("Item")]
public class SparseSet : AbstractSparseSet
{
	[CompilerGenerated]
	private static readonly SparseSet <Empty>k__BackingField; //Field offset: 0x0
	private UInt32[] _dense; //Field offset: 0x28
	private Int32[] _sparse; //Field offset: 0x30

	public static SparseSet Empty
	{
		[CompilerGenerated]
		 get { } //Length: 83
	}

	public virtual uint Item
	{
		 get { } //Length: 43
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public virtual ReadOnlySpan<UInt32> Values
	{
		 get { } //Length: 121
	}

	private static SparseSet() { }

	public SparseSet(int maxValue) { }

	public SparseSet(int maxValue, int capacity, uint valueMask = 4294967295) { }

	protected private virtual void AddUnchecked(uint item) { }

	public static IReadOnlySparseSet EncapsulateImmutable(ReadOnlySpan<UInt32> distinctItems, uint valueMask = 4294967295) { }

	public static IReadOnlySparseSet EncapsulateImmutable(IEnumerable<UInt32> distinctItems, uint valueMask = 4294967295) { }

	public static IReadOnlySparseSet EncapsulateImmutable(RefLinqEnumerable<UInt32, Select`4<T, UInt32, PureValueDelegate`2<T, UInt32>, ArrayEnumerator`1<T>>> refLinqEnumerable, uint valueMask = 4294967295) { }

	protected private virtual void Fill_Unchecked(ReadOnlySpan<UInt32> distinctItems) { }

	[CompilerGenerated]
	public static SparseSet get_Empty() { }

	public virtual uint get_Item(int index) { }

	public virtual ReadOnlySpan<UInt32> get_Values() { }

	protected virtual LookupResult Lookup(uint item, out int index) { }

	protected private virtual void RemoveUnchecked(uint item, int index) { }

}

