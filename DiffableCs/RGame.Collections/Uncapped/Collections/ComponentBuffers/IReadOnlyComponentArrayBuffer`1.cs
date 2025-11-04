namespace Uncapped.Collections.ComponentBuffers;

[DefaultMember("Item")]
public interface IReadOnlyComponentArrayBuffer : IEnumerable<ValueTuple`2<UInt32, ReadOnlyMemory`1<T>>>, IEnumerable
{

	public int Count
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<UInt32> Ids
	{
		 get { } //Length: 0
	}

	public IReadOnlySparseSet IdSet
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<T> Item
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<T> Values
	{
		 get { } //Length: 0
	}

	public bool Contains(uint id) { }

	public int get_Count() { }

	public ReadOnlySpan<UInt32> get_Ids() { }

	public IReadOnlySparseSet get_IdSet() { }

	public ReadOnlySpan<T> get_Item(uint id) { }

	public ReadOnlySpan<T> get_Values() { }

}

