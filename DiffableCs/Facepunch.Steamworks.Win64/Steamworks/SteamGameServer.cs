namespace Steamworks;

internal static class SteamGameServer
{
	public static class Native
	{

		public static HSteamPipe SteamGameServer_GetHSteamPipe() { }

		public static void SteamGameServer_RunCallbacks() { }

		public static void SteamGameServer_Shutdown() { }

	}


	internal static HSteamPipe GetHSteamPipe() { }

	internal static void RunCallbacks() { }

	internal static void Shutdown() { }

}

