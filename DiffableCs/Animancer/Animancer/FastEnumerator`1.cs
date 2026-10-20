namespace Animancer;

[DefaultMember("Item")]
public struct FastEnumerator : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
{
	private readonly IList<T> List; //Field offset: 0x0
	private int _Count; //Field offset: 0x0
	private int _Index; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public override T Current
	{
		 get { } //Length: 222
		 set { } //Length: 222
	}

	public int Index
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 89
	}

	public override T Item
	{
		 get { } //Length: 222
		 set { } //Length: 222
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 122
	}

	public FastEnumerator`1(IList<T> list, int count) { }

	public FastEnumerator`1(IList<T> list) { }

	public override void Add(T item) { }

	[Conditional("UNITY_ASSERTIONS")]
	private void AssertCount(int count) { }

	[Conditional("UNITY_ASSERTIONS")]
	private void AssertIndex(int index) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override T get_Current() { }

	public int get_Index() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	public FastEnumerator<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override bool MoveNext() { }

	public bool MovePrevious() { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public override void Reset() { }

	public void set_Count(int value) { }

	public void set_Current(T value) { }

	public void set_Index(int value) { }

	public override void set_Item(int index, T value) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override object System.Collections.IEnumerator.get_Current() { }

	private override void System.IDisposable.Dispose() { }

}

