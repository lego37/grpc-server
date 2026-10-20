namespace Uncapped.Flatbuffers;

public struct AttackCycleInfoBuffer : IFlatbufferObject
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

	public int CycleInfoLength
	{
		 get { } //Length: 96
	}

	public int EntitiesLength
	{
		 get { } //Length: 96
	}

	public AttackCycleInfoBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCycleInfo(FlatBufferBuilder builder, VectorOffset cycleInfoOffset) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static Offset<AttackCycleInfoBuffer> CreateAttackCycleInfoBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset cycle_infoOffset = null) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public Nullable<AttackCycleInfo> CycleInfo(int j) { }

	public static Offset<AttackCycleInfoBuffer> EndAttackCycleInfoBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CycleInfoLength() { }

	public int get_EntitiesLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static AttackCycleInfoBuffer GetRootAsAttackCycleInfoBuffer(ByteBuffer _bb, AttackCycleInfoBuffer obj) { }

	public static AttackCycleInfoBuffer GetRootAsAttackCycleInfoBuffer(ByteBuffer _bb) { }

	public static void StartAttackCycleInfoBuffer(FlatBufferBuilder builder) { }

	public static void StartCycleInfoVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

