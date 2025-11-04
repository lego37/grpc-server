namespace Steamworks;

internal class ISteamNetworkingMessages : SteamInterface
{

	private static bool _AcceptSessionWithUser(IntPtr self, ref NetIdentity identityRemote) { }

	private static bool _CloseChannelWithUser(IntPtr self, ref NetIdentity identityRemote, int nLocalChannel) { }

	private static bool _CloseSessionWithUser(IntPtr self, ref NetIdentity identityRemote) { }

	private static ConnectionState _GetSessionConnectionInfo(IntPtr self, ref NetIdentity identityRemote, ref ConnectionInfo pConnectionInfo, ref ConnectionStatus pQuickStatus) { }

	private static int _ReceiveMessagesOnChannel(IntPtr self, int nLocalChannel, IntPtr ppOutMessages, int nMaxMessages) { }

	private static Result _SendMessageToUser(IntPtr self, ref NetIdentity identityRemote, out IntPtr[] pubData, uint cubData, int nSendFlags, int nRemoteChannel) { }

	internal ISteamNetworkingMessages(bool IsGameServer) { }

	internal bool AcceptSessionWithUser(ref NetIdentity identityRemote) { }

	internal bool CloseChannelWithUser(ref NetIdentity identityRemote, int nLocalChannel) { }

	internal bool CloseSessionWithUser(ref NetIdentity identityRemote) { }

	public virtual IntPtr GetServerInterfacePointer() { }

	internal ConnectionState GetSessionConnectionInfo(ref NetIdentity identityRemote, ref ConnectionInfo pConnectionInfo, ref ConnectionStatus pQuickStatus) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal int ReceiveMessagesOnChannel(int nLocalChannel, IntPtr ppOutMessages, int nMaxMessages) { }

	internal Result SendMessageToUser(ref NetIdentity identityRemote, out IntPtr[] pubData, uint cubData, int nSendFlags, int nRemoteChannel) { }

	internal static IntPtr SteamAPI_SteamGameServerNetworkingMessages_SteamAPI_v002() { }

	internal static IntPtr SteamAPI_SteamNetworkingMessages_SteamAPI_v002() { }

}

