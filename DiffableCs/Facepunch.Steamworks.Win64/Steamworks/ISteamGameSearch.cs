namespace Steamworks;

internal class ISteamGameSearch : SteamInterface
{

	private static GameSearchErrorCode_t _AcceptGame(IntPtr self) { }

	private static GameSearchErrorCode_t _AddGameSearchParams(IntPtr self, string pchKeyToFind, string pchValuesToFind) { }

	private static GameSearchErrorCode_t _CancelRequestPlayersForGame(IntPtr self) { }

	private static GameSearchErrorCode_t _DeclineGame(IntPtr self) { }

	private static GameSearchErrorCode_t _EndGame(IntPtr self, ulong ullUniqueGameID) { }

	private static GameSearchErrorCode_t _EndGameSearch(IntPtr self) { }

	private static GameSearchErrorCode_t _HostConfirmGameStart(IntPtr self, ulong ullUniqueGameID) { }

	private static GameSearchErrorCode_t _RequestPlayersForGame(IntPtr self, int nPlayerMin, int nPlayerMax, int nMaxTeamSize) { }

	private static GameSearchErrorCode_t _RetrieveConnectionDetails(IntPtr self, SteamId steamIDHost, IntPtr pchConnectionDetails, int cubConnectionDetails) { }

	private static GameSearchErrorCode_t _SearchForGameSolo(IntPtr self, int nPlayerMin, int nPlayerMax) { }

	private static GameSearchErrorCode_t _SearchForGameWithLobby(IntPtr self, SteamId steamIDLobby, int nPlayerMin, int nPlayerMax) { }

	private static GameSearchErrorCode_t _SetConnectionDetails(IntPtr self, string pchConnectionDetails, int cubConnectionDetails) { }

	private static GameSearchErrorCode_t _SetGameHostParams(IntPtr self, string pchKey, string pchValue) { }

	private static GameSearchErrorCode_t _SubmitPlayerResult(IntPtr self, ulong ullUniqueGameID, SteamId steamIDPlayer, PlayerResult_t EPlayerResult) { }

	internal ISteamGameSearch(bool IsGameServer) { }

	internal GameSearchErrorCode_t AcceptGame() { }

	internal GameSearchErrorCode_t AddGameSearchParams(string pchKeyToFind, string pchValuesToFind) { }

	internal GameSearchErrorCode_t CancelRequestPlayersForGame() { }

	internal GameSearchErrorCode_t DeclineGame() { }

	internal GameSearchErrorCode_t EndGame(ulong ullUniqueGameID) { }

	internal GameSearchErrorCode_t EndGameSearch() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal GameSearchErrorCode_t HostConfirmGameStart(ulong ullUniqueGameID) { }

	internal GameSearchErrorCode_t RequestPlayersForGame(int nPlayerMin, int nPlayerMax, int nMaxTeamSize) { }

	internal GameSearchErrorCode_t RetrieveConnectionDetails(SteamId steamIDHost, out string pchConnectionDetails) { }

	internal GameSearchErrorCode_t SearchForGameSolo(int nPlayerMin, int nPlayerMax) { }

	internal GameSearchErrorCode_t SearchForGameWithLobby(SteamId steamIDLobby, int nPlayerMin, int nPlayerMax) { }

	internal GameSearchErrorCode_t SetConnectionDetails(string pchConnectionDetails, int cubConnectionDetails) { }

	internal GameSearchErrorCode_t SetGameHostParams(string pchKey, string pchValue) { }

	internal static IntPtr SteamAPI_SteamGameSearch_v001() { }

	internal GameSearchErrorCode_t SubmitPlayerResult(ulong ullUniqueGameID, SteamId steamIDPlayer, PlayerResult_t EPlayerResult) { }

}

