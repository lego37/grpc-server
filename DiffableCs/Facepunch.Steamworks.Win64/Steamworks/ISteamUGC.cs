namespace Steamworks;

internal class ISteamUGC : SteamInterface
{

	private static SteamAPICall_t _AddAppDependency(IntPtr self, PublishedFileId nPublishedFileID, AppId nAppID) { }

	private static SteamAPICall_t _AddDependency(IntPtr self, PublishedFileId nParentPublishedFileID, PublishedFileId nChildPublishedFileID) { }

	private static bool _AddExcludedTag(IntPtr self, UGCQueryHandle_t handle, string pTagName) { }

	private static bool _AddItemKeyValueTag(IntPtr self, UGCUpdateHandle_t handle, string pchKey, string pchValue) { }

	private static bool _AddItemPreviewFile(IntPtr self, UGCUpdateHandle_t handle, string pszPreviewFile, ItemPreviewType type) { }

	private static bool _AddItemPreviewVideo(IntPtr self, UGCUpdateHandle_t handle, string pszVideoID) { }

	private static SteamAPICall_t _AddItemToFavorites(IntPtr self, AppId nAppId, PublishedFileId nPublishedFileID) { }

	private static bool _AddRequiredKeyValueTag(IntPtr self, UGCQueryHandle_t handle, string pKey, string pValue) { }

	private static bool _AddRequiredTag(IntPtr self, UGCQueryHandle_t handle, string pTagName) { }

	private static bool _AddRequiredTagGroup(IntPtr self, UGCQueryHandle_t handle, ref SteamParamStringArray_t pTagGroups) { }

	private static bool _BInitWorkshopForGameServer(IntPtr self, DepotId_t unWorkshopDepotID, string pszFolder) { }

	private static SteamAPICall_t _CreateItem(IntPtr self, AppId nConsumerAppId, WorkshopFileType eFileType) { }

	private static UGCQueryHandle_t _CreateQueryAllUGCRequest(IntPtr self, UGCQuery eQueryType, UgcType eMatchingeMatchingUGCTypeFileType, AppId nCreatorAppID, AppId nConsumerAppID, string pchCursor) { }

	private static UGCQueryHandle_t _CreateQueryAllUGCRequest(IntPtr self, UGCQuery eQueryType, UgcType eMatchingeMatchingUGCTypeFileType, AppId nCreatorAppID, AppId nConsumerAppID, uint unPage) { }

