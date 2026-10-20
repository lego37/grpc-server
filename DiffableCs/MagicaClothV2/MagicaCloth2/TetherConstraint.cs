namespace MagicaCloth2;

public class TetherConstraint : IDisposable
{
	internal class SerializeData : IDataValidate
	{
		[Range(0, 1)]
		public float distanceCompression; //Field offset: 0x10

		public SerializeData() { }

		public SerializeData Clone() { }

		public override void DataValidate() { }

	}

	internal struct TetherConstraintParams
	{
		public float compressionLimit; //Field offset: 0x0
		public float stretchLimit; //Field offset: 0x4

		public void Convert(SerializeData sdata) { }

	}

	[BurstCompile]
	private struct TethreConstraintJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> stepParticleIndexArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<CenterData> centerDataArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Single> vertexDepths; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<Int32> vertexRootIndices; //Field offset: 0x60
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<Single> frictionArray; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<float3> stepBasicPositionBuffer; //Field offset: 0xB0

		public override void Execute(int index) { }

	}


	public TetherConstraint() { }

	public override void Dispose() { }

	internal JobHandle SolverConstraint(JobHandle jobHandle) { }

}

