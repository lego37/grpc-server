namespace Uncapped.Flatbuffers;

public struct FuzzyDebug : IFlatbufferObject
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

	public int InputsLength
	{
		 get { } //Length: 96
	}

	public int OutputLength
	{
		 get { } //Length: 96
	}

	public int RulesSetsLength
	{
		 get { } //Length: 96
	}

	public FuzzyDebug __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddInputs(FlatBufferBuilder builder, VectorOffset inputsOffset) { }

	public static void AddOutput(FlatBufferBuilder builder, VectorOffset outputOffset) { }

	public static void AddRulesSets(FlatBufferBuilder builder, VectorOffset rulesSetsOffset) { }

	public static Offset<FuzzyDebug> CreateFuzzyDebug(FlatBufferBuilder builder, VectorOffset inputsOffset = null, VectorOffset rules_setsOffset = null, VectorOffset outputOffset = null) { }

	public static VectorOffset CreateInputsVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateInputsVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateInputsVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreateInputsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateOutputVector(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateOutputVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateOutputVectorBlock(FlatBufferBuilder builder, ArraySegment<Single> data) { }

	public static VectorOffset CreateOutputVectorBlock(FlatBufferBuilder builder, Single[] data) { }

	public static VectorOffset CreateRulesSetsVector(FlatBufferBuilder builder, Offset<RuleSetDebug>[] data) { }

	public static VectorOffset CreateRulesSetsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateRulesSetsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<RuleSetDebug>> data) { }

	public static VectorOffset CreateRulesSetsVectorBlock(FlatBufferBuilder builder, Offset<RuleSetDebug>[] data) { }

	public static Offset<FuzzyDebug> EndFuzzyDebug(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_InputsLength() { }

	public int get_OutputLength() { }

	public int get_RulesSetsLength() { }

	public Single[] GetInputsArray() { }

	public Span<Single> GetInputsBytes() { }

	public Single[] GetOutputArray() { }

	public Span<Single> GetOutputBytes() { }

	public static FuzzyDebug GetRootAsFuzzyDebug(ByteBuffer _bb, FuzzyDebug obj) { }

	public static FuzzyDebug GetRootAsFuzzyDebug(ByteBuffer _bb) { }

	public float Inputs(int j) { }

	public float Output(int j) { }

	public Nullable<RuleSetDebug> RulesSets(int j) { }

	public static void StartFuzzyDebug(FlatBufferBuilder builder) { }

	public static void StartInputsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartOutputVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartRulesSetsVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

