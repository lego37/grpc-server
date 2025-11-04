namespace MagicaCloth2;

[Extension]
public static class FixedList64BytesExtensions
{

	[Extension]
	public static T Dequque(ref FixedList64Bytes<T>& fixedList) { }

	[Extension]
	public static void Enqueue(ref FixedList64Bytes<T>& fixedList, T item) { }

	[Extension]
	public static bool IsCapacity(ref FixedList64Bytes<T>& fixedList) { }

	[Extension]
	public static T Pop(ref FixedList64Bytes<T>& fixedList) { }

	[Extension]
	public static void Push(ref FixedList64Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void RemoveItemAtSwapBack(ref FixedList64Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void Set(ref FixedList64Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void SetLimit(ref FixedList64Bytes<T>& fixedList, T item) { }

}

