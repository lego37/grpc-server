namespace Grpc.Core.Internal;

internal static class MarshalUtils
{
	private static readonly Encoding EncodingUTF8; //Field offset: 0x0

	private static MarshalUtils() { }

	public static int GetByteCountUTF8(string str) { }

	public static int GetBytesUTF8(string str, Byte* destination, int destinationLength) { }

	public static int GetMaxByteCountUTF8(string str) { }

	public static string PtrToStringUTF8(IntPtr ptr, int len) { }

}

