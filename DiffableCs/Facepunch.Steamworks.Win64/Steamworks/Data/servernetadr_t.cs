namespace Steamworks.Data;

internal struct servernetadr_t
{
	internal ushort ConnectionPort; //Field offset: 0x0
	internal ushort QueryPort; //Field offset: 0x2
	internal uint IP; //Field offset: 0x4

	internal static void InternalAssign(ref servernetadr_t self, ref servernetadr_t that) { }

	internal static void InternalConstruct(ref servernetadr_t self) { }

	internal static Utf8StringPointer InternalGetConnectionAddressString(ref servernetadr_t self) { }

	internal static ushort InternalGetConnectionPort(ref servernetadr_t self) { }

	internal static uint InternalGetIP(ref servernetadr_t self) { }

	internal static Utf8StringPointer InternalGetQueryAddressString(ref servernetadr_t self) { }

	internal static ushort InternalGetQueryPort(ref servernetadr_t self) { }

	internal static void InternalInit(ref servernetadr_t self, uint ip, ushort usQueryPort, ushort usConnectionPort) { }

	internal static bool InternalIsLessThan(ref servernetadr_t self, ref servernetadr_t netadr) { }

	internal static void InternalSetConnectionPort(ref servernetadr_t self, ushort usPort) { }

	internal static void InternalSetIP(ref servernetadr_t self, uint unIP) { }

	internal static void InternalSetQueryPort(ref servernetadr_t self, ushort usPort) { }

}

