namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class FnSteamNetworkingFakeIPResult : MulticastDelegate
{

	public FnSteamNetworkingFakeIPResult(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SteamNetworkingFakeIPResult_t arg, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SteamNetworkingFakeIPResult_t arg, IAsyncResult result) { }

	public override void Invoke(ref SteamNetworkingFakeIPResult_t arg) { }

}

