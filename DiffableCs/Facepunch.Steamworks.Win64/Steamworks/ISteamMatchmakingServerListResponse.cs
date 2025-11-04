namespace Steamworks;

internal class ISteamMatchmakingServerListResponse : SteamInterface
{

	private static void _RefreshComplete(IntPtr self, HServerListRequest hRequest, MatchMakingServerResponse response) { }

	private static void _ServerFailedToRespond(IntPtr self, HServerListRequest hRequest, int iServer) { }

	private static void _ServerResponded(IntPtr self, HServerListRequest hRequest, int iServer) { }

	internal ISteamMatchmakingServerListResponse(bool IsGameServer) { }

	internal void RefreshComplete(HServerListRequest hRequest, MatchMakingServerResponse response) { }

	internal void ServerFailedToRespond(HServerListRequest hRequest, int iServer) { }

	internal void ServerResponded(HServerListRequest hRequest, int iServer) { }

}

