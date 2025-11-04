namespace Uncapped.Flatbuffers;

public struct SimStats : IFlatbufferObject
{
	private Table __p; //Field offset: 0x0

	public int AbilityUseLength
	{
		 get { } //Length: 96
	}

	public int ArmySupplyLength
	{
		 get { } //Length: 96
	}

	public int BuiltLength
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

	public int DestroyedExpansionTimestampsLength
	{
		 get { } //Length: 96
	}

	public int EffectiveArmyActionsLength
	{
		 get { } //Length: 96
	}

	public int ExpansionTimestampsLength
	{
		 get { } //Length: 96
	}

	public int KillsLength
	{
		 get { } //Length: 96
	}

	public int LossesLength
	{
		 get { } //Length: 96
	}

	public int MaxArmySupplyLength
	{
		 get { } //Length: 96
	}

	public int ResourcesLength
	{
		 get { } //Length: 96
	}

	public int ResourcesSpentLength
	{
		 get { } //Length: 96
	}

	public int TechLength
	{
		 get { } //Length: 96
	}

	public int TechTimestampsLength
	{
		 get { } //Length: 96
	}

	public int TotalArmyActionsLength
	{
		 get { } //Length: 96
	}

	public SimStats __assign(int _i, ByteBuffer _bb) { }

	public override void __init(int _i, ByteBuffer _bb) { }

	public Nullable<AbilityUseTrack> AbilityUse(int j) { }

	public static void AddAbilityUse(FlatBufferBuilder builder, VectorOffset abilityUseOffset) { }

	public static void AddArmySupply(FlatBufferBuilder builder, VectorOffset armySupplyOffset) { }

	public static void AddBuilt(FlatBufferBuilder builder, VectorOffset builtOffset) { }

	public static void AddDestroyedExpansionTimestamps(FlatBufferBuilder builder, VectorOffset destroyedExpansionTimestampsOffset) { }

	public static void AddEffectiveArmyActions(FlatBufferBuilder builder, VectorOffset effectiveArmyActionsOffset) { }

	public static void AddExpansionTimestamps(FlatBufferBuilder builder, VectorOffset expansionTimestampsOffset) { }

	public static void AddKills(FlatBufferBuilder builder, VectorOffset killsOffset) { }

	public static void AddLosses(FlatBufferBuilder builder, VectorOffset lossesOffset) { }

	public static void AddMaxArmySupply(FlatBufferBuilder builder, VectorOffset maxArmySupplyOffset) { }

	public static void AddResources(FlatBufferBuilder builder, VectorOffset resourcesOffset) { }

	public static void AddResourcesSpent(FlatBufferBuilder builder, VectorOffset resourcesSpentOffset) { }

	public static void AddTech(FlatBufferBuilder builder, VectorOffset techOffset) { }

	public static void AddTechTimestamps(FlatBufferBuilder builder, VectorOffset techTimestampsOffset) { }

	public static void AddTotalArmyActions(FlatBufferBuilder builder, VectorOffset totalArmyActionsOffset) { }

	public int ArmySupply(int j) { }

	public Nullable<UnitTrack> Built(int j) { }

	public static VectorOffset CreateAbilityUseVector(FlatBufferBuilder builder, Offset<AbilityUseTrack>[] data) { }

	public static VectorOffset CreateAbilityUseVectorBlock(FlatBufferBuilder builder, Offset<AbilityUseTrack>[] data) { }

