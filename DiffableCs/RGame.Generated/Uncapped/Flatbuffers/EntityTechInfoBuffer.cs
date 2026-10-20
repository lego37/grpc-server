namespace Uncapped.Flatbuffers;

public struct EntityTechInfoBuffer : IFlatbufferObject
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

	public int TechInfoLength
	{
		 get { } //Length: 96
	}

	public EntityTechInfoBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddTechInfo(FlatBufferBuilder builder, VectorOffset techInfoOffset) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<EntityTechInfoBuffer> CreateEntityTechInfoBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset tech_infoOffset = null) { }

	public static Offset<EntityTechInfoBuffer> EndEntityTechInfoBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_TechInfoLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static EntityTechInfoBuffer GetRootAsEntityTechInfoBuffer(ByteBuffer _bb, EntityTechInfoBuffer obj) { }

	public static EntityTechInfoBuffer GetRootAsEntityTechInfoBuffer(ByteBuffer _bb) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityTechInfoBuffer(FlatBufferBuilder builder) { }

	public static void StartTechInfoVector(FlatBufferBuilder builder, int numElems) { }

	public Nullable<TechInfo> TechInfo(int j) { }

	public static void ValidateVersion() { }

}

