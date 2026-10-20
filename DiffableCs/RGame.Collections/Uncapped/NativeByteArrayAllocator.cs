namespace Uncapped;

public class NativeByteArrayAllocator : ByteBufferAllocator, IDisposable
{
	[CompilerGenerated]
	private NativeArray<Byte> <Buffer>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IntPtr <UnsafeBufferPtr>k__BackingField; //Field offset: 0x28
	private bool _disposed; //Field offset: 0x30

	public private NativeArray<Byte> Buffer
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public virtual Memory<Byte> Memory
	{
		 get { } //Length: 78
	}

	public virtual ReadOnlyMemory<Byte> ReadOnlyMemory
	{
		 get { } //Length: 78
	}

	public virtual ReadOnlySpan<Byte> ReadOnlySpan
	{
		 get { } //Length: 93
	}

	public virtual Span<Byte> Span
	{
		 get { } //Length: 93
	}

	public private IntPtr UnsafeBufferPtr
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public NativeByteArrayAllocator(int initialSize) { }

	private void AllocBuffer(int size) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public NativeArray<Byte> get_Buffer() { }

	public virtual Memory<Byte> get_Memory() { }

	public virtual ReadOnlyMemory<Byte> get_ReadOnlyMemory() { }

	public virtual ReadOnlySpan<Byte> get_ReadOnlySpan() { }

	public virtual Span<Byte> get_Span() { }

	[CompilerGenerated]
	public IntPtr get_UnsafeBufferPtr() { }

	public void GrowFront(int newSize, bool copyContents) { }

	public virtual void GrowFront(int newSize) { }

	[CompilerGenerated]
	private void set_Buffer(NativeArray<Byte> value) { }

	[CompilerGenerated]
	private void set_UnsafeBufferPtr(IntPtr value) { }

	[Conditional("UNITY_EDITOR")]
	private void ThrowIfDisposed() { }

}

