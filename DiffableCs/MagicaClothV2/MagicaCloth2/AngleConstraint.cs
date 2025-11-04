namespace MagicaCloth2;

public class AngleConstraint : IDisposable
{
	[BurstCompile]
	private struct AngleConstraintJob : IJobParallelForDefer
	{
		public float4 simulationPower; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<Int32> stepBaseLineIndexArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Single> vertexDepths; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<Int32> vertexParentIndices; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<UInt16> baseLineStartDataIndices; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<UInt16> baseLineDataCounts; //Field offset: 0x80
		[ReadOnly]
		public NativeArray<UInt16> baseLineData; //Field offset: 0x90
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0xA0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0xC0
		[ReadOnly]
		public NativeArray<float3> stepBasicPositionBuffer; //Field offset: 0xD0
		[ReadOnly]
		public NativeArray<quaternion> stepBasicRotationBuffer; //Field offset: 0xE0
		[NativeDisableParallelForRestriction]
		public NativeArray<Single> lengthBufferArray; //Field offset: 0xF0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> localPosBufferArray; //Field offset: 0x100
		[NativeDisableParallelForRestriction]
		public NativeArray<quaternion> localRotBufferArray; //Field offset: 0x110
		[NativeDisableParallelForRestriction]
		public NativeArray<quaternion> rotationBufferArray; //Field offset: 0x120
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> restorationVectorBufferArray; //Field offset: 0x130

		public override void Execute(int index) { }

	}

	internal struct AngleConstraintParams
	{
		public bool useAngleRestoration; //Field offset: 0x0
		public float4x4 restorationStiffness; //Field offset: 0x4
		public float restorationVelocityAttenuation; //Field offset: 0x44
		public float restorationGravityFalloff; //Field offset: 0x48
		public bool useAngleLimit; //Field offset: 0x4C
		public float4x4 limitCurveData; //Field offset: 0x50
		public float limitstiffness; //Field offset: 0x90

		public void Convert(RestorationSerializeData restorationData, LimitSerializeData limitData) { }

	}

	internal class LimitSerializeData : IDataValidate
	{
		public bool useAngleLimit; //Field offset: 0x10
		public CurveSerializeData limitAngle; //Field offset: 0x18
		[Range(0, 1)]
		public float stiffness; //Field offset: 0x20

		public LimitSerializeData() { }

		public LimitSerializeData Clone() { }

		public override void DataValidate() { }

	}

	internal class RestorationSerializeData : IDataValidate
	{
		public bool useAngleRestoration; //Field offset: 0x10
		public CurveSerializeData stiffness; //Field offset: 0x18
		[Range(0, 1)]
		public float velocityAttenuation; //Field offset: 0x20
		[Range(0, 1)]
		public float gravityFalloff; //Field offset: 0x24

		public RestorationSerializeData() { }

		public RestorationSerializeData Clone() { }

		public override void DataValidate() { }

	}

	private NativeArray<Single> lengthBuffer; //Field offset: 0x10
	private NativeArray<float3> localPosBuffer; //Field offset: 0x20
	private NativeArray<quaternion> localRotBuffer; //Field offset: 0x30
	private NativeArray<quaternion> rotationBuffer; //Field offset: 0x40
	private NativeArray<float3> restorationVectorBuffer; //Field offset: 0x50

	public AngleConstraint() { }

	public override void Dispose() { }

	internal JobHandle SolverConstraint(JobHandle jobHandle) { }

	public virtual string ToString() { }

	internal void WorkBufferUpdate() { }

}

