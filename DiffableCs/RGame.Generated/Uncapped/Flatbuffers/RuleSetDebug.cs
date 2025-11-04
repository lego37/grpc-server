namespace Uncapped.Flatbuffers;

public struct RuleSetDebug : IFlatbufferObject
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

	public uint Id
	{
		 get { } //Length: 64
	}

	public int ResultsLength
	{
		 get { } //Length: 96
	}

	public int RulesLength
	{
		 get { } //Length: 96
	}

	public RuleSetDebug __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddId(FlatBufferBuilder builder, uint id) { }

	public static void AddResults(FlatBufferBuilder builder, VectorOffset resultsOffset) { }

	public static void AddRules(FlatBufferBuilder builder, VectorOffset rulesOffset) { }

	public static Offset<RuleSetDebug> CreateRuleSetDebug(FlatBufferBuilder builder, uint id = 0, VectorOffset rulesOffset = null, VectorOffset resultsOffset = null) { }

	public static Offset<RuleSetDebug> EndRuleSetDebug(FlatBufferBuilder builder) { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public uint get_Id() { }

	public int get_ResultsLength() { }

	public int get_RulesLength() { }

	public static RuleSetDebug GetRootAsRuleSetDebug(ByteBuffer _bb, RuleSetDebug obj) { }

	public static RuleSetDebug GetRootAsRuleSetDebug(ByteBuffer _bb) { }

	public Nullable<OutputInfoDebug> Results(int j) { }

	public Nullable<RuleInfoDebug> Rules(int j) { }

	public static void StartResultsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartRuleSetDebug(FlatBufferBuilder builder) { }

	public static void StartRulesVector(FlatBufferBuilder builder, int numElems) { }

	public static void ValidateVersion() { }

}

