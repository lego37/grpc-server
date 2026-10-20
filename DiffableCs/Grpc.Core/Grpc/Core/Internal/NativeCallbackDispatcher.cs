namespace Grpc.Core.Internal;

internal class NativeCallbackDispatcher
{
	private static readonly ILogger Logger; //Field offset: 0x0
	private static NativeCallbackDispatcherCallback dispatcherCallback; //Field offset: 0x8

	private static NativeCallbackDispatcher() { }

	public NativeCallbackDispatcher() { }

	[MonoPInvokeCallback(typeof(NativeCallbackDispatcherCallback))]
	private static int HandleDispatcherCallback(IntPtr tag, IntPtr arg0, IntPtr arg1, IntPtr arg2, IntPtr arg3, IntPtr arg4, IntPtr arg5) { }

	public static void Init(NativeMethods native) { }

	public static NativeCallbackRegistration RegisterCallback(UniversalNativeCallback callback) { }

}

