namespace Uncapped.Flatbuffers;

public struct EntityHealthBuffer : IFlatbufferObject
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

	public int CurrentDamageLength
	{
		 get { } //Length: 96
	}

	public int EntitiesLength
	{
		 get { } //Length: 96
	}

	public int MaxHealthLength
	{
		 get { } //Length: 96
	}

	public EntityHealthBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCurrentDamage(FlatBufferBuilder builder, VectorOffset currentDamageOffset) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddMaxHealth(FlatBufferBuilder builder, VectorOffset maxHealthOffset) { }

	public static VectorOffset CreateCurrentDamageVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateCurrentDamageVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCurrentDamageVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public static VectorOffset CreateCurrentDamageVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static Offset<EntityHealthBuffer> CreateEntityHealthBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset max_healthOffset = null, VectorOffset current_damageOffset = null) { }

	public static VectorOffset CreateMaxHealthVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateMaxHealthVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateMaxHealthVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateMaxHealthVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public int CurrentDamage(int j) { }

	public static Offset<EntityHealthBuffer> EndEntityHealthBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CurrentDamageLength() { }

	public int get_EntitiesLength() { }

	public int get_MaxHealthLength() { }

	public Int32[] GetCurrentDamageArray() { }

	public Span<Int32> GetCurrentDamageBytes() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public Int32[] GetMaxHealthArray() { }

	public Span<Int32> GetMaxHealthBytes() { }

	public static EntityHealthBuffer GetRootAsEntityHealthBuffer(ByteBuffer _bb, EntityHealthBuffer obj) { }

	public static EntityHealthBuffer GetRootAsEntityHealthBuffer(ByteBuffer _bb) { }

	public int MaxHealth(int j) { }

	public static void StartCurrentDamageVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityHealthBuffer(FlatBufferBuilder builder) { }

	public static void StartMaxHealthVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

