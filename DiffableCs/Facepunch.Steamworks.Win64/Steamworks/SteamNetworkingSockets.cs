namespace Steamworks;

public class SteamNetworkingSockets : SteamSharedClass<SteamNetworkingSockets>
{
	private static readonly Dictionary<UInt32, SocketManager> SocketInterfaces; //Field offset: 0x0
	private static readonly Dictionary<UInt32, ConnectionManager> ConnectionInterfaces; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<Connection, ConnectionInfo> OnConnectionStatusChanged; //Field offset: 0x10
	[CompilerGenerated]
	private static Action<NetAddress> OnFakeIPResult; //Field offset: 0x18

	public static event Action<Connection, ConnectionInfo> OnConnectionStatusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static event Action<NetAddress> OnFakeIPResult
	{
		[CompilerGenerated]
		 add { } //Length: 454
		[CompilerGenerated]
		 remove { } //Length: 454
	}

	public static NetIdentity Identity
	{
		 get { } //Length: 257
	}

	internal static ISteamNetworkingSockets Internal
	{
		internal get { } //Length: 149
	}

	private static SteamNetworkingSockets() { }

	public SteamNetworkingSockets() { }

	[CompilerGenerated]
	public static void add_OnConnectionStatusChanged(Action<Connection, ConnectionInfo> value) { }

	[CompilerGenerated]
	public static void add_OnFakeIPResult(Action<NetAddress> value) { }

	private static void ConnectionStatusChanged(SteamNetConnectionStatusChangedCallback_t data) { }

	public static ConnectionManager ConnectNormal(NetAddress address, IConnectionManager iface) { }

	public static T ConnectNormal(NetAddress address) { }

	public static T ConnectRelay(SteamId serverId, int virtualport = 0) { }

	public static ConnectionManager ConnectRelay(SteamId serverId, int virtualport, IConnectionManager iface) { }

	public static SocketManager CreateNormalSocket(NetAddress address, ISocketManager intrface) { }

	public static T CreateNormalSocket(NetAddress address) { }

	public static SocketManager CreateRelaySocket(int virtualport, ISocketManager intrface) { }

	public static T CreateRelaySocket(int virtualport = 0) { }

	public static T CreateRelaySocketFakeIP(int fakePortIndex = 0) { }

	public static SocketManager CreateRelaySocketFakeIP(int fakePortIndex, ISocketManager intrface) { }

	private static void FakeIPResult(SteamNetworkingFakeIPResult_t data) { }

	public static NetIdentity get_Identity() { }

	internal static ISteamNetworkingSockets get_Internal() { }

	internal static ConnectionManager GetConnectionManager(uint id) { }

	public static Result GetFakeIP(int fakePortIndex, out NetAddress address) { }

	internal static SocketManager GetSocketManager(uint id) { }

	internal virtual bool InitializeInterface(bool server) { }

	internal void InstallEvents(bool server) { }

	[CompilerGenerated]
	public static void remove_OnConnectionStatusChanged(Action<Connection, ConnectionInfo> value) { }

	[CompilerGenerated]
	public static void remove_OnFakeIPResult(Action<NetAddress> value) { }

	public static bool RequestFakeIP(int numFakePorts = 1) { }

	internal static void SetConnectionManager(uint id, ConnectionManager manager) { }

	internal static void SetSocketManager(uint id, SocketManager manager) { }

}

