namespace Steamworks;

internal class ISteamFriends : SteamInterface
{

	private static void _ActivateGameOverlay(IntPtr self, string pchDialog) { }

	private static void _ActivateGameOverlayInviteDialog(IntPtr self, SteamId steamIDLobby) { }

	private static void _ActivateGameOverlayInviteDialogConnectString(IntPtr self, string pchConnectString) { }

	private static void _ActivateGameOverlayRemotePlayTogetherInviteDialog(IntPtr self, SteamId steamIDLobby) { }

	private static void _ActivateGameOverlayToStore(IntPtr self, AppId nAppID, OverlayToStoreFlag eFlag) { }

	private static void _ActivateGameOverlayToUser(IntPtr self, string pchDialog, SteamId steamID) { }

	private static void _ActivateGameOverlayToWebPage(IntPtr self, string pchURL, ActivateGameOverlayToWebPageMode eMode) { }

	private static bool _BHasEquippedProfileItem(IntPtr self, SteamId steamID, CommunityProfileItemType itemType) { }

	private static void _ClearRichPresence(IntPtr self) { }

	private static bool _CloseClanChatWindowInSteam(IntPtr self, SteamId steamIDClanChat) { }

	private static SteamAPICall_t _DownloadClanActivityCounts(IntPtr self, out SteamId[] psteamIDClans, int cClansToRequest) { }

	private static SteamAPICall_t _EnumerateFollowingList(IntPtr self, uint unStartIndex) { }

	private static SteamId _GetChatMemberByIndex(IntPtr self, SteamId steamIDClan, int iUser) { }

	private static bool _GetClanActivityCounts(IntPtr self, SteamId steamIDClan, ref int pnOnline, ref int pnInGame, ref int pnChatting) { }

	private static SteamId _GetClanByIndex(IntPtr self, int iClan) { }

	private static int _GetClanChatMemberCount(IntPtr self, SteamId steamIDClan) { }

	private static int _GetClanChatMessage(IntPtr self, SteamId steamIDClanChat, int iMessage, IntPtr prgchText, int cchTextMax, ref ChatEntryType peChatEntryType, ref SteamId psteamidChatter) { }

	private static int _GetClanCount(IntPtr self) { }

	private static Utf8StringPointer _GetClanName(IntPtr self, SteamId steamIDClan) { }

	private static SteamId _GetClanOfficerByIndex(IntPtr self, SteamId steamIDClan, int iOfficer) { }

	private static int _GetClanOfficerCount(IntPtr self, SteamId steamIDClan) { }

	private static SteamId _GetClanOwner(IntPtr self, SteamId steamIDClan) { }

	private static Utf8StringPointer _GetClanTag(IntPtr self, SteamId steamIDClan) { }

	private static SteamId _GetCoplayFriend(IntPtr self, int iCoplayFriend) { }

	private static int _GetCoplayFriendCount(IntPtr self) { }

	private static SteamAPICall_t _GetFollowerCount(IntPtr self, SteamId steamID) { }

	private static SteamId _GetFriendByIndex(IntPtr self, int iFriend, int iFriendFlags) { }

	private static AppId _GetFriendCoplayGame(IntPtr self, SteamId steamIDFriend) { }

	private static int _GetFriendCoplayTime(IntPtr self, SteamId steamIDFriend) { }

	private static int _GetFriendCount(IntPtr self, int iFriendFlags) { }

	private static int _GetFriendCountFromSource(IntPtr self, SteamId steamIDSource) { }

	private static SteamId _GetFriendFromSourceByIndex(IntPtr self, SteamId steamIDSource, int iFriend) { }

	private static bool _GetFriendGamePlayed(IntPtr self, SteamId steamIDFriend, ref FriendGameInfo_t pFriendGameInfo) { }

	private static int _GetFriendMessage(IntPtr self, SteamId steamIDFriend, int iMessageID, IntPtr pvData, int cubData, ref ChatEntryType peChatEntryType) { }

	private static Utf8StringPointer _GetFriendPersonaName(IntPtr self, SteamId steamIDFriend) { }

	private static Utf8StringPointer _GetFriendPersonaNameHistory(IntPtr self, SteamId steamIDFriend, int iPersonaName) { }

