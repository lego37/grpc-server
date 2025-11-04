namespace Grpc.Core.Internal;

internal class ChannelArgsSafeHandle : SafeHandleZeroIsInvalid
{
	private static readonly NativeMethods Native; //Field offset: 0x0

	private static ChannelArgsSafeHandle() { }

	private ChannelArgsSafeHandle() { }

	public static ChannelArgsSafeHandle Create(int size) { }

	public static ChannelArgsSafeHandle CreateNull() { }

	protected virtual bool ReleaseHandle() { }

	public void SetInteger(int index, string key, int value) { }

	public void SetString(int index, string key, string value) { }

}

