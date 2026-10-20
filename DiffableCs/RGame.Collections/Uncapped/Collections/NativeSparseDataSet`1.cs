namespace Uncapped.Collections;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SparseDataSetDebugView`1))]
[DefaultMember("Item")]
public class NativeSparseDataSet : IReadOnlyNativeSparseDataSet<T>, IReadOnlySparseDataSet_Common<T>, IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable, ISparseDataSet_Common<T>, IDisposable
{
	internal struct SlowEnumerator : IEnumerator<ValueTuple`2<UInt32, T>>, IEnumerator, IDisposable
	{
		private readonly NativeSparseDataSet<T> _dataset; //Field offset: 0x0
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

		public SlowEnumerator(NativeSparseDataSet<T> dataset) { }

		public override void Dispose() { }

		public override ValueTuple<UInt32, T> get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	protected private NativeArray<T> _valuesArray; //Field offset: 0x0
	private NativeSlice<T> _valuesSlice; //Field offset: 0x0
	protected private NativeSparseSet _ids; //Field offset: 0x0
	private int _version; //Field offset: 0x0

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
		 get { } //Length: 123
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public override NativeSlice<T> Values
	{
		 get { } //Length: 11
	}

	public NativeSparseDataSet`1(NativeSparseSet idSet) { }

	public NativeSparseDataSet`1(NativeSparseSet idSet, NativeSlice<T> readOnlyValues) { }

	public NativeSparseDataSet`1(NativeSparseSet idSet, NativeArray<T> values) { }

	public override void Add(uint id, T value) { }

	public void AddUnchecked(uint id, T value) { }

	public override void Clear() { }

	public override bool Contains(uint id) { }

	public override void CopyTo(NativeArray<T> nativeArray) { }

	public override void CopyTo(T[] array) { }

	public override void Dispose() { }

	internal void Fill_Unchecked(ReadOnlySpan<UInt32> ids, NativeSlice<T> values) { }

	public override int get_Count() { }

	public ReadOnlySpan<UInt32> get_Ids() { }

	public override IReadOnlySparseSet get_IdSet() { }

	public override T get_Item(uint id) { }

	public override NativeSlice<T> get_Values() { }

	public override FastParallelArrayEnumerator<UInt32, T> GetEnumerator() { }

	public override NativeSparseSetJobData<T> MarshallForJob() { }

	public override bool Remove(uint id) { }

	public void Reslice() { }

	private override IEnumerator<ValueTuple`2<UInt32, T>> System.Collections.Generic.IEnumerable<(System.UInt32id,Tvalue)>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override Nullable<T> TryGet(uint id) { }

}

