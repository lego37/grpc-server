namespace Steamworks;

internal class ISteamMatchmakingServers : SteamInterface
{

	private static void _CancelQuery(IntPtr self, HServerListRequest hRequest) { }

	private static void _CancelServerQuery(IntPtr self, HServerQuery hServerQuery) { }

	private static int _GetServerCount(IntPtr self, HServerListRequest hRequest) { }

	private static IntPtr _GetServerDetails(IntPtr self, HServerListRequest hRequest, int iServer) { }

	private static bool _IsRefreshing(IntPtr self, HServerListRequest hRequest) { }

	private static HServerQuery _PingServer(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse) { }

	private static HServerQuery _PlayerDetails(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse) { }

	private static void _RefreshQuery(IntPtr self, HServerListRequest hRequest) { }

	private static void _RefreshServer(IntPtr self, HServerListRequest hRequest, int iServer) { }

	private static void _ReleaseRequest(IntPtr self, HServerListRequest hServerListRequest) { }

	private static HServerListRequest _RequestFavoritesServerList(IntPtr self, AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	private static HServerListRequest _RequestFriendsServerList(IntPtr self, AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	private static HServerListRequest _RequestHistoryServerList(IntPtr self, AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	private static HServerListRequest _RequestInternetServerList(IntPtr self, AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	private static HServerListRequest _RequestLANServerList(IntPtr self, AppId iApp, IntPtr pRequestServersResponse) { }

	private static HServerListRequest _RequestSpectatorServerList(IntPtr self, AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	private static HServerQuery _ServerRules(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse) { }

	internal ISteamMatchmakingServers(bool IsGameServer) { }

	internal void CancelQuery(HServerListRequest hRequest) { }

	internal void CancelServerQuery(HServerQuery hServerQuery) { }

	internal int GetServerCount(HServerListRequest hRequest) { }

	internal gameserveritem_t GetServerDetails(HServerListRequest hRequest, int iServer) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal bool IsRefreshing(HServerListRequest hRequest) { }

	internal HServerQuery PingServer(uint unIP, ushort usPort, IntPtr pRequestServersResponse) { }

	internal HServerQuery PlayerDetails(uint unIP, ushort usPort, IntPtr pRequestServersResponse) { }

	internal void RefreshQuery(HServerListRequest hRequest) { }

	internal void RefreshServer(HServerListRequest hRequest, int iServer) { }

	internal void ReleaseRequest(HServerListRequest hServerListRequest) { }

	internal HServerListRequest RequestFavoritesServerList(AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	internal HServerListRequest RequestFriendsServerList(AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	internal HServerListRequest RequestHistoryServerList(AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	internal HServerListRequest RequestInternetServerList(AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	internal HServerListRequest RequestLANServerList(AppId iApp, IntPtr pRequestServersResponse) { }

	internal HServerListRequest RequestSpectatorServerList(AppId iApp, out MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { }

	internal HServerQuery ServerRules(uint unIP, ushort usPort, IntPtr pRequestServersResponse) { }

	internal static IntPtr SteamAPI_SteamMatchmakingServers_v002() { }

}

