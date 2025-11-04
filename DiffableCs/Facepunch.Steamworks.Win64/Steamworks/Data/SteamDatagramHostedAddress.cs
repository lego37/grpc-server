namespace Steamworks.Data;

internal struct SteamDatagramHostedAddress
{
	internal int CbSize; //Field offset: 0x0
	internal Byte[] Data; //Field offset: 0x8

	internal string DataUTF8() { }

	internal static void InternalClear(ref SteamDatagramHostedAddress self) { }

	internal static SteamNetworkingPOPID InternalGetPopID(ref SteamDatagramHostedAddress self) { }

	internal static void InternalSetDevAddress(ref SteamDatagramHostedAddress self, uint nIP, ushort nPort, SteamNetworkingPOPID popid) { }

}

