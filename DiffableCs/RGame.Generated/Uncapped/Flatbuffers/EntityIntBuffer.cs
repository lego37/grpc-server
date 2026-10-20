namespace Uncapped.Flatbuffers;

public struct EntityIntBuffer : IFlatbufferObject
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

	public int ValuesLength
	{
		 get { } //Length: 96
	}

	public EntityIntBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddValues(FlatBufferBuilder builder, VectorOffset valuesOffset) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<EntityIntBuffer> CreateEntityIntBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset valuesOffset = null) { }

	public static VectorOffset CreateValuesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateValuesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<EntityIntBuffer> EndEntityIntBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_ValuesLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static EntityIntBuffer GetRootAsEntityIntBuffer(ByteBuffer _bb, EntityIntBuffer obj) { }

	public static EntityIntBuffer GetRootAsEntityIntBuffer(ByteBuffer _bb) { }

	public UInt32[] GetValuesArray() { }

	public Span<UInt32> GetValuesBytes() { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityIntBuffer(FlatBufferBuilder builder) { }

	public static void StartValuesVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

	public uint Values(int j) { }

}

