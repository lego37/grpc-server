namespace Steamworks.Data;

internal struct SteamDatagramGameCoordinatorServerLogin
{
	internal NetIdentity Dentity; //Field offset: 0x0
	internal SteamDatagramHostedAddress Outing; //Field offset: 0x88
	internal AppId AppID; //Field offset: 0x98
	internal uint Time; //Field offset: 0x9C
	internal int CbAppData; //Field offset: 0xA0
	internal Byte[] AppData; //Field offset: 0xA8

	internal string AppDataUTF8() { }

}

