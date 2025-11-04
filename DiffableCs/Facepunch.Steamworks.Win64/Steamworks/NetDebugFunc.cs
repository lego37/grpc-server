namespace Steamworks;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class NetDebugFunc : MulticastDelegate
{

	public NetDebugFunc(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(in NetDebugOutput nType, in IntPtr pszMsg, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(in NetDebugOutput nType, in IntPtr pszMsg) { }

}

