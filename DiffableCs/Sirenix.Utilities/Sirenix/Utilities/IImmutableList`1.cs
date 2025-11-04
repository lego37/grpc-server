namespace Sirenix.Utilities;

[DefaultMember("Item")]
public interface IImmutableList : IImmutableList, IList, ICollection, IEnumerable, IList<T>, ICollection<T>, IEnumerable<T>
{

	public T Item
	{
		 get { } //Length: 0
	}

	public T get_Item(int index) { }

}

