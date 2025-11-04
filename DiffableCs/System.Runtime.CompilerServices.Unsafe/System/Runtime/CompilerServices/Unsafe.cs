namespace System.Runtime.CompilerServices;

public static class Unsafe
{

	[NonVersionable]
	public static T Add(ref T source, int elementOffset) { }

	[NonVersionable]
	public static T AddByteOffset(ref T source, IntPtr byteOffset) { }

	[NonVersionable]
	public static T ReadUnaligned(ref byte source) { }

	[NonVersionable]
	public static int SizeOf() { }

	[NonVersionable]
	public static void WriteUnaligned(ref byte destination, T value) { }

}

