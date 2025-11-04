namespace Uncapped.Collections;

public class IndexSetCollection
{
	public const int InvalidSetId = -1; //Field offset: 0x0
	public const int InitialSetId = 0; //Field offset: 0x0
	protected List<IReadOnlySparseSet> _indexSetStorage; //Field offset: 0x10
	protected List<List`1<Int32>> _addCache; //Field offset: 0x18
	protected List<List`1<Int32>> _removeCache; //Field offset: 0x20

	public IndexSetCollection() { }

	public int AddToSet(uint indexToAdd, int setId) { }

	public void Clear() { }

	private List<Int32> GetAddSetCache(uint indexToAdd, int setId) { }

	private int GetOrCreateSetFromIDs(HashSet<UInt32> set) { }

	private List<Int32> GetRemoveSetCache(uint indexToRemove, int setId) { }

	public IReadOnlySparseSet GetSet(int setID) { }

	public int RemoveFromSet(uint indexToRemove, int setId) { }

}

