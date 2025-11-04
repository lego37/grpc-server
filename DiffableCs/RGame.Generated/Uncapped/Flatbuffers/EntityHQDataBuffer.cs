namespace Uncapped.Flatbuffers;

public struct EntityHQDataBuffer : IFlatbufferObject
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

	public int HqDataLength
	{
		 get { } //Length: 96
	}

	public EntityHQDataBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddHqData(FlatBufferBuilder builder, VectorOffset hqDataOffset) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<EntityHQDataBuffer> CreateEntityHQDataBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset hq_dataOffset = null) { }

	public static Offset<EntityHQDataBuffer> EndEntityHQDataBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_HqDataLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static EntityHQDataBuffer GetRootAsEntityHQDataBuffer(ByteBuffer _bb, EntityHQDataBuffer obj) { }

	public static EntityHQDataBuffer GetRootAsEntityHQDataBuffer(ByteBuffer _bb) { }

	public Nullable<HQData> HqData(int j) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityHQDataBuffer(FlatBufferBuilder builder) { }

	public static void StartHqDataVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