	private static FriendState _GetFriendPersonaState(IntPtr self, SteamId steamIDFriend) { }

	private static Relationship _GetFriendRelationship(IntPtr self, SteamId steamIDFriend) { }

	private static Utf8StringPointer _GetFriendRichPresence(IntPtr self, SteamId steamIDFriend, string pchKey) { }

	private static Utf8StringPointer _GetFriendRichPresenceKeyByIndex(IntPtr self, SteamId steamIDFriend, int iKey) { }

	private static int _GetFriendRichPresenceKeyCount(IntPtr self, SteamId steamIDFriend) { }

	private static int _GetFriendsGroupCount(IntPtr self) { }

	private static FriendsGroupID_t _GetFriendsGroupIDByIndex(IntPtr self, int iFG) { }

	private static int _GetFriendsGroupMembersCount(IntPtr self, FriendsGroupID_t friendsGroupID) { }

	private static void _GetFriendsGroupMembersList(IntPtr self, FriendsGroupID_t friendsGroupID, out SteamId[] pOutSteamIDMembers, int nMembersCount) { }

	private static Utf8StringPointer _GetFriendsGroupName(IntPtr self, FriendsGroupID_t friendsGroupID) { }

	private static int _GetFriendSteamLevel(IntPtr self, SteamId steamIDFriend) { }

	private static int _GetLargeFriendAvatar(IntPtr self, SteamId steamIDFriend) { }

	private static int _GetMediumFriendAvatar(IntPtr self, SteamId steamIDFriend) { }

	private static int _GetNumChatsWithUnreadPriorityMessages(IntPtr self) { }

	private static Utf8StringPointer _GetPersonaName(IntPtr self) { }

	private static FriendState _GetPersonaState(IntPtr self) { }

	private static Utf8StringPointer _GetPlayerNickname(IntPtr self, SteamId steamIDPlayer) { }

	private static Utf8StringPointer _GetProfileItemPropertyString(IntPtr self, SteamId steamID, CommunityProfileItemType itemType, CommunityProfileItemProperty prop) { }

	private static uint _GetProfileItemPropertyUint(IntPtr self, SteamId steamID, CommunityProfileItemType itemType, CommunityProfileItemProperty prop) { }

	private static int _GetSmallFriendAvatar(IntPtr self, SteamId steamIDFriend) { }

	private static uint _GetUserRestrictions(IntPtr self) { }

	private static bool _HasFriend(IntPtr self, SteamId steamIDFriend, int iFriendFlags) { }

	private static bool _InviteUserToGame(IntPtr self, SteamId steamIDFriend, string pchConnectString) { }

	private static bool _IsClanChatAdmin(IntPtr self, SteamId steamIDClanChat, SteamId steamIDUser) { }

	private static bool _IsClanChatWindowOpenInSteam(IntPtr self, SteamId steamIDClanChat) { }

	private static bool _IsClanOfficialGameGroup(IntPtr self, SteamId steamIDClan) { }

	private static bool _IsClanPublic(IntPtr self, SteamId steamIDClan) { }

	private static SteamAPICall_t _IsFollowing(IntPtr self, SteamId steamID) { }

	private static bool _IsUserInSource(IntPtr self, SteamId steamIDUser, SteamId steamIDSource) { }

	private static SteamAPICall_t _JoinClanChatRoom(IntPtr self, SteamId steamIDClan) { }

	private static bool _LeaveClanChatRoom(IntPtr self, SteamId steamIDClan) { }

	private static bool _OpenClanChatWindowInSteam(IntPtr self, SteamId steamIDClanChat) { }

	private static bool _RegisterProtocolInOverlayBrowser(IntPtr self, string pchProtocol) { }

	private static bool _ReplyToFriendMessage(IntPtr self, SteamId steamIDFriend, string pchMsgToSend) { }

	private static SteamAPICall_t _RequestClanOfficerList(IntPtr self, SteamId steamIDClan) { }

	private static SteamAPICall_t _RequestEquippedProfileItems(IntPtr self, SteamId steamID) { }

	private static void _RequestFriendRichPresence(IntPtr self, SteamId steamIDFriend) { }

