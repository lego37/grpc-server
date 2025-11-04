namespace Uncapped.Collections.ComponentBuffers;

public interface IReadOnlyComponentBuffer : IReadOnlySparseDataSet<T>, IReadOnlySparseDataSet_Common<T>, IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable
{

	public FastParallelArrayEnumerator<UInt32, T> GetEnumerator() { }

}

