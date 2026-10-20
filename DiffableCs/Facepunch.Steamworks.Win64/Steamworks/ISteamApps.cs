namespace Steamworks;

internal class ISteamApps : SteamInterface
{

	private static bool _BGetDLCDataByIndex(IntPtr self, int iDLC, ref AppId pAppID, ref bool pbAvailable, IntPtr pchName, int cchNameBufferSize) { }

	private static bool _BIsAppInstalled(IntPtr self, AppId appID) { }

	private static bool _BIsCybercafe(IntPtr self) { }

	private static bool _BIsDlcInstalled(IntPtr self, AppId appID) { }

	private static bool _BIsLowViolence(IntPtr self) { }

	private static bool _BIsSubscribed(IntPtr self) { }

	private static bool _BIsSubscribedApp(IntPtr self, AppId appID) { }

	private static bool _BIsSubscribedFromFamilySharing(IntPtr self) { }

	private static bool _BIsSubscribedFromFreeWeekend(IntPtr self) { }

	private static bool _BIsTimedTrial(IntPtr self, ref uint punSecondsAllowed, ref uint punSecondsPlayed) { }

	private static bool _BIsVACBanned(IntPtr self) { }

	private static int _GetAppBuildId(IntPtr self) { }

	private static uint _GetAppInstallDir(IntPtr self, AppId appID, IntPtr pchFolder, uint cchFolderBufferSize) { }

	private static SteamId _GetAppOwner(IntPtr self) { }

	private static Utf8StringPointer _GetAvailableGameLanguages(IntPtr self) { }

	private static bool _GetCurrentBetaName(IntPtr self, IntPtr pchName, int cchNameBufferSize) { }

	private static Utf8StringPointer _GetCurrentGameLanguage(IntPtr self) { }

	private static int _GetDLCCount(IntPtr self) { }

	private static bool _GetDlcDownloadProgress(IntPtr self, AppId nAppID, ref ulong punBytesDownloaded, ref ulong punBytesTotal) { }

	private static uint _GetEarliestPurchaseUnixTime(IntPtr self, AppId nAppID) { }

	private static SteamAPICall_t _GetFileDetails(IntPtr self, string pszFileName) { }

	private static uint _GetInstalledDepots(IntPtr self, AppId appID, out DepotId_t[] pvecDepots, uint cMaxDepots) { }

	private static int _GetLaunchCommandLine(IntPtr self, IntPtr pszCommandLine, int cubCommandLine) { }

	private static Utf8StringPointer _GetLaunchQueryParam(IntPtr self, string pchKey) { }

	private static void _InstallDLC(IntPtr self, AppId nAppID) { }

	private static bool _MarkContentCorrupt(IntPtr self, bool bMissingFilesOnly) { }

	private static void _RequestAllProofOfPurchaseKeys(IntPtr self) { }

	private static void _RequestAppProofOfPurchaseKey(IntPtr self, AppId nAppID) { }

	private static bool _SetDlcContext(IntPtr self, AppId nAppID) { }

	private static void _UninstallDLC(IntPtr self, AppId nAppID) { }

	internal ISteamApps(bool IsGameServer) { }

	internal bool BGetDLCDataByIndex(int iDLC, ref AppId pAppID, ref bool pbAvailable, out string pchName) { }

	internal bool BIsAppInstalled(AppId appID) { }

	internal bool BIsCybercafe() { }

	internal bool BIsDlcInstalled(AppId appID) { }

	internal bool BIsLowViolence() { }

	internal bool BIsSubscribed() { }

	internal bool BIsSubscribedApp(AppId appID) { }

	internal bool BIsSubscribedFromFamilySharing() { }

	internal bool BIsSubscribedFromFreeWeekend() { }

	internal bool BIsTimedTrial(ref uint punSecondsAllowed, ref uint punSecondsPlayed) { }

	internal bool BIsVACBanned() { }

	internal int GetAppBuildId() { }

	internal uint GetAppInstallDir(AppId appID, out string pchFolder) { }

	internal SteamId GetAppOwner() { }

	internal string GetAvailableGameLanguages() { }

	internal bool GetCurrentBetaName(out string pchName) { }

	internal string GetCurrentGameLanguage() { }

	internal int GetDLCCount() { }

	internal bool GetDlcDownloadProgress(AppId nAppID, ref ulong punBytesDownloaded, ref ulong punBytesTotal) { }

	internal uint GetEarliestPurchaseUnixTime(AppId nAppID) { }

	internal CallResult<FileDetailsResult_t> GetFileDetails(string pszFileName) { }

	internal uint GetInstalledDepots(AppId appID, out DepotId_t[] pvecDepots, uint cMaxDepots) { }

	internal int GetLaunchCommandLine(out string pszCommandLine) { }

	internal string GetLaunchQueryParam(string pchKey) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal void InstallDLC(AppId nAppID) { }

	internal bool MarkContentCorrupt(bool bMissingFilesOnly) { }

	internal void RequestAllProofOfPurchaseKeys() { }

	internal void RequestAppProofOfPurchaseKey(AppId nAppID) { }

	internal bool SetDlcContext(AppId nAppID) { }

	internal static IntPtr SteamAPI_SteamApps_v008() { }

	internal void UninstallDLC(AppId nAppID) { }

}

