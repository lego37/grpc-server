namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class FnSteamNetworkingMessagesSessionRequest : MulticastDelegate
{

	public FnSteamNetworkingMessagesSessionRequest(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SteamNetworkingMessagesSessionRequest_t arg, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SteamNetworkingMessagesSessionRequest_t arg, IAsyncResult result) { }

	public override void Invoke(ref SteamNetworkingMessagesSessionRequest_t arg) { }

}

