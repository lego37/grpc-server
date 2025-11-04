namespace Uncapped.Collections;

internal sealed class PriorityQueueDebugView
{
	private readonly PriorityQueue<TElement, TPriority> _queue; //Field offset: 0x0
	private readonly bool _sort; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Element", "Priority"}])]
	public ValueTuple<TElement, TPriority>[] Items
	{
		 get { } //Length: 300
	}

	public PriorityQueueDebugView`2(PriorityQueue<TElement, TPriority> queue) { }

	public PriorityQueueDebugView`2(UnorderedItemsCollection<TElement, TPriority> collection) { }

	[CompilerGenerated]
	private int <get_Items>b__5_0(ValueTuple<TElement, TPriority> i1, ValueTuple<TElement, TPriority> i2) { }

	public ValueTuple<TElement, TPriority>[] get_Items() { }

}

