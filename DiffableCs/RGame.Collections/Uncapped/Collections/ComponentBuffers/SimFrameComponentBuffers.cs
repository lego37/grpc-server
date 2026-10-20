namespace Uncapped.Collections.ComponentBuffers;

[DebuggerDisplay("Frame {FrameNumber}")]
public class SimFrameComponentBuffers : FlatBufferByteBuffer, IReadOnlySimFrameComponentBuffers
{
	public static readonly int CommandsFrameCapacity; //Field offset: 0x0
	private static readonly Quaternion FlipRotation; //Field offset: 0x4
	private bool _isPerspectiveFlipped; //Field offset: 0x28
	private SimFrame _simFrame; //Field offset: 0x30
	[CompilerGenerated]
	private int <FrameNumber>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private uint <LocalArmyId>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private uint <LocalAllianceId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly NativeComponentBuffer<UInt32> <ArmyBuffer>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly NativeComponentBuffer<UInt32> <TypeBuffer>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly NativeComponentBuffer<EntityState> <StateBuffer>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"currentHealth", "maxHealth"}])]
	private readonly ComponentBuffer<ValueTuple`2<Int32, Int32>> <HealthBuffer>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly NativeComponentBuffer<UInt32> <TargetsBuffer>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly NativeComponentBuffer<Vector3> <PositionBuffer>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly NativeComponentBuffer<Quaternion> <RotationBuffer>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly NativeComponentBuffer<Quaternion> <AimingRotationBuffer>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly NativeComponentBuffer<Vector3> <VelocityBuffer>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly NativeComponentBuffer<CachedLabelSet`1<UnitLabelType>> <LabelBuffer>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly NativeComponentBuffer<Single> <ActivationDataBuffer>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ComponentBuffer<HQData> <HQDataBuffer>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly ComponentBuffer<TechInfo> <TechInfoBuffer>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly ComponentArrayBuffer<SimCommand> <CommandsBuffer>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly ComponentArrayBuffer<SimAbilityCharge> <AbilityChargesBuffer>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly ComponentArrayBuffer<StatusEffectData> <StatusEffectsBuffer>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly ComponentBuffer<LoadCapacity> <LoadCapacityBuffer>k__BackingField; //Field offset: 0xD0
	private FixedCapacityArray<HitByEventData> _hitByData; //Field offset: 0xD8
	[CompilerGenerated]
	private BalanceOfPower <BalanceOfPower>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly SparseDataSet<ArmyResources> <ArmyResourcesBuffer>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly ComponentBuffer<ResourceBuildingData> <ResourceBuildingBuffer>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private GameState <GameState>k__BackingField; //Field offset: 0x100
	private FixedCapacityArray<Insufficiency> _insufficiencies; //Field offset: 0x110
	[CompilerGenerated]
	private readonly ComponentBuffer<SelfDestructAuthorizationData> <SelfDestructAuthorizationBuffer>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly NativeComponentBuffer<CachedLabelSet`1<SimPresentationLabelType>> <PresentationLabelBuffer>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private SimStats <SimStats>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly NativeComponentBuffer<Single> <SetupElapsedTimeBuffer>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly NativeComponentBuffer<UInt32> <SpatialClustersBuffer>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly ComponentBuffer<AttackCycleInfo> <AttackCycleInfoBuffer>k__BackingField; //Field offset: 0x140

	public ComponentArrayBuffer<SimAbilityCharge> AbilityChargesBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<Single> ActivationDataBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<Quaternion> AimingRotationBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<UInt32> ArmyBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SparseDataSet<ArmyResources> ArmyResourcesBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ComponentBuffer<AttackCycleInfo> AttackCycleInfoBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override BalanceOfPower BalanceOfPower
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public ComponentArrayBuffer<SimCommand> CommandsBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override int FrameNumber
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override GameState GameState
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		private set { } //Length: 82
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"currentHealth", "maxHealth"}])]
	public ComponentBuffer<ValueTuple`2<Int32, Int32>> HealthBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ComponentBuffer<HQData> HQDataBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override ReadOnlySpan<Insufficiency> Insufficiencies
	{
		 get { } //Length: 250
	}

	public NativeComponentBuffer<CachedLabelSet`1<UnitLabelType>> LabelBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ComponentBuffer<LoadCapacity> LoadCapacityBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override uint LocalAllianceId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private uint LocalArmyId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public NativeComponentBuffer<Vector3> PositionBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public NativeComponentBuffer<CachedLabelSet`1<SimPresentationLabelType>> PresentationLabelBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ComponentBuffer<ResourceBuildingData> ResourceBuildingBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<Quaternion> RotationBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ComponentBuffer<SelfDestructAuthorizationData> SelfDestructAuthorizationBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<Single> SetupElapsedTimeBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private override SimStats SimStats
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 82
	}

	public NativeComponentBuffer<UInt32> SpatialClustersBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<EntityState> StateBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ComponentArrayBuffer<StatusEffectData> StatusEffectsBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<UInt32> TargetsBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ComponentBuffer<TechInfo> TechInfoBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NativeComponentBuffer<UInt32> TypeBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private override IReadOnlyComponentArrayBuffer<SimAbilityCharge> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.AbilityChargesBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<Single> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.ActivationDataBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<Quaternion> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.AimingRotationBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.ArmyBuffer
	{
		private get { } //Length: 5
	}

	private override IReadOnlySparseDataSet<ArmyResources> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.ArmyResourcesBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyComponentBuffer<AttackCycleInfo> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.AttackCycleInfoBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyComponentArrayBuffer<SimCommand> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.CommandsBuffer
	{
		private get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"currentHealth", "maxHealth"}])]
	private override IReadOnlyComponentBuffer<ValueTuple`2<Int32, Int32>> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.HealthBuffer
	{
		private get { } //Length: 5
	}

	private override ReadOnlySpan<HitByEventData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.HitByData
	{
		private get { } //Length: 250
	}

	private override IReadOnlyComponentBuffer<HQData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.HQDataBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<CachedLabelSet`1<UnitLabelType>> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.LabelBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyComponentBuffer<LoadCapacity> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.LoadCapacityBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<Vector3> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.PositionBuffer
	{
		private get { } //Length: 5
	}

	private override IReadOnlyComponentBuffer<ResourceBuildingData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.ResourceBuildingBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<Quaternion> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.RotationBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyComponentBuffer<SelfDestructAuthorizationData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.SelfDestructAuthorizationBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<Single> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.SetupElapsedTimeBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<CachedLabelSet`1<SimPresentationLabelType>> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.SimPresentationLabelsBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.SpatialClustersBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<EntityState> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.StateBuffer
	{
		private get { } //Length: 5
	}

	private override IReadOnlyComponentArrayBuffer<StatusEffectData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.StatusEffectsBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.TargetsBuffer
	{
		private get { } //Length: 5
	}

	private override IReadOnlyComponentBuffer<TechInfo> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.TechInfoBuffer
	{
		private get { } //Length: 8
	}

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.TypeBuffer
	{
		private get { } //Length: 5
	}

	private override IReadOnlyNativeSparseDataSet<Vector3> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.VelocityBuffer
	{
		private get { } //Length: 8
	}

	public NativeComponentBuffer<Vector3> VelocityBuffer
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static SimFrameComponentBuffers() { }

	public SimFrameComponentBuffers(NativeByteArrayAllocator allocator) { }

	public SimFrameComponentBuffers(int initialSize) { }

	public virtual void Dispose() { }

	public void FlipPerspective(bool flipPerspective) { }

	public SimFrameComponentBufferUsageMetrics GatherMetrics() { }

	[CompilerGenerated]
	public ComponentArrayBuffer<SimAbilityCharge> get_AbilityChargesBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<Single> get_ActivationDataBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<Quaternion> get_AimingRotationBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<UInt32> get_ArmyBuffer() { }

	[CompilerGenerated]
	public SparseDataSet<ArmyResources> get_ArmyResourcesBuffer() { }

	[CompilerGenerated]
	public ComponentBuffer<AttackCycleInfo> get_AttackCycleInfoBuffer() { }

	[CompilerGenerated]
	public override BalanceOfPower get_BalanceOfPower() { }

	[CompilerGenerated]
	public ComponentArrayBuffer<SimCommand> get_CommandsBuffer() { }

	[CompilerGenerated]
	public override int get_FrameNumber() { }

	[CompilerGenerated]
	public override GameState get_GameState() { }

	[CompilerGenerated]
	public ComponentBuffer<ValueTuple`2<Int32, Int32>> get_HealthBuffer() { }

	[CompilerGenerated]
	public ComponentBuffer<HQData> get_HQDataBuffer() { }

	public override ReadOnlySpan<Insufficiency> get_Insufficiencies() { }

	[CompilerGenerated]
	public NativeComponentBuffer<CachedLabelSet`1<UnitLabelType>> get_LabelBuffer() { }

	[CompilerGenerated]
	public ComponentBuffer<LoadCapacity> get_LoadCapacityBuffer() { }

	[CompilerGenerated]
	public override uint get_LocalAllianceId() { }

	[CompilerGenerated]
	public uint get_LocalArmyId() { }

	[CompilerGenerated]
	public NativeComponentBuffer<Vector3> get_PositionBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<CachedLabelSet`1<SimPresentationLabelType>> get_PresentationLabelBuffer() { }

	[CompilerGenerated]
	public ComponentBuffer<ResourceBuildingData> get_ResourceBuildingBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<Quaternion> get_RotationBuffer() { }

	[CompilerGenerated]
	public ComponentBuffer<SelfDestructAuthorizationData> get_SelfDestructAuthorizationBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<Single> get_SetupElapsedTimeBuffer() { }

	[CompilerGenerated]
	public override SimStats get_SimStats() { }

	[CompilerGenerated]
	public NativeComponentBuffer<UInt32> get_SpatialClustersBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<EntityState> get_StateBuffer() { }

	[CompilerGenerated]
	public ComponentArrayBuffer<StatusEffectData> get_StatusEffectsBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<UInt32> get_TargetsBuffer() { }

	[CompilerGenerated]
	public ComponentBuffer<TechInfo> get_TechInfoBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<UInt32> get_TypeBuffer() { }

	[CompilerGenerated]
	public NativeComponentBuffer<Vector3> get_VelocityBuffer() { }

	private void PopulatePrimitiveBuffer(NativeSparseDataSet<T> destBuffer, ReadOnlySpan<UInt32> entitySpan, int dataOffset, int dataLength, string bufferName) { }

	private void PopulateQuaternionBuffer(NativeComponentBuffer<Quaternion> destBuffer, ReadOnlySpan<UInt32> entitySpan, int dataOffset, int dataLength, string bufferName) { }

	private void PopulateVectorBuffer(NativeComponentBuffer<Vector3> destBuffer, ReadOnlySpan<UInt32> entitySpan, int dataOffset, int dataLength, string bufferName) { }

	[CompilerGenerated]
	private void set_BalanceOfPower(BalanceOfPower value) { }

	[CompilerGenerated]
	private void set_FrameNumber(int value) { }

	[CompilerGenerated]
	private void set_GameState(GameState value) { }

	[CompilerGenerated]
	private void set_LocalAllianceId(uint value) { }

	[CompilerGenerated]
	private void set_LocalArmyId(uint value) { }

	[CompilerGenerated]
	private void set_SimStats(SimStats value) { }

	private override IReadOnlyComponentArrayBuffer<SimAbilityCharge> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_AbilityChargesBuffer() { }

	private override IReadOnlyNativeSparseDataSet<Single> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_ActivationDataBuffer() { }

	private override IReadOnlyNativeSparseDataSet<Quaternion> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_AimingRotationBuffer() { }

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_ArmyBuffer() { }

	private override IReadOnlySparseDataSet<ArmyResources> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_ArmyResourcesBuffer() { }

	private override IReadOnlyComponentBuffer<AttackCycleInfo> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_AttackCycleInfoBuffer() { }

	private override IReadOnlyComponentArrayBuffer<SimCommand> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_CommandsBuffer() { }

	private override IReadOnlyComponentBuffer<ValueTuple`2<Int32, Int32>> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_HealthBuffer() { }

	private override ReadOnlySpan<HitByEventData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_HitByData() { }

	private override IReadOnlyComponentBuffer<HQData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_HQDataBuffer() { }

	private override IReadOnlyNativeSparseDataSet<CachedLabelSet`1<UnitLabelType>> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_LabelBuffer() { }

	private override IReadOnlyComponentBuffer<LoadCapacity> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_LoadCapacityBuffer() { }

	private override IReadOnlyNativeSparseDataSet<Vector3> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_PositionBuffer() { }

	private override IReadOnlyComponentBuffer<ResourceBuildingData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_ResourceBuildingBuffer() { }

	private override IReadOnlyNativeSparseDataSet<Quaternion> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_RotationBuffer() { }

	private override IReadOnlyComponentBuffer<SelfDestructAuthorizationData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_SelfDestructAuthorizationBuffer() { }

	private override IReadOnlyNativeSparseDataSet<Single> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_SetupElapsedTimeBuffer() { }

	private override IReadOnlyNativeSparseDataSet<CachedLabelSet`1<SimPresentationLabelType>> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_SimPresentationLabelsBuffer() { }

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_SpatialClustersBuffer() { }

	private override IReadOnlyNativeSparseDataSet<EntityState> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_StateBuffer() { }

	private override IReadOnlyComponentArrayBuffer<StatusEffectData> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_StatusEffectsBuffer() { }

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_TargetsBuffer() { }

	private override IReadOnlyComponentBuffer<TechInfo> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_TechInfoBuffer() { }

	private override IReadOnlyNativeSparseDataSet<UInt32> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_TypeBuffer() { }

	private override IReadOnlyNativeSparseDataSet<Vector3> Uncapped.Collections.ComponentBuffers.IReadOnlySimFrameComponentBuffers.get_VelocityBuffer() { }

	public void Update(bool isPerspectiveFlipped) { }

	private void UpdateAbilityChargesBuffer() { }

	private void UpdateActivationData() { }

	public void UpdateAimingRotationBuffer() { }

	public void UpdateArmyBuffer() { }

	private void UpdateArmyResourcesBuffer() { }

	private void UpdateAttackCycleInfoBuffer() { }

	private void UpdateBalanceOfPower() { }

	private void UpdateCommandsBuffer() { }

	private void UpdateGameState() { }

	private void UpdateHealthBuffers() { }

	private void UpdateHitByData() { }

	private void UpdateHQDataBuffer() { }

	private void UpdateInsufficienciesBuffer() { }

	private void UpdateLabelBuffer() { }

	private void UpdateLoadCapacityBuffer() { }

	private void UpdatePositionBuffer() { }

	private void UpdatePresentationLabelBuffer() { }

	private void UpdateResourceBuildingDataBuffer() { }

	public void UpdateRotationBuffer() { }

	private void UpdateSelfDestructAuthorizationBuffer() { }

	private void UpdateSetupBuffers() { }

	private void UpdateSimStatsBuffer() { }

	public void UpdateSpatialClustersBuffer() { }

	private void UpdateStateBuffer() { }

	private void UpdateStatusEffectsBuffer() { }

	private void UpdateTargetsBuffer() { }

	private void UpdateTechInfoBuffer() { }

	private void UpdateTypeBuffer() { }

	private void UpdateVelocityBuffer() { }

}

