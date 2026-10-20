namespace MagicaCloth2;

public class TeamManager : IManager, IDisposable, IValid
{
	[BurstCompile]
	private struct AlwaysTeamUpdateJob : IJob
	{
		public int teamCount; //Field offset: 0x0
		public float unityFrameDeltaTime; //Field offset: 0x4
		public float unityFrameFixedDeltaTime; //Field offset: 0x8
		public float unityFrameUnscaledDeltaTime; //Field offset: 0xC
		public float globalTimeScale; //Field offset: 0x10
		public float simulationDeltaTime; //Field offset: 0x14
		public float maxDeltaTime; //Field offset: 0x18
		public NativeReference<Int32> maxUpdateCount; //Field offset: 0x20
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x40

		public override void Execute() { }

	}

	[BurstCompile]
	private struct CalcCenterAndInertiaAndWindJob : IJobParallelFor
	{
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x10
		public NativeArray<TeamWindData> teamWindArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<quaternion> rotations; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<quaternion> vertexBindPoseRotations; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<UInt16> fixedArray; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<float3> transformPositionArray; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<quaternion> transformRotationArray; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<float3> transformScaleArray; //Field offset: 0xA0
		public int windZoneCount; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<WindData> windDataArray; //Field offset: 0xB8

		public override void Execute(int teamId) { }

		private void Wind(int teamId, in ClothParameters param, in float3 centerWorldPos) { }

	}

	internal struct MappingData : IValid
	{
		public int teamId; //Field offset: 0x0
		public int centerTransformIndex; //Field offset: 0x4
		public DataChunk mappingCommonChunk; //Field offset: 0x8
		public float4x4 toProxyMatrix; //Field offset: 0x10
		public quaternion toProxyRotation; //Field offset: 0x50
		public bool sameSpace; //Field offset: 0x60
		public float4x4 toMappingMatrix; //Field offset: 0x64
		public quaternion toMappingRotation; //Field offset: 0xA4
		public float scaleRatio; //Field offset: 0xB4

		public int VertexCount
		{
			 get { } //Length: 4
		}

		public int get_VertexCount() { }

		public override bool IsValid() { }

	}

	[BurstCompile]
	private struct PostTeamUpdateJob : IJobParallelFor
	{
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x0
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x10

		public override void Execute(int teamId) { }

	}

	[BurstCompile]
	private struct SimulationStepTeamUpdateJob : IJobParallelFor
	{
		public int updateIndex; //Field offset: 0x0
		public float simulationDeltaTime; //Field offset: 0x4
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x18
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x28
		public NativeArray<TeamWindData> teamWindArray; //Field offset: 0x38

		public override void Execute(int teamId) { }

		private void UpdateWind(int teamId, in TeamData tdata, in WindParams windParams, in CenterData cdata) { }

		private void UpdateWindTime(ref TeamWindInfo windInfo, float frequency, float simulationDeltaTime) { }

	}

