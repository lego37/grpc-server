namespace MagicaCloth2;

public static class JobUtility
{
	[BurstCompile]
	internal struct AddInt2DataCopyJob : IJobParallelFor
	{
		public int dstOffset; //Field offset: 0x0
		public int2 addData; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<int2> srcData; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<int2> dstData; //Field offset: 0x20

		public override void Execute(int index) { }

	}

	[BurstCompile]
	internal struct AddInt3DataCopyJob : IJobParallelFor
	{
		public int dstOffset; //Field offset: 0x0
		public int3 addData; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<int3> srcData; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<int3> dstData; //Field offset: 0x20

		public override void Execute(int index) { }

	}

	[BurstCompile]
	internal struct AddIntDataCopyJob : IJobParallelFor
	{
		public int dstOffset; //Field offset: 0x0
		public int addData; //Field offset: 0x4
		[ReadOnly]
		public NativeArray<Int32> srcData; //Field offset: 0x8
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<Int32> dstData; //Field offset: 0x18

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct CalcAABBDeferJob : IJob
	{
		[ReadOnly]
		public NativeList<float3> positions; //Field offset: 0x0
		public NativeReference<AABB> outAABB; //Field offset: 0x8

		public override void Execute() { }

	}

	[BurstCompile]
	private struct CalcAABBJob : IJob
	{
		public int length; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x8
		public NativeReference<AABB> outAABB; //Field offset: 0x18

		public override void Execute() { }

	}

	[BurstCompile]
	private struct CalcUVJob : IJobParallelFor
	{
		[ReadOnly]
		public NativeArray<float3> positions; //Field offset: 0x0
		[ReadOnly]
		public NativeReference<AABB> aabb; //Field offset: 0x10
		[WriteOnly]
		public NativeArray<float2> uvs; //Field offset: 0x20

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct ClearReferenceJob : IJob
	{
		public NativeReference<Int32> reference; //Field offset: 0x0

		public override void Execute() { }

	}

	[BurstCompile]
	private struct ConvertArrayToMapJob : IJob
	{
		[ReadOnly]
		public NativeArray<UInt32> indexArray; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<TData> dataArray; //Field offset: 0x0
		[WriteOnly]
		public NativeParallelMultiHashMap<Int32, TData> map; //Field offset: 0x0

		public override void Execute() { }

	}

	[BurstCompile]
	private struct ConvertHashSetKeyToListJob : IJob
	{
		[ReadOnly]
		public NativeParallelHashSet<T> hashSet; //Field offset: 0x0
		[WriteOnly]
		public NativeList<T> list; //Field offset: 0x0

		public override void Execute() { }

	}

	[BurstCompile]
	private struct ConvertHashSetToListJob : IJob
	{
		[ReadOnly]
		public NativeParallelHashSet<T> hashSet; //Field offset: 0x0
		[WriteOnly]
		public NativeList<T> list; //Field offset: 0x0

		public override void Execute() { }

	}

