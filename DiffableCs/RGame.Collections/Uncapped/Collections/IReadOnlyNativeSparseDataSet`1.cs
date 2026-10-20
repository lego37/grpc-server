namespace Uncapped.Collections;

public interface IReadOnlyNativeSparseDataSet : IReadOnlySparseDataSet_Common<T>, IReadOnlyCollection<ValueTuple`2<UInt32, T>>, IEnumerable<ValueTuple`2<UInt32, T>>, IEnumerable
{

	public NativeSlice<T> Values
	{
		 get { } //Length: 0
	}

	public void CopyTo(NativeArray<T> nativeArray) { }

	public NativeSlice<T> get_Values() { }

	public FastParallelArrayEnumerator<UInt32, T> GetEnumerator() { }

	public NativeSparseSetJobData<T> MarshallForJob() { }

	public Nullable<T> TryGet(uint id) { }

}

