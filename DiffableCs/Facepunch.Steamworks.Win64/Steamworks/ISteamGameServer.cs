namespace Steamworks;

internal class ISteamGameServer : SteamInterface
{

	private static SteamAPICall_t _AssociateWithClan(IntPtr self, SteamId steamIDClan) { }

	private static BeginAuthResult _BeginAuthSession(IntPtr self, IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID) { }

	private static bool _BLoggedOn(IntPtr self) { }

	private static bool _BSecure(IntPtr self) { }

	private static bool _BUpdateUserData(IntPtr self, SteamId steamIDUser, string pchPlayerName, uint uScore) { }

	private static void _CancelAuthTicket(IntPtr self, HAuthTicket hAuthTicket) { }

	private static void _ClearAllKeyValues(IntPtr self) { }

	private static SteamAPICall_t _ComputeNewPlayerCompatibility(IntPtr self, SteamId steamIDNewPlayer) { }

	private static SteamId _CreateUnauthenticatedUserConnection(IntPtr self) { }

	private static void _EndAuthSession(IntPtr self, SteamId steamID) { }

	private static HAuthTicket _GetAuthSessionTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket) { }

	private static void _GetGameplayStats(IntPtr self) { }

	private static int _GetNextOutgoingPacket(IntPtr self, IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref ushort pPort) { }

	private static SteamIPAddress _GetPublicIP(IntPtr self) { }

	private static SteamAPICall_t _GetServerReputation(IntPtr self) { }

	private static SteamId _GetSteamID(IntPtr self) { }

	private static bool _HandleIncomingPacket(IntPtr self, IntPtr pData, int cbData, uint srcIP, ushort srcPort) { }

	private static void _LogOff(IntPtr self) { }

	private static void _LogOn(IntPtr self, string pszToken) { }

	private static void _LogOnAnonymous(IntPtr self) { }

	private static bool _RequestUserGroupStatus(IntPtr self, SteamId steamIDUser, SteamId steamIDGroup) { }

	private static bool _SendUserConnectAndAuthenticate_DEPRECATED(IntPtr self, uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref SteamId pSteamIDUser) { }

	private static void _SendUserDisconnect_DEPRECATED(IntPtr self, SteamId steamIDUser) { }

	private static void _SetAdvertiseServerActive(IntPtr self, bool bActive) { }

	private static void _SetBotPlayerCount(IntPtr self, int cBotplayers) { }

	private static void _SetDedicatedServer(IntPtr self, bool bDedicated) { }

	private static void _SetGameData(IntPtr self, string pchGameData) { }

	private static void _SetGameDescription(IntPtr self, string pszGameDescription) { }

	private static void _SetGameTags(IntPtr self, string pchGameTags) { }

	private static void _SetKeyValue(IntPtr self, string pKey, string pValue) { }

	private static void _SetMapName(IntPtr self, string pszMapName) { }

	private static void _SetMaxPlayerCount(IntPtr self, int cPlayersMax) { }

	private static void _SetModDir(IntPtr self, string pszModDir) { }

	private static void _SetPasswordProtected(IntPtr self, bool bPasswordProtected) { }

	private static void _SetProduct(IntPtr self, string pszProduct) { }

	private static void _SetRegion(IntPtr self, string pszRegion) { }

	private static void _SetServerName(IntPtr self, string pszServerName) { }

	private static void _SetSpectatorPort(IntPtr self, ushort unSpectatorPort) { }

	private static void _SetSpectatorServerName(IntPtr self, string pszSpectatorServerName) { }

	private static UserHasLicenseForAppResult _UserHasLicenseForApp(IntPtr self, SteamId steamID, AppId appID) { }

	private static bool _WasRestartRequested(IntPtr self) { }

	internal ISteamGameServer(bool IsGameServer) { }

	internal CallResult<AssociateWithClanResult_t> AssociateWithClan(SteamId steamIDClan) { }

	internal BeginAuthResult BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID) { }

	internal bool BLoggedOn() { }

	internal bool BSecure() { }

	internal bool BUpdateUserData(SteamId steamIDUser, string pchPlayerName, uint uScore) { }

	internal void CancelAuthTicket(HAuthTicket hAuthTicket) { }

	internal void ClearAllKeyValues() { }

	internal CallResult<ComputeNewPlayerCompatibilityResult_t> ComputeNewPlayerCompatibility(SteamId steamIDNewPlayer) { }

	internal SteamId CreateUnauthenticatedUserConnection() { }

	internal void EndAuthSession(SteamId steamID) { }

	internal HAuthTicket GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket) { }

	internal void GetGameplayStats() { }

	internal int GetNextOutgoingPacket(IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref ushort pPort) { }

	internal SteamIPAddress GetPublicIP() { }

	public virtual IntPtr GetServerInterfacePointer() { }

	internal CallResult<GSReputation_t> GetServerReputation() { }

	internal SteamId GetSteamID() { }

	internal bool HandleIncomingPacket(IntPtr pData, int cbData, uint srcIP, ushort srcPort) { }

	internal void LogOff() { }

	internal void LogOn(string pszToken) { }

	internal void LogOnAnonymous() { }

	internal bool RequestUserGroupStatus(SteamId steamIDUser, SteamId steamIDGroup) { }

	internal bool SendUserConnectAndAuthenticate_DEPRECATED(uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref SteamId pSteamIDUser) { }

	internal void SendUserDisconnect_DEPRECATED(SteamId steamIDUser) { }

	internal void SetAdvertiseServerActive(bool bActive) { }

	internal void SetBotPlayerCount(int cBotplayers) { }

	internal void SetDedicatedServer(bool bDedicated) { }

	internal void SetGameData(string pchGameData) { }

	internal void SetGameDescription(string pszGameDescription) { }

	internal void SetGameTags(string pchGameTags) { }

	internal void SetKeyValue(string pKey, string pValue) { }

	internal void SetMapName(string pszMapName) { }

	internal void SetMaxPlayerCount(int cPlayersMax) { }

	internal void SetModDir(string pszModDir) { }

	internal void SetPasswordProtected(bool bPasswordProtected) { }

	internal void SetProduct(string pszProduct) { }

	internal void SetRegion(string pszRegion) { }

	internal void SetServerName(string pszServerName) { }

	internal void SetSpectatorPort(ushort unSpectatorPort) { }

	internal void SetSpectatorServerName(string pszSpectatorServerName) { }

	internal static IntPtr SteamAPI_SteamGameServer_v014() { }

	internal UserHasLicenseForAppResult UserHasLicenseForApp(SteamId steamID, AppId appID) { }

	internal bool WasRestartRequested() { }

}

