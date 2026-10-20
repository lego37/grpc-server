namespace Uncapped.Flatbuffers;

public struct MapGridData : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public Nullable<RegularGridData> BaseGridData
	{
		 get { } //Length: 266
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int CellConnectedComponentsLength
	{
		 get { } //Length: 96
	}

	public int CellShapesLength
	{
		 get { } //Length: 96
	}

	public int EdgeObstacleMapLength
	{
		 get { } //Length: 96
	}

	public MapGridData __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddBaseGridData(FlatBufferBuilder builder, Offset<RegularGridData> baseGridDataOffset) { }

	public static void AddCellConnectedComponents(FlatBufferBuilder builder, VectorOffset cellConnectedComponentsOffset) { }

	public static void AddCellShapes(FlatBufferBuilder builder, VectorOffset cellShapesOffset) { }

	public static void AddEdgeObstacleMap(FlatBufferBuilder builder, VectorOffset edgeObstacleMapOffset) { }

	public uint CellConnectedComponents(int j) { }

	public CellShape CellShapes(int j) { }

	public static VectorOffset CreateCellConnectedComponentsVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateCellConnectedComponentsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCellConnectedComponentsVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateCellConnectedComponentsVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateCellShapesVector(FlatBufferBuilder builder, CellShape[] data) { }

	public static VectorOffset CreateCellShapesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCellShapesVectorBlock(FlatBufferBuilder builder, ArraySegment<CellShape> data) { }

	public static VectorOffset CreateCellShapesVectorBlock(FlatBufferBuilder builder, CellShape[] data) { }

	public static VectorOffset CreateEdgeObstacleMapVector(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateEdgeObstacleMapVectorBlock(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateEdgeObstacleMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Boolean> data) { }

	public static VectorOffset CreateEdgeObstacleMapVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public bool EdgeObstacleMap(int j) { }

	public static Offset<MapGridData> EndMapGridData(FlatBufferBuilder builder) { }

	public Nullable<RegularGridData> get_BaseGridData() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CellConnectedComponentsLength() { }

	public int get_CellShapesLength() { }

	public int get_EdgeObstacleMapLength() { }

	public UInt32[] GetCellConnectedComponentsArray() { }

	public Span<UInt32> GetCellConnectedComponentsBytes() { }

	public CellShape[] GetCellShapesArray() { }

	public Span<CellShape> GetCellShapesBytes() { }

	public Boolean[] GetEdgeObstacleMapArray() { }

	public Span<Boolean> GetEdgeObstacleMapBytes() { }

	public static MapGridData GetRootAsMapGridData(ByteBuffer _bb, MapGridData obj) { }

	public static MapGridData GetRootAsMapGridData(ByteBuffer _bb) { }

	public static void StartCellConnectedComponentsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartCellShapesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEdgeObstacleMapVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartMapGridData(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

