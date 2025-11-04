namespace Steamworks;

internal class ISteamUserStats : SteamInterface
{

	private static SteamAPICall_t _AttachLeaderboardUGC(IntPtr self, SteamLeaderboard_t hSteamLeaderboard, UGCHandle_t hUGC) { }

	private static bool _ClearAchievement(IntPtr self, string pchName) { }

	private static SteamAPICall_t _DownloadLeaderboardEntries(IntPtr self, SteamLeaderboard_t hSteamLeaderboard, LeaderboardDataRequest eLeaderboardDataRequest, int nRangeStart, int nRangeEnd) { }

	private static SteamAPICall_t _DownloadLeaderboardEntriesForUsers(IntPtr self, SteamLeaderboard_t hSteamLeaderboard, out SteamId[] prgUsers, int cUsers) { }

	private static SteamAPICall_t _FindLeaderboard(IntPtr self, string pchLeaderboardName) { }

	private static SteamAPICall_t _FindOrCreateLeaderboard(IntPtr self, string pchLeaderboardName, LeaderboardSort eLeaderboardSortMethod, LeaderboardDisplay eLeaderboardDisplayType) { }

	private static bool _GetAchievement(IntPtr self, string pchName, ref bool pbAchieved) { }

	private static bool _GetAchievementAchievedPercent(IntPtr self, string pchName, ref float pflPercent) { }

	private static bool _GetAchievementAndUnlockTime(IntPtr self, string pchName, ref bool pbAchieved, ref uint punUnlockTime) { }

	private static Utf8StringPointer _GetAchievementDisplayAttribute(IntPtr self, string pchName, string pchKey) { }

	private static int _GetAchievementIcon(IntPtr self, string pchName) { }

	private static Utf8StringPointer _GetAchievementName(IntPtr self, uint iAchievement) { }

	private static bool _GetAchievementProgressLimits(IntPtr self, string pchName, ref int pnMinProgress, ref int pnMaxProgress) { }

	private static bool _GetAchievementProgressLimits(IntPtr self, string pchName, ref float pfMinProgress, ref float pfMaxProgress) { }

	private static bool _GetDownloadedLeaderboardEntry(IntPtr self, SteamLeaderboardEntries_t hSteamLeaderboardEntries, int index, ref LeaderboardEntry_t pLeaderboardEntry, out Int32[] pDetails, int cDetailsMax) { }

	private static bool _GetGlobalStat(IntPtr self, string pchStatName, ref long pData) { }

	private static bool _GetGlobalStat(IntPtr self, string pchStatName, ref double pData) { }

	private static int _GetGlobalStatHistory(IntPtr self, string pchStatName, out Double[] pData, uint cubData) { }

	private static int _GetGlobalStatHistory(IntPtr self, string pchStatName, out Int64[] pData, uint cubData) { }

	private static LeaderboardDisplay _GetLeaderboardDisplayType(IntPtr self, SteamLeaderboard_t hSteamLeaderboard) { }

	private static int _GetLeaderboardEntryCount(IntPtr self, SteamLeaderboard_t hSteamLeaderboard) { }

	private static Utf8StringPointer _GetLeaderboardName(IntPtr self, SteamLeaderboard_t hSteamLeaderboard) { }

	private static LeaderboardSort _GetLeaderboardSortMethod(IntPtr self, SteamLeaderboard_t hSteamLeaderboard) { }

	private static int _GetMostAchievedAchievementInfo(IntPtr self, IntPtr pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved) { }

	private static int _GetNextMostAchievedAchievementInfo(IntPtr self, int iIteratorPrevious, IntPtr pchName, uint unNameBufLen, ref float pflPercent, ref bool pbAchieved) { }

	private static uint _GetNumAchievements(IntPtr self) { }

	private static SteamAPICall_t _GetNumberOfCurrentPlayers(IntPtr self) { }

	private static bool _GetStat(IntPtr self, string pchName, ref int pData) { }

	private static bool _GetStat(IntPtr self, string pchName, ref float pData) { }

	private static bool _GetUserAchievement(IntPtr self, SteamId steamIDUser, string pchName, ref bool pbAchieved) { }

	private static bool _GetUserAchievementAndUnlockTime(IntPtr self, SteamId steamIDUser, string pchName, ref bool pbAchieved, ref uint punUnlockTime) { }

	private static bool _GetUserStat(IntPtr self, SteamId steamIDUser, string pchName, ref int pData) { }

	private static bool _GetUserStat(IntPtr self, SteamId steamIDUser, string pchName, ref float pData) { }

	private static bool _IndicateAchievementProgress(IntPtr self, string pchName, uint nCurProgress, uint nMaxProgress) { }

	private static bool _RequestCurrentStats(IntPtr self) { }

	private static SteamAPICall_t _RequestGlobalAchievementPercentages(IntPtr self) { }

	private static SteamAPICall_t _RequestGlobalStats(IntPtr self, int nHistoryDays) { }

	private static SteamAPICall_t _RequestUserStats(IntPtr self, SteamId steamIDUser) { }

	private static bool _ResetAllStats(IntPtr self, bool bAchievementsToo) { }

	private static bool _SetAchievement(IntPtr self, string pchName) { }

	private static bool _SetStat(IntPtr self, string pchName, int nData) { }

	private static bool _SetStat(IntPtr self, string pchName, float fData) { }

	private static bool _StoreStats(IntPtr self) { }

	private static bool _UpdateAvgRateStat(IntPtr self, string pchName, float flCountThisSession, double dSessionLength) { }

