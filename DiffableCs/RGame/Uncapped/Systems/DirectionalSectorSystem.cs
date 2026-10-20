namespace Uncapped.Systems;

public class DirectionalSectorSystem : IGameplaySystem, IDirectionalSectorQuery, IJobUpdate, ILateUpdateGameSystem
{
	[BurstCompile]
	private struct AssignSectorIDJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float2> Centers; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<SectorMember> Members; //Field offset: 0x10
		public ParallelWriter<Int32, SectorMember> OutputGroupBySectorID; //Field offset: 0x20

		private override void Unity.Jobs.IJobParallelFor.Execute(int index) { }

	}

	[BurstCompile]
	private struct CalculateSituationSumJob : IJob
	{
		[ReadOnly]
		public NativeKeyValueArrays<Int32, SectorMember> KeyValueMember; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<UInt32> EntityIds; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<UInt32> SituationHashes; //Field offset: 0x30
		public NativeHashMap<UInt32, Int32> SituationPerSectorCount; //Field offset: 0x40
		public NativeHashMap<UInt32, float2> WeightedAvgPosition; //Field offset: 0x48

		private override void Unity.Jobs.IJob.Execute() { }

	}

	[BurstCompile]
	internal struct DebugDrawingClusterMemberJob : IJob
	{
		public int Count; //Field offset: 0x0
		public float DebugFontSize; //Field offset: 0x4
		public float InnerRadius; //Field offset: 0x8
		public float OutterRadius; //Field offset: 0xC
		public CommandBuilder Builder; //Field offset: 0x10
		[NativeDisableContainerSafetyRestriction]
		public NativeArray<SectorMember> Member; //Field offset: 0x28
		public NativeArray<FixedString32Bytes> Text; //Field offset: 0x38
		public NativeArray<Int32> ClusterId; //Field offset: 0x48
		public NativeArray<Vector2> Centers; //Field offset: 0x58

		public override void Execute() { }

	}

	internal struct SectorMember
	{
		public float2 Position; //Field offset: 0x0
		public int Index; //Field offset: 0x8

	}

	private static float2[] Directions; //Field offset: 0x0
	private static float ProxyWeightPerCount; //Field offset: 0x8
	private IPresentationTime _presentationTime; //Field offset: 0x10
	private UnitManager _unitManager; //Field offset: 0x18
	private Simulation _simulation; //Field offset: 0x20
	private PresentationComponentBuffers _presentationBuffers; //Field offset: 0x28
	private ClientGlobalConfigDefinition _clientGlobalConfig; //Field offset: 0x30
	private Camera _camera; //Field offset: 0x38
	private RaycastHit[] _rayHitCache; //Field offset: 0x40
	private float _lastGroundDistance; //Field offset: 0x48
	private float2 _lookAtPos; //Field offset: 0x4C
	private NativeParallelMultiHashMap<Int32, SectorMember> _memberClusterIdMap; //Field offset: 0x58
	private NativeArray<SectorMember> _sectorMemeberToBeSplitUp; //Field offset: 0x68
	private NativeParallelMultiHashMap<UInt32, Rep> _electedRepresentativePerSector; //Field offset: 0x78
	private ComponentBuffer<UInt32> _electedRepresentativeAddedSituation; //Field offset: 0x88
	private NativeHashMap<UInt32, Int32> _situationPerSectorCount; //Field offset: 0x90
	private NativeHashMap<UInt32, float2> _goalWeightedAvgPosition; //Field offset: 0x98
	private DirectionalSectorSystemSettings _settings; //Field offset: 0xA0
	private List<IDirectionalSectorRequirement> _groupingRequirement; //Field offset: 0xA8
	private JobHandle _assignSectorIdJobHandle; //Field offset: 0xB0
	private NativeArray<float2> _centersTempJob; //Field offset: 0xC0
	private JobHandle _situationCalcJobHandle; //Field offset: 0xD0
	private NativeKeyValueArrays<Int32, SectorMember> _situationKeyValueMemberTempJob; //Field offset: 0xE0
	private NativeArray<UInt32> _situationEntityIdsTempJob; //Field offset: 0x100
	private NativeArray<UInt32> _situationHashesTempJob; //Field offset: 0x110
	private int _lastProcessedSimFrame; //Field offset: 0x120

	private override float2 Uncapped.Systems.IDirectionalSectorQuery.GetSectorCenter
	{
		private get { } //Length: 19
	}

	private override float2[] Uncapped.Systems.IDirectionalSectorQuery.GetSectorDirections
	{
		private get { } //Length: 83
	}

	private override int Uncapped.Systems.IJobUpdate.MaxSteps
	{
		private get { } //Length: 6
	}

	private static DirectionalSectorSystem() { }

	public DirectionalSectorSystem(IGameDependenciesProvider deps) { }

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private void DebugDrawUpdateByClusterMemeber() { }

	public void Dispose() { }

	public override void GetReps(uint unitType, ComponentBuffer<Rep> repEntities, IntKey<Ability>[] requiredAbilities) { }

	private uint GetRepSituationHash(uint unitType, uint ability, bool hasMovement) { }

	public override uint GetRepSituationHash(uint entityId, IReadOnlySimFrameComponentBuffers frame) { }

	public override uint GetSectorFilterHash(uint entityId) { }

	private void InitNativeMemory() { }

	private void JobStep1_AssignEntityToSector() { }

	private void JobStep2_CalculateSizeOfSituationGroup() { }

	private void JobStep3_CalculateAvgPositionOfEachSituationGroup() { }

	private void RemoveRepresentative(uint entityId) { }

	private void Simulation_FrameUpdatedEvent(object sender, FrameUpdatedEventArgs e) { }

	private bool Step1_CompleteAndCleanUp() { }

	private bool Step2_CompleteAndCleanup() { }

	private override void Uncapped.Systems.IDirectionalSectorQuery.AddGroupingFilter(IDirectionalSectorRequirement filter) { }

	private override float2 Uncapped.Systems.IDirectionalSectorQuery.get_GetSectorCenter() { }

	private override float2[] Uncapped.Systems.IDirectionalSectorQuery.get_GetSectorDirections() { }

	private override int Uncapped.Systems.IDirectionalSectorQuery.GetSectorInfoStateCount(IDirectionalSectorRequirement sectorReq, int sector, out float2 avgPosition) { }

	private override void Uncapped.Systems.IGameplaySystem.Reset(ResetMode resetMode) { }

	private override int Uncapped.Systems.IJobUpdate.get_MaxSteps() { }

	private override void Uncapped.Systems.IJobUpdate.UpdateSteps(int step, int lastStep) { }

	private override void Uncapped.Systems.ILateUpdateGameSystem.LateUpdate() { }

	private void UpdateDirection() { }

}

