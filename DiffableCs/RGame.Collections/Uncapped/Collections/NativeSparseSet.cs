namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SparseSetDebugView`1))]
[DefaultMember("Item")]
public class NativeSparseSet : AbstractSparseSet, IDisposable
{
	private NativeArray<UInt32> _dense; //Field offset: 0x28
	private NativeArray<Int32> _sparse; //Field offset: 0x38

	public virtual uint Item
	{
		 get { } //Length: 11
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	internal ReadOnly<Int32> SparseArray
	{
		internal get { } //Length: 130
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public virtual ReadOnlySpan<UInt32> Values
	{
		 get { } //Length: 200
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public NativeSlice<UInt32> ValuesAsSlice
	{
		 get { } //Length: 173
	}

	public NativeSparseSet(int maxValue) { }

	public NativeSparseSet(int maxValue, int capacity, uint valueMask = 4294967295) { }

	protected private virtual void AddUnchecked(uint item) { }

	public override void Dispose() { }

	protected private virtual void Fill_Unchecked(ReadOnlySpan<UInt32> distinctItems) { }

	public virtual uint get_Item(int index) { }

	internal ReadOnly<Int32> get_SparseArray() { }

	public virtual ReadOnlySpan<UInt32> get_Values() { }

	public NativeSlice<UInt32> get_ValuesAsSlice() { }

	protected virtual LookupResult Lookup(uint item, out int index) { }

	protected private virtual void RemoveUnchecked(uint item, int index) { }

}

