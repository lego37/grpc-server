namespace UltEvents;

public static class ArrayCache
{
	[ThreadStatic]
	private static T[][] _Arrays; //Field offset: 0xFFFFFFFF

	public static T[] GetTempArray(int length) { }

}

