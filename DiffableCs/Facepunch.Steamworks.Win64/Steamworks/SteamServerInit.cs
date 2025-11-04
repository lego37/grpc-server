namespace Steamworks;

public struct SteamServerInit
{
	public IPAddress IpAddress; //Field offset: 0x0
	public ushort GamePort; //Field offset: 0x8
	public ushort QueryPort; //Field offset: 0xA
	public bool Secure; //Field offset: 0xC
	public string VersionString; //Field offset: 0x10
	public string ModDir; //Field offset: 0x18
	public string GameDescription; //Field offset: 0x20
	public bool DedicatedServer; //Field offset: 0x28

	public SteamServerInit(string modDir, string gameDesc) { }

	public SteamServerInit WithQueryShareGamePort() { }

}

