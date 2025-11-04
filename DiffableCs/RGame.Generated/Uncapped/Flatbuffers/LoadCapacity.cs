namespace Uncapped.Flatbuffers;

public struct LoadCapacity : IFlatbufferObject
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

	public int LoadedCapacitiesLength
	{
		 get { } //Length: 96
	}

	public uint LoadedCount
	{
		 get { } //Length: 64
	}

	public uint MaxCapacity
	{
		 get { } //Length: 64
	}

	public LoadCapacity __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddLoadedCapacities(FlatBufferBuilder builder, VectorOffset loadedCapacitiesOffset) { }

	public static void AddLoadedCount(FlatBufferBuilder builder, uint loadedCount) { }

	public static void AddMaxCapacity(FlatBufferBuilder builder, uint maxCapacity) { }

	public static Offset<LoadCapacity> CreateLoadCapacity(FlatBufferBuilder builder, uint max_capacity = 0, uint loaded_count = 0, VectorOffset loaded_capacitiesOffset = null) { }

	public static VectorOffset CreateLoadedCapacitiesVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateLoadedCapacitiesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateLoadedCapacitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateLoadedCapacitiesVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<LoadCapacity> EndLoadCapacity(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_LoadedCapacitiesLength() { }

	public uint get_LoadedCount() { }

	public uint get_MaxCapacity() { }

	public UInt32[] GetLoadedCapacitiesArray() { }

	public Span<UInt32> GetLoadedCapacitiesBytes() { }

	public static LoadCapacity GetRootAsLoadCapacity(ByteBuffer _bb, LoadCapacity obj) { }

	public static LoadCapacity GetRootAsLoadCapacity(ByteBuffer _bb) { }

	public uint LoadedCapacities(int j) { }

	public static void StartLoadCapacity(FlatBufferBuilder builder) { }

	public static void StartLoadedCapacitiesVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

