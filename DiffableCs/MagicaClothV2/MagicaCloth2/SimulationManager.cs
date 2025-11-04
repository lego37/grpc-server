namespace MagicaCloth2;

public class SimulationManager : IManager, IDisposable, IValid
{
	[BurstCompile]
	private struct CalcDisplayPositionJob : IJobParallelFor
	{
		public float simulationDeltaTime; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<float3> oldPosArray; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> realVelocityArray; //Field offset: 0x38
		[WriteOnly]
		public NativeArray<float3> oldPositionArray; //Field offset: 0x48
		[WriteOnly]
		public NativeArray<quaternion> oldRotationArray; //Field offset: 0x58
		public NativeArray<float3> dispPosArray; //Field offset: 0x68
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x78
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> positions; //Field offset: 0x88
		[ReadOnly]
		public NativeArray<quaternion> rotations; //Field offset: 0x98

		public override void Execute(int pindex) { }

	}

	[BurstCompile]
	private struct ClearStepCounter : IJob
	{
		[WriteOnly]
		public NativeReference<Int32> processingStepParticle; //Field offset: 0x0
		[WriteOnly]
		public NativeReference<Int32> processingStepTriangleBending; //Field offset: 0x10
		[WriteOnly]
		public NativeReference<Int32> processingStepEdgeCollision; //Field offset: 0x20
		[WriteOnly]
		public NativeReference<Int32> processingStepCollider; //Field offset: 0x30
		[WriteOnly]
		public NativeReference<Int32> processingStepBaseLine; //Field offset: 0x40
		[WriteOnly]
		public NativeReference<Int32> processingStepMotionParticle; //Field offset: 0x50
		[WriteOnly]
		public NativeReference<Int32> processingSelfParticle; //Field offset: 0x60
		[WriteOnly]
		public NativeReference<Int32> processingSelfPointTriangle; //Field offset: 0x70
		[WriteOnly]
		public NativeReference<Int32> processingSelfEdgeEdge; //Field offset: 0x80
		[WriteOnly]
		public NativeReference<Int32> processingSelfTrianglePoint; //Field offset: 0x90

		public override void Execute() { }

	}

	[BurstCompile]
	private struct CreateUpdateParticleList : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> stepParticleIndexCounter; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> stepParticleIndexArray; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> stepBaseLineIndexCounter; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> stepBaseLineIndexArray; //Field offset: 0x50
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> stepTriangleBendIndexCounter; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> stepTriangleBendIndexArray; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> stepEdgeCollisionIndexCounter; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> stepEdgeCollisionIndexArray; //Field offset: 0x90
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> motionParticleIndexCounter; //Field offset: 0xA0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> motionParticleIndexArray; //Field offset: 0xB0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> selfParticleCounter; //Field offset: 0xC0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> selfParticleIndexArray; //Field offset: 0xD0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> selfPointTriangleCounter; //Field offset: 0xE0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<UInt32> selfPointTriangleIndexArray; //Field offset: 0xF0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> selfEdgeEdgeCounter; //Field offset: 0x100
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<UInt32> selfEdgeEdgeIndexArray; //Field offset: 0x110
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeReference<Int32> selfTrianglePointCounter; //Field offset: 0x120
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<UInt32> selfTrianglePointIndexArray; //Field offset: 0x130

