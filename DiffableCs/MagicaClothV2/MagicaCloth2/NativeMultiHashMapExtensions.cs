namespace MagicaCloth2;

[Extension]
internal static class NativeMultiHashMapExtensions
{

	[Extension]
	public static bool Contains(ref NativeParallelMultiHashMap<TKey, TValue>& map, TKey key, TValue value) { }

	[Extension]
	public static FixedList128Bytes<TValue> ToFixedList128Bytes(ref NativeParallelMultiHashMap<TKey, TValue>& map, TKey key) { }

	[Extension]
	public static FixedList512Bytes<TValue> ToFixedList512Bytes(ref NativeParallelMultiHashMap<TKey, TValue>& map, TKey key) { }

	[Extension]
	public static void UniqueAdd(ref NativeParallelMultiHashMap<TKey, TValue>& map, TKey key, TValue value) { }

}

