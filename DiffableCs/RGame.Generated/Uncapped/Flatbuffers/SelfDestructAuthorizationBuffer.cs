namespace Uncapped.Flatbuffers;

public struct SelfDestructAuthorizationBuffer : IFlatbufferObject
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

	public int DeniedLength
	{
		 get { } //Length: 96
	}

	public int EntitiesLength
	{
		 get { } //Length: 96
	}

	public int SelfDestructAuthTimeLeftLength
	{
		 get { } //Length: 96
	}

	public SelfDestructAuthorizationBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddDenied(FlatBufferBuilder builder, VectorOffset deniedOffset) { }

	public static void AddEntities(FlatBufferBuilder builder, VectorOffset entitiesOffset) { }

	public static void AddSelfDestructAuthTimeLeft(FlatBufferBuilder builder, VectorOffset selfDestructAuthTimeLeftOffset) { }

	public static VectorOffset CreateDeniedVector(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateDeniedVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateDeniedVectorBlock(FlatBufferBuilder builder, ArraySegment<Boolean> data) { }

	public static VectorOffset CreateDeniedVectorBlock(FlatBufferBuilder builder, Boolean[] data) { }

	public static VectorOffset CreateEntitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateEntitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static Offset<SelfDestructAuthorizationBuffer> CreateSelfDestructAuthorizationBuffer(FlatBufferBuilder builder, VectorOffset entitiesOffset = null, VectorOffset self_destruct_auth_time_leftOffset = null, VectorOffset deniedOffset = null) { }

	public static VectorOffset CreateSelfDestructAuthTimeLeftVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateSelfDestructAuthTimeLeftVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateSelfDestructAuthTimeLeftVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateSelfDestructAuthTimeLeftVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public bool Denied(int j) { }

	public static Offset<SelfDestructAuthorizationBuffer> EndSelfDestructAuthorizationBuffer(FlatBufferBuilder builder) { }

	public uint Entities(int j) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_DeniedLength() { }

	public int get_EntitiesLength() { }

	public int get_SelfDestructAuthTimeLeftLength() { }

	public Boolean[] GetDeniedArray() { }

	public Span<Boolean> GetDeniedBytes() { }

	public UInt32[] GetEntitiesArray() { }

	public Span<UInt32> GetEntitiesBytes() { }

	public static SelfDestructAuthorizationBuffer GetRootAsSelfDestructAuthorizationBuffer(ByteBuffer _bb, SelfDestructAuthorizationBuffer obj) { }

	public static SelfDestructAuthorizationBuffer GetRootAsSelfDestructAuthorizationBuffer(ByteBuffer _bb) { }

	public Single[] GetSelfDestructAuthTimeLeftArray() { }

	public Span<Single> GetSelfDestructAuthTimeLeftBytes() { }

	public float SelfDestructAuthTimeLeft(int j) { }

	public static void StartDeniedVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSelfDestructAuthorizationBuffer(FlatBufferBuilder builder) { }

	public static void StartSelfDestructAuthTimeLeftVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

