namespace MagicaCloth2;

[Extension]
public static class FixedList32BytesExtensions
{

	[Extension]
	public static T Dequque(ref FixedList32Bytes<T>& fixedList) { }

	[Extension]
	public static void Enqueue(ref FixedList32Bytes<T>& fixedList, T item) { }

	[Extension]
	public static bool IsCapacity(ref FixedList32Bytes<T>& fixedList) { }

	[Extension]
	public static T Pop(ref FixedList32Bytes<T>& fixedList) { }

	[Extension]
	public static void Push(ref FixedList32Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void RemoveItemAtSwapBack(ref FixedList32Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void Set(ref FixedList32Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void SetLimit(ref FixedList32Bytes<T>& fixedList, T item) { }

}

