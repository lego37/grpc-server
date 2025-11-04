namespace Uncapped.Collections;

public sealed class FixedCapacityArrayView
{
	private readonly FixedCapacityArray<T> _flatbufferWrapper; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	public T[] View
	{
		 get { } //Length: 227
	}

	private FixedCapacityArrayView`1(FixedCapacityArray<T> flatbufferWrapper) { }

	public T[] get_View() { }

}

