namespace Steamworks;

internal class ISteamMatchmakingPingResponse : SteamInterface
{

	private static void _ServerFailedToRespond(IntPtr self) { }

	private static void _ServerResponded(IntPtr self, ref gameserveritem_t server) { }

	internal ISteamMatchmakingPingResponse(bool IsGameServer) { }

	internal void ServerFailedToRespond() { }

	internal void ServerResponded(ref gameserveritem_t server) { }

}

