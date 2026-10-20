namespace Uncapped.Flatbuffers;

public struct RuleInfoDebug : IFlatbufferObject
{
	private Struct __p; //Field offset: 0x0

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public FuzzySetId Fuzzyset
	{
		 get { } //Length: 38
	}

	public uint Inputindex
	{
		 get { } //Length: 35
	}

	public OperatorMode Operator
	{
		 get { } //Length: 38
	}

	public float Result
	{
		 get { } //Length: 38
	}

	public RuleInfoDebug __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static Offset<RuleInfoDebug> CreateRuleInfoDebug(FlatBufferBuilder builder, uint Inputindex, FuzzySetId Fuzzyset, float Result, OperatorMode Operator) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public FuzzySetId get_Fuzzyset() { }

	public uint get_Inputindex() { }

	public OperatorMode get_Operator() { }

	public float get_Result() { }

}

