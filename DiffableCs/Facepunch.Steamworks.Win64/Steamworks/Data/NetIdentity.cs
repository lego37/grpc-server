namespace Steamworks.Data;

public struct NetIdentity
{
	public enum IdentityType
	{
		Invalid = 0,
		IPAddress = 1,
		GenericString = 2,
		GenericBytes = 3,
		SteamID = 16,
	}

	internal IdentityType type; //Field offset: 0x0
	internal int size; //Field offset: 0x4
	internal ulong steamid; //Field offset: 0x8
	internal NetAddress netaddress; //Field offset: 0x8

	public NetAddress Address
	{
		 get { } //Length: 626
	}

	public bool IsIpAddress
	{
		 get { } //Length: 7
	}

	public bool IsLocalHost
	{
		 get { } //Length: 179
	}

	public bool IsSteamId
	{
		 get { } //Length: 7
	}

	public static NetIdentity LocalHost
	{
		 get { } //Length: 166
	}

	public SteamId SteamId
	{
		 get { } //Length: 222
	}

	public NetAddress get_Address() { }

	public bool get_IsIpAddress() { }

	public bool get_IsLocalHost() { }

	public bool get_IsSteamId() { }

	public static NetIdentity get_LocalHost() { }

	public SteamId get_SteamId() { }

	internal static void InternalClear(ref NetIdentity self) { }

	internal static SteamNetworkingFakeIPType InternalGetFakeIPType(ref NetIdentity self) { }

	internal static byte InternalGetGenericBytes(ref NetIdentity self, ref int cbLen) { }

	internal static Utf8StringPointer InternalGetGenericString(ref NetIdentity self) { }

	internal static IntPtr InternalGetIPAddr(ref NetIdentity self) { }

	internal static uint InternalGetIPv4(ref NetIdentity self) { }

	internal static ulong InternalGetPSNID(ref NetIdentity self) { }

	internal static ulong InternalGetStadiaID(ref NetIdentity self) { }

	internal static SteamId InternalGetSteamID(ref NetIdentity self) { }

	internal static ulong InternalGetSteamID64(ref NetIdentity self) { }

	internal static Utf8StringPointer InternalGetXboxPairwiseID(ref NetIdentity self) { }

	internal static bool InternalIsEqualTo(ref NetIdentity self, ref NetIdentity x) { }

	internal static bool InternalIsFakeIP(ref NetIdentity self) { }

	internal static bool InternalIsInvalid(ref NetIdentity self) { }

	internal static bool InternalIsLocalHost(ref NetIdentity self) { }

	internal static bool InternalParseString(ref NetIdentity self, string pszStr) { }

	internal static bool InternalSetGenericBytes(ref NetIdentity self, IntPtr data, uint cbLen) { }

	internal static bool InternalSetGenericString(ref NetIdentity self, string pszString) { }

	internal static void InternalSetIPAddr(ref NetIdentity self, ref NetAddress addr) { }

	internal static void InternalSetIPv4Addr(ref NetIdentity self, uint nIPv4, ushort nPort) { }

	internal static void InternalSetLocalHost(ref NetIdentity self) { }

	internal static void InternalSetPSNID(ref NetIdentity self, ulong id) { }

	internal static void InternalSetStadiaID(ref NetIdentity self, ulong id) { }

	internal static void InternalSetSteamID(ref NetIdentity self, SteamId steamID) { }

	internal static void InternalSetSteamID64(ref NetIdentity self, ulong steamID) { }

	internal static bool InternalSetXboxPairwiseID(ref NetIdentity self, string pszString) { }

	internal static void InternalToString(ref NetIdentity self, IntPtr buf, uint cbBuf) { }

	public static NetIdentity op_Implicit(SteamId value) { }

	public static NetIdentity op_Implicit(NetAddress address) { }

	public static SteamId op_Implicit(NetIdentity value) { }

	public virtual string ToString() { }

}

