namespace Steamworks;

internal class ISteamRemotePlay : SteamInterface
{

	private static bool _BGetSessionClientResolution(IntPtr self, RemotePlaySessionID_t unSessionID, ref int pnResolutionX, ref int pnResolutionY) { }

	private static bool _BSendRemotePlayTogetherInvite(IntPtr self, SteamId steamIDFriend) { }

	private static SteamDeviceFormFactor _GetSessionClientFormFactor(IntPtr self, RemotePlaySessionID_t unSessionID) { }

	private static Utf8StringPointer _GetSessionClientName(IntPtr self, RemotePlaySessionID_t unSessionID) { }

	private static uint _GetSessionCount(IntPtr self) { }

	private static RemotePlaySessionID_t _GetSessionID(IntPtr self, int iSessionIndex) { }

	private static SteamId _GetSessionSteamID(IntPtr self, RemotePlaySessionID_t unSessionID) { }

	internal ISteamRemotePlay(bool IsGameServer) { }

	internal bool BGetSessionClientResolution(RemotePlaySessionID_t unSessionID, ref int pnResolutionX, ref int pnResolutionY) { }

	internal bool BSendRemotePlayTogetherInvite(SteamId steamIDFriend) { }

	internal SteamDeviceFormFactor GetSessionClientFormFactor(RemotePlaySessionID_t unSessionID) { }

	internal string GetSessionClientName(RemotePlaySessionID_t unSessionID) { }

	internal uint GetSessionCount() { }

	internal RemotePlaySessionID_t GetSessionID(int iSessionIndex) { }

	internal SteamId GetSessionSteamID(RemotePlaySessionID_t unSessionID) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal static IntPtr SteamAPI_SteamRemotePlay_v001() { }

}

