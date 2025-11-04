namespace Uncapped.Flatbuffers;

public struct EntityStatusEffectsBuffer : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int ActiveStatusLength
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

	public Nullable<ArrayRange> Lookup
	{
		 get { } //Length: 303
	}

	public int RelativeTimeLength
	{
		 get { } //Length: 96
	}

	public EntityStatusEffectsBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public uint ActiveStatus(int j) { }

	public static void AddActiveStatus(FlatBufferBuilder builder, VectorOffset activeStatusOffset) { }

	public static void AddLookup(FlatBufferBuilder builder, Offset<ArrayRange> lookupOffset) { }

	public static void AddRelativeTime(FlatBufferBuilder builder, VectorOffset relativeTimeOffset) { }

	public static VectorOffset CreateActiveStatusVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateActiveStatusVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateActiveStatusVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateActiveStatusVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<EntityStatusEffectsBuffer> CreateEntityStatusEffectsBuffer(FlatBufferBuilder builder, Offset<ArrayRange> lookupOffset = null, VectorOffset active_statusOffset = null, VectorOffset relative_timeOffset = null) { }

	public static VectorOffset CreateRelativeTimeVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateRelativeTimeVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreateRelativeTimeVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateRelativeTimeVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static Offset<EntityStatusEffectsBuffer> EndEntityStatusEffectsBuffer(FlatBufferBuilder builder) { }

	public int get_ActiveStatusLength() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public Nullable<ArrayRange> get_Lookup() { }

	public int get_RelativeTimeLength() { }

	public UInt32[] GetActiveStatusArray() { }

	public Span<UInt32> GetActiveStatusBytes() { }

	public Single[] GetRelativeTimeArray() { }

	public Span<Single> GetRelativeTimeBytes() { }

	public static EntityStatusEffectsBuffer GetRootAsEntityStatusEffectsBuffer(ByteBuffer _bb, EntityStatusEffectsBuffer obj) { }

	public static EntityStatusEffectsBuffer GetRootAsEntityStatusEffectsBuffer(ByteBuffer _bb) { }

	public float RelativeTime(int j) { }

	public static void StartActiveStatusVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEntityStatusEffectsBuffer(FlatBufferBuilder builder) { }

	public static void StartRelativeTimeVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

