namespace Uncapped.Flatbuffers;

public struct ResourceBuildingDataBuffer : IFlatbufferObject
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

	public int EntitiesLength
	{
		 get { } //Length: 96
	}

	public int ResourceBuildingDataLength
	{
		 get { } //Length: 96
	}

	public ResourceBuildingDataBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddResourceBuildingData(FlatBufferBuilder builder, VectorOffset resourceBuildingDataOffset) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<ResourceBuildingDataBuffer> CreateResourceBuildingDataBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset resource_building_dataOffset = null) { }

	public static VectorOffset CreateResourceBuildingDataVector(FlatBufferBuilder builder, Offset<ResourceBuildingData>[] data) { }

	public static VectorOffset CreateResourceBuildingDataVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateResourceBuildingDataVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<ResourceBuildingData>> data) { }

	public static VectorOffset CreateResourceBuildingDataVectorBlock(FlatBufferBuilder builder, Offset<ResourceBuildingData>[] data) { }

	public static Offset<ResourceBuildingDataBuffer> EndResourceBuildingDataBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_ResourceBuildingDataLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static ResourceBuildingDataBuffer GetRootAsResourceBuildingDataBuffer(ByteBuffer _bb, ResourceBuildingDataBuffer obj) { }

	public static ResourceBuildingDataBuffer GetRootAsResourceBuildingDataBuffer(ByteBuffer _bb) { }

	public Nullable<ResourceBuildingData> ResourceBuildingData(int j) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartResourceBuildingDataBuffer(FlatBufferBuilder builder) { }

	public static void StartResourceBuildingDataVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

