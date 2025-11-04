namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SparseDataSetDebugView`1))]
[DefaultMember("Item")]
public class SparseDataSet : IReadOnlySparseDataSet<T>, IReadOnlySparseDataSet_Common<T>, IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable, ISparseDataSet_Common<T>
{
	internal struct SlowEnumerator : IEnumerator<ValueTuple`2<UInt32, T>>, IEnumerator, IDisposable
	{
		private readonly SparseDataSet<T> _dataset; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private ValueTuple<UInt32, T> _currentValue; //Field offset: 0x0

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "value"}])]
		public override ValueTuple<UInt32, T> Current
		{
			 get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 245
		}

		public SlowEnumerator(SparseDataSet<T> dataset) { }

		public override void Dispose() { }

		public override ValueTuple<UInt32, T> get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	protected private T[] _values; //Field offset: 0x0
	protected private SparseSet _ids; //Field offset: 0x0
	private int _version; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 26
	}

	public override int Count
	{
		 get { } //Length: 26
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public ReadOnlySpan<UInt32> Ids
	{
		 get { } //Length: 62
	}

	public override IReadOnlySparseSet IdSet
	{
		 get { } //Length: 5
	}

	public override T Item
	{
		 get { } //Length: 60
		 set { } //Length: 208
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public override ReadOnlySpan<T> Values
	{
		 get { } //Length: 205
	}

	public SparseDataSet`1(SparseSet idSet) { }

	public SparseDataSet`1(int maxValue) { }

	public SparseDataSet`1(int maxValue, int capacity) { }

	public SparseDataSet`1(int maxValue, int capacity, uint valueMask) { }

	public override void Add(uint id, T value) { }

	internal void AddUnchecked(uint id, T value) { }

	public override void Clear() { }

	public override bool Contains(uint id) { }

	public override void CopyTo(T[] array) { }

	public void Fill(IEnumerable<ValueTuple`2<UInt32, T>> entries) { }

	public void Fill(ISet<ValueTuple`2<UInt32, T>> entries) { }

	public void Fill(IDictionary<UInt32, T> dictionary) { }

	internal void Fill_Unchecked(IEnumerable<ValueTuple`2<UInt32, T>> entries) { }

	internal void Fill_Unchecked(ReadOnlySpan<UInt32> ids, ReadOnlySpan<T> values) { }

	public int get_Capacity() { }

	public override int get_Count() { }

	public ReadOnlySpan<UInt32> get_Ids() { }

	public override IReadOnlySparseSet get_IdSet() { }

	public override T get_Item(uint id) { }

	public override ReadOnlySpan<T> get_Values() { }

	public override SlowEnumerator<T> GetEnumerator() { }

	public override bool Remove(uint id) { }

	public void set_Item(uint id, T value) { }

	private override IEnumerator<ValueTuple`2<UInt32, T>> System.Collections.Generic.IEnumerable<(System.UInt32id,Tvalue)>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(uint id, out T value) { }

}

