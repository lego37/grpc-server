namespace Uncapped.Flatbuffers;

public struct FuzzyRules : IFlatbufferObject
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

	public int CrispOutputsLength
	{
		 get { } //Length: 96
	}

	public uint Id
	{
		 get { } //Length: 64
	}

	public int RulesLength
	{
		 get { } //Length: 96
	}

	public FuzzyRules __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddCrispOutputs(FlatBufferBuilder builder, VectorOffset crispOutputsOffset) { }

	public static void AddId(FlatBufferBuilder builder, uint id) { }

	public static void AddRules(FlatBufferBuilder builder, VectorOffset rulesOffset) { }

	public static VectorOffset CreateCrispOutputsVector(FlatBufferBuilder builder, Offset<CrispOutput>[] data) { }

	public static VectorOffset CreateCrispOutputsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateCrispOutputsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<CrispOutput>> data) { }

	public static VectorOffset CreateCrispOutputsVectorBlock(FlatBufferBuilder builder, Offset<CrispOutput>[] data) { }

	public static Offset<FuzzyRules> CreateFuzzyRules(FlatBufferBuilder builder, uint id = 0, VectorOffset rulesOffset = null, VectorOffset crisp_outputsOffset = null) { }

	public static VectorOffset CreateRulesVector(FlatBufferBuilder builder, Offset<FuzzyRule>[] data) { }

	public static VectorOffset CreateRulesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyRule>> data) { }

	public static VectorOffset CreateRulesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateRulesVectorBlock(FlatBufferBuilder builder, Offset<FuzzyRule>[] data) { }

	public Nullable<CrispOutput> CrispOutputs(int j) { }

	public static Offset<FuzzyRules> EndFuzzyRules(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CrispOutputsLength() { }

	public uint get_Id() { }

	public int get_RulesLength() { }

	public static FuzzyRules GetRootAsFuzzyRules(ByteBuffer _bb, FuzzyRules obj) { }

	public static FuzzyRules GetRootAsFuzzyRules(ByteBuffer _bb) { }

	public Nullable<FuzzyRule> Rules(int j) { }

	public static void StartCrispOutputsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartFuzzyRules(FlatBufferBuilder builder) { }

	public static void StartRulesVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

