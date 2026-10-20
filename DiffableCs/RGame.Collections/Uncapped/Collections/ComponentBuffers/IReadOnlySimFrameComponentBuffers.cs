namespace Uncapped.Collections.ComponentBuffers;

public interface IReadOnlySimFrameComponentBuffers
{

	public IReadOnlyComponentArrayBuffer<SimAbilityCharge> AbilityChargesBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<Single> ActivationDataBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<Quaternion> AimingRotationBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<UInt32> ArmyBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlySparseDataSet<ArmyResources> ArmyResourcesBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentBuffer<AttackCycleInfo> AttackCycleInfoBuffer
	{
		 get { } //Length: 0
	}

	public BalanceOfPower BalanceOfPower
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentArrayBuffer<SimCommand> CommandsBuffer
	{
		 get { } //Length: 0
	}

	public int FrameNumber
	{
		 get { } //Length: 0
	}

	public GameState GameState
	{
		 get { } //Length: 0
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"currentHealth", "maxHealth"}])]
	public IReadOnlyComponentBuffer<ValueTuple`2<Int32, Int32>> HealthBuffer
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<HitByEventData> HitByData
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentBuffer<HQData> HQDataBuffer
	{
		 get { } //Length: 0
	}

	public ReadOnlySpan<Insufficiency> Insufficiencies
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<CachedLabelSet`1<UnitLabelType>> LabelBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentBuffer<LoadCapacity> LoadCapacityBuffer
	{
		 get { } //Length: 0
	}

	public uint LocalAllianceId
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<Vector3> PositionBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentBuffer<ResourceBuildingData> ResourceBuildingBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<Quaternion> RotationBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentBuffer<SelfDestructAuthorizationData> SelfDestructAuthorizationBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<Single> SetupElapsedTimeBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<CachedLabelSet`1<SimPresentationLabelType>> SimPresentationLabelsBuffer
	{
		 get { } //Length: 0
	}

	public SimStats SimStats
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<UInt32> SpatialClustersBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<EntityState> StateBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentArrayBuffer<StatusEffectData> StatusEffectsBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<UInt32> TargetsBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentBuffer<TechInfo> TechInfoBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<UInt32> TypeBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyNativeSparseDataSet<Vector3> VelocityBuffer
	{
		 get { } //Length: 0
	}

	public IReadOnlyComponentArrayBuffer<SimAbilityCharge> get_AbilityChargesBuffer() { }

	public IReadOnlyNativeSparseDataSet<Single> get_ActivationDataBuffer() { }

	public IReadOnlyNativeSparseDataSet<Quaternion> get_AimingRotationBuffer() { }

	public IReadOnlyNativeSparseDataSet<UInt32> get_ArmyBuffer() { }

	public IReadOnlySparseDataSet<ArmyResources> get_ArmyResourcesBuffer() { }

	public IReadOnlyComponentBuffer<AttackCycleInfo> get_AttackCycleInfoBuffer() { }

	public BalanceOfPower get_BalanceOfPower() { }

	public IReadOnlyComponentArrayBuffer<SimCommand> get_CommandsBuffer() { }

	public int get_FrameNumber() { }

	public GameState get_GameState() { }

	public IReadOnlyComponentBuffer<ValueTuple`2<Int32, Int32>> get_HealthBuffer() { }

	public ReadOnlySpan<HitByEventData> get_HitByData() { }

	public IReadOnlyComponentBuffer<HQData> get_HQDataBuffer() { }

	public ReadOnlySpan<Insufficiency> get_Insufficiencies() { }

	public IReadOnlyNativeSparseDataSet<CachedLabelSet`1<UnitLabelType>> get_LabelBuffer() { }

	public IReadOnlyComponentBuffer<LoadCapacity> get_LoadCapacityBuffer() { }

	public uint get_LocalAllianceId() { }

	public IReadOnlyNativeSparseDataSet<Vector3> get_PositionBuffer() { }

	public IReadOnlyComponentBuffer<ResourceBuildingData> get_ResourceBuildingBuffer() { }

	public IReadOnlyNativeSparseDataSet<Quaternion> get_RotationBuffer() { }

	public IReadOnlyComponentBuffer<SelfDestructAuthorizationData> get_SelfDestructAuthorizationBuffer() { }

	public IReadOnlyNativeSparseDataSet<Single> get_SetupElapsedTimeBuffer() { }

	public IReadOnlyNativeSparseDataSet<CachedLabelSet`1<SimPresentationLabelType>> get_SimPresentationLabelsBuffer() { }

	public SimStats get_SimStats() { }

	public IReadOnlyNativeSparseDataSet<UInt32> get_SpatialClustersBuffer() { }

	public IReadOnlyNativeSparseDataSet<EntityState> get_StateBuffer() { }

	public IReadOnlyComponentArrayBuffer<StatusEffectData> get_StatusEffectsBuffer() { }

	public IReadOnlyNativeSparseDataSet<UInt32> get_TargetsBuffer() { }

	public IReadOnlyComponentBuffer<TechInfo> get_TechInfoBuffer() { }

	public IReadOnlyNativeSparseDataSet<UInt32> get_TypeBuffer() { }

	public IReadOnlyNativeSparseDataSet<Vector3> get_VelocityBuffer() { }

}

