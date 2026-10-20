namespace Uncapped.Collections;

public interface IReadOnlySparseDataSet : IReadOnlySparseDataSet_Common<T>, IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable
{

	public ReadOnlySpan<T> Values
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<T> get_Values() { }

	public SlowEnumerator<T> GetEnumerator() { }

	public bool TryGetValue(uint id, out T value) { }

}

