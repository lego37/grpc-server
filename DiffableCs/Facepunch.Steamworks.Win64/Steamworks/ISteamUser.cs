namespace Steamworks;

internal class ISteamUser : SteamInterface
{

	private static void _AdvertiseGame(IntPtr self, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer) { }

	private static BeginAuthResult _BeginAuthSession(IntPtr self, IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID) { }

	private static bool _BIsBehindNAT(IntPtr self) { }

	private static bool _BIsPhoneIdentifying(IntPtr self) { }

	private static bool _BIsPhoneRequiringVerification(IntPtr self) { }

	private static bool _BIsPhoneVerified(IntPtr self) { }

	private static bool _BIsTwoFactorEnabled(IntPtr self) { }

	private static bool _BLoggedOn(IntPtr self) { }

	private static bool _BSetDurationControlOnlineState(IntPtr self, DurationControlOnlineState eNewState) { }

	private static void _CancelAuthTicket(IntPtr self, HAuthTicket hAuthTicket) { }

	private static VoiceResult _DecompressVoice(IntPtr self, IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate) { }

	private static void _EndAuthSession(IntPtr self, SteamId steamID) { }

	private static HAuthTicket _GetAuthSessionTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket) { }

	private static VoiceResult _GetAvailableVoice(IntPtr self, ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { }

	private static SteamAPICall_t _GetDurationControl(IntPtr self) { }

	private static bool _GetEncryptedAppTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket) { }

	private static int _GetGameBadgeLevel(IntPtr self, int nSeries, bool bFoil) { }

	private static HSteamUser _GetHSteamUser(IntPtr self) { }

	private static SteamAPICall_t _GetMarketEligibility(IntPtr self) { }

	private static int _GetPlayerSteamLevel(IntPtr self) { }

	private static SteamId _GetSteamID(IntPtr self) { }

	private static bool _GetUserDataFolder(IntPtr self, IntPtr pchBuffer, int cubBuffer) { }

	private static VoiceResult _GetVoice(IntPtr self, bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { }

	private static uint _GetVoiceOptimalSampleRate(IntPtr self) { }

	private static int _InitiateGameConnection_DEPRECATED(IntPtr self, IntPtr pAuthBlob, int cbMaxAuthBlob, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer, bool bSecure) { }

	private static SteamAPICall_t _RequestEncryptedAppTicket(IntPtr self, IntPtr pDataToInclude, int cbDataToInclude) { }

	private static SteamAPICall_t _RequestStoreAuthURL(IntPtr self, string pchRedirectURL) { }

	private static void _StartVoiceRecording(IntPtr self) { }

	private static void _StopVoiceRecording(IntPtr self) { }

	private static void _TerminateGameConnection_DEPRECATED(IntPtr self, uint unIPServer, ushort usPortServer) { }

	private static void _TrackAppUsageEvent(IntPtr self, GameId gameID, int eAppUsageEvent, string pchExtraInfo) { }

	private static UserHasLicenseForAppResult _UserHasLicenseForApp(IntPtr self, SteamId steamID, AppId appID) { }

	internal ISteamUser(bool IsGameServer) { }

	internal void AdvertiseGame(SteamId steamIDGameServer, uint unIPServer, ushort usPortServer) { }

	internal BeginAuthResult BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID) { }

	internal bool BIsBehindNAT() { }

	internal bool BIsPhoneIdentifying() { }

	internal bool BIsPhoneRequiringVerification() { }

	internal bool BIsPhoneVerified() { }

	internal bool BIsTwoFactorEnabled() { }

	internal bool BLoggedOn() { }

	internal bool BSetDurationControlOnlineState(DurationControlOnlineState eNewState) { }

	internal void CancelAuthTicket(HAuthTicket hAuthTicket) { }

	internal VoiceResult DecompressVoice(IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate) { }

	internal void EndAuthSession(SteamId steamID) { }

	internal HAuthTicket GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket) { }

	internal VoiceResult GetAvailableVoice(ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { }

	internal CallResult<DurationControl_t> GetDurationControl() { }

	internal bool GetEncryptedAppTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket) { }

	internal int GetGameBadgeLevel(int nSeries, bool bFoil) { }

	internal HSteamUser GetHSteamUser() { }

	internal CallResult<MarketEligibilityResponse_t> GetMarketEligibility() { }

	internal int GetPlayerSteamLevel() { }

	internal SteamId GetSteamID() { }

	internal bool GetUserDataFolder(out string pchBuffer) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal VoiceResult GetVoice(bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { }

	internal uint GetVoiceOptimalSampleRate() { }

	internal int InitiateGameConnection_DEPRECATED(IntPtr pAuthBlob, int cbMaxAuthBlob, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer, bool bSecure) { }

	internal CallResult<EncryptedAppTicketResponse_t> RequestEncryptedAppTicket(IntPtr pDataToInclude, int cbDataToInclude) { }

	internal CallResult<StoreAuthURLResponse_t> RequestStoreAuthURL(string pchRedirectURL) { }

	internal void StartVoiceRecording() { }

	internal static IntPtr SteamAPI_SteamUser_v021() { }

	internal void StopVoiceRecording() { }

	internal void TerminateGameConnection_DEPRECATED(uint unIPServer, ushort usPortServer) { }

	internal void TrackAppUsageEvent(GameId gameID, int eAppUsageEvent, string pchExtraInfo) { }

	internal UserHasLicenseForAppResult UserHasLicenseForApp(SteamId steamID, AppId appID) { }

}

