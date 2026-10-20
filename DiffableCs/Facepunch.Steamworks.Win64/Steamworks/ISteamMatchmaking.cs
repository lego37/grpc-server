namespace Steamworks;

internal class ISteamMatchmaking : SteamInterface
{

	private static int _AddFavoriteGame(IntPtr self, AppId nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags, uint rTime32LastPlayedOnServer) { }

	private static void _AddRequestLobbyListCompatibleMembersFilter(IntPtr self, SteamId steamIDLobby) { }

	private static void _AddRequestLobbyListDistanceFilter(IntPtr self, LobbyDistanceFilter eLobbyDistanceFilter) { }

	private static void _AddRequestLobbyListFilterSlotsAvailable(IntPtr self, int nSlotsAvailable) { }

	private static void _AddRequestLobbyListNearValueFilter(IntPtr self, string pchKeyToMatch, int nValueToBeCloseTo) { }

	private static void _AddRequestLobbyListNumericalFilter(IntPtr self, string pchKeyToMatch, int nValueToMatch, LobbyComparison eComparisonType) { }

	private static void _AddRequestLobbyListResultCountFilter(IntPtr self, int cMaxResults) { }

	private static void _AddRequestLobbyListStringFilter(IntPtr self, string pchKeyToMatch, string pchValueToMatch, LobbyComparison eComparisonType) { }

	private static SteamAPICall_t _CreateLobby(IntPtr self, LobbyType eLobbyType, int cMaxMembers) { }

	private static bool _DeleteLobbyData(IntPtr self, SteamId steamIDLobby, string pchKey) { }

	private static bool _GetFavoriteGame(IntPtr self, int iGame, ref AppId pnAppID, ref uint pnIP, ref ushort pnConnPort, ref ushort pnQueryPort, ref uint punFlags, ref uint pRTime32LastPlayedOnServer) { }

	private static int _GetFavoriteGameCount(IntPtr self) { }

	private static SteamId _GetLobbyByIndex(IntPtr self, int iLobby) { }

	private static int _GetLobbyChatEntry(IntPtr self, SteamId steamIDLobby, int iChatID, ref SteamId pSteamIDUser, IntPtr pvData, int cubData, ref ChatEntryType peChatEntryType) { }

	private static Utf8StringPointer _GetLobbyData(IntPtr self, SteamId steamIDLobby, string pchKey) { }

	private static bool _GetLobbyDataByIndex(IntPtr self, SteamId steamIDLobby, int iLobbyData, IntPtr pchKey, int cchKeyBufferSize, IntPtr pchValue, int cchValueBufferSize) { }

	private static int _GetLobbyDataCount(IntPtr self, SteamId steamIDLobby) { }

	private static bool _GetLobbyGameServer(IntPtr self, SteamId steamIDLobby, ref uint punGameServerIP, ref ushort punGameServerPort, ref SteamId psteamIDGameServer) { }

	private static SteamId _GetLobbyMemberByIndex(IntPtr self, SteamId steamIDLobby, int iMember) { }

	private static Utf8StringPointer _GetLobbyMemberData(IntPtr self, SteamId steamIDLobby, SteamId steamIDUser, string pchKey) { }

	private static int _GetLobbyMemberLimit(IntPtr self, SteamId steamIDLobby) { }

	private static SteamId _GetLobbyOwner(IntPtr self, SteamId steamIDLobby) { }

	private static int _GetNumLobbyMembers(IntPtr self, SteamId steamIDLobby) { }

	private static bool _InviteUserToLobby(IntPtr self, SteamId steamIDLobby, SteamId steamIDInvitee) { }

	private static SteamAPICall_t _JoinLobby(IntPtr self, SteamId steamIDLobby) { }

	private static void _LeaveLobby(IntPtr self, SteamId steamIDLobby) { }

	private static bool _RemoveFavoriteGame(IntPtr self, AppId nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags) { }

	private static bool _RequestLobbyData(IntPtr self, SteamId steamIDLobby) { }

	private static SteamAPICall_t _RequestLobbyList(IntPtr self) { }

	private static bool _SendLobbyChatMsg(IntPtr self, SteamId steamIDLobby, IntPtr pvMsgBody, int cubMsgBody) { }

	private static bool _SetLinkedLobby(IntPtr self, SteamId steamIDLobby, SteamId steamIDLobbyDependent) { }

	private static bool _SetLobbyData(IntPtr self, SteamId steamIDLobby, string pchKey, string pchValue) { }

	private static void _SetLobbyGameServer(IntPtr self, SteamId steamIDLobby, uint unGameServerIP, ushort unGameServerPort, SteamId steamIDGameServer) { }

	private static bool _SetLobbyJoinable(IntPtr self, SteamId steamIDLobby, bool bLobbyJoinable) { }

