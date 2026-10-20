namespace Uncapped.Flatbuffers;

public struct EntityCapacityBuffer : IFlatbufferObject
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

	public int CapacitiesLength
	{
		 get { } //Length: 96
	}

	public int EntitiesLength
	{
		 get { } //Length: 96
	}

	public EntityCapacityBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCapacities(FlatBufferBuilder builder, VectorOffset capacitiesOffset) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public Nullable<LoadCapacity> Capacities(int j) { }

	public static VectorOffset CreateCapacitiesVector(FlatBufferBuilder builder, Offset<LoadCapacity>[] data) { }

	public static VectorOffset CreateCapacitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCapacitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<LoadCapacity>> data) { }

	public static VectorOffset CreateCapacitiesVectorBlock(FlatBufferBuilder builder, Offset<LoadCapacity>[] data) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<EntityCapacityBuffer> CreateEntityCapacityBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset capacitiesOffset = null) { }

	public static Offset<EntityCapacityBuffer> EndEntityCapacityBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CapacitiesLength() { }

	public int get_EntitiesLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static EntityCapacityBuffer GetRootAsEntityCapacityBuffer(ByteBuffer _bb, EntityCapacityBuffer obj) { }

	public static EntityCapacityBuffer GetRootAsEntityCapacityBuffer(ByteBuffer _bb) { }

	public static void StartCapacitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityCapacityBuffer(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

