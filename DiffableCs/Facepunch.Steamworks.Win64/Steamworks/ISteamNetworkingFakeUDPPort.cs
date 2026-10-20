namespace Steamworks;

internal class ISteamNetworkingFakeUDPPort : SteamInterface
{

	private static void _DestroyFakeUDPPort(IntPtr self) { }

	private static int _ReceiveMessages(IntPtr self, IntPtr ppOutMessages, int nMaxMessages) { }

	private static void _ScheduleCleanup(IntPtr self, ref NetAddress remoteAddress) { }

	private static Result _SendMessageToFakeIP(IntPtr self, ref NetAddress remoteAddress, IntPtr pData, uint cbData, int nSendFlags) { }

	internal ISteamNetworkingFakeUDPPort(bool IsGameServer) { }

	internal void DestroyFakeUDPPort() { }

	internal int ReceiveMessages(IntPtr ppOutMessages, int nMaxMessages) { }

	internal void ScheduleCleanup(ref NetAddress remoteAddress) { }

	internal Result SendMessageToFakeIP(ref NetAddress remoteAddress, IntPtr pData, uint cbData, int nSendFlags) { }

}

