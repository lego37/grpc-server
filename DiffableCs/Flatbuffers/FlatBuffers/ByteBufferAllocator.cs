namespace FlatBuffers;

public abstract class ByteBufferAllocator
{
	[CompilerGenerated]
	private int <Length>k__BackingField; //Field offset: 0x10

	public int Length
	{
		[CompilerGenerated]
		 get { } //Length: 112
		[CompilerGenerated]
		 set { } //Length: 876
	}

	public abstract Memory<Byte> Memory
	{
		 get { } //Length: 0
	}

	public abstract ReadOnlyMemory<Byte> ReadOnlyMemory
	{
		 get { } //Length: 0
	}

	public abstract ReadOnlySpan<Byte> ReadOnlySpan
	{
		 get { } //Length: 0
	}

	public abstract Span<Byte> Span
	{
		 get { } //Length: 0
	}

	protected ByteBufferAllocator() { }

	[CompilerGenerated]
	public int get_Length() { }

	public abstract Memory<Byte> get_Memory() { }

	public abstract ReadOnlyMemory<Byte> get_ReadOnlyMemory() { }

	public abstract ReadOnlySpan<Byte> get_ReadOnlySpan() { }

	public abstract Span<Byte> get_Span() { }

	public abstract void GrowFront(int newSize) { }

	[CompilerGenerated]
	protected void set_Length(int value) { }

}

