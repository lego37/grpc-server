namespace Uncapped.Collections.ComponentBuffers;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ComponentArrayBufferDebugView`1))]
[DefaultMember("Item")]
public class ComponentArrayBuffer : IReadOnlyComponentArrayBuffer<T>, IEnumerable<ValueTuple`2<UInt32, ReadOnlyMemory`1<T>>>, IEnumerable
{
	internal struct Enumerator : IEnumerator<ValueTuple`2<UInt32, ReadOnlyMemory`1<T>>>, IEnumerator, IDisposable
	{
		private readonly ComponentArrayBuffer<T> _componentArrayBuffer; //Field offset: 0x0
		private int _version; //Field offset: 0x0
		private int _index; //Field offset: 0x0
		private ValueTuple<UInt32, ReadOnlyMemory`1<T>> _currentValue; //Field offset: 0x0

		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "values"}])]
		public override ValueTuple<UInt32, ReadOnlyMemory`1<T>> Current
		{
			 get { } //Length: 21
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 302
		}

		internal Enumerator(ComponentArrayBuffer<T> componentArrayBuffer) { }

		public override void Dispose() { }

		public override ValueTuple<UInt32, ReadOnlyMemory`1<T>> get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	internal ComponentBuffer<Range> _rangeBuffer; //Field offset: 0x0
	internal FixedCapacityArray<T> _allComponentValues; //Field offset: 0x0
	private int _version; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 74
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public override ReadOnlySpan<UInt32> Ids
	{
		 get { } //Length: 116
	}

	public override IReadOnlySparseSet IdSet
	{
		 get { } //Length: 66
	}

	public override ReadOnlySpan<T> Item
	{
		 get { } //Length: 619
	}

	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	public override ReadOnlySpan<T> Values
	{
		 get { } //Length: 241
	}

	internal int Version
	{
		internal get { } //Length: 4
	}

	public ComponentArrayBuffer`1() { }

	public ComponentArrayBuffer`1(int capacity) { }

	public ComponentArrayBuffer`1(int rangeCapacity, int allComponentValuesCapacity) { }

	public int AddValuesAndMapRange(uint id, IEnumerable<T> values) { }

	public void Clear() { }

	public override bool Contains(uint id) { }

	internal void CopyComponentValues(ReadOnlySpan<T> allComponentValues) { }

	public override int get_Count() { }

	public override ReadOnlySpan<UInt32> get_Ids() { }

	public override IReadOnlySparseSet get_IdSet() { }

	public override ReadOnlySpan<T> get_Item(uint id) { }

	public override ReadOnlySpan<T> get_Values() { }

	internal int get_Version() { }

	public Enumerator<T> GetEnumerator() { }

	public void MapRange(uint id, Range range) { }

	public bool Remove(uint id, bool removeComponentValues) { }

	private override IEnumerator<ValueTuple`2<UInt32, ReadOnlyMemory`1<T>>> System.Collections.Generic.IEnumerable<(System.UInt32id,System.ReadOnlyMemory<T>values)>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(uint id, out ReadOnlySpan<T>& value) { }

}

