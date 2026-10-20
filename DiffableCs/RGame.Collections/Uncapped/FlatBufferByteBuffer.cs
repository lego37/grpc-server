namespace Uncapped;

public class FlatBufferByteBuffer : IDisposable
{
	private bool _disposed; //Field offset: 0x10
	[CompilerGenerated]
	private int <UtilizedSize>k__BackingField; //Field offset: 0x14
	private readonly NativeByteArrayAllocator _byteAllocator; //Field offset: 0x18
	protected ByteBuffer _flatByteBuffer; //Field offset: 0x20

	public NativeArray<Byte> ByteBuffer
	{
		 get { } //Length: 33
	}

	public int Capacity
	{
		 get { } //Length: 26
	}

	public private int UtilizedSize
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public FlatBufferByteBuffer(NativeByteArrayAllocator allocator) { }

	public void CopyFrom(NativeSlice<Byte> byteSlice) { }

	public override void Dispose() { }

	private void EnsureSize(int size) { }

	public NativeArray<Byte> get_ByteBuffer() { }

	public int get_Capacity() { }

	[CompilerGenerated]
	public int get_UtilizedSize() { }

	public IntPtr GetUnsafeByteBuffer(int size) { }

	public IntPtr GetUnsafeByteBuffer() { }

	[CompilerGenerated]
	private void set_UtilizedSize(int value) { }

	[Conditional("UNITY_EDITOR")]
	private void ThrowIfDisposed() { }

}

