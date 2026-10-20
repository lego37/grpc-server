namespace Uncapped.Flatbuffers;

public struct ArmyResourcesBuffer : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int ArmyIdsLength
	{
		 get { } //Length: 96
	}

	public int ArmyResourcesDataLength
	{
		 get { } //Length: 96
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public ArmyResourcesBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddArmyIds(FlatBufferBuilder builder, VectorOffset armyIdsOffset) { }

	public static void AddArmyResourcesData(FlatBufferBuilder builder, VectorOffset armyResourcesDataOffset) { }

	public uint ArmyIds(int j) { }

	public Nullable<ArmyResources> ArmyResourcesData(int j) { }

	public static VectorOffset CreateArmyIdsVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateArmyIdsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateArmyIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateArmyIdsVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<ArmyResourcesBuffer> CreateArmyResourcesBuffer(FlatBufferBuilder builder, VectorOffset army_idsOffset = null, VectorOffset army_resources_dataOffset = null) { }

	public static Offset<ArmyResourcesBuffer> EndArmyResourcesBuffer(FlatBufferBuilder builder) { }

	public int get_ArmyIdsLength() { }

	public int get_ArmyResourcesDataLength() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public UInt32[] GetArmyIdsArray() { }

	public Span<UInt32> GetArmyIdsBytes() { }

	public static ArmyResourcesBuffer GetRootAsArmyResourcesBuffer(ByteBuffer _bb, ArmyResourcesBuffer obj) { }

	public static ArmyResourcesBuffer GetRootAsArmyResourcesBuffer(ByteBuffer _bb) { }

	public static void StartArmyIdsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartArmyResourcesBuffer(FlatBufferBuilder builder) { }

	public static void StartArmyResourcesDataVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

