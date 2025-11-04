namespace Uncapped.Flatbuffers;

public struct FuzzyRule : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public float A
	{
		 get { } //Length: 65
	}

	public float B
	{
		 get { } //Length: 65
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public float C
	{
		 get { } //Length: 65
	}

	public float D
	{
		 get { } //Length: 65
	}

	public FuzzySetId FuzzySetId
	{
		 get { } //Length: 64
	}

	public uint Input
	{
		 get { } //Length: 64
	}

	public OperatorMode Operator
	{
		 get { } //Length: 64
	}

	public FuzzyRule __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddA(FlatBufferBuilder builder, float a) { }

	public static void AddB(FlatBufferBuilder builder, float b) { }

	public static void AddC(FlatBufferBuilder builder, float c) { }

	public static void AddD(FlatBufferBuilder builder, float d) { }

	public static void AddFuzzySetId(FlatBufferBuilder builder, FuzzySetId fuzzySetId) { }

	public static void AddInput(FlatBufferBuilder builder, uint input) { }

	public static void AddOperator(FlatBufferBuilder builder, OperatorMode operator) { }

	public static Offset<FuzzyRule> CreateFuzzyRule(FlatBufferBuilder builder, uint input = 0, FuzzySetId fuzzy_set_id = 0, float a = 0, float b = 0, float c = 0, float d = 0, OperatorMode operator = 0) { }

	public static Offset<FuzzyRule> EndFuzzyRule(FlatBufferBuilder builder) { }

	public float get_A() { }

	public float get_B() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public float get_C() { }

	public float get_D() { }

	public FuzzySetId get_FuzzySetId() { }

	public uint get_Input() { }

	public OperatorMode get_Operator() { }

	public static FuzzyRule GetRootAsFuzzyRule(ByteBuffer _bb, FuzzyRule obj) { }

	public static FuzzyRule GetRootAsFuzzyRule(ByteBuffer _bb) { }

	public static void StartFuzzyRule(FlatBufferBuilder builder) { }

	public static void ValidateVersion() { }

}