	internal struct TeamData
	{
		public BitField32 flag; //Field offset: 0x0
		public ClothUpdateMode updateMode; //Field offset: 0x4
		public float frameDeltaTime; //Field offset: 0x8
		public float time; //Field offset: 0xC
		public float oldTime; //Field offset: 0x10
		public float nowUpdateTime; //Field offset: 0x14
		public float oldUpdateTime; //Field offset: 0x18
		public float frameUpdateTime; //Field offset: 0x1C
		public float frameOldTime; //Field offset: 0x20
		public float timeScale; //Field offset: 0x24
		public int updateCount; //Field offset: 0x28
		public float frameInterpolation; //Field offset: 0x2C
		public float gravityRatio; //Field offset: 0x30
		public float gravityDot; //Field offset: 0x34
		public int centerTransformIndex; //Field offset: 0x38
		public float3 centerWorldPosition; //Field offset: 0x3C
		public float3 initScale; //Field offset: 0x48
		public float scaleRatio; //Field offset: 0x54
		public int syncTeamId; //Field offset: 0x58
		public FixedList32Bytes<Int32> syncParentTeamId; //Field offset: 0x60
		public int syncCenterTransformIndex; //Field offset: 0x80
		public float animationPoseRatio; //Field offset: 0x84
		public float velocityWeight; //Field offset: 0x88
		public float blendWeight; //Field offset: 0x8C
		public ClothForceMode forceMode; //Field offset: 0x90
		public float3 impactForce; //Field offset: 0x94
		public MeshType proxyMeshType; //Field offset: 0xA0
		public DataChunk proxyTransformChunk; //Field offset: 0xA4
		public DataChunk proxyCommonChunk; //Field offset: 0xAC
		public DataChunk proxyVertexChildDataChunk; //Field offset: 0xB4
		public DataChunk proxyTriangleChunk; //Field offset: 0xBC
		public DataChunk proxyEdgeChunk; //Field offset: 0xC4
		public DataChunk proxyMeshChunk; //Field offset: 0xCC
		public DataChunk proxyBoneChunk; //Field offset: 0xD4
		public DataChunk proxySkinBoneChunk; //Field offset: 0xDC
		public DataChunk baseLineChunk; //Field offset: 0xE4
		public DataChunk baseLineDataChunk; //Field offset: 0xEC
		public DataChunk fixedDataChunk; //Field offset: 0xF4
		public FixedList32Bytes<Int16> mappingDataIndexSet; //Field offset: 0x100
		public DataChunk particleChunk; //Field offset: 0x120
		public DataChunk colliderChunk; //Field offset: 0x128
		public DataChunk colliderTransformChunk; //Field offset: 0x130
		public int colliderCount; //Field offset: 0x138
		public DataChunk distanceStartChunk; //Field offset: 0x13C
		public DataChunk distanceDataChunk; //Field offset: 0x144
		public DataChunk bendingPairChunk; //Field offset: 0x14C
		public DataChunk bendingWriteIndexChunk; //Field offset: 0x154
		public DataChunk bendingBufferChunk; //Field offset: 0x15C
		public DataChunk selfPointChunk; //Field offset: 0x164
		public DataChunk selfEdgeChunk; //Field offset: 0x16C
		public DataChunk selfTriangleChunk; //Field offset: 0x174

		public int BaseLineCount
		{
			 get { } //Length: 7
		}

		public int ColliderCount
		{
			 get { } //Length: 7
		}

		public int EdgeCount
		{
			 get { } //Length: 7
		}

		public float InitScale
		{
			 get { } //Length: 6
		}

		public bool IsCullingInvisible
		{
			 get { } //Length: 10
		}

		public bool IsCullingKeep
		{
			 get { } //Length: 10
		}

		public bool IsEnable
		{
			 get { } //Length: 7
		}

		public bool IsFixedUpdate
		{
			 get { } //Length: 8
		}

		public bool IsInertiaShift
		{
			 get { } //Length: 10
		}

		public bool IsKeepReset
		{
			 get { } //Length: 10
		}

		public bool IsProcess
		{
			 get { } //Length: 22
		}

		public bool IsReset
		{
			 get { } //Length: 7
		}

		public bool IsRunning
		{
			 get { } //Length: 7
		}

		public bool IsStepRunning
		{
			 get { } //Length: 10
		}

		public bool IsUnscaled
		{
			 get { } //Length: 8
		}

		public bool IsValid
		{
			 get { } //Length: 7
		}

		public int MappingCount
		{
			 get { } //Length: 80
		}

		public int ParticleCount
		{
			 get { } //Length: 7
		}

		public int TriangleCount
		{
			 get { } //Length: 7
		}

		public int get_BaseLineCount() { }

		public int get_ColliderCount() { }

		public int get_EdgeCount() { }

		public float get_InitScale() { }

		public bool get_IsCullingInvisible() { }

		public bool get_IsCullingKeep() { }

		public bool get_IsEnable() { }

		public bool get_IsFixedUpdate() { }

		public bool get_IsInertiaShift() { }

		public bool get_IsKeepReset() { }

		public bool get_IsProcess() { }

		public bool get_IsReset() { }

		public bool get_IsRunning() { }

		public bool get_IsStepRunning() { }

		public bool get_IsUnscaled() { }

		public bool get_IsValid() { }

		public int get_MappingCount() { }

		public int get_ParticleCount() { }

		public int get_TriangleCount() { }

	}

