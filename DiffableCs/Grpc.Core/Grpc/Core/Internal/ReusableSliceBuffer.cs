namespace Grpc.Core.Internal;

internal class ReusableSliceBuffer
{
	private class SliceSegment : ReadOnlySequenceSegment<Byte>
	{
		private readonly SliceMemoryManager pointerMemoryManager; //Field offset: 0x30

		public SliceSegment() { }

		public void Reset(Slice slice, long runningIndex) { }

		public void SetNext(ReadOnlySequenceSegment<Byte> next) { }

	}

	public const int MaxCachedSegments = 1024; //Field offset: 0x0
	private readonly SliceSegment[] cachedSegments; //Field offset: 0x10
	private int populatedSegmentCount; //Field offset: 0x18

	public ReusableSliceBuffer() { }

	public void Invalidate() { }

	public ReadOnlySequence<Byte> PopulateFrom(IBufferReader bufferReader) { }

}

