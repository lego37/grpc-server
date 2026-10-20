namespace Grpc.Core.Api.Utils;

[Extension]
internal static class EncodingExtensions
{

	[Extension]
	public static string GetString(Encoding encoding, Byte* source, int byteCount) { }

	[Extension]
	public static string GetString(Encoding encoding, IntPtr ptr, int len) { }

}

