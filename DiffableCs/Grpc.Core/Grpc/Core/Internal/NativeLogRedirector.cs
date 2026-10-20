namespace Grpc.Core.Internal;

internal static class NativeLogRedirector
{
	private static object staticLock; //Field offset: 0x0
	private static GprLogDelegate writeCallback; //Field offset: 0x8

	private static NativeLogRedirector() { }

	[MonoPInvokeCallback(typeof(GprLogDelegate))]
	private static void HandleWrite(IntPtr fileStringPtr, int line, ulong threadId, IntPtr severityStringPtr, IntPtr msgPtr) { }

	public static void Redirect(NativeMethods native) { }

}

