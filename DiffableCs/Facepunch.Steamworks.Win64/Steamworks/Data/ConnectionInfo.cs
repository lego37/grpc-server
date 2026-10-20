namespace Steamworks.Data;

public struct ConnectionInfo
{
	internal NetIdentity identity; //Field offset: 0x0
	internal long userData; //Field offset: 0x88
	internal Socket listenSocket; //Field offset: 0x90
	internal NetAddress address; //Field offset: 0x94
	internal ushort pad; //Field offset: 0xA6
	internal SteamNetworkingPOPID popRemote; //Field offset: 0xA8
	internal SteamNetworkingPOPID popRelay; //Field offset: 0xAC
	internal ConnectionState state; //Field offset: 0xB0
	internal int endReason; //Field offset: 0xB4
	internal string endDebug; //Field offset: 0xB8
	internal string connectionDescription; //Field offset: 0xC0

	public NetAddress Address
	{
		 get { } //Length: 25
	}

	public NetConnectionEnd EndReason
	{
		 get { } //Length: 7
	}

	public NetIdentity Identity
	{
		 get { } //Length: 82
	}

	public ConnectionState State
	{
		 get { } //Length: 7
	}

	public NetAddress get_Address() { }

	public NetConnectionEnd get_EndReason() { }

	public NetIdentity get_Identity() { }

	public ConnectionState get_State() { }

}

