namespace Uncapped.Flatbuffers;

public struct AIFuzzyInfo : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int AiIssuedCommendsLength
	{
		 get { } //Length: 96
	}

	public int AiMovePointsLength
	{
		 get { } //Length: 96
	}

	public uint Armyid
	{
		 get { } //Length: 64
	}

	public override ByteBuffer ByteBuffer
	{
		 get { } //Length: 5
	}

	public int ByteBufferPosition
	{
		 get { } //Length: 3
	}

	public int HqLength
	{
		 get { } //Length: 96
	}

	public int TacticalGroupLength
	{
		 get { } //Length: 96
	}

	public int UnitGroupsAbilityLength
	{
		 get { } //Length: 96
	}

	public int UnitGroupsLength
	{
		 get { } //Length: 96
	}

	public AIFuzzyInfo __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public static void AddAiIssuedCommends(FlatBufferBuilder builder, VectorOffset aiIssuedCommendsOffset) { }

	public static void AddAiMovePoints(FlatBufferBuilder builder, VectorOffset aiMovePointsOffset) { }

	public static void AddArmyid(FlatBufferBuilder builder, uint armyid) { }

	public static void AddHq(FlatBufferBuilder builder, VectorOffset hqOffset) { }

	public static void AddTacticalGroup(FlatBufferBuilder builder, VectorOffset tacticalGroupOffset) { }

	public static void AddUnitGroups(FlatBufferBuilder builder, VectorOffset unitGroupsOffset) { }

	public static void AddUnitGroupsAbility(FlatBufferBuilder builder, VectorOffset unitGroupsAbilityOffset) { }

	public Nullable<AIDebugCommand> AiIssuedCommends(int j) { }

	public Nullable<AIDebugPosition> AiMovePoints(int j) { }

	public static Offset<AIFuzzyInfo> CreateAIFuzzyInfo(FlatBufferBuilder builder, uint armyid = 0, VectorOffset unit_groupsOffset = null, VectorOffset hqOffset = null, VectorOffset unit_groups_abilityOffset = null, VectorOffset tactical_groupOffset = null, VectorOffset ai_move_pointsOffset = null, VectorOffset ai_issued_commendsOffset = null) { }

	public static VectorOffset CreateHqVector(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateHqVectorBlock(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateHqVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateHqVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyDebug>> data) { }

	public static VectorOffset CreateTacticalGroupVector(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateTacticalGroupVectorBlock(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateTacticalGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyDebug>> data) { }

	public static VectorOffset CreateTacticalGroupVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateUnitGroupsAbilityVector(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateUnitGroupsAbilityVectorBlock(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateUnitGroupsAbilityVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateUnitGroupsAbilityVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyDebug>> data) { }

	public static VectorOffset CreateUnitGroupsVector(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateUnitGroupsVectorBlock(FlatBufferBuilder builder, Offset<FuzzyDebug>[] data) { }

	public static VectorOffset CreateUnitGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<FuzzyDebug>> data) { }

	public static VectorOffset CreateUnitGroupsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static Offset<AIFuzzyInfo> EndAIFuzzyInfo(FlatBufferBuilder builder) { }

	public int get_AiIssuedCommendsLength() { }

	public int get_AiMovePointsLength() { }

	public uint get_Armyid() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_HqLength() { }

	public int get_TacticalGroupLength() { }

	public int get_UnitGroupsAbilityLength() { }

	public int get_UnitGroupsLength() { }

	public static AIFuzzyInfo GetRootAsAIFuzzyInfo(ByteBuffer _bb) { }

	public static AIFuzzyInfo GetRootAsAIFuzzyInfo(ByteBuffer _bb, AIFuzzyInfo obj) { }

	public Nullable<FuzzyDebug> Hq(int j) { }

	public static void StartAIFuzzyInfo(FlatBufferBuilder builder) { }

	public static void StartAiIssuedCommendsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartAiMovePointsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartHqVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartTacticalGroupVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartUnitGroupsAbilityVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartUnitGroupsVector(FlatBufferBuilder builder, int numElems) { }

	public Nullable<FuzzyDebug> TacticalGroup(int j) { }

	public Nullable<FuzzyDebug> UnitGroups(int j) { }

	public Nullable<FuzzyDebug> UnitGroupsAbility(int j) { }

	public static void ValidateVersion() { }

}