	private static bool _RequestUserInformation(IntPtr self, SteamId steamIDUser, bool bRequireNameOnly) { }

	private static bool _SendClanChatMessage(IntPtr self, SteamId steamIDClanChat, string pchText) { }

	private static void _SetInGameVoiceSpeaking(IntPtr self, SteamId steamIDUser, bool bSpeaking) { }

	private static bool _SetListenForFriendsMessages(IntPtr self, bool bInterceptEnabled) { }

	private static SteamAPICall_t _SetPersonaName(IntPtr self, string pchPersonaName) { }

	private static void _SetPlayedWith(IntPtr self, SteamId steamIDUserPlayedWith) { }

	private static bool _SetRichPresence(IntPtr self, string pchKey, string pchValue) { }

	internal ISteamFriends(bool IsGameServer) { }

	internal void ActivateGameOverlay(string pchDialog) { }

	internal void ActivateGameOverlayInviteDialog(SteamId steamIDLobby) { }

	internal void ActivateGameOverlayInviteDialogConnectString(string pchConnectString) { }

	internal void ActivateGameOverlayRemotePlayTogetherInviteDialog(SteamId steamIDLobby) { }

	internal void ActivateGameOverlayToStore(AppId nAppID, OverlayToStoreFlag eFlag) { }

	internal void ActivateGameOverlayToUser(string pchDialog, SteamId steamID) { }

	internal void ActivateGameOverlayToWebPage(string pchURL, ActivateGameOverlayToWebPageMode eMode) { }

	internal bool BHasEquippedProfileItem(SteamId steamID, CommunityProfileItemType itemType) { }

	internal void ClearRichPresence() { }

	internal bool CloseClanChatWindowInSteam(SteamId steamIDClanChat) { }

	internal CallResult<DownloadClanActivityCountsResult_t> DownloadClanActivityCounts(out SteamId[] psteamIDClans, int cClansToRequest) { }

	internal CallResult<FriendsEnumerateFollowingList_t> EnumerateFollowingList(uint unStartIndex) { }

	internal SteamId GetChatMemberByIndex(SteamId steamIDClan, int iUser) { }

	internal bool GetClanActivityCounts(SteamId steamIDClan, ref int pnOnline, ref int pnInGame, ref int pnChatting) { }

	internal SteamId GetClanByIndex(int iClan) { }

	internal int GetClanChatMemberCount(SteamId steamIDClan) { }

	internal int GetClanChatMessage(SteamId steamIDClanChat, int iMessage, IntPtr prgchText, int cchTextMax, ref ChatEntryType peChatEntryType, ref SteamId psteamidChatter) { }

	internal int GetClanCount() { }

	internal string GetClanName(SteamId steamIDClan) { }

	internal SteamId GetClanOfficerByIndex(SteamId steamIDClan, int iOfficer) { }

	internal int GetClanOfficerCount(SteamId steamIDClan) { }

	internal SteamId GetClanOwner(SteamId steamIDClan) { }

	internal string GetClanTag(SteamId steamIDClan) { }

	internal SteamId GetCoplayFriend(int iCoplayFriend) { }

	internal int GetCoplayFriendCount() { }

	internal CallResult<FriendsGetFollowerCount_t> GetFollowerCount(SteamId steamID) { }

	internal SteamId GetFriendByIndex(int iFriend, int iFriendFlags) { }

	internal AppId GetFriendCoplayGame(SteamId steamIDFriend) { }

	internal int GetFriendCoplayTime(SteamId steamIDFriend) { }

	internal int GetFriendCount(int iFriendFlags) { }

	internal int GetFriendCountFromSource(SteamId steamIDSource) { }

	internal SteamId GetFriendFromSourceByIndex(SteamId steamIDSource, int iFriend) { }

	internal bool GetFriendGamePlayed(SteamId steamIDFriend, ref FriendGameInfo_t pFriendGameInfo) { }

	internal int GetFriendMessage(SteamId steamIDFriend, int iMessageID, IntPtr pvData, int cubData, ref ChatEntryType peChatEntryType) { }

	internal string GetFriendPersonaName(SteamId steamIDFriend) { }

