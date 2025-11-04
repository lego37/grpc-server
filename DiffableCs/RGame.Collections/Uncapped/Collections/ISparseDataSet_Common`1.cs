namespace Uncapped.Collections;

public interface ISparseDataSet_Common : IReadOnlySparseDataSet_Common<T>, IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable
{

	public void Add(uint id, T value) { }

	public void Clear() { }

	public bool Remove(uint id) { }

}