	private static SteamAPICall_t _UploadLeaderboardScore(IntPtr self, SteamLeaderboard_t hSteamLeaderboard, LeaderboardUploadScoreMethod eLeaderboardUploadScoreMethod, int nScore, out Int32[] pScoreDetails, int cScoreDetailsCount) { }

	internal ISteamUserStats(bool IsGameServer) { }

	internal CallResult<LeaderboardUGCSet_t> AttachLeaderboardUGC(SteamLeaderboard_t hSteamLeaderboard, UGCHandle_t hUGC) { }

	internal bool ClearAchievement(string pchName) { }

	internal CallResult<LeaderboardScoresDownloaded_t> DownloadLeaderboardEntries(SteamLeaderboard_t hSteamLeaderboard, LeaderboardDataRequest eLeaderboardDataRequest, int nRangeStart, int nRangeEnd) { }

	internal CallResult<LeaderboardScoresDownloaded_t> DownloadLeaderboardEntriesForUsers(SteamLeaderboard_t hSteamLeaderboard, out SteamId[] prgUsers, int cUsers) { }

	internal CallResult<LeaderboardFindResult_t> FindLeaderboard(string pchLeaderboardName) { }

	internal CallResult<LeaderboardFindResult_t> FindOrCreateLeaderboard(string pchLeaderboardName, LeaderboardSort eLeaderboardSortMethod, LeaderboardDisplay eLeaderboardDisplayType) { }

	internal bool GetAchievement(string pchName, ref bool pbAchieved) { }

	internal bool GetAchievementAchievedPercent(string pchName, ref float pflPercent) { }

	internal bool GetAchievementAndUnlockTime(string pchName, ref bool pbAchieved, ref uint punUnlockTime) { }

	internal string GetAchievementDisplayAttribute(string pchName, string pchKey) { }

	internal int GetAchievementIcon(string pchName) { }

	internal string GetAchievementName(uint iAchievement) { }

	internal bool GetAchievementProgressLimits(string pchName, ref int pnMinProgress, ref int pnMaxProgress) { }

	internal bool GetAchievementProgressLimits(string pchName, ref float pfMinProgress, ref float pfMaxProgress) { }

	internal bool GetDownloadedLeaderboardEntry(SteamLeaderboardEntries_t hSteamLeaderboardEntries, int index, ref LeaderboardEntry_t pLeaderboardEntry, out Int32[] pDetails, int cDetailsMax) { }

	internal bool GetGlobalStat(string pchStatName, ref double pData) { }

	internal bool GetGlobalStat(string pchStatName, ref long pData) { }

	internal int GetGlobalStatHistory(string pchStatName, out Double[] pData, uint cubData) { }

	internal int GetGlobalStatHistory(string pchStatName, out Int64[] pData, uint cubData) { }

	internal LeaderboardDisplay GetLeaderboardDisplayType(SteamLeaderboard_t hSteamLeaderboard) { }

	internal int GetLeaderboardEntryCount(SteamLeaderboard_t hSteamLeaderboard) { }

	internal string GetLeaderboardName(SteamLeaderboard_t hSteamLeaderboard) { }

	internal LeaderboardSort GetLeaderboardSortMethod(SteamLeaderboard_t hSteamLeaderboard) { }

	internal int GetMostAchievedAchievementInfo(out string pchName, ref float pflPercent, ref bool pbAchieved) { }

	internal int GetNextMostAchievedAchievementInfo(int iIteratorPrevious, out string pchName, ref float pflPercent, ref bool pbAchieved) { }

	internal uint GetNumAchievements() { }

	internal CallResult<NumberOfCurrentPlayers_t> GetNumberOfCurrentPlayers() { }

	internal bool GetStat(string pchName, ref float pData) { }

	internal bool GetStat(string pchName, ref int pData) { }

	internal bool GetUserAchievement(SteamId steamIDUser, string pchName, ref bool pbAchieved) { }

	internal bool GetUserAchievementAndUnlockTime(SteamId steamIDUser, string pchName, ref bool pbAchieved, ref uint punUnlockTime) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool GetUserStat(SteamId steamIDUser, string pchName, ref int pData) { }

	internal bool GetUserStat(SteamId steamIDUser, string pchName, ref float pData) { }

	internal bool IndicateAchievementProgress(string pchName, uint nCurProgress, uint nMaxProgress) { }

	internal bool RequestCurrentStats() { }

	internal CallResult<GlobalAchievementPercentagesReady_t> RequestGlobalAchievementPercentages() { }

	internal CallResult<GlobalStatsReceived_t> RequestGlobalStats(int nHistoryDays) { }

	internal CallResult<UserStatsReceived_t> RequestUserStats(SteamId steamIDUser) { }

	internal bool ResetAllStats(bool bAchievementsToo) { }

	internal bool SetAchievement(string pchName) { }

	internal bool SetStat(string pchName, float fData) { }

	internal bool SetStat(string pchName, int nData) { }

	internal static IntPtr SteamAPI_SteamUserStats_v012() { }

	internal bool StoreStats() { }

	internal bool UpdateAvgRateStat(string pchName, float flCountThisSession, double dSessionLength) { }

	internal CallResult<LeaderboardScoreUploaded_t> UploadLeaderboardScore(SteamLeaderboard_t hSteamLeaderboard, LeaderboardUploadScoreMethod eLeaderboardUploadScoreMethod, int nScore, out Int32[] pScoreDetails, int cScoreDetailsCount) { }

}