	internal string GetFriendPersonaNameHistory(SteamId steamIDFriend, int iPersonaName) { }

	internal FriendState GetFriendPersonaState(SteamId steamIDFriend) { }

	internal Relationship GetFriendRelationship(SteamId steamIDFriend) { }

	internal string GetFriendRichPresence(SteamId steamIDFriend, string pchKey) { }

	internal string GetFriendRichPresenceKeyByIndex(SteamId steamIDFriend, int iKey) { }

	internal int GetFriendRichPresenceKeyCount(SteamId steamIDFriend) { }

	internal int GetFriendsGroupCount() { }

	internal FriendsGroupID_t GetFriendsGroupIDByIndex(int iFG) { }

	internal int GetFriendsGroupMembersCount(FriendsGroupID_t friendsGroupID) { }

	internal void GetFriendsGroupMembersList(FriendsGroupID_t friendsGroupID, out SteamId[] pOutSteamIDMembers, int nMembersCount) { }

	internal string GetFriendsGroupName(FriendsGroupID_t friendsGroupID) { }

	internal int GetFriendSteamLevel(SteamId steamIDFriend) { }

	internal int GetLargeFriendAvatar(SteamId steamIDFriend) { }

	internal int GetMediumFriendAvatar(SteamId steamIDFriend) { }

	internal int GetNumChatsWithUnreadPriorityMessages() { }

	internal string GetPersonaName() { }

	internal FriendState GetPersonaState() { }

	internal string GetPlayerNickname(SteamId steamIDPlayer) { }

	internal string GetProfileItemPropertyString(SteamId steamID, CommunityProfileItemType itemType, CommunityProfileItemProperty prop) { }

	internal uint GetProfileItemPropertyUint(SteamId steamID, CommunityProfileItemType itemType, CommunityProfileItemProperty prop) { }

	internal int GetSmallFriendAvatar(SteamId steamIDFriend) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal uint GetUserRestrictions() { }

	internal bool HasFriend(SteamId steamIDFriend, int iFriendFlags) { }

	internal bool InviteUserToGame(SteamId steamIDFriend, string pchConnectString) { }

	internal bool IsClanChatAdmin(SteamId steamIDClanChat, SteamId steamIDUser) { }

	internal bool IsClanChatWindowOpenInSteam(SteamId steamIDClanChat) { }

	internal bool IsClanOfficialGameGroup(SteamId steamIDClan) { }

	internal bool IsClanPublic(SteamId steamIDClan) { }

	internal CallResult<FriendsIsFollowing_t> IsFollowing(SteamId steamID) { }

	internal bool IsUserInSource(SteamId steamIDUser, SteamId steamIDSource) { }

	internal CallResult<JoinClanChatRoomCompletionResult_t> JoinClanChatRoom(SteamId steamIDClan) { }

	internal bool LeaveClanChatRoom(SteamId steamIDClan) { }

	internal bool OpenClanChatWindowInSteam(SteamId steamIDClanChat) { }

	internal bool RegisterProtocolInOverlayBrowser(string pchProtocol) { }

	internal bool ReplyToFriendMessage(SteamId steamIDFriend, string pchMsgToSend) { }

	internal CallResult<ClanOfficerListResponse_t> RequestClanOfficerList(SteamId steamIDClan) { }

	internal CallResult<EquippedProfileItems_t> RequestEquippedProfileItems(SteamId steamID) { }

	internal void RequestFriendRichPresence(SteamId steamIDFriend) { }

	internal bool RequestUserInformation(SteamId steamIDUser, bool bRequireNameOnly) { }

	internal bool SendClanChatMessage(SteamId steamIDClanChat, string pchText) { }

	internal void SetInGameVoiceSpeaking(SteamId steamIDUser, bool bSpeaking) { }

	internal bool SetListenForFriendsMessages(bool bInterceptEnabled) { }

	internal CallResult<SetPersonaNameResponse_t> SetPersonaName(string pchPersonaName) { }

	internal void SetPlayedWith(SteamId steamIDUserPlayedWith) { }

	internal bool SetRichPresence(string pchKey, string pchValue) { }

	internal static IntPtr SteamAPI_SteamFriends_v017() { }

}

