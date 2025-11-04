namespace Uncapped;

[Extension]
public static class SparseDataSetExtensions
{

	[Extension]
	public static FastParallelArrayEnumerator<UInt32, T> GetFastEnumerator(SparseDataSet<T> sparseSet) { }

	[Extension]
	public static Nullable<T> TryGet(IReadOnlySparseDataSet<T> set, uint id) { }

}

