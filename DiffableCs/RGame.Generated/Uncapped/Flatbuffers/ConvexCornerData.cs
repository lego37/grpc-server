namespace Uncapped.Flatbuffers;

public struct ConvexCornerData : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int ConvexCornersLength
	{
		 get { } //Length: 96
	}

	public int CornerConnectedComponentLength
	{
		 get { } //Length: 96
	}

	public ConvexCornerData __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddConvexCorners(FlatBufferBuilder builder, VectorOffset convexCornersOffset) { }

	public static void AddCornerConnectedComponent(FlatBufferBuilder builder, VectorOffset cornerConnectedComponentOffset) { }

	public Nullable<ConvexCorner> ConvexCorners(int j) { }

	public uint CornerConnectedComponent(int j) { }

	public static Offset<ConvexCornerData> CreateConvexCornerData(FlatBufferBuilder builder, VectorOffset convex_cornersOffset = null, VectorOffset corner_connected_componentOffset = null) { }

	public static VectorOffset CreateCornerConnectedComponentVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateCornerConnectedComponentVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCornerConnectedComponentVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateCornerConnectedComponentVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<ConvexCornerData> EndConvexCornerData(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_ConvexCornersLength() { }

	public int get_CornerConnectedComponentLength() { }

	public UInt32[] GetCornerConnectedComponentArray() { }

	public Span<UInt32> GetCornerConnectedComponentBytes() { }

	public static ConvexCornerData GetRootAsConvexCornerData(ByteBuffer _bb, ConvexCornerData obj) { }

	public static ConvexCornerData GetRootAsConvexCornerData(ByteBuffer _bb) { }

	public static void StartConvexCornerData(FlatBufferBuilder builder) { }

	public static void StartConvexCornersVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartCornerConnectedComponentVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

