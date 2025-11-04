namespace Uncapped.Flatbuffers;

public struct ArrayRange : IFlatbufferObject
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

	public int LookupFirstLength
	{
		 get { } //Length: 96
	}

	public int LookupLastLength
	{
		 get { } //Length: 96
	}

	public ArrayRange __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddLookupFirst(FlatBufferBuilder builder, VectorOffset lookupFirstOffset) { }

	public static void AddLookupLast(FlatBufferBuilder builder, VectorOffset lookupLastOffset) { }

	public static Offset<ArrayRange> CreateArrayRange(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset lookup_firstOffset = null, VectorOffset lookup_lastOffset = null) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateLookupFirstVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateLookupFirstVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public static VectorOffset CreateLookupFirstVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateLookupFirstVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateLookupLastVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateLookupLastVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateLookupLastVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public static VectorOffset CreateLookupLastVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static Offset<ArrayRange> EndArrayRange(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_LookupFirstLength() { }

	public int get_LookupLastLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public Int32[] GetLookupFirstArray() { }

	public Span<Int32> GetLookupFirstBytes() { }

	public Int32[] GetLookupLastArray() { }

	public Span<Int32> GetLookupLastBytes() { }

	public static ArrayRange GetRootAsArrayRange(ByteBuffer _bb, ArrayRange obj) { }

	public static ArrayRange GetRootAsArrayRange(ByteBuffer _bb) { }

	public int LookupFirst(int j) { }

	public int LookupLast(int j) { }

	public static void StartArrayRange(FlatBufferBuilder builder) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartLookupFirstVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartLookupLastVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

