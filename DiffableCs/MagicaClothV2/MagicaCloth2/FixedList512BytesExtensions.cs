namespace MagicaCloth2;

[Extension]
public static class FixedList512BytesExtensions
{

	[Extension]
	public static T Dequque(ref FixedList512Bytes<T>& fixedList) { }

	[Extension]
	public static void Enqueue(ref FixedList512Bytes<T>& fixedList, T item) { }

	[Extension]
	public static bool IsCapacity(ref FixedList512Bytes<T>& fixedList) { }

	[Extension]
	public static T Pop(ref FixedList512Bytes<T>& fixedList) { }

	[Extension]
	public static void Push(ref FixedList512Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void RemoveItemAtSwapBack(ref FixedList512Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void Set(ref FixedList512Bytes<T>& fixedList, T item) { }

	[Extension]
	public static void SetLimit(ref FixedList512Bytes<T>& fixedList, T item) { }

}

