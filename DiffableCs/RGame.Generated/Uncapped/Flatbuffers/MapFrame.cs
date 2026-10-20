namespace Uncapped.Flatbuffers;

public struct MapFrame : IFlatbufferObject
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

	public Nullable<ConvexCornerData> ConvexCornerData
	{
		 get { } //Length: 303
	}

	public Nullable<MapGridData> GridData
	{
		 get { } //Length: 303
	}

	public int MapBoundaryEdgesLength
	{
		 get { } //Length: 96
	}

	public float MinObstacleWidth
	{
		 get { } //Length: 65
	}

	public float MinObstacleWidthInv
	{
		 get { } //Length: 65
	}

	public Nullable<Rect> Rect
	{
		 get { } //Length: 266
	}

	public MapFrame __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddConvexCornerData(FlatBufferBuilder builder, Offset<ConvexCornerData> convexCornerDataOffset) { }

	public static void AddGridData(FlatBufferBuilder builder, Offset<MapGridData> gridDataOffset) { }

	public static void AddMapBoundaryEdges(FlatBufferBuilder builder, VectorOffset mapBoundaryEdgesOffset) { }

	public static void AddMinObstacleWidth(FlatBufferBuilder builder, float minObstacleWidth) { }

	public static void AddMinObstacleWidthInv(FlatBufferBuilder builder, float minObstacleWidthInv) { }

	public static void AddRect(FlatBufferBuilder builder, Offset<Rect> rectOffset) { }

	public static Offset<MapFrame> EndMapFrame(FlatBufferBuilder builder) { }

	public static void FinishMapFrameBuffer(FlatBufferBuilder builder, Offset<MapFrame> offset) { }

	public static void FinishSizePrefixedMapFrameBuffer(FlatBufferBuilder builder, Offset<MapFrame> offset) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Nullable<ConvexCornerData> get_ConvexCornerData() { }

	public Nullable<MapGridData> get_GridData() { }

	public int get_MapBoundaryEdgesLength() { }

	public float get_MinObstacleWidth() { }

	public float get_MinObstacleWidthInv() { }

	public Nullable<Rect> get_Rect() { }

	public static MapFrame GetRootAsMapFrame(ByteBuffer _bb, MapFrame obj) { }

	public static MapFrame GetRootAsMapFrame(ByteBuffer _bb) { }

	public Nullable<EdgeData> MapBoundaryEdges(int j) { }

	public static void StartMapBoundaryEdgesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartMapFrame(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

