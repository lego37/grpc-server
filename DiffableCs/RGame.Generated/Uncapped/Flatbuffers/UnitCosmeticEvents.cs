namespace Uncapped.Flatbuffers;

public struct UnitCosmeticEvents : IFlatbufferObject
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

	public int EventCollectionKeysLength
	{
		 get { } //Length: 96
	}

	public uint Unit
	{
		 get { } //Length: 64
	}

	public UnitCosmeticEvents __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEventCollectionKeys(FlatBufferBuilder builder, VectorOffset eventCollectionKeysOffset) { }

	public static void AddUnit(FlatBufferBuilder builder, uint unit) { }

	public static VectorOffset CreateEventCollectionKeysVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEventCollectionKeysVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEventCollectionKeysVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEventCollectionKeysVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<UnitCosmeticEvents> CreateUnitCosmeticEvents(FlatBufferBuilder builder, uint unit = 0, VectorOffset event_collection_keysOffset = null) { }

	public static Offset<UnitCosmeticEvents> EndUnitCosmeticEvents(FlatBufferBuilder builder) { }

	public uint EventCollectionKeys(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EventCollectionKeysLength() { }

	public uint get_Unit() { }

	public UInt32[] GetEventCollectionKeysArray() { }

	public Span<UInt32> GetEventCollectionKeysBytes() { }

	public static UnitCosmeticEvents GetRootAsUnitCosmeticEvents(ByteBuffer _bb, UnitCosmeticEvents obj) { }

	public static UnitCosmeticEvents GetRootAsUnitCosmeticEvents(ByteBuffer _bb) { }

	public static void StartEventCollectionKeysVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartUnitCosmeticEvents(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

