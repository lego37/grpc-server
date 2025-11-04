namespace Grpc.Core.Internal;

internal struct CompletionQueueEvent
{
	public enum CompletionType
	{
		Shutdown = 0,
		Timeout = 1,
		OpComplete = 2,
	}

	private static readonly NativeMethods Native; //Field offset: 0x0
	public CompletionType type; //Field offset: 0x0
	public int success; //Field offset: 0x4
	public IntPtr tag; //Field offset: 0x8

	internal static int NativeSize
	{
		internal get { } //Length: 119
	}

	private static CompletionQueueEvent() { }

	internal static int get_NativeSize() { }

}

