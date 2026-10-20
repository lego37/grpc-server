namespace Steamworks;

[Extension]
public static class Utility
{
	private static readonly Byte[] readBuffer; //Field offset: 0x0

	private static Utility() { }

	public static string FormatPrice(string currency, double price) { }

	public static IPAddress Int32ToIp(uint ipAddress) { }

	[Extension]
	public static uint IpToInt32(IPAddress ipAddress) { }

	[Extension]
	public static string ReadNullTerminatedUTF8String(BinaryReader br) { }

	internal static uint Swap(uint x) { }

	[Extension]
	internal static T ToType(IntPtr ptr) { }

	[Extension]
	internal static object ToType(IntPtr ptr, Type t) { }

}

