namespace Uncapped.Flatbuffers.Debug;

public struct SystemChecksums : IFlatbufferObject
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

	public int ChecksumsLength
	{
		 get { } //Length: 96
	}

	public SystemChecksums __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddChecksums(FlatBufferBuilder builder, VectorOffset checksumsOffset) { }

	public ulong Checksums(int j) { }

	public static VectorOffset CreateChecksumsVector(FlatBufferBuilder builder, UInt64[] data) { }

	public static VectorOffset CreateChecksumsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateChecksumsVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt64> data) { }

	public static VectorOffset CreateChecksumsVectorBlock(FlatBufferBuilder builder, UInt64[] data) { }

	public static Offset<SystemChecksums> CreateSystemChecksums(FlatBufferBuilder builder, VectorOffset checksumsOffset = null) { }

	public static Offset<SystemChecksums> EndSystemChecksums(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_ChecksumsLength() { }

	public UInt64[] GetChecksumsArray() { }

	public Span<UInt64> GetChecksumsBytes() { }

	public static SystemChecksums GetRootAsSystemChecksums(ByteBuffer _bb, SystemChecksums obj) { }

	public static SystemChecksums GetRootAsSystemChecksums(ByteBuffer _bb) { }

	public static void StartChecksumsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSystemChecksums(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

