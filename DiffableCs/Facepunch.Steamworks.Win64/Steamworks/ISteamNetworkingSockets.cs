namespace Steamworks;

internal class ISteamNetworkingSockets : SteamInterface
{

	private static Result _AcceptConnection(IntPtr self, Connection hConn) { }

	private static bool _BeginAsyncRequestFakeIP(IntPtr self, int nNumPorts) { }

	private static bool _CloseConnection(IntPtr self, Connection hPeer, int nReason, string pszDebug, bool bEnableLinger) { }

	private static bool _CloseListenSocket(IntPtr self, Socket hSocket) { }

	private static Result _ConfigureConnectionLanes(IntPtr self, Connection hConn, int nNumLanes, out Int32[] pLanePriorities, out UInt16[] pLaneWeights) { }

	private static Connection _ConnectByIPAddress(IntPtr self, ref NetAddress address, int nOptions, out NetKeyValue[] pOptions) { }

	private static Connection _ConnectP2P(IntPtr self, ref NetIdentity identityRemote, int nRemoteVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	private static Connection _ConnectP2PCustomSignaling(IntPtr self, IntPtr pSignaling, ref NetIdentity pPeerIdentity, int nRemoteVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	private static Connection _ConnectToHostedDedicatedServer(IntPtr self, ref NetIdentity identityTarget, int nRemoteVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	private static IntPtr _CreateFakeUDPPort(IntPtr self, int idxFakeServerPort) { }

	private static Socket _CreateHostedDedicatedServerListenSocket(IntPtr self, int nLocalVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	private static Socket _CreateListenSocketIP(IntPtr self, ref NetAddress localAddress, int nOptions, out NetKeyValue[] pOptions) { }

	private static Socket _CreateListenSocketP2P(IntPtr self, int nLocalVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	private static Socket _CreateListenSocketP2PFakeIP(IntPtr self, int idxFakePort, int nOptions, out NetKeyValue[] pOptions) { }

	private static HSteamNetPollGroup _CreatePollGroup(IntPtr self) { }

	private static bool _CreateSocketPair(IntPtr self, out Connection[] pOutConnection1, out Connection[] pOutConnection2, bool bUseNetworkLoopback, ref NetIdentity pIdentity1, ref NetIdentity pIdentity2) { }

	private static bool _DestroyPollGroup(IntPtr self, HSteamNetPollGroup hPollGroup) { }

	private static int _FindRelayAuthTicketForServer(IntPtr self, ref NetIdentity identityGameServer, int nRemoteVirtualPort, out SteamDatagramRelayAuthTicket[] pOutParsedTicket) { }

	private static Result _FlushMessagesOnConnection(IntPtr self, Connection hConn) { }

	private static SteamNetworkingAvailability _GetAuthenticationStatus(IntPtr self, ref SteamNetAuthenticationStatus_t pDetails) { }

	private static bool _GetCertificateRequest(IntPtr self, ref int pcbBlob, IntPtr pBlob, ref NetErrorMessage errMsg) { }

	private static bool _GetConnectionInfo(IntPtr self, Connection hConn, ref ConnectionInfo pInfo) { }

	private static bool _GetConnectionName(IntPtr self, Connection hPeer, IntPtr pszName, int nMaxLen) { }

	private static Result _GetConnectionRealTimeStatus(IntPtr self, Connection hConn, ref ConnectionStatus pStatus, int nLanes, out ConnectionLaneStatus[] pLanes) { }

	private static long _GetConnectionUserData(IntPtr self, Connection hPeer) { }

	private static int _GetDetailedConnectionStatus(IntPtr self, Connection hConn, IntPtr pszBuf, int cbBuf) { }

	private static void _GetFakeIP(IntPtr self, int idxFirstPort, ref SteamNetworkingFakeIPResult_t pInfo) { }

	private static Result _GetGameCoordinatorServerLogin(IntPtr self, ref SteamDatagramGameCoordinatorServerLogin pLoginInfo, ref int pcbSignedBlob, IntPtr pBlob) { }

	private static Result _GetHostedDedicatedServerAddress(IntPtr self, ref SteamDatagramHostedAddress pRouting) { }

	private static SteamNetworkingPOPID _GetHostedDedicatedServerPOPID(IntPtr self) { }

	private static ushort _GetHostedDedicatedServerPort(IntPtr self) { }

	private static bool _GetIdentity(IntPtr self, ref NetIdentity pIdentity) { }

	private static bool _GetListenSocketAddress(IntPtr self, Socket hSocket, ref NetAddress address) { }

	private static Result _GetRemoteFakeIPForConnection(IntPtr self, Connection hConn, out NetAddress[] pOutAddr) { }

	private static SteamNetworkingAvailability _InitAuthentication(IntPtr self) { }

	private static bool _ReceivedP2PCustomSignal(IntPtr self, IntPtr pMsg, int cbMsg, IntPtr pContext) { }

	private static bool _ReceivedRelayAuthTicket(IntPtr self, IntPtr pvTicket, int cbTicket, out SteamDatagramRelayAuthTicket[] pOutParsedTicket) { }

	private static int _ReceiveMessagesOnConnection(IntPtr self, Connection hConn, IntPtr ppOutMessages, int nMaxMessages) { }

	private static int _ReceiveMessagesOnPollGroup(IntPtr self, HSteamNetPollGroup hPollGroup, IntPtr ppOutMessages, int nMaxMessages) { }

	private static void _ResetIdentity(IntPtr self, ref NetIdentity pIdentity) { }

	private static void _RunCallbacks(IntPtr self) { }

	private static void _SendMessages(IntPtr self, int nMessages, NetMsg** pMessages, Int64* pOutMessageNumberOrResult) { }

	private static Result _SendMessageToConnection(IntPtr self, Connection hConn, IntPtr pData, uint cbData, int nSendFlags, ref long pOutMessageNumber) { }

	private static bool _SetCertificate(IntPtr self, IntPtr pCertificate, int cbCertificate, ref NetErrorMessage errMsg) { }

	private static void _SetConnectionName(IntPtr self, Connection hPeer, string pszName) { }

	private static bool _SetConnectionPollGroup(IntPtr self, Connection hConn, HSteamNetPollGroup hPollGroup) { }

	private static bool _SetConnectionUserData(IntPtr self, Connection hPeer, long nUserData) { }

	internal ISteamNetworkingSockets(bool IsGameServer) { }

	internal Result AcceptConnection(Connection hConn) { }

	internal bool BeginAsyncRequestFakeIP(int nNumPorts) { }

	internal bool CloseConnection(Connection hPeer, int nReason, string pszDebug, bool bEnableLinger) { }

	internal bool CloseListenSocket(Socket hSocket) { }

	internal Result ConfigureConnectionLanes(Connection hConn, int nNumLanes, out Int32[] pLanePriorities, out UInt16[] pLaneWeights) { }

	internal Connection ConnectByIPAddress(ref NetAddress address, int nOptions, out NetKeyValue[] pOptions) { }

	internal Connection ConnectP2P(ref NetIdentity identityRemote, int nRemoteVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	internal Connection ConnectP2PCustomSignaling(IntPtr pSignaling, ref NetIdentity pPeerIdentity, int nRemoteVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	internal Connection ConnectToHostedDedicatedServer(ref NetIdentity identityTarget, int nRemoteVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	internal IntPtr CreateFakeUDPPort(int idxFakeServerPort) { }

	internal Socket CreateHostedDedicatedServerListenSocket(int nLocalVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	internal Socket CreateListenSocketIP(ref NetAddress localAddress, int nOptions, out NetKeyValue[] pOptions) { }

	internal Socket CreateListenSocketP2P(int nLocalVirtualPort, int nOptions, out NetKeyValue[] pOptions) { }

	internal Socket CreateListenSocketP2PFakeIP(int idxFakePort, int nOptions, out NetKeyValue[] pOptions) { }

	internal HSteamNetPollGroup CreatePollGroup() { }

	internal bool CreateSocketPair(out Connection[] pOutConnection1, out Connection[] pOutConnection2, bool bUseNetworkLoopback, ref NetIdentity pIdentity1, ref NetIdentity pIdentity2) { }

	internal bool DestroyPollGroup(HSteamNetPollGroup hPollGroup) { }

	internal int FindRelayAuthTicketForServer(ref NetIdentity identityGameServer, int nRemoteVirtualPort, out SteamDatagramRelayAuthTicket[] pOutParsedTicket) { }

	internal Result FlushMessagesOnConnection(Connection hConn) { }

	internal SteamNetworkingAvailability GetAuthenticationStatus(ref SteamNetAuthenticationStatus_t pDetails) { }

	internal bool GetCertificateRequest(ref int pcbBlob, IntPtr pBlob, ref NetErrorMessage errMsg) { }

	internal bool GetConnectionInfo(Connection hConn, ref ConnectionInfo pInfo) { }

	internal bool GetConnectionName(Connection hPeer, out string pszName) { }

	internal Result GetConnectionRealTimeStatus(Connection hConn, ref ConnectionStatus pStatus, int nLanes, out ConnectionLaneStatus[] pLanes) { }

	internal long GetConnectionUserData(Connection hPeer) { }

	internal int GetDetailedConnectionStatus(Connection hConn, out string pszBuf) { }

	internal void GetFakeIP(int idxFirstPort, ref SteamNetworkingFakeIPResult_t pInfo) { }

	internal Result GetGameCoordinatorServerLogin(ref SteamDatagramGameCoordinatorServerLogin pLoginInfo, ref int pcbSignedBlob, IntPtr pBlob) { }

	internal Result GetHostedDedicatedServerAddress(ref SteamDatagramHostedAddress pRouting) { }

	internal SteamNetworkingPOPID GetHostedDedicatedServerPOPID() { }

	internal ushort GetHostedDedicatedServerPort() { }

	internal bool GetIdentity(ref NetIdentity pIdentity) { }

	internal bool GetListenSocketAddress(Socket hSocket, ref NetAddress address) { }

	internal Result GetRemoteFakeIPForConnection(Connection hConn, out NetAddress[] pOutAddr) { }

	public virtual IntPtr GetServerInterfacePointer() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal SteamNetworkingAvailability InitAuthentication() { }

	internal bool ReceivedP2PCustomSignal(IntPtr pMsg, int cbMsg, IntPtr pContext) { }

	internal bool ReceivedRelayAuthTicket(IntPtr pvTicket, int cbTicket, out SteamDatagramRelayAuthTicket[] pOutParsedTicket) { }

	internal int ReceiveMessagesOnConnection(Connection hConn, IntPtr ppOutMessages, int nMaxMessages) { }

	internal int ReceiveMessagesOnPollGroup(HSteamNetPollGroup hPollGroup, IntPtr ppOutMessages, int nMaxMessages) { }

	internal void ResetIdentity(ref NetIdentity pIdentity) { }

	internal void RunCallbacks() { }

	internal void SendMessages(int nMessages, NetMsg** pMessages, Int64* pOutMessageNumberOrResult) { }

	internal Result SendMessageToConnection(Connection hConn, IntPtr pData, uint cbData, int nSendFlags, ref long pOutMessageNumber) { }

	internal bool SetCertificate(IntPtr pCertificate, int cbCertificate, ref NetErrorMessage errMsg) { }

	internal void SetConnectionName(Connection hPeer, string pszName) { }

	internal bool SetConnectionPollGroup(Connection hConn, HSteamNetPollGroup hPollGroup) { }

	internal bool SetConnectionUserData(Connection hPeer, long nUserData) { }

	internal static IntPtr SteamAPI_SteamGameServerNetworkingSockets_SteamAPI_v012() { }

	internal static IntPtr SteamAPI_SteamNetworkingSockets_SteamAPI_v012() { }

}

