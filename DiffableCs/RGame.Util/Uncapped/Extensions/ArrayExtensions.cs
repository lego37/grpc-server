namespace Uncapped.Extensions;

[Extension]
public static class ArrayExtensions
{

	[Extension]
	public static bool ArrayEquals(T[] a1, T[] a2) { }

	[Extension]
	public static T[] RemoveFromDuplicate(T[] array, T element, out bool wasFound) { }

}

