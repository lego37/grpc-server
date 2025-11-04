namespace Drawing;

[Extension]
internal static class UnsafeAppendBufferCompatibility
{

	[Extension]
	public static int GetLength(ref UnsafeAppendBuffer buffer) { }

	[Extension]
	public static void SetLength(ref UnsafeAppendBuffer buffer, int value) { }

}

