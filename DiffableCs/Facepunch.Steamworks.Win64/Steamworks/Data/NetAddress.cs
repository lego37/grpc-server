namespace Steamworks.Data;

public struct NetAddress
{
	public struct IPV4
	{
		internal ulong m_8zeros; //Field offset: 0x0
		internal ushort m_0000; //Field offset: 0x8
		internal ushort m_ffff; //Field offset: 0xA
		internal byte ip0; //Field offset: 0xC
		internal byte ip1; //Field offset: 0xD
		internal byte ip2; //Field offset: 0xE
		internal byte ip3; //Field offset: 0xF

	}

	internal IPV4 ip; //Field offset: 0x0
	internal ushort port; //Field offset: 0x10

	public IPAddress Address
	{
		 get { } //Length: 373
	}

	public static NetAddress Cleared
	{
		 get { } //Length: 135
	}

	public bool IsFakeIPv4
	{
		 get { } //Length: 370
	}

	public bool IsIPv4
	{
		 get { } //Length: 138
	}

	public bool IsIPv6AllZeros
	{
		 get { } //Length: 138
	}

	public bool IsLocalHost
	{
		 get { } //Length: 138
	}

	public ushort Port
	{
		 get { } //Length: 5
	}

	public static NetAddress AnyIp(ushort port) { }

	public static NetAddress From(IPAddress address, ushort port) { }

	public static NetAddress From(string addrStr, ushort port) { }

	public IPAddress get_Address() { }

	public static NetAddress get_Cleared() { }

	public bool get_IsFakeIPv4() { }

	public bool get_IsIPv4() { }

	public bool get_IsIPv6AllZeros() { }

	public bool get_IsLocalHost() { }

	public ushort get_Port() { }

	internal static void InternalClear(ref NetAddress self) { }

	internal static SteamNetworkingFakeIPType InternalGetFakeIPType(ref NetAddress self) { }

	internal static uint InternalGetIPv4(ref NetAddress self) { }

	internal static bool InternalIsEqualTo(ref NetAddress self, ref NetAddress x) { }

	internal static bool InternalIsFakeIP(ref NetAddress self) { }

	internal static bool InternalIsIPv4(ref NetAddress self) { }

	internal static bool InternalIsIPv6AllZeros(ref NetAddress self) { }

	internal static bool InternalIsLocalHost(ref NetAddress self) { }

	internal static bool InternalParseString(ref NetAddress self, string pszStr) { }

	internal static void InternalSetIPv4(ref NetAddress self, uint nIP, ushort nPort) { }

	internal static void InternalSetIPv6(ref NetAddress self, ref byte ipv6, ushort nPort) { }

	internal static void InternalSetIPv6LocalHost(ref NetAddress self, ushort nPort) { }

	internal static void InternalToString(ref NetAddress self, IntPtr buf, uint cbBuf, bool bWithPort) { }

	public static NetAddress LocalHost(ushort port) { }

	public virtual string ToString() { }

}

