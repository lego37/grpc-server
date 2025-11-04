namespace Uncapped.Flatbuffers;

public struct InsufficienciesBuffer : IFlatbufferObject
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

	public int InsufficienciesLength
	{
		 get { } //Length: 96
	}

	public InsufficienciesBuffer __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddInsufficiencies(FlatBufferBuilder builder, VectorOffset insufficienciesOffset) { }

	public static Offset<InsufficienciesBuffer> CreateInsufficienciesBuffer(FlatBufferBuilder builder, VectorOffset insufficienciesOffset = null) { }

	public static VectorOffset CreateInsufficienciesVector(FlatBufferBuilder builder, Offset<Insufficiency>[] data) { }

	public static VectorOffset CreateInsufficienciesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateInsufficienciesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<Insufficiency>> data) { }

	public static VectorOffset CreateInsufficienciesVectorBlock(FlatBufferBuilder builder, Offset<Insufficiency>[] data) { }

	public static Offset<InsufficienciesBuffer> EndInsufficienciesBuffer(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_InsufficienciesLength() { }

	public static InsufficienciesBuffer GetRootAsInsufficienciesBuffer(ByteBuffer _bb, InsufficienciesBuffer obj) { }

	public static InsufficienciesBuffer GetRootAsInsufficienciesBuffer(ByteBuffer _bb) { }

	public Nullable<Insufficiency> Insufficiencies(int j) { }

	public static void StartInsufficienciesBuffer(FlatBufferBuilder builder) { }

	public static void StartInsufficienciesVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

