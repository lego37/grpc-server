namespace Uncapped.Collections;

[DefaultMember("Item")]
public interface IReadOnlySparseDataSet_Common : IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable
{

	public IReadOnlySparseSet IdSet
	{
		 get { } //Length: 0
	}

	public T Item
	{
		 get { } //Length: 0
	}

	public bool Contains(uint id) { }

	public void CopyTo(T[] array) { }

	public IReadOnlySparseSet get_IdSet() { }

	public T get_Item(uint id) { }

}

