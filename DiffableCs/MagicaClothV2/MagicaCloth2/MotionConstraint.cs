namespace MagicaCloth2;

public class MotionConstraint : IDisposable
{
	[BurstCompile]
	private struct MotionConstraintJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> stepParticleIndexArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<Single> vertexDepths; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<float3> basePosArray; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<quaternion> baseRotArray; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x90
		[NativeDisableParallelForRestriction]
		public NativeArray<Single> frictionArray; //Field offset: 0xA0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> collisionNormalArray; //Field offset: 0xB0

		public override void Execute(int index) { }

	}

	internal struct MotionConstraintParams
	{
		public bool useMaxDistance; //Field offset: 0x0
		public float4x4 maxDistanceCurveData; //Field offset: 0x4
		public bool useBackstop; //Field offset: 0x44
		public float backstopRadius; //Field offset: 0x48
		public float4x4 backstopDistanceCurveData; //Field offset: 0x4C
		public float stiffness; //Field offset: 0x8C

		public void Convert(SerializeData sdata) { }

	}

	internal class SerializeData : IDataValidate
	{
		public bool useMaxDistance; //Field offset: 0x10
		public CurveSerializeData maxDistance; //Field offset: 0x18
		public bool useBackstop; //Field offset: 0x20
		[Range(0.1, 10)]
		public float backstopRadius; //Field offset: 0x24
		public CurveSerializeData backstopDistance; //Field offset: 0x28
		[Range(0, 1)]
		public float stiffness; //Field offset: 0x30

		public SerializeData() { }

		public SerializeData Clone() { }

		public override void DataValidate() { }

	}


	public MotionConstraint() { }

	public override void Dispose() { }

	internal JobHandle SolverConstraint(JobHandle jobHandle) { }

}

