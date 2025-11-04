namespace Uncapped.Flatbuffers;

public struct LabelSets : IFlatbufferObject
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

	public int LabelSets_Length
	{
		 get { } //Length: 96
	}

	public int LabelStringsLength
	{
		 get { } //Length: 96
	}

	public LabelSets __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddLabelSets(FlatBufferBuilder builder, VectorOffset labelSetsOffset) { }

	public static void AddLabelStrings(FlatBufferBuilder builder, VectorOffset labelStringsOffset) { }

	public static Offset<LabelSets> CreateLabelSets(FlatBufferBuilder builder, VectorOffset label_stringsOffset = null, VectorOffset label_setsOffset = null) { }

	public static VectorOffset CreateLabelSetsVector(FlatBufferBuilder builder, Offset<LabelSet>[] data) { }

	public static VectorOffset CreateLabelSetsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateLabelSetsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<LabelSet>> data) { }

	public static VectorOffset CreateLabelSetsVectorBlock(FlatBufferBuilder builder, Offset<LabelSet>[] data) { }

	public static VectorOffset CreateLabelStringsVector(FlatBufferBuilder builder, StringOffset[] data) { }

	public static VectorOffset CreateLabelStringsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateLabelStringsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data) { }

	public static VectorOffset CreateLabelStringsVectorBlock(FlatBufferBuilder builder, StringOffset[] data) { }

	public static Offset<LabelSets> EndLabelSets(FlatBufferBuilder builder) { }

	public static void FinishLabelSetsBuffer(FlatBufferBuilder builder, Offset<LabelSets> offset) { }

	public static void FinishSizePrefixedLabelSetsBuffer(FlatBufferBuilder builder, Offset<LabelSets> offset) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_LabelSets_Length() { }

	public int get_LabelStringsLength() { }

	public static LabelSets GetRootAsLabelSets(ByteBuffer _bb, LabelSets obj) { }

	public static LabelSets GetRootAsLabelSets(ByteBuffer _bb) { }

	public Nullable<LabelSet> LabelSets_(int j) { }

	public string LabelStrings(int j) { }

	public static void StartLabelSets(FlatBufferBuilder builder) { }

	public static void StartLabelSetsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartLabelStringsVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