	private static UGCQueryHandle_t _CreateQueryUGCDetailsRequest(IntPtr self, out PublishedFileId[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	private static UGCQueryHandle_t _CreateQueryUserUGCRequest(IntPtr self, AccountID_t unAccountID, UserUGCList eListType, UgcType eMatchingUGCType, UserUGCListSortOrder eSortOrder, AppId nCreatorAppID, AppId nConsumerAppID, uint unPage) { }

	private static SteamAPICall_t _DeleteItem(IntPtr self, PublishedFileId nPublishedFileID) { }

	private static bool _DownloadItem(IntPtr self, PublishedFileId nPublishedFileID, bool bHighPriority) { }

	private static SteamAPICall_t _GetAppDependencies(IntPtr self, PublishedFileId nPublishedFileID) { }

	private static bool _GetItemDownloadInfo(IntPtr self, PublishedFileId nPublishedFileID, ref ulong punBytesDownloaded, ref ulong punBytesTotal) { }

	private static bool _GetItemInstallInfo(IntPtr self, PublishedFileId nPublishedFileID, ref ulong punSizeOnDisk, IntPtr pchFolder, uint cchFolderSize, ref uint punTimeStamp) { }

	private static uint _GetItemState(IntPtr self, PublishedFileId nPublishedFileID) { }

	private static ItemUpdateStatus _GetItemUpdateProgress(IntPtr self, UGCUpdateHandle_t handle, ref ulong punBytesProcessed, ref ulong punBytesTotal) { }

	private static uint _GetNumSubscribedItems(IntPtr self) { }

	private static bool _GetQueryUGCAdditionalPreview(IntPtr self, UGCQueryHandle_t handle, uint index, uint previewIndex, IntPtr pchURLOrVideoID, uint cchURLSize, IntPtr pchOriginalFileName, uint cchOriginalFileNameSize, ref ItemPreviewType pPreviewType) { }

	private static bool _GetQueryUGCChildren(IntPtr self, UGCQueryHandle_t handle, uint index, out PublishedFileId[] pvecPublishedFileID, uint cMaxEntries) { }

	private static bool _GetQueryUGCKeyValueTag(IntPtr self, UGCQueryHandle_t handle, uint index, string pchKey, IntPtr pchValue, uint cchValueSize) { }

	private static bool _GetQueryUGCKeyValueTag(IntPtr self, UGCQueryHandle_t handle, uint index, uint keyValueTagIndex, IntPtr pchKey, uint cchKeySize, IntPtr pchValue, uint cchValueSize) { }

	private static bool _GetQueryUGCMetadata(IntPtr self, UGCQueryHandle_t handle, uint index, IntPtr pchMetadata, uint cchMetadatasize) { }

	private static uint _GetQueryUGCNumAdditionalPreviews(IntPtr self, UGCQueryHandle_t handle, uint index) { }

	private static uint _GetQueryUGCNumKeyValueTags(IntPtr self, UGCQueryHandle_t handle, uint index) { }

	private static uint _GetQueryUGCNumTags(IntPtr self, UGCQueryHandle_t handle, uint index) { }

	private static bool _GetQueryUGCPreviewURL(IntPtr self, UGCQueryHandle_t handle, uint index, IntPtr pchURL, uint cchURLSize) { }

	private static bool _GetQueryUGCResult(IntPtr self, UGCQueryHandle_t handle, uint index, ref SteamUGCDetails_t pDetails) { }

	private static bool _GetQueryUGCStatistic(IntPtr self, UGCQueryHandle_t handle, uint index, ItemStatistic eStatType, ref ulong pStatValue) { }

	private static bool _GetQueryUGCTag(IntPtr self, UGCQueryHandle_t handle, uint index, uint indexTag, IntPtr pchValue, uint cchValueSize) { }

	private static bool _GetQueryUGCTagDisplayName(IntPtr self, UGCQueryHandle_t handle, uint index, uint indexTag, IntPtr pchValue, uint cchValueSize) { }

	private static uint _GetSubscribedItems(IntPtr self, out PublishedFileId[] pvecPublishedFileID, uint cMaxEntries) { }

	private static SteamAPICall_t _GetUserItemVote(IntPtr self, PublishedFileId nPublishedFileID) { }

	private static SteamAPICall_t _GetWorkshopEULAStatus(IntPtr self) { }

	private static bool _ReleaseQueryUGCRequest(IntPtr self, UGCQueryHandle_t handle) { }

	private static bool _RemoveAllItemKeyValueTags(IntPtr self, UGCUpdateHandle_t handle) { }

	private static SteamAPICall_t _RemoveAppDependency(IntPtr self, PublishedFileId nPublishedFileID, AppId nAppID) { }

	private static SteamAPICall_t _RemoveDependency(IntPtr self, PublishedFileId nParentPublishedFileID, PublishedFileId nChildPublishedFileID) { }

	private static SteamAPICall_t _RemoveItemFromFavorites(IntPtr self, AppId nAppId, PublishedFileId nPublishedFileID) { }

	private static bool _RemoveItemKeyValueTags(IntPtr self, UGCUpdateHandle_t handle, string pchKey) { }

	private static bool _RemoveItemPreview(IntPtr self, UGCUpdateHandle_t handle, uint index) { }

	private static SteamAPICall_t _SendQueryUGCRequest(IntPtr self, UGCQueryHandle_t handle) { }

	private static bool _SetAllowCachedResponse(IntPtr self, UGCQueryHandle_t handle, uint unMaxAgeSeconds) { }

	private static bool _SetAllowLegacyUpload(IntPtr self, UGCUpdateHandle_t handle, bool bAllowLegacyUpload) { }

	private static bool _SetCloudFileNameFilter(IntPtr self, UGCQueryHandle_t handle, string pMatchCloudFileName) { }

	private static bool _SetItemContent(IntPtr self, UGCUpdateHandle_t handle, string pszContentFolder) { }

	private static bool _SetItemDescription(IntPtr self, UGCUpdateHandle_t handle, string pchDescription) { }

	private static bool _SetItemMetadata(IntPtr self, UGCUpdateHandle_t handle, string pchMetaData) { }

	private static bool _SetItemPreview(IntPtr self, UGCUpdateHandle_t handle, string pszPreviewFile) { }

	private static bool _SetItemTags(IntPtr self, UGCUpdateHandle_t updateHandle, ref SteamParamStringArray_t pTags) { }

	private static bool _SetItemTitle(IntPtr self, UGCUpdateHandle_t handle, string pchTitle) { }

	private static bool _SetItemUpdateLanguage(IntPtr self, UGCUpdateHandle_t handle, string pchLanguage) { }

	private static bool _SetItemVisibility(IntPtr self, UGCUpdateHandle_t handle, RemoteStoragePublishedFileVisibility eVisibility) { }

	private static bool _SetLanguage(IntPtr self, UGCQueryHandle_t handle, string pchLanguage) { }

	private static bool _SetMatchAnyTag(IntPtr self, UGCQueryHandle_t handle, bool bMatchAnyTag) { }

	private static bool _SetRankedByTrendDays(IntPtr self, UGCQueryHandle_t handle, uint unDays) { }

	private static bool _SetReturnAdditionalPreviews(IntPtr self, UGCQueryHandle_t handle, bool bReturnAdditionalPreviews) { }

	private static bool _SetReturnChildren(IntPtr self, UGCQueryHandle_t handle, bool bReturnChildren) { }

	private static bool _SetReturnKeyValueTags(IntPtr self, UGCQueryHandle_t handle, bool bReturnKeyValueTags) { }

	private static bool _SetReturnLongDescription(IntPtr self, UGCQueryHandle_t handle, bool bReturnLongDescription) { }

	private static bool _SetReturnMetadata(IntPtr self, UGCQueryHandle_t handle, bool bReturnMetadata) { }

	private static bool _SetReturnOnlyIDs(IntPtr self, UGCQueryHandle_t handle, bool bReturnOnlyIDs) { }

	private static bool _SetReturnPlaytimeStats(IntPtr self, UGCQueryHandle_t handle, uint unDays) { }

	private static bool _SetReturnTotalOnly(IntPtr self, UGCQueryHandle_t handle, bool bReturnTotalOnly) { }

	private static bool _SetSearchText(IntPtr self, UGCQueryHandle_t handle, string pSearchText) { }

	private static bool _SetTimeCreatedDateRange(IntPtr self, UGCQueryHandle_t handle, RTime32 rtStart, RTime32 rtEnd) { }

	private static bool _SetTimeUpdatedDateRange(IntPtr self, UGCQueryHandle_t handle, RTime32 rtStart, RTime32 rtEnd) { }

	private static SteamAPICall_t _SetUserItemVote(IntPtr self, PublishedFileId nPublishedFileID, bool bVoteUp) { }

	private static bool _ShowWorkshopEULA(IntPtr self) { }

	private static UGCUpdateHandle_t _StartItemUpdate(IntPtr self, AppId nConsumerAppId, PublishedFileId nPublishedFileID) { }

	private static SteamAPICall_t _StartPlaytimeTracking(IntPtr self, out PublishedFileId[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	private static SteamAPICall_t _StopPlaytimeTracking(IntPtr self, out PublishedFileId[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	private static SteamAPICall_t _StopPlaytimeTrackingForAllItems(IntPtr self) { }

	private static SteamAPICall_t _SubmitItemUpdate(IntPtr self, UGCUpdateHandle_t handle, string pchChangeNote) { }

	private static SteamAPICall_t _SubscribeItem(IntPtr self, PublishedFileId nPublishedFileID) { }

	private static void _SuspendDownloads(IntPtr self, bool bSuspend) { }

	private static SteamAPICall_t _UnsubscribeItem(IntPtr self, PublishedFileId nPublishedFileID) { }

	private static bool _UpdateItemPreviewFile(IntPtr self, UGCUpdateHandle_t handle, uint index, string pszPreviewFile) { }

	private static bool _UpdateItemPreviewVideo(IntPtr self, UGCUpdateHandle_t handle, uint index, string pszVideoID) { }

	internal ISteamUGC(bool IsGameServer) { }

	internal CallResult<AddAppDependencyResult_t> AddAppDependency(PublishedFileId nPublishedFileID, AppId nAppID) { }

	internal CallResult<AddUGCDependencyResult_t> AddDependency(PublishedFileId nParentPublishedFileID, PublishedFileId nChildPublishedFileID) { }

	internal bool AddExcludedTag(UGCQueryHandle_t handle, string pTagName) { }

	internal bool AddItemKeyValueTag(UGCUpdateHandle_t handle, string pchKey, string pchValue) { }

	internal bool AddItemPreviewFile(UGCUpdateHandle_t handle, string pszPreviewFile, ItemPreviewType type) { }

	internal bool AddItemPreviewVideo(UGCUpdateHandle_t handle, string pszVideoID) { }

	internal CallResult<UserFavoriteItemsListChanged_t> AddItemToFavorites(AppId nAppId, PublishedFileId nPublishedFileID) { }

	internal bool AddRequiredKeyValueTag(UGCQueryHandle_t handle, string pKey, string pValue) { }

	internal bool AddRequiredTag(UGCQueryHandle_t handle, string pTagName) { }

	internal bool AddRequiredTagGroup(UGCQueryHandle_t handle, ref SteamParamStringArray_t pTagGroups) { }

	internal bool BInitWorkshopForGameServer(DepotId_t unWorkshopDepotID, string pszFolder) { }

	internal CallResult<CreateItemResult_t> CreateItem(AppId nConsumerAppId, WorkshopFileType eFileType) { }

	internal UGCQueryHandle_t CreateQueryAllUGCRequest(UGCQuery eQueryType, UgcType eMatchingeMatchingUGCTypeFileType, AppId nCreatorAppID, AppId nConsumerAppID, uint unPage) { }

	internal UGCQueryHandle_t CreateQueryAllUGCRequest(UGCQuery eQueryType, UgcType eMatchingeMatchingUGCTypeFileType, AppId nCreatorAppID, AppId nConsumerAppID, string pchCursor) { }

	internal UGCQueryHandle_t CreateQueryUGCDetailsRequest(out PublishedFileId[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	internal UGCQueryHandle_t CreateQueryUserUGCRequest(AccountID_t unAccountID, UserUGCList eListType, UgcType eMatchingUGCType, UserUGCListSortOrder eSortOrder, AppId nCreatorAppID, AppId nConsumerAppID, uint unPage) { }

	internal CallResult<DeleteItemResult_t> DeleteItem(PublishedFileId nPublishedFileID) { }

	internal bool DownloadItem(PublishedFileId nPublishedFileID, bool bHighPriority) { }

	internal CallResult<GetAppDependenciesResult_t> GetAppDependencies(PublishedFileId nPublishedFileID) { }

	internal bool GetItemDownloadInfo(PublishedFileId nPublishedFileID, ref ulong punBytesDownloaded, ref ulong punBytesTotal) { }

	internal bool GetItemInstallInfo(PublishedFileId nPublishedFileID, ref ulong punSizeOnDisk, out string pchFolder, ref uint punTimeStamp) { }

	internal uint GetItemState(PublishedFileId nPublishedFileID) { }

	internal ItemUpdateStatus GetItemUpdateProgress(UGCUpdateHandle_t handle, ref ulong punBytesProcessed, ref ulong punBytesTotal) { }

	internal uint GetNumSubscribedItems() { }

	internal bool GetQueryUGCAdditionalPreview(UGCQueryHandle_t handle, uint index, uint previewIndex, out string pchURLOrVideoID, out string pchOriginalFileName, ref ItemPreviewType pPreviewType) { }

	internal bool GetQueryUGCChildren(UGCQueryHandle_t handle, uint index, out PublishedFileId[] pvecPublishedFileID, uint cMaxEntries) { }

	internal bool GetQueryUGCKeyValueTag(UGCQueryHandle_t handle, uint index, string pchKey, out string pchValue) { }

	internal bool GetQueryUGCKeyValueTag(UGCQueryHandle_t handle, uint index, uint keyValueTagIndex, out string pchKey, out string pchValue) { }

	internal bool GetQueryUGCMetadata(UGCQueryHandle_t handle, uint index, out string pchMetadata) { }

	internal uint GetQueryUGCNumAdditionalPreviews(UGCQueryHandle_t handle, uint index) { }

	internal uint GetQueryUGCNumKeyValueTags(UGCQueryHandle_t handle, uint index) { }

	internal uint GetQueryUGCNumTags(UGCQueryHandle_t handle, uint index) { }

	internal bool GetQueryUGCPreviewURL(UGCQueryHandle_t handle, uint index, out string pchURL) { }

	internal bool GetQueryUGCResult(UGCQueryHandle_t handle, uint index, ref SteamUGCDetails_t pDetails) { }

	internal bool GetQueryUGCStatistic(UGCQueryHandle_t handle, uint index, ItemStatistic eStatType, ref ulong pStatValue) { }

	internal bool GetQueryUGCTag(UGCQueryHandle_t handle, uint index, uint indexTag, out string pchValue) { }

	internal bool GetQueryUGCTagDisplayName(UGCQueryHandle_t handle, uint index, uint indexTag, out string pchValue) { }

	public virtual IntPtr GetServerInterfacePointer() { }

	internal uint GetSubscribedItems(out PublishedFileId[] pvecPublishedFileID, uint cMaxEntries) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal CallResult<GetUserItemVoteResult_t> GetUserItemVote(PublishedFileId nPublishedFileID) { }

	internal CallResult<WorkshopEULAStatus_t> GetWorkshopEULAStatus() { }

	internal bool ReleaseQueryUGCRequest(UGCQueryHandle_t handle) { }

	internal bool RemoveAllItemKeyValueTags(UGCUpdateHandle_t handle) { }

	internal CallResult<RemoveAppDependencyResult_t> RemoveAppDependency(PublishedFileId nPublishedFileID, AppId nAppID) { }

	internal CallResult<RemoveUGCDependencyResult_t> RemoveDependency(PublishedFileId nParentPublishedFileID, PublishedFileId nChildPublishedFileID) { }

	internal CallResult<UserFavoriteItemsListChanged_t> RemoveItemFromFavorites(AppId nAppId, PublishedFileId nPublishedFileID) { }

	internal bool RemoveItemKeyValueTags(UGCUpdateHandle_t handle, string pchKey) { }

	internal bool RemoveItemPreview(UGCUpdateHandle_t handle, uint index) { }

	internal CallResult<SteamUGCQueryCompleted_t> SendQueryUGCRequest(UGCQueryHandle_t handle) { }

	internal bool SetAllowCachedResponse(UGCQueryHandle_t handle, uint unMaxAgeSeconds) { }

	internal bool SetAllowLegacyUpload(UGCUpdateHandle_t handle, bool bAllowLegacyUpload) { }

	internal bool SetCloudFileNameFilter(UGCQueryHandle_t handle, string pMatchCloudFileName) { }

	internal bool SetItemContent(UGCUpdateHandle_t handle, string pszContentFolder) { }

	internal bool SetItemDescription(UGCUpdateHandle_t handle, string pchDescription) { }

	internal bool SetItemMetadata(UGCUpdateHandle_t handle, string pchMetaData) { }

	internal bool SetItemPreview(UGCUpdateHandle_t handle, string pszPreviewFile) { }

	internal bool SetItemTags(UGCUpdateHandle_t updateHandle, ref SteamParamStringArray_t pTags) { }

	internal bool SetItemTitle(UGCUpdateHandle_t handle, string pchTitle) { }

	internal bool SetItemUpdateLanguage(UGCUpdateHandle_t handle, string pchLanguage) { }

	internal bool SetItemVisibility(UGCUpdateHandle_t handle, RemoteStoragePublishedFileVisibility eVisibility) { }

	internal bool SetLanguage(UGCQueryHandle_t handle, string pchLanguage) { }

	internal bool SetMatchAnyTag(UGCQueryHandle_t handle, bool bMatchAnyTag) { }

	internal bool SetRankedByTrendDays(UGCQueryHandle_t handle, uint unDays) { }

	internal bool SetReturnAdditionalPreviews(UGCQueryHandle_t handle, bool bReturnAdditionalPreviews) { }

	internal bool SetReturnChildren(UGCQueryHandle_t handle, bool bReturnChildren) { }

	internal bool SetReturnKeyValueTags(UGCQueryHandle_t handle, bool bReturnKeyValueTags) { }

	internal bool SetReturnLongDescription(UGCQueryHandle_t handle, bool bReturnLongDescription) { }

	internal bool SetReturnMetadata(UGCQueryHandle_t handle, bool bReturnMetadata) { }

	internal bool SetReturnOnlyIDs(UGCQueryHandle_t handle, bool bReturnOnlyIDs) { }

	internal bool SetReturnPlaytimeStats(UGCQueryHandle_t handle, uint unDays) { }

	internal bool SetReturnTotalOnly(UGCQueryHandle_t handle, bool bReturnTotalOnly) { }

	internal bool SetSearchText(UGCQueryHandle_t handle, string pSearchText) { }

	internal bool SetTimeCreatedDateRange(UGCQueryHandle_t handle, RTime32 rtStart, RTime32 rtEnd) { }

	internal bool SetTimeUpdatedDateRange(UGCQueryHandle_t handle, RTime32 rtStart, RTime32 rtEnd) { }

	internal CallResult<SetUserItemVoteResult_t> SetUserItemVote(PublishedFileId nPublishedFileID, bool bVoteUp) { }

	internal bool ShowWorkshopEULA() { }

	internal UGCUpdateHandle_t StartItemUpdate(AppId nConsumerAppId, PublishedFileId nPublishedFileID) { }

	internal CallResult<StartPlaytimeTrackingResult_t> StartPlaytimeTracking(out PublishedFileId[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	internal static IntPtr SteamAPI_SteamGameServerUGC_v016() { }

	internal static IntPtr SteamAPI_SteamUGC_v016() { }

	internal CallResult<StopPlaytimeTrackingResult_t> StopPlaytimeTracking(out PublishedFileId[] pvecPublishedFileID, uint unNumPublishedFileIDs) { }

	internal CallResult<StopPlaytimeTrackingResult_t> StopPlaytimeTrackingForAllItems() { }

	internal CallResult<SubmitItemUpdateResult_t> SubmitItemUpdate(UGCUpdateHandle_t handle, string pchChangeNote) { }

	internal CallResult<RemoteStorageSubscribePublishedFileResult_t> SubscribeItem(PublishedFileId nPublishedFileID) { }

	internal void SuspendDownloads(bool bSuspend) { }

	internal CallResult<RemoteStorageUnsubscribePublishedFileResult_t> UnsubscribeItem(PublishedFileId nPublishedFileID) { }

	internal bool UpdateItemPreviewFile(UGCUpdateHandle_t handle, uint index, string pszPreviewFile) { }

	internal bool UpdateItemPreviewVideo(UGCUpdateHandle_t handle, uint index, string pszVideoID) { }

}

