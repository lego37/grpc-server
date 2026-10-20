namespace Steamworks.Data;

internal struct SteamIPAddress
{
	public uint Ip4Address; //Field offset: 0x0
	internal SteamIPType Type; //Field offset: 0x10

	internal static bool InternalIsSet(ref SteamIPAddress self) { }

	public static IPAddress op_Implicit(SteamIPAddress value) { }

}