	public const int Flag_Valid = 0; //Field offset: 0x0
	public const int Flag_PSync_TriangleEdgeIntersect = 31; //Field offset: 0x0
	public const int Flag_Sync_TriangleEdgeIntersect = 30; //Field offset: 0x0
	public const int Flag_Self_TriangleEdgeIntersect = 29; //Field offset: 0x0
	public const int Flag_PSync_EdgeTriangleIntersect = 28; //Field offset: 0x0
	public const int Flag_Sync_EdgeTriangleIntersect = 27; //Field offset: 0x0
	public const int Flag_Self_EdgeTriangleIntersect = 26; //Field offset: 0x0
	public const int Flag_PSync_TrianglePoint = 25; //Field offset: 0x0
	public const int Flag_Sync_TrianglePoint = 24; //Field offset: 0x0
	public const int Flag_Self_TrianglePoint = 23; //Field offset: 0x0
	public const int Flag_PSync_PointTriangle = 22; //Field offset: 0x0
	public const int Flag_Self_PointTriangle = 20; //Field offset: 0x0
	public const int Flag_PSync_EdgeEdge = 19; //Field offset: 0x0
	public const int Flag_Sync_EdgeEdge = 18; //Field offset: 0x0
	public const int Flag_Self_EdgeEdge = 17; //Field offset: 0x0
	public const int Flag_Sync_PointTriangle = 21; //Field offset: 0x0
	public const int Flag_Self_EdgePrimitive = 15; //Field offset: 0x0
	public const int Flag_Enable = 1; //Field offset: 0x0
	public const int Flag_Reset = 2; //Field offset: 0x0
	public const int Flag_Self_TrianglePrimitive = 16; //Field offset: 0x0
	public const int Flag_Suspend = 4; //Field offset: 0x0
	public const int Flag_Running = 5; //Field offset: 0x0
	public const int Flag_Synchronization = 6; //Field offset: 0x0
	public const int Flag_StepRunning = 7; //Field offset: 0x0
	public const int Flag_TimeReset = 3; //Field offset: 0x0
	public const int Flag_KeepTeleport = 9; //Field offset: 0x0
	public const int Flag_Exit = 8; //Field offset: 0x0
	public const int Flag_Self_PointPrimitive = 14; //Field offset: 0x0
	public const int Flag_CullingKeep = 12; //Field offset: 0x0
	private static readonly ProfilerMarker teamUpdateCullingProfiler; //Field offset: 0x0
	public const int Flag_InertiaShift = 10; //Field offset: 0x0
	public const int Flag_CullingInvisible = 11; //Field offset: 0x0
	public ExNativeArray<TeamData> teamDataArray; //Field offset: 0x10
	public ExNativeArray<TeamWindData> teamWindArray; //Field offset: 0x18
	public ExNativeArray<MappingData> mappingDataArray; //Field offset: 0x20
	public NativeReference<Int32> maxUpdateCount; //Field offset: 0x28
	public ExNativeArray<ClothParameters> parameterArray; //Field offset: 0x38
	public ExNativeArray<CenterData> centerDataArray; //Field offset: 0x40
	private HashSet<Int32> enableTeamSet; //Field offset: 0x48
	private Dictionary<Int32, ClothProcess> clothProcessDict; //Field offset: 0x50
	private bool isValid; //Field offset: 0x58
	internal int edgeColliderCollisionCount; //Field offset: 0x5C

	public int ActiveTeamCount
	{
		 get { } //Length: 65
	}

	public int MappingCount
	{
		 get { } //Length: 66
	}

	public int TeamCount
	{
		 get { } //Length: 66
	}

	public int TrueTeamCount
	{
		 get { } //Length: 68
	}

	private static TeamManager() { }

	public TeamManager() { }

	private bool AddSyncParent(ref TeamData tdata, int parentTeamId) { }

	internal int AddTeam(ClothProcess cprocess, ClothParameters clothParams) { }

	internal void AlwaysTeamUpdate() { }

	internal JobHandle CalcCenterAndInertiaAndWind(JobHandle jobHandle) { }

	public bool ContainsTeamData(int teamId) { }

	public override void Dispose() { }

	public override void EnterdEditMode() { }

	public int get_ActiveTeamCount() { }

	public int get_MappingCount() { }

	public int get_TeamCount() { }

	public int get_TrueTeamCount() { }

	internal CenterData GetCenterDataRef(int teamId) { }

	public ClothProcess GetClothProcess(int teamId) { }

	public ClothParameters GetParametersRef(int teamId) { }

	public TeamData GetTeamDataRef(int teamId) { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public bool IsEnable(int teamId) { }

	public override bool IsValid() { }

	internal JobHandle PostTeamUpdate(JobHandle jobHandle) { }

	private void RemoveSyncParent(ref TeamData tdata, int parentTeamId) { }

	internal void RemoveTeam(int teamId) { }

	public void SetEnable(int teamId, bool sw) { }

	internal JobHandle SimulationStepTeamUpdate(int updateIndex, JobHandle jobHandle) { }

	internal void TeamCullingUpdate() { }

}