	public static VectorOffset CreateAbilityUseVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateAbilityUseVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<AbilityUseTrack>> data) { }

	public static VectorOffset CreateArmySupplyVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateArmySupplyVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateArmySupplyVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public static VectorOffset CreateArmySupplyVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateBuiltVector(FlatBufferBuilder builder, Offset<UnitTrack>[] data) { }

	public static VectorOffset CreateBuiltVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateBuiltVectorBlock(FlatBufferBuilder builder, Offset<UnitTrack>[] data) { }

	public static VectorOffset CreateBuiltVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<UnitTrack>> data) { }

	public static VectorOffset CreateDestroyedExpansionTimestampsVector(FlatBufferBuilder builder, Offset<ExpansionTimeStamp>[] data) { }

	public static VectorOffset CreateDestroyedExpansionTimestampsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateDestroyedExpansionTimestampsVectorBlock(FlatBufferBuilder builder, Offset<ExpansionTimeStamp>[] data) { }

	public static VectorOffset CreateDestroyedExpansionTimestampsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<ExpansionTimeStamp>> data) { }

	public static VectorOffset CreateEffectiveArmyActionsVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateEffectiveArmyActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public static VectorOffset CreateEffectiveArmyActionsVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateEffectiveArmyActionsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateExpansionTimestampsVector(FlatBufferBuilder builder, Offset<ExpansionTimeStamp>[] data) { }

	public static VectorOffset CreateExpansionTimestampsVectorBlock(FlatBufferBuilder builder, Offset<ExpansionTimeStamp>[] data) { }

	public static VectorOffset CreateExpansionTimestampsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<ExpansionTimeStamp>> data) { }

	public static VectorOffset CreateExpansionTimestampsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateKillsVector(FlatBufferBuilder builder, Offset<UnitTrack>[] data) { }

	public static VectorOffset CreateKillsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateKillsVectorBlock(FlatBufferBuilder builder, Offset<UnitTrack>[] data) { }

	public static VectorOffset CreateKillsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<UnitTrack>> data) { }

	public static VectorOffset CreateLossesVector(FlatBufferBuilder builder, Offset<UnitTrack>[] data) { }

	public static VectorOffset CreateLossesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateLossesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<UnitTrack>> data) { }

	public static VectorOffset CreateLossesVectorBlock(FlatBufferBuilder builder, Offset<UnitTrack>[] data) { }

	public static VectorOffset CreateMaxArmySupplyVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateMaxArmySupplyVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public static VectorOffset CreateMaxArmySupplyVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateMaxArmySupplyVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateResourcesSpentVector(FlatBufferBuilder builder, Offset<ResourceTrack>[] data) { }

	public static VectorOffset CreateResourcesSpentVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateResourcesSpentVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<ResourceTrack>> data) { }

	public static VectorOffset CreateResourcesSpentVectorBlock(FlatBufferBuilder builder, Offset<ResourceTrack>[] data) { }

	public static VectorOffset CreateResourcesVector(FlatBufferBuilder builder, Offset<ResourceTrack>[] data) { }

	public static VectorOffset CreateResourcesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateResourcesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<ResourceTrack>> data) { }

	public static VectorOffset CreateResourcesVectorBlock(FlatBufferBuilder builder, Offset<ResourceTrack>[] data) { }

	public static Offset<SimStats> CreateSimStats(FlatBufferBuilder builder, VectorOffset killsOffset = null, VectorOffset lossesOffset = null, VectorOffset builtOffset = null, VectorOffset ability_useOffset = null, VectorOffset resourcesOffset = null, VectorOffset resources_spentOffset = null, VectorOffset techOffset = null, VectorOffset total_army_actionsOffset = null, VectorOffset effective_army_actionsOffset = null, VectorOffset expansion_timestampsOffset = null, VectorOffset destroyed_expansion_timestampsOffset = null, VectorOffset tech_timestampsOffset = null, VectorOffset max_army_supplyOffset = null, VectorOffset army_supplyOffset = null) { }

	public static VectorOffset CreateTechTimestampsVector(FlatBufferBuilder builder, Offset<TechTimeStamp>[] data) { }

	public static VectorOffset CreateTechTimestampsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateTechTimestampsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<TechTimeStamp>> data) { }

	public static VectorOffset CreateTechTimestampsVectorBlock(FlatBufferBuilder builder, Offset<TechTimeStamp>[] data) { }

	public static VectorOffset CreateTechVector(FlatBufferBuilder builder, Offset<TechTrack>[] data) { }

	public static VectorOffset CreateTechVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset`1<TechTrack>> data) { }

	public static VectorOffset CreateTechVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateTechVectorBlock(FlatBufferBuilder builder, Offset<TechTrack>[] data) { }

	public static VectorOffset CreateTotalArmyActionsVector(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateTotalArmyActionsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes) { }

	public static VectorOffset CreateTotalArmyActionsVectorBlock(FlatBufferBuilder builder, Int32[] data) { }

	public static VectorOffset CreateTotalArmyActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Int32> data) { }

	public Nullable<ExpansionTimeStamp> DestroyedExpansionTimestamps(int j) { }

	public int EffectiveArmyActions(int j) { }

	public static Offset<SimStats> EndSimStats(FlatBufferBuilder builder) { }

	public Nullable<ExpansionTimeStamp> ExpansionTimestamps(int j) { }

	public int get_AbilityUseLength() { }

	public int get_ArmySupplyLength() { }

	public int get_BuiltLength() { }

	public override ByteBuffer get_ByteBuffer() { }

	public int get_ByteBufferPosition() { }

	public int get_DestroyedExpansionTimestampsLength() { }

	public int get_EffectiveArmyActionsLength() { }

	public int get_ExpansionTimestampsLength() { }

	public int get_KillsLength() { }

	public int get_LossesLength() { }

	public int get_MaxArmySupplyLength() { }

	public int get_ResourcesLength() { }

	public int get_ResourcesSpentLength() { }

	public int get_TechLength() { }

	public int get_TechTimestampsLength() { }

	public int get_TotalArmyActionsLength() { }

	public Int32[] GetArmySupplyArray() { }

	public Span<Int32> GetArmySupplyBytes() { }

	public Int32[] GetEffectiveArmyActionsArray() { }

	public Span<Int32> GetEffectiveArmyActionsBytes() { }

	public Int32[] GetMaxArmySupplyArray() { }

	public Span<Int32> GetMaxArmySupplyBytes() { }

	public static SimStats GetRootAsSimStats(ByteBuffer _bb, SimStats obj) { }

	public static SimStats GetRootAsSimStats(ByteBuffer _bb) { }

	public Int32[] GetTotalArmyActionsArray() { }

	public Span<Int32> GetTotalArmyActionsBytes() { }

	public Nullable<UnitTrack> Kills(int j) { }

	public Nullable<UnitTrack> Losses(int j) { }

	public int MaxArmySupply(int j) { }

	public Nullable<ResourceTrack> Resources(int j) { }

	public Nullable<ResourceTrack> ResourcesSpent(int j) { }

	public static void StartAbilityUseVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartArmySupplyVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartBuiltVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartDestroyedExpansionTimestampsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartEffectiveArmyActionsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartExpansionTimestampsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartKillsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartLossesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartMaxArmySupplyVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartResourcesSpentVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartResourcesVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartSimStats(FlatBufferBuilder builder) { }

	public static void StartTechTimestampsVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartTechVector(FlatBufferBuilder builder, int numElems) { }

	public static void StartTotalArmyActionsVector(FlatBufferBuilder builder, int numElems) { }

	public Nullable<TechTrack> Tech(int j) { }

	public Nullable<TechTimeStamp> TechTimestamps(int j) { }

	public int TotalArmyActions(int j) { }

	public static void ValidateVersion() { }

}