	[BurstCompile]
	private struct FillJob : IJobParallelFor
	{
		public T value; //Field offset: 0x0
		[WriteOnly]
		public NativeArray<T> array; //Field offset: 0x0

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct FillJob2 : IJobParallelFor
	{
		public T value; //Field offset: 0x0
		public int startIndex; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		[WriteOnly]
		public NativeArray<T> array; //Field offset: 0x0

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct FillRefJob : IJob
	{
		public T value; //Field offset: 0x0
		[WriteOnly]
		public NativeReference<T> reference; //Field offset: 0x0

		public override void Execute() { }

	}

	[BurstCompile]
	private struct SerialNumberJob : IJobParallelFor
	{
		[WriteOnly]
		public NativeArray<Int32> array; //Field offset: 0x0

		public override void Execute(int index) { }

	}

	[BurstCompile]
	internal struct TransformPositionJob : IJobParallelFor
	{
		public float4x4 toM; //Field offset: 0x0
		public NativeArray<float3> positions; //Field offset: 0x40

		public override void Execute(int vindex) { }

	}

	[BurstCompile]
	internal struct TransformPositionJob2 : IJobParallelFor
	{
		public float4x4 toM; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> srcPositions; //Field offset: 0x40
		[WriteOnly]
		public NativeArray<float3> dstPositions; //Field offset: 0x50

		public override void Execute(int vindex) { }

	}


	public static JobHandle CalcAABB(NativeList<float3> positions, NativeReference<AABB> outAABB, JobHandle dependsOn = null) { }

	public static JobHandle CalcAABB(NativeArray<float3> positions, int length, NativeReference<AABB> outAABB, JobHandle dependsOn = null) { }

	private static AABB CalcAABBInternal(in NativeArray<float3>& positions, int length) { }

	public static void CalcAABBRun(NativeList<float3> positions, NativeReference<AABB> outAABB) { }

	public static void CalcAABBRun(NativeArray<float3> positions, int length, NativeReference<AABB> outAABB) { }

	public static JobHandle CalcUVWithSphereMapping(NativeArray<float3> positions, int length, NativeReference<AABB> aabb, NativeArray<float2> outUVs, JobHandle dependsOn = null) { }

	public static void CalcUVWithSphereMappingRun(NativeArray<float3> positions, int length, NativeReference<AABB> aabb, NativeArray<float2> outUVs) { }

	public static JobHandle ClearReference(NativeReference<Int32> reference, JobHandle jobHandle) { }

	public static JobHandle ConvertHashSetKeyToNativeList(NativeParallelHashSet<int4> hashSet, NativeList<int4> keyList, JobHandle dependsOn = null) { }

	public static JobHandle ConvertHashSetKeyToNativeList(NativeParallelHashSet<int2> hashSet, NativeList<int2> keyList, JobHandle dependsOn = null) { }

	public static JobHandle ConvertHashSetToNativeList(NativeParallelHashSet<Int32> hashSet, NativeList<Int32> list, JobHandle dependsOn = null) { }

	public static JobHandle Fill(NativeArray<Int32> array, int length, int value, JobHandle dependsOn = null) { }

	public static JobHandle Fill(NativeArray<Vector4> array, int length, Vector4 value, JobHandle dependsOn = null) { }

	public static JobHandle Fill(NativeArray<VirtualMeshBoneWeight> array, int length, VirtualMeshBoneWeight value, JobHandle dependsOn = null) { }

	public static JobHandle Fill(NativeArray<Int32> array, int startIndex, int length, int value, JobHandle dependsOn = null) { }

	public static JobHandle Fill(NativeArray<Byte> array, int length, byte value, JobHandle dependsOn = null) { }

	public static JobHandle Fill(NativeReference<Int32> reference, int value, JobHandle dependsOn = null) { }

	public static void FillRun(NativeArray<Int32> array, int length, int value) { }

	public static void FillRun(NativeArray<quaternion> array, int length, quaternion value) { }

	public static void FillRun(NativeArray<VirtualMeshBoneWeight> array, int length, VirtualMeshBoneWeight value) { }

	public static void FillRun(NativeArray<Vector4> array, int length, Vector4 value) { }

	public static JobHandle SerialNumber(NativeArray<Int32> array, int length, JobHandle dependsOn = null) { }

	public static void SerialNumberRun(NativeArray<Int32> array, int length) { }

	public static NativeParallelMultiHashMap<Int32, UInt16> ToNativeMultiHashMap(in NativeArray<UInt32>& indexArray, in NativeArray<UInt16>& dataArray) { }

	public static JobHandle TransformPosition(NativeArray<float3> positions, int length, in float4x4 toM, JobHandle dependsOn = null) { }

	public static JobHandle TransformPosition(NativeArray<float3> srcPositions, NativeArray<float3> dstPositions, int length, in float4x4 toM, JobHandle dependsOn = null) { }

	public static void TransformPositionRun(NativeArray<float3> positions, int length, in float4x4 toM) { }

	public static void TransformPositionRun(NativeArray<float3> srcPositions, NativeArray<float3> dstPositions, int length, in float4x4 toM) { }

}

