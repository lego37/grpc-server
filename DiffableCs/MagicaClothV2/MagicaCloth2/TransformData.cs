namespace MagicaCloth2;

public class TransformData : IDisposable
{
	[BurstCompile]
	private struct ReadTransformJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<ExBitFlag8> flagList; //Field offset: 0x0
		[WriteOnly]
		public NativeArray<float3> positionArray; //Field offset: 0x10
		[WriteOnly]
		public NativeArray<quaternion> rotationArray; //Field offset: 0x20
		[WriteOnly]
		public NativeArray<float3> scaleList; //Field offset: 0x30
		[WriteOnly]
		public NativeArray<float3> localPositionArray; //Field offset: 0x40
		[WriteOnly]
		public NativeArray<quaternion> localRotationArray; //Field offset: 0x50
		[WriteOnly]
		public NativeArray<quaternion> inverseRotationArray; //Field offset: 0x60

		public override void Execute(int index, TransformAccess transform) { }

	}

	[BurstCompile]
	private struct RestoreTransformJob : IJobParallelForTransform
	{
		public int count; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<ExBitFlag8> flagList; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> localPositionArray; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<quaternion> localRotationArray; //Field offset: 0x28

		public override void Execute(int index, TransformAccess transform) { }

	}

	[BurstCompile]
	private struct WriteTransformJob : IJobParallelForTransform
	{
		public int count; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<ExBitFlag8> flagList; //Field offset: 0x8
		[ReadOnly]
		public NativeArray<float3> worldPositions; //Field offset: 0x18
		[ReadOnly]
		public NativeArray<quaternion> worldRotations; //Field offset: 0x28
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x38
		[ReadOnly]
		public NativeArray<quaternion> localRotations; //Field offset: 0x48

		public override void Execute(int index, TransformAccess transform) { }

	}

	internal List<Transform> transformList; //Field offset: 0x10
	internal ExSimpleNativeArray<ExBitFlag8> flagArray; //Field offset: 0x18
	internal ExSimpleNativeArray<float3> initLocalPositionArray; //Field offset: 0x20
	internal ExSimpleNativeArray<quaternion> initLocalRotationArray; //Field offset: 0x28
	internal ExSimpleNativeArray<float3> positionArray; //Field offset: 0x30
	internal ExSimpleNativeArray<quaternion> rotationArray; //Field offset: 0x38
	internal ExSimpleNativeArray<quaternion> inverseRotationArray; //Field offset: 0x40
	internal ExSimpleNativeArray<float3> scaleArray; //Field offset: 0x48
	internal ExSimpleNativeArray<float3> localPositionArray; //Field offset: 0x50
	internal ExSimpleNativeArray<quaternion> localRotationArray; //Field offset: 0x58
	internal ExSimpleNativeArray<Int32> idArray; //Field offset: 0x60
	internal ExSimpleNativeArray<Int32> parentIdArray; //Field offset: 0x68
	internal List<Int32> rootIdList; //Field offset: 0x70
	private bool isDirty; //Field offset: 0x78
	internal TransformAccessArray transformAccessArray; //Field offset: 0x80
	private Queue<Int32> emptyStack; //Field offset: 0x88

	public int Count
	{
		 get { } //Length: 65
	}

	public bool IsDirty
	{
		 get { } //Length: 5
	}

	public int RootCount
	{
		 get { } //Length: 66
	}

	public TransformData() { }

	public TransformData(int capacity) { }

	public int AddTransform(TransformData srcData, int srcIndex, bool checkDuplicate = true) { }

	public int AddTransform(Transform t, int tid = 0, int pid = 0, byte flag = 1, bool checkDuplicate = true) { }

	public int AddTransform(TransformRecord record, int pid = 0, byte flag = 1, bool checkDuplicate = true) { }

	public Int32[] AddTransformRange(List<Transform> tlist, List<Int32> idList, List<Int32> pidList, int copyCount = 0) { }

	public Int32[] AddTransformRange(TransformData stdata, int copyCount = 0) { }

	public Int32[] AddTransformRange(List<Transform> tlist, List<Int32> idList, List<Int32> pidList, List<Int32> rootIds, NativeArray<float3> localPositions, NativeArray<quaternion> localRotations, NativeArray<float3> positions, NativeArray<quaternion> rotations, NativeArray<float3> scales, NativeArray<quaternion> inverseRotations) { }

	public override void Dispose() { }

	public int get_Count() { }

	public bool get_IsDirty() { }

	public int get_RootCount() { }

	public float4x4 GetLocalToWorldMatrix(int index) { }

	public int GetParentIdFromIndex(int index) { }

	public Transform GetTransformFromIndex(int index) { }

	public int GetTransformIdFromIndex(int index) { }

	public int GetTransformIndexFormId(int id) { }

	public float4x4 GetWorldToLocalMatrix(int index) { }

	public void Init(int capacity) { }

	public void OrganizeReductionTransform(VirtualMesh vmesh, ReductionWorkData workData) { }

	public JobHandle ReadTransform(JobHandle jobHandle = null) { }

	public void ReadTransformRun() { }

	private int ReferenceIndexOf(List<T> list, T item) { }

	public void RemoveTransformIndex(int index) { }

	public int ReplaceTransform(int index, Transform t, int tid = 0, int pid = 0, byte flag = 1) { }

	public JobHandle RestoreTransform(int count, JobHandle jobHandle = null) { }

	public void UpdateWorkData() { }

	public JobHandle WriteTransform(int count, JobHandle jobHandle = null) { }

}

