namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class FnSteamRelayNetworkStatusChanged : MulticastDelegate
{

	public FnSteamRelayNetworkStatusChanged(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SteamRelayNetworkStatus_t arg, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SteamRelayNetworkStatus_t arg, IAsyncResult result) { }

	public override void Invoke(ref SteamRelayNetworkStatus_t arg) { }

}

