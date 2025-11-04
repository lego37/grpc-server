namespace MagicaCloth2;

public class DistanceConstraint : IDisposable
{
	public class ConstraintData : IValid
	{
		internal ResultCode result; //Field offset: 0x10
		public UInt32[] indexArray; //Field offset: 0x18
		public UInt16[] dataArray; //Field offset: 0x20
		public Single[] distanceArray; //Field offset: 0x28

		public ConstraintData() { }

		public override bool IsValid() { }

	}

	[BurstCompile]
	private struct DistanceConstraintJob : IJobParallelForDefer
	{
		public float4 simulationPower; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> stepParticleIndexArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Single> depthArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<float3> basePosArray; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<UInt32> indexArray; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<UInt16> dataArray; //Field offset: 0xC0
		[ReadOnly]
		public NativeArray<Single> distanceArray; //Field offset: 0xD0

		public override void Execute(int index) { }

	}

	internal struct DistanceConstraintParams
	{
		public float4x4 restorationStiffness; //Field offset: 0x0
		public float velocityAttenuation; //Field offset: 0x40

		public void Convert(SerializeData sdata) { }

	}

	internal class SerializeData : IDataValidate
	{
		public CurveSerializeData stiffness; //Field offset: 0x10

		public SerializeData() { }

		public SerializeData Clone() { }

		public override void DataValidate() { }

	}

	public const int TypeCount = 2; //Field offset: 0x0
	public ExNativeArray<UInt32> indexArray; //Field offset: 0x10
	public ExNativeArray<UInt16> dataArray; //Field offset: 0x18
	public ExNativeArray<Single> distanceArray; //Field offset: 0x20

	public int DataCount
	{
		 get { } //Length: 66
	}

	public DistanceConstraint() { }

	internal static ConstraintData CreateData(VirtualMesh proxyMesh, in ClothParameters parameters) { }

	public override void Dispose() { }

	internal void Exit(ClothProcess cprocess) { }

	public int get_DataCount() { }

	internal void Register(ClothProcess cprocess) { }

	internal JobHandle SolverConstraint(JobHandle jobHandle) { }

	public virtual string ToString() { }

}

