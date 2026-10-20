namespace MagicaCloth2;

[Extension]
public static class FixedList128BytesExtensions
{

	[Extension]
	public static T Dequque(ref FixedList128Bytes<T>& fixedList) { }

	[Extension]
	public static void Enqueue(ref FixedList128Bytes<T>& fixedList, T item) { }

	[Extension]
	public static bool IsCapacity(ref FixedList128Bytes<T>& fixedList) { }

	[Extension]
	public static T Pop(ref FixedList128Bytes<T>& fixedList) { }

	[Extension]
	public static void Push(ref FixedList128Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void RemoveItemAtSwapBack(ref FixedList128Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void Set(ref FixedList128Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void SetLimit(ref FixedList128Bytes<T>& fixedList, T item) { }

}

