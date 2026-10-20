namespace Doozy.Runtime.Common;

public interface IListDatabase
{

	public void Add(TKey key) { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public bool ContainsValue(TKey key, TValue value) { }

	public bool ContainsValue(TValue value) { }

	public int CountKeys() { }

	public int CountValues(TKey key) { }

	public List<TKey> GetKeys() { }

	public List<TValue> GetValues(TKey key) { }

	public void Remove(TKey key) { }

	public void Remove(TKey key, TValue value, bool deleteEmptyKey = true) { }

	public void Remove(TValue value, bool deleteEmptyKey = true) { }

	public void Validate(bool deleteEmptyKeys = true) { }

}

