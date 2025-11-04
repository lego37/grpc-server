namespace Uncapped.Collections;

internal sealed class SparseDataSetDebugView
{
	private readonly IReadOnlySparseDataSet<T> _dataset; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::Collapsed (2))]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "value"}])]
	public ValueTuple<UInt32, T>[] Simple_View
	{
		 get { } //Length: 25
	}

	public SparseDataSetDebugView`1(IReadOnlySparseDataSet<T> dataSet) { }

	public ValueTuple<UInt32, T>[] get_Simple_View() { }

}

