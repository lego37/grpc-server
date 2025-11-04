namespace Uncapped.Collections;

[DefaultMember("Item")]
public class OrderedDictionary : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
{
	private sealed class KeysCollection : ICollection<TKey>, IEnumerable<TKey>, IEnumerable
	{
		private struct Enumerator : IEnumerator<TKey>, IEnumerator, IDisposable
		{
			private IEnumerator<KeyValuePair`2<TKey, TValue>> _inner; //Field offset: 0x0

			public override TKey Current
			{
				 get { } //Length: 440
			}

			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 250
			}

			public Enumerator(OrderedDictionary<TKey, TValue> outer) { }

			public override TKey get_Current() { }

			public override bool MoveNext() { }

			public override void Reset() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private override void System.IDisposable.Dispose() { }

		}

		private OrderedDictionary<TKey, TValue> _outer; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 43
		}

		private override bool System.Collections.Generic.ICollection<TKey>.IsReadOnly
		{
			private get { } //Length: 3
		}

		public KeysCollection(OrderedDictionary<TKey, TValue> outer) { }

		public override bool Contains(TKey key) { }

		public override void CopyTo(TKey[] array, int index) { }

		public override int get_Count() { }

		public override IEnumerator<TKey> GetEnumerator() { }

		private override void System.Collections.Generic.ICollection<TKey>.Add(TKey key) { }

		private override void System.Collections.Generic.ICollection<TKey>.Clear() { }

		private override bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly() { }

		private override bool System.Collections.Generic.ICollection<TKey>.Remove(TKey key) { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private sealed class ValuesCollection : ICollection<TValue>, IEnumerable<TValue>, IEnumerable
	{
		private struct Enumerator : IEnumerator<TValue>, IEnumerator, IDisposable
		{
			private IEnumerator<KeyValuePair`2<TKey, TValue>> _inner; //Field offset: 0x0

			public override TValue Current
			{
				 get { } //Length: 440
			}

			private override object System.Collections.IEnumerator.Current
			{
				private get { } //Length: 250
			}

			public Enumerator(OrderedDictionary<TKey, TValue> outer) { }

			public override TValue get_Current() { }

			public override bool MoveNext() { }

			public override void Reset() { }

			private override object System.Collections.IEnumerator.get_Current() { }

			private override void System.IDisposable.Dispose() { }

		}

		private OrderedDictionary<TKey, TValue> _outer; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 43
		}

		private override bool System.Collections.Generic.ICollection<TValue>.IsReadOnly
		{
			private get { } //Length: 3
		}

		public ValuesCollection(OrderedDictionary<TKey, TValue> outer) { }

		public override bool Contains(TValue value) { }

		public override void CopyTo(TValue[] array, int index) { }

		public override int get_Count() { }

		public override IEnumerator<TValue> GetEnumerator() { }

		private override void System.Collections.Generic.ICollection<TValue>.Add(TValue value) { }

		private override void System.Collections.Generic.ICollection<TValue>.Clear() { }

		private override bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly() { }

		private override bool System.Collections.Generic.ICollection<TValue>.Remove(TValue value) { }

		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private List<KeyValuePair`2<TKey, TValue>> _innerList; //Field offset: 0x0
	private Dictionary<TKey, TValue> _innerDictionary; //Field offset: 0x0
	private IEqualityComparer<TKey> _comparer; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 46
	}

	public override TValue Item
	{
		 get { } //Length: 299
		 set { } //Length: 2100
	}

	public override ICollection<TKey> Keys
	{
		 get { } //Length: 116
	}

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly
	{
		private get { } //Length: 3
	}

	public override ICollection<TValue> Values
	{
		 get { } //Length: 116
	}

	public OrderedDictionary`2(int capacity, IEqualityComparer<TKey> comparer) { }

	public OrderedDictionary`2(IEnumerable<KeyValuePair`2<TKey, TValue>> collection, IEqualityComparer<TKey> comparer) { }

	public OrderedDictionary`2(int capacity) { }

	public OrderedDictionary`2(IEnumerable<KeyValuePair`2<TKey, TValue>> collection) { }

	public OrderedDictionary`2(IEqualityComparer<TKey> comparer) { }

	public OrderedDictionary`2() { }

	public override void Add(TKey key, TValue value) { }

	private void AddValues(IEnumerable<KeyValuePair`2<TKey, TValue>> collection) { }

	public override void Clear() { }

	public override bool ContainsKey(TKey key) { }

	public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override TValue get_Item(TKey key) { }

	public override ICollection<TKey> get_Keys() { }

	public override ICollection<TValue> get_Values() { }

	public TValue GetAt(int index) { }

	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	public void Insert(int index, TKey key, TValue value) { }

	public override bool Remove(TKey key) { }

	public override void set_Item(TKey key, TValue value) { }

	public void SetAt(int index, TValue value) { }

	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(KeyValuePair<TKey, TValue> item) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(KeyValuePair<TKey, TValue> item) { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly() { }

	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(KeyValuePair<TKey, TValue> item) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TKey key, out TValue value) { }

}

