namespace Uncapped.Collections;

internal sealed class UnitSetDebugView
{
	private readonly IReadOnlyUnitSet _unitset; //Field offset: 0x10

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	public Unit[] View
	{
		 get { } //Length: 179
	}

	public UnitSetDebugView(IReadOnlyUnitSet unitset) { }

	public Unit[] get_View() { }

}

