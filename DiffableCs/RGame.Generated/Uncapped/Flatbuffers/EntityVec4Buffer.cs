namespace Uncapped.Flatbuffers;

public struct EntityVec4Buffer : IFlatbufferObject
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

	public int VectorsLength
	{
		 get { } //Length: 96
	}

	public EntityVec4Buffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddVectors(FlatBufferBuilder builder, VectorOffset vectorsOffset) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<EntityVec4Buffer> CreateEntityVec4Buffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset vectorsOffset = null) { }

	public static Offset<EntityVec4Buffer> EndEntityVec4Buffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_VectorsLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static EntityVec4Buffer GetRootAsEntityVec4Buffer(ByteBuffer _bb, EntityVec4Buffer obj) { }

	public static EntityVec4Buffer GetRootAsEntityVec4Buffer(ByteBuffer _bb) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityVec4Buffer(FlatBufferBuilder builder) { }

	public static void StartVectorsVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

	public Nullable<Vec4> Vectors(int j) { }

}

