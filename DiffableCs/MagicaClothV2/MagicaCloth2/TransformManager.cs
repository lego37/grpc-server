namespace MagicaCloth2;

public class TransformManager : IManager, IDisposable, IValid
{
	[BurstCompile]
	private struct EnableTransformJob : IJob
	{
		public DataChunk chunk; //Field offset: 0x0
		public bool sw; //Field offset: 0x8
		public NativeArray<ExBitFlag8> flagList; //Field offset: 0x10

		public override void Execute() { }

	}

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
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x70
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x80

		public override void Execute(int index, TransformAccess transform) { }

	}

	[BurstCompile]
	private struct RestoreTransformJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<ExBitFlag8> flagList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> localPositionArray; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<quaternion> localRotationArray; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x40

		public override void Execute(int index, TransformAccess transform) { }

	}

	[BurstCompile]
	private struct WriteTransformJob : IJobParallelForTransform
	{
		[ReadOnly]
		public NativeArray<ExBitFlag8> flagList; //Field offset: 0x0
		[ReadOnly]
		public NativeArray<float3> worldPositions; //Field offset: 0x10
		[ReadOnly]
		public NativeArray<quaternion> worldRotations; //Field offset: 0x20
		[ReadOnly]
		public NativeArray<float3> localPositions; //Field offset: 0x30
		[ReadOnly]
		public NativeArray<quaternion> localRotations; //Field offset: 0x40
		[ReadOnly]
		public NativeArray<Int16> teamIdArray; //Field offset: 0x50
		[ReadOnly]
		public NativeArray<TeamData> teamDataArray; //Field offset: 0x60

		public override void Execute(int index, TransformAccess transform) { }

	}

	internal const byte Flag_Read = 1; //Field offset: 0x0
	internal const byte Flag_WorldRotWrite = 2; //Field offset: 0x0
	internal const byte Flag_LocalPosRotWrite = 4; //Field offset: 0x0
	internal const byte Flag_Restore = 8; //Field offset: 0x0
	internal const byte Flag_Enable = 16; //Field offset: 0x0
	internal ExNativeArray<ExBitFlag8> flagArray; //Field offset: 0x10
	internal ExNativeArray<float3> initLocalPositionArray; //Field offset: 0x18
	internal ExNativeArray<quaternion> initLocalRotationArray; //Field offset: 0x20
	internal ExNativeArray<float3> positionArray; //Field offset: 0x28
	internal ExNativeArray<quaternion> rotationArray; //Field offset: 0x30
	internal ExNativeArray<quaternion> inverseRotationArray; //Field offset: 0x38
	internal ExNativeArray<float3> scaleArray; //Field offset: 0x40
	internal ExNativeArray<float3> localPositionArray; //Field offset: 0x48
	internal ExNativeArray<quaternion> localRotationArray; //Field offset: 0x50
	internal ExNativeArray<Int16> teamIdArray; //Field offset: 0x58
	internal TransformAccessArray transformAccessArray; //Field offset: 0x60
	private bool isValid; //Field offset: 0x68

	internal int Count
	{
		internal get { } //Length: 66
	}

	public TransformManager() { }

	internal DataChunk AddTransform(Transform t, ExBitFlag8 flag, int teamId) { }

	internal DataChunk AddTransform(int count, int teamId) { }

	internal DataChunk AddTransform(TransformData tdata, int teamId) { }

	internal void CopyTransform(int fromIndex, int toIndex) { }

	public override void Dispose() { }

	internal void EnableTransform(DataChunk c, bool sw) { }

	internal void EnableTransform(int index, bool sw) { }

	public override void EnterdEditMode() { }

	internal DataChunk Expand(DataChunk c, int newLength) { }

	internal int get_Count() { }

	public override void InformationLog(StringBuilder allsb) { }

	public override void Initialize() { }

	public override bool IsValid() { }

	public JobHandle ReadTransform(JobHandle jobHandle) { }

	internal void RemoveTransform(DataChunk c) { }

	public JobHandle RestoreTransform(JobHandle jobHandle) { }

	internal void SetTransform(Transform t, ExBitFlag8 flag, int index, int teamId) { }

	public JobHandle WriteTransform(JobHandle jobHandle) { }

}