	private static void _SetLobbyMemberData(IntPtr self, SteamId steamIDLobby, string pchKey, string pchValue) { }

	private static bool _SetLobbyMemberLimit(IntPtr self, SteamId steamIDLobby, int cMaxMembers) { }

	private static bool _SetLobbyOwner(IntPtr self, SteamId steamIDLobby, SteamId steamIDNewOwner) { }

	private static bool _SetLobbyType(IntPtr self, SteamId steamIDLobby, LobbyType eLobbyType) { }

	internal ISteamMatchmaking(bool IsGameServer) { }

	internal int AddFavoriteGame(AppId nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags, uint rTime32LastPlayedOnServer) { }

	internal void AddRequestLobbyListCompatibleMembersFilter(SteamId steamIDLobby) { }

	internal void AddRequestLobbyListDistanceFilter(LobbyDistanceFilter eLobbyDistanceFilter) { }

	internal void AddRequestLobbyListFilterSlotsAvailable(int nSlotsAvailable) { }

	internal void AddRequestLobbyListNearValueFilter(string pchKeyToMatch, int nValueToBeCloseTo) { }

	internal void AddRequestLobbyListNumericalFilter(string pchKeyToMatch, int nValueToMatch, LobbyComparison eComparisonType) { }

	internal void AddRequestLobbyListResultCountFilter(int cMaxResults) { }

	internal void AddRequestLobbyListStringFilter(string pchKeyToMatch, string pchValueToMatch, LobbyComparison eComparisonType) { }

	internal CallResult<LobbyCreated_t> CreateLobby(LobbyType eLobbyType, int cMaxMembers) { }

	internal bool DeleteLobbyData(SteamId steamIDLobby, string pchKey) { }

	internal bool GetFavoriteGame(int iGame, ref AppId pnAppID, ref uint pnIP, ref ushort pnConnPort, ref ushort pnQueryPort, ref uint punFlags, ref uint pRTime32LastPlayedOnServer) { }

	internal int GetFavoriteGameCount() { }

	internal SteamId GetLobbyByIndex(int iLobby) { }

	internal int GetLobbyChatEntry(SteamId steamIDLobby, int iChatID, ref SteamId pSteamIDUser, IntPtr pvData, int cubData, ref ChatEntryType peChatEntryType) { }

	internal string GetLobbyData(SteamId steamIDLobby, string pchKey) { }

	internal bool GetLobbyDataByIndex(SteamId steamIDLobby, int iLobbyData, out string pchKey, out string pchValue) { }

	internal int GetLobbyDataCount(SteamId steamIDLobby) { }

	internal bool GetLobbyGameServer(SteamId steamIDLobby, ref uint punGameServerIP, ref ushort punGameServerPort, ref SteamId psteamIDGameServer) { }

	internal SteamId GetLobbyMemberByIndex(SteamId steamIDLobby, int iMember) { }

	internal string GetLobbyMemberData(SteamId steamIDLobby, SteamId steamIDUser, string pchKey) { }

	internal int GetLobbyMemberLimit(SteamId steamIDLobby) { }

	internal SteamId GetLobbyOwner(SteamId steamIDLobby) { }

	internal int GetNumLobbyMembers(SteamId steamIDLobby) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool InviteUserToLobby(SteamId steamIDLobby, SteamId steamIDInvitee) { }

	internal CallResult<LobbyEnter_t> JoinLobby(SteamId steamIDLobby) { }

	internal void LeaveLobby(SteamId steamIDLobby) { }

	internal bool RemoveFavoriteGame(AppId nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags) { }

	internal bool RequestLobbyData(SteamId steamIDLobby) { }

	internal CallResult<LobbyMatchList_t> RequestLobbyList() { }

	internal bool SendLobbyChatMsg(SteamId steamIDLobby, IntPtr pvMsgBody, int cubMsgBody) { }

	internal bool SetLinkedLobby(SteamId steamIDLobby, SteamId steamIDLobbyDependent) { }

	internal bool SetLobbyData(SteamId steamIDLobby, string pchKey, string pchValue) { }

	internal void SetLobbyGameServer(SteamId steamIDLobby, uint unGameServerIP, ushort unGameServerPort, SteamId steamIDGameServer) { }

	internal bool SetLobbyJoinable(SteamId steamIDLobby, bool bLobbyJoinable) { }

	internal void SetLobbyMemberData(SteamId steamIDLobby, string pchKey, string pchValue) { }

	internal bool SetLobbyMemberLimit(SteamId steamIDLobby, int cMaxMembers) { }

	internal bool SetLobbyOwner(SteamId steamIDLobby, SteamId steamIDNewOwner) { }

	internal bool SetLobbyType(SteamId steamIDLobby, LobbyType eLobbyType) { }

	internal static IntPtr SteamAPI_SteamMatchmaking_v009() { }

}

