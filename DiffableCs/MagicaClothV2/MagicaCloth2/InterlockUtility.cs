namespace MagicaCloth2;

public static class InterlockUtility
{
	[BurstCompile]
	private struct AggregateJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeList<Int32> jobParticleIndexList; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x8
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0x18
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0x28

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct AggregateJob2 : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> particleIndexArray; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0x20
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0x30

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct AggregateWithVelocityJob : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeList<Int32> jobParticleIndexList; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x8
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x18
		public float velocityAttenuation; //Field offset: 0x28
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0x40

		public override void Execute(int index) { }

	}

	[BurstCompile]
	private struct AggregateWithVelocityJob2 : IJobParallelForDefer
	{
		[ReadOnly]
		public NativeArray<Int32> particleIndexArray; //Field offset: 0x0
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> nextPosArray; //Field offset: 0x10
		[NativeDisableParallelForRestriction]
		public NativeArray<float3> velocityPosArray; //Field offset: 0x20
		public float velocityAttenuation; //Field offset: 0x30
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> countArray; //Field offset: 0x38
		[NativeDisableParallelForRestriction]
		public NativeArray<Int32> sumArray; //Field offset: 0x48

		public override void Execute(int index) { }

	}

	private const int ToFixed = 100000; //Field offset: 0x0
	private const float ToFloat = 1E-05; //Field offset: 0x0

	internal static void AddFloat3(int index, float3 add, Int32* cntPt, Int32* sumPt) { }

	internal static void AddFloat3(int index, float3 add, Int32* sumPt) { }

	internal static JobHandle ClearCountArray(JobHandle jobHandle) { }

	internal static void Increment(int index, Int32* cntPt) { }

	internal static void Max(int index, float value, Int32* pt) { }

	internal static float3 ReadAverageFloat3(int index, in NativeArray<Int32>& countArray, in NativeArray<Int32>& sumArray) { }

	internal static float ReadFloat(int index, in NativeArray<Int32>& bufferArray) { }

	internal static float3 ReadFloat3(int index, in NativeArray<Int32>& bufferArray) { }

	internal static JobHandle SolveAggregateBufferAndClear(in NativeList<Int32>& particleList, float velocityAttenuation, JobHandle jobHandle) { }

	internal static JobHandle SolveAggregateBufferAndClear(in ExProcessingList<Int32>& processingList, float velocityAttenuation, JobHandle jobHandle) { }

	internal static JobHandle SolveAggregateBufferAndClear(in NativeArray<Int32>& particleArray, in NativeReference<Int32>& counter, float velocityAttenuation, JobHandle jobHandle) { }

}

