namespace Grpc.Core.Internal;

internal static class WellKnownStrings
{

	private static ushort Coerce16(Byte* value) { }

	private static uint Coerce32(Byte* value) { }

	private static ulong Coerce64(Byte* value) { }

	public static string TryIdentify(IntPtr source, int length) { }

	public static string TryIdentify(Byte* source, int length) { }

}

