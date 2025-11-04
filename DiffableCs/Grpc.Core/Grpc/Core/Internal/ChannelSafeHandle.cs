namespace Grpc.Core.Internal;

internal class ChannelSafeHandle : SafeHandleZeroIsInvalid
{
	private static readonly NativeMethods Native; //Field offset: 0x0

	private static ChannelSafeHandle() { }

	private ChannelSafeHandle() { }

	public ChannelState CheckConnectivityState(bool tryToConnect) { }

	public CallSafeHandle CreateCall(CallSafeHandle parentCall, ContextPropagationFlags propagationMask, CompletionQueueSafeHandle cq, string method, string host, Timespec deadline, CallCredentialsSafeHandle credentials) { }

	public static ChannelSafeHandle CreateInsecure(string target, ChannelArgsSafeHandle channelArgs) { }

	public static ChannelSafeHandle CreateSecure(ChannelCredentialsSafeHandle credentials, string target, ChannelArgsSafeHandle channelArgs) { }

	public string GetTarget() { }

	protected virtual bool ReleaseHandle() { }

	public void WatchConnectivityState(ChannelState lastObservedState, Timespec deadline, CompletionQueueSafeHandle cq, BatchCompletionDelegate callback, object callbackState) { }

}

