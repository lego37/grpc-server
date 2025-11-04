namespace Steamworks;

internal class ISteamNetworking : SteamInterface
{

	private static bool _AcceptP2PSessionWithUser(IntPtr self, SteamId steamIDRemote) { }

	private static bool _AllowP2PPacketRelay(IntPtr self, bool bAllow) { }

	private static bool _CloseP2PChannelWithUser(IntPtr self, SteamId steamIDRemote, int nChannel) { }

	private static bool _CloseP2PSessionWithUser(IntPtr self, SteamId steamIDRemote) { }

	private static SNetSocket_t _CreateP2PConnectionSocket(IntPtr self, SteamId steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay) { }

	private static bool _GetP2PSessionState(IntPtr self, SteamId steamIDRemote, ref P2PSessionState_t pConnectionState) { }

	private static bool _IsP2PPacketAvailable(IntPtr self, ref uint pcubMsgSize, int nChannel) { }

	private static bool _ReadP2PPacket(IntPtr self, IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref SteamId psteamIDRemote, int nChannel) { }

	private static bool _SendP2PPacket(IntPtr self, SteamId steamIDRemote, IntPtr pubData, uint cubData, P2PSend eP2PSendType, int nChannel) { }

	internal ISteamNetworking(bool IsGameServer) { }

	internal bool AcceptP2PSessionWithUser(SteamId steamIDRemote) { }

	internal bool AllowP2PPacketRelay(bool bAllow) { }

	internal bool CloseP2PChannelWithUser(SteamId steamIDRemote, int nChannel) { }

	internal bool CloseP2PSessionWithUser(SteamId steamIDRemote) { }

	internal SNetSocket_t CreateP2PConnectionSocket(SteamId steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay) { }

	internal bool GetP2PSessionState(SteamId steamIDRemote, ref P2PSessionState_t pConnectionState) { }

	public virtual IntPtr GetServerInterfacePointer() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool IsP2PPacketAvailable(ref uint pcubMsgSize, int nChannel) { }

	internal bool ReadP2PPacket(IntPtr pubDest, uint cubDest, ref uint pcubMsgSize, ref SteamId psteamIDRemote, int nChannel) { }

	internal bool SendP2PPacket(SteamId steamIDRemote, IntPtr pubData, uint cubData, P2PSend eP2PSendType, int nChannel) { }

	internal static IntPtr SteamAPI_SteamGameServerNetworking_v006() { }

	internal static IntPtr SteamAPI_SteamNetworking_v006() { }

}

