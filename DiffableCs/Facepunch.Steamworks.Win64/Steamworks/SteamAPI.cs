namespace Steamworks;

internal static class SteamAPI
{
	public static class Native
	{

		public static HSteamPipe SteamAPI_GetHSteamPipe() { }

		public static bool SteamAPI_Init() { }

		public static bool SteamAPI_RestartAppIfNecessary(uint unOwnAppID) { }

		public static void SteamAPI_Shutdown() { }

	}


	internal static HSteamPipe GetHSteamPipe() { }

	internal static bool Init() { }

	internal static bool RestartAppIfNecessary(uint unOwnAppID) { }

	internal static void Shutdown() { }

}

