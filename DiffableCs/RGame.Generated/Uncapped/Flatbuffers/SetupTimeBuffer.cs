namespace Uncapped.Flatbuffers;

public struct SetupTimeBuffer : IFlatbufferObject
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

	public int TimeLength
	{
		 get { } //Length: 96
	}

	public SetupTimeBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddTime(FlatBufferBuilder builder, VectorOffset timeOffset) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<SetupTimeBuffer> CreateSetupTimeBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset timeOffset = null) { }

	public static VectorOffset CreateTimeVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateTimeVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateTimeVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreateTimeVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static Offset<SetupTimeBuffer> EndSetupTimeBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_EntitiesLength() { }

	public int get_TimeLength() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static SetupTimeBuffer GetRootAsSetupTimeBuffer(ByteBuffer _bb, SetupTimeBuffer obj) { }

	public static SetupTimeBuffer GetRootAsSetupTimeBuffer(ByteBuffer _bb) { }

	public Single[] GetTimeArray() { }

	public Span<Single> GetTimeBytes() { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSetupTimeBuffer(FlatBufferBuilder builder) { }

	public static void StartTimeVector(FlatBufferBuilder builder, int numElems) { }

	public float Time(int j) { }

	public static void ValidateVersion() { }

}

