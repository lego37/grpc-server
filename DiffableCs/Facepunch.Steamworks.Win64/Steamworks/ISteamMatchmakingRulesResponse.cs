namespace Steamworks;

internal class ISteamMatchmakingRulesResponse : SteamInterface
{

	private static void _RulesFailedToRespond(IntPtr self) { }

	private static void _RulesRefreshComplete(IntPtr self) { }

	private static void _RulesResponded(IntPtr self, string pchRule, string pchValue) { }

	internal ISteamMatchmakingRulesResponse(bool IsGameServer) { }

	internal void RulesFailedToRespond() { }

	internal void RulesRefreshComplete() { }

	internal void RulesResponded(string pchRule, string pchValue) { }

}

