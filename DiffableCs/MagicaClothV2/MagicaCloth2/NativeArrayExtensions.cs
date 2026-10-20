namespace MagicaCloth2;

[Extension]
internal static class NativeArrayExtensions
{

	[Extension]
	public static void DisposeSafe(ref NativeArray<T>& array) { }

	[Extension]
	public static void Resize(ref NativeArray<T>& array, int size, Allocator allocator = 4, NativeArrayOptions options = 1) { }

}

