namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(PriorityQueueDebugView`2))]
public class PriorityQueue
{
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(PriorityQueueDebugView`2))]
	internal sealed class UnorderedItemsCollection : IReadOnlyCollection<ValueTuple`2<TElement, TPriority>>, IEnumerable<ValueTuple`2<TElement, TPriority>>, IEnumerable, ICollection
	{
		internal struct Enumerator : IEnumerator<ValueTuple`2<TElement, TPriority>>, IEnumerator, IDisposable
		{
			private readonly PriorityQueue<TElement, TPriority> _queue; //Field offset: 0x0
			private readonly int _version; //Field offset: 0x0
			private int _index; //Field offset: 0x0
			private ValueTuple<TElement, TPriority> _current; //Field offset: 0x0

			[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Element", "Priority"}])]
			public override ValueTuple<TElement, TPriority> Current
			{
				 get { } //Length: 5
			}

			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 60
			}

			internal Enumerator(PriorityQueue<TElement, TPriority> queue) { }

			public override void Dispose() { }

			public override ValueTuple<TElement, TPriority> get_Current() { }

			public override bool MoveNext() { }

			private bool MoveNextRare() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private override void System.Collections.IEnumerator.Reset() { }

		}

		internal readonly PriorityQueue<TElement, TPriority> _queue; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 26
		}

		private override bool System.Collections.ICollection.IsSynchronized
		{
			private get { } //Length: 3
		}

		private override object System.Collections.ICollection.SyncRoot
		{
			private get { } //Length: 4
		}

		internal UnorderedItemsCollection(PriorityQueue<TElement, TPriority> queue) { }

		public override int get_Count() { }

		public Enumerator<TElement, TPriority> GetEnumerator() { }

		private override IEnumerator<ValueTuple`2<TElement, TPriority>> System.Collections.Generic.IEnumerable<(TElementElement,TPriorityPriority)>.GetEnumerator() { }

		private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

		private override bool System.Collections.ICollection.get_IsSynchronized() { }

		private override object System.Collections.ICollection.get_SyncRoot() { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private const int Arity = 4; //Field offset: 0x0
	private const int Log2Arity = 2; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Element", "Priority"}])]
	private ValueTuple<TElement, TPriority>[] _nodes; //Field offset: 0x0
	private readonly IComparer<TPriority> _comparer; //Field offset: 0x0
	private UnorderedItemsCollection<TElement, TPriority> _unorderedItems; //Field offset: 0x0
	private int _size; //Field offset: 0x0
	private int _version; //Field offset: 0x0

	public IComparer<TPriority> Comparer
	{
		 get { } //Length: 30
	}

	public int Count
	{
		 get { } //Length: 4
	}

	public UnorderedItemsCollection<TElement, TPriority> UnorderedItems
	{
		 get { } //Length: 263
	}

	public PriorityQueue`2() { }

	public PriorityQueue`2(int initialCapacity) { }

	public PriorityQueue`2(IComparer<TPriority> comparer) { }

	public PriorityQueue`2(int initialCapacity, IComparer<TPriority> comparer) { }

	public PriorityQueue`2(IEnumerable<ValueTuple`2<TElement, TPriority>> items) { }

	public PriorityQueue`2(IEnumerable<ValueTuple`2<TElement, TPriority>> items, IComparer<TPriority> comparer) { }

	public void Clear() { }

	public TElement Dequeue() { }

	public void Enqueue(TElement element, TPriority priority) { }

	public TElement EnqueueDequeue(TElement element, TPriority priority) { }

	public void EnqueueRange(IEnumerable<ValueTuple`2<TElement, TPriority>> items) { }

	public void EnqueueRange(IEnumerable<TElement> elements, TPriority priority) { }

	public int EnsureCapacity(int capacity) { }

	public IComparer<TPriority> get_Comparer() { }

	public int get_Count() { }

	public UnorderedItemsCollection<TElement, TPriority> get_UnorderedItems() { }

	private static int GetFirstChildIndex(int index) { }

	private static int GetParentIndex(int index) { }

	private void Grow(int minCapacity) { }

	private void Heapify() { }

	private static IComparer<TPriority> InitializeComparer(IComparer<TPriority> comparer) { }

	private void MoveDownCustomComparer(ValueTuple<TElement, TPriority> node, int nodeIndex) { }

	private void MoveDownDefaultComparer(ValueTuple<TElement, TPriority> node, int nodeIndex) { }

	private void MoveUpCustomComparer(ValueTuple<TElement, TPriority> node, int nodeIndex) { }

	private void MoveUpDefaultComparer(ValueTuple<TElement, TPriority> node, int nodeIndex) { }

	public TElement Peek() { }

	private void RemoveRootNode() { }

	public void TrimExcess() { }

	public bool TryDequeue(out TElement element, out TPriority priority) { }

	public bool TryPeek(out TElement element, out TPriority priority) { }

}

