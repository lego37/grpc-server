namespace MagicaCloth2;

public class TriangleBendingConstraint : IDisposable
{
	public class ConstraintData : IValid
	{
		public ResultCode result; //Field offset: 0x10
		public UInt64[] trianglePairArray; //Field offset: 0x18
		public Single[] restAngleOrVolumeArray; //Field offset: 0x20
		public SByte[] signOrVolumeArray; //Field offset: 0x28
		public int writeBufferCount; //Field offset: 0x30
		public UInt32[] writeDataArray; //Field offset: 0x38
		public UInt32[] writeIndexArray; //Field offset: 0x40

		public ConstraintData() { }

		public override bool IsValid() { }

	}

	internal enum Method
	{
		None = 0,
		DihedralAngle = 1,
		DirectionDihedralAngle = 2,
	}

	internal class SerializeData : IDataValidate
	{
		[Range(0, 1)]
		public float stiffness; //Field offset: 0x10

		public SerializeData() { }

		public SerializeData Clone() { }

		public override void DataValidate() { }

	}

	[BurstCompile]
	private struct SolveAggregateBufferJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> stepParticleIndexArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<UInt32> writeIndexArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> writeBuffer; //Field offset: 0x60

		public override void Execute(int index) { }

	}

	internal struct TriangleBendingConstraintParams
	{
		public Method method; //Field offset: 0x0
		public float stiffness; //Field offset: 0x4

		public void Convert(SerializeData sdata) { }

	}

	[BurstCompile]
	private struct TriangleBendingJob : IJobParallelForDefer
	{
		public float4 simulationPower; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> stepTriangleBendIndexArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Single> depthArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> nextPosArray; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<UInt64> trianglePairArray; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<Single> restAngleOrVolumeArray; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<SByte> signOrVolumeArray; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<UInt32> writeDataArray; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<UInt32> writeIndexArray; //Field offset: 0xC0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> writeBuffer; //Field offset: 0xD0

		private bool DihedralAngle(float sign, in float3x4 nextPosBuffer, in float4 invMassBuffer, float restAngle, float stiffness, ref float3x4 addPosBuffer) { }

		public override void Execute(int index) { }

		private bool Volume(in float3x4 nextPosBuffer, in float4 invMassBuffer, float volumeRest, float stiffness, ref float3x4 addPosBuffer) { }

	}

	public ExNativeArray<UInt64> trianglePairArray; //Field offset: 0x10
	public ExNativeArray<Single> restAngleOrVolumeArray; //Field offset: 0x18
	public ExNativeArray<SByte> signOrVolumeArray; //Field offset: 0x20
	public ExNativeArray<UInt32> writeDataArray; //Field offset: 0x28
	public ExNativeArray<UInt32> writeIndexArray; //Field offset: 0x30
	public ExNativeArray<float3> writeBuffer; //Field offset: 0x38

	public int DataCount
	{
		 get { } //Length: 66
	}

	public TriangleBendingConstraint() { }

	internal static ConstraintData CreateData(VirtualMesh proxyMesh, in ClothParameters parameters) { }

	public override void Dispose() { }

	internal void Exit(ClothProcess cprocess) { }

	public int get_DataCount() { }

	private static void InitDihedralAngle(VirtualMesh proxyMesh, int v0, int v1, int v2, int v3, out float restAngle, out sbyte signFlag) { }

	private static void InitVolume(VirtualMesh proxyMesh, int v0, int v1, int v2, int v3, out float volumeRest, out sbyte signFlag) { }

	internal void Register(ClothProcess cprocess) { }

	internal JobHandle SolverConstraint(JobHandle jobHandle) { }

	public virtual string ToString() { }

}

