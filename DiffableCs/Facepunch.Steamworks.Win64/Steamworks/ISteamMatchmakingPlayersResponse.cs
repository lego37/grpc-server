namespace Steamworks;

internal class ISteamMatchmakingPlayersResponse : SteamInterface
{

	private static void _AddPlayerToList(IntPtr self, string pchName, int nScore, float flTimePlayed) { }

	private static void _PlayersFailedToRespond(IntPtr self) { }

	private static void _PlayersRefreshComplete(IntPtr self) { }

	internal ISteamMatchmakingPlayersResponse(bool IsGameServer) { }

	internal void AddPlayerToList(string pchName, int nScore, float flTimePlayed) { }

	internal void PlayersFailedToRespond() { }

	internal void PlayersRefreshComplete() { }

}

