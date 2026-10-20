namespace Uncapped.Collections;

internal sealed class SparseSetDebugView
{
	private SparseSet _sparseSet; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	public UInt32[] Items
	{
		 get { } //Length: 116
	}

	public SparseSetDebugView`1(SparseSet sparseSet) { }

	public UInt32[] get_Items() { }

}

