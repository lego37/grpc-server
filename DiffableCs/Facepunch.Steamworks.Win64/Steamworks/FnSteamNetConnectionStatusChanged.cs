namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class FnSteamNetConnectionStatusChanged : MulticastDelegate
{

	public FnSteamNetConnectionStatusChanged(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SteamNetConnectionStatusChangedCallback_t arg, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SteamNetConnectionStatusChangedCallback_t arg, IAsyncResult result) { }

	public override void Invoke(ref SteamNetConnectionStatusChangedCallback_t arg) { }

}

