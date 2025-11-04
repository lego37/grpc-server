namespace Steamworks;

internal class ISteamRemoteStorage : SteamInterface
{

	private static bool _BeginFileWriteBatch(IntPtr self) { }

	private static bool _EndFileWriteBatch(IntPtr self) { }

	private static bool _FileDelete(IntPtr self, string pchFile) { }

	private static bool _FileExists(IntPtr self, string pchFile) { }

	private static bool _FileForget(IntPtr self, string pchFile) { }

	private static bool _FilePersisted(IntPtr self, string pchFile) { }

	private static int _FileRead(IntPtr self, string pchFile, IntPtr pvData, int cubDataToRead) { }

	private static SteamAPICall_t _FileReadAsync(IntPtr self, string pchFile, uint nOffset, uint cubToRead) { }

	private static bool _FileReadAsyncComplete(IntPtr self, SteamAPICall_t hReadCall, IntPtr pvBuffer, uint cubToRead) { }

	private static SteamAPICall_t _FileShare(IntPtr self, string pchFile) { }

	private static bool _FileWrite(IntPtr self, string pchFile, IntPtr pvData, int cubData) { }

	private static SteamAPICall_t _FileWriteAsync(IntPtr self, string pchFile, IntPtr pvData, uint cubData) { }

	private static bool _FileWriteStreamCancel(IntPtr self, UGCFileWriteStreamHandle_t writeHandle) { }

	private static bool _FileWriteStreamClose(IntPtr self, UGCFileWriteStreamHandle_t writeHandle) { }

	private static UGCFileWriteStreamHandle_t _FileWriteStreamOpen(IntPtr self, string pchFile) { }

	private static bool _FileWriteStreamWriteChunk(IntPtr self, UGCFileWriteStreamHandle_t writeHandle, IntPtr pvData, int cubData) { }

	private static int _GetCachedUGCCount(IntPtr self) { }

	private static UGCHandle_t _GetCachedUGCHandle(IntPtr self, int iCachedContent) { }

	private static int _GetFileCount(IntPtr self) { }

	private static Utf8StringPointer _GetFileNameAndSize(IntPtr self, int iFile, ref int pnFileSizeInBytes) { }

	private static int _GetFileSize(IntPtr self, string pchFile) { }

	private static long _GetFileTimestamp(IntPtr self, string pchFile) { }

	private static Utf8StringPointer _GetLocalFileChange(IntPtr self, int iFile, ref RemoteStorageLocalFileChange pEChangeType, ref RemoteStorageFilePathType pEFilePathType) { }

	private static int _GetLocalFileChangeCount(IntPtr self) { }

	private static bool _GetQuota(IntPtr self, ref ulong pnTotalBytes, ref ulong puAvailableBytes) { }

	private static RemoteStoragePlatform _GetSyncPlatforms(IntPtr self, string pchFile) { }

	private static bool _GetUGCDetails(IntPtr self, UGCHandle_t hContent, ref AppId pnAppID, out Char[] ppchName, ref int pnFileSizeInBytes, ref SteamId pSteamIDOwner) { }

	private static bool _GetUGCDownloadProgress(IntPtr self, UGCHandle_t hContent, ref int pnBytesDownloaded, ref int pnBytesExpected) { }

	private static bool _IsCloudEnabledForAccount(IntPtr self) { }

	private static bool _IsCloudEnabledForApp(IntPtr self) { }

	private static void _SetCloudEnabledForApp(IntPtr self, bool bEnabled) { }

	private static bool _SetSyncPlatforms(IntPtr self, string pchFile, RemoteStoragePlatform eRemoteStoragePlatform) { }

	private static SteamAPICall_t _UGCDownload(IntPtr self, UGCHandle_t hContent, uint unPriority) { }

	private static SteamAPICall_t _UGCDownloadToLocation(IntPtr self, UGCHandle_t hContent, string pchLocation, uint unPriority) { }

	private static int _UGCRead(IntPtr self, UGCHandle_t hContent, IntPtr pvData, int cubDataToRead, uint cOffset, UGCReadAction eAction) { }

	internal ISteamRemoteStorage(bool IsGameServer) { }

	internal bool BeginFileWriteBatch() { }

	internal bool EndFileWriteBatch() { }

	internal bool FileDelete(string pchFile) { }

	internal bool FileExists(string pchFile) { }

	internal bool FileForget(string pchFile) { }

	internal bool FilePersisted(string pchFile) { }

	internal int FileRead(string pchFile, IntPtr pvData, int cubDataToRead) { }

	internal CallResult<RemoteStorageFileReadAsyncComplete_t> FileReadAsync(string pchFile, uint nOffset, uint cubToRead) { }

	internal bool FileReadAsyncComplete(SteamAPICall_t hReadCall, IntPtr pvBuffer, uint cubToRead) { }

	internal CallResult<RemoteStorageFileShareResult_t> FileShare(string pchFile) { }

	internal bool FileWrite(string pchFile, IntPtr pvData, int cubData) { }

	internal CallResult<RemoteStorageFileWriteAsyncComplete_t> FileWriteAsync(string pchFile, IntPtr pvData, uint cubData) { }

	internal bool FileWriteStreamCancel(UGCFileWriteStreamHandle_t writeHandle) { }

	internal bool FileWriteStreamClose(UGCFileWriteStreamHandle_t writeHandle) { }

	internal UGCFileWriteStreamHandle_t FileWriteStreamOpen(string pchFile) { }

	internal bool FileWriteStreamWriteChunk(UGCFileWriteStreamHandle_t writeHandle, IntPtr pvData, int cubData) { }

	internal int GetCachedUGCCount() { }

	internal UGCHandle_t GetCachedUGCHandle(int iCachedContent) { }

	internal int GetFileCount() { }

	internal string GetFileNameAndSize(int iFile, ref int pnFileSizeInBytes) { }

	internal int GetFileSize(string pchFile) { }

	internal long GetFileTimestamp(string pchFile) { }

	internal string GetLocalFileChange(int iFile, ref RemoteStorageLocalFileChange pEChangeType, ref RemoteStorageFilePathType pEFilePathType) { }

	internal int GetLocalFileChangeCount() { }

	internal bool GetQuota(ref ulong pnTotalBytes, ref ulong puAvailableBytes) { }

	internal RemoteStoragePlatform GetSyncPlatforms(string pchFile) { }

	internal bool GetUGCDetails(UGCHandle_t hContent, ref AppId pnAppID, out Char[] ppchName, ref int pnFileSizeInBytes, ref SteamId pSteamIDOwner) { }

	internal bool GetUGCDownloadProgress(UGCHandle_t hContent, ref int pnBytesDownloaded, ref int pnBytesExpected) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool IsCloudEnabledForAccount() { }

	internal bool IsCloudEnabledForApp() { }

	internal void SetCloudEnabledForApp(bool bEnabled) { }

	internal bool SetSyncPlatforms(string pchFile, RemoteStoragePlatform eRemoteStoragePlatform) { }

	internal static IntPtr SteamAPI_SteamRemoteStorage_v016() { }

	internal CallResult<RemoteStorageDownloadUGCResult_t> UGCDownload(UGCHandle_t hContent, uint unPriority) { }

	internal CallResult<RemoteStorageDownloadUGCResult_t> UGCDownloadToLocation(UGCHandle_t hContent, string pchLocation, uint unPriority) { }

	internal int UGCRead(UGCHandle_t hContent, IntPtr pvData, int cubDataToRead, uint cOffset, UGCReadAction eAction) { }

}

