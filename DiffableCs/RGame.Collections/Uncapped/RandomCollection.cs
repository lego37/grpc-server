namespace Uncapped;

public class RandomCollection
{
	private int _totalWeight; //Field offset: 0x10
	private int _itemsUsedCount; //Field offset: 0x14
	private int _nextShuffleIndex; //Field offset: 0x18
	private Int32[] _items; //Field offset: 0x20
	private Int32[] _itemWeights; //Field offset: 0x28
	private Int32[] _lastUsedIndexes; //Field offset: 0x30
	private int _dontRepeatLastNItems; //Field offset: 0x38
	private RandomStyle _defaultRandomStyle; //Field offset: 0x3C

	public RandomCollection(IList collection, ref Int32[] weights, int dontRepeatLastNItems, RandomStyle randomStyle, string name) { }

	private int GetIndexByWeight(int weight) { }

	public int GetLength() { }

	public int GetNextItem(RandomStyle randomStyle) { }

	private int GetNextItemRandomNoRepeat() { }

	private int GetNextItemRandomWeighted(bool noRepeats) { }

	private int GetNextItemSequential() { }

	private int GetNextItemShuffle() { }

	private bool HasIndexBeenUsedRecently(int index) { }

	private void ShuffleAndReset() { }

	private void UpdateLastUsedItem(int index) { }

}