		public override void Execute(int teamId) { }

	}

	[BurstCompile]
	private struct EndSimulationStepJob : IJobParallelForDefer
	{
		public float simulationDeltaTime; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> stepParticleIndexArray; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<Single> vertexDepths; //Field offset: 0x58
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x68
		[ReadOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x78
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> oldPosArray; //Field offset: 0x88
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> velocityArray; //Field offset: 0x98
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> realVelocityArray; //Field offset: 0xA8
		[ReadOnly]
		public NativeArray<float3> velocityPosArray; //Field offset: 0xB8
		[NativeDisableParallelForRestriction]
		public NativeArray<Single> frictionArray; //Field offset: 0xC8
		[NativeDisableParallelForRestriction]
		public NativeArray<Single> staticFrictionArray; //Field offset: 0xD8
		[ReadOnly]
		public NativeArray<float3> collisionNormalArray; //Field offset: 0xE8

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct FeedbackTempPosJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeList<Int32> jobParticleIndexList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> tempFloat3Buffer; //Field offset: 0x8
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x18

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct FeedbackTempPosJob2 : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> particleIndexArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> tempFloat3Buffer; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x20

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct PreSimulationUpdateJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<quaternion> rotations; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Single> vertexDepths; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x60
		[WriteOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x70
		public NativeArray<float3> oldPosArray; //Field offset: 0x80
		public NativeArray<quaternion> oldRotArray; //Field offset: 0x90
		[WriteOnly]
		public NativeArray<float3> basePosArray; //Field offset: 0xA0
		[WriteOnly]
		public NativeArray<quaternion> baseRotArray; //Field offset: 0xB0
		public NativeArray<float3> oldPositionArray; //Field offset: 0xC0
		public NativeArray<quaternion> oldRotationArray; //Field offset: 0xD0
		[WriteOnly]
		public NativeArray<float3> velocityPosArray; //Field offset: 0xE0
		public NativeArray<float3> dispPosArray; //Field offset: 0xF0
		[WriteOnly]
		public NativeArray<float3> velocityArray; //Field offset: 0x100
		public NativeArray<float3> realVelocityArray; //Field offset: 0x110
		[WriteOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0x120
		[WriteOnly]
		public NativeArray<Single> staticFrictionArray; //Field offset: 0x130
		[WriteOnly]
		public NativeArray<float3> collisionNormalArray; //Field offset: 0x140

		public override void Execute(int pindex) { }

	}

	[BurstCompile]
	private struct StartSimulationStepJob : IJobParallelForDefer
	{
		public float4 simulationPower; //Field offset: 0x0
		public float simulationDeltaTime; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<Int32> stepParticleIndexArray; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<Single> depthArray; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x48
		[ReadOnly]
		public NativeArray<quaternion> rotations; //Field offset: 0x58
		[ReadOnly]
		public NativeArray<Int32> vertexRootIndices; //Field offset: 0x68
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x78
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x88
		[ReadOnly]
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x98
		[ReadOnly]
		public NativeArray<TeamWindData> teamWindArray; //Field offset: 0xA8
		[ReadOnly]
		public NativeArray<WindData> windDataArray; //Field offset: 0xB8
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0xC8
		[ReadOnly]
		public NativeArray<float3> oldPosArray; //Field offset: 0xD8
		[ReadOnly]
		public NativeArray<float3> velocityArray; //Field offset: 0xE8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0xF8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> basePosArray; //Field offset: 0x108
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> baseRotArray; //Field offset: 0x118
		[ReadOnly]
		public NativeArray<float3> oldPositionArray; //Field offset: 0x128
		[ReadOnly]
		public NativeArray<quaternion> oldRotationArray; //Field offset: 0x138
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x148
		[ReadOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0x158
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<float3> stepBasicPositionArray; //Field offset: 0x168
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<quaternion> stepBasicRotationArray; //Field offset: 0x178

		public override void Execute(int index) { }

		private float3 Wind(int teamId, in TeamData tdata, in WindParams windParams, in CenterData cdata, int vindex, int pindex, float depth) { }

		private float3 WindForceBlend(in TeamWindInfo windInfo, in WindParams windParams, in float3 windPos, float windTurbulence) { }

	}

	[BurstCompile]
	private struct UpdateStepBasicPotureJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> stepBaseLineIndexArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<Int32> vertexParentIndices; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> vertexLocalPositions; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<quaternion> vertexLocalRotations; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<UInt16> baseLineStartDataIndices; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<UInt16> baseLineDataCounts; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<UInt16> baseLineData; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<float3> basePosArray; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<quaternion> baseRotArray; //Field offset: 0xA0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> stepBasicPositionArray; //Field offset: 0xB0
		[NativeDisableParallelForRestriction]
		public NativeArray<quaternion> stepBasicRotationArray; //Field offset: 0xC0

		public override void Execute(int index) { }

	}

	public ExNativeArray<Int16> teamIdArray; //Field offset: 0x10
	public ExNativeArray<float3> nextPosArray; //Field offset: 0x18
	public ExNativeArray<float3> oldPosArray; //Field offset: 0x20
	public ExNativeArray<quaternion> oldRotArray; //Field offset: 0x28
	public ExNativeArray<float3> basePosArray; //Field offset: 0x30
	public ExNativeArray<quaternion> baseRotArray; //Field offset: 0x38
	public ExNativeArray<float3> oldPositionArray; //Field offset: 0x40
	public ExNativeArray<quaternion> oldRotationArray; //Field offset: 0x48
	public ExNativeArray<float3> velocityPosArray; //Field offset: 0x50
	public ExNativeArray<float3> dispPosArray; //Field offset: 0x58
	public ExNativeArray<float3> velocityArray; //Field offset: 0x60
	public ExNativeArray<float3> realVelocityArray; //Field offset: 0x68
	public ExNativeArray<Single> frictionArray; //Field offset: 0x70
	public ExNativeArray<Single> staticFrictionArray; //Field offset: 0x78
	public ExNativeArray<float3> collisionNormalArray; //Field offset: 0x80
	public DistanceConstraint distanceConstraint; //Field offset: 0x88
	public TriangleBendingConstraint bendingConstraint; //Field offset: 0x90
	public TetherConstraint tetherConstraint; //Field offset: 0x98
	public AngleConstraint angleConstraint; //Field offset: 0xA0
	public InertiaConstraint inertiaConstraint; //Field offset: 0xA8
	public ColliderCollisionConstraint colliderCollisionConstraint; //Field offset: 0xB0
	public MotionConstraint motionConstraint; //Field offset: 0xB8
	public SelfCollisionConstraint selfCollisionConstraint; //Field offset: 0xC0
	internal ExProcessingList<Int32> processingStepParticle; //Field offset: 0xC8
	internal ExProcessingList<Int32> processingStepTriangleBending; //Field offset: 0xD0
	internal ExProcessingList<Int32> processingStepEdgeCollision; //Field offset: 0xD8
	internal ExProcessingList<Int32> processingStepCollider; //Field offset: 0xE0
	internal ExProcessingList<Int32> processingStepBaseLine; //Field offset: 0xE8
	internal ExProcessingList<Int32> processingStepMotionParticle; //Field offset: 0xF0
	internal ExProcessingList<Int32> processingSelfParticle; //Field offset: 0xF8
	internal ExProcessingList<UInt32> processingSelfPointTriangle; //Field offset: 0x100
	internal ExProcessingList<UInt32> processingSelfEdgeEdge; //Field offset: 0x108
	internal ExProcessingList<UInt32> processingSelfTrianglePoint; //Field offset: 0x110
	internal NativeArray<float3> tempFloat3Buffer; //Field offset: 0x118
	internal NativeArray<Int32> countArray; //Field offset: 0x128
	internal NativeArray<Int32> sumArray; //Field offset: 0x138
	public NativeArray<float3> stepBasicPositionBuffer; //Field offset: 0x148
	public NativeArray<quaternion> stepBasicRotationBuffer; //Field offset: 0x158
	[CompilerGenerated]
	private int <SimulationStepCount>k__BackingField; //Field offset: 0x168
	private bool isValid; //Field offset: 0x16C

	public int ParticleCount
	{
		 get { } //Length: 66
	}

	internal int SimulationStepCount
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal int WorkerCount
	{
		internal get { } //Length: 69
	}

	public SimulationManager() { }

	internal JobHandle CalcDisplayPosition(JobHandle jobHandle) { }

	public override void Dispose() { }

	public override void EnterdEditMode() { }

	internal void ExitProxyMesh(ClothProcess cprocess) { }

	internal JobHandle FeedbackTempFloat3Buffer(in NativeArray<Int32>& particleArray, in NativeReference<Int32>& counter, JobHandle jobHandle) { }

	internal JobHandle FeedbackTempFloat3Buffer(in ExProcessingList<Int32>& processingList, JobHandle jobHandle) { }

	internal JobHandle FeedbackTempFloat3Buffer(in NativeList<Int32>& particleList, JobHandle jobHandle) { }

	public int get_ParticleCount() { }

	[CompilerGenerated]
	internal int get_SimulationStepCount() { }

	internal int get_WorkerCount() { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	internal JobHandle PreSimulationUpdate(JobHandle jobHandle) { }

	internal void RegisterConstraint(ClothProcess cprocess) { }

	internal void RegisterProxyMesh(ClothProcess cprocess) { }

	[CompilerGenerated]
	private void set_SimulationStepCount(int value) { }

	internal JobHandle SimulationStepUpdate(int updateCount, int updateIndex, JobHandle jobHandle) { }

	internal void WorkBufferUpdate() { }

}

