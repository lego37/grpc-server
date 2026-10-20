namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class FnSteamNetAuthenticationStatusChanged : MulticastDelegate
{

	public FnSteamNetAuthenticationStatusChanged(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SteamNetAuthenticationStatus_t arg, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SteamNetAuthenticationStatus_t arg, IAsyncResult result) { }

	public override void Invoke(ref SteamNetAuthenticationStatus_t arg) { }

}

