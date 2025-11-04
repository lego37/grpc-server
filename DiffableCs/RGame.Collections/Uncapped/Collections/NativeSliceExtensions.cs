namespace Uncapped.Collections;

[Extension]
public static class NativeSliceExtensions
{

	[Extension]
	public static void CopyFrom(NativeSlice<T> dst, NativeArray<T> src, int length) { }

	[Extension]
	public static void CopyTo(NativeSlice<T> src, NativeArray<T> dst, int length) { }

}

