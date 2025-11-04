namespace MagicaCloth2;

public class ColliderCollisionConstraint : IDisposable
{
	internal struct ColliderCollisionConstraintParams
	{
		public Mode mode; //Field offset: 0x0
		public float dynamicFriction; //Field offset: 0x4
		public float staticFriction; //Field offset: 0x8

		public void Convert(SerializeData sdata) { }

	}

	[BurstCompile]
	private struct EdgeColliderCollisionConstraintJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> stepEdgeCollisionIndexArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<ClothParameters> parameterArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<VertexAttribute> attributes; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<Single> vertexDepths; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Int16> edgeTeamIdArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<int2> edges; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		public NativeArray<Single> frictionArray; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> collisionNormalArray; //Field offset: 0x90
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<ExBitFlag8> colliderFlagArray; //Field offset: 0xB0
		[ReadOnly]
		public NativeArray<WorkData> colliderWorkDataArray; //Field offset: 0xC0
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0xD0
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0xE0
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> tempFrictionArray; //Field offset: 0xF0
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> tempNormalArray; //Field offset: 0x100

		private float EdgeCapsuleColliderDetection(ref float3x2 nextPosE, in float2 radiusE, in AABB aabbE, float cfr, in WorkData cwork, out float3 normal) { }

		private float EdgePlaneColliderDetection(ref float3x2 nextPosE, in float2 radiusE, in WorkData cwork, out float3 normal) { }

		private float EdgeSphereColliderDetection(ref float3x2 nextPosE, in float2 radiusE, in AABB aabbE, float cfr, in WorkData cwork, out float3 normal) { }

		public override void Execute(int index) { }

	}

	internal enum Mode
	{
		None = 0,
		Point = 1,
		Edge = 2,
	}

	[BurstCompile]
	private struct PointColliderCollisionConstraintJob : IJobParallelForDefer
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
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		public NativeArray<Single> frictionArray; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> collisionNormalArray; //Field offset: 0x80
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x90
		[ReadOnly]
		public NativeArray<ExBitFlag8> colliderFlagArray; //Field offset: 0xA0
		[ReadOnly]
		public NativeArray<WorkData> colliderWorkDataArray; //Field offset: 0xB0

		public override void Execute(int index) { }

		private float PointCapsuleColliderDetection(ref float3 nextpos, float radius, in AABB aabb, in WorkData cwork, out float3 normal) { }

		private float PointPlaneColliderDetction(ref float3 nextpos, float radius, in WorkData cwork, out float3 normal) { }

		private float PointSphereColliderDetection(ref float3 nextpos, float radius, in AABB aabb, in WorkData cwork, out float3 normal) { }

	}

	internal class SerializeData : IDataValidate
	{
		public Mode mode; //Field offset: 0x10
		[Range(0, 0.3)]
		public float friction; //Field offset: 0x14
		public List<ColliderComponent> colliderList; //Field offset: 0x18

		public int ColliderLength
		{
			 get { } //Length: 65
		}

		public SerializeData() { }

		public SerializeData Clone() { }

		public override void DataValidate() { }

		public int get_ColliderLength() { }

	}

	[BurstCompile]
	private struct SolveEdgeBufferAndClearJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> jobParticleIndexList; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<Single> frictionArray; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> collisionNormalArray; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x40
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0x50
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0x60
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> tempFrictionArray; //Field offset: 0x70
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> tempNormalArray; //Field offset: 0x80

		public override void Execute(int index) { }

	}

	private NativeArray<Int32> tempFrictionArray; //Field offset: 0x10
	private NativeArray<Int32> tempNormalArray; //Field offset: 0x20

	public ColliderCollisionConstraint() { }

	public override void Dispose() { }

	internal JobHandle SolverConstraint(JobHandle jobHandle) { }

	public virtual string ToString() { }

	internal void WorkBufferUpdate() { }

}

