namespace Steamworks;

public class SteamNetworking : SteamSharedClass<SteamNetworking>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<P2PSessionRequest_t> <>9__3_0; //Field offset: 0x8
		public static Action<P2PSessionConnectFail_t> <>9__3_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <InstallEvents>b__3_0(P2PSessionRequest_t x) { }

		internal void <InstallEvents>b__3_1(P2PSessionConnectFail_t x) { }

	}

	public static Action<SteamId> OnP2PSessionRequest; //Field offset: 0x0
	public static Action<SteamId, P2PSessionError> OnP2PConnectionFailed; //Field offset: 0x8

	internal static ISteamNetworking Internal
	{
		internal get { } //Length: 149
	}

	public SteamNetworking() { }

	public static bool AcceptP2PSessionWithUser(SteamId user) { }

	public static bool AllowP2PPacketRelay(bool allow) { }

	public static bool CloseP2PSessionWithUser(SteamId user) { }

	internal static ISteamNetworking get_Internal() { }

	internal virtual bool InitializeInterface(bool server) { }

	internal static void InstallEvents(bool server) { }

	public static bool IsP2PPacketAvailable(int channel = 0) { }

	public static bool IsP2PPacketAvailable(out uint msgSize, int channel = 0) { }

	public static Nullable<P2Packet> ReadP2PPacket(int channel = 0) { }

	public static bool ReadP2PPacket(Byte[] buffer, ref uint size, ref SteamId steamid, int channel = 0) { }

	public static bool ReadP2PPacket(Byte* buffer, uint cbuf, ref uint size, ref SteamId steamid, int channel = 0) { }

	public static bool SendP2PPacket(SteamId steamid, Byte[] data, int length = -1, int nChannel = 0, P2PSend sendType = 2) { }

	public static bool SendP2PPacket(SteamId steamid, Byte* data, uint length, int nChannel = 1, P2PSend sendType = 2) { }

}

