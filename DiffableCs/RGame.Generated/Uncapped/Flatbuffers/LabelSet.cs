namespace Uncapped.Flatbuffers;

public struct LabelSet : IFlatbufferObject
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

	public int LabelsLength
	{
		 get { } //Length: 96
	}

	public LabelSet __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddLabels(FlatBufferBuilder builder, VectorOffset labelsOffset) { }

	public static Offset<LabelSet> CreateLabelSet(FlatBufferBuilder builder, VectorOffset labelsOffset = null) { }

	public static VectorOffset CreateLabelsVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateLabelsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateLabelsVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateLabelsVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static Offset<LabelSet> EndLabelSet(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_LabelsLength() { }

	public UInt32[] GetLabelsArray() { }

	public Span<UInt32> GetLabelsBytes() { }

	public static LabelSet GetRootAsLabelSet(ByteBuffer _bb, LabelSet obj) { }

	public static LabelSet GetRootAsLabelSet(ByteBuffer _bb) { }

	public uint Labels(int j) { }

	public static void StartLabelSet(FlatBufferBuilder builder) { }

	public static void StartLabelsVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

