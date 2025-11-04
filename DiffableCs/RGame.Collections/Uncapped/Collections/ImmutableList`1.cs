namespace Uncapped.Collections;

[DefaultMember("Item")]
public class ImmutableList : IReadOnlyList<T>, IEnumerable<T>, IEnumerable, IReadOnlyCollection<T>
{
	private List<T> _innerList; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 43
	}

	public override T Item
	{
		 get { } //Length: 166
	}

	public ImmutableList`1(List<T> innerList) { }

	public bool Contains(T item) { }

	public override int get_Count() { }

	public override T get_Item(int index) { }

	public Enumerator<T> GetEnumerator() { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

