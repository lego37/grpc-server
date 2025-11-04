namespace FlatBuffers;

public sealed class ByteArrayAllocator : ByteBufferAllocator
{
	private Byte[] _buffer; //Field offset: 0x18

	public virtual Memory<Byte> Memory
	{
		 get { } //Length: 234
	}

	public virtual ReadOnlyMemory<Byte> ReadOnlyMemory
	{
		 get { } //Length: 234
	}

	public virtual ReadOnlySpan<Byte> ReadOnlySpan
	{
		 get { } //Length: 150
	}

	public virtual Span<Byte> Span
	{
		 get { } //Length: 150
	}

	public ByteArrayAllocator(Byte[] buffer) { }

	public virtual Memory<Byte> get_Memory() { }

	public virtual ReadOnlyMemory<Byte> get_ReadOnlyMemory() { }

	public virtual ReadOnlySpan<Byte> get_ReadOnlySpan() { }

	public virtual Span<Byte> get_Span() { }

	public virtual void GrowFront(int newSize) { }

	private void InitBuffer() { }

}

