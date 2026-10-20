namespace Uncapped.Collections.ComponentBuffers;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(ComponentBufferDebugView`1))]
public class ComponentBuffer : SparseDataSet<T>, IReadOnlyComponentBuffer<T>, IReadOnlySparseDataSet<T>, IReadOnlySparseDataSet_Common<T>, IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable
{

	public ComponentBuffer`1() { }

	public ComponentBuffer`1(int capacity) { }

	public ComponentBuffer`1(int capacity, int maxEntityId) { }

	public override FastParallelArrayEnumerator<UInt32, T> GetEnumerator() { }

}

