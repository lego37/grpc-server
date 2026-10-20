namespace Steamworks;

internal class ISteamGameServerStats : SteamInterface
{

	private static bool _ClearUserAchievement(IntPtr self, SteamId steamIDUser, string pchName) { }

	private static bool _GetUserAchievement(IntPtr self, SteamId steamIDUser, string pchName, ref bool pbAchieved) { }

	private static bool _GetUserStat(IntPtr self, SteamId steamIDUser, string pchName, ref int pData) { }

	private static bool _GetUserStat(IntPtr self, SteamId steamIDUser, string pchName, ref float pData) { }

	private static SteamAPICall_t _RequestUserStats(IntPtr self, SteamId steamIDUser) { }

	private static bool _SetUserAchievement(IntPtr self, SteamId steamIDUser, string pchName) { }

	private static bool _SetUserStat(IntPtr self, SteamId steamIDUser, string pchName, int nData) { }

	private static bool _SetUserStat(IntPtr self, SteamId steamIDUser, string pchName, float fData) { }

	private static SteamAPICall_t _StoreUserStats(IntPtr self, SteamId steamIDUser) { }

	private static bool _UpdateUserAvgRateStat(IntPtr self, SteamId steamIDUser, string pchName, float flCountThisSession, double dSessionLength) { }

	internal ISteamGameServerStats(bool IsGameServer) { }

	internal bool ClearUserAchievement(SteamId steamIDUser, string pchName) { }

	public virtual IntPtr GetServerInterfacePointer() { }

	internal bool GetUserAchievement(SteamId steamIDUser, string pchName, ref bool pbAchieved) { }

	internal bool GetUserStat(SteamId steamIDUser, string pchName, ref float pData) { }

	internal bool GetUserStat(SteamId steamIDUser, string pchName, ref int pData) { }

	internal CallResult<GSStatsReceived_t> RequestUserStats(SteamId steamIDUser) { }

	internal bool SetUserAchievement(SteamId steamIDUser, string pchName) { }

	internal bool SetUserStat(SteamId steamIDUser, string pchName, int nData) { }

	internal bool SetUserStat(SteamId steamIDUser, string pchName, float fData) { }

	internal static IntPtr SteamAPI_SteamGameServerStats_v001() { }

	internal CallResult<GSStatsStored_t> StoreUserStats(SteamId steamIDUser) { }

	internal bool UpdateUserAvgRateStat(SteamId steamIDUser, string pchName, float flCountThisSession, double dSessionLength) { }

}

