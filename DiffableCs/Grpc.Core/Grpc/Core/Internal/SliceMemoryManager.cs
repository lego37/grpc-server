namespace Grpc.Core.Internal;

internal class SliceMemoryManager : MemoryManager<Byte>
{
	private Slice slice; //Field offset: 0x10

	public SliceMemoryManager() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual Span<Byte> GetSpan() { }

	public virtual MemoryHandle Pin(int elementIndex = 0) { }

	public void Reset(Slice slice) { }

	public void Reset() { }

	public virtual void Unpin() { }

}

