namespace Uncapped.Flatbuffers;

public struct ActivationDataBuffer : IFlatbufferObject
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

	public int ProgressLength
	{
		 get { } //Length: 96
	}

	public ActivationDataBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddProgress(FlatBufferBuilder builder, VectorOffset progressOffset) { }

	public static Offset<ActivationDataBuffer> CreateActivationDataBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset progressOffset = null) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateProgressVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateProgressVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateProgressVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreateProgressVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static Offset<ActivationDataBuffer> EndActivationDataBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_ProgressLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public Single[] GetProgressArray() { }

	public Span<Single> GetProgressBytes() { }

	public static ActivationDataBuffer GetRootAsActivationDataBuffer(ByteBuffer _bb, ActivationDataBuffer obj) { }

	public static ActivationDataBuffer GetRootAsActivationDataBuffer(ByteBuffer _bb) { }

	public float Progress(int j) { }

	public static void StartActivationDataBuffer(FlatBufferBuilder builder) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartProgressVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

