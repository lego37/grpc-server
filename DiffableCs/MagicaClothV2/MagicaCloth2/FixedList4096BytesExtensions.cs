namespace MagicaCloth2;

[Extension]
public static class FixedList4096BytesExtensions
{

	[Extension]
	public static T Dequque(ref FixedList4096Bytes<T>& fixedList) { }

	[Extension]
	public static void Enqueue(ref FixedList4096Bytes<T>& fixedList, T item) { }

	[Extension]
	public static bool IsCapacity(ref FixedList4096Bytes<T>& fixedList) { }

	[Extension]
	public static T Pop(ref FixedList4096Bytes<T>& fixedList) { }

	[Extension]
	public static void Push(ref FixedList4096Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void RemoveItemAtSwapBack(ref FixedList4096Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void Set(ref FixedList4096Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void SetLimit(ref FixedList4096Bytes<T>& fixedList, T item) { }

}

