namespace Uncapped.Flatbuffers;

public struct Fuzzy : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int AiunitdataFloatsLength
	{
		 get { } //Length: 96
	}

	public int AiunitdataTagsLength
	{
		 get { } //Length: 96
	}

	public int AllowedBuildUnitTypeLength
	{
		 get { } //Length: 96
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int CrispWeightsLength
	{
		 get { } //Length: 96
	}

	public int FuzzesetsLength
	{
		 get { } //Length: 96
	}

	public int HqRulesLength
	{
		 get { } //Length: 96
	}

	public int TacticalGroupRulesLength
	{
		 get { } //Length: 96
	}

	public int UnitAbilityRulesLength
	{
		 get { } //Length: 96
	}

	public int UnitRulesLength
	{
		 get { } //Length: 96
	}

	public Fuzzy __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddAiunitdataFloats(FlatBufferBuilder builder, VectorOffset aiunitdataFloatsOffset) { }

	public static void AddAiunitdataTags(FlatBufferBuilder builder, VectorOffset aiunitdataTagsOffset) { }

	public static void AddAllowedBuildUnitType(FlatBufferBuilder builder, VectorOffset allowedBuildUnitTypeOffset) { }

	public static void AddCrispWeights(FlatBufferBuilder builder, VectorOffset crispWeightsOffset) { }

	public static void AddFuzzesets(FlatBufferBuilder builder, VectorOffset fuzzesetsOffset) { }

	public static void AddHqRules(FlatBufferBuilder builder, VectorOffset hqRulesOffset) { }

	public static void AddTacticalGroupRules(FlatBufferBuilder builder, VectorOffset tacticalGroupRulesOffset) { }

	public static void AddUnitAbilityRules(FlatBufferBuilder builder, VectorOffset unitAbilityRulesOffset) { }

	public static void AddUnitRules(FlatBufferBuilder builder, VectorOffset unitRulesOffset) { }

	public Nullable<AIUnitDataFloat> AiunitdataFloats(int j) { }

	public Nullable<AIUnitDataTag> AiunitdataTags(int j) { }

	public uint AllowedBuildUnitType(int j) { }

	public static VectorOffset CreateAiunitdataFloatsVector(FlatBufferBuilder builder, Offset<AIUnitDataFloat>[] data) { }

	public static VectorOffset CreateAiunitdataFloatsVectorBlock(FlatBufferBuilder builder, Offset<AIUnitDataFloat>[] data) { }

	public static VectorOffset CreateAiunitdataFloatsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<AIUnitDataFloat>> data) { }

	public static VectorOffset CreateAiunitdataFloatsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateAiunitdataTagsVector(FlatBufferBuilder builder, Offset<AIUnitDataTag>[] data) { }

	public static VectorOffset CreateAiunitdataTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<AIUnitDataTag>> data) { }

	public static VectorOffset CreateAiunitdataTagsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateAiunitdataTagsVectorBlock(FlatBufferBuilder builder, Offset<AIUnitDataTag>[] data) { }

	public static VectorOffset CreateAllowedBuildUnitTypeVector(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateAllowedBuildUnitTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<UInt32> data) { }

	public static VectorOffset CreateAllowedBuildUnitTypeVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateAllowedBuildUnitTypeVectorBlock(FlatBufferBuilder builder, UInt32[] data) { }

	public static VectorOffset CreateCrispWeightsVector(FlatBufferBuilder builder, Offset<CrispWeightValue>[] data) { }

	public static VectorOffset CreateCrispWeightsVectorBlock(FlatBufferBuilder builder, Offset<CrispWeightValue>[] data) { }

	public static VectorOffset CreateCrispWeightsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<CrispWeightValue>> data) { }

	public static VectorOffset CreateCrispWeightsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateFuzzesetsVector(FlatBufferBuilder builder, Offset<FuzzySet>[] data) { }

	public static VectorOffset CreateFuzzesetsVectorBlock(FlatBufferBuilder builder, Offset<FuzzySet>[] data) { }

	public static VectorOffset CreateFuzzesetsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzySet>> data) { }

	public static VectorOffset CreateFuzzesetsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static Offset<Fuzzy> CreateFuzzy(FlatBufferBuilder builder, VectorOffset unit_rulesOffset = null, VectorOffset hq_rulesOffset = null, VectorOffset unit_ability_rulesOffset = null, VectorOffset tactical_group_rulesOffset = null, VectorOffset fuzzesetsOffset = null, VectorOffset aiunitdata_floatsOffset = null, VectorOffset aiunitdata_tagsOffset = null, VectorOffset crisp_weightsOffset = null, VectorOffset allowed_build_unit_typeOffset = null) { }

	public static VectorOffset CreateHqRulesVector(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateHqRulesVectorBlock(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateHqRulesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyRules>> data) { }

	public static VectorOffset CreateHqRulesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateTacticalGroupRulesVector(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateTacticalGroupRulesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateTacticalGroupRulesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyRules>> data) { }

	public static VectorOffset CreateTacticalGroupRulesVectorBlock(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateUnitAbilityRulesVector(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateUnitAbilityRulesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateUnitAbilityRulesVectorBlock(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateUnitAbilityRulesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyRules>> data) { }

	public static VectorOffset CreateUnitRulesVector(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateUnitRulesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateUnitRulesVectorBlock(FlatBufferBuilder builder, Offset<FuzzyRules>[] data) { }

	public static VectorOffset CreateUnitRulesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyRules>> data) { }

	public Nullable<CrispWeightValue> CrispWeights(int j) { }

	public static Offset<Fuzzy> EndFuzzy(FlatBufferBuilder builder) { }

	public static void FinishFuzzyBuffer(FlatBufferBuilder builder, Offset<Fuzzy> offset) { }

	public static void FinishSizePrefixedFuzzyBuffer(FlatBufferBuilder builder, Offset<Fuzzy> offset) { }

	public Nullable<FuzzySet> Fuzzesets(int j) { }

	public int get_AiunitdataFloatsLength() { }

	public int get_AiunitdataTagsLength() { }

	public int get_AllowedBuildUnitTypeLength() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_CrispWeightsLength() { }

	public int get_FuzzesetsLength() { }

	public int get_HqRulesLength() { }

	public int get_TacticalGroupRulesLength() { }

	public int get_UnitAbilityRulesLength() { }

	public int get_UnitRulesLength() { }

	public UInt32[] GetAllowedBuildUnitTypeArray() { }

	public Span<UInt32> GetAllowedBuildUnitTypeBytes() { }

	public static Fuzzy GetRootAsFuzzy(ByteBuffer _bb, Fuzzy obj) { }

	public static Fuzzy GetRootAsFuzzy(ByteBuffer _bb) { }

	public Nullable<FuzzyRules> HqRules(int j) { }

	public static void StartAiunitdataFloatsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartAiunitdataTagsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartAllowedBuildUnitTypeVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartCrispWeightsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartFuzzesetsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartFuzzy(FlatBufferBuilder builder) { }

	public static void StartHqRulesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartTacticalGroupRulesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartUnitAbilityRulesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartUnitRulesVector(FlatBufferBuilder builder, int numElems) { }

	public Nullable<FuzzyRules> TacticalGroupRules(int j) { }

	public Nullable<FuzzyRules> UnitAbilityRules(int j) { }

	public Nullable<FuzzyRules> UnitRules(int j) { }

	public static void ValidateVersion() { }

}

