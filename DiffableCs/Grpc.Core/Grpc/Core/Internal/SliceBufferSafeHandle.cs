namespace Grpc.Core.Internal;

internal class SliceBufferSafeHandle : SafeHandleZeroIsInvalid, IBufferWriter<Byte>
{
	private const int DefaultTailSpaceSize = 4096; //Field offset: 0x0
	private static readonly NativeMethods Native; //Field offset: 0x0
	private static readonly ILogger Logger; //Field offset: 0x8
	public static readonly SliceBufferSafeHandle NullInstance; //Field offset: 0x10
	private IntPtr tailSpacePtr; //Field offset: 0x20
	private int tailSpaceLen; //Field offset: 0x28
	private SliceMemoryManager memoryManagerLazy; //Field offset: 0x30

	public IntPtr Handle
	{
		 get { } //Length: 5
	}

	private static SliceBufferSafeHandle() { }

	private SliceBufferSafeHandle() { }

	private void AdjustTailSpace(int requestedSize) { }

	public override void Advance(int count) { }

	public void Complete() { }

	public static SliceBufferSafeHandle Create() { }

	private void EnsureBufferSpace(int sizeHint) { }

	public IntPtr get_Handle() { }

	public override Memory<Byte> GetMemory(int sizeHint = 0) { }

	public override Span<Byte> GetSpan(int sizeHint = 0) { }

	protected virtual bool ReleaseHandle() { }

	public void Reset() { }

	public Byte[] ToByteArray() { }

}

