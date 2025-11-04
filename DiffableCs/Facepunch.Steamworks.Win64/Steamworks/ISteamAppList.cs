namespace Steamworks;

internal class ISteamAppList : SteamInterface
{

	private static int _GetAppBuildId(IntPtr self, AppId nAppID) { }

	private static int _GetAppInstallDir(IntPtr self, AppId nAppID, IntPtr pchDirectory, int cchNameMax) { }

	private static int _GetAppName(IntPtr self, AppId nAppID, IntPtr pchName, int cchNameMax) { }

	private static uint _GetInstalledApps(IntPtr self, out AppId[] pvecAppID, uint unMaxAppIDs) { }

	private static uint _GetNumInstalledApps(IntPtr self) { }

	internal ISteamAppList(bool IsGameServer) { }

	internal int GetAppBuildId(AppId nAppID) { }

	internal int GetAppInstallDir(AppId nAppID, out string pchDirectory) { }

	internal int GetAppName(AppId nAppID, out string pchName) { }

	internal uint GetInstalledApps(out AppId[] pvecAppID, uint unMaxAppIDs) { }

	internal uint GetNumInstalledApps() { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal static IntPtr SteamAPI_SteamAppList_v001() { }

}

