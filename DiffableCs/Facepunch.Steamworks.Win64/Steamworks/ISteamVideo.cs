namespace Steamworks;

internal class ISteamVideo : SteamInterface
{

	private static void _GetOPFSettings(IntPtr self, AppId unVideoAppID) { }

	private static bool _GetOPFStringForApp(IntPtr self, AppId unVideoAppID, IntPtr pchBuffer, ref int pnBufferSize) { }

	private static void _GetVideoURL(IntPtr self, AppId unVideoAppID) { }

	private static bool _IsBroadcasting(IntPtr self, ref int pnNumViewers) { }

	internal ISteamVideo(bool IsGameServer) { }

	internal void GetOPFSettings(AppId unVideoAppID) { }

	internal bool GetOPFStringForApp(AppId unVideoAppID, out string pchBuffer, ref int pnBufferSize) { }

	public virtual IntPtr GetUserInterfacePointer() { }

	internal void GetVideoURL(AppId unVideoAppID) { }

	internal bool IsBroadcasting(ref int pnNumViewers) { }

	internal static IntPtr SteamAPI_SteamVideo_v002() { }

}

