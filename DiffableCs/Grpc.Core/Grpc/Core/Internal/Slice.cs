namespace Grpc.Core.Internal;

internal struct Slice
{
	private readonly IntPtr dataPtr; //Field offset: 0x0
	private readonly int length; //Field offset: 0x8

	public int Length
	{
		 get { } //Length: 4
	}

	public Slice(IntPtr dataPtr, int length) { }

	public int get_Length() { }

	public Span<Byte> ToSpanUnsafe() { }

	public virtual string ToString() { }

}

