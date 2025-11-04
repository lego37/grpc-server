namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class FnSteamNetworkingMessagesSessionFailed : MulticastDelegate
{

	public FnSteamNetworkingMessagesSessionFailed(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SteamNetworkingMessagesSessionFailed_t arg, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SteamNetworkingMessagesSessionFailed_t arg, IAsyncResult result) { }

	public override void Invoke(ref SteamNetworkingMessagesSessionFailed_t arg) { }

}

